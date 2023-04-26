using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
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
    public class GasPaymentController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 206, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        electricityEfinance log_in = new electricityEfinance();
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;


        IAccountsApi api;
        public GasPaymentController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }


        private string get_invoice_message(string mobile_number, string tot_added)
        {
            string msg = DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select msg from messages where servid=140").ToString();
            return msg + " " + mobile_number + " بقيمة " + (decimal.Parse(tot_added.ToString())).ToString();

        }


        private MessageInfoDetails checkEligibility_valid(string request_id_inquiry, string account_number, int service_id, int userid, string Bill_Number, string ePay_Bill_Record_ID, string billRecId, string paymentRefInfo, string billingAccount)
        {


            MessageInfoDetails cls = new MessageInfoDetails();
            string feesAmounts_ = "";
            string paymentAmounts_ = "";
            string amount_ = "";

            var result = "";
            int request_id = get_request_id(account_number, service_id, userid);

            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));


                feesAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["feesAmounts"]);
                paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                amount_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);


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
                            billerId = service_id,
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

                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result+ "' where Id='" + request_id + "'");

                        if (Convert.ToString(statusCode) == "OK")
                        {
                            cls.StateCode = 200;
                            cls.MessageDetails = result;
                            cls.StateMessage = "sucsseed";
                            cls.request_id = request_id.ToString();
                            cls.Amount = Convert.ToString(amount_);
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + account_number + "',Address='" + account_number + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "' where Id='" + request_id + "'");


                        }
                        else
                        {
                            cls.StateCode = -1;
                            cls.MessageDetails = result;
                            cls.StateMessage = result;
                            cls.request_id = request_id.ToString();
                            cls.Amount = Convert.ToString(amount_);
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + account_number + "',Address='" + account_number + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "' where Id='" + request_id + "'");

                        }

                    }
                }
                else
                {
                    cls.StateCode = -1;
                    cls.MessageDetails = "القيمة فارغة";
                    cls.StateMessage = "القيمة فارغة";
                    cls.request_id = request_id.ToString();

                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + account_number + "',Address='" + account_number + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "' where Id='" + request_id + "'");


                }




            }
            catch (System.Exception ex)
            {

                cls.StateCode = -1;
                cls.MessageDetails = ex.Message;
                cls.request_id = request_id.ToString();
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + account_number + "',Address='" + account_number + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "' where Id='" + request_id + "'");


            }

            return cls;

        }
        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                       Convert.ToString(serv_id)));

            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set ServicesId='" + ServId + "',transactions_types_id=1 where Id='" + req_id + "'");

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
        public electricityEfinance GasPayment([FromBody] Efinance_paymentlast model)
        {
            int deduct = 0;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string account_number = model.account_number;
            string Amount_val = model.Amount_val;
            string AccountName = model.AccountName;
            string Address = model.Address;
            string Due_Date = model.Due_Date;
            string Bills_Count = model.Bills_Count;
            string ePay_Bill_Record_ID = model.ePay_Bill_Record_ID;
            string Bill_Number_val = model.Bill_Number_val;
            string Default_Amount = model.Default_Amount;
            string EFinance_Fees = model.EFinance_Fees;
            string service_id = model.service_id;
            string request_id_inquiry = model.request_id_inquiry;
            string paymentRefInfo = model.paymentRefInfo;
            string billingAccount = model.billingAccount;

            string network_id = model.network_id;
            string mobile_no = model.mobile_no;

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;

            decimal added_money = 0;

            decimal Amount = 0;
            int DepositeId = 0;



            MessageInfoDetails cls = new MessageInfoDetails();

            try
            {
                AccountInformation Account_info = new AccountInformation();
                Account_info = get_account_info(request_id_inquiry);


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, service_id);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;

                // DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));

                if (DenominationId != 0)
                {
                    try
                    {



                        //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Default_Amount.ToString())).ToString();
                        DB_Fee.GetFees(DenominationId, decimal.Parse(Default_Amount), int.Parse(CenterID), out added_money);

                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = CenterID;
                        decimal total_inv;

                        DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));
                        Amount = decimal.Parse(myDataSet_electricity.Tables[0].Rows[0]["amount"].ToString());
                        Amount_val = Amount.ToString();

                        total_inv = Amount + added_money;


                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                        if (Amount < 1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                            log_in.Account_number = account_number;
                            log_in.Request_id_payment = request_id_inquiry.ToString();

                        }

                        else
                        {
                            if (total_inv <= cBalance)
                            {
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                              ServId, account_number));

                                if (DepositeId == 0)
                                {
                                    NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, (float)Amount, billingAccount, LoginedUser.ChannelIdentifier);
                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));
                                    cls = checkEligibility_valid(request_id_inquiry, account_number, int.Parse(service_id), UserId, Bill_Number_val, ePay_Bill_Record_ID, ePay_Bill_Record_ID, paymentRefInfo, billingAccount);
                                    if (Validates.CheckJSON(cls.MessageDetails))
                                    {
                                        if (cls.StateCode == 200)
                                        {

                                            if (!string.IsNullOrEmpty(Amount_val))
                                            {
                                                Amount = decimal.Parse(Amount_val);
                                            }
                                            else
                                            {

                                                Amount = decimal.Parse(cls.Amount);
                                            }

                                            try
                                            {
                                                string msg = "";
                                                msg = cls.MessageDetails;
                                                log_in.AddedMoney = (decimal.Parse(EFinance_Fees.ToString()) + added_money).ToString();
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Gas_egypt_send",
                                                                                 service_id, account_number, AccountName,
                                                                                 "", Due_Date, Amount, decimal.Parse(log_in.AddedMoney), 1,
                                                                                 UserId, msg, msg, null, msg.ToString(), mobile_no.ToString()));


                                                deduct = 1;
                                                log_in.Account_number = account_number.ToString();
                                                if (!string.IsNullOrEmpty(AccountName))
                                                    log_in.AccountName = AccountName.ToString();
                                                else
                                                    log_in.AccountName = "";
                                                log_in.Address = "";
                                                log_in.Due_Date = Due_Date;
                                                log_in.Bill_Number_val = Bill_Number_val;
                                                log_in.Bills_Count = Bills_Count;
                                                log_in.Default_Amount = Default_Amount;
                                                log_in.EFinance_Fees = EFinance_Fees;
                                                log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                                log_in.billingAccount = billingAccount;
                                                log_in.Amount = Amount.ToString();

                                                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;
                                                log_in.Request_id_payment = cls.request_id.ToString();
                                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                      ServId, UserId));

                                                log_in.Invoice_num = DepositeId.ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, total_inv);
                                                commission.Exeucte();


                                            }

                                            catch (System.Exception ex)
                                            {
                                                //string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":account_number:" + account_number + ":Amount_val:" + Amount_val + ":AccountName:" + AccountName + ":Address:" + Address + ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount + ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id + ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo + ":billingAccount:" + billingAccount + " :result:" + cls.StateMessage + ": amount:" + Amount + "added_money:" + added_money + "total_inv" + total_inv + " response: " + ex.Message;


                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails+":"+ex.Message, int.Parse(cls.request_id));
                                                if (deduct != 1)
                                                {
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Gas_egypt_send",
                                                                               service_id, account_number, "",
                                                                               "", "", Amount, decimal.Parse(log_in.AddedMoney), 1,
                                                                               UserId, ex.Message, ex.Message, null, cls.MessageDetails, ""));

                                                }

                                                RequestStatus = 4;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                log_in.Account_number = account_number.ToString();
                                                log_in.AccountName = AccountName;
                                                log_in.Address = Address;
                                                log_in.Due_Date = Due_Date;
                                                log_in.Bill_Number_val = Bill_Number_val;
                                                log_in.Bills_Count = Bills_Count;
                                                log_in.Default_Amount = Default_Amount;
                                                log_in.EFinance_Fees = EFinance_Fees;
                                                log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                                log_in.billingAccount = billingAccount;
                                                log_in.AddedMoney = (decimal.Parse(EFinance_Fees.ToString()) + added_money).ToString();
                                                log_in.Amount = Amount.ToString();
                                                
                                                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();


                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;
                                                log_in.Request_id_payment = cls.request_id.ToString();
                                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();





                                                log_in.Invoice_num = DepositeId.ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                            }




                                        }
                                        else
                                        {


                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails, int.Parse(cls.request_id));

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                            log_in.Account_number = account_number;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                        }
                                    }
                                    else
                                    {
                                        if (cls.MessageDetails.Contains("timed out"))
                                        {
                                            log_in.AddedMoney = (decimal.Parse(EFinance_Fees.ToString()) + added_money).ToString();
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Gas_egypt_send",
                                                                             service_id, account_number, AccountName,
                                                                             "", "", Amount, decimal.Parse(log_in.AddedMoney), 1,
                                                                             UserId, cls.MessageDetails, cls.MessageDetails, null, cls.MessageDetails.ToString(), ""));



                                            log_in.Account_number = account_number.ToString();
                                            log_in.AccountName = AccountName;
                                            log_in.Address = Address;
                                            log_in.Due_Date = Due_Date;
                                            log_in.Bill_Number_val = Bill_Number_val;
                                            log_in.Bills_Count = Bills_Count;
                                            log_in.Default_Amount = Default_Amount;
                                            log_in.EFinance_Fees = EFinance_Fees;
                                            log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                            log_in.billingAccount = billingAccount;
                                            log_in.Amount = Amount.ToString();
                                       
                                            log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                            log_in.AddedTime = DateTime.Now.ToString();
                                            log_in.CenterID = CenterID;
                                            log_in.Request_id_payment = cls.request_id.ToString();
                                            log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                                            RequestStatus = 4;


                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                  ServId, UserId));

                                            log_in.Invoice_num = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                             added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //Task.Run(() =>api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(Amount.ToString()));
                                            commission.Exeucte();
                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                            log_in.Account_number = account_number;

                                        }

                                    }



                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MaxValue, D.MaxValue, D.Interval);
                                    log_in.Account_number = account_number;
                                }




                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                log_in.Account_number = account_number;


                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                        log_in.Account_number = account_number;


                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    log_in.Account_number = account_number;
                }
                //}

                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    log_in.Account_number = account_number;
                //    RequestStatus = 3;
                //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                //}


            }
            catch (WebException e)
            {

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

                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":account_number:" + account_number + ":Amount_val:" + Amount_val + ":AccountName:" + AccountName + ":Address:" + Address + ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount + ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id + ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo + ":billingAccount:" + billingAccount;

                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, int.Parse(request_id_inquiry));
                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            return log_in;

        }










    }
}
