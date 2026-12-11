using System;
using System.Collections.Generic;
using System.Web;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.Linq;
using System.Xml.Serialization;
using System.Text;

namespace MomknServices.Controllers
{
    public class DonationController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 145, req_id = 0, RequestID, UserId;
        string tt = "0", Msg = "", user_id = "0";
        float MaxLimit, MinLimit;
        int NewRequestId = 0;
        int ProviderServiceRequestID = 0;
        Logging L = new Logging();
        string TransactionId = "";
        int DenominationId = 0, RequestStatus = 1;
        string[] PSC = new string[4];
        DataTable DtMsg;
        Denomination D;
        decimal added_money = 0;
        decimal total_inv = 0, Amount = 0, dontation_val = 0, cBalance = 0;
        int Flag = 1, DepositeId = 0, ProviderId = 0;
        Mobinil log_in = new Mobinil();

        IAccountsApi api;
        public DonationController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }


        private int Return_request_id(string account_number, int serv_id, int userid, int ServId, int transactions_types_id, int? RequestIdInquiry)
        {




            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                          account_number, userid,
                                                                       Convert.ToString(serv_id), transactions_types_id, RequestIdInquiry, ServId));

            //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set transactions_types_id=1,ServicesId=160 where Id='" + req_id + "'");

            return req_id;
        }





        private string send_invoice(int user_id, string mobile, string amount, int service_id)
        {
            string msg = "", result = "";
            //string links = "";

            try
            {

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                DB_Fee.GetFees(ServId, decimal.Parse(amount), int.Parse(log_in.CenterID), out added_money);


                RequestID = Return_request_id(mobile, (service_id), (user_id), ServId, 19, null);

                var baseAddress = PSC[0] + "inquireBills";




                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);
                tt = "1";
                //tt = billingAccount.ToString();
                //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + tt + "',ServicesId='" + ServId + "',transactions_types_id=19  where Id='" + request_id + "'");
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        billingAccount = mobile,
                        transactionId = RequestID.ToString(),
                        billerId = service_id.ToString(),
                        amount = amount

                    });

                    streamWriter.Write(json);
                }
                tt = "2";
                //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + "2" + "',ServicesId='" + ServId + "',transactions_types_id=19  where Id='" + request_id + "'");

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                tt = "3";
                //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + "3" + "',ServicesId='" + ServId + "',transactions_types_id=19  where Id='" + request_id + "'");

                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    msg = streamReader.ReadToEnd();
                    if (statusCode.ToString() == "OK")
                    {
                        //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + msg + "' where Id='" + RequestID + "'");

                        JObject o = JObject.Parse(msg);

                        string Bill_Number = o["billNumber"].ToString();

                        string ePay_Bill_Record_ID = o["billRecId"].ToString();
                        //string Ref_Info = o["paymentRefInfo"].ToString();


                        List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());

                        List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());

                        DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                        object sumObject, sumObject_cnt, minAmountObject;


                        decimal efinance_amount = 0;
                        foreach (var item in feesAmounts)
                        {
                            efinance_amount = decimal.Parse(item.amount);

                        }

                        sumObject = myObjectDT.Compute("Sum(amount)", "");
                        sumObject_cnt = myObjectDT.Compute("Count(amount)", "");
                        minAmountObject = myObjectDT.Compute("Sum(minAmount)", "");

                        total_inv = decimal.Parse(sumObject.ToString()) + added_money + efinance_amount;
                        Amount = decimal.Parse(sumObject.ToString()) + efinance_amount;


                        string _paymentAmounts = o["paymentAmounts"].ToString(), _feesAmounts = o["feesAmounts"].ToString();
                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + total_inv + "',Code='" + log_in.Code + "',paymentAmounts='" + _paymentAmounts + "',feesAmounts='" + _feesAmounts + "',minAmount='" + minAmountObject.ToString() + "',billRecId='" + ePay_Bill_Record_ID + "',account_number='" + mobile + "',billNumber='" + Bill_Number + "',Provider_Response='" + msg + "' where Id='" + RequestID + "'");



                        if (total_inv <= cBalance)
                        {
                            //Payment
                            RequestID = Return_request_id(mobile, (service_id), (user_id), ServId, 1, RequestID);

                            baseAddress = PSC[0] + "paymentBills";
                            http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                            http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                            http.ContentType = "application/json";
                            http.Method = "POST";
                            http.Timeout = int.Parse(PSC[1]);

                            feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(Convert.ToString(_feesAmounts));
                            paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(Convert.ToString(_paymentAmounts));

                            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                            {

                                string json_new = new JavaScriptSerializer().Serialize(new
                                {
                                    transactionId = RequestID,
                                    billerId = service_id,
                                    billNumber = Bill_Number,
                                    billRecId = ePay_Bill_Record_ID,
                                    billingAcccount = mobile,
                                    paymentAmounts,
                                    feesAmounts


                                });


                                streamWriter.Write(json_new);
                            }





                            httpResponse = (HttpWebResponse)http.GetResponse();
                            statusCode = httpResponse.StatusCode;

                            using (var streamReaderpayment = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                result = streamReaderpayment.ReadToEnd();

                                if (Convert.ToString(statusCode) == "OK")
                                {
                                    o = JObject.Parse(result);
                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + total_inv + "',Code='200',paymentAmounts='" + _paymentAmounts + "',feesAmounts='" + _feesAmounts + "',ProviderTransactionId='" + o["providerPaymentId"].ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + result + "' where Id='" + RequestID + "'");
                                    msg = "successed";
                                }
                                else
                                {
                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + total_inv + "',Code='-1',paymentAmounts='" + _paymentAmounts + "',feesAmounts='" + _feesAmounts + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + result + "',transactions_types_id=1  where Id='" + RequestID + "'");
                                }
                            }
                        }
                        else
                        {
                            msg = "رصيدك لايسمح بالسداد  !";

                        }
                    }
                    else
                    {




                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='-203',Provider_Response='" + result + "' where Id='" + RequestID + "'");




                    }
                }

            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='-203',amount='" + amount + "',Provider_Response='" + msg + ":" + tt + "' where Id='" + RequestID + "'");


            }



            return msg;
        }

        [HttpGet]
        [Tokenization]
        public Mobinil Donation(string provider, string Service_ID, string value, string Name_person, string Mobile, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            ServId = int.Parse(DB.ExecuteScalar(ConnectionString2, "SelectServIdByProviderName", provider).ToString());






            try
            {
                ServId = int.Parse(DB.ExecuteScalar(ConnectionString2, "SelectServIdByProviderName", provider).ToString());
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Mobile = Mobile;

                }
                else
                {


                    D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(value), Service_ID);
                    if (D != null)
                    {
                        DenominationId = D.ID;
                        if (DenominationId != 0)
                        {
                            try
                            {



                                if (!Validates.CheckMobileNumber(Mobile))
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, Language);
                                    log_in.Mobile = Mobile;

                                }
                                else if (decimal.Parse(value) == 0)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);
                                    log_in.Mobile = Mobile;

                                }
                                else
                                {
                                    log_in.UserId = UserId.ToString();
                                    user_id = UserId.ToString();
                                    log_in.CenterID = LoginedUser.AccountID;


                                    DB_Fee.GetFees(D.ID, decimal.Parse(value), int.Parse(log_in.CenterID), out added_money);
                                    if (D.ServiceID == 148)
                                    {
                                        added_money = 4.50M;
                                    }
                                    Amount = decimal.Parse(value);
                                    total_inv = Amount + added_money;



                                    if ((decimal.Parse(Amount.ToString()) < D.MinValue || decimal.Parse(Amount.ToString()) > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    }

                                    else
                                    {
                                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());

                                        if (total_inv <= cBalance)
                                        {
                                            string provider_name = DB.ExecuteScalar(ConnectionString2, "[SelectProviderNameById]", provider).ToString();

                                            if (!provider_name.Equals("0"))
                                            {
                                                provider = provider_name;
                                            }

                                            log_in.ServName = provider + ";" + D.Name;
                                            dontation_val = decimal.Parse((DB.ExecuteScalar(ConnectionString2, "GetDonation_ValByService_ID", Service_ID)).ToString());
                                            string msg = "";
                                            NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, (float)Amount, Mobile, LoginedUser.ChannelIdentifier);



                                            if (true)
                                            {

                                                DataSet ds;
                                                ds = DB.ExecuteDataset(ConnectionString2, "GetDonationByServiceID", Service_ID);
                                                var serviceId = ds.Tables[0].Rows[0]["Name_en"].ToString();
                                                var serviceType = ds.Tables[0].Rows[0]["ServiceType"].ToString();
                                                if (D.ServiceID == 148)
                                                {
                                                    log_in.Code = "200";
                                                    log_in.TransactionId = NewRequestId.ToString();
                                                }
                                                else if (provider.Contains("57357") || provider.Contains("مصر الخير") || provider.Contains("جمعية الاورمان") || Service_ID=="100")
                                                {
                                                    log_in = BeePayment(Mobile, Name_person, NewRequestId.ToString(), Amount.ToString(), int.Parse(Service_ID));
                                                    added_money = decimal.Parse(log_in.AddedMoney);
                                                }
                                                else if (int.Parse(serviceId) == 265 || serviceId== "211303" || serviceId== "263987" || serviceId== "272" || serviceId== "282662"  ||  serviceId== "263" || serviceId== "269")// Bank ta3am
                                                {
                                                    log_in = BeePayment(Mobile, Name_person, NewRequestId.ToString(), Amount.ToString(), int.Parse(serviceId));
                                                    added_money = decimal.Parse(log_in.AddedMoney);
                                                }
                                                else if (string.IsNullOrEmpty(serviceId))
                                                {
                                                    log_in = DonationMomkn(provider, Service_ID, value, Name_person, Mobile);
                                                }
                                                else
                                                {
                                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Mobile, null, D.ID, int.Parse(LoginedUser.UserId));
                                                    string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") + "-" + Mobile;
                                                    log_in = InsuranceInquiry_IN(int.Parse(serviceId), Mobile, efinancerequestId, serviceType, Amount.ToString(), provider, ProviderServiceRequestID);
                                                    added_money = decimal.Parse(log_in.AddedMoney);
                                                }
                                                if (log_in.Code == "200")
                                                {
                                                    RequestID = Return_request_id(Mobile, int.Parse(Service_ID), int.Parse(user_id), ServId, 19, null);
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Donation_egypt_sendMagic",
                                                                                             provider, Service_ID, Service_ID, decimal.Parse(Amount.ToString()),
                                                                                             added_money
                                                                                             , 1,
                                                                                            UserId, Name_person, Mobile.ToString(), log_in.TransactionId));


                                                }
                                                if (DepositeId > 0)
                                                {
                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                    log_in.AddedTime = DateTime.Now.ToString();
                                                    log_in.Mobile = Mobile;
                                                    log_in.Request_id = RequestID.ToString();
                                                    log_in.totalWithAddedMoney = (Amount + added_money).ToString();



                                                    log_in.Invoice_num = DepositeId.ToString();

                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                  added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
                                                    commission.Exeucte();
                                                }
                                                else
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                                    log_in.Mobile = Mobile;
                                                    log_in.Request_id = RequestID.ToString();
                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                }


                                            }
                                            //Has Integratin
                                            else
                                            {
                                                if (dontation_val > 0 && dontation_val != Amount)
                                                {
                                                    msg = " يجب ان تكون قيمة التبرع تساوي  " + dontation_val;
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                                    Flag = 0;

                                                }
                                                if (Flag == 1)
                                                {
                                                    ProviderId = int.Parse(DB.ExecuteScalar(ConnectionString2, "SelectProviderIDByService_ID", Service_ID).ToString());
                                                    msg = "successed";
                                                    DB_Fee.GetFees(D.ID, decimal.Parse(Amount.ToString()), int.Parse(LoginedUser.AccountID), out added_money);

                                                    if (msg.Contains("successed"))
                                                    {

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Donation_egypt_send",
                                                                                             provider, Service_ID, Service_ID, decimal.Parse(Amount.ToString()),
                                                                                             added_money
                                                                                             , 1,
                                                                                            UserId, Name_person, Mobile.ToString()));

                                                        RequestStatus = 2;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                        log_in.AddedTime = DateTime.Now.ToString();
                                                        log_in.Mobile = Mobile;
                                                        log_in.Request_id = RequestID.ToString();

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                              ServId, UserId));

                                                        log_in.Invoice_num = DepositeId.ToString();

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                       added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
                                                        commission.Exeucte();
                                                    }

                                                    else
                                                    {

                                                        log_in.Mobile = Mobile;
                                                        log_in.Request_id = RequestID.ToString();


                                                        if (msg.ToString() != null)
                                                        {




                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        }

                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                                                            RequestStatus = 3;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                        }
                                                    }

                                                }

                                            }
                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                            log_in.Mobile = Mobile;
                                            log_in.Request_id = RequestID.ToString();

                                        }
                                    }
                                }
                            }
                            catch (SqlException sqlex)
                            {
                                if (sqlex.Message.Contains(""))
                                {
                                    if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                                    else
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);


                                }

                            }
                        }
                        else

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                    }
                    else

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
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
            }
            catch (System.Exception ex)
            {


                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);

                //log_in.AddedMoney = added_money.ToString();
                //log_in.Customer_Code = "";
                //log_in.Amount = Amount.ToString();
                //log_in.AddedMoney = added_money.ToString();
                //log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                //log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();


                //log_in.Mobile = Mobile;
                log_in.AddedTime = DateTime.Now.ToString();
                log_in.Invoice_num = DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM", ServId, int.Parse(user_id)).ToString();


                log_in.Request_id = RequestID.ToString();
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                //refund api

                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

            }
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            log_in.TransactionId = TransactionId;
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            return log_in;


        }

        [HttpGet]
        [Tokenization]
        public Mobinil DonationInquiry(string provider, string Service_ID, string value, string billingAccount, string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string msg = "", user_id = "0";

            try
            {
                ServId = int.Parse(DB.ExecuteScalar(ConnectionString2, "SelectServIdByProviderName", provider).ToString());
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    log_in.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";

                    log_in.Code = "-203";
                    log_in.Mobile = billingAccount;

                }
                else
                {

                    //SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                    //bool Valid = DR.Read();
                    //if (Valid)
                    //{
                    //log_in.UserId = DR["Id"].ToString();
                    //user_id = DR["Id"].ToString();
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, Service_ID));

                    if (DenominationId != 0)
                    {
                        //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                        DB_Fee.GetFees(DenominationId, decimal.Parse(value), int.Parse(LoginedUser.AccountID), out added_money);


                        RequestID = Return_request_id(billingAccount, 148, int.Parse(user_id), ServId, 19, null);

                        //Integeration.Instance.DenominationID = DenominationId;
                        Integeration.Instance.GetPSC(PSC, DenominationId);

                        var baseAddress = PSC[0] + "inquireBills";




                        var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                        http.ContentType = "application/json";
                        http.Method = "POST";
                        http.Timeout = int.Parse(PSC[1]);


                        using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        {
                            string json = new JavaScriptSerializer().Serialize(new
                            {

                                billingAccount,
                                transactionId = RequestID.ToString(),
                                billerId = Service_ID.ToString(),
                                amount = value

                            });

                            streamWriter.Write(json);
                        }


                        HttpStatusCode statusCode;


                        var httpResponse = (HttpWebResponse)http.GetResponse();


                        statusCode = httpResponse.StatusCode;
                        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            msg = streamReader.ReadToEnd();
                            if (statusCode.ToString() == "OK")
                            {


                                JObject o = JObject.Parse(msg);

                                string Bill_Number = o["billNumber"].ToString();

                                string ePay_Bill_Record_ID = o["billRecId"].ToString();



                                List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());

                                List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());

                                DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                                object sumObject, sumObject_cnt, minAmountObject;


                                decimal efinance_amount = 0;
                                foreach (var item in feesAmounts)
                                {
                                    efinance_amount = decimal.Parse(item.amount);

                                }

                                sumObject = myObjectDT.Compute("Sum(amount)", "");
                                sumObject_cnt = myObjectDT.Compute("Count(amount)", "");
                                minAmountObject = myObjectDT.Compute("Sum(minAmount)", "");

                                total_inv = decimal.Parse(sumObject.ToString()) + added_money + efinance_amount;
                                Amount = decimal.Parse(sumObject.ToString()) + efinance_amount;

                                log_in.Message = "succeded";
                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                log_in.AddedMoney = added_money.ToString();
                                log_in.Customer_Code = "";
                                log_in.Amount = Amount.ToString();
                                log_in.AddedMoney = added_money.ToString();
                                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                log_in.Code = "200";
                                log_in.Message = "succeded";
                                log_in.Mobile = billingAccount;
                                log_in.AddedTime = DateTime.Now.ToString();
                                log_in.Invoice_num = "";


                                log_in.Request_id = RequestID.ToString();




                                string _paymentAmounts = o["paymentAmounts"].ToString(), _feesAmounts = o["feesAmounts"].ToString();
                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + total_inv + "',Code='" + log_in.Code + "',paymentAmounts='" + _paymentAmounts + "',feesAmounts='" + _feesAmounts + "',minAmount='" + minAmountObject.ToString() + "',billRecId='" + ePay_Bill_Record_ID + "',account_number='" + billingAccount + "',billNumber='" + Bill_Number + "',Provider_Response='" + msg + "' where Id='" + RequestID + "'");



                            }
                        }
                    }
                    else
                    {
                        log_in.Message = "الخدمه غير متاحه الآن";
                        log_in.Code = "-1";
                    }
                    //}
                    //else
                    //{
                    //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    log_in.Code = "-203";
                    //    log_in.Mobile = billingAccount;
                    //}
                }
            }
            catch (WebException e)
            {


                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {


                        log_in.Message = e.Message;


                        log_in.Code = GetData.GetCode(log_in.Message).ToString();
                        log_in.Message = GetData.SetMessage(log_in.Code, ServId);



                    }

                }
                else
                {
                    log_in.Message = GetData.SetMessage("0", ServId);

                    log_in.Code = "-203";
                }
                log_in.Mobile = billingAccount;

                log_in.UserId = user_id.ToString();
                log_in.CenterID = LoginedUser.AccountID.ToString();

                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + log_in.Message + "',Message='" + e.Message + "',ServicesId='" + ServId + "' where Id='" + RequestID + "'");

            }

            return log_in;
        }
        private Mobinil DonationMomkn(string provider, string Service_ID, string value, string Name_person, string Mobile)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/Donation?provider={0}&Service_ID={1}&value={2}&Name_person={3}&Mobile={4}", provider, Service_ID, value, Name_person, Mobile);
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
                GetServicesFees(servId, amount);
            }
            return feesModel;
        }

        private FeesResponse EfinanaceFees_IN(int serviceId, int userId, string ePayBillRecID, string billingAcct, List<PayAmt> payAmt, int brn)
        {
            FeesResponse feesResponse = null;
            try
            {
                //Add ProviderServiceRequest
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAcct, null, serviceId, userId);
                string requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") + "-" + billingAcct.Split('-')[0];
                decimal totalAmount = payAmt.Sum(x => decimal.Parse(x.Amt));

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8200/api/Efinance/SequenceFees");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        EPayBillRecID = ePayBillRecID,
                        RequestID = requestId,
                        payAmts = payAmt
                    };
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging(JsonConvert.SerializeObject(response) + ":" + "EfinanaceFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    Models.EfinanceFees.EFBPS fees = new JavaScriptSerializer().Deserialize<Models.EfinanceFees.EFBPS>(response);


                    if (fees != null && fees.BankSvcRs.Status != null && fees.BankSvcRs.Status.StatusCode == 0)
                    {
                        var feesAmt = fees.BankSvcRs.FeeInqRs.FeesAmt.Amt;

                        var datalist = new List<data>();
                        var data = new data() { key = "تكلفه الخدمه", name = null, value = feesAmt.ToString() };
                        datalist.Add(data);

                        feesResponse = new FeesResponse()
                        {
                            Code = 200,
                            Message = "عمليه ناجحه",
                            TotalAmount = totalAmount + decimal.Parse(feesAmt.ToString()),
                            Amount = totalAmount,
                            Data = datalist,
                            Fees = decimal.Parse(feesAmt.ToString()),
                            Brn = brn
                        };
                    }
                    foreach (var item in feesResponse.Data)
                    {
                        item.name = item.value;
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return feesResponse;
        }
        private Mobinil InsuranceInquiry_IN(int ServiceID, string billingAccount, string requestId, string serviceType, string amount, string serviceName, int providerServiceRequestId)
        {
            universityEfinance inquiryResponse = null;
            Mobinil mobinil = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = "http://localhost:8200/api/Efinance/PostEnquireBills";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        BillingAcct = billingAccount,
                        ServiceType = serviceType,
                        BillerID = ServiceID.ToString(),
                        RequestID = requestId
                    };
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(response);

                    L = new Logging(JsonConvert.SerializeObject(insurance), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
                    {
                        var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        var educationYear = insurance.BankSvcRs.BillInqRs.BillRec.DisplayLabel.Where(x => x.LanguagePref == "ar-eg").FirstOrDefault().Text;
                        var accountNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct;
                        var curAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                        var curAmount = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                        var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;
                        var refInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
                        var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;

                        var invoiceDataList = new List<paymentAmounts>();
                        var payAmtList = new List<PayAmt>();
                        var invoiceData = new paymentAmounts();
                        foreach (var item in curAmt)
                        {
                            PayAmt payAmt = new PayAmt() { Amt = amount, CurCode = "818", Sequence = item.Sequence.ToString() };
                            payAmtList.Add(payAmt);

                            invoiceData = new paymentAmounts()
                            {
                                amount = amount,
                                currentCode = item.CurCode.ToString(),
                                minAmount = item.RangeInfo.ToString(),
                                paymentMode = item.PymtMode,
                                sequence = item.Sequence.ToString(),
                                shortDescAR = item.ShortDesc.Where(x => x.LanguagePref == "ar-eg").FirstOrDefault().Text,
                                shortDescEN = item.ShortDesc.Where(x => x.LanguagePref == "en-gb").FirstOrDefault().Text
                            };
                            invoiceDataList.Add(invoiceData);
                        }
                        inquiryResponse = new universityEfinance()
                        {
                            AccountName = customerName,
                            Account_number = accountNumber.ToString(),
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            billingAccount = accountNumber.ToString(),
                            Bills_Count = curAmount.Count.ToString(),
                            Bill_Number = billNumber.ToString(),
                            Bill_Number_val = billNumber.ToString(),
                            collageName = invoiceDataList.FirstOrDefault().shortDescAR,
                            Default_Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            educationYear = educationYear,
                            EFinance_Fees = "0",
                            EPay_Bill_Record_ID = epayBillRec,
                            Ref_Info = refInfo != null ? refInfo.ToString() : "0",
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Request_id_payment = ProviderServiceRequestID.ToString(),
                            totalWithAddedMoney = "",
                            Code = "200",
                            Message = "عمليه ناجحه",
                            Invoices = invoiceDataList
                        };
                        var feesRequestModel = new FeesRequest()
                        {
                            Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)),
                            Brn = ProviderServiceRequestID,
                            ServiceListVersion = "1",
                            Version = "1"
                        };

                        var fees = EfinanaceFees_IN(ServiceID, UserId, epayBillRec, billingAccount, payAmtList, ProviderServiceRequestID);
                        inquiryResponse.EFinance_Fees = fees.Fees.ToString();
                        inquiryResponse.AddedMoney = fees.Fees.ToString();
                        inquiryResponse.totalWithAddedMoney = (fees.Fees + invoiceDataList.Sum(x => decimal.Parse(x.amount))).ToString();
                        inquiryResponse.Total_Amount = (fees.Fees + invoiceDataList.Sum(x => decimal.Parse(x.amount))).ToString();
                        string efinancerequestId = requestId + "-" + DateTime.Now.ToString("MMddyyyymmss") + "-" + billingAccount;
                        mobinil = InsurancePayment_IN(ServiceID, providerServiceRequestId, efinancerequestId, insurance, inquiryResponse.AddedMoney, amount, inquiryResponse.Total_Amount, serviceName, curAmt[0].AmtDue);

                        L = new Logging(JsonConvert.SerializeObject(inquiryResponse), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                        L.Exeucte();
                    }
                    else
                    {
                        inquiryResponse = new universityEfinance()
                        {
                            Code = "-1",
                            Message = "خطا عام",
                            Total_Amount = "0",
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Invoices = null
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return mobinil;
        }
        private Mobinil InsurancePayment_IN(int ServiceID, int request, string requestId, Models.Efinance.EFBPS insurance, string addedMoney, string amount, string totalAmount, string serviceName, string minAmount)
        {
            Mobinil mobinil = null;
            Models.EfinancePay.EFBPS efRes = null;
            try
            {
                var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                var curAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;
                var refInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
                var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
                var billingAcct = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct;

                var invoiceDataList = new List<paymentAmounts>();
                var payAmtList = new List<PayAmt>();
                var invoiceData = new paymentAmounts();
                foreach (var item in curAmt)
                {
                    PayAmt payAmt = new PayAmt() { Amt = amount, CurCode = "818", Sequence = item.Sequence.ToString() };
                    payAmtList.Add(payAmt);
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8200/api/Efinance/SequencePayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        RequestID = requestId,
                        EPayBillRecID = epayBillRec,
                        PmtID = request.ToString(),
                        PmtRefInfo = refInfo,
                        BillingAcct = billingAcct,
                        BillNumber = billNumber,
                        FeesAmt = addedMoney,
                        BillerID = ServiceID.ToString(),
                        payAmts = payAmtList
                    };

                    string json_new = new JavaScriptSerializer().Serialize(json);
                    streamWriter.Write(json_new);
                }
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"<EFBPS> <SignonRq> <ClientDt>2022-11-16T15:49:24</ClientDt> <LanguagePref>ar-eg</LanguagePref> <SignonProfile> <Sender>EPAY</Sender> <Receiver>55554</Receiver> <MsgCode>RPADVRS</MsgCode> </SignonProfile> </SignonRq> <BankSvcRs> <Status> <StatusCode>0</StatusCode> <ShortDesc>Payment Advice Accepted</ShortDesc> </Status> <RqUID>2gbzu0-20024415-3292123311405059</RqUID> <PmtAdviceRs> <PmtRecAdviceStatus> <PmtTransId> <PmtId>202299002528871093</PmtId> <PmtIdType>EPTN</PmtIdType> </PmtTransId> <SettlDt>2022-11-17T00:00:00</SettlDt> </PmtRecAdviceStatus> </PmtAdviceRs> </BankSvcRs> </EFBPS>";// 
                    efRes = JsonConvert.DeserializeObject<Models.EfinancePay.EFBPS>(response);

                    if (response.Contains("8999") || response.Contains("Amount Less Than The MinAmount"))
                    {
                        mobinil = new Mobinil()
                        {
                            Code = "-1",
                            Message = "لا يمكن ان تكون القيمة اقل من " + minAmount + " جنيه",
                            Total_Amount = "0",
                        };
                    }
                    else
                    {

                        L = new Logging(JsonConvert.SerializeObject(efRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                        L.Exeucte();

                        if (efRes != null && efRes.BankSvcRs.Status != null && efRes.BankSvcRs.Status.StatusCode == 0)
                        {
                            mobinil = new Mobinil()
                            {
                                TransactionId = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                                Code = "200",
                                Message = "عمليه ناجحه",
                                Customer_Code = customerName,
                                Amount = amount,
                                AddedMoney = addedMoney,
                                Total_Amount = totalAmount,
                                Mobile = "01285875862",
                                totalWithAddedMoney = totalAmount,
                                AddedTime = DateTime.Now.ToString(),
                                ServId = ServiceID.ToString(),
                                ServName = serviceName
                            };
                        }
                    }
                }
            }

            catch (System.Exception ex)
            {
                mobinil = new Mobinil()
                {
                    Code = "-1",
                    Message = "خطا عام",
                    Total_Amount = "0",
                };
            }
            return mobinil;
        }


        private Mobinil BeePayment(string mobile, string name, string requestId, string Amount, int serviceID)
        {
            if (serviceID == 176)
            {
                serviceID = 158660;
            }
            else if (serviceID == 177)
            {
                serviceID = 158656;
            }
            else if (serviceID == 77)
            {
                serviceID = 274324;
            }
            else if (serviceID == 178)
            {
                serviceID = 158657;
            }
            else if (serviceID == 178)
            {
                serviceID = 158658;
            }
            else if (serviceID == 180)
            {
                serviceID = 158659;
            }
            else if (serviceID == 84227)
            {
                serviceID = 319;
            }
            else if (serviceID == 84236)
            {
                serviceID = 323;
            }
            else if (serviceID == 69)
            {
                serviceID = 305;
            }
            else if (serviceID == 68)
            {
                serviceID = 305;
            }
            else if (serviceID == 72)
            {
                serviceID = 304;
            }
            else if (serviceID == 70)
            {
                serviceID = 293;
            }
            else if (serviceID == 67)
            {
                serviceID = 306;
            }
            else if (serviceID == 84)
            {
                serviceID = 322;
            }
            else if (serviceID == 84227)
            {
                serviceID = 319;
            }
            else if (serviceID == 84236)
            {
                serviceID = 323;
            }
            else if (serviceID == 69)
            {
                serviceID = 305;
            }
            else if (serviceID == 70)
            {
                serviceID = 293;
            }
            else if (serviceID == 67)
            {
                serviceID = 306;
            }
            else if (serviceID == 84)
            {
                serviceID = 322;
            }
            else if (serviceID == 84233)
            {
                serviceID = 327;
            }
            else if (serviceID == 84238)
            {
                serviceID = 325;
            }
            else if (serviceID == 84237)
            {
                serviceID = 326;
            }
            else if (serviceID == 78)
            {
                serviceID = 319;
            }
         


            string action_result = "";
            int insertdId = 0;
            try
            {
                
                //Integeration.Instance.DenominationID = DenominationId;
                string baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionRequestListInputparamter";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application /json";
                http.Method = "POST";
                http.Timeout = 120000;

                var inputParams = new List<string>();
                if (serviceID == 265)
                {
                    inputParams.Add(name);
                    inputParams.Add(mobile);
                }
                else
                {
                    inputParams.Add(mobile);
                    inputParams.Add(name);
                }
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    MasaryRequest topupRequest = new MasaryRequest();
                    topupRequest.lang = "ar";
                    topupRequest.amount = double.Parse(Amount);
                    topupRequest.serviceId = serviceID;
                    topupRequest.externalId = requestId;
                    topupRequest.parameterInput = inputParams;
                    topupRequest.IsPayAfterInquire = true;
                    string json = new JavaScriptSerializer().Serialize(topupRequest);
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();//"{\"success\":true,\"transaction_id\":\"315523252918\",\"ServiceVersion\":184,\"chargeAmount\":0,\"amount\":0,\"parameterInput\":\"01558305025\",\"StatusText\":\"ناجح\",\"InfoText\":null,\"inquiry_transaction_id\":null}";
                    RequestTestOutPutDTO requestTestOutPutDTO = JsonConvert.DeserializeObject<RequestTestOutPutDTO>(result);
                    Mobinil LogIN = new Mobinil()
                    {
                        AddedMoney = requestTestOutPutDTO.chargeAmount.ToString(),
                        Amount = requestTestOutPutDTO.amount.ToString(),
                        totalWithAddedMoney = (requestTestOutPutDTO.chargeAmount + requestTestOutPutDTO.amount).ToString(),
                        ServName = requestTestOutPutDTO.parameterInput,
                        TransactionId = requestTestOutPutDTO.transaction_id,
                        Message = requestTestOutPutDTO.InfoText,
                        Code = requestTestOutPutDTO.success == true ? "200" : "-1"

                    };
                    if (LogIN.Message == "Wrong amount")
                    {
                        LogIN.Message = "قيمة تبرع خاطئة ، اقل قيمة عشر جنيهات ";
                    }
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
                    return LogIN;
                }
            }
            catch (Exception e)
            {
                action_result = e.Message + " " + DateTime.Now.ToString();
            }

            //Logging Provider Response
            L = new Logging(action_result, ProviderServiceRequestID, 4);
            L.Exeucte();
            Mobinil LogIN1 = new Mobinil();

            return LogIN1;
        }

    }
}