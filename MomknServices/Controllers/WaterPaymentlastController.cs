using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;

namespace MomknServices.Controllers
{
    public class WaterPaymentlastController : ApiController
    {
        Denomination D;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 204, DenominationId = 0, UserId = 0, request_id = 0;
        string[] PSC = new string[4];
        electricityEfinance log_in = new electricityEfinance();
        DataTable DtMsg;
        IAccountsApi api;
        electricityEfinance fawryResult = null;

        public WaterPaymentlastController()
        {

            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);

        }

        private AccountInformation get_account_info(string request_id_inquiry)
        {
            AccountInformation Account_info = new AccountInformation();
            try
            {


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));

                Account_info.AccountName = myDataSet.Tables[0].Rows[0]["AccountName"].ToString();
                Account_info.Address = myDataSet.Tables[0].Rows[0]["Address"].ToString();

            }
            catch (System.Exception)
            {

            }

            return Account_info;
        }



        [HttpPost]
        [Tokenization]
        public electricityEfinance WaterPaymentlast([FromBody] Efinance_paymentlast model)
        {
            int deduct = 0;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string account_number = model.account_number;
            string Amount_val = model.Amount_val;
            string AccountName = model.AccountName;
            string Address = model.Address;
            string Due_Date = model.Due_Date;
            string Bills_Count = model.Bills_Count;
            string ePay_Bill_Record_ID = model.ePay_Bill_Record_ID;
            string Bill_Number_val = model.Bill_Number_val;
            string Default_Amount = model.Default_Amount;
            string EFinance_Fees = model.EFinance_Fees;
            string service_id = model.service_id;
            string request_id_inquiry = model.request_id_inquiry.Split('|')[1];
            string requestId = model.request_id_inquiry.Split('|')[0];
            string paymentRefInfo = model.paymentRefInfo;
            string billingAccount = model.billingAccount;

            string network_id = model.network_id;
            string mobile_no = model.mobile_no;

            int NewRequestId = 0;
            string TransactionId = "", paymentAmounts_ = "";

            int RequestStatus = 1;

            decimal added_money = 0;
            string msg = "", feesAmounts_ = "";

            decimal Amount = 0;
            int DepositeId = 0;
            decimal total_inv;
            object sumObject = 0;

            try
            {
                AccountInformation Account_info = new AccountInformation();
                Account_info = get_account_info(requestId);

                D = DB_Denomination.GetDenominationsDetails(ServId, 0, service_id);
                Denomination Deno = DB_Denomination.GetDenominationsDetailsCustom(D.ID);

                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                if (DenominationId != 0)
                {
                    try
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = CenterID;

                        //Amount = Single.Parse(Amount_val.ToString());
                        DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(requestId));
                        Amount = decimal.Parse(myDataSet_electricity.Tables[0].Rows[0]["amount"].ToString());
                        Amount_val = Amount.ToString();
                        total_inv = Amount + added_money;
                        paymentAmounts_ = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["paymentAmounts"]);
                        feesAmounts_ = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["feesAmounts"]);

                        if (paymentAmounts_ != "0")
                        {
                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                            if (Amount < 1)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Account_number = account_number;
                                log_in.Request_id_payment = request_id_inquiry.ToString();
                            }

                            else
                            {
                                if (total_inv <= cBalance)
                                {
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                                  140, account_number));

                                    if (DepositeId == 0)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, (float)Amount, billingAccount, LoginedUser.ChannelIdentifier);
                                        model.request_id_inquiry = request_id_inquiry;
                                        model.Due_Date = DateTime.Now.ToString();

                                        string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];
                                        if (Deno.Partner == 6) // fawry sharqya water
                                        {
                                            fawryResult = FawryPayment(model, LoginedUser, Deno.NameAr);
                                        }
                                        else if(Deno.Partner==2)
                                        {
                                            send_invoice(model);
                                        }
                                        else if (isBeeService == "1" && service_id != "99045")
                                        {
                                            model.paymentRefInfo = NewRequestId.ToString();
                                            Beesend_invoice(model);
                                        }
                                        else
                                        {
                                            send_invoice(model);
                                        }
                                        if (log_in.Code == "200")
                                        {
                                            try
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Water_egypt_sendMagic",
                                                                                 service_id, account_number, AccountName,
                                                                                 "", Due_Date, decimal.Parse(log_in.Total_Amount), decimal.Parse(log_in.AddedMoney), 1,
                                                                                 UserId, msg, msg, model.billingAccount, msg.ToString(), "", log_in.Invoice_num));


                                                deduct = 1;
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;

                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                      ServId, UserId));

                                                log_in.Invoice_num = DepositeId.ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), Amount +
                                                                 added_money, Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                            }

                                            catch (System.Exception ex)
                                            {
                                                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":account_number:" + account_number + ":Amount_val:" + Amount_val + ":AccountName:" + AccountName + ":Address:" + Address + ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount + ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id + ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo + ":billingAccount:" + billingAccount + " :result:" + ex.Message + ": amount:" + Amount + "added_money:" + added_money + "total_inv" + total_inv + " response: " + ex.Message;


                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, request_id);
                                                if (deduct != 1)
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Water_egypt_sendMagic",
                                                                                   service_id, account_number, "",
                                                                                   "", "", Amount, decimal.Parse(log_in.AddedMoney), 1,
                                                                                   UserId, ex.Message, ex.Message, null, ex.Message.ToString(), "", string.Empty));


                                                RequestStatus = 4;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;
                                                log_in.Request_id_payment = log_in.Request_id_payment.ToString();
                                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                                log_in.Invoice_num = "001001";
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                added_money), Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();

                                            }




                                        }
                                        else
                                        {


                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", log_in.Message, request_id);


                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                            log_in.Account_number = account_number;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                        log_in.Account_number = account_number;
                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                    log_in.Account_number = account_number;
                                }
                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);

                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                        log_in.Account_number = account_number;


                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    log_in.Account_number = account_number;
                }

            }
            catch (WebException e)
            {

                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {


                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":account_number:" + account_number + ":Amount_val:" + Amount_val + ":AccountName:" + AccountName + ":Address:" + Address + ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount + ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id + ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo + ":billingAccount:" + billingAccount;

                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", msg, int.Parse(request_id_inquiry));
            }

            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            log_in.TransactionId = TransactionId;
            return log_in;

        }

        private electricityEfinance FawryPayment(Efinance_paymentlast paymentRequest, UserData LoginedUser , string BTC)
        {
            string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);

            try
            {
                Guid newGuid = Guid.NewGuid();
                string requestID = newGuid.ToString();

                //int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", paymentRequest.service_id).ToString());
                //decimal Fees = GetServiceCharge(newServiceID, double.Parse(paymentRequest.Default_Amount));
                //paymentRequest.service_id = newServiceID.ToString();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = requestID,
                    billerRefInfo = paymentRequest.ePay_Bill_Record_ID,
                    asyncRequestId = paymentRequest.Address,
                    billTypeCode = BTC,
                    posSerial = LoginedUser.ChannelIdentifier,
                    amount = paymentRequest.Default_Amount,
                    billingAcct = paymentRequest.account_number,
                    extraBillingAcct = "",
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {
                        log_in = new electricityEfinance()
                        {
                            Account_number = paymentRequest.account_number,
                            AccountName = paymentRequest.AccountName,
                            Address = paymentRequest.Address,
                            Due_Date = DateTime.Now.ToShortDateString(),
                            Bills_Count = "1",
                            AddedMoney = paymentRequest.EFinance_Fees,
                            AddedTime = DateTime.Now.ToString(),
                            Amount = paymentRequest.Default_Amount,
                            Default_Amount = paymentRequest.Default_Amount,
                            billingAccount = paymentRequest.account_number,
                            Code = "200",
                            EFinance_Fees = paymentRequest.EFinance_Fees,
                            EPay_Bill_Record_ID = paymentRequest.ePay_Bill_Record_ID,
                            Invoice_num = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),
                            Message = "عملية ناجحة",
                            Request_id_inquiry = request_id.ToString(),
                            Request_id_payment = request_id.ToString(),
                            totalWithAddedMoney = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                            Total_Amount = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                            TransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString()
                        };
                    }
                    else
                    {
                        log_in.Code = "-1";
                    }
                }
            }

            catch (System.Exception ex)
            {
                log_in = new electricityEfinance()
                {
                    Account_number = paymentRequest.account_number,
                    AccountName = paymentRequest.AccountName,
                    Address = paymentRequest.Address,
                    Due_Date = DateTime.Now.ToShortDateString(),
                    Bills_Count = "1",
                    AddedMoney = paymentRequest.EFinance_Fees,
                    AddedTime = DateTime.Now.ToString(),
                    Amount = paymentRequest.Default_Amount,
                    Default_Amount = paymentRequest.Default_Amount,
                    billingAccount = paymentRequest.account_number,
                    Code = "200",
                    EFinance_Fees = paymentRequest.EFinance_Fees,
                    EPay_Bill_Record_ID = paymentRequest.ePay_Bill_Record_ID,
                    Invoice_num = paymentId,
                    Message = "عملية ناجحة",
                    Request_id_inquiry = request_id.ToString(),
                    Request_id_payment = request_id.ToString(),
                    totalWithAddedMoney = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                    Total_Amount = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                    TransactionId = paymentId
                };
                return log_in;
            }

            return log_in;
        }


        private electricityEfinance Beesend_invoice(Efinance_paymentlast paymentRequest)
        {
            try
            {
                //in momkn 99007 is the service id 
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", paymentRequest.service_id).ToString());
                decimal Fees = GetServiceCharge(newServiceID, double.Parse(paymentRequest.Default_Amount));
                paymentRequest.service_id = newServiceID.ToString();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/BeeWater/WaterPaymentlast");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(paymentRequest);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    TransactionPaymentRequestOutputDTO dataModel = new TransactionPaymentRequestOutputDTO();
                    dataModel = JsonConvert.DeserializeObject<TransactionPaymentRequestOutputDTO>(response);
                    log_in = new electricityEfinance()
                    {
                        Account_number = paymentRequest.account_number,
                        AccountName = dataModel.data?.details_list?.Count > 0 ? string.Join(",",
                                    dataModel.data.details_list.FirstOrDefault()
                                    .Select(x => new
                                    {
                                        desc = x.key.Replace("customer_id", "رقم العميل")
                                                    .Replace("customer_name", "اسم العميل")
                                                    .Replace("customer_address", "العنوان")
                                                    .Replace("total_unpaid_amount", "المتبقي")
                                                    .Replace("esdar_month", "شهر")
                                                    .Replace("esdar_year", "سنة") + ": " + x.value + Environment.NewLine
                                    })
                                    .Select(x => x.desc)) : "عملية ناجحة",
                        Address = paymentRequest.Address,
                        Due_Date = DateTime.Now.ToShortDateString(),
                        Bill_Number = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Bills_Count = "1",
                        AddedMoney = Fees.ToString(),
                        AddedTime = DateTime.Now.ToString(),
                        Amount = paymentRequest.Default_Amount,
                        Default_Amount = paymentRequest.Default_Amount,
                        billingAccount = paymentRequest.account_number,
                        Bill_Number_val = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Code = (dataModel.data != null && dataModel.data.status == "SUCCESS" || dataModel.data.status == "IN_PROGRESS") ? "200" : "-1",
                        EFinance_Fees = Fees.ToString(),
                        EPay_Bill_Record_ID = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Invoice_num = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Message = (dataModel.data != null && dataModel.data.status == "SUCCESS" || dataModel.data.status == "IN_PROGRESS") ? "عمليه ناجحه" : "عملية فاشلة",
                        Request_id_inquiry = paymentRequest.paymentRefInfo,
                        Request_id_payment = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        totalWithAddedMoney = (decimal.Parse(paymentRequest.Default_Amount) + Fees).ToString(),
                        Total_Amount = (decimal.Parse(paymentRequest.Default_Amount) + Fees).ToString(),
                        TransactionId = dataModel.data != null ? dataModel.data?.transaction_id : null
                    };
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\waterpost.txt";
                    sb.Append(Environment.NewLine + " Request Payment >> " + new JavaScriptSerializer().Serialize(paymentRequest));
                    sb.Append(Environment.NewLine + " Response Payment >> " + new JavaScriptSerializer().Serialize(log_in));
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        private electricityEfinance send_invoice(Efinance_paymentlast paymentRequest)
        {
            paymentRequest.service_id = paymentRequest.service_id == "99008" ? "99007" : paymentRequest.service_id;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/MomkenWater/WaterPaymentlast");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(paymentRequest);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\waterpost.txt";
                    sb.Append(Environment.NewLine + " Request Payment >> " + new JavaScriptSerializer().Serialize(paymentRequest));
                    sb.Append(Environment.NewLine + " Response Payment >> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);
                    Logging L = new Logging();
                    L = new Logging(response, 403, 6);
                    L.Exeucte();
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        public static decimal GetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
                topupRequest.quantity = 0;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    result = decimal.Parse(response);
                }
            }
            catch (System.Exception ex)
            {
                return 0;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }

    }
}
