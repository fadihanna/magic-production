using System;
using System.Collections.Generic;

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
using System.Threading;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class WaterCardPaymentController : ApiController
    {
        protected static Thread RunThread;
        string AccountName = "", msg = "", CardData = "", paymentAmounts_ = "", count_trans = "0", ePay_Bill_Record_ID, Bill_Number_val, BillerID, request_id_inquiry, paymentRefInfo, billingAccount, CardType;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 203, UserId = 0;
        string CenterID;
        int req_id, request_id = 0, DepositeId = 0;
        decimal AddedMoney = 0;
        decimal TotalAmount = 0;

        int NewRequestId = 0;
        string TransactionId = "";
        int DenominationId = 0;
        int RequestStatus = 1;
        string[] PSC = new string[4];
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;

        ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();

        IAccountsApi api;
        public WaterCardPaymentController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        private string get_invoice_message(string mobile_number, string tot_added)
        {
            string msg = DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select msg from messages where servid=140").ToString();

            return msg + " " + mobile_number + " بقيمة " + (decimal.Parse(tot_added.ToString())).ToString();



        }


        private ElectricityPaymentsMessageInfoDetails checkEligibility_valid(string request_id_inquiry, string billingAccount, int BillerID, int userid, string Bill_Number, string ePay_Bill_Record_ID, string paymentRefInfo, string CardType)
        {



            ElectricityPaymentsMessageInfoDetails cls = new ElectricityPaymentsMessageInfoDetails();
            string feesAmounts_ = "", paymentAmounts_ = "", amount_ = "", AccountName = "", totalDeducts = "";


            var result = "";
            //Add payment Log
            request_id = get_request_id(billingAccount, BillerID, userid, request_id_inquiry);


            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", request_id_inquiry);


                feesAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["feesAmounts"]);
                paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                amount_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                totalDeducts = Convert.ToString(myDataSet.Tables[0].Rows[0]["totalDeducts"]);

                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',totalDeducts='" + totalDeducts + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "' where Id='" + request_id + "'");

                if (!string.IsNullOrEmpty(amount_) && Single.Parse(amount_) > 0)
                {

                    //Integeration.Instance.DenominationID = DenominationId;
                    Integeration.Instance.GetPSC(PSC, DenominationId);
                    //PSC[0] = "http://localhost:7001/WaterCardsRechargeTest/rest/service/";
                    var baseAddress = PSC[0] + "paymentBills";

                    var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                    http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = int.Parse(PSC[1]);

                    List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(Convert.ToString(feesAmounts_));
                    List<paymentCardAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentCardAmounts>>(Convert.ToString(paymentAmounts_));


                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {



                        string json_new = new JavaScriptSerializer().Serialize(new
                        {


                            billingAcccount = billingAccount,
                            transactionId = request_id,
                            cardType = CardType,
                            billerId = BillerID,
                            billNumber = Bill_Number,
                            billRecId = ePay_Bill_Record_ID,
                            paymentRefInfo = paymentRefInfo,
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
                            cls.CardData = o["cardData"].ToString();
                            cls.MomknPaymentId = o["momknPaymentId"].ToString();
                            cls.Amount = Convert.ToString(amount_);

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + cls.StateCode + "',ProviderTransactionId='" + cls.providerPaymentId.ToString() + "',ECardmomknPaymentId='" + cls.MomknPaymentId.ToString() + "',Provider_Response='" + result + "' where Id='" + request_id + "'");





                        }
                        else
                        {
                            cls.StateCode = -1;
                            cls.MessageDetails = result;
                            cls.StateMessage = result;
                            cls.request_id = request_id.ToString();
                            cls.Amount = Convert.ToString(amount_);
                            cls.providerPaymentId = "";
                            cls.CardData = "";
                            cls.MomknPaymentId = "";
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + cls.StateCode + "',Provider_Response='" + result + "' where Id='" + request_id + "'");



                        }





                    }
                }
                else
                {
                    cls.StateCode = -1;
                    cls.MessageDetails = "القيمة فارغة";
                    cls.StateMessage = "القيمة فارغة";
                    cls.request_id = request_id.ToString();


                }




            }
            catch (System.Exception ex)
            {


                if (ex.Message.ToLower().Contains("timed out"))
                {
                    cls.StateCode = -1;
                    RunThread = new Thread(new ThreadStart(Execute));
                    RunThread.Start();
                }
                else

                    cls.StateCode = GetData.GetCode(ex.Message);
                cls.MessageDetails = GetData.SetMessage(ex.Message, ServId);


                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',totalDeducts='" + totalDeducts + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "' where Id='" + request_id + "'");



            }

            return cls;

        }

        private int get_request_id(string account_number, int serv_id, int userid, string request_id_inquiry)
        {




            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                          account_number, userid,
                                                                       Convert.ToString(serv_id), 1, request_id_inquiry, ServId));



            return req_id;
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
        public ElectricityCardEfinancePayment WaterCardPayment([FromBody] Efinance_Card_paymentlast model)

        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            CenterID = LoginedUser.AccountID;


            ePay_Bill_Record_ID = model.EPay_Bill_Record_ID;
            Bill_Number_val = model.Bill_Number_val;
            BillerID = model.BillerID;
            //Calculate Fees ID
            request_id_inquiry = model.Request_id_inquiry;
            paymentRefInfo = model.PaymentRefInfo;
            billingAccount = model.BillingAccount;
            CardType = model.CardType;






            ElectricityPaymentsMessageInfoDetails cls = new ElectricityPaymentsMessageInfoDetails();

            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerID);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));

                if (DenominationId != 0)
                {
                    try
                    {




                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));
                        TotalAmount = Convert.ToDecimal(myDataSet.Tables[0].Rows[0]["amount"]);
                        AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                        paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);


                        if (paymentAmounts_ != "0")
                        {
                            List<paymentCardAmounts> routes_list = new JavaScriptSerializer().Deserialize<List<paymentCardAmounts>>(paymentAmounts_);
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
                                count_trans = (DB.ExecuteScalar(ConnectionString2, "CountElectricityCardTransaction", int.Parse(request_id_inquiry), 1).ToString());
                                if (count_trans == "0")
                                {
                                    if (TotalAmount <= cBalance)
                                    {
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                                      160, billingAccount));

                                        if (DepositeId == 0)
                                        {
                                            NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(sumObject.ToString()), billingAccount, LoginedUser.ChannelIdentifier);
                                            api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel
                                                                                (
                                                                                    amount: (double)TotalAmount
                                                                                ));
                                            cls = checkEligibility_valid(request_id_inquiry, billingAccount, int.Parse(BillerID), UserId, Bill_Number_val, ePay_Bill_Record_ID, paymentRefInfo, CardType);

                                            if (cls.StateCode == 200)
                                            {

                                                try
                                                {

                                                    msg = cls.MessageDetails;
                                                    CardData = cls.CardData;
                                                    AddedMoney = TotalAmount - decimal.Parse(sumObject.ToString());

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
                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                    //Electricity_log_Payment_Momken
                                                    log_in.Request_id_payment = cls.request_id.ToString();
                                                    //Electricity_log_Payment_Effinince
                                                    log_in.ProviderPaymentID = cls.providerPaymentId;

                                                    log_in.MomknPaymentId = cls.MomknPaymentId;

                                                    log_in.CardData = CardData;


                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Water_card_egypt_send",
                                                                                    (BillerID), billingAccount, AccountName,
                                                                                     "", "", TotalAmount, AddedMoney, 1,
                                                                                     UserId, "200", msg, cls.providerPaymentId, msg.ToString(), "", CardType, CardData, int.Parse(cls.request_id), cls.MomknPaymentId));

                                                    //Electricity_Invoice
                                                    log_in.Invoice_num = DepositeId.ToString();

                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()) , Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(sumObject.ToString()));
                                                    commission.Exeucte();
                                                }

                                                catch (System.Exception ex)
                                                {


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
                                                    RequestStatus = 4;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                    log_in.ProviderPaymentID = cls.providerPaymentId;
                                                    log_in.CardData = cls.CardData;
                                                    log_in.MomknPaymentId = cls.MomknPaymentId;

                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()) , Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), 0, "", false, NewRequestId).ToString();
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(sumObject.ToString()));
                                                    commission.Exeucte();

                                                    try
                                                    {

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Water_card_egypt_send_retry",
                                                                                        (BillerID), billingAccount, AccountName,
                                                                                         "", "", TotalAmount, AddedMoney, 1,
                                                                                         UserId, "200", msg, cls.providerPaymentId, msg.ToString(), "", CardType, CardData, int.Parse(cls.request_id), cls.MomknPaymentId));

                                                        RequestStatus = 2;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()) , Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(DepositeId), "", false, NewRequestId).ToString();


                                                    }
                                                    catch (Exception exp)
                                                    {
                                                        string request_message = "BillerID :" + BillerID + ":billingAccount:" + billingAccount + ":AccountName:" + AccountName + ":TotalAmount:" + TotalAmount + ":AddedMoney:" + AddedMoney + ":user_id:" + UserId + ":msg:" + msg + ":CardType:" + CardType + ":CardData:" + CardData + ":MomknPaymentId:" + cls.MomknPaymentId + " :result:" + cls.StateMessage + ":providerPaymentId:" + cls.providerPaymentId + " response: " + " EXP1: " + ex.Message + " EXP2: " + exp.Message + " ";
                                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, int.Parse(cls.request_id));


                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                   ServId, UserId));
                                                        log_in.Invoice_num = DepositeId.ToString();
                                                        RequestStatus = 4;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()), Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                    }

                                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));


                                                }
                                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertPengingPaymentCard", paymentRefInfo, request_id, model.CardType, model.HostTransactionId, 1);
                                                var json = new JavaScriptSerializer().Serialize(log_in);
                                                int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", CenterID,
                                                           "", json.ToString(), "WaterCardPayment"));

                                            }
                                            else
                                            {

                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails, request_id.ToString());


                                                log_in.Code = cls.StateCode.ToString();
                                                log_in.Message = cls.MessageDetails;
                                                log_in.BillingAccount = billingAccount;
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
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
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);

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
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        }
                        log_in.Message = DtMsg.Rows[0][1].ToString();
                        log_in.Code = DtMsg.Rows[0][0].ToString();
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    log_in.Message = DtMsg.Rows[0][1].ToString();
                    log_in.Code = DtMsg.Rows[0][0].ToString();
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

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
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
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                }

                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + cls.MessageDetails + "',ServicesId='" + ServId + "'where Id='" + req_id + "'");

            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            log_in.TransactionId = TransactionId;
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            return log_in;

        }



        private void Execute()
        {

            Cancelation C = new Cancelation();
            C.AccountNumber = billingAccount;
            C.BillingAccount = billingAccount;
            C.CardType = CardType;
            C.PaymentRefInfo = paymentRefInfo;
            C.RequestIdInquiry = request_id_inquiry.ToString();
            C.ServiceId = BillerID;
            C.ServId = ServId;
            C.UserId = UserId;
            C.CenterId = CenterID;
            C.PaymentHostTransactionId = NewRequestId.ToString();
            C.Cancel();
        }



    }
}
