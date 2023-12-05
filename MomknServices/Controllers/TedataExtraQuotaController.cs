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
        public TeDataExtraQuotaPackageList List(/*string UserName, string Password, string CenterId*/string Language = "ar")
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
                        p.Package_Name = Convert.ToString(myDataSet.Tables[0].Rows[i]["QuotaTopUpPackage"]);
                        p.PackageId = Convert.ToString(myDataSet.Tables[0].Rows[i]["Id"]);
                        p.Price = Convert.ToString(decimal.Parse(myDataSet.Tables[0].Rows[i]["AmountInPiasters"].ToString()) / 100);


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
        [HttpGet]
        [Tokenization]
        public TeData Payment(/*string UserName, string Password, string CenterID,*/ int QuotaID, string Tele_code, string Tele_number, string HostTransactionId = "0", string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            ProviderResponse PR = new ProviderResponse();



            TeData log_in = new TeData();

            log_in.ServId = ServId;

            int DepositeId = 0, NewRequestId = 0, RequestStatus = 1;
            decimal Amount = 0;



            string responseString = "", TransactionId = "";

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

                    D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(log_in.invoiceTotal), QuotaID.ToString());
                    DenominationId = D.ID;
                    //DB_Fee.GetFees(DenominationId, decimal.Parse(Amount.ToString()), int.Parse(LoginedUser.AccountID), out added_money);

                    int newServiceID = 626237;//int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceIDFromDenominations", DenominationId).ToString());
                    added_money = GetServiceCharge("0", newServiceID, double.Parse(Amount.ToString()));
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, log_in.invoiceTotal, QuotaID.ToString()));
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
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_invoice",
                                                          ServId, Tele_code + Tele_number));

                                if (DepositeId == 0)
                                {



                                    string customer_name = Tele_code + " " + Tele_number;
                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(log_in.invoiceTotal), Tele_code + Tele_number, LoginedUser.ChannelIdentifier);

                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1,
                                    //                               new Models.SwaggerModels.HoldBalanceModel(amount: (double)totalWithAddedMoney)
                                    //                               );

                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Tele_code + Tele_number, null, D.ID, UserId);

                                    //Insert CallBack
                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Tele_code + Tele_number);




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


            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            log_in.message = DtMsg.Rows[0][1].ToString();

            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            return log_in;

        }

        //private string WE_Payment(string Tele_code, string Tele_number, string requestId, string Amount)
        //{

        //    string action_result = "";

        //    try
        //    {


        //        //Integeration.Instance.DenominationID = DenominationId;
        //        Integeration.Instance.GetPSC(PSC, DenominationId);
        //        var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "submitPayment");
        //        httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
        //        httpWebRequest.ContentType = "application/json";
        //        httpWebRequest.Method = "POST";
        //        httpWebRequest.Timeout = int.Parse(PSC[1]);

        //        using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
        //        {
        //            string json = new JavaScriptSerializer().Serialize(new
        //            {


        //                telephoneNumber = Tele_code + Tele_number,
        //                transactionId = requestId,
        //                invoiceAmount = Amount,
        //                extraQuota = true

        //            });

        //            streamWriter.Write(json);
        //        }

        //        HttpStatusCode statusCode;


        //        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //        statusCode = httpResponse.StatusCode;
        //        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //        {


        //            var result = streamReader.ReadToEnd();

        //            if (statusCode.ToString() == "OK")
        //            {
        //                action_result = result;
        //            }
        //            else
        //            {
        //                action_result = result + statusCode.ToString();

        //            }
        //        }





        //    }
        //    catch (Exception e)
        //    {
        //        action_result = e.Message + " " + DateTime.Now.ToString();
        //    }
        //    return action_result;
        //}

        //private string WE_CheckTransaction(string RequestID, string PaymentRequestID)
        //{

        //    string action_result = "";

        //    try
        //    {



        //        var httpWebRequest = (HttpWebRequest)WebRequest.Create("http://localhost:7001/WEService/rest/services/queryTransaction");
        //        httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes("momknWEServiceAdmin:momknWEServiceAdminPass")));
        //        httpWebRequest.ContentType = "application/json";
        //        httpWebRequest.Method = "POST";
        //        httpWebRequest.Timeout = 13000;

        //        using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
        //        {
        //            string json = new JavaScriptSerializer().Serialize(new
        //            {


        //                paymentTransactionId = PaymentRequestID,
        //                transactionId = RequestID


        //            });

        //            streamWriter.Write(json);
        //        }

        //        HttpStatusCode statusCode;


        //        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //        statusCode = httpResponse.StatusCode;
        //        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //        {


        //            var result = streamReader.ReadToEnd();

        //            if (statusCode.ToString() == "OK")
        //            {
        //                action_result = result;
        //            }
        //            else
        //            {
        //                action_result = result + statusCode.ToString();

        //            }
        //        }





        //    }
        //    catch (Exception e)
        //    {
        //        action_result = e.Message + " " + DateTime.Now.ToString();
        //    }
        //    return action_result;
        //}


        private string WE_Payment(string Tele_code, string Tele_number, string requestId, string Amount, int serviceID)
        {

            string action_result = "";
            int insertdId = 0;
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                string baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionRequest";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                //Logging Provider Request
                L = new Logging("telephoneNumber = " + Tele_code + Tele_number + ": transactionId = " + serviceID + "-" + requestId + " : invoiceAmount = " + Amount + ": extraQuota = true + " + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                L.Exeucte();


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
        //private string WE_Payment(string Tele_code, string Tele_number, string requestId, string Amount)
        //{

        //    string action_result = "";

        //    try
        //    {


        //        //Integeration.Instance.DenominationID = DenominationId;
        //        Integeration.Instance.GetPSC(PSC, DenominationId);
        //        var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "submitPayment");
        //        httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
        //        httpWebRequest.ContentType = "application/json";
        //        httpWebRequest.Method = "POST";
        //        httpWebRequest.Timeout = int.Parse(PSC[1]);

        //        //Logging Provider Request
        //        L = new Logging("telephoneNumber = " + Tele_code + Tele_number + ": transactionId = " + DenominationId + "-" + requestId + " : invoiceAmount = " + Amount + ": extraQuota = true + " + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
        //        L.Exeucte();


        //        using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
        //        {
        //            string json = new JavaScriptSerializer().Serialize(new
        //            {


        //                telephoneNumber = Tele_code + Tele_number,
        //                transactionId = DenominationId + "-" + requestId,
        //                invoiceAmount = Amount,
        //                extraQuota = true

        //            });

        //            streamWriter.Write(json);
        //        }

        //        HttpStatusCode statusCode;


        //        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //        statusCode = httpResponse.StatusCode;
        //        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //        {


        //            var result = streamReader.ReadToEnd();

        //            if (statusCode.ToString() == "OK")
        //            {
        //                action_result = result;
        //            }
        //            else
        //            {
        //                action_result = result + statusCode.ToString();

        //            }
        //        }





        //    }
        //    catch (Exception e)
        //    {
        //        action_result = e.Message + " " + DateTime.Now.ToString();
        //    }

        //    //Logging Provider Response
        //    L = new Logging(action_result, ProviderServiceRequestID, 4);
        //    L.Exeucte();
        //    return action_result;
        //}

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

    }
}
