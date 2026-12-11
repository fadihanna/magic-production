using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Web.Script.Serialization;
using System.Net.Http;
using MomknServices.Classes.Damen;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace MomknServices.Controllers
{
    public class vodafoneLastController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 26, request_id = 0, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        vodafone log_in = new vodafone();
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        public vodafoneLastController()
        {

        }




        private int get_request_id(string Tele_number, string UserId, int transactions_types_id)
        {


            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "TE_proc_log_Telecom",
                                                                         "Vodafone", Tele_number, 0, transactions_types_id, 0,
                                                                         UserId));

            return DepositeId;




        }

        private vodafoneInquiry Inquiry_ResultOld(string Tele_number, string UserId, string CenterId, int denominationId)
        {
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();
            string js_file = "";
            decimal added_money;
            try
            {


                int request_id = get_request_id(Tele_number, UserId, 19);

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/Vodafone/bill?";
                var client = new WebClient();


                var url = PSC[0] + "request_id=" + request_id + "&serviceId=4906" + "&mobile=" + Tele_number.ToString() + "&userName=" + PSC[2] + "&password=" + PSC[3] + "&terminalId=101";

                var content = client.DownloadString(url);
                js_file = content.ToString();
                JObject o = JObject.Parse(js_file);

                if (o["Code"].ToString() == "200")
                {
                    log_in_vodafone.Code = o["Code"].ToString();
                    log_in_vodafone.Message = js_file;
                    log_in_vodafone.Mobile = Tele_number;

                    log_in_vodafone.brn = o["billReferenceNumber"].ToString();
                    log_in_vodafone.Request_id = o["billReferenceNumber"].ToString();



                    log_in_vodafone.InvoiceTotal = o["Total_Amount"].ToString();
                    DB_Fee.GetFees(denominationId, decimal.Parse(o["Total_Amount"].ToString()), int.Parse(CenterId), out added_money);
                    if (decimal.Parse(o["Total_Amount"].ToString()) <= 0)
                    {
                        log_in_vodafone.AddedMoney = added_money.ToString();
                        //DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterId, float.Parse(o["Total_Amount"].ToString())).ToString();
                        log_in_vodafone.Tot_added = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
                        log_in_vodafone.Total_Amount = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
                        log_in_vodafone.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
                    }
                    else
                    {
                        log_in_vodafone.AddedMoney = added_money.ToString();
                        //DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterId, float.Parse(o["Total_Amount"].ToString())).ToString();
                        log_in_vodafone.Tot_added = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
                        log_in_vodafone.Total_Amount = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();
                        log_in_vodafone.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + added_money).ToString();

                    }

                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterId).ToString();
                    log_in.AddedTime = DateTime.Now.ToString();


                }
                else
                {
                    log_in_vodafone.Code = o["Code"].ToString();
                    log_in_vodafone.Message = o["Message"].ToString();




                }


            }


            catch (System.Exception ex)
            {

                log_in_vodafone.Code = "-100";
            }

            return log_in_vodafone;

        }

        private vodafoneInquiry send_invoiceOld(string brn, string PhoneNumber, string UserId, string InvoiceTotal)
        {

            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();

            string serviceId = "45810";
            string phone = PhoneNumber.ToString();

            string amount = InvoiceTotal;
            string terminalId = "101";
            string responseString = "";
            request_id = get_request_id(PhoneNumber, UserId, 1);


            try
            {
                var client = new WebClient();

                client.Encoding = Encoding.UTF8;

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                string url = PSC[0] + "/Vodafone/bill";
                var json_ = "{ \"serviceId\": \"" + serviceId + "\",\"requestId\": \"" + request_id.ToString() + "\",\"mobileNumber\": \"" + phone + "\",\"userName\": \"" + PSC[2] + "\",\"password\": \"" + PSC[3] + "\",\"amount\": \"" + amount + "\",\"terminalId\": \"" + terminalId + "\",\"billReferenceNumber\": \"" + brn + "\" }";


                client.Headers.Add(HttpRequestHeader.ContentType, "application/json");


                var response = client.UploadString(new Uri(url), "POST", json_);

                responseString = response.ToString();

                JObject o = JObject.Parse(response);

                log_in_vodafone.Message = responseString;
                log_in_vodafone.Mobile = PhoneNumber;
                log_in_vodafone.Code = o["Code"].ToString();

                log_in_vodafone.Request_id = "0";

            }
            catch (System.Exception ex)
            {
                responseString = ex.Message;
                log_in_vodafone.Message = responseString;
                log_in_vodafone.Request_id = "0";
                log_in_vodafone.Code = "-1";
            }
            return log_in_vodafone;
        }

        [HttpGet]
        [Tokenization]
        public vodafone vodafoneLast(/*String UserName, string Password, string CenterID,*/ string Mobile, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            log_in.ServId = ServId.ToString();
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();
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

                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                    //decimal added_money = 0;


                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");
                    bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));

                    if (DenominationId != 0 && valid3)
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;


                        if (D.Partner == 2)
                        {
                            log_in_vodafone = Vodafone_Inquiry_ResultMomken(Mobile);
                        }
                        else if (D.Partner == 15)
                        {
                            log_in_vodafone = Vodafone_Inquiry_ResultDamen(Mobile);
                        }
                        else
                        {
                            log_in_vodafone = Vodafone_Inquiry_ResultMomken(Mobile);
                        }

                        if (log_in_vodafone.Code != "200")
                        {
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(log_in_vodafone.Code), DS.ServiceProviderID, Language);
                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", log_in_vodafone.Message);
                            log_in.Mobile = Mobile;

                        }
                        else
                        {
                            log_in.Customer_Code = "";
                            if (D.Partner != 15)
                            {
                                log_in.Amount = log_in_vodafone.InvoiceTotal;
                            }
                            else
                            {
                                log_in.Amount = log_in_vodafone.Amount;

                            }
                            log_in.AddedMoney = log_in_vodafone.AddedMoney;
                            log_in.Total_Amount = log_in_vodafone.Total_Amount;
                            log_in.totalWithAddedMoney = log_in_vodafone.Total_Amount;
                            log_in.Mobile = Mobile;
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                            log_in.brn = log_in_vodafone.brn;
                        }

                    }
                    else
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        log_in.Mobile = Mobile;
                    }

                }


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                log_in.Mobile = Mobile;



            }
            log_in.AddedTime = DateTime.Now.ToString();
            log_in.Message = log_in_vodafone.Message;
            log_in.Code = log_in_vodafone.Code;
            return log_in;

        }

        [HttpGet]
        [Tokenization]
        public vodafone vodafoneLast(/*String UserName, string Password, string CenterID,*/ string Mobile, string total_amount, string brn, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            log_in.ServId = ServId.ToString();
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();

            decimal Amount;
            int DepositeId;
            decimal total_inv;
            Amount = decimal.Parse(total_amount);



            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;


            decimal added_money = 0;



            try
            {
                D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");
                DenominationId = D.ID;

                if (D.Partner == 2)
                {
                    var fees = GetServicesFees(ServId, total_amount);
                    added_money = decimal.Parse(fees.Fees);
                    log_in.AddedMoney = added_money.ToString();
                }
                else if (D.Partner == 15)
                {
                    var fees = GetServiceCharge(1886, total_amount);
                    added_money = decimal.Parse(fees);
                    log_in.AddedMoney = added_money.ToString();
                }
                total_inv = Amount + added_money;

                if (DenominationId != 0)
                {
                    try
                    {



                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;

                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                            log_in.Mobile = Mobile;


                        }

                        else
                        {
                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                                  26, Mobile));


                            if (total_inv > cBalance)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                log_in.Mobile = Mobile;
                            }
                            else if (Amount < decimal.Parse(D.MinValue.ToString()) || Amount > decimal.Parse(D.MaxValue.ToString()))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = Mobile;

                            }
                            else if (DepositeId != 0)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = Mobile;

                            }

                            else
                            {
                                NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, (float)Amount, Mobile, LoginedUser.ChannelIdentifier);
                                string transactionID = string.Empty;

                                if (D.Partner == 2)
                                {
                                    var fees = GetServicesFees(ServId, total_amount);
                                    added_money = decimal.Parse(fees.Fees);
                                    log_in.AddedMoney = added_money.ToString();
                                    total_inv = Amount + added_money;
                                    log_in_vodafone = Vodafone_Payment_ResultMomken(brn, Mobile, log_in.UserId, Amount.ToString());
                                    if (log_in_vodafone != null)
                                        transactionID = log_in_vodafone != null && !string.IsNullOrEmpty(log_in_vodafone.ProviderTransactionId) ? log_in_vodafone.ProviderTransactionId : log_in_vodafone.brn;

                                }
                                else if (D.Partner == 15)
                                {
                                    log_in_vodafone = Vodafone_Payment_ResultDamen(NewRequestId.ToString(), brn, Mobile, Amount.ToString(), added_money.ToString());
                                    added_money = decimal.Parse(log_in_vodafone.AddedMoney);
                                    transactionID = log_in_vodafone.ProviderTransactionId;
                                }

                                if (Validates.CheckJSON(log_in_vodafone.Message))
                                {
                                    if (log_in_vodafone.Code == "200" || log_in_vodafone.Code != "-101")
                                    {
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "vodafone_egypt_sendMagic",
                                                                  log_in_vodafone.Message, Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                 added_money
                                                                  , 1,
                                                                  UserId, "", transactionID));

                                        log_in.Amount = total_amount.ToString();
                                        log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                        log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                        log_in.Customer_Code = "";
                                        log_in.Mobile = Mobile;
                                        log_in.brn = log_in_vodafone.brn;

                                        DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateProviderResponse", DepositeId, log_in_vodafone.Message, 0);
                                        log_in.Invoice_num = DepositeId.ToString();

                                        RequestStatus = 2;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                             added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                        //confirm api

                                        if (log_in_vodafone.Code != "200")
                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertInvoiceNotPaid", "Vodafone", Mobile, Amount, added_money, total_inv, log_in.UserId, log_in.CenterID, 26, DepositeId, log_in_vodafone.Message).ToString();

                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(Amount.ToString()));
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                        log_in.Mobile = Mobile;

                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    }
                                }
                                else
                                {
                                    //if (log_in_vodafone.Message.Contains("timed out"))
                                    //{
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "vodafone_egypt_sendMagic",
                                                              log_in_vodafone.Message, Mobile.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                             added_money
                                                              , 1,
                                                              UserId, "", log_in_vodafone.ProviderTransactionId));

                                    log_in.Amount = total_amount.ToString();

                                    log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                    log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                    log_in.AddedTime = DateTime.Now.ToString();
                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                    log_in.Customer_Code = "";
                                    log_in.Mobile = Mobile;
                                    log_in.brn = log_in_vodafone.brn;

                                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateProviderResponse", DepositeId, log_in_vodafone.Message, 0);
                                    log_in.Invoice_num = DepositeId.ToString();

                                    RequestStatus = 4;


                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                   added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    //confirm api
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(Amount.ToString()));
                                    commission.Exeucte();
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                    //}
                                    //else
                                    //{
                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                    //    RequestStatus = 3;
                                    //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    //    //refund api

                                    //    api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId);

                                    //}

                                }
                                DB.ExecuteNonQuery(ConnectionString2, "updateTE_log_Telecom", request_id, log_in_vodafone.Message);

                                log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                                log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();

                                log_in.AddedTime = DateTime.Now.ToString();
                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                log_in.Customer_Code = "";
                                log_in.Mobile = Mobile;
                                log_in.brn = log_in_vodafone.brn;


                                log_in.Invoice_num = DepositeId.ToString();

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
                //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                //    log_in.Code = "-203";
                //    log_in.Mobile = Mobile;
                //    RequestStatus = 3;
                //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

                //}


            }
            catch (System.Exception ex)
            {
                log_in.Message = "succeded";
                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Customer_Code = "";
                log_in.Amount = Amount.ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                log_in.Mobile = Mobile;
                log_in.AddedTime = DateTime.Now.ToString();
                log_in.brn = brn;

                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
               , LoginedUser.AccountID, log_in.UserId, Mobile, Amount, "Vodafone Api", log_in_vodafone.Message, ex.Message.ToString(), "0"));
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            //log_in.Message = DtMsg.Rows[0][1].ToString();
            //log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = log_in_vodafone.Message;// DtMsg.Rows[0][1].ToString();
            log_in.Code = log_in_vodafone.Code;// DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, Convert.ToInt32(LoginedUser.UserId));
            log_in.TransactionId = TransactionId;
            return log_in;

        }

        private vodafoneInquiry Vodafone_Payment_ResultMomken(string brn, string PhoneNumber, string UserId, string InvoiceTotal)
        {
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();
            string responseString = string.Empty;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/VodafoneBillPayment?Mobile={0}&totalAmount={1}&brn={2}", PhoneNumber, InvoiceTotal, brn);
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
                    log_in_vodafone = new JavaScriptSerializer().Deserialize<vodafoneInquiry>(response);
                }

            }
            catch (System.Exception ex)
            {
                responseString = ex.Message;
                log_in_vodafone.Message = responseString;
                log_in_vodafone.Request_id = "0";
                log_in_vodafone.Code = "-1";
            }
            return log_in_vodafone;
        }
        private vodafoneInquiry Vodafone_Payment_ResultDamen(string requestID, string Brn, string mobile, string totalAmount, string AddedMoney)
        {

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // Create request body in the required DTO format
                var requestBody = new DamenPaymentDTO.DamenPaymentRequestRootDTO
                {
                    ser_id = "1886",
                    request_type = "P",
                    request_name = "PmtAddRq",
                    inquire_id = Brn,
                    entity_transaction_id = requestID,
                    serviceDataFileds = new DamenPaymentDTO.ServiceDataFileds
                    {
                        customer_number = mobile,
                        amount = double.Parse(totalAmount),
                        service_charge = double.Parse(AddedMoney)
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

                // Execute the request and get the response
                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        string response = streamReader.ReadToEnd();

                        // Deserialize the response into DamenPaymentResponseRootDTO
                        var log_in = new JavaScriptSerializer().Deserialize<DamenPaymentDTO.DamenPaymentResponseRootDTO>(response);

                        // Map the response to your Etisalat object (assuming conversion logic)
                        vodafoneInquiry vodafoneResultResult = new vodafoneInquiry
                        {
                            Customer_Code = mobile,
                            Mobile = mobile,
                            ProviderTransactionId = log_in.result?.formatedReferance_id,
                            Request_id = log_in.result?.formatedReferance_id,
                            brn = log_in.result?.formatedReferance_id,
                            Invoice_num = log_in.result?.formatedReferance_id,
                            Code = log_in.status?.level == "0" ? "200" : log_in.status?.code,
                            Message = log_in.status?.msg.UserMessageAr,
                            AddedTime = DateTime.Now.ToString(),
                            BalanceNow = "0",
                            Amount = totalAmount,
                            Total_Amount = (AddedMoney + totalAmount).ToString(),
                            totalWithAddedMoney = (AddedMoney + totalAmount).ToString(),
                            AddedMoney = AddedMoney.ToString()
                        };

                        return vodafoneResultResult;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                return null;
            }
        }

        private vodafoneInquiry Vodafone_Inquiry_ResultMomken(string Tele_number)
        {
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/VodafoneBillInquiry?mobile={0}", Tele_number);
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
                    log_in_vodafone = new JavaScriptSerializer().Deserialize<vodafoneInquiry>(response);
                }
            }

            catch (System.Exception ex)
            {
                log_in_vodafone.Code = "-100";
            }

            return log_in_vodafone;
        }
        private vodafoneInquiry Vodafone_Inquiry_ResultDamen(string mobile)
        {
            vodafoneInquiry vodafoneInquiry = new vodafoneInquiry();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string baseAddress = "http://45.240.88.121:8900/api/Damen/Inquiry";

                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(120000);
                    var request = new DamenInquiryDTO.DamenInquiryRequestRootDTO
                    {
                        ser_id = "1886",
                        request_type = "I",
                        request_name = "BillInqRq",
                        serviceDataFileds = new DamenInquiryDTO.ServiceDataFileds
                        {
                            customer_number = mobile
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
                            vodafoneInquiry.Customer_Code = mobile;
                            vodafoneInquiry.Mobile = mobile;
                            vodafoneInquiry.Request_id = responseDto.result?.inquire_id;
                            vodafoneInquiry.brn = responseDto.result?.inquire_id;
                            vodafoneInquiry.Invoice_num = responseDto.result?.inquire_id;
                            vodafoneInquiry.Code = responseDto.status?.level == "0" ? "200" : responseDto.status?.code;
                            vodafoneInquiry.Message = responseDto.status?.msg.UserMessageAr;
                            string customerInfo = responseDto.result?.userServiceDataFileds?.customer_info ?? "";
                            vodafoneInquiry.Amount = ExtractAmountFromCustomerInfo(customerInfo);
                            vodafoneInquiry.AddedTime = DateTime.Now.ToString();
                            vodafoneInquiry.AddedMoney = vodafoneInquiry.Amount == "0" ? "0" : GetServiceCharge(1886, vodafoneInquiry.Amount);
                            vodafoneInquiry.totalWithAddedMoney = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();
                            vodafoneInquiry.Total_Amount = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();
                            vodafoneInquiry.InvoiceTotal = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();

                        }
                    }
                    else
                    {
                        vodafoneInquiry.Code = ((int)response.StatusCode).ToString();
                        vodafoneInquiry.Message = "Error retrieving data";
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle exception as needed
                vodafoneInquiry.Message = ex.Message;
            }

            return vodafoneInquiry;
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

        private FeesModel GetServicesFees(int servId, string amount)
        {
            FeesModel feesModel = new FeesModel();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/GetServicesFees?servId={0}&amount={1}", servId, amount);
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
        public static string ExtractAmountFromCustomerInfo(string customerInfo)
        {
            if (string.IsNullOrEmpty(customerInfo))
                return "0";

             Match match = Regex.Match(customerInfo, @"Amount due:\s*([\d,]+\.?\d*)");

            if (!match.Success)
            {
                 match = Regex.Match(customerInfo, @"القيمة المستحقة للفاتورة\s*([\d,]+\.?\d*)");
            }

            if (!match.Success)
            {
                 string[] lines = customerInfo.Split('\n');
                if (lines.Length > 0)
                {
                    string lastLine = lines[lines.Length - 1];
                    match = Regex.Match(lastLine, @"(\d[\d,]*\.?\d*)");
                }
            }

            if (match.Success)
            {
                return match.Groups[1].Value.Replace(",", "");
            }

            return "0";
        }
    }
}
