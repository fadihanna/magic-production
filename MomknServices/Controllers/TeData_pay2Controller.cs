using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using System.Threading;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using MomknServices.Classes.DAO;
using Newtonsoft.Json;
using MomknServices.IntegerationLayer;

namespace MomknServices.Controllers
{
    public class TeData_pay2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0, ProviderServiceRequestID = 0;
        int ServId = 2;
        //string customer_name = "";
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        string[] PSC = new string[4];
        Logging L = new Logging();

        IAccountsApi api;
        public TeData_pay2Controller()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);

        }
        public static decimal GetServiceCharge(string externalId, int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
                topupRequest.external_id = externalId;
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
        private decimal GetServiceFeesKhdamaty(decimal amount)
        {

            string responseString = "";
            CalculatefeesRequest _CalculatefeesRequest = new CalculatefeesRequest();

            _CalculatefeesRequest.ServiceId = 2;
            _CalculatefeesRequest.Amount = amount;

            string baseAddress = @"http://localhost:8100/api/Khadamaty/CalculateFees";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 60000;

            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(_CalculatefeesRequest).ToString();

                streamWriter.Write(json);
            }

            HttpStatusCode statusCode;
            var httpResponse = (HttpWebResponse)http.GetResponse();
            statusCode = httpResponse.StatusCode;

            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                responseString = streamReader.ReadToEnd();
                CalculateFeesResponseMessage _calculateFeesResponseMessage = new CalculateFeesResponseMessage();
                _calculateFeesResponseMessage = new JavaScriptSerializer().Deserialize<CalculateFeesResponseMessage>(responseString);
                //Logging Client Request

                return _calculateFeesResponseMessage.Fees;
            }

        }

        [HttpGet]
        [Tokenization]
        public TeData TeData_pay2(string Tele_code, string Tele_number, Single Amount, string HostTransactionId = "0", string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            TeData log_in = new TeData();
            ProviderResponse PR = new ProviderResponse();
            int DepositeId = 0, NewRequestId = 0, RequestStatus = 1;




            string Message_code = "-1", responseString = "", TransactionId = "";


            bool valid_WE;


            decimal added_money = 0;


            try
            {
                D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID2", DS.DenominationID, 0).ToString());
                if (D.Partner == 3)
                {
                    added_money = GetServiceCharge("0", newServiceID, Amount);
                }
                else if (D.Partner == 4)
                {
                    added_money = GetServiceFeesKhdamaty(Convert.ToDecimal(Amount));//GetServiceCharge("0", newServiceID, Amount);
                }
                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                if (D.ID != 0)
                {
                    try
                    {

                        Single cBalance = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string Total = "";
                        Total = Amount.ToString();
                        log_in.invoiceTotal = Amount.ToString();
                        if (Amount <= 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                        }

                        else if (Single.Parse(log_in.totalWithAddedMoney) > cBalance)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                        }

                        else if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                        }
                        else if (Amount < float.Parse(D.MinValue.ToString()) || Amount > float.Parse(D.MaxValue.ToString()))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            RequestStatus = 3;
                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                        }

                        else
                        {
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "CheckBillingAccountTransaction", Tele_code + Tele_number, D.ID));

                            if (DepositeId == 0)
                            {
                                NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, Amount, Tele_code + Tele_number, LoginedUser.ChannelIdentifier);
                                valid_WE = Convert.ToBoolean(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "enabled_Service_center", 2, LoginedUser.AccountID));

                                if (valid_WE)
                                {
                                    if (D.Partner == 3)
                                    {
                                        log_in.ServId = 2;
                                        //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", log_in.ServId).ToString();
                                        //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", log_in.ServId, LoginedUser.AccountID, float.Parse(Amount.ToString())).ToString();

                                        log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + (added_money)).ToString();



                                        string customer_name = Tele_code + " " + Tele_number;

                                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Tele_code + Tele_number, null, D.ID, UserId);

                                        //Insert CallBack
                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Tele_code + Tele_number);

                                        string ProviderResponse = DB_Log.GetLog(int.Parse(Tele_number), 5);
                                        var topUpResponse = new JavaScriptSerializer().Deserialize<TopUpResponse>(ProviderResponse);
                                        var res = send_invoice(NewRequestId.ToString(), topUpResponse.inquiry_transaction_id, (Tele_code + Tele_number), Amount.ToString(), added_money.ToString(), topUpResponse.ServiceVersion.ToString(), 4808); //WE_Payment(Tele_code.Remove(0, 1), Tele_number, NewRequestId, (Amount * 100).ToString(), D.ID);


                                        responseString = new JavaScriptSerializer().Serialize(res).ToString();
                                        Boolean isJson = Validates.CheckJSON(responseString);

                                        if (isJson)
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                            JObject o = JObject.Parse(responseString);
                                            if (res.Code == "200")
                                            {

                                                // search about the response of the call back and deserialize it
                                                // CallBackResponse = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ReturnTEData_CallbackResponse]", request_id).ToString();
                                                // if it is json and code 0 it is successful
                                                DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                                if (ds.Tables.Count > 0)
                                                {
                                                    if (ds.Tables[0].Rows.Count > 0)
                                                    {
                                                        if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][1].ToString()))
                                                        {

                                                            if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                            {

                                                                //ReceiptNumber = oo["Transaction"].ToString();
                                                                Message_code = "200";


                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_testMagic]",
                                                                                                Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                 (added_money)
                                                                                                 , 1,
                                                                                                 UserId, customer_name, "", ds.Tables[0].Rows[0][2].ToString(), Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId, res.ProviderTransactionId));
                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);



                                                                log_in.invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                (added_money)), Convert.ToDecimal(Amount), (added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                log_in.returnCode = "200";
                                                                if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                                {
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                                                    RequestStatus = 4;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                }
                                                                else
                                                                {
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                }



                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = ds.Tables[0].Rows[0][2].ToString();

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                                commission.Exeucte();
                                                            }
                                                            else
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, Language);

                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                                            }
                                                        }
                                                        else
                                                        {
                                                            //Check Status
                                                            int Brn = ProviderServiceRequestID;
                                                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                            //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, D.ID + "-" + NewRequestId, Tele_code + Tele_number, ProviderServiceRequestID);



                                                            if (res.Code == "200")
                                                            {
                                                                //JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                                if (res.Code == "200")
                                                                {
                                                                    Message_code = "200";

                                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_testMagic]",
                                                                                                    Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                     (added_money)
                                                                                                     , 1,
                                                                                                     UserId, customer_name, "", ProviderServiceRequestID, Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId, res.ProviderTransactionId));


                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    log_in.invoice_num = DepositeId.ToString();

                                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                    (added_money)), Convert.ToDecimal(Amount), (added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                    log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                                                                    log_in.accountName = customer_name;
                                                                    log_in.phoneNumber = Tele_code + Tele_number;
                                                                    log_in.Tele_code = Tele_code;
                                                                    log_in.Tele_number = Tele_number;
                                                                    log_in.addedmoney = added_money.ToString();
                                                                    log_in.AddedTime = DateTime.Now.ToString();
                                                                    log_in.brn = res.ProviderTransactionId;// CheckTrxnO["providerPaymentId"].ToString();

                                                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                                    commission.Exeucte();
                                                                }
                                                                else
                                                                {
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                    RequestStatus = 3;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                                }

                                                            }
                                                            else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                            {

                                                                Message_code = "200";


                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_test]",
                                                                                                Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                 (added_money)
                                                                                                 , 1,
                                                                                                 UserId, customer_name, "", 0, Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId));


                                                                RequestStatus = 4;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                log_in.invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                 (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);

                                                                //if(PR.StatusCode==720)
                                                                //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));


                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = "0";

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                                commission.Exeucte();
                                                            }

                                                            else
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //Check Status
                                                        int Brn = ProviderServiceRequestID;
                                                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                        PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, D.ID + "-" + NewRequestId, Tele_code + Tele_number, ProviderServiceRequestID);



                                                        if (PR.Code == 200)
                                                        {
                                                            JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                            if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                            {

                                                                Message_code = "200";


                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_test]",
                                                                                                Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                 (added_money)
                                                                                                 , 1,
                                                                                                 UserId, customer_name, "", CheckTrxnO["providerPaymentId"].ToString(), Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId));


                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                log_in.invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = CheckTrxnO["providerPaymentId"].ToString();

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                                commission.Exeucte();
                                                            }
                                                            else
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }

                                                        }
                                                        else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                        {

                                                            Message_code = "200";


                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_test]",
                                                                                            Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                             (added_money)
                                                                                             , 1,
                                                                                             UserId, customer_name, "", 0, Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId));


                                                            RequestStatus = 4;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                            log_in.invoice_num = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                             (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                            //if(PR.StatusCode==720)
                                                            //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                            log_in.Request_id = D.ID + "-" + NewRequestId;

                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);


                                                            log_in.accountName = customer_name;
                                                            log_in.phoneNumber = Tele_code + Tele_number;
                                                            log_in.Tele_code = Tele_code;
                                                            log_in.Tele_number = Tele_number;
                                                            log_in.addedmoney = added_money.ToString();
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.brn = "0";

                                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                            commission.Exeucte();
                                                        }

                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    int Brn = ProviderServiceRequestID;
                                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                    PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, D.ID + "-" + NewRequestId, Tele_code + Tele_number, ProviderServiceRequestID);



                                                    if (res.Code == "200")
                                                    {
                                                        JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                        if (res.Code == "200")
                                                        {

                                                            Message_code = "200";


                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_testMagic]",
                                                                                            Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                             (added_money)
                                                                                             , 1,
                                                                                             UserId, customer_name, "", CheckTrxnO["providerPaymentId"].ToString(), Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId, res.ProviderTransactionId));


                                                            RequestStatus = 2;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            log_in.invoice_num = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                            (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                            log_in.Request_id = D.ID + "-" + NewRequestId;

                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                                                            log_in.accountName = customer_name;
                                                            log_in.phoneNumber = Tele_code + Tele_number;
                                                            log_in.Tele_code = Tele_code;
                                                            log_in.Tele_number = Tele_number;
                                                            log_in.addedmoney = added_money.ToString();
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.brn = CheckTrxnO["providerPaymentId"].ToString();

                                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                            commission.Exeucte();
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }

                                                    }
                                                    else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                    {

                                                        Message_code = "200";


                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_test]",
                                                                                        Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                         (added_money)
                                                                                         , 1,
                                                                                         UserId, customer_name, "", 0, Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId));


                                                        RequestStatus = 4;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                        log_in.invoice_num = DepositeId.ToString();

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                         (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                        //if(PR.StatusCode==720)
                                                        //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                        log_in.Request_id = D.ID + "-" + NewRequestId;

                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);


                                                        log_in.accountName = customer_name;
                                                        log_in.phoneNumber = Tele_code + Tele_number;
                                                        log_in.Tele_code = Tele_code;
                                                        log_in.Tele_number = Tele_number;
                                                        log_in.addedmoney = added_money.ToString();
                                                        log_in.AddedTime = DateTime.Now.ToString();
                                                        log_in.brn = "0";

                                                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                    }

                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                        RequestStatus = 3;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    }
                                                }
                                            }
                                            else
                                            {

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }

                                        }
                                        else if (responseString.Contains("timed out") || String.IsNullOrEmpty(responseString))
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                            Message_code = "200";


                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_test]",
                                                                            Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                            added_money
                                                                             , 1,
                                                                             UserId, customer_name, "", "0", Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId));


                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            log_in.invoice_num = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                           (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();


                                            //if(PR.StatusCode==720)
                                            //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));


                                            log_in.Request_id = D.ID + "-" + NewRequestId;

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);


                                            log_in.accountName = customer_name;
                                            log_in.phoneNumber = Tele_code + Tele_number;
                                            log_in.Tele_code = Tele_code;
                                            log_in.Tele_number = Tele_number;
                                            log_in.addedmoney = added_money.ToString();
                                            log_in.AddedTime = DateTime.Now.ToString();
                                            log_in.brn = "0";

                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                                        }
                                        else
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }
                                    else if (D.Partner == 4)
                                    {
                                        log_in.ServId = 2;
                                        log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + (added_money)).ToString();
                                        string customer_name = Tele_code + " " + Tele_number;

                                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Tele_code + Tele_number, null, D.ID, UserId);
                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Tele_code + Tele_number);
                                        var res = KhadamatyPayment(NewRequestId.ToString(), Tele_code, Tele_number, Amount.ToString(), added_money.ToString(), 4808); //WE_Payment(Tele_code.Remove(0, 1), Tele_number, NewRequestId, (Amount * 100).ToString(), D.ID);//"{\n  \"ServiceId\": 1,\n  \"KHDTransId\": 61129880,\n  \"SenderTransId\": \"202302070622\",\n  \"Consumer\": null,\n  \"PaymentStatus\": null,\n  \"Amount\": 77.5,\n  \"NetAmount\": 78.37,\n  \"Fields\": [],\n  \"Fees\": 3.37,\n  \"ServiceCount\": 0,\n  \"Balance\": 500.0,\n  \"Reciept\": {\n    \"InvoiceId\": 61129880,\n    \"ServiceId\": 1,\n    \"ServiceName\": \"سداد فاتورة التليفون\",\n    \"PmtType\": null,\n    \"ProviderId\": 1,\n    \"ProviderName\": \"المصرية للإتصالات\",\n    \"AgentCode\": 39872,\n    \"AgentName\": null,\n    \"Totalprice\": 77.5,\n    \"Fees\": 3.37,\n    \"AddedTime\": \"2023-02-07T18:50:23.02\",\n    \"ServiceCount\": 1,\n    \"Status\": 3,\n    \"Header\": null,\n    \"InvoiceDescription\": null,\n    \"Footer\": \"اتبرع لمركز اورام الفيوم\",\n    \"Categoryid\": 0,\n    \"Fields\": [\n      {\n        \"SFId\": 46,\n        \"FieldName\": \"كود المحافظة\",\n        \"Value\": \"002\",\n        \"Rank\": 2,\n        \"FieldType\": 3\n      },\n      {\n        \"SFId\": 2,\n        \"FieldName\": \"رقم التليفون\",\n        \"Value\": \"28852602\",\n        \"Rank\": 3,\n        \"FieldType\": 4\n      },\n      {\n        \"SFId\": 21,\n        \"FieldName\": \"فاتورة\",\n        \"Value\": \"202301\",\n        \"Rank\": 5,\n        \"FieldType\": 1\n      }\n    ],\n    \"TotalAmount\": 80.87,\n    \"Date\": \"2023/2/7\",\n    \"Time\": \"18:50\"\n  },\n  \"StatusCode\": 1,\n  \"StatusDescription\": \"Success\"\n}"; //Payment(NewRequestId.ToString(), Tele_code ,Tele_number, Amount.ToString(), added_money.ToString(), 4808); //WE_Payment(Tele_code.Remove(0, 1), Tele_number, NewRequestId, (Amount * 100).ToString(), D.ID);


                                        responseString = new JavaScriptSerializer().Serialize(res).ToString();
                                        PaymentResponseMessage dataModel = JsonConvert.DeserializeObject<PaymentResponseMessage>(res);
                                        Boolean isJson = Validates.CheckJSON(responseString);

                                        if (isJson)
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                            //  JObject o = JObject.Parse(responseString);
                                            if (dataModel.StatusCode == 1)
                                            {
                                                Thread.Sleep(7000);// why???????????????
                                                                   // if it is json and code 0 it is successful
                                                DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                                if (ds.Tables.Count > 0)
                                                {
                                                    if (ds.Tables[0].Rows.Count > 0)
                                                    {
                                                        if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][1].ToString()))
                                                        {

                                                            if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                            {
                                                                Message_code = "200";


                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_testMagic]",
                                                                                                Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                 (added_money)
                                                                                                 , 1,
                                                                                                 UserId, customer_name, "", ds.Tables[0].Rows[0][2].ToString(), Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId, dataModel.KHDTransId));
                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);



                                                                log_in.invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                (added_money)), Convert.ToDecimal(Amount), (added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();


                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                log_in.returnCode = "200";
                                                                if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                                {
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                                                    RequestStatus = 4;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                }
                                                                else
                                                                {
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                }
                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = ds.Tables[0].Rows[0][2].ToString();

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                                commission.Exeucte();
                                                            }
                                                            else
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, Language);

                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                                            }
                                                        }
                                                        else
                                                        {
                                                            //Check Status
                                                            int Brn = ProviderServiceRequestID;
                                                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                            //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, D.ID + "-" + NewRequestId, Tele_code + Tele_number, ProviderServiceRequestID);



                                                            if (dataModel.StatusCode == 1)
                                                            {
                                                                //JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                                if (dataModel.StatusCode == 1)
                                                                {
                                                                    Message_code = "200";

                                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_testMagic]",
                                                                                                    Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                     (added_money)
                                                                                                     , 1,
                                                                                                     UserId, customer_name, "", ProviderServiceRequestID, Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId, dataModel.KHDTransId));

                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    log_in.invoice_num = DepositeId.ToString();

                                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                    (added_money)), Convert.ToDecimal(Amount), (added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                    log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                                                                    log_in.accountName = customer_name;
                                                                    log_in.phoneNumber = Tele_code + Tele_number;
                                                                    log_in.Tele_code = Tele_code;
                                                                    log_in.Tele_number = Tele_number;
                                                                    log_in.addedmoney = added_money.ToString();
                                                                    log_in.AddedTime = DateTime.Now.ToString();
                                                                    log_in.brn = dataModel.KHDTransId.ToString();// CheckTrxnO["providerPaymentId"].ToString();
                                                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                                    commission.Exeucte();
                                                                }
                                                                else
                                                                {
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                    RequestStatus = 3;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                                }

                                                            }
                                                            else
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //Check Status
                                                        int Brn = ProviderServiceRequestID;
                                                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                        PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, D.ID + "-" + NewRequestId, Tele_code + Tele_number, ProviderServiceRequestID);



                                                        if (PR.Code == 200)
                                                        {
                                                            JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                            if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                            {

                                                                Message_code = "200";

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_testMagic]",
                                                                                                Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                 (added_money)
                                                                                                 , 1,
                                                                                                 UserId, customer_name, "", ProviderServiceRequestID, Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId, dataModel.KHDTransId));


                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                log_in.invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = CheckTrxnO["providerPaymentId"].ToString();

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                                commission.Exeucte();
                                                            }
                                                            else
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }

                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    int Brn = ProviderServiceRequestID;
                                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                    PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, D.ID + "-" + NewRequestId, Tele_code + Tele_number, ProviderServiceRequestID);



                                                    if (dataModel.StatusCode == 1)
                                                    {
                                                        JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                        if (dataModel.StatusCode == 1)
                                                        {

                                                            Message_code = "200";


                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Tedata_testMagic]",
                                                                                            Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                             (added_money)
                                                                                             , 1,
                                                                                             UserId, customer_name, "", CheckTrxnO["providerPaymentId"].ToString(), Message_code, responseString, NewRequestId, "WE ADSL", log_in.ServId, dataModel.KHDTransId));


                                                            RequestStatus = 2;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            log_in.invoice_num = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                            (added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                            log_in.Request_id = D.ID + "-" + NewRequestId;

                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                                                            log_in.accountName = customer_name;
                                                            log_in.phoneNumber = Tele_code + Tele_number;
                                                            log_in.Tele_code = Tele_code;
                                                            log_in.Tele_number = Tele_number;
                                                            log_in.addedmoney = added_money.ToString();
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.brn = CheckTrxnO["providerPaymentId"].ToString();

                                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (decimal)Amount);
                                                            commission.Exeucte();
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }

                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                        RequestStatus = 3;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    }
                                                }
                                            }
                                            else
                                            {

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }

                                        }
                                        else
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }



                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        RequestStatus = 3;
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                }

                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


            }
            catch (System.Exception ex)
            {

                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                //}
                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_log_update", responseString, NewRequestId));

                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                , LoginedUser.AccountID, UserId, Tele_code + Tele_number, Amount, "TEDATA Api" + " " + log_in.ServId, responseString, ex.Message.ToString(), NewRequestId.ToString()));




            }

            log_in.message = DtMsg.Rows[0][1].ToString();
            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            log_in.TransactionId = TransactionId;

            return log_in;

        }





        private string Wakty_Inquiry(string Tele_code, string Tele_number)
        {
            string customerName = "";
            try
            {

                var client = new WebClientEx();
                client.Timeout = 180000;
                client.Encoding = Encoding.UTF8;

                var url = "http://wakty.com/webservice/momken_topup/billenquiry/562318/23465/7785/" + Tele_number + "/" + Tele_code.Remove(0, 1) + "/38251487";
                var content = client.DownloadString(url);
                string js_file = content.ToString();

                JObject o = JObject.Parse(js_file);

                if (o["status"].ToString() == "1")
                {
                    string Data = o["data"].ToString();
                    JObject oo = JObject.Parse(Data);
                    customerName = oo["customerName"].ToString();
                }

            }
            catch
            {

            }
            return customerName;
        }
        private string Khadamaty_Inquiry(string Tele_code, string Tele_number)
        {
            string action_result = "";
            string customerName = "";
            khadamatyIntegration TeDataChargeIntegration = new khadamatyIntegration();
            InqFields Code = new InqFields();
            InqFields Number = new InqFields();


            List<InqFields> InquiryFields = new List<InqFields>();

            Code.SFId = 22;
            Code.Value = Tele_code;
            Code.Label = "كود المحافظة";

            Number.SFId = 5;
            Number.Value = Tele_number;
            Number.Label = "تليفون الخدمة";

            InquiryFields.Add(Number);
            InquiryFields.Add(Code);


            TeDataChargeIntegration.serviceId = 2;

            TeDataChargeIntegration.inqFields = InquiryFields;

            action_result = TeDataChargeIntegration.Inquiry();
            JObject o = JObject.Parse(action_result);
            var list = new JavaScriptSerializer().Deserialize<List<BillInfo>>(o["BillInfo"].ToString());

            if (o["StatusCode"].ToString() == "1" && list.Count != 0)
            {



                foreach (var kv in list)
                {

                    if (kv.item == "إسم العميل")
                    {
                        customerName = kv.value;
                    }
                }

                if (string.IsNullOrEmpty(customerName) || string.IsNullOrWhiteSpace(customerName))
                {
                    customerName = Tele_code + " " + Tele_number;
                }

            }

            return customerName;


        }

        //wakty 1
        private string Wakty(float amt, string Tele_code, string Tele_number, int DepositeId)
        {
            string js_file = "";
            try
            {

                var client = new WebClientEx();
                client.Timeout = 50000;

                client.Encoding = Encoding.UTF8;

                var url = "http://wakty.com/webservice/momken_topup/payBill/562318/23465/7785/" + amt + "/" + Tele_number + "/" + Tele_code.Remove(0, 1) + "/noname/nodate/nonumber/38251487/1231234/" + DepositeId;
                var content = client.DownloadString(url);
                js_file = content.ToString();

            }
            catch (Exception exp)
            {
                js_file = exp.Message;
            }

            return js_file;
        }


        //khadamaty we adsl
        private string Khadamaty(decimal amt, string Tele_code, string Tele_number, int DepositeId)
        {
            string action_result = "";
            khadamatyIntegration TeDataChargeIntegration = new khadamatyIntegration();
            InqFields Code = new InqFields();
            InqFields Number = new InqFields();
            double Fees = 3.5;

            List<InqFields> PaymentFields = new List<InqFields>();

            Code.SFId = 22;
            Code.Value = Tele_code;
            Code.Label = "كود المحافظة";

            Number.SFId = 5;
            Number.Value = Tele_number;
            Number.Label = "تليفون الخدمة";

            PaymentFields.Add(Number);
            PaymentFields.Add(Code);



            TeDataChargeIntegration.serviceId = 2;
            TeDataChargeIntegration.amount = amt;
            TeDataChargeIntegration.senderTrans = DepositeId.ToString();
            TeDataChargeIntegration.fee = decimal.Parse(Fees.ToString());
            TeDataChargeIntegration.inqFields = PaymentFields;

            action_result = TeDataChargeIntegration.Payment();




            return action_result;


        }


        private string WaktyCheckStatus()
        {
            string js_file = "";
            try
            {

                var client = new WebClientEx();
                client.Timeout = 1;
                client.Encoding = Encoding.UTF8;

                var url = "http://wakty.com/webservice/momken_topup/check_status/562318/23465/1825048";
                var content = client.DownloadString(url);
                js_file = content.ToString();

            }
            catch (Exception exp)
            {
                js_file = exp.Message;
            }

            return js_file;
        }

        private string WE_Payment(string Tele_code, string Tele_number, int RequestId, string Amount, int DenominationId)
        {

            string action_result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                PaymentWe PW = new PaymentWe();
                PW.transactionId = DenominationId + "-" + RequestId.ToString();
                PW.telephoneNumber = Tele_code + Tele_number;
                PW.invoiceAmount = Amount;
                PW.extraQuota = "false";

                //Logging Provider Request
                L = new Logging(JsonConvert.SerializeObject(PW) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                L.Exeucte();

                action_result = IL_Middleware.Connect(PW, PSC, "submitPayment", "Basic ");

                //Logging Provider Response
                L = new Logging(action_result, ProviderServiceRequestID, 4);
                L.Exeucte();






            }
            catch (Exception e)
            {
                action_result = e.Message + " " + DateTime.Now.ToString();
            }
            return action_result;
        }


        private ProviderResponse WE_CheckTransaction(string RequestID, string PaymentRequestID, string MobileNumber, int ProviderServiceRequestID)
        {
            DataTable dt = new DataTable();
            DataRow[] dr;
            dt = Integeration.Instance.GetPSCByID(PSC, 63);
            ProviderResponse PR = new ProviderResponse();

            CheckStausTopUp CST = new CheckStausTopUp();
            CST.paymentTransactionId = PaymentRequestID;
            CST.transactionId = RequestID;
            dr = dt.Select("Name= 'userName'");
            CST.providerDetails.userName = dr[0][1].ToString();
            dr = dt.Select("Name= 'pass'");
            CST.providerDetails.pass = dr[0][1].ToString();
            dr = dt.Select("Name= 'shortCode'");
            CST.providerDetails.shortCode = dr[0][1].ToString();



            //Logging Provider Request
            L = new Logging(JsonConvert.SerializeObject(CST) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
            L.Exeucte();


            //PSC[0] = "http://localhost:7001/WEService/rest/servicesTest/queryTransaction";
            PR = IL_Middleware.ConnectSwitch(CST, PSC, "", "Basic ");

            //Logging Provider Response
            L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
            L.Exeucte();






            return PR;
        }
        private string KhadamatyPayment(string RequestID, string PhoneCode, string PhoneNumber, string TotalAmount, string AmountFees, int DenominationId)
        {
            string responseString = "";
            KhadamatyPaymentRequest _PaymentRequest = new KhadamatyPaymentRequest();

            _PaymentRequest.ServiceId = 2;

            List<Fields> inqFields = new List<Fields>();
            Fields Code = new Fields();
            Code.SFId = 22;
            Code.Value = PhoneCode;
            Fields Number = new Fields();
            Number.SFId = 5;
            Number.Value = PhoneNumber;
            inqFields.Add(Code);
            inqFields.Add(Number);
            _PaymentRequest.Fields = inqFields;
            _PaymentRequest.Amount = decimal.Parse(TotalAmount);
            _PaymentRequest.Fees = AmountFees;
            _PaymentRequest.SenderTrans = RequestID;
            string baseAddress = @"http://localhost:8100/api/Khadamaty/Payment";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 60000;

            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(_PaymentRequest).ToString();

                streamWriter.Write(json);
            }

            HttpStatusCode statusCode;
            var httpResponse = (HttpWebResponse)http.GetResponse();
            statusCode = httpResponse.StatusCode;

            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                responseString = streamReader.ReadToEnd();

                //response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                //Logging Client Request

                return responseString;
            }


        }
        private vodafoneInquiry send_invoice(string request_id, string brn, string PhoneNumber, string InvoiceTotal, string serviceCharge, string ServiceVersion, int serviceID)
        {
            string baseAddress;
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();

            int serviceId = serviceID;//306488
            //string phone = PhoneNumber.ToString();

            string amount = InvoiceTotal;
            string responseString = "";


            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                //Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/Vodafone/bill?";
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionPaymentRequest"; //PSC[0];
                //var newAddress = baseAddress.Split("api", StringSplitOptions.RemoveEmptyEntries)[1]
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;
                //var newServiceID = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[GetVoucherBeeServiceID]", DenominationId));

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = request_id.ToString();
                directTopupPayment.inquiry_transaction_id = brn;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = PhoneNumber;
                directTopupPayment.serviceId = serviceId;
                directTopupPayment.ServiceVersion = int.Parse(ServiceVersion);
                directTopupPayment.chargeAmount = decimal.Parse(serviceCharge);
                var request = string.Empty;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(directTopupPayment).ToString();
                    streamWriter.Write(json);
                    request = json;
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string responseSerivce = streamReader.ReadToEnd();
                    //responseString = "{\n \"success\": true,\n \"language\": \"en\",\n \"action\": \"TransactionPayment\",\n \"version\": 2,\n \"data\": {\n \"transaction_id\": \"310313827391\",\n \"status\": \"SUCCESS\",\n \"status_text\": \"ناجح\",\n \"date_time\": \"13/04/2022 13:11:52\",\n \"details_list\": [\n []\n ]\n }\n}";//streamReader.ReadToEnd();
                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status == "SUCCESS" || response.data?.status == "IN_PROGRESS"
                        || response.data?.status == "NEW" || response.data?.status_text?.ToLower() == "success"))////o["success"].ToString() == "true"
                    {
                        log_in_vodafone.ProviderTransactionId = response.data?.transaction_id;
                        log_in_vodafone.Message = responseString;
                        log_in_vodafone.Code = "200";
                    }
                    else
                    {
                        log_in_vodafone.Code = "-100";
                        log_in_vodafone.Message = responseString;
                    }
                }

            }
            catch (System.Exception ex)
            {
                responseString = ex.Message;
                log_in_vodafone.Message = responseString;
                log_in_vodafone.Code = "-1";
            }
            return log_in_vodafone;
        }
    }
}
