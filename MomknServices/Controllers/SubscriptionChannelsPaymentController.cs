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

namespace MomknServices.Controllers
{
    public class SubscriptionChannelsPaymentController : ApiController
    {
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 162, request_id, DenominationId = 0, UserId = 0;
        Denomination D;
        DenominationServiceProvider DS;
        string[] PSC = new string[4];

        SubscriptionChannelsEfinancePayment log_in = new SubscriptionChannelsEfinancePayment();
        IAccountsApi api;
        public SubscriptionChannelsPaymentController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private string setmessage(string message)
        {
            string return_message = "";

            if (message.Contains("200"))
            {
                return_message = "نجح الاستعلام " + " : " + message;
            }

            else if (message.Contains("720"))
            {
                return_message = "حركة في انتظار التنفيذ " + " : " + message;
            }

            else if (message.Contains("401"))
            {
                return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            }

            //else if (message.Contains("710"))
            //{
            //    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            //}

            else if (message.Contains("700"))
            {
                return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            }

            else if (message.Contains("400"))
            {
                return_message = "هناك بيانات غير صحيحة في الطلب " + " : " + message;
            }

            else if (message.Contains("701"))
            {
                return_message = "بياناتك غير صحيحة " + " : " + message;
            }

            else if (message.Contains("702"))
            {
                return_message = "قيمة مدفوعه غير صحيحة" + " : " + message;
            }

            else if (message.Contains("703"))
            {
                return_message = "رسوم خدمة غير صحيح" + " : " + message;
            }

            else if (message.Contains("704"))
            {
                return_message = "لايمكن دفع الفاتورة من فضلك جربها مع موفر الخدمة" + " : " + message;
            }

            else if (message.Contains("705"))
            {
                return_message = "رقم طلب حركة مكرر" + " : " + message;
            }

            else if (message.Contains("706"))
            {
                return_message = "رقم الحساب غير موجود بالخدمة" + " : " + message;
            }
            else if (message.Contains("707"))
            {
                return_message = "المفوتر غير موجود " + " : " + message;
            }
            else if (message.Contains("708"))
            {
                return_message = "الفاتورة تم دفعها من قبل" + " : " + message;
            }
            else if (message.Contains("709"))
            {
                return_message = "موفر الخدمة لديه الكثير من الطلبات جرب لاحق" + " : " + message;

            }

            else if (message.Contains("710"))
            {
                return_message = "رقم المستعلم غير صحيح لاتمام عملية البحث" + " : " + message;
            }

            else if (message.Contains("711"))
            {
                return_message = "الفاتورة غير موجودة لاتمام عملية البحث" + " : " + message;
            }

            else if (message.Contains("500"))
            {
                return_message = "خطأ في هذا الرقم لتنفيذ البحث" + " : " + message;
            }

            else
            {
                return_message = "هذا الرقم لايمكن تنفيذ الاستعلام عنه الأن جرب لاحقا" + " : " + message;
            }



            return return_message;
        }





        private SubscriptionChannelsPaymentsMessageInfoDetails checkEligibility_valid(string request_id_inquiry, string billingAccount, int BillerID, int userid, string Bill_Number, string ePay_Bill_Record_ID, string PaymentRefInfo)
        {



            SubscriptionChannelsPaymentsMessageInfoDetails cls = new SubscriptionChannelsPaymentsMessageInfoDetails();
            string feesAmounts_ = "", paymentAmounts_ = "", amount_ = "", AccountName = "";


            var result = "";
            //Add payment Log
            request_id = get_request_id(billingAccount, BillerID, userid);


            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", request_id_inquiry);


                feesAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["feesAmounts"]);
                paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                amount_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);


                if (!string.IsNullOrEmpty(amount_) && Single.Parse(amount_) > 0)
                {

                    //Integeration.Instance.DenominationID = DenominationId;
                    Integeration.Instance.GetPSC(PSC, DenominationId);

                    //PSC[0] = "http://164.160.104.66:7001/EfinanceServices/rest/services/";
                    var baseAddress = PSC[0] + "paymentBills";


                    var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                    http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = int.Parse(PSC[1]);



                    List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(Convert.ToString(feesAmounts_));
                    List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(Convert.ToString(paymentAmounts_));

                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {



                        string json_new = new JavaScriptSerializer().Serialize(new
                        {

                            billingAccount = billingAccount,
                            transactionId = request_id,
                            billNumber = Bill_Number,
                            billRecId = ePay_Bill_Record_ID,
                            billerId = BillerID,
                            paymentRefInfo = PaymentRefInfo,
                            feesAmounts,
                            paymentAmounts

                        });


                        streamWriter.Write(json_new);
                    }

                    HttpStatusCode statusCode;


                    var httpResponse = (HttpWebResponse)http.GetResponse();
                    statusCode = httpResponse.StatusCode;



                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();

                        if (Convert.ToString(statusCode) == "OK")
                        {


                            JObject o = JObject.Parse(result);

                            cls.StateCode = 200;
                            cls.MessageDetails = result;
                            cls.StateMessage = "sucsseed";
                            cls.request_id = request_id.ToString();
                            cls.providerPaymentId = o["providerPaymentId"].ToString();


                            cls.Amount = Convert.ToString(amount_);

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ProviderTransactionId='" + cls.providerPaymentId.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + result + "',transactions_types_id=1 where Id='" + request_id + "'");




                        }
                        else
                        {
                            cls.StateCode = -1;
                            cls.MessageDetails = result;
                            cls.StateMessage = result;
                            cls.request_id = request_id.ToString();
                            cls.Amount = Convert.ToString(amount_);
                            cls.providerPaymentId = "";


                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + result + "',transactions_types_id=1  where Id='" + request_id + "'");




                        }








                    }
                }
                else
                {
                    cls.StateCode = -1;
                    cls.MessageDetails = "القيمة فارغة";
                    cls.StateMessage = "القيمة فارغة";
                    cls.request_id = request_id.ToString();

                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',transactions_types_id=1 where Id='" + request_id + "'");


                }




            }
            catch (System.Exception ex)
            {

                cls.StateCode = -1;
                cls.MessageDetails = ex.Message;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',transactions_types_id=1 where Id='" + request_id + "'");


            }

            return cls;

        }

        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                       Convert.ToString(serv_id)));

            return req_id;
        }


        [HttpPost]
        [Tokenization]
        public SubscriptionChannelsEfinancePayment SubscriptionChannelsPayment([FromBody] Efinance_SubscriptionChannels_paymentlast model)

        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;


            string ePay_Bill_Record_ID = model.EPay_Bill_Record_ID;
            string Bill_Number_val = model.Bill_Number_val;


            string BillerID = model.ServiceID;
            //Inquiry ID or CalculateFees ID
            string request_id_inquiry = model.Request_id_inquiry;
            string paymentRefInfo = model.paymentRefInfo;
            string billingAccount = model.BillingAccount;



            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;



            string AccountName = "", msg = "", paymentAmounts_ = "";
            decimal TotalAmount = 0, AddedMoney = 0;
            int DepositeId = 0;




            SubscriptionChannelsPaymentsMessageInfoDetails cls = new SubscriptionChannelsPaymentsMessageInfoDetails();

            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                // DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerID);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                if (DenominationId != 0)
                {
                    try
                    {


                        //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();


                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));
                        TotalAmount = Convert.ToDecimal(myDataSet.Tables[0].Rows[0]["amount"]);
                        AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                        paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);



                        List<paymentAmounts> routes_list = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_);
                        DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(paymentAmounts_);
                        object sumObject;
                        object sumObject_cnt;
                        sumObject = myObjectDT.Compute("Sum(amount)", "");
                        sumObject_cnt = myObjectDT.Compute("Count(amount)", "");







                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = CenterID;


                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                        if (TotalAmount < 1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                        }

                        else
                        {
                            if (TotalAmount <= cBalance)
                            {
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                              162, billingAccount));

                                if (DepositeId == 0)
                                {
                                    NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(sumObject.ToString()), billingAccount, LoginedUser.ChannelIdentifier);


                                    //hold api

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));

                                    cls = checkEligibility_valid(request_id_inquiry, billingAccount, int.Parse(BillerID), UserId, Bill_Number_val, ePay_Bill_Record_ID, paymentRefInfo);

                                    if (Validates.CheckJSON(cls.MessageDetails))
                                    {
                                        if (cls.StateCode == 200)
                                        {




                                            try
                                            {

                                                msg = cls.MessageDetails;

                                                AddedMoney = TotalAmount - decimal.Parse(sumObject.ToString());


                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SubscriptionChannels_send",
                                                                                (BillerID), billingAccount, AccountName,
                                                                                 "", "", TotalAmount, AddedMoney, 1,
                                                                                 UserId, "200", msg, cls.providerPaymentId, msg.ToString(), "", int.Parse(cls.request_id)));

                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);




                                                log_in.Account_number = billingAccount;
                                                log_in.AccountName = AccountName.ToString();


                                                log_in.Bill_Number = Bill_Number_val;
                                                log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                                log_in.BillingAccount = billingAccount;


                                                //Total Payment without Fees
                                                log_in.Total_Amount = sumObject.ToString();
                                                //Total Payment with Fees
                                                log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount.ToString())).ToString();
                                                //Total Fees
                                                log_in.AddedMoney = AddedMoney.ToString();

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;



                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                      ServId, UserId));



                                                //Electricity_log_Payment_Momken
                                                log_in.Request_id_payment = cls.request_id.ToString();
                                                //Electricity_log_Payment_Effinince
                                                log_in.ProviderPaymentID = cls.providerPaymentId;
                                                //Electricity_Invoice
                                                log_in.Invoice_num = DepositeId.ToString();


                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()), Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();


                                                //confirm api

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(sumObject.ToString()));
                                                commission.Exeucte();
                                            }

                                            catch (System.Exception ex)
                                            {
                                                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":service_id:" + BillerID + ":request_id_inquiry:" + request_id_inquiry + ":billingAccount:" + billingAccount + " :result:" + cls.StateMessage + ": amount:" + TotalAmount + " response: " + ex.Message;


                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, request_id);



                                                RequestStatus = 4;

                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);




                                                log_in.Account_number = billingAccount;
                                                log_in.AccountName = AccountName.ToString();


                                                log_in.Bill_Number = Bill_Number_val;

                                                log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                                log_in.BillingAccount = billingAccount;

                                                //Total Payment without Fees
                                                log_in.Total_Amount = sumObject.ToString();
                                                //Total Payment with Fees
                                                log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount.ToString())).ToString();
                                                //Total Fees
                                                log_in.AddedMoney = (decimal.Parse(TotalAmount.ToString()) - decimal.Parse(sumObject.ToString())).ToString();

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;
                                                log_in.Request_id_payment = cls.request_id.ToString();

                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                                log_in.ProviderPaymentID = cls.providerPaymentId;


                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                   ServId, UserId));

                                                log_in.Invoice_num = DepositeId.ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(TotalAmount.ToString())), Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                                //confirm api

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(sumObject.ToString()));
                                                commission.Exeucte();
                                            }




                                        }
                                        else
                                        {


                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails, request_id);


                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                            log_in.BillingAccount = billingAccount;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                        }

                                    }
                                    else
                                    {
                                        if (cls.MessageDetails.Contains("timed out"))
                                        {

                                            msg = cls.MessageDetails;

                                            AddedMoney = TotalAmount - decimal.Parse(sumObject.ToString());

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SubscriptionChannels_send",
                                                                            (BillerID), billingAccount, AccountName,
                                                                             "", "", TotalAmount, AddedMoney, 1,
                                                                             UserId, "200", msg, "", msg.ToString(), "", int.Parse("0")));

                                            RequestStatus = 4;



                                            log_in.Account_number = billingAccount;
                                            log_in.AccountName = AccountName.ToString();


                                            log_in.Bill_Number = Bill_Number_val;
                                            log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                            log_in.BillingAccount = billingAccount;

                                            //Total Payment without Fees
                                            log_in.Total_Amount = sumObject.ToString();
                                            //Total Payment with Fees
                                            log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount.ToString())).ToString();
                                            //Total Fees
                                            log_in.AddedMoney = (decimal.Parse(TotalAmount.ToString()) - decimal.Parse(sumObject.ToString())).ToString();

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                            log_in.AddedTime = DateTime.Now.ToString();
                                            log_in.CenterID = CenterID;
                                            log_in.Request_id_payment = cls.request_id.ToString();

                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                  ServId, UserId));



                                            //Electricity_log_Payment_Momken
                                            log_in.Request_id_payment = cls.request_id.ToString();
                                            //Electricity_log_Payment_Effinince
                                            log_in.ProviderPaymentID = cls.providerPaymentId;
                                            //Electricity_Invoice
                                            log_in.Invoice_num = DepositeId.ToString();


                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (TotalAmount), Convert.ToDecimal(sumObject.ToString()), AddedMoney, 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //confirm api

                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, TotalAmount);
                                            commission.Exeucte();

                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                            log_in.BillingAccount = billingAccount;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                        }
                                    }

                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    log_in.BillingAccount = billingAccount;

                                }




                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                log_in.BillingAccount = billingAccount;

                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                        log_in.BillingAccount = billingAccount;


                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    log_in.BillingAccount = billingAccount;
                }
                //}

                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    log_in.BillingAccount = billingAccount;
                //    RequestStatus = 3;
                //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                //}


            }
            catch (WebException e)
            {
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId);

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

                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":service_id:" + BillerID + ":request_id_inquiry:" + request_id_inquiry + ":billingAccount:" + billingAccount + ": amount:" + TotalAmount;
                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, request_id);


            }
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            log_in.TransactionId = TransactionId;
            return log_in;

        }


    }
}
