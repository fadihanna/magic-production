using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Data;
using System.Collections.Specialized;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using Newtonsoft.Json;
using MomknServices.IntegerationLayer;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using MomknServices.Classes.DAO;
using System.Web.Script.Serialization;
using System.Net;
using System.IO;

namespace MomknServices.Controllers
{
    public class MobinilController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 7, DenominationId = 364, UserId = 0, ProviderServiceRequestID = 0;
        string[] PSC = new string[4];
        Mobinil log_in = new Mobinil();
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        int error = 0;
        Logging L = new Logging();

        IAccountsApi api;
        public MobinilController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private int get_request_id(string Tele_number, string UserId, int transactions_types_id)
        {


            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "TE_proc_log_Telecom",
                                                                         "Orange", Tele_number, 0, transactions_types_id, 0,
                                                                         UserId));

            return DepositeId;




        }



        //[HttpGet]
        //[Tokenization]
        //public Mobinil Mobinil(/*String UserName, string Password, string CenterID, */string Mobile, string Language = "ar")
        //{
        //    UserData LoginedUser = new Models.UserData();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    UserId = Convert.ToInt32(LoginedUser.UserId);

        //    ServId = 7;
        //    log_in.ServId = 364.ToString();

        //    try
        //    {
        //        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

        //        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
        //            log_in.Mobile = Mobile;

        //        }
        //        else
        //        {
        //            decimal added_money = 0;


        //            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
        //            //{
        //            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
        //            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
        //            if (DenominationId != 0)
        //            {
        //                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Mobile, null, DenominationId, int.Parse(LoginedUser.UserId));

        //                //Logging Client Request
        //                L = new Logging("BillingAccount : " + Mobile + "-DenominationID:" + DenominationId, ProviderServiceRequestID, 1);
        //                L.Exeucte();

        //                string js_file = "";
        //                //Integeration.Instance.DenominationID = DenominationId;
        //                Integeration.Instance.GetPSC(PSC, DenominationId);
        //                var client = new WebClientEx();
        //                client.Timeout = int.Parse(PSC[1]);
        //                client.Encoding = Encoding.UTF8;
        //                //http://10.90.3.150:7001/OrangeTest/bill/?requestId=123456&billingAccount=1200341116&isCompany=0
        //                //var url = PSC[0] + "requestId=1001" + "&mobile=" + Mobile + "&userName=" + PSC[2] + "&password=" + PSC[3];
        //                //PSC[0] = "http://164.160.104.66:7001/Orange/bill";
        //                var url = PSC[0] + "?requestId=" + ProviderServiceRequestID + "&billingAccount=" + Mobile + "&isCompany=0";

        //                //Logging Provider Request
        //                L = new Logging(url, ProviderServiceRequestID, 3);
        //                L.Exeucte();

        //                var content = client.DownloadString(url);
        //                js_file = content.ToString();

        //                //Logging Provider Response
        //                L = new Logging(js_file, ProviderServiceRequestID, 4);
        //                L.Exeucte();


        //                JObject o = JObject.Parse(js_file);

        //                if (o["Code"].ToString() == "200")
        //                {



        //                    //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(o["Total_Amount"].ToString())).ToString();
        //                    DB_Fee.GetFees(DenominationId, decimal.Parse(o["Total_Amount"].ToString()), int.Parse(LoginedUser.AccountID), out added_money);
        //                    log_in.Customer_Code = "";
        //                    log_in.Amount = o["Total_Amount"].ToString();
        //                    log_in.AddedMoney = added_money.ToString();
        //                    log_in.Total_Amount = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();

        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
        //                    log_in.Mobile = Mobile;




        //                    log_in.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
        //                    log_in.AddedTime = DateTime.Now.ToString();
        //                    if (decimal.Parse(o["Total_Amount"].ToString()) <= 0)
        //                    {


        //                        log_in.Total_Amount = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
        //                        log_in.totalWithAddedMoney = added_money.ToString();
        //                    }

        //                    log_in.Request_id = o["request_id"].ToString();

        //                    string actions = DB.ExecuteNonQuery(ConnectionString2, "mobinil_request_insert", int.Parse(LoginedUser.AccountID), Mobile, log_in.Request_id, log_in.Amount).ToString();
        //                }
        //                else
        //                {
        //                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["Code"].ToString()), DS.ServiceProviderID, Language);
        //                    DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["Message"].ToString());
        //                    log_in.Mobile = Mobile;

        //                    log_in.AddedTime = DateTime.Now.ToString();
        //                }
        //            }
        //            else
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
        //                log_in.Mobile = Mobile;
        //            }
        //            //}



        //            //else
        //            //{
        //            //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
        //            //    log_in.Code = "-204";
        //            //    log_in.Mobile = Mobile;
        //            //}
        //        }


        //    }
        //    catch (System.Exception ex)
        //    {
        //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
        //        log_in.Mobile = Mobile;

        //    }




        //    log_in.Message = DtMsg.Rows[0][1].ToString();
        //    log_in.Code = DtMsg.Rows[0][0].ToString();

        //    if (ProviderServiceRequestID != 0)
        //    {
        //        //Logging Client Response
        //        L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 2);
        //        L.Exeucte();
        //    }

        //    return log_in;

        //}

        //[HttpGet]
        //[Tokenization]
        //public Mobinil Mobinil(/*String UserName, string Password, string CenterID,*/ string Mobile, string total_amount, string HostTransactionId = "0", string Language = "ar")
        //{

        //    UserData LoginedUser = new Models.UserData();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    UserId = Convert.ToInt32(LoginedUser.UserId);
        //    decimal added_money = 0;

        //    decimal Amount = 0;
        //    int DepositeId = 0;


        //    int invoice_id = 0;
        //    decimal total_inv = 0;
        //    int NewRequestId = 0;
        //    string TransactionId = "";

        //    int RequestStatus = 1;

        //    try
        //    {


        //        //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
        //        //{
        //        D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
        //        //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
        //        DenominationId = D.ID;
        //        DenominationId = 364;
        //        if (DenominationId != 0)
        //        {
        //            try
        //            {



        //                log_in.UserId = UserId.ToString();

        //                log_in.CenterID = LoginedUser.AccountID;

        //                DB_Fee.GetFees(DenominationId, decimal.Parse(total_amount), int.Parse(LoginedUser.AccountID), out added_money);

        //                Amount = decimal.Parse(total_amount);
        //                total_inv = Amount + added_money;



        //                decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

        //                if ((Amount < decimal.Parse(D.MinValue.ToString()) || Amount > decimal.Parse(D.MaxValue.ToString())))
        //                {
        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);

        //                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
        //                    log_in.Mobile = Mobile;


        //                }

        //                else
        //                {
        //                    if (total_inv <= cBalance)
        //                    {
        //                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Mobile, null, DenominationId, int.Parse(LoginedUser.UserId));

        //                        //Logging Client Request
        //                        L = new Logging("BillingAccount : " + Mobile + "-DenominationID:" + DenominationId + "-TotalAmount:" + total_amount + "-HostTransactionId:" + HostTransactionId, ProviderServiceRequestID, 1);
        //                        L.Exeucte();

        //                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice_mobinil", 7, Mobile));

        //                        if (DepositeId == 0)
        //                        {

        //                            invoice_id = get_request_id(Mobile, UserId.ToString(), 1);
        //                            NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, (float)Amount, Mobile, LoginedUser.ChannelIdentifier);
        //                            api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));
        //                            //Integeration.Instance.DenominationID = DenominationId;
        //                            Integeration.Instance.GetPSC(PSC, DenominationId);

        //                            //PSC[0] = "http://164.160.104.66:7001/Orange/bill";
        //                            PaymentOrangeMobile POM = new PaymentOrangeMobile();
        //                            POM.amount = (float)Amount;
        //                            POM.billingAccount = Mobile;
        //                            POM.requestId = NewRequestId.ToString();
        //                            POM.isCompany = false;

        //                            //Logging Provider Request
        //                            L = new Logging(JsonConvert.SerializeObject(POM) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
        //                            L.Exeucte();


        //                            //Connect Switch

        //                            string responseString = IL_Middleware.Connect(POM, PSC, "", "Basic ");

        //                            //Logging Provider Response
        //                            L = new Logging(responseString,ProviderServiceRequestID, 4);
        //                            L.Exeucte();

        //                            //var client = new WebClientEx();
        //                            //client.Timeout = int.Parse(PSC[1]);
        //                            //client.Encoding = Encoding.UTF8;

        //                            //var values = new NameValueCollection();
        //                            //error = 1;
        //                            //var response = client.UploadValues(PSC[0] + "request_id=" + invoice_id.ToString() + "&mobile=" + Mobile + "&userName=" + PSC[2] + "&password=" + PSC[3] + "&amount=" + Amount, values);

        //                            //var responseString = Encoding.Default.GetString(response);
        //                            error = 2;
        //                            if (string.IsNullOrEmpty(responseString))
        //                            {
        //                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);

        //                                RequestStatus = 3;
        //                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

        //                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
        //                                log_in.AddedTime = DateTime.Now.ToString();
        //                                log_in.Mobile = Mobile;

        //                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
        //                                DB.ExecuteNonQuery(ConnectionString2, "updateTE_log_Telecom", invoice_id, responseString.ToString());

        //                            }
        //                            else
        //                            {
        //                                if (Validates.CheckJSON(responseString))
        //                                {
        //                                    JObject o = JObject.Parse(responseString);

        //                                    if (o["Code"].ToString() == "200" || o["Code"].ToString() == "201" )
        //                                    {
        //                                        try
        //                                        {


        //                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_send_V1",
        //                                                                             "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
        //                                                                             added_money
        //                                                                             , 1,
        //                                                                            UserId, ""));

        //                                            RequestStatus = 2;
        //                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                            Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update", responseString.ToString(), 7, DepositeId));
        //                                            log_in.Code = "200";
        //                                            if (o["Code"].ToString() == "200")
        //                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

        //                                            else
        //                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);

        //                                            log_in.AddedTime = DateTime.Now.ToString();
        //                                            log_in.Mobile = Mobile;

        //                                            log_in.Amount = total_amount.ToString();
        //                                            log_in.AddedMoney = added_money.ToString();
        //                                            log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
        //                                            log_in.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
        //                                            log_in.Invoice_num = DepositeId.ToString();

        //                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
        //                                                          added_money), Convert.ToDecimal(Amount), added_money, 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

        //                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
        //                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
        //                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
        //                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
        //                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
        //                                            commission.Exeucte();
        //                                        }
        //                                        catch (System.Exception ex2)
        //                                        {

        //                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select MAX(Id) from Invoice where cast(AddedTime as date)=cast(GETDATE() as date) and UserId='" + UserId + "'"));
        //                                        }
        //                                    }
        //                                    else if (o["Code"].ToString() == "-100" || o["Code"].ToString() == "-102")
        //                                    {
        //                                        if (o["Code"].ToString() == "-102")
        //                                        {
        //                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);

        //                                        }
        //                                        else if (o["Code"].ToString() == "-100")
        //                                        {

        //                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);

        //                                        }


        //                                        RequestStatus = 3;

        //                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        log_in.AddedTime = DateTime.Now.ToString();
        //                                        log_in.Mobile = Mobile;
        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

        //                                        DB.ExecuteNonQuery(ConnectionString2, "updateTE_log_Telecom", invoice_id, responseString.ToString());
        //                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
        //                                    }
        //                                    else
        //                                    {
        //                                        RequestStatus = 3;

        //                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
        //                                        log_in.AddedTime = DateTime.Now.ToString();
        //                                        log_in.Mobile = Mobile;
        //                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
        //                                        DB.ExecuteNonQuery(ConnectionString2, "updateTE_log_Telecom", invoice_id, responseString.ToString());
        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
        //                                    }
        //                                }
        //                                else if(responseString.Contains("The operation has timed out"))
        //                                {
        //                                    try
        //                                    {

        //                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_send_V1",
        //                                                                                                                      "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
        //                                                                                                                      added_money
        //                                                                                                                      , 1,
        //                                                                                                                     UserId, ""));

        //                                        RequestStatus = 4;
        //                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update", responseString.ToString(), 7, DepositeId));


        //                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);

        //                                        log_in.AddedTime = DateTime.Now.ToString();
        //                                        log_in.Mobile = Mobile;

        //                                        log_in.Amount = total_amount.ToString();
        //                                        log_in.AddedMoney = added_money.ToString();
        //                                        log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
        //                                        log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
        //                                        log_in.Invoice_num = DepositeId.ToString();

        //                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
        //                                                      added_money), Convert.ToDecimal(Amount), added_money, 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

        //                                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
        //                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
        //                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
        //                                        commission.Exeucte();
        //                                    }
        //                                    catch (System.Exception ex2)
        //                                    {

        //                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select MAX(Id) from Invoice where cast(AddedTime as date)=cast(GETDATE() as date) and UserId='" + UserId + "'"));
        //                                    }
        //                                }

        //                                else
        //                                {
        //                                    RequestStatus = 3;

        //                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
        //                                    log_in.AddedTime = DateTime.Now.ToString();
        //                                    log_in.Mobile = Mobile;
        //                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
        //                                    DB.ExecuteNonQuery(ConnectionString2, "updateTE_log_Telecom", invoice_id, responseString.ToString());
        //                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
        //                                }
        //                            }

        //                        }
        //                        else
        //                        {
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
        //                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
        //                            log_in.Mobile = Mobile;
        //                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));

        //                        }




        //                    }
        //                    else
        //                    {
        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
        //                        log_in.Mobile = Mobile;


        //                    }
        //                }
        //            }
        //            catch (SqlException sqlex)
        //            {
        //                if (sqlex.Message.Contains("Cannot insert duplicate key"))

        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
        //                else
        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

        //                log_in.Mobile = Mobile;



        //            }
        //        }
        //        else
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

        //            log_in.Mobile = Mobile;
        //        }
        //        //}
        //        //else
        //        //{
        //        //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
        //        //    log_in.Code = "-203";
        //        //    log_in.Mobile = Mobile;
        //        //    RequestStatus = 3;
        //        //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
        //        //}


        //    }
        //    catch (System.Exception ex)
        //    {


        //        if (ex.Message.ToString() == "The operation has timed out")
        //        {
        //            RequestStatus = 2;
        //            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_send_V1",
        //                                                                            "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
        //                                                                            added_money, 1, UserId, ""));

        //            Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update", ex.Message.ToString(), 7, DepositeId));
        //            invoice_id = DepositeId;
        //            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
        //                                                           added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(invoice_id), "", false, NewRequestId).ToString();
        //            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, total_inv);
        //            commission.Exeucte();
        //        }
        //        else
        //        {
        //            try
        //            {
        //                invoice_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CheckPaymentTransaction", ServId, Mobile, total_amount).ToString());
        //            }
        //            catch
        //            {
        //            }
        //        }

        //        if (invoice_id != 0)
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
        //        }
        //        else
        //        {
        //            RequestStatus = 3;
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
        //            DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
        //                        , LoginedUser.AccountID, UserId, Mobile, log_in.Total_Amount, "Orange Api", DtMsg.Rows[0][1].ToString(), ex.Message.ToString(), invoice_id.ToString()));

        //        }
        //        log_in.AddedMoney = added_money.ToString();
        //        log_in.Customer_Code = "";
        //        log_in.Amount = Amount.ToString();
        //        log_in.AddedMoney = added_money.ToString();
        //        log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
        //        log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
        //        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

        //        log_in.Mobile = Mobile;
        //        log_in.AddedTime = DateTime.Now.ToString();
        //        log_in.Invoice_num = invoice_id.ToString();
        //        int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", LoginedUser.AccountID,
        //                                              "", ex.Message + ":" + error + ":" + PSC[0], "Mobinil"));
        //    }
        //    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
        //    log_in.Message = DtMsg.Rows[0][1].ToString();
        //    log_in.Code = DtMsg.Rows[0][0].ToString();
        //    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
        //    log_in.TransactionId = TransactionId;
        //    if (ProviderServiceRequestID != 0)
        //    {
        //        //Logging Client Response
        //        L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 2);
        //        L.Exeucte();
        //    }
        //    return log_in;

        //}


        [HttpGet]
        [Tokenization]
        public Mobinil Mobinil(/*String UserName, string Password, string CenterID, */string Mobile, string Language = "ar")
        {
            //SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            ProviderResponse PR = new ProviderResponse();
            ServId = 7;
            log_in.ServId = ServId.ToString();

            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Mobile = Mobile;

                }
                else
                {
                    decimal added_money = 0;


                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Mobile, null, DenominationId, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging("BillingAccount : " + Mobile + "-DenominationID:" + DenominationId, ProviderServiceRequestID, 1);
                        L.Exeucte();

                        //string js_file = "";
                        //Integeration.Instance.DenominationID = DenominationId;
                        //Integeration.Instance.GetPSC(PSC, DenominationId);

                        //PSC[3] = IL_Middleware.GetToken(DenominationId);
                        //var client = new WebClientEx();
                        //client.Timeout = int.Parse(PSC[1]);
                        //client.Encoding = Encoding.UTF8;
                        ////http://10.90.3.150:7001/OrangeTest/bill/?requestId=123456&billingAccount=1200341116&isCompany=0
                        ////var url = PSC[0] + "requestId=1001" + "&mobile=" + Mobile + "&userName=" + PSC[2] + "&password=" + PSC[3];
                        ////PSC[0] = "http://localhost:7001/Orange/bill/";
                        //var url = PSC[0] + "?requestId=" + ProviderServiceRequestID + "&billingAccount=" + Mobile + "&isCompany=0";

                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Mobile;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();

                        //var content = client.DownloadString(url);
                        //js_file = content.ToString();

                        //PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + DS.ProviderCode + "/inquiry", "Bearer ");
                        Mobinil_Inquiry_Result(Mobile, ProviderServiceRequestID.ToString()); //IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + DS.ProviderCode + "/inquiry", "Bearer ");
                        PR = new ProviderResponse() { Code = int.Parse(log_in.Code), Message = log_in.Message };


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        if (PR.Code == 200)
                        {
                            //SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);

                            //if (o["Code"].ToString() == "200")
                            //{

                            //DB_Fee.GetFees(DenominationId, decimal.Parse(SIRS.totalAmount.ToString()), int.Parse(LoginedUser.AccountID), out added_money);

                            //var fees = GetServicesFees(ServId, log_in.Amount);
                            added_money = decimal.Parse(log_in.AddedMoney);

                            log_in.Customer_Code = "";
                            //log_in.Amount = log_in.Amount.ToString();
                            log_in.AddedMoney = added_money.ToString();
                            log_in.Total_Amount = (decimal.Parse(log_in.Amount) + added_money).ToString();

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                            log_in.Mobile = Mobile;




                            //log_in.totalWithAddedMoney = (decimal.Parse(log_in.Amount) + added_money).ToString();
                            log_in.AddedTime = DateTime.Now.ToString();
                            if (decimal.Parse(log_in.Total_Amount) <= 0)
                            {


                                log_in.Total_Amount = (decimal.Parse(log_in.Amount) + added_money).ToString();
                                log_in.totalWithAddedMoney = added_money.ToString();
                            }

                            log_in.Request_id = ProviderServiceRequestID.ToString();
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            string actions = DB.ExecuteNonQuery(ConnectionString2, "mobinil_request_insert", int.Parse(LoginedUser.AccountID), Mobile, log_in.Request_id, log_in.Amount).ToString();
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, Language);
                            //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["Message"].ToString());
                            log_in.Mobile = Mobile;
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            log_in.AddedTime = DateTime.Now.ToString();
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        log_in.Mobile = Mobile;
                    }
                    //}



                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-204";
                    //    log_in.Mobile = Mobile;
                    //}
                }


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                log_in.Mobile = Mobile;

            }




            log_in.Message = log_in.Message;// DtMsg.Rows[0][1].ToString();
            log_in.Code = log_in.Code;// DtMsg.Rows[0][0].ToString();

            //log_in.Message = DtMsg.Rows[0][1].ToString();
            //log_in.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return log_in;

        }

        [HttpGet]
        [Tokenization]
        public Mobinil Mobinil(/*String UserName, string Password, string CenterID,*/ string Mobile, string total_amount, string HostTransactionId = "0", string Language = "ar")
        {
            //ProviderResponse PR = new ProviderResponse();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            decimal added_money = 0;

            Single Amount = 0;
            int DepositeId = 0, invoice_id = 0, NewRequestId = 0, RequestStatus = 1;

            string TransactionId = "";




            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                DenominationId = D.ID;
                DenominationId = 364;
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                if (DenominationId != 0)
                {
                    try
                    {



                        log_in.UserId = UserId.ToString();

                        log_in.CenterID = LoginedUser.AccountID;
                        //DB_Fee.GetFees(DenominationId, decimal.Parse(total_amount), int.Parse(LoginedUser.AccountID), out added_money);

                        //var fees = GetServicesFees(ServId, total_amount);
                        var amount = decimal.Parse(total_amount);
                        decimal addedMoney = 0;
                        if (amount >= 1 && amount <= 60)
                            addedMoney = 2;
                        else if (amount > 60 && amount <= 120)
                            addedMoney = 3;
                        else if (amount > 120 && amount <= 180)
                            addedMoney = 3.5m;
                        else if (amount > 180 && amount <= 240)
                            addedMoney = 4;
                        else if (amount > 240 && amount <= 1500)
                            addedMoney = 4.5m;
                        else if (amount > 1500 && amount <= 1000000000)
                            addedMoney = 5;

                        added_money = addedMoney;

                        Single total_inv;
                        Amount = Single.Parse(total_amount);
                        total_inv = Amount + Single.Parse(added_money.ToString());


                        Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

                        if ((Amount < float.Parse(D.MinValue.ToString()) || Amount > float.Parse(D.MaxValue.ToString())))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);

                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            log_in.Mobile = Mobile;


                        }

                        else
                        {
                            if (total_inv <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Mobile, null, DenominationId, int.Parse(LoginedUser.UserId));

                                //Logging Client Request
                                L = new Logging("BillingAccount : " + Mobile + "-DenominationID:" + DenominationId + "-TotalAmount:" + total_amount + "-HostTransactionId:" + HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice_mobinil",
                                                              7, Mobile));

                                if (DepositeId == 0)
                                {

                                    invoice_id = get_request_id(Mobile, UserId.ToString(), 1);
                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, Amount, Mobile, LoginedUser.ChannelIdentifier);
                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));
                                    send_invoice(Mobile, total_amount, NewRequestId.ToString());

                                    //Integeration.Instance.GetPSC(PSC, DenominationId);
                                    //PSC[0] = "http://10.90.3.106:8087/momknswitch/api/v1.0/";
                                    //PSC[1] = "backend";
                                    //PSC[2] = "BackendP@ssw0rd";
                                    //PSC[0] = "http://localhost:7001/Orange/bill/";
                                    //PaymentOrangeMobile POM = new PaymentOrangeMobile();
                                    //POM.amount = Amount;
                                    //POM.billingAccount = Mobile;
                                    //POM.requestId = NewRequestId.ToString();
                                    //POM.isCompany = false;

                                    //SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    //SPRT.amount = decimal.Parse(Amount.ToString());
                                    //SPRT.requestId = NewRequestId.ToString();
                                    //SPRT.billingAccount = Mobile;
                                    //SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    var request = string.Format(@"http://localhost:8300/api/Momken/MobinilBillPayment?Mobile={0}&total_amount={1}&", Mobile, total_amount);
                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(request) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();

                                    //DS.ProviderCode = "41";
                                    //Connect Switch
                                    //PSC[3] = IL_Middleware.GetToken(DenominationId);

                                    //PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + DS.ProviderCode + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 4);
                                    L.Exeucte();

                                    //var client = new WebClientEx();
                                    //client.Timeout = int.Parse(PSC[1]);
                                    //client.Encoding = Encoding.UTF8;

                                    //var values = new NameValueCollection();
                                    //error = 1;
                                    //var response = client.UploadValues(PSC[0] + "request_id=" + invoice_id.ToString() + "&mobile=" + Mobile + "&userName=" + PSC[2] + "&password=" + PSC[3] + "&amount=" + Amount, values);

                                    //var responseString = Encoding.Default.GetString(response);
                                    error = 2;
                                    if (log_in.Code == "200")
                                    {
                                        //SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        try
                                        {
                                            if (log_in.Code == "200")
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_sendMagic",
                                                                                 "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                 added_money
                                                                                 , 1,
                                                                                UserId, "", log_in.TransactionId));

                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update", log_in.Message, 7, DepositeId));

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.Mobile = Mobile;

                                                //log_in.Amount = total_amount.ToString();
                                                //log_in.AddedMoney = added_money.ToString();
                                                //log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                                //log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                log_in.Invoice_num = DepositeId.ToString();

                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                              added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(total_inv.ToString()));
                                                commission.Exeucte();
                                            }
                                            else
                                            {
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.Mobile = Mobile;

                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                                DB.ExecuteNonQuery(ConnectionString2, "updateTE_log_Telecom", invoice_id, log_in.Message);
                                                DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, Language);
                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }
                                        }
                                        catch (System.Exception ex2)
                                        {

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select MAX(Id) from Invoice where cast(AddedTime as date)=cast(GETDATE() as date) and UserId='" + UserId + "'"));
                                        }

                                    }
                                    else if (log_in.Code == "-200")
                                    {
                                        try
                                        {

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_sendEgypt",
                                                                             "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                             added_money
                                                                             , 1,
                                                                            UserId, "", log_in.TransactionId));

                                            RequestStatus = 4;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update", log_in.Message.ToString(), 7, DepositeId));


                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);

                                            log_in.AddedTime = DateTime.Now.ToString();
                                            log_in.Mobile = Mobile;

                                            //log_in.Amount = total_amount.ToString();
                                            //log_in.AddedMoney = added_money.ToString();
                                            log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                            log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                            log_in.Invoice_num = DepositeId.ToString();

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                          added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        }
                                        catch (System.Exception ex2)
                                        {

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select MAX(Id) from Invoice where cast(AddedTime as date)=cast(GETDATE() as date) and UserId='" + UserId + "'"));
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, Language);

                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.Mobile = Mobile;

                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DB.ExecuteNonQuery(ConnectionString2, "updateTE_log_Telecom", invoice_id, log_in.Message);
                                    }


                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    log_in.Mobile = Mobile;
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));

                                }




                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                log_in.Mobile = Mobile;


                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                        log_in.Mobile = Mobile;



                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                    log_in.Mobile = Mobile;
                }
                //}
                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    log_in.Mobile = Mobile;
                //    RequestStatus = 3;
                //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                //}


            }
            catch (System.Exception ex)
            {


                if (ex.Message.ToString() == "The operation has timed out")
                {
                    RequestStatus = 2;
                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_sendMagic",
                                                                                    "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                   added_money, 1, UserId, "", log_in.TransactionId));

                    Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update", ex.Message.ToString(), 7, DepositeId));
                    invoice_id = DepositeId;
                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                  added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(invoice_id), "", false, NewRequestId).ToString();
                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                }
                else
                {
                    try
                    {
                        invoice_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CheckPaymentTransaction", ServId, Mobile, total_amount).ToString());
                    }
                    catch
                    {
                    }
                }

                if (invoice_id != 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                }
                else
                {
                    RequestStatus = 3;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                , LoginedUser.AccountID, UserId, Mobile, log_in.Total_Amount, "Orange Api", DtMsg.Rows[0][1].ToString(), ex.Message.ToString(), invoice_id.ToString()));

                }
                log_in.AddedMoney = added_money.ToString();
                log_in.Customer_Code = "";
                log_in.Amount = Amount.ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                log_in.Mobile = Mobile;
                log_in.AddedTime = DateTime.Now.ToString();
                log_in.Invoice_num = invoice_id.ToString();
                int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", LoginedUser.AccountID,
                                                      "", ex.Message + ":" + error + ":" + PSC[0], "Mobinil"));
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 2);
                L.Exeucte();
            }
            return log_in;
        }
        private Mobinil send_invoice(string mobile, string totalAmount, string requestId)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8050/api/Momken/MobinilBillPayment?mobile={0}&totalAmount={1}&requesId={2}", mobile, totalAmount, requestId);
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
                    log_in = new JavaScriptSerializer().Deserialize<Mobinil>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        private Mobinil Mobinil_Inquiry_Result(string mobile, string requestId)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8300/api/Momken/MobinilBillInquiry?mobile={0}&requestId={1}", mobile, requestId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    log_in = new JavaScriptSerializer().Deserialize<Mobinil>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        private FeesModel GetServicesFees(int servId, string amount)
        {
            FeesModel feesModel = new FeesModel();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/GetServicesFees?servId={0}&amount={1}", servId, amount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    feesModel = new JavaScriptSerializer().Deserialize<FeesModel>(response);
                }
            }
            catch (System.Exception ex)
            {
            }
            return feesModel;
        }
    }
}
