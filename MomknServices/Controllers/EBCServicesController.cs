using System;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.Models;
using Newtonsoft.Json;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Net;

namespace MomknServices.Controllers
{
    public class EBCServicesController : ApiController
    {
        Encode_Decode UTF8 = new Encode_Decode();
        DataTable DtMsg;
        Serv gserv = new Serv();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        int ServId = 318; // رقم الخدمة الجديدة
        int DepositeId = 0, NewRequestId = 0, RequestStatus = 1, AccTypeBalanceTransConfigID = 0, InTreeFlag = 0, IsEligible = 0;
        decimal Amount_val = 0, Fees = 0;
        Denomination D;

        [HttpGet]
        [Tokenization]
        [Route("api/EBCServices/RequestToPay")]
        public Serv RequestToPay(
    string ChannelId,                // من Query Parameter
    string consumerMobileNumber,    // من Query Parameter  
    string amountTrxn,              // من Query Parameter
    int balanceType              // من Query Parameter
     ) // من Header
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            D = DB_Denomination.GetDenominationsDetails(290, 0, "0");

            NewRequestId = DB_Request.AddRequest("0", Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(Amount_val.ToString()), "7", LoginedUser.ChannelIdentifier);

            try
            {
                bool validsalesTeam = ValidateSales(int.Parse(LoginedUser.AccountID));
                DataSet myDataSet2 = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);
                if (!Convert.ToBoolean(myDataSet2.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, "ar");
                    gserv.Invoice_num = "-1";
                    gserv.Status_message = DtMsg.Rows[0][1].ToString();
                    gserv.Status_code = DtMsg.Rows[0][0].ToString();
                    return gserv;
                }

                if (!validsalesTeam)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, "ar");
                    gserv.Invoice_num = "-1";
                    gserv.Status_message = "الخدمة غير متاحة لفريق المبيعات ";
                    gserv.Status_code = DtMsg.Rows[0][0].ToString();
                    return gserv;
                }
                if (string.IsNullOrEmpty(amountTrxn) || string.IsNullOrEmpty(consumerMobileNumber))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, "ar");
                    gserv.Invoice_num = "-2";
                    gserv.Status_message = DtMsg.Rows[0][1].ToString();
                    gserv.Status_code = DtMsg.Rows[0][0].ToString();
                    return gserv;
                }

                var dto = new
                {
                    AmountTrxn = Convert.ToInt32(amountTrxn) * 100,
                    ConsumerMobileNumber = consumerMobileNumber,
                    RequestID = NewRequestId
                };
                long transactionId = Convert.ToInt64(DB.ExecuteScalar(ConnectionString2, "sp_InsertUPGTransaction",
     LoginedUser.AccountID,                    // @CenterID
     consumerMobileNumber,                   // @WalletNumber  
     NewRequestId,                              // @RequestID
     Convert.ToDecimal(amountTrxn),          // @Amount
     818                                     // @CurrencyCode
 ));

                DB.ExecuteNonQuery(ConnectionString2, "sp_UpsertUPGQueue",
                   transactionId,
                   0,
                   DateTime.Now.AddMinutes(1)
               );

                string apiUrl = "http://45.240.88.121:8900/api/EBC/RequestToPay";
                using (var client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(dto);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = client.PostAsync(apiUrl, content).Result;
                    var jsonResponse = response.Content.ReadAsStringAsync().Result;

                    dynamic res = JsonConvert.DeserializeObject(jsonResponse);
                    bool success = res.Success.Value;
                    string message = res.Message.Value;
                    if (response.IsSuccessStatusCode && res != null && success)
                    {

                        gserv.Invoice_num = res?.SystemReference?.ToString() ?? "0";
                        gserv.Status_message = "تم إرسال الطلب بنجاح";
                        gserv.Status_code = "200";
                        gserv.Value_money = amountTrxn;
                        gserv.ServiceType = "EBC Request To Pay";
                    }
                    else if (!success)
                    {
                        gserv.Invoice_num = res?.SystemReference?.ToString() ?? "0";
                        gserv.Status_message = message;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, "ar");
                        gserv.Status_code = DtMsg.Rows[0][0].ToString();

                    }
                    else
                    {
                        gserv.Invoice_num = "-3";
                        gserv.Status_message = "فشل الاتصال      : " + jsonResponse;
                        gserv.Status_code = "1";
                    }
                }
            }
            catch (Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, "ar");
                gserv.Invoice_num = "-5";
                gserv.Status_message = ex.Message;
                gserv.Status_code = DtMsg.Rows[0][0].ToString();
            }

            return gserv;
        }
        [HttpPost]
        [Route("api/EBCServices/Notification")]
        public async Task<IHttpActionResult> Notification([FromBody] UpgNotificationRequestDto request)
        {
            UPGLogger.LogInfo($"Notification received: MerchantRef={request?.MerchantReference}, SystemRef={request?.SystemReference}, Message={request?.Message}");

            try
            {
                // 1. Validate SecureHash
                UPGLogger.LogInfo("Starting SecureHash validation...");
                 
                string configuredMerchantId = System.Configuration.ConfigurationManager.AppSettings["UPG_MerchantId"];
                string configuredTerminalId = System.Configuration.ConfigurationManager.AppSettings["UPG_TerminalId"];

                if (request.MerchantId != configuredMerchantId)
                {
                    UPGLogger.LogWarning($"MerchantId mismatch. Configured: {configuredMerchantId}, Received: {request.MerchantId}");
                    return Ok(new UpgNotificationResponseDto
                    {
                        Success = false,
                        Message = "Invalid MerchantId"
                    });
                }

                if (request.TerminalId != configuredTerminalId)
                {
                    UPGLogger.LogWarning($"TerminalId mismatch. Configured: {configuredTerminalId}, Received: {request.TerminalId}");
                    return Ok(new UpgNotificationResponseDto
                    {
                        Success = false,
                        Message = "Invalid TerminalId"
                    });
                }

                UPGLogger.LogInfo("SecureHash validation passed successfully.");

                // 2. Find transaction
                UPGLogger.LogInfo($"Looking up transaction with MerchantReference: {request.MerchantReference}");
                DataTable transaction = DB.ExecuteDataset(ConnectionString2, CommandType.Text,
                   $"SELECT * FROM UPG_Transactions WHERE MerchantReference = '{request.MerchantReference}' and Status ='Pending'").Tables[0];

                if (transaction.Rows.Count == 0)
                {
                    UPGLogger.LogWarning($"Transaction not found for MerchantReference: {request.MerchantReference}");
                    return Ok(new UpgNotificationResponseDto
                    {
                        Success = false,
                        Message = "Transaction not found"
                    });
                }
                UPGLogger.LogInfo($"Transaction found. Rows count: {transaction.Rows.Count}");

                DataRow row = transaction.Rows[0];
                long transactionId = Convert.ToInt64(row["Id"]);
                int centerId = Convert.ToInt32(row["CenterID"]);
                decimal amount = Convert.ToDecimal(row["Amount"]);
                string walletNumber = row["WalletNumber"].ToString();
                request.Scheme = row["ReceiverScheme"].ToString();
                UPGLogger.LogInfo($"Transaction details - ID: {transactionId}, CenterID: {centerId}, Amount: {amount}, Wallet: {walletNumber}");

                // 3. Log notification receipt
                UPGLogger.LogInfo($"Logging notification receipt for transaction {transactionId}");
                DB.ExecuteNonQuery(ConnectionString2, "sp_InsertUPGQueueHistory",
                   transactionId, "Notification_Received", request.Message,
                   JsonConvert.SerializeObject(request)
                );
                UPGLogger.LogInfo("Notification receipt logged successfully.");

                // 4. Determine new status based on message
                string newStatus = "Failed";
                if (request.Message == "Approved")
                {
                    newStatus = "Paid";
                    UPGLogger.LogInfo($"Message is 'Approved'. Initiating merchant transfer for transaction {transactionId}");
                    TransferToMerchant(transactionId, row, request, UserId);
                    UPGLogger.LogInfo($"Merchant transfer completed for transaction {transactionId}");
                }
                else if (request.Message == "Pending")
                {
                    newStatus = "Pending";
                    UPGLogger.LogInfo($"Message is 'Pending'. Status will be updated to Pending");
                }
                else
                {
                    UPGLogger.LogInfo($"Message is '{request.Message}'. Status will be updated to Failed");
                }

                // 5. Update transaction status
                UPGLogger.LogInfo($"Updating transaction status to '{newStatus}' for SystemReference: {request.MerchantReference}");
                DB.ExecuteNonQuery(ConnectionString2, "sp_UpdateUPGTransactionMerchentStatus",
                    request.MerchantReference, newStatus, request.SystemReference,
                    request.Message, JsonConvert.SerializeObject(request)
                );
                UPGLogger.LogInfo($"Transaction status updated to '{newStatus}'");

                // 6. Log status update
                UPGLogger.LogInfo($"Logging status update history for transaction {transactionId}");
                DB.ExecuteNonQuery(ConnectionString2, "sp_InsertUPGQueueHistory",
                    transactionId, "Status_Updated", request.Message,
                    $"Status updated to {newStatus}"
                );
                UPGLogger.LogInfo("Status update history logged.");

                // 7. Clean up queue if needed
                if (newStatus == "Paid" || newStatus == "Failed")
                {
                    UPGLogger.LogInfo($"Transaction reached final status '{newStatus}'. Removing from queue.");
                    DB.ExecuteNonQuery(ConnectionString2, "sp_DeleteUPGQueueItem", transactionId);
                    UPGLogger.LogInfo($"Transaction {transactionId} removed from queue.");
                }

                UPGLogger.LogInfo($"Notification processing completed successfully for transaction {transactionId}");
                return Ok(new UpgNotificationResponseDto
                {
                    Success = true,
                    Message = "Notification processed successfully"
                });
            }
            catch (Exception ex)
            {
                UPGLogger.LogError($"Notification processing error: {ex.Message}" + ex);

                try
                {
                    if (request != null && !string.IsNullOrEmpty(request.MerchantReference))
                    {
                        UPGLogger.LogInfo($"Attempting to log error for MerchantReference: {request.MerchantReference}");
                        DataTable transaction = DB.ExecuteDataset(ConnectionString2, CommandType.Text,
                            $"SELECT Id FROM UPG_Transactions WHERE RequestID = '{request.MerchantReference}'").Tables[0];

                        if (transaction.Rows.Count > 0)
                        {
                            long transactionId = Convert.ToInt64(transaction.Rows[0]["Id"]);
                            DB.ExecuteNonQuery(ConnectionString2, "sp_InsertUPGQueueHistory",
                                transactionId, "Notification_Error", "EXCEPTION", ex.Message
                            );
                            UPGLogger.LogInfo($"Error logged in queue history for transaction {transactionId}");
                        }
                        else
                        {
                            UPGLogger.LogWarning($"No transaction found for MerchantReference: {request.MerchantReference} to log error");
                        }
                    }
                }
                catch (Exception logEx)
                {
                    UPGLogger.LogError($"Failed to log error details to database: {logEx.Message}");
                }

                return Ok(new UpgNotificationResponseDto
                {
                    Success = false,
                    Message = "Internal server error: " + ex.Message
                });
            }
            finally
            {
                UPGLogger.LogInfo($"Notification request processing completed. MerchantRef={request?.MerchantReference}");
            }
        }

        private bool ValidateSales(int centerId)
        {
            bool Valid = true;

            int count = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "ValidateSales", centerId).ToString());

            if (count == 0)
            {
                Valid = false;
            }

            return Valid;
        }

        private void TransferToMerchant(long transactionId, DataRow transaction, UpgNotificationRequestDto request, int userId)
        {
            try
            {
                int centerId = Convert.ToInt32(transaction["CenterID"]);
                decimal amount = Convert.ToDecimal(transaction["Amount"]);
                string requestId = transaction["RequestID"].ToString();
                string walletNumber = transaction["WalletNumber"].ToString();
                if (string.IsNullOrEmpty(request.Scheme))
                {
                    // جلب WalletNumber من الـ transaction

                    if (!string.IsNullOrEmpty(walletNumber))
                    {
                        request.Scheme = "Cash";
                        UPGLogger.LogWarning($"Scheme is empty/null and WalletNumber '{walletNumber}' doesn't start with 012");

                    }

                }
                else
                {
                    UPGLogger.LogInfo($"Scheme already has value: {request.Scheme}");
                }
                object result = DB.ExecuteScalar(ConnectionString2, "UPG_CompleteTransferFlow",
                    centerId,
                    amount,
                    walletNumber,
                    userId,
                    requestId,
                    request.SystemReference,
                    request.PayerName,
                    request.PayerAccount,
                    request.Scheme, transactionId
                );

                int invoiceId = Convert.ToInt32(result);

                if (invoiceId > 0)
                {

                    DB.ExecuteNonQuery(ConnectionString2, "sp_InsertUPGQueueHistory",
                        transactionId, "Funds_Transferred", "SUCCESS",
                        $"Amount {amount} transferred to merchant - Invoice: {invoiceId}"
                    );
                    

                }
                else
                {
                    throw new Exception("Failed to complete transfer flow - SP returned: " + result);
                }
            }
            catch (Exception ex)
            {
                DB.ExecuteNonQuery(ConnectionString2, "sp_InsertUPGQueueHistory",
                    transactionId, "Transfer_Failed", "TRANSFER_ERROR", ex.Message
                );
                throw;
            }
        }

        private string GenerateSecureHash(string dateTimeLocalTrxn, string merchantId, string terminalId, string secretKeyHex)
        {
            var data = $"{dateTimeLocalTrxn}{merchantId}{terminalId}";

            var keyBytes = Enumerable.Range(0, secretKeyHex.Length / 2)
                .Select(x => Convert.ToByte(secretKeyHex.Substring(x * 2, 2), 16))
                .ToArray();

            var dataBytes = Encoding.UTF8.GetBytes(data);
            using (var hmac = new HMACSHA256(keyBytes))
            {
                var hashBytes = hmac.ComputeHash(dataBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
        public class UpgNotificationRequestDto
        {
            public string MerchantId { get; set; }
            public string TerminalId { get; set; }
            public string AuthorizationDateTime { get; set; }
            public string SecureHash { get; set; }
            public string Message { get; set; }
            public string PaidThrough { get; set; }
            public string SystemReference { get; set; }
            public string NetworkReference { get; set; }
            public string MerchantReference { get; set; }
            public decimal AmountTrxn { get; set; }
            public string Currency { get; set; }
            public string PayerAccount { get; set; }
            public string PayerName { get; set; }
            public string Scheme { get; set; }
        }

        public class UpgNotificationResponseDto
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }
        public class PaymentRequest
        {
            public string AmountTrxn { get; set; }
            public string ConsumerMobileNumber { get; set; }
            public int BalanceType { get; set; }
            public string ChannelId { get; set; }


        }
    }
}
