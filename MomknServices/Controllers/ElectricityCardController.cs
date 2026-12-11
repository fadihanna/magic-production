using FawryAPI.ElectricityCancellResDTO;
using MomknServices.Classes;
using MomknServices.Constants;
using MomknServices.DBLayer;
using MomknServices.IntegerationLayer;
using MomknServices.Models;
using MomknServices.Models.FawryDTO.ElectricityFawryPaymentDTO;
using MomknServices.Models.FawryDTO.ElectricityFawryPaymentDTO.MomknServices.Models.ElectricityPaymentResDTO;
using MomknServices.Models.FawryDTO.ElectricityInquiryReqDTO;
using MomknServices.Models.FawryDTO.ElectricityInquiryReqDTO.MomknServices.Models.FawryDTO.ElectricityInquiryResDTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;

namespace MomknServices.Controllers
{
    public class ElectricityCardController : ApiController
    {

        Logging L = new Logging();
        DenominationServiceProvider DS;
        DataTable DtMsg;
        int DenominationId = 0;

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int UserId = 0;

        int ServiceID = 160;

        public Dictionary<string, string> GetCardData(string cardData)
        {
            Dictionary<string, string> cardBuffers = new Dictionary<string, string>();

            if (cardData.Length < 1024)
            {
                cardBuffers.Add("ESCFBT01", cardData);
                return cardBuffers;
            }

            int chunksNum;

            if (cardData.Length % 1024 == 0)
                chunksNum = cardData.Length / 1024;
            else
            {
                chunksNum = (cardData.Length / 1024) + 1;
            }

            for (int i = 1; i <= chunksNum; i++)
            {
                String meterFeedbackKey = "ESCFBT0";
                meterFeedbackKey += i;
                int chunkLength = i * 1024;
                int previousChunkLength = (i - 1) * 1024;
                if (chunkLength > cardData.Length)
                    chunkLength = cardData.Length;
                int cutLength = Math.Min(chunkLength, cardData.Length - previousChunkLength);
                if (cutLength > 1024)
                {
                    cutLength = 1024;
                }
                String chunkData = cardData.Substring(previousChunkLength, cutLength);
                cardBuffers.Add(meterFeedbackKey, chunkData);
            }
            return cardBuffers;
        }


        /*        public Dictionary<string, string> GetCardData(string cardData)
                {
                    Dictionary<string, string> cardBuffers = new Dictionary<string, string>();

                    if (cardData.Length < 1024)
                    {
                        cardBuffers.Add("ESCFBT01", cardData);
                        return cardBuffers;
                    }

                    int chunksNum;

                    if (cardData.Length % 1024 == 0)
                        chunksNum = cardData.Length / 1024;
                    else
                    {
                        chunksNum = (cardData.Length / 1024) + 1;
                    }

                    for (int i = 1; i <= chunksNum; i++)
                    {
                        String meterFeedbackKey = "ESCFBT0";
                        meterFeedbackKey += i;
                        int chunkLength = i * 1024;
                        int previousChunkLength = (i - 1) * 1024;
                        if (chunkLength > cardData.Length)
                            chunkLength = cardData.Length;
                        String chunkData = cardData.Substring(previousChunkLength, Math.Min(chunkLength, cardData.Length - previousChunkLength));

                        cardBuffers.Add(meterFeedbackKey, chunkData);

                    }
                    return cardBuffers;
                }
        */
        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinance Inquiry([FromBody] Efinance_Card_model model) // fawry electricity card
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            // --- دالة مخصصة لتسجيل الخطوات في الملف إذا كان CenterID == "1" ---
            Action<string> writeLog = (stepMessage) =>
            {
                if (CenterID == "1")
                {
                    try
                    {
                        var filePath = @"C:\DB\Electricitycard.txt";
                        string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {stepMessage}{Environment.NewLine}";
                        System.IO.File.AppendAllText(filePath, logLine);
                    }
                    catch { } // تجاهل أي أخطاء متعلقة بفتح الملف حتى لا تتعطل العملية الأساسية
                }
            };

            writeLog($"Inquiry Init >>> Model Data: {new JavaScriptSerializer().Serialize(model)}");

            string TransactionId = "";
            int status = 1;
            int NewRequestId = 0;

            string serviceType = "";
            string BillerID = model.BillerID;
            string CardType = model.CardType;
            string SuccessMessage = "";

            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();
            var log_in = new ElectricityCardEfinance();
            int ProviderServiceRequestID = 0;
            int brn = 0;
            string response = "";

            writeLog("Executing GetServicesForm to check if service is Active...");
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServiceID, 1);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                writeLog("Service is InActive. Returning InActiveService message.");
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }
            else
            {
                writeLog("Service is Active. Proceeding to rate limit check...");
                try
                {
                    string query = @"INSERT INTO CardInquiryLog (BillingAccount, CreatedOn)
            SELECT @BillingAccount, GETDATE()
            WHERE (
                SELECT COUNT(*) 
                FROM CardInquiryLog
                WHERE BillingAccount = @BillingAccount
                  AND CreatedOn >= DATEADD(MINUTE, -1, GETDATE())
            ) < 3;
              SELECT @@ROWCOUNT; ";

                    object result = DB.ExecuteScalar(
                    System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                    CommandType.Text,
                    query,
                    new SqlParameter("@BillingAccount", model.BillingAccount)
                     );

                    int rowsInserted = Convert.ToInt32(result);

                    if (rowsInserted == 0)
                    {
                        writeLog("Rate limit exceeded (more than 3 requests in a minute). Returning error.");
                        log_in.Code = "-1";
                        log_in.Message = "برجاء المحاولة في وقت اخر";
                        return log_in;
                    }
                    writeLog("Rate limit passed.");
                }
                catch (Exception ex)
                {
                    writeLog($"Exception in Rate limit check: {ex.Message}");
                }

                writeLog("Getting Denominations Details...");
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID, 0, model.BillerID);

                if (D != null)
                {
                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, ServiceID, int.Parse(UserId.ToString()));
                    writeLog($"ProviderServiceRequestID created: {ProviderServiceRequestID}");

                    L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + model.BillingAccount + "  " + "CardBuffer:" + JsonConvert.SerializeObject(model.CardData) + " " + "RequestID:" + requestID, ProviderServiceRequestID, 1);
                    L.Exeucte();

                    try
                    {
                        writeLog("Preparing CardData and API Request...");
                        Dictionary<string, string> Card = GetCardData(model.CardData);

                        string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/ElectricityInquiry");
                        writeLog($"Target API URL: {URLAddress}");

                        ServicePointManager.ServerCertificateValidationCallback = new
                        System.Net.Security.RemoteCertificateValidationCallback
                        (
                           delegate { return true; }
                        );
                        var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                        httpRequest.ContentType = "application/json";
                        httpRequest.Method = "POST";
                        httpRequest.Timeout = 180000;
                        if (string.IsNullOrEmpty(model.MetaData))
                        {
                            model.MetaData = "";
                        }
                        ElectricityInquiryInputDTO electricityInquiryInputDTO = new ElectricityInquiryInputDTO()
                        {
                            requestId = requestID,
                            billingAcct = model.BillingAccount,
                            CardData = Card,
                            ElectricityCompany = model.ElectricityCompany,
                            meterIdentifier = model.MeterIdentifier,
                            billTypeCode = model.BillerID,//"5001",//
                            vendorIdentifier = model.VendorIdentifier,
                            ClientIdentifier = model.ClientIdentifier,
                            sectorIdentifier = model.SectorIdentifier,
                            MetaData = model.MetaData
                        };

                        if (string.IsNullOrEmpty(model.MetaData))
                        {
                            electricityInquiryInputDTO.MetaData = "";
                        }

                        string json = new JavaScriptSerializer().Serialize(electricityInquiryInputDTO);
                        writeLog($"API Request Body: {json}");

                        using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                        {
                            streamWriter.Write(json);
                        }

                        HttpStatusCode statusCode;
                        writeLog("Waiting for API Response...");
                        var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                        statusCode = httpResponse.StatusCode;

                        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            response = streamReader.ReadToEnd();
                            writeLog($"API Response StatusCode: {statusCode}");
                            writeLog($"API Response Body: {response}");

                            if (statusCode.ToString() == "OK")
                            {
                                writeLog("Parsing OK Response...");
                                ElectricityInquiryResRoot electricityInquiryResRoot = new ElectricityInquiryResRoot();
                                electricityInquiryResRoot = new JavaScriptSerializer().Deserialize<ElectricityInquiryResRoot>(response);

                                if (electricityInquiryResRoot != null && electricityInquiryResRoot.Response.PresSvcRs.Status.StatusCode == 200)
                                {
                                    writeLog("External API Status is 200 (Success). Mapping properties...");
                                    string amountDue = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo?.BillSummAmt?.Where(x => x.BillSummAmtCode == "TotalAmtDue")?.FirstOrDefault()?.CurAmt?.Amt.ToString();

                                    log_in.UserId = UserId.ToString();
                                    log_in.CenterID = CenterID.ToString();
                                    log_in.AddedTime = DateTime.Now.ToString();
                                    log_in.Account_number = model.CardType;
                                    log_in.AccountName = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                    log_in.Description = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                    log_in.Ref_Info = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillRefNumber;
                                    log_in.Code = "200";
                                    log_in.Message = "عملية ناجحة";
                                    log_in.minAmount = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.PaymentRange[0].Lower.Amt.ToString();
                                    log_in.maxAmount = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.PaymentRange[0].Upper.Amt.ToString();
                                    log_in.totalWithAddedMoney = "";
                                    log_in.Request_id_inquiry = electricityInquiryResRoot.Response.PresSvcRs.RqUID;
                                    log_in.billingAccount = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillingAcct;
                                    log_in.Total_Amount = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                                    log_in.Test = DateTime.Now.ToString("yyyyMMddhhmmss");
                                    log_in.Request_id_inquiry = ProviderServiceRequestID.ToString();
                                    log_in.AddedMoney = electricityInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();
                                    log_in.AsyncRequestId = electricityInquiryResRoot.Response.PresSvcRs.AsyncRqUID.ToString();
                                    log_in.customerCode = log_in.billingAccount;
                                    log_in.prepaidAmount = amountDue;
                                    log_in.TotalDeducts = amountDue;

                                    if (log_in.minAmount == "10")
                                        log_in.TotalDeducts = "0";
                                }
                                else
                                {
                                    writeLog($"External API Status is NOT 200. Error: {electricityInquiryResRoot?.Response?.PresSvcRs?.Status?.StatusDesc}");
                                    log_in.Code = "-1";
                                    log_in.Description = electricityInquiryResRoot.Response.PresSvcRs?.Status?.StatusDesc + " " +
                                        electricityInquiryResRoot.Response.PresSvcRs?.Status?.StatusCode;
                                    if (string.IsNullOrEmpty(log_in.Description))
                                    {
                                        log_in.Message = "خطا عام";
                                    }
                                    else
                                        log_in.Message = log_in.Description;
                                }
                            }
                        }

                        writeLog("Executing Logging object for MyResponseInquire...");
                        L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                        L.Exeucte();

                    }
                    catch (Exception e)
                    {
                        writeLog($"Exception during API Call: {e.Message} | StackTrace: {e.StackTrace}");
                        L = new Logging(e.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(UserId.ToString()));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                }
            }

            if (string.IsNullOrEmpty(log_in.Description))
            {
                writeLog("Description is Empty. Returning 'Not a charging card' error.");
                log_in.Code = "-1";
                log_in.Message = "هذا ليس كارت شحن";
                return log_in;
            }

            if (log_in.Code == "200")
            {
                writeLog("Operation Successful. Updating ProviderServiceRequestStatus to 2.");
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(UserId.ToString()));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
            }

            writeLog($"Inquiry Finished. Final Response Code: {log_in.Code}, Message: {log_in.Message}");
            return log_in;
        }
        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinanceFees Fees([FromBody] Efinance_Card_Calculate_Fees_model model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            model.Mobile = string.IsNullOrEmpty(model.Mobile) ? "0128" + GetData.GenerateRandomNumeric(7).ToString() : model.Mobile;
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            string UserId = LoginedUser.UserId;
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            var log_in = new ElectricityCardEfinanceFees();

            string ProviderResponse = DB_Log.GetLog(Convert.ToInt32(model.TransactionID), 2);
            var electricityCardFawry = JsonConvert.DeserializeObject<ElectricityCardEfinance>(ProviderResponse);

            string Amount = model.Amount;
            Double amount = Convert.ToDouble(Amount);

            double MaxAmount = Convert.ToDouble(electricityCardFawry.maxAmount);
            double MinAmount = Convert.ToDouble(electricityCardFawry.minAmount);

            if (amount > MaxAmount)
            {
                log_in.Code = "-1";
                log_in.Message = "لا يمكن ان تكون القيمة اكبر من " + MaxAmount;
                return log_in;
            }

            else if (amount < MinAmount)
            {
                log_in.Code = "-1";
                log_in.Message = "لا يمكن ان تكون القيمة اقل من " + MinAmount;
                return log_in;

            }
            else if (amount == 0)
            {
                log_in.Code = "-1";
                log_in.Message = "لا يمكن ان تكون القيمة 0 ";
                return log_in;
            }

            var fees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.PrePaidElectricity, decimal.Parse(model.Amount));

            string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);

            var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.TransactionID, null, ServiceID, int.Parse(UserId));

            L = new Logging(JsonConvert.SerializeObject(electricityCardFawry) + ":" + "FawryFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
            L.Exeucte();

            if (electricityCardFawry != null)
            {
                var xx = new List<paymentCardAmounts>();
                xx.Add(new paymentCardAmounts() { amount = model.Amount, sequence = "1", currentCode = "818" });

                log_in = new ElectricityCardEfinanceFees()
                {
                    AddedMoney = (fees).ToString(),
                    Default_Amount = model.Amount,
                    Amount = model.Amount,
                    Total_Amount = Convert.ToString(Convert.ToDecimal(model.Amount) + Convert.ToDecimal(fees)),
                    totalWithAddedMoney = Convert.ToString(Convert.ToDecimal(model.Amount) + Convert.ToDecimal(fees)),
                    EFinance_Fees = fees.ToString(),
                    CardAmount = Convert.ToString(Convert.ToDecimal(model.Amount)),
                    Request_id_inquiry = paymentId.ToString(),
                    Message = "عملية ناجحة",
                    Code = "200",
                    Invoices = xx,
                    Mobile = model.Mobile,
                    EPay_Bill_Record_ID = model.TransactionID
                };

                L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, ((int)LogTypeID.MyRequestInquire));
                L.Exeucte();

            }
            else
            {
                log_in.Code = "-1";
                log_in.Message = "خطا عام";

            }

            return log_in;
        }

        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinancePayment Payment([FromBody] Efinance_Card_paymentlast model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            model.Mobile = string.IsNullOrEmpty(model.Mobile) ? "0128" + GetData.GenerateRandomNumeric(7).ToString() : model.Mobile;
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string BillerTypeCode = model.BillerID;// model.BillerTypeCode;"5001";//
            string BillerId = "164"; //model.BillerID;//
            string TransactionId = "";
            int status = 4;
            int NewRequestId = 0;
            var log_in = new ElectricityCardEfinancePayment();
            string result = "";
            string PaymentURLAddress = "";
            string paymentRefInfo = model.PaymentRefInfo;
            string cancelURLAddress = string.Empty;
            string ProviderResponse2 = null;
            ElectricityCardEfinance electricityCardFawry2 = null;
            decimal amt = 0;
            decimal fees = 0;

            try
            {
                // 1. التحقق من صحة المعرف قبل التحويل
                if (string.IsNullOrWhiteSpace(model.EPay_Bill_Record_ID)  )
                {
                    throw new Exception($"EPay_Bill_Record_ID is invalid or null: '{model.EPay_Bill_Record_ID}'");
                }

                // 2. جلب الرد من الداتابيز
                ProviderResponse2 = DB_Log.GetLog(Convert.ToInt32(model.EPay_Bill_Record_ID), 2);
                if (string.IsNullOrWhiteSpace(ProviderResponse2))
                {
                    throw new Exception($"ProviderResponse2 returned empty/null for RecordID: {Convert.ToInt32(model.EPay_Bill_Record_ID)}");
                }

                // 3. فك التشفير للـ JSON
                electricityCardFawry2 = JsonConvert.DeserializeObject<ElectricityCardEfinance>(ProviderResponse2);

                // 4. تحويل المبلغ وحساب الرسوم
                amt = decimal.Parse(model.EfinancePaymentAmt);
                fees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.PrePaidElectricity, amt);
            }
            catch (Exception ex)
            {
                var filePath = @"C:\DB\sohola-cairochamb.txt";
                var errorLog = $"{Environment.NewLine}=== [EXCEPTION OCCURRED: {DateTime.Now:yyyy-MM-dd HH:mm:ss}] ===" +
                               $"{Environment.NewLine}Message: {ex.Message}" +
                               $"{Environment.NewLine}EPay_Bill_Record_ID: {model.EPay_Bill_Record_ID}" +
                               $"{Environment.NewLine}EfinancePaymentAmt: {model.EfinancePaymentAmt}" +
                               $"{Environment.NewLine}ProviderResponse2 Raw: {ProviderResponse2}" +
                               $"{Environment.NewLine}StackTrace: {ex.StackTrace}" +
                               $"{Environment.NewLine}======================================================={Environment.NewLine}";

                File.AppendAllText(filePath, errorLog);

                // هنا تقدر تعمل return برسالة خطأ أو throw على حسب مسار العمل عندك
                // throw;
            }
            Guid newGuid = Guid.NewGuid();
            // string PaymentrequestID = newGuid.ToString();
            string PaymentrequestID = electricityCardFawry2.AsyncRequestId;
            if (string.IsNullOrWhiteSpace(PaymentrequestID))
            {
                var filePath = @"C:\DB\sohola-cairochamb.txt";
                var logText = $"{Environment.NewLine}--- [NULL ASYNC_ID DETECTED: {DateTime.Now:yyyy-MM-dd HH:mm:ss}] ---" +
                              $"{Environment.NewLine}EPay_Bill_Record_ID: {model.EPay_Bill_Record_ID}" +
                              $"{Environment.NewLine}ProviderResponse2 Raw>>> {ProviderResponse2}" +
                              $"{Environment.NewLine}-------------------------------------------------------";

                File.AppendAllText(filePath, logText);
            }
            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServiceID, 1);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServiceID, 0, model.BillerID));

                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                        decimal TotalAmount = Convert.ToDecimal(model.EfinancePaymentAmt) + fees;

                        if (TotalAmount <= cBalance)
                        {
                            int brn = 0;
                            string description = string.Empty;
                            int ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, brn, DenominationId, int.Parse(UserId.ToString()));
                            model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(UserId.ToString()), DenominationId);

                            NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), ServiceID, float.Parse(model.EfinancePaymentAmt), model.BillingAccount, LoginedUser.ChannelIdentifier);
                            // PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/ElectricityPayment");
                            PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/ElectricityPayment");
                            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });

                            var httpRequest = (HttpWebRequest)WebRequest.Create(PaymentURLAddress);
                            httpRequest.ContentType = "application/json";
                            httpRequest.Method = "POST";
                            httpRequest.Timeout = 180000;
                            ElectricityPaymentInputDTO electricityPaymentInputDTO = new ElectricityPaymentInputDTO()
                            {
                                serial = LoginedUser.ChannelIdentifier,
                                mobile = model.Mobile,
                                billrefinfo = paymentRefInfo, //"f61b92e8-6c0d-4fe1-8fc7-08d93dceb761",//paymentRefInfo,
                                billerId = "164", //"100",//model.BillerID,//
                                billerTypeCode = model.BillerID,//"599",//,model.BillerTypeCode"5001",// 
                                amount = amt.ToString(),
                                requestId = PaymentrequestID, // "78219e72-750e-4d4a-a891-c8c0ab12c842",,
                                billingAcct = model.BillingAccount,//"4CF16A2069C436010E0E",//,
                                vendorIdentifier = model.vendorIdentifier,// ,//,
                                sectorIdentifier = model.sectorIdentifier, //"0",//
                                meterIdentifier = model.meterIdentifier,//"0",
                                paymentId = model.Request_id_inquiry, //"CD214011129"
                            };

                            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(electricityPaymentInputDTO);
                                streamWriter.Write(json);
                            }

                            HttpStatusCode statusCode;
                            var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                            statusCode = httpResponse.StatusCode;
                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                result = streamReader.ReadToEnd();

                                if (string.IsNullOrEmpty(result))
                                {
                                    log_in.Code = "-1";
                                    log_in.Message = "العملية الغيت";
                                    return log_in;
                                }
                                L = new Logging(JsonConvert.SerializeObject(result), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (statusCode.ToString() == "OK")
                                {
                                    var payment = new JavaScriptSerializer().Deserialize<ElectricityPaymentResRoot>(result);

                                    if (payment != null && payment.Response.PaySvcRs.Status.StatusCode == 200)
                                    {
                                        newGuid = Guid.NewGuid();
                                        string cancelRequestID = newGuid.ToString();
                                        cancelURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/ElectricityCancel?BillerId=" + BillerId +
                                       "&billingAcct=" + model.BillingAccount +
                                       "&PosSerialNumber=" + LoginedUser.ChannelIdentifier + "&RequestId=" +
                                       cancelRequestID + "&mobile=" + model.Mobile +
                                         "&billRefInfo=" + model.PaymentRefInfo + "&vendorIdentifier=" +
                                       model.vendorIdentifier + "&sectorIdentifier=" +
                                       model.sectorIdentifier + "&meterIdentifier=" +
                                       model.meterIdentifier + "&amount=" + amt + "&billerTypeCode=" + BillerTypeCode + "&paymentId=" + model.Request_id_inquiry);

                                        if (string.IsNullOrEmpty(payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtInfo.ExtraBillInfo)
                                          || string.IsNullOrEmpty(payment.Response.PaySvcRs.MsgRqHdr.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "CardMetadata").Value))
                                        {
                                            int chargeQueue = Convert.ToInt32(
                                           DB.ExecuteScalar(ConnectionString2, "AddChargeQueue", CenterID, UserId,
                                          JsonConvert.SerializeObject(model), JsonConvert.SerializeObject(result), PaymentURLAddress, cancelURLAddress, DateTime.Now.ToString(), model.Request_id_inquiry, Convert.ToDecimal(log_in.TotalWithAddedMoney), 0));

                                            // cancel
                                            int cancelResult = CancelPayment(model.Request_id_inquiry);
                                            log_in.Code = "-1";
                                            log_in.Message = "العملية الغيت";
                                            return log_in;
                                        }
                                        string ProviderResponse = DB_Log.GetLog(Convert.ToInt32(model.EPay_Bill_Record_ID), 2);
                                        var electricityCardFawry = JsonConvert.DeserializeObject<ElectricityCardEfinance>(ProviderResponse);

                                        log_in = new ElectricityCardEfinancePayment()
                                        {
                                            AddedMoney = fees.ToString(),
                                            AddedTime = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt"),
                                            BillingAccount = model.BillingAccount,
                                            Code = "200",
                                            Message = "عمليه ناجحه",
                                            ProviderPaymentID = payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(), //model.Request_id_inquiry,
                                            Total_Amount = amt.ToString(),
                                            TransactionId = payment.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),//model.Request_id_inquiry,
                                            Account_number = "",
                                            TotalWithAddedMoney = (amt + fees).ToString(),
                                            Bill_Number = model.Bill_Number_val,
                                            MomknPaymentId = "",
                                            CenterID = CenterID,
                                            UserId = UserId.ToString(),
                                            Request_id_payment = model.Request_id_inquiry, //pmtid,
                                            CardData = payment.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal?.FirstOrDefault().PmtInfo?.BillEncryptInfo?.ToString(), // card meta data/buffer ---------------------------------------------
                                            PaymentRefInfo = model.PaymentRefInfo,
                                            CardMetaData = payment.Response?.PaySvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "CardMetadata")?.Value.ToString(),
                                            AccountName = electricityCardFawry.Description.Replace(";", Environment.NewLine) + ";" + payment.Response.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtInfo?.ExtraBillInfo,
                                            EPay_Bill_Record_ID = payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString()
                                            ,
                                            Invoice_num = payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtInfo.ExtraBillInfo.ToString()
                                        };
                                    }
                                    else
                                    {
                                        log_in.Code = "-1";
                                        log_in.Message = payment.Response.PaySvcRs?.Status?.StatusDesc + " " +
                                            payment.Response.PaySvcRs?.Status?.StatusCode;
                                        if (string.IsNullOrEmpty(log_in.Message))
                                            log_in.Message = "خطا عام";
                                    }
                                }

                                if (log_in.Code == "200")
                                {
                                    description = log_in.AccountName;
                                    int DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "PrepaidCardOnLine_sendMagic", LoginedUser.AccountID, log_in.TotalWithAddedMoney, UserId, model.BillingAccount, ServiceID, TotalAmount, fees, string.Empty, description, log_in.TransactionId).ToString());

                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), TotalAmount, decimal.Parse(model.EfinancePaymentAmt), decimal.Parse(log_in.AddedMoney), 0, DenominationId.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    log_in.Invoice_num = DepositeId.ToString();

                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(model.EfinancePaymentAmt));
                                    commission.Exeucte();
                                    status = 2;
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", status, UserId);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                    newGuid = Guid.NewGuid();
                                    string cancelRequestID = newGuid.ToString();

                                    cancelURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/ElectricityCancel?BillerId=" + BillerId +
                                    "&billingAcct=" + model.BillingAccount +
                                    "&PosSerialNumber=" + LoginedUser.ChannelIdentifier + "&RequestId=" +
                                    cancelRequestID + "&mobile=" + model.Mobile +
                                      "&billRefInfo=" + model.PaymentRefInfo + "&vendorIdentifier=" +
                                    model.vendorIdentifier + "&sectorIdentifier=" +
                                    model.sectorIdentifier + "&meterIdentifier=" +
                                    model.meterIdentifier + "&amount=" + amt + "&billerTypeCode=" + BillerTypeCode + "&paymentId=" + model.Request_id_inquiry);
                                    log_in.ProviderFooter = "powered by fawry";
                                    DateTime chargeDate = DateTime.Now;
                                    int chargeQueue = Convert.ToInt32(
                                     DB.ExecuteScalar(ConnectionString2, "AddChargeQueue", CenterID, UserId,
                                   JsonConvert.SerializeObject(model), JsonConvert.SerializeObject(result), PaymentURLAddress, cancelURLAddress, chargeDate.ToString(), model.Request_id_inquiry, Convert.ToDecimal(log_in.TotalWithAddedMoney), DepositeId));
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                                    status = 3;
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, status, int.Parse(UserId.ToString()));
                                }

                                L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                                L.Exeucte();
                            }
                        }

                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                            log_in.BillingAccount = model.BillingAccount;
                        }
                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                }
            }

            catch (WebException e)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

            }

            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

            return log_in;
        }

        [HttpPost]
        public ElectricityCardEfinancePayment Cancel([FromBody] Efinance_Card_paymentlast model)
        {
            ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();
            string CenterID = model.CenterID;
            //Payment Log ID
            string request_id_inquiry = model.Request_id_inquiry;

            string CardType = model.CardType;
            string billingAccount = model.BillingAccount;//"4CF16A2069C436010E0E"; 
            string BillerID = model.BillerID;
            string paymentRefInfo = model.PaymentRefInfo;

            var PmtID = model.PmtID ?? model.Request_id_inquiry;

            try
            {
                var cancelResponse = CancelPayment(PmtID);

                log_in.UserId = UserId.ToString();
                log_in.CenterID = CenterID;

                Cancelation C = new Cancelation();
                C.AccountNumber = billingAccount;
                C.BillingAccount = billingAccount;
                C.CardType = CardType;
                C.PaymentRefInfo = paymentRefInfo;
                C.RequestIdInquiry = request_id_inquiry;
                C.ServiceId = BillerID;
                C.ServId = ServiceID;
                C.UserId = UserId;
                C.CenterId = CenterID;
                C.PaymentHostTransactionId = model.HostTransactionId;

                log_in.Code = cancelResponse.ToString();
                if (log_in.Code == "200")
                    log_in.Message = "فشلت العملية وتم استرداد القيمة";
                else if (log_in.Code == "-206")
                    log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                else if (log_in.Code == "-205")
                    log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                else if (log_in.Code == "-207")
                    log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                else if (log_in.Code == "-208")
                    log_in.Message = " يوجد طلب إلغاء سابقاً " + request_id_inquiry;
                else
                {
                    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    log_in.Code = "-203";
                    log_in.BillingAccount = billingAccount;
                }
            }
            catch (WebException e)
            {

                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        log_in.Code = (httpResponse.StatusCode.ToString()).ToString();
                        log_in.Message = GetData.SetMessage(e.Message, ServiceID);
                    }
                }
                else
                {
                    log_in.Message = e.Message;

                    log_in.Code = "-203";
                }
            }
            return log_in;

        }
        [HttpPost]
        [Tokenization]
        public MainResponse Confirm(/*[FromBody] Authentication Model,*/ string paymentId, string Language = "ar")
        {
            MainResponse M = new Models.MainResponse();
            try
            {
                var insert = DB.ExecuteScalar(ConnectionString2, "AddCardConfirm", paymentId, 3, DateTime.Now);
                var query = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "delete from CardQueue where PaymentId = " + "'" + paymentId + "'");

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                M.Message = DtMsg.Rows[0][1].ToString();
                M.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            }
            catch
            {
                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\cancelelecException.txt";
                sb.Append(Environment.NewLine + " CancelCatch>>> " + paymentId);
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();
                var cancelResponse = CancelPayment(paymentId);
                //   DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                M.Message = "خطأ عام";
                M.Code = cancelResponse;
            }
            return M;
        }

        public int CancelPayment(string paymentId)
        {
            LogToFile($"Start CancelPayment for PaymentId: {paymentId}");

            try
            {
                // ===============================
                // Step 1: Fetch CancelURL
                // ===============================
                LogToFile($"Step 1: Fetching CancelURL for PaymentId: {paymentId}");
                string cancelURL = string.Empty;
                try
                {
                    cancelURL = DB.ExecuteScalar(
                        ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                        CommandType.Text,
                        "SELECT CancelURL FROM CardQueue where PaymentId = @paymentId",
                        new SqlParameter("@paymentId", paymentId)
                    )?.ToString();
                    LogToFile($"Step 1: CancelURL = {cancelURL}");
                }
                catch (Exception ex)
                {
                    LogToFile($"ERROR Step 1: {ex.Message}");
                    return -1;
                }

                if (string.IsNullOrEmpty(cancelURL))
                {
                    LogToFile($"Step 1: CancelURL is null or empty");
                    return -1;
                }

                // ===============================
                // Step 2: Send cancellation request
                // ===============================
                LogToFile($"Step 2: Sending cancellation request");
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                string result = string.Empty;
                HttpStatusCode httpStatusCode = HttpStatusCode.OK;

                try
                {
                    var http = (HttpWebRequest)WebRequest.Create(new Uri(cancelURL));
                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = 180000;
                    http.ContentLength = 0;

                    using (var httpResponse = (HttpWebResponse)http.GetResponse())
                    {
                        httpStatusCode = httpResponse.StatusCode;
                        LogToFile($"Step 2: HTTP StatusCode = {httpStatusCode}");

                        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            result = streamReader.ReadToEnd();
                            LogToFile($"Step 2: Response Body = {result}");
                        }
                    }
                }
                catch (WebException webEx)
                {
                    LogToFile($"ERROR WebException: {webEx.Message} | Status: {webEx.Status}");

                    // لو في 500 Internal Server Error أو Timeout
                    // هنعمل Refund احتياطي لأن العملية مش واضحة
                    LogToFile($"Step 2: WebException - Performing refund just in case");
                    PerformRefund(paymentId);
                    removeQueue(paymentId);
                    return -1;
                }
                catch (Exception ex)
                {
                    LogToFile($"ERROR Step 2: {ex.Message}");
                    PerformRefund(paymentId);
                    removeQueue(paymentId);
                    return -1;
                }

                // ===============================
                // Step 3: Deserialize and check response
                // ===============================
                LogToFile($"Step 3: Deserializing response");
                ElectricityCancelResRoot cancel = null;

                try
                {
                    cancel = new JavaScriptSerializer().Deserialize<ElectricityCancelResRoot>(result);
                }
                catch (Exception ex)
                {
                    LogToFile($"ERROR Step 3: {ex.Message}");
                    // لو الـ Response مش JSON صحيح، نعمل Refund احتياطي
                    PerformRefund(paymentId);
                    removeQueue(paymentId);
                    return -1;
                }

                if (cancel?.Response?.PaySvcRs?.Status == null)
                {
                    LogToFile($"Step 3: Response structure is null");
                    PerformRefund(paymentId);
                    removeQueue(paymentId);
                    return -1;
                }

                string responseStatusCode = cancel.Response.PaySvcRs.Status.StatusCode;
                string statusDesc = cancel.Response.PaySvcRs.Status.StatusDesc;
                LogToFile($"Step 3: Response StatusCode = {responseStatusCode}, StatusDesc = {statusDesc}");

                // ===============================
                // Step 4: Handle based on Response StatusCode
                // ===============================

                // **حالة النجاح**
                if (responseStatusCode == "200" || responseStatusCode == "2602")
                {
                    LogToFile($"Step 4: Success - Performing refund");
                    PerformRefund(paymentId);
                    removeQueue(paymentId);
                    return int.Parse(responseStatusCode);
                }

                // **حالة "لا توجد بيانات" - العملية مش موجودة أصلاً**
                else if (responseStatusCode == "26" && statusDesc.Contains("لا توجد بيانات"))
                {
                    LogToFile($"Step 4: Payment not found - No refund needed");
                    removeQueue(paymentId);
                    return int.Parse(responseStatusCode);
                }

                // **حالات فشل تانية - نعمل Refund احتياطي**
                else if (responseStatusCode == "26" || responseStatusCode == "99" || responseStatusCode == "500")
                {
                    LogToFile($"Step 4: Failure with code {responseStatusCode} - Performing refund");
                    PerformRefund(paymentId);
                    removeQueue(paymentId);
                    return int.Parse(responseStatusCode);
                }

                // **أي حالة غير متوقعة**
                else
                {
                    LogToFile($"Step 4: Unknown status code {responseStatusCode} - Performing refund just in case");
                    PerformRefund(paymentId);
                    removeQueue(paymentId);
                    return int.Parse(responseStatusCode);
                }
            }
            catch (Exception ex)
            {
                LogToFile($"ERROR Outer: {ex.Message} | StackTrace: {ex.StackTrace}");
                return -1;
            }
        }

        // ===============================
        // دالة منفصلة لعملية الـ Refund
        // ===============================
        private void PerformRefund(string paymentId)
        {
            try
            {
                LogToFile($"PerformRefund: Starting for PaymentId: {paymentId}");

                // جلب البيانات المطلوبة
                int centerId = Convert.ToInt32(DB.ExecuteScalar(
                    ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                    CommandType.Text,
                    "SELECT CenterId FROM CardQueue where PaymentId = @paymentId",
                    new SqlParameter("@paymentId", paymentId)
                ));

                string invoiceId = DB.ExecuteScalar(
                    ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                    CommandType.Text,
                    "select InvoiceId from CardQueue where PaymentId = @paymentId",
                    new SqlParameter("@paymentId", paymentId)
                )?.ToString();

                decimal amount = Convert.ToDecimal(DB.ExecuteScalar(
                    ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                    CommandType.Text,
                    "SELECT Amount FROM CardQueue where PaymentId = @paymentId",
                    new SqlParameter("@paymentId", paymentId)
                ));

                decimal income = 0.5m;
                int Qty = 1;

                if (amount != 0)
                {
                    var finalAmount = amount - income;
                    LogToFile($"PerformRefund: Amount={amount}, Income={income}, FinalAmount={finalAmount}");

                    // تأكد من عدد المعاملات في الإجراء المخزن
                    int refund = Convert.ToInt32(DB.ExecuteScalar(
                        ConnectionString2,
                        "insertRefundTBLPortal",
                        new object[] { centerId, "", finalAmount , invoiceId }
                    ));
                    LogToFile($"PerformRefund: insertRefundTBLPortal returned: {refund}");

                    string currentDate = DateTime.Now.ToString("d-M-yyyy");

                    // محاولة جلب providerTransactionId
                    string providerTransactionId = string.Empty;
                    if (!string.IsNullOrEmpty(invoiceId))
                    {
                        try
                        {
                            var result = DB.ExecuteScalar(
                                ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                CommandType.Text,
                                "SELECT top 1 providertransactionId FROM Balance nolock where invid = @invoiceId and providerid = 6 order by 1 desc",
                                new SqlParameter("@invoiceId", invoiceId)
                            );
                            if (result != null)
                            {
                                providerTransactionId = result.ToString();
                                invoiceId = providerTransactionId;
                            }
                        }
                        catch (Exception ex)
                        {
                            LogToFile($"PerformRefund: Error getting providerTransactionId: {ex.Message}");
                        }
                    }

                    string Description = $"رد حركة شحن كارت كهرباء يوم | AUTO_REFUND {currentDate} عدد: {Qty} رقم عملية: {invoiceId} بقيمة ({amount}) مع خصم العمولة ({income}) رد حركات فاشلة";
                    LogToFile($"PerformRefund: Description = {Description}");

                    // تأكد من عدد المعاملات في الإجراء المخزن
                    int refundfinal = Convert.ToInt32(DB.ExecuteScalar(
                        ConnectionString2,
                        "RefundFailedTrandactions",
                        new object[] { Description }
                    ));
                    LogToFile($"PerformRefund: RefundFailedTrandactions returned: {refundfinal}");
                }
                else
                {
                    LogToFile($"PerformRefund: Amount is zero, skipping refund");
                }
            }
            catch (Exception ex)
            {
                LogToFile($"ERROR PerformRefund: {ex.Message} | StackTrace: {ex.StackTrace}");
                // لا نرمي الاستثناء عشان العملية تكمل
            }
        }

        private void LogToFile(string message)
        {
            try
            {
                var filePath = @"C:\DB\refund_detailed.txt";
                File.AppendAllText(filePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {message}{Environment.NewLine}");
            }
            catch { }
        }
        public void removeQueue(string paymentId)
        {
            try
            {
                var query = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "delete from CardQueue where PaymentId = " + "'" + paymentId + "'");
                var query2 = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update  CardHistory set IsSuccess = " + 0 + "where PaymentId = " + "'" + paymentId + "'"); // 0 failed trans and was canceled
            }
            catch (Exception e)
            {
                throw e;
            }
        }


    }
}