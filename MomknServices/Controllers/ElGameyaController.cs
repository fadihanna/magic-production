using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Text;
using System.Drawing;
using System.IO;
using System.Data;
using System.Collections.Specialized;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.IntegerationLayer;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class ElGameyaController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 205, RequestID, UserId, NewRequestId = 0, DenominationId = 0, RequestStatus = 1, ProviderServiceRequestID;
        decimal added_money = 0;
        string Msg = "", TransactionId = "";
        decimal total_inv, cBalance = 0; 
        float MaxLimit, MinLimit;
        Logging L = new Logging();
        Denomination D;
        DenominationServiceProvider DS;
        string[] PSC = new string[4];
        DataTable DtMsg;


        int DepositeId = 0;
        Mobinil log_in = new Mobinil();
        // Evoucher echarge_log = new Evoucher();

        IAccountsApi api;
        public ElGameyaController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }


        [HttpPost]
        [Tokenization]
        public ElGameyaInquiryRes Inquiry([FromBody] ElGameyaInquiryReq model)
        {

            ElGameyaInquiryRes EIR = new ElGameyaInquiryRes();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    EIR.Mobile = model.BillingAccount;

                }
                else
                {

                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                    //{
                    // DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, model.Amount, "0"));

                    if (D.ID != 0)
                    {
                        if (String.IsNullOrEmpty(model.BillingAccount))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                            EIR.Mobile = model.BillingAccount;

                        }

                        else if (!Validates.CheckMobileNumber(model.BillingAccount))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                            EIR.Mobile = model.BillingAccount;

                        }
                        else
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, D.ID, int.Parse(LoginedUser.UserId));

                            //Logging Client Request
                            L = new Logging("BillingAccount : " + model.BillingAccount + "-DenominationID:" + D.ID, ProviderServiceRequestID, 1);
                            L.Exeucte();

                            string js_file = "";
                            //Integeration.Instance.DenominationID = DenominationId;
                            Integeration.Instance.GetPSC(PSC, D.ID);
                            //PSC[0] = "http://164.160.104.66:7001/Elgameya/api";
                            var client = new WebClientEx();
                            client.Timeout = int.Parse(PSC[1]);
                            client.Encoding = Encoding.UTF8;

                            var url = PSC[0] + "?mobile_number=" + model.BillingAccount;

                            //Logging Provider Request
                            L = new Logging(url, ProviderServiceRequestID, 3);
                            L.Exeucte();

                            try
                            {
                                var content = client.DownloadString(url);
                                js_file = content.ToString();
                            }
                            catch (Exception exp)
                            {
                                js_file = exp.Message;
                            }

                            //Logging Provider Response
                            L = new Logging(js_file, ProviderServiceRequestID, 4);
                            L.Exeucte();

                            if (Validates.CheckJSON(js_file))
                            {
                                JObject o = JObject.Parse(js_file);

                                if (o["code"].ToString() == "200")
                                {



                                    //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(o["amount"].ToString())).ToString();
                                    DB_Fee.GetFees(DenominationId, decimal.Parse(o["amount"].ToString()), int.Parse(LoginedUser.AccountID), out added_money);


                                    EIR.Amount = o["amount"].ToString();
                                    EIR.AddedMoney = added_money.ToString();

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    EIR.Mobile = model.BillingAccount;




                                    EIR.totalWithAddedMoney = (decimal.Parse(o["amount"].ToString()) + added_money).ToString();
                                    EIR.AddedTime = DateTime.Now.ToString();


                                    //log_in.Request_id = o["request_id"].ToString();

                                    //string actions = DB.ExecuteNonQuery(ConnectionString2, "mobinil_request_insert", int.Parse(LoginedUser.AccountID), Mobile, log_in.Request_id, log_in.Amount).ToString();
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                                    DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                    EIR.Mobile = model.BillingAccount;

                                    EIR.AddedTime = DateTime.Now.ToString();
                                }
                            }
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                    }

                }

            }
            catch
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                EIR.Mobile = model.BillingAccount;
            }
            EIR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            EIR.Message = DtMsg.Rows[0][1].ToString();
            EIR.Code = DtMsg.Rows[0][0].ToString();


            return EIR;
        }


        [HttpPost]
        [Tokenization]
        [Route("api/ElGameya")]
        public Mobinil ElGameya([FromBody] ElGameyaReq model)
        {


            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.Mobile = model.Mobile;

                }
                else
                {

                    D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(model.Amount), "0");
                    DenominationId = D.ID;
                    //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                    //{
                    // DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, model.Amount, "0"));

                    if (DenominationId != 0)
                    {
                        try
                        {

                            if (!Validates.CheckMobileNumber(model.Mobile))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                                log_in.Mobile = model.Mobile;

                            }
                            else if (decimal.Parse(model.Amount) == 0)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = model.Mobile;
                            }
                            else
                            {
                                log_in.UserId = UserId.ToString();
                                log_in.CenterID = LoginedUser.AccountID;
                                //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                                DB_Fee.GetFees(DenominationId, decimal.Parse(model.Amount), int.Parse(LoginedUser.AccountID), out added_money);
                                total_inv = decimal.Parse(model.Amount) + added_money;

                                cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());
                                if (!Validates.CheckLimit(ServId, Single.Parse(model.Amount), out MaxLimit, out MinLimit, out Msg))
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                    log_in.Mobile = model.Mobile;
                                    log_in.Request_id = RequestID.ToString();

                                }

                                else
                                {
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, Convert.ToSingle(model.Amount), model.Mobile, LoginedUser.ChannelIdentifier);
                                        log_in.ServName = "الجمعية";

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));

                                        //No Integration

                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ElGameya_send",
                                                                                 decimal.Parse(model.Amount.ToString()),
                                                                                added_money
                                                                                 , 1,
                                                                                UserId, model.Mobile.ToString()));


                                        if (DepositeId > 0)
                                        {
                                            log_in.Customer_Code = "";
                                            log_in.Amount = model.Amount.ToString();
                                            log_in.AddedMoney = added_money.ToString();
                                            log_in.Total_Amount = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();

                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            log_in.AddedTime = DateTime.Now.ToString();
                                            log_in.Mobile = model.Mobile;
                                            log_in.Request_id = RequestID.ToString();
                                            log_in.totalWithAddedMoney = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();

                                            //DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                            //                                      ServId, int.Parse(DR["Id"].ToString())));

                                            log_in.Invoice_num = DepositeId.ToString();

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(model.Amount.ToString()) +
                                                            added_money), Convert.ToDecimal(model.Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                            api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) });
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(model.Amount));
                                            commission.Exeucte();
                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                            log_in.Mobile = model.Mobile;
                                            log_in.Request_id = RequestID.ToString();

                                        }
                                        //DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Etisalat_pay",
                                        //                            msg, 145));


                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                        log_in.Mobile = model.Mobile;
                                        log_in.Request_id = RequestID.ToString();

                                    }
                                }
                            }
                        }
                        catch (SqlException sqlex)
                        {

                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);




                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
                    //}
                    //else
                    //{
                    //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    log_in.Code = "-203";
                    //    log_in.Mobile = model.Mobile;
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                    //}

                }
            }
            catch (System.Exception ex)
            {

                log_in.AddedMoney = added_money.ToString();
                log_in.Customer_Code = "";
                log_in.Amount = model.Amount.ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Total_Amount = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();
                log_in.totalWithAddedMoney = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);

                log_in.Mobile = model.Mobile;
                log_in.AddedTime = DateTime.Now.ToString();
                log_in.Invoice_num = DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM", ServId, UserId).ToString();


                log_in.Request_id = RequestID.ToString();
                RequestStatus = 4;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) });

            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            return log_in;


        }


        [HttpPost]
        [Tokenization]
        public Mobinil Payment([FromBody] ElGameyaReq model)
        {


            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);



            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.Mobile = model.Mobile;

                }
                else
                {

                    D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(model.Amount), "0");

                    //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                    //{
                    // DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, model.Amount, "0"));

                    if (D.ID != 0)
                    {
                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                        try
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.Mobile, null, D.ID, int.Parse(LoginedUser.UserId));

                            //Logging Client Request
                            L = new Logging("BillingAccount : " + model.Mobile + "-DenominationID:" + D.ID + "-TotalAmount:" + model.Amount + "-HostTransactionId:" + model.HostTransactionId, ProviderServiceRequestID, 1);
                            L.Exeucte();


                            if (!Validates.CheckMobileNumber(model.Mobile))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                                log_in.Mobile = model.Mobile;

                            }
                            else if (decimal.Parse(model.Amount) == 0)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = model.Mobile;
                            }
                            else
                            {
                                log_in.UserId = UserId.ToString();
                                log_in.CenterID = LoginedUser.AccountID;
                                //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                                DB_Fee.GetFees(DenominationId, decimal.Parse(model.Amount), int.Parse(LoginedUser.AccountID), out added_money);

                                total_inv = decimal.Parse(model.Amount) + added_money;


                                cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());
                                if (!Validates.CheckLimit(ServId, Single.Parse(model.Amount), out MaxLimit, out MinLimit, out Msg))
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                    log_in.Mobile = model.Mobile;
                                    log_in.Request_id = RequestID.ToString();

                                }

                                else
                                {
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, Convert.ToSingle(model.Amount), model.Mobile, LoginedUser.ChannelIdentifier);
                                        log_in.ServName = "الجمعية";

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));
                                        //Logging Client Request
                                        L = new Logging("BillingAccount : " + model.Mobile + "-DenominationID:" + D.ID, ProviderServiceRequestID, 1);
                                        L.Exeucte();

                                        string js_file = "";
                                        Integeration.Instance.GetPSC(PSC, D.ID);
                                        //PSC[0] = "http://164.160.104.66:7001/Elgameya/api";

                                        PaymentElGameya PE = new PaymentElGameya();
                                        PE.amount = double.Parse(model.Amount);
                                        PE.mobileNumber = model.Mobile;
                                        PE.requestID = NewRequestId;
                                        //PE.isCompany = true;

                                        //Logging Provider Request
                                        L = new Logging(JsonConvert.SerializeObject(PE) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                        L.Exeucte();


                                        js_file = IL_Middleware.Connect(PE, PSC, "", "Basic ");

                                        //Logging Provider Response
                                        L = new Logging(js_file, ProviderServiceRequestID, 4);
                                        L.Exeucte();
                                        //js_file="{ \"code\":401,\"amount\":0.0,\"message\":\"The selected mobile number is invalid  \"}";
                                        if (Validates.CheckJSON(js_file))
                                        {
                                            JObject o = JObject.Parse(js_file);

                                            if (o["code"].ToString() == "200")
                                            {




                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ElGameya_send",
                                                                                     decimal.Parse(model.Amount.ToString()),
                                                                                     added_money
                                                                                     , 1,
                                                                                    UserId, model.Mobile.ToString()));


                                                if (DepositeId > 0)
                                                {
                                                    log_in.Customer_Code = "";
                                                    log_in.Amount = model.Amount.ToString();
                                                    log_in.AddedMoney = added_money.ToString();
                                                    log_in.Total_Amount = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();

                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                    log_in.AddedTime = DateTime.Now.ToString();
                                                    log_in.Mobile = model.Mobile;
                                                    log_in.Request_id = RequestID.ToString();
                                                    log_in.totalWithAddedMoney = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();

                                                    //DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                    //                                      ServId, int.Parse(DR["Id"].ToString())));

                                                    log_in.Invoice_num = DepositeId.ToString();

                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(model.Amount.ToString()) +
                                                                   added_money), Convert.ToDecimal(model.Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(model.Amount));
                                                    commission.Exeucte();
                                                }
                                                else
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                                    log_in.Mobile = model.Mobile;
                                                    log_in.Request_id = RequestID.ToString();
                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                }
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }
                                        }
                                        else if (js_file.Contains("timed out"))
                                        {
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ElGameya_send",
                                                                                 decimal.Parse(model.Amount.ToString()),
                                                                                 added_money
                                                                                 , 1,
                                                                                UserId, model.Mobile.ToString()));


                                            if (DepositeId > 0)
                                            {
                                                log_in.Customer_Code = "";
                                                log_in.Amount = model.Amount.ToString();
                                                log_in.AddedMoney = added_money.ToString();
                                                log_in.Total_Amount = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();

                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.Mobile = model.Mobile;
                                                log_in.Request_id = RequestID.ToString();
                                                log_in.totalWithAddedMoney = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();

                                                //DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                //                                      ServId, int.Parse(DR["Id"].ToString())));

                                                log_in.Invoice_num = DepositeId.ToString();

                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(model.Amount.ToString()) +
                                                               added_money), Convert.ToDecimal(model.Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(model.Amount));
                                                commission.Exeucte();
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                                log_in.Mobile = model.Mobile;
                                                log_in.Request_id = RequestID.ToString();
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }
                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                            log_in.Mobile = model.Mobile;
                                            log_in.Request_id = RequestID.ToString();
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                        log_in.Mobile = model.Mobile;
                                        log_in.Request_id = RequestID.ToString();

                                    }
                                }
                            }
                        }
                        catch (SqlException sqlex)
                        {

                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);




                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
                    //}
                    //else
                    //{
                    //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    log_in.Code = "-203";
                    //    log_in.Mobile = model.Mobile;
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                    //}

                }
            }
            catch (System.Exception ex)
            {



                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Customer_Code = "";
                log_in.Amount = model.Amount.ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Total_Amount = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();
                log_in.totalWithAddedMoney = (decimal.Parse(model.Amount.ToString()) + added_money).ToString();
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);

                log_in.Mobile = model.Mobile;
                log_in.AddedTime = DateTime.Now.ToString();
                log_in.Invoice_num = DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM", ServId, UserId).ToString();


                log_in.Request_id = RequestID.ToString();
                RequestStatus = 4;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            return log_in;


        }
    }
}

















