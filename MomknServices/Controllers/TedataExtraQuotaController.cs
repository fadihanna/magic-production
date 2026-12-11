using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using MomknServices.Classes;
using System.Web.Script.Serialization;
using System.Threading;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using MomknServices.Classes.DAO;
using Newtonsoft.Json;
using MomknServices.IntegerationLayer;
using System.Net.Http;
using MomknServices.Classes.Damen;
using System.Text;

namespace MomknServices.Controllers
{
    public class TedataExtraQuotaController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        Denomination D;
        int ServId = 143, DenominationId = 0, ProviderServiceRequestID = 0;
        string[] PSC = new string[4];
        DataTable DtMsg;
        DenominationServiceProvider DS;
        IAccountsApi api;
        Logging L = new Logging();
        public TedataExtraQuotaController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        [HttpGet]
        [Tokenization]
        public TeDataExtraQuotaPackageList List(string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            TeDataExtraQuotaPackageList PlList = new TeDataExtraQuotaPackageList();


            try
            {
                int cenId;
                int.TryParse(LoginedUser.AccountID, out cenId);

                //if (Validates.Authenticate(UserName, Password, CenterId, out UserId))
                //{


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "Select * from [WE_ExtraQuotaPackages] where Active=1");
                if (myDataSet.Tables.Count > 0)
                {
                    for (int i = 0; i < myDataSet.Tables[0].Rows.Count; i++)
                    {
                        ExtraQuotaPackage p = new ExtraQuotaPackage();
                        decimal Fees = GetServiceFeesKhdamaty(decimal.Parse(myDataSet.Tables[0].Rows[i]["AmountInPiasters"].ToString()) / 100);
                        p.Package_Name = Convert.ToString(myDataSet.Tables[0].Rows[i]["QuotaTopUpPackage"]);
                        p.PackageId = Convert.ToString(myDataSet.Tables[0].Rows[i]["Id"]);
                        p.Price = Convert.ToString((decimal.Parse(myDataSet.Tables[0].Rows[i]["AmountInPiasters"].ToString()) / 100) + Fees);

                        PlList.Packages.Add(p);
                    }
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }
                //}
                //else
                //{

                //    PlList.Code = "-1";
                //    PlList.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}

            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            PlList.Code = DtMsg.Rows[0][0].ToString();
            PlList.Message = DtMsg.Rows[0][1].ToString();
            return PlList;

        }

        private decimal GetServiceFeesKhdamaty(decimal amount)
        {

            string responseString = "";
            CalculatefeesRequest _CalculatefeesRequest = new CalculatefeesRequest();

            _CalculatefeesRequest.ServiceId = 99;
            _CalculatefeesRequest.Amount = amount;

            string baseAddress = @"http://45.240.88.121:8900/api/Khadamaty/CalculateFees";// PSC[0];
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

        public static decimal GetServiceCharge(string externalId, int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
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
        [HttpGet]
        [Tokenization]
        public TeData Payment(int QuotaID, string Tele_code, string Tele_number, string HostTransactionId = "0", string Language = "ar")
        {
            string Message_code = "-1", responseString = "", TransactionId = "";
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            ProviderResponse PR = new ProviderResponse();



            TeData log_in = new TeData();

            log_in.ServId = ServId;

            int DepositeId = 0, NewRequestId = 0, RequestStatus = 1;
            decimal Amount = 0;
            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;
            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                }
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{




                    Single cBalance = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());


                    Amount = Convert.ToDecimal(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ReturnExtraQuotaAmount]", QuotaID).ToString());



                    log_in.invoiceTotal = (Amount / 100).ToString();
                    var invoiceTotal = Amount / 100;

                    D = DB_Denomination.GetDenominationsDetailsPartner(ServId, decimal.Parse(log_in.invoiceTotal), QuotaID.ToString());
                    DenominationId = D.ID;
                    //DB_Fee.GetFees(DenominationId, decimal.Parse(Amount.ToString()), int.Parse(LoginedUser.AccountID), out added_money);

                    int newServiceID = 270054;//int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceIDFromDenominations", DenominationId).ToString());
                    if (D.Partner == 7)
                    {
                        added_money = GetServiceCharge("0", newServiceID, double.Parse(Amount.ToString()));
                    }
                    else if (D.Partner == 4)
                    {
                        added_money = GetServiceFeesKhdamaty(Convert.ToDecimal(Amount / 100));//GetServiceCharge("0", newServiceID, Amount);
                    }                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, log_in.invoiceTotal, QuotaID.ToString()));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    if (D.ID != 0)
                    {
                        try
                        {



                            log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + (added_money)).ToString();
                            var totalWithAddedMoney = invoiceTotal + added_money;

                            if (Amount <= 0)
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                            }
                            else if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                            }

                            else if (Convert.ToSingle(log_in.totalWithAddedMoney) > cBalance)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                            }

                            else
                            {
                                BatchAccounts batchAccounts = new BatchAccounts();
                                string batchAccountsFilePath = ConfigurationManager.AppSettings["VersionAccounts"];
                                var resulbatchaccount = File.ReadAllText(batchAccountsFilePath);
                                batchAccounts = JsonConvert.DeserializeObject<BatchAccounts>(resulbatchaccount);
                                bool valid4 = batchAccounts.Accounts.Contains(int.Parse(LoginedUser.AccountID));
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_invoice",
                                                          ServId, Tele_code + Tele_number));

                                if (DepositeId == 0 && !valid4)
                                {



                                    string customer_name = Tele_code + " " + Tele_number;
                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(log_in.invoiceTotal), Tele_code + Tele_number, LoginedUser.ChannelIdentifier);

                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1,
                                    //                               new Models.SwaggerModels.HoldBalanceModel(amount: (double)totalWithAddedMoney)
                                    //                               );

                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Tele_code + Tele_number, null, D.ID, UserId);

                                    //Insert CallBack
                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Tele_code + Tele_number);



                                    if (D.Partner == 7)
                                    {
                                        responseString = WE_Payment(Tele_code.Remove(0, 1), Tele_number, NewRequestId.ToString(), log_in.invoiceTotal, newServiceID);
                                        Boolean isJson = Validates.CheckJSON(responseString);
                                        if (isJson)
                                        {
                                            JObject o = JObject.Parse(responseString);
                                            //Insert CallBack
                                            string status = string.Empty;
                                            if (((string)o["StatusText"])?.ToLower() == "ناجح"
                                                || ((string)o["StatusText"])?.ToLower() == "جديد")
                                            {
                                                status = "2";
                                            }
                                            else if (((string)o["StatusText"])?.ToLower() == "in_progress")
                                            {
                                                status = "4";
                                            }
                                            DB.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWEDetails", NewRequestId, responseString, status, status, o["transaction_id"].ToString());

                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                            if (!string.IsNullOrEmpty(o["transaction_id"].ToString()))
                                            {
                                                Thread.Sleep(7000);
                                                // search about the response of the call back and deserialize it
                                                DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                                // if it is json and code 0 it is successful
                                                if (ds.Tables.Count > 0)
                                                {
                                                    if (ds.Tables[0].Rows.Count > 0)
                                                    {
                                                        if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][1].ToString()))
                                                        {

                                                            if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                            {


                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_chargeMagic",
                                                                                               Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                                (added_money)
                                                                                                , 1,
                                                                                                UserId, "", ProviderServiceRequestID, NewRequestId, "Quota Top-up", o["transaction_id"].ToString()));
                                                                log_in.TransactionId = o["transaction_id"].ToString();
                                                                log_in.invoice_num = DepositeId.ToString();
                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                 (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                                {
                                                                    RequestStatus = 4;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                                                }
                                                                else
                                                                {
                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                }



                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = "0";

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                //confirm api
                                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                commission.Exeucte();

                                                            }
                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, Language);
                                                                //refund api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //Check Status
                                                            int Brn = ProviderServiceRequestID;
                                                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                            PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);


                                                            if (PR.Code == 200)
                                                            {
                                                                JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                                if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                                {



                                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                           Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                            (added_money)
                                                                                            , 1,
                                                                                            UserId, "", CheckTrxnO["providerPaymentId"].ToString(), NewRequestId, "Quota Top-up"));



                                                                    log_in.invoice_num = DepositeId.ToString();
                                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                       (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                    log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                    log_in.accountName = customer_name;
                                                                    log_in.phoneNumber = Tele_code + Tele_number;
                                                                    log_in.Tele_code = Tele_code;
                                                                    log_in.Tele_number = Tele_number;
                                                                    log_in.addedmoney = added_money.ToString();
                                                                    log_in.AddedTime = DateTime.Now.ToString();
                                                                    log_in.brn = "0";

                                                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                    //confirm api
                                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                    commission.Exeucte();
                                                                }
                                                                else
                                                                {
                                                                    RequestStatus = 3;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                    //refund api
                                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                                                }

                                                            }
                                                            else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                            {

                                                                //Message_code = "200";
                                                                RequestStatus = 4;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                               Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                                (added_money)
                                                                                                , 1,
                                                                                                UserId, "", "0", NewRequestId, "Quota Top-up"));



                                                                log_in.invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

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
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                commission.Exeucte();
                                                            }

                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                                //refund api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }


                                                        }

                                                    }
                                                    else
                                                    {
                                                        //Check Status
                                                        int Brn = ProviderServiceRequestID;
                                                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                        PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);


                                                        if (PR.Code == 200)
                                                        {
                                                            JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                            if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                            {



                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                       Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                        (added_money)
                                                                                        , 1,
                                                                                        UserId, "", CheckTrxnO["providerPaymentId"].ToString(), NewRequestId, "Quota Top-up"));



                                                                log_in.invoice_num = DepositeId.ToString();
                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                   (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = "0";

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                //confirm api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                commission.Exeucte();
                                                            }
                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                //refund api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }

                                                        }
                                                        else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                        {

                                                            //Message_code = "200";
                                                            RequestStatus = 4;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                           Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                            (added_money)
                                                                                            , 1,
                                                                                            UserId, "", "0", NewRequestId, "Quota Top-up"));



                                                            log_in.invoice_num = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                            (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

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
                                                            //confirm api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                            commission.Exeucte();
                                                        }

                                                        else
                                                        {
                                                            RequestStatus = 3;
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                            //refund api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }


                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    int Brn = ProviderServiceRequestID;
                                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                    PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);


                                                    if (PR.Code == 200)
                                                    {
                                                        JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                        if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                        {



                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                   Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                   (added_money)
                                                                                    , 1,
                                                                                    UserId, "", CheckTrxnO["providerPaymentId"].ToString(), NewRequestId, "Quota Top-up"));



                                                            log_in.invoice_num = DepositeId.ToString();
                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                               (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                            log_in.Request_id = D.ID + "-" + NewRequestId;

                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                            RequestStatus = 2;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                            log_in.accountName = customer_name;
                                                            log_in.phoneNumber = Tele_code + Tele_number;
                                                            log_in.Tele_code = Tele_code;
                                                            log_in.Tele_number = Tele_number;
                                                            log_in.addedmoney = added_money.ToString();
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.brn = "0";

                                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                            //confirm api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                            commission.Exeucte();
                                                        }
                                                        else
                                                        {
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                            //refund api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }

                                                    }
                                                    else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                    {

                                                        //Message_code = "200";
                                                        RequestStatus = 4;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                       Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                        (added_money)
                                                                                        , 1,
                                                                                        UserId, "", "0", NewRequestId, "Quota Top-up"));



                                                        log_in.invoice_num = DepositeId.ToString();

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                        (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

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
                                                        //confirm api
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                        commission.Exeucte();
                                                    }

                                                    else
                                                    {
                                                        RequestStatus = 3;
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                        //refund api
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    }


                                                }
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                //refund api
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }
                                        }
                                        else if (responseString.Contains("timed out") || String.IsNullOrEmpty(responseString))
                                        {


                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                   Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                    (added_money)
                                                                                    , 1,
                                                                                    UserId, "", "0", NewRequestId, "Quota Top-up"));


                                            RequestStatus = 4;

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                           (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();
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
                                            //confirm api
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                            commission.Exeucte();
                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(responseString), DS.ServiceProviderID, Language);
                                            //refund api
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }

                                    }
                                    if (D.Partner == 15)//Damen
                                    {

                                        TEDataInquiryResponse tEDataPaymentResponse = new TEDataInquiryResponse();
                                        tEDataPaymentResponse = WEPaymentDamen(NewRequestId.ToString(), Tele_code.Remove(0, 1), Tele_number, log_in.invoiceTotal);

                                        //  responseString = WEPaymentDamen(NewRequestId.ToString(), Tele_code.Remove(0, 1), Tele_number,  log_in.invoiceTotal);
                                        if (tEDataPaymentResponse != null)
                                        {
                                            //Insert CallBack
                                            string status = string.Empty;
                                            status = tEDataPaymentResponse.returnCode;
                                            DB.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWEDetails", NewRequestId, responseString, status, status, tEDataPaymentResponse.TransactionId.ToString());

                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                            if (!string.IsNullOrEmpty(tEDataPaymentResponse.TransactionId.ToString()))
                                            {
                                                added_money = decimal.Parse(GetServiceCharge(630, Amount.ToString()));

                                                DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                                // if it is json and code 0 it is successful
                                                if (ds.Tables.Count > 0)
                                                {
                                                    if (ds.Tables[0].Rows.Count > 0)
                                                    {
                                                        if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][1].ToString()))
                                                        {

                                                            if (ds.Tables[0].Rows[0][0].ToString() == "200" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                            {


                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_chargeMagic",
                                                                                               Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                                (added_money)
                                                                                                , 1,
                                                                                                UserId, "", ProviderServiceRequestID, NewRequestId, "Quota Top-up", tEDataPaymentResponse.TransactionId.ToString()));

                                                                log_in.invoice_num = DepositeId.ToString();
                                                                log_in.Request_id = D.ID + "-" + NewRequestId;
                                                                log_in.TransactionId = tEDataPaymentResponse.TransactionId.ToString();
                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                 (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                                {
                                                                    RequestStatus = 4;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                                                }
                                                                else
                                                                {
                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                }



                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = "0";

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                //confirm api
                                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                commission.Exeucte();

                                                            }
                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, Language);
                                                                //refund api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //Check Status
                                                            int Brn = ProviderServiceRequestID;
                                                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                            PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);


                                                            if (PR.Code == 200)
                                                            {
                                                                JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                                if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                                {



                                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                           Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                            (added_money)
                                                                                            , 1,
                                                                                            UserId, "", CheckTrxnO["providerPaymentId"].ToString(), NewRequestId, "Quota Top-up"));



                                                                    log_in.invoice_num = DepositeId.ToString();
                                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                       (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                    log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                    RequestStatus = 2;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                    log_in.accountName = customer_name;
                                                                    log_in.phoneNumber = Tele_code + Tele_number;
                                                                    log_in.Tele_code = Tele_code;
                                                                    log_in.Tele_number = Tele_number;
                                                                    log_in.addedmoney = added_money.ToString();
                                                                    log_in.AddedTime = DateTime.Now.ToString();
                                                                    log_in.brn = "0";

                                                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                    //confirm api
                                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                    commission.Exeucte();
                                                                }
                                                                else
                                                                {
                                                                    RequestStatus = 3;
                                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                    //refund api
                                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                                                }

                                                            }
                                                            else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                            {

                                                                //Message_code = "200";
                                                                RequestStatus = 4;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                               Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                                (added_money)
                                                                                                , 1,
                                                                                                UserId, "", "0", NewRequestId, "Quota Top-up"));



                                                                log_in.invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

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
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                commission.Exeucte();
                                                            }

                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                                //refund api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }


                                                        }

                                                    }
                                                    else
                                                    {
                                                        //Check Status
                                                        int Brn = ProviderServiceRequestID;
                                                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                        PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);


                                                        if (PR.Code == 200)
                                                        {
                                                            JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                            if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                            {



                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                       Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                        (added_money)
                                                                                        , 1,
                                                                                        UserId, "", CheckTrxnO["providerPaymentId"].ToString(), NewRequestId, "Quota Top-up"));



                                                                log_in.invoice_num = DepositeId.ToString();
                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                                   (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                                log_in.Request_id = D.ID + "-" + NewRequestId;

                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                log_in.accountName = customer_name;
                                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;
                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.brn = "0";

                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                //confirm api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                                commission.Exeucte();
                                                            }
                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                                //refund api
                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                            }

                                                        }
                                                        else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                        {

                                                            //Message_code = "200";
                                                            RequestStatus = 4;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                           Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                            (added_money)
                                                                                            , 1,
                                                                                            UserId, "", "0", NewRequestId, "Quota Top-up"));



                                                            log_in.invoice_num = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                            (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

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
                                                            //confirm api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                            commission.Exeucte();
                                                        }

                                                        else
                                                        {
                                                            RequestStatus = 3;
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                            //refund api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }


                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    int Brn = ProviderServiceRequestID;
                                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Tele_code + Tele_number, Brn, D.ID, UserId);
                                                    PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);


                                                    if (PR.Code == 200)
                                                    {
                                                        JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                        if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                        {



                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                   Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                   (added_money)
                                                                                    , 1,
                                                                                    UserId, "", CheckTrxnO["providerPaymentId"].ToString(), NewRequestId, "Quota Top-up"));



                                                            log_in.invoice_num = DepositeId.ToString();
                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                               (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

                                                            log_in.Request_id = D.ID + "-" + NewRequestId;

                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                            RequestStatus = 2;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                            log_in.accountName = customer_name;
                                                            log_in.phoneNumber = Tele_code + Tele_number;
                                                            log_in.Tele_code = Tele_code;
                                                            log_in.Tele_number = Tele_number;
                                                            log_in.addedmoney = added_money.ToString();
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.brn = "0";

                                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                            //confirm api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                            commission.Exeucte();
                                                        }
                                                        else
                                                        {
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                            //refund api
                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                        }

                                                    }
                                                    else if (responseString.Contains("timed out") || PR.StatusCode == 720)
                                                    {

                                                        //Message_code = "200";
                                                        RequestStatus = 4;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                                                       Tele_code, Tele_number, decimal.Parse(log_in.invoiceTotal),
                                                                                        (added_money)
                                                                                        , 1,
                                                                                        UserId, "", "0", NewRequestId, "Quota Top-up"));



                                                        log_in.invoice_num = DepositeId.ToString();

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(log_in.invoiceTotal) +
                                                                        (added_money)), Convert.ToDecimal(log_in.invoiceTotal), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();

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
                                                        //confirm api
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(log_in.invoiceTotal));
                                                        commission.Exeucte();
                                                    }

                                                    else
                                                    {
                                                        RequestStatus = 3;
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                        //refund api
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    }


                                                }
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                //refund api
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }
                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(responseString), DS.ServiceProviderID, Language);
                                            //refund api
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }

                                    }
                                    else
                                    {
                                        Amount = Amount / 100;
                                        var res = KhadamatyPayment(NewRequestId.ToString(), Tele_code, Tele_number, Amount.ToString(), added_money.ToString());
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
                                                                log_in.TransactionId = dataModel.KHDTransId.ToString();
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
                                                                    log_in.TransactionId = dataModel.KHDTransId.ToString();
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

                                                                log_in.TransactionId = dataModel.KHDTransId.ToString();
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

                                                            log_in.TransactionId = dataModel.KHDTransId.ToString();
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
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                }
                            }
                        }

                        catch (SqlException sqlex)
                        {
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
                    //}
                    //else
                    //{
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                    //    log_in.message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.returnMessage = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.returnCode = "-1";

                    //}
                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                }

            }
            catch (System.Exception ex)
            {
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                //DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_log_update", responseString, request_id));

                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                , LoginedUser.AccountID, UserId, Tele_code + Tele_number, Amount, "TEDATAExtraQuota Api" + " " + log_in.ServId, responseString, ex.Message.ToString(), NewRequestId.ToString()));



            }

            log_in.phoneNumber = log_in.phoneNumber +  "\n" + "رقم مرجعي :" + log_in.TransactionId;
            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            log_in.message = DtMsg.Rows[0][1].ToString();
            log_in.totalWithAddedMoney = (decimal.Parse(log_in.addedmoney) + decimal.Parse(log_in.invoiceTotal)).ToString();
            switch (D.Partner)
            {
                case 6:
                    log_in.ProviderFooter = "Powered By Fawry" ;
                    break;
                case 4:
                    log_in.ProviderFooter = "Powered By Khadamaty" ;
                    break;
                case 15:
                    log_in.ProviderFooter = "Powered By Damen" ;
                    break;
                case 2:
                    log_in.ProviderFooter = "Powered By Momken";
                    break;
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            return log_in;

        }

        private string WE_Payment(string Tele_code, string Tele_number, string requestId, string Amount, int serviceID)
        {

            string action_result = "";
            int insertdId = 0;
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                string baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionRequest";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                //Logging Provider Request
                //L = new Logging("telephoneNumber = " + Tele_code + Tele_number + ": transactionId = " + serviceID + "-" + requestId + " : invoiceAmount = " + Amount + ": extraQuota = true + " + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                //L.Exeucte();


                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    TopupRequest topupRequest = new TopupRequest();
                    topupRequest.lang = "ar";
                    topupRequest.amount = double.Parse(Amount);
                    topupRequest.serviceId = serviceID;
                    topupRequest.externalId = requestId;
                    topupRequest.parameterInput = (Tele_code + Tele_number);
                    topupRequest.IsPayAfterInquire = true;
                    string json = new JavaScriptSerializer().Serialize(topupRequest);

                    streamWriter.Write(json);

                    insertdId = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", null,
                    ((int)RequestType.WEInternetExtension), "WEInternetExtension", serviceID.ToString(), (Tele_code + Tele_number), null, json, null, decimal.Parse(Amount), null, ProviderServiceRequestID.ToString(), null, 1).ToString());
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();//"{\"success\":true,\"transaction_id\":\"315523252918\",\"ServiceVersion\":184,\"chargeAmount\":0,\"amount\":0,\"parameterInput\":\"01558305025\",\"StatusText\":\"ناجح\",\"InfoText\":null,\"inquiry_transaction_id\":null}";

                    var isupdated = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", insertdId,
                null, null, null, null, ProviderServiceRequestID.ToString(), null, result, null, null, null, null, 0).ToString());

                    if (true)
                    {
                        action_result = result;
                    }
                    else
                    {
                        action_result = result + statusCode.ToString();

                    }
                }
            }
            catch (Exception e)
            {
                action_result = e.Message + " " + DateTime.Now.ToString();
            }

            //Logging Provider Response
            L = new Logging(action_result, ProviderServiceRequestID, 4);
            L.Exeucte();
            return action_result;
        }

        private ProviderResponse WE_CheckTransaction(string RequestID, string PaymentRequestID, string MobileNumber, int ProviderServiceRequestID)
        {
            DataTable dt = new DataTable();
            ProviderResponse PR = new ProviderResponse();
            DataRow[] dr;
            dt = Integeration.Instance.GetPSCByID(PSC, 63);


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
        private string KhadamatyPayment(string RequestID, string PhoneCode, string PhoneNumber, string TotalAmount, string AmountFees)
        {
            string responseString = "";
            KhadamatyPaymentRequest _PaymentRequest = new KhadamatyPaymentRequest();

            _PaymentRequest.ServiceId = 99;

            List<Fields> inqFields = new List<Fields>();
            Fields Code = new Fields();
            Code.SFId = 509;
            Code.Value = PhoneCode;
            Fields Number = new Fields();
            Number.SFId = 510;
            Number.Value = PhoneNumber;
            inqFields.Add(Code);
            inqFields.Add(Number);
            _PaymentRequest.Fields = inqFields;
            _PaymentRequest.Amount = decimal.Parse(TotalAmount);
            _PaymentRequest.Fees = AmountFees;
            _PaymentRequest.SenderTrans = RequestID;
            string baseAddress = @"http://45.240.88.121:8900/api/Khadamaty/Payment";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 180000;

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

                return responseString;
            }


        }
        private TEDataInquiryResponse WEPaymentDamen(string requestID, string TeleCode, string TeleNumber, string totalAmount)
        {
            TEDataInquiryResponse inquery = WEInquiryDamen(TeleCode, TeleNumber);
            double inqaddmoney = double.Parse(inquery.addedmoney);
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // Create request body in the required DTO format
                var requestBody = new DamenPaymentDTO.DamenPaymentRequestRootDTO
                {
                    ser_id = "1978",
                    request_type = "P",
                    request_name = "bill_pay",
                    inquire_id = inquery.TransactionId,
                    entity_transaction_id = requestID,
                    serviceDataFileds = new DamenPaymentDTO.ServiceDataFileds
                    {
                        customer_number = TeleCode + TeleNumber,
                        amount = double.Parse(totalAmount),
                        service_charge = inqaddmoney
                    }
                };

                // Serialize the request body to JSON
                var jsonRequest = new JavaScriptSerializer().Serialize(requestBody);

                // Create the HTTP request
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("http://45.240.88.121:8900/api/Damen/Payment");
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                // Write the request body to the stream
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(jsonRequest);
                    streamWriter.Flush();
                }

                HttpStatusCode statusCode;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        string response = streamReader.ReadToEnd();
                        // string response = "{\"result\":{\"userServiceDataFileds\":{},\"balance\":\"235607.5\",\"referance_id\":\"8660000342025012097\",\"formatedReferance_id\":\"86600003425012097\",\"inquire_id\":\"00342501201791431\",\"pool_name\":\"Magicpay Credit\",\"providerData\":{}},\"status\":{\"level\":\"0\",\"code\":\"success\",\"msg\":{\"UserMessage\":\"success\",\"UserMessageAr\":\"عملية ناجحة\"}}}\n";
                        var log_in = new JavaScriptSerializer().Deserialize<DamenPaymentDTO.DamenPaymentResponseRootDTO>(response);

                        // Map the response to your Etisalat object (assuming conversion logic)
                        TEDataInquiryResponse etisalatResult = new TEDataInquiryResponse
                        {
                            Tele_number = TeleNumber,
                            Tele_code = TeleCode,
                            TransactionId = log_in.result?.formatedReferance_id,
                            Request_id = log_in.result?.formatedReferance_id,
                            brn = log_in.result?.referance_id,
                            invoice_num = log_in.result?.referance_id,
                            returnCode = log_in.status?.level == "0" || log_in.status?.level == "-5"
    ? "200"
    : log_in.status?.code,
                            message = log_in.status?.msg.UserMessageAr,
                            AddedTime = DateTime.Now.ToString(),
                            BalanceNow = "0",
                            invoiceTotal = totalAmount,
                            totalWithAddedMoney = (inqaddmoney + totalAmount).ToString(),
                            addedmoney = inqaddmoney.ToString()
                        };

                        return etisalatResult;

                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                return null;
            }
        }


        private TEDataInquiryResponse WEInquiryDamen(string TeleCode, string TeleNumber)
        {
            TEDataInquiryResponse log_in = new TEDataInquiryResponse();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string baseAddress = "http://45.240.88.121:8900/api/Damen/Inquiry";

                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(120000);

                    var request = new DamenInquiryDTO.DamenInquiryRequestRootDTO
                    {
                        ser_id = "1978",
                        request_type = "I",
                        request_name = "bill_inq",
                        serviceDataFileds = new DamenInquiryDTO.ServiceDataFileds
                        {
                            customer_number = TeleCode + TeleNumber
                        }
                    };

                    var requestJson = JsonConvert.SerializeObject(request);
                    var jsonContent = new StringContent(
                        new JavaScriptSerializer().Serialize(request),
                        Encoding.UTF8,
                        "application/json");

                    HttpResponseMessage response = httpClient.PostAsync(baseAddress, jsonContent).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var responseString = response.Content.ReadAsStringAsync().Result;

                        var responseDto = JsonConvert.DeserializeObject<DamenInquiryDTO.DamenInquiryResponseRootDTO>(responseString);

                        if (responseDto != null)
                        {
                            log_in.Tele_code = TeleCode;
                            log_in.Tele_number = TeleNumber;
                            log_in.TransactionId = responseDto.result?.inquire_id;
                            log_in.Request_id = responseDto.result?.inquire_id;
                            log_in.brn = responseDto.result?.inquire_id;
                            log_in.invoice_num = responseDto.result?.inquire_id;
                            log_in.returnCode = responseDto.status?.level == "0" ? "200" : responseDto.status?.code;
                            log_in.message = responseDto.status?.msg.UserMessageAr;
                            log_in.invoiceTotal = responseDto.result?.userServiceDataFileds?.billing_amount.ToString() ?? "0";
                            log_in.AddedTime = DateTime.Now.ToString();
                            log_in.BalanceNow = "0";
                            log_in.addedmoney = GetServiceCharge(1978, log_in.invoiceTotal); // Default if the service charge request fails
                            log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + decimal.Parse(log_in.addedmoney)).ToString();


                        }
                    }
                    else
                    {
                        log_in.returnCode = ((int)response.StatusCode).ToString();
                        log_in.message = "Error retrieving data";
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle exception as needed
                log_in.message = ex.Message;
            }

            return log_in;
        }
        public string GetServiceCharge(int servid, string amount)
        {
            string fees = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Damen/GetServiceCharge?servid={0}&amount={1}", servid, amount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    fees = new JavaScriptSerializer().Deserialize<string>(response);
                }
            }
            // Create the object to be sent in the POST body
            catch (Exception ex)
            {
                // Handle error (optional)
                throw new Exception("Request failed with status: " + ex.ToString());
            }
            return fees;
        }
    }
}
