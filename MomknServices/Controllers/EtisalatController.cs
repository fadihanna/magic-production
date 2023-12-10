using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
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
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.IO;
using System.Web.Script.Serialization;

namespace MomknServices.Controllers
{
    public class EtisalatController : ApiController
    {


        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 29, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        Etisalat log_in = new Etisalat();
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;

        public EtisalatController()
        {
        }

        [HttpGet]
        [Tokenization]
        public Etisalat Etisalat(/*String UserName, string Password, string CenterID,*/ string RequestID, string ServiceType, string Mobile, string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {
                if (ServiceType == "mob")
                {
                    ServId = 29;

                }
                else if (ServiceType == "int")
                {
                    ServId = 24;
                }
                log_in.ServId = ServId.ToString();

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Mobile = Mobile;

                }
                else
                {



                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        if ((Validates.CheckMobileNumber(Mobile) && ServiceType == "mob") || (Validates.CheckLandLineNumber(Mobile) && ServiceType == "int"))
                        {
                            Etisalat_Inquiry_Result(RequestID, ServiceType, Mobile);
                            if (false)
                            {
                                log_in.UserId = UserId.ToString();
                                log_in.CenterID = LoginedUser.AccountID;

                                string responseString = "";

                                //Integeration.Instance.DenominationID = DenominationId;
                                Integeration.Instance.GetPSC(PSC, DenominationId);
                                //PSC[0] = "http://164.160.104.66:7001/Etisalat/bill?";

                                var client = new WebClient();


                                var url = PSC[0] + "request_id=" + RequestID + "&phone=" + Mobile + "&userName=" + PSC[2] + "&password=" + PSC[3] + "&amount=1";

                                var content = client.DownloadString(url);
                                responseString = content.ToString();
                                if (Validates.CheckJSON(responseString))
                                {

                                    JObject o = JObject.Parse(responseString);
                                    if (o["Code"].ToString() == "200")
                                    {
                                        log_in.Customer_Code = Mobile;
                                        log_in.Amount = o["Total_Amount"].ToString();
                                        decimal added_money = 0;
                                        DB_Fee.GetFees(DenominationId, decimal.Parse(o["Total_Amount"].ToString()), int.Parse(LoginedUser.AccountID), out added_money);

                                        log_in.AddedMoney = added_money.ToString();
                                        log_in.CreditAmount = "0";
                                        log_in.Total_Amount = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.Mobile = Mobile;
                                        log_in.Request_id = RequestID;
                                        log_in.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        if (decimal.Parse(o["Total_Amount"].ToString()) <= 0)
                                        {
                                            log_in.Total_Amount = "0";
                                            log_in.CreditAmount = o["Total_Amount"].ToString();
                                            log_in.AddedMoney = "0";
                                            log_in.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();

                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["Code"].ToString()), DS.ServiceProviderID, Language);
                                        DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["Message"].ToString());
                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                }
                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);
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
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-203";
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
            return log_in;

        }

        [HttpGet]
        [Tokenization]
        public Etisalat Etisalat(/*String UserName, string Password, string CenterID, */string RequestID, string ServiceType, string Mobile, string total_amount, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Etisalat etisalatResponse = new Etisalat();
            decimal Amount, total_inv;

            Amount = decimal.Parse(total_amount);
            int invoice_id = 0, DepositeId = 0; ;
            decimal added_money = 0;

            if (ServiceType == "mob")
            {
                ServId = 29;


            }
            else if (ServiceType == "int")
            {
                ServId = 24;

            }

            int NewRequestId = 0;
            string TransactionId = "", responseString = "";

            int RequestStatus = 1;





            try
            {

                //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(total_amount)).ToString();
                log_in.ServId = ServId.ToString();
                log_in.AddedMoney = added_money.ToString();

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                if ((Validates.CheckMobileNumber(Mobile) && ServiceType == "mob") || (Validates.CheckLandLineNumber(Mobile) && ServiceType == "int"))
                {
                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DenominationId = D.ID;
                    //DB_Fee.GetFees(DenominationId, decimal.Parse(total_amount), int.Parse(LoginedUser.AccountID), out added_money);
                    var fees = GetServicesFees(ServId, total_amount);
                    added_money = decimal.Parse(fees.Fees);
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));

                    if (DenominationId != 0)
                    {
                        try
                        {

                            log_in.UserId = UserId.ToString();
                            log_in.CenterID = LoginedUser.AccountID;

                            Amount = decimal.Parse(total_amount);
                            total_inv = Amount + added_money;

                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());
                            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);
                            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                                log_in.Mobile = Mobile;

                            }
                            else if (Amount <= 0)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = Mobile;
                                log_in.Request_id = RequestID;

                            }



                            else if (total_inv > cBalance)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                log_in.Mobile = Mobile;
                                log_in.Request_id = RequestID;


                            }
                            else if (total_inv < decimal.Parse(D.MinValue.ToString()) || total_inv > decimal.Parse(D.MaxValue.ToString()))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = Mobile;
                                log_in.Request_id = RequestID;

                            }



                            else
                            {

                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                             ServId, Mobile));

                                if (DepositeId == 0)
                                {
                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, Convert.ToSingle(Amount), Mobile, LoginedUser.ChannelIdentifier);

                                    if (false)
                                    {
                                        //Integeration.Instance.DenominationID = DenominationId;
                                        Integeration.Instance.GetPSC(PSC, DenominationId);
                                        //PSC[0] = "http://164.160.104.66:7001/Etisalat/bill?";
                                        var client = new WebClientEx();

                                        client.Timeout = int.Parse(PSC[1]); // Daft timeout period
                                        client.Encoding = Encoding.UTF8;

                                        var values = new NameValueCollection();
                                    }
                                    try
                                    {
                                        //var response = client.UploadValues(PSC[0] + "request_id=" + NewRequestId + "&phone=" + Mobile + "&userName=" + PSC[2] + "&password=" + PSC[3] + "&amount=" + Amount, values);
                                        //responseString = System.Text.Encoding.UTF8.GetString(response);
                                        etisalatResponse = send_invoice(RequestID, ServiceType, Mobile, total_amount);
                                        responseString = new JavaScriptSerializer().Serialize(etisalatResponse);
                                    }
                                    catch (Exception exp)
                                    {
                                        responseString = exp.Message;
                                    }
                                    if (Validates.CheckJSON(responseString))
                                    {
                                        JObject o = JObject.Parse(responseString);
                                        if (o["Code"].ToString() == "200")
                                        {
                                            if (ServId == 29)
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_egypt_sendMagic",
                                                                              "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()), added_money, 1, UserId, "", etisalatResponse.TransactionId));
                                            }

                                            if (ServId == 24)
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_int_sendMagic",
                                                                             "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()), added_money, 1, UserId, "", etisalatResponse.TransactionId));

                                            }

                                            invoice_id = DepositeId;

                                            log_in.Customer_Code = Mobile;
                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                            log_in.Amount = etisalatResponse.Amount;// o["Total_Amount"].ToString();

                                            log_in.Total_Amount = etisalatResponse.Total_Amount;// (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();

                                            log_in.AddedMoney = added_money.ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            log_in.Mobile = Mobile;
                                            log_in.Request_id = RequestID;


                                            log_in.totalWithAddedMoney = etisalatResponse.totalWithAddedMoney;// (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();

                                            log_in.Invoice_num = invoice_id.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                             added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                            log_in.AddedTime = DateTime.Now.ToString();

                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
                                            commission.Exeucte();
                                            try
                                            {
                                                log_in.Etisalat_num = etisalatResponse.Etisalat_num;// o["ProviderTransactionId"].ToString();

                                            }
                                            catch
                                            {
                                                log_in.Etisalat_num = NewRequestId.ToString();
                                            }


                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update",
                                                                          log_in.Etisalat_num, ServId, invoice_id));


                                        }
                                        else
                                        {

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                                            log_in.Mobile = Mobile;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        }
                                    }
                                    else
                                    {
                                        if (responseString.Contains("timed out"))
                                        {
                                            if (ServId == 29)
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_egypt_sendMagic",
                                                                              "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()), added_money, 1, UserId, "", etisalatResponse.TransactionId));
                                            }

                                            if (ServId == 24)
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_int_send",
                                                                             "", Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()), added_money, 1, UserId, ""));

                                            }
                                            invoice_id = DepositeId;
                                            log_in.Customer_Code = Mobile;
                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                            log_in.Amount = total_amount.ToString();


                                            log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();

                                            log_in.AddedMoney = added_money.ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                            RequestStatus = 4;


                                            log_in.Mobile = Mobile;
                                            log_in.Request_id = RequestID;
                                            log_in.Etisalat_num = "";

                                            log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();

                                            log_in.Invoice_num = invoice_id.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                             added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                            log_in.AddedTime = DateTime.Now.ToString();

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay_update",
                                                                        "", ServId, invoice_id));
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) });
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(Amount.ToString()));
                                            commission.Exeucte();
                                            //}
                                            //else
                                            //{
                                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                                            //    log_in.Mobile = Mobile;
                                            //    RequestStatus = 3;
                                            //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //    api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId);
                                            //}
                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                                            log_in.Mobile = Mobile;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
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

                            log_in.Mobile = Mobile;

                        }
                    }
                    else
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                        log_in.Mobile = Mobile;

                    }



                }
                else
                {
                    if (ServiceType == "mob")
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, Language);
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                    log_in.Mobile = Mobile;

                    log_in.Mobile = Mobile;

                }
                //}
                //else
                //{
                //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                //    log_in.Code = "-203";
                //    log_in.Mobile = Mobile;

                //}


            }
            catch (System.Exception ex)
            {
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                try
                {
                    invoice_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CheckPaymentTransaction", ServId, Mobile, total_amount).ToString());
                }
                catch
                {
                }

                if (invoice_id != 0)
                {

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    RequestStatus = 2;
                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                    added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), invoice_id, "", false, NewRequestId).ToString();
                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                }
                else
                {

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                }

                log_in.AddedTime = DateTime.Now.ToString();
                log_in.Mobile = Mobile;
                log_in.Request_id = RequestID;
                log_in.Customer_Code = Mobile;
                log_in.AddedMoney = added_money.ToString();
                log_in.Amount = total_amount.ToString();
                log_in.Total_Amount = (decimal.Parse(total_amount) + added_money).ToString();
                log_in.totalWithAddedMoney = (decimal.Parse(total_amount) + added_money).ToString();


                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertInvoiceNotPaid", (ServId == 29) ? "Etisalat Mobile" : "Etisalat Internet", Mobile, Amount, added_money, (decimal.Parse(total_amount) + added_money).ToString(), log_in.UserId, log_in.CenterID, ServId, DepositeId, ex.Message).ToString();

                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                               , LoginedUser.AccountID, log_in.UserId, Mobile, log_in.Total_Amount, "Etisalat Api", DtMsg.Rows[0][1].ToString(), ex.Message.ToString(), invoice_id.ToString()));


                log_in.Invoice_num = invoice_id.ToString();
                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.Message = etisalatResponse.Message;// DtMsg.Rows[0][1].ToString();
            log_in.Code = etisalatResponse.Code;// DtMsg.Rows[0][0].ToString();
            log_in.TransactionId = TransactionId;
            return log_in;

        }

        private Etisalat Etisalat_Inquiry_Result(string requestID, string serviceType, string mobile)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/EtisalatBillInquiry?requestID={0}&serviceType={1}&mobile={2}&", requestID, serviceType, mobile);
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
                    log_in = new JavaScriptSerializer().Deserialize<Etisalat>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        private Etisalat send_invoice(string requestID, string serviceType, string mobile, string totalAmount)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/EtisalatBillPayment?requestID={0}&serviceType={1}&mobile={2}&totalAmount={3}&", requestID, serviceType, mobile, totalAmount);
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
                    log_in = new JavaScriptSerializer().Deserialize<Etisalat>(response);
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
                httpWebRequest.Timeout = 120000;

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
