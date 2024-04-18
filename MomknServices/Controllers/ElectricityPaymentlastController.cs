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
using Newtonsoft.Json;
using System.Linq;
using System.Text;

namespace MomknServices.Controllers
{
    public class ElectricityPaymentlastController : ApiController
    {
        Denomination D;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 140, NewRequestId = 0;
        string TransactionId = "";
        int DenominationId = 0, RequestStatus = 1, UserId = 0, request_id = 0;
        string[] PSC = new string[4];
        electricityEfinance log_in = new electricityEfinance();
        DataTable DtMsg;
        IAccountsApi api;
        public ElectricityPaymentlastController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        private MessageInfoDetails checkEligibility_valid(string request_id_inquiry, string account_number, int service_id, int userid, string Bill_Number, string ePay_Bill_Record_ID, string billRecId, string paymentRefInfo, string billingAccount)
        {



            MessageInfoDetails cls = new MessageInfoDetails();
            string feesAmounts_ = "";
            string paymentAmounts_ = "";
            string amount_ = "";

            var result = "";
            request_id = get_request_id(account_number, service_id, userid);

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
                    // PSC[0] = "http://164.160.104.66:7001/Electricity/rest/electricityService/";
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


                            billingAcccount = billingAccount,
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
                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result + "' where Id='" + request_id + "'");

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
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + ex.Message + "',AccountName='" + account_number + "',Address='" + account_number + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "' where Id='" + request_id + "'");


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
        public electricityEfinance ElectricityPaymentlast([FromBody] Efinance_paymentlast model)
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
            string request_id_inquiry = model.request_id_inquiry.Split('|')[1];
            string requestId = model.request_id_inquiry.Split('|')[0];
            string paymentRefInfo = model.paymentRefInfo;
            string billingAccount = model.billingAccount;

            string network_id = model.network_id;
            string mobile_no = model.mobile_no;


            decimal added_money = 0;
            string msg = "", paymentAmounts_ = "", feesAmounts_ = "";

            decimal Amount = 0;
            int DepositeId = 0;
            object sumObject = 0;



            //MessageInfoDetails cls = new MessageInfoDetails();





            try
            {
                AccountInformation Account_info = new AccountInformation();
                Account_info = get_account_info(requestId);


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, service_id);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));

                if (DenominationId != 0)
                {
                    try
                    {

                        //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Default_Amount.ToString())).ToString();
                        //DB_Fee.GetFees(DenominationId, decimal.Parse(Default_Amount.ToString()), int.Parse(CenterID), out added_money);

                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = CenterID;

                        DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(requestId));
                        Amount = Convert.ToDecimal(myDataSet_electricity.Tables[0].Rows[0]["amount"].ToString());
                        Amount_val = Amount.ToString();
                        paymentAmounts_ = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["paymentAmounts"]);
                        feesAmounts_ = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["feesAmounts"]);

                        if (paymentAmounts_ != "0")
                        {
                            //List<paymentCardAmounts> routes_list = new JavaScriptSerializer().Deserialize<List<paymentCardAmounts>>(paymentAmounts_);
                            //DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(paymentAmounts_);

                            //sumObject = myObjectDT.Compute("Sum(amount)", "");

                            //List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(feesAmounts_);
                            EFinance_Fees = feesAmounts_;// feesAmounts.Sum(item => double.Parse(item.amount)) + "";

                            decimal total_inv;
                            //Amount = Single.Parse(Amount_val.ToString());

                            total_inv = decimal.Parse(Amount_val);
                            //total_inv = Amount + added_money;


                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                            if (Amount < 1)
                            {
                                //log_in.Message = " لايسمح بقيمة زيرو واقل قيمة للسداد لكل فواتيرالكهرباء بأقل من  1 جنيها !";
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Account_number = account_number;
                                log_in.Request_id_payment = request_id_inquiry.ToString();

                            }

                            else
                            {
                                if (total_inv <= cBalance)
                                {
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                                  140, account_number));

                                    if (DepositeId == 0)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(sumObject), billingAccount, LoginedUser.ChannelIdentifier);

                                        //cls = checkEligibility_valid(request_id_inquiry, account_number, int.Parse(service_id), UserId, Bill_Number_val, ePay_Bill_Record_ID, ePay_Bill_Record_ID, paymentRefInfo, billingAccount);
                                        model.request_id_inquiry = request_id_inquiry;
                                        model.Due_Date = DateTime.Now.ToString();
                                        model.paymentRefInfo = service_id != "99021" ? NewRequestId.ToString() : model.paymentRefInfo;

                                        //string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];
                                        //if (isBeeService == "1" && service_id != "99019")
                                        if (service_id == "99021")
                                            send_invoice(model);
                                        else if (service_id == "99019")
                                            Beesend_invoice(model);
                                        else
                                            MasarySwitchPayment(model);
                                        //else
                                        //    send_invoice(model);

                                        //if (Validates.CheckJSON(cls.MessageDetails))
                                        //{
                                        if (log_in.Code == "200")
                                        {

                                            try
                                            {
                                                if (service_id == "99021")
                                                    log_in.AddedMoney = "0";
                                                //if (string.IsNullOrEmpty(AccountName))
                                                //    AccountName = "";
                                                //msg = cls.MessageDetails;
                                                //log_in.AddedMoney = (decimal.Parse(EFinance_Fees.ToString()) + added_money).ToString();
                                                //added_money = decimal.Parse(EFinance_Fees.ToString()) + added_money;
                                                //log_in.AddedMoney = added_money.ToString();
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "electricity_egypt_sendMagic",
                                                                                 service_id, account_number, AccountName,
                                                                                 "", Due_Date, log_in.Amount, decimal.Parse(log_in.AddedMoney), 1,
                                                                                 UserId, msg, msg, null, msg.ToString(), "", log_in.TransactionId));

                                                deduct = 1;

                                                //log_in.Account_number = account_number.ToString();
                                                //log_in.AccountName = AccountName.ToString();
                                                //log_in.Address = "";
                                                //log_in.Due_Date = Due_Date;
                                                //log_in.Bill_Number_val = Bill_Number_val;
                                                //log_in.Bills_Count = Bills_Count;
                                                //log_in.Default_Amount = Default_Amount;
                                                //log_in.EFinance_Fees = EFinance_Fees;
                                                //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                                //log_in.billingAccount = billingAccount;
                                                //log_in.Amount = Amount.ToString();

                                                //log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;
                                                //log_in.Request_id_payment = cls.request_id.ToString();
                                                //log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                      ServId, UserId));

                                                log_in.Invoice_num = DepositeId.ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                              added_money), Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();


                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Default_Amount));
                                                commission.Exeucte();

                                            }

                                            catch (System.Exception ex)
                                            {
                                                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":account_number:" + account_number + ":Amount_val:" + Amount_val + ":AccountName:" + AccountName + ":Address:" + Address + ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount + ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id + ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo + ":billingAccount:" + billingAccount + " :result:" + ex.Message + ": amount:" + Amount + "added_money:" + added_money + "total_inv" + total_inv + " response: " + ex.Message;


                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, request_id);
                                                if (deduct != 1)
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "electricity_egypt_sendMagic",
                                                                               service_id, account_number, "",
                                                                               "", "", Amount, added_money, 1,
                                                                               UserId, ex.Message, ex.Message, null, ex.Message.ToString(), "", string.Empty));
                                                RequestStatus = 4;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                //log_in.Account_number = account_number.ToString();
                                                //log_in.AccountName = AccountName;
                                                //log_in.Address = Address;
                                                //log_in.Due_Date = Due_Date;
                                                //log_in.Bill_Number_val = Bill_Number_val;
                                                //log_in.Bills_Count = Bills_Count;
                                                //log_in.Default_Amount = Default_Amount;
                                                //log_in.EFinance_Fees = EFinance_Fees;
                                                //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                                //log_in.billingAccount = billingAccount;

                                                //log_in.Amount = Amount.ToString();
                                                //log_in.AddedMoney = added_money.ToString();
                                                //log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();


                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;
                                                log_in.Request_id_payment = log_in.Request_id_payment.ToString();
                                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();





                                                log_in.Invoice_num = "001001";
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), Amount + added_money,
                                                                 Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                                //Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, total_inv);
                                                //commission.Exeucte();
                                            }

                                        }
                                        else
                                        {

                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", log_in.Message, request_id);

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                            log_in.Account_number = account_number;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        }
                                        //}
                                        //else
                                        //{
                                        //    if (cls.MessageDetails.Contains("timed out"))
                                        //    {

                                        //        log_in.AddedMoney = (decimal.Parse(EFinance_Fees.ToString()) + added_money).ToString();
                                        //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "electricity_egypt_send",
                                        //                                         service_id, account_number, AccountName,
                                        //                                         "", Due_Date, Amount, decimal.Parse(log_in.AddedMoney), 1,
                                        //                                         UserId, cls.MessageDetails, cls.MessageDetails, null, cls.MessageDetails.ToString(), mobile_no.ToString()));



                                        //        log_in.Account_number = account_number.ToString();
                                        //        log_in.AccountName = AccountName.ToString();
                                        //        log_in.Address = "";
                                        //        log_in.Due_Date = Due_Date;
                                        //        log_in.Bill_Number_val = Bill_Number_val;
                                        //        log_in.Bills_Count = Bills_Count;
                                        //        log_in.Default_Amount = Default_Amount;
                                        //        log_in.EFinance_Fees = EFinance_Fees;
                                        //        log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                        //        log_in.billingAccount = billingAccount;
                                        //        log_in.Amount = Amount.ToString();

                                        //        log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                        //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                        //        log_in.AddedTime = DateTime.Now.ToString();
                                        //        log_in.CenterID = CenterID;
                                        //        log_in.Request_id_payment = cls.request_id.ToString();
                                        //        log_in.totalWithAddedMoney = (Amount + added_money).ToString();

                                        //        RequestStatus = 4;



                                        //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                        //                                              ServId, UserId));

                                        //        log_in.Invoice_num = DepositeId.ToString();
                                        //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                        //                      added_money), Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();


                                        //        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                        //        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Default_Amount));
                                        //        commission.Exeucte();
                                        //    }
                                        //    else
                                        //    {
                                        //        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails, int.Parse(cls.request_id));

                                        //        DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(cls.MessageDetails), DS.ServiceProviderID, model.Language);
                                        //        //DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                        //        log_in.Account_number = account_number;
                                        //        RequestStatus = 3;
                                        //        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        //    }
                                        //}



                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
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
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);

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

                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
            }
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set InvId='" + DepositeId +  "' where Id='" + request_id + "'");
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + log_in.Message + "',InvId='" + DepositeId + "' where Id='" + request_id + "'");
            //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", msg,request_id);
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            log_in.TransactionId = TransactionId;
            return log_in;

        }

        private electricityEfinance Beesend_invoice(Efinance_paymentlast paymentRequest)
        {
            try
            {
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", paymentRequest.service_id).ToString());
                decimal Fees = GetServiceCharge(newServiceID, double.Parse(paymentRequest.Default_Amount));
                paymentRequest.service_id = newServiceID.ToString();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8100/api/Bee/ElectricityPaymentlast");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(paymentRequest);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    TransactionPaymentRequestOutputDTO dataModel = new TransactionPaymentRequestOutputDTO();
                    dataModel = JsonConvert.DeserializeObject<TransactionPaymentRequestOutputDTO>(response);
                    log_in = new electricityEfinance()
                    {
                        Account_number = paymentRequest.account_number,
                        AccountName = dataModel.data?.details_list?.Count > 0 ? string.Join(",",
                                    dataModel.data.details_list.FirstOrDefault()
                                    .Select(x => new
                                    {
                                        desc = x.key.Replace("customer_id", "رقم العميل")
                                                    .Replace("customer_name", "اسم العميل")
                                                    .Replace("customer_address", "العنوان")
                                                    .Replace("total_unpaid_amount", "المتبقي")
                                                    .Replace("esdar_month", "شهر")
                                                    .Replace("esdar_year", "سنة") + ": " + x.value + Environment.NewLine
                                    })
                                    .Select(x => x.desc)) : "عملية ناجحة",
                        Address = paymentRequest.Address,
                        Due_Date = DateTime.Now.ToShortDateString(),
                        Bill_Number = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Bills_Count = "1",
                        AddedMoney = Fees.ToString(),
                        AddedTime = DateTime.Now.ToString(),
                        Amount = paymentRequest.Default_Amount,
                        Default_Amount = paymentRequest.Default_Amount,
                        billingAccount = paymentRequest.account_number,
                        Bill_Number_val = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Code = (dataModel.data != null && dataModel.data.status == "SUCCESS" || dataModel.data.status == "NEW" || dataModel.data.status == "IN_PROGRESS") ? "200" : "-1",
                        EFinance_Fees = Fees.ToString(),
                        EPay_Bill_Record_ID = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Invoice_num = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        Message = (dataModel.data != null && dataModel.data.status == "SUCCESS" || dataModel.data.status == "NEW" || dataModel.data.status == "IN_PROGRESS") ? "عمليه ناجحه" : "عملية فاشلة",
                        Request_id_inquiry = paymentRequest.paymentRefInfo,
                        Request_id_payment = dataModel.data != null ? dataModel.data?.transaction_id : null,
                        totalWithAddedMoney = (decimal.Parse(paymentRequest.Default_Amount) + Fees).ToString(),
                        Total_Amount = (decimal.Parse(paymentRequest.Default_Amount) + Fees).ToString(),
                        TransactionId = dataModel.data != null ? dataModel.data?.transaction_id : null
                    };
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        private SIPayRes MasarySwitchPayment(Efinance_paymentlast paymentList)
        {
            int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewMasaryServiceID", paymentList.service_id).ToString());
            string baseAddress;
            SIPayRes payRes = new SIPayRes();

            string amount = paymentList.Default_Amount;
            string responseSerivce = "";
            decimal Fees = MasaryGetServiceCharge(newServiceID, double.Parse(amount));

            try
            {
                baseAddress = @"http://localhost:8100/api/Masary/TransactionPaymentRequest"; //PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = paymentList.paymentRefInfo;
                directTopupPayment.inquiry_transaction_id = paymentList.request_id_inquiry;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = paymentList.account_number;
                directTopupPayment.serviceId = newServiceID;
                directTopupPayment.ServiceVersion = 534;
                directTopupPayment.chargeAmount = Fees;
                var request = string.Empty;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(directTopupPayment).ToString();
                    streamWriter.Write(json);
                    request = json;
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseSerivce = streamReader.ReadToEnd();
                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status == "SUCCESS" || response.data?.status == "IN_PROGRESS"
                        || response.data?.status == "NEW" || response.data?.status_text?.ToLower() == "success"))////o["success"].ToString() == "true"
                    {
                        log_in = new electricityEfinance()
                        {
                            Account_number = paymentList.account_number,
                            AccountName = response?.data?.details_list?.Count > 0 ? string.Join(",",
                                    response?.data?.details_list.FirstOrDefault()
                                    .Select(x => new
                                    {
                                        desc = x.key.Replace("customer_id", "رقم العميل")
                                                    .Replace("customer_name", "اسم العميل")
                                                    .Replace("customer_address", "العنوان")
                                                    .Replace("total_unpaid_amount", "المتبقي")
                                                    .Replace("esdar_month", "شهر")
                                                    .Replace("esdar_year", "سنة") + ": " + x.value + Environment.NewLine
                                    })
                                    .Select(x => x.desc)) : "عملية ناجحة",
                            Address = paymentList.Address,
                            Due_Date = DateTime.Now.ToShortDateString(),
                            Bill_Number = response?.data != null ? response?.data?.transaction_id : null,
                            Bills_Count = "1",
                            AddedMoney = Fees.ToString(),
                            AddedTime = DateTime.Now.ToString(),
                            Amount = paymentList.Default_Amount,
                            Default_Amount = paymentList.Default_Amount,
                            billingAccount = paymentList.account_number,
                            Bill_Number_val = response?.data != null ? response?.data?.transaction_id : null,
                            Code = (response?.data != null && response?.data.status == "SUCCESS"
                            || response?.data.status?.ToLower() == "success"
                            || response?.data?.status == "NEW"
                            || response?.data?.status.ToLower() == "new"
                            || response?.data?.status == "IN_PROGRESS") ? "200" : "-1",
                            EFinance_Fees = Fees.ToString(),
                            EPay_Bill_Record_ID = response?.data != null ? response?.data?.transaction_id : null,
                            Invoice_num = response?.data != null ? response?.data?.transaction_id : null,
                            Message = (response?.data != null && response?.data.status == "SUCCESS"
                            || response?.data.status?.ToLower() == "success"
                            || response?.data?.status == "NEW"
                            || response?.data?.status.ToLower() == "new"
                            || response?.data?.status == "IN_PROGRESS") ? "عمليه ناجحه" : "عملية فاشلة",
                            Request_id_inquiry = paymentList.paymentRefInfo,
                            Request_id_payment = response?.data != null ? response?.data?.transaction_id : null,
                            totalWithAddedMoney = (decimal.Parse(paymentList.Default_Amount) + Fees).ToString(),
                            Total_Amount = (decimal.Parse(paymentList.Default_Amount) + Fees).ToString(),
                            TransactionId = response?.data != null ? response?.data?.transaction_id : null
                        };
                    }
                    else
                    {
                        payRes = new SIPayRes()
                        {
                            AddedMoney = Fees.ToString(),
                            BillingAccount = paymentList.account_number,
                            Code = "-1",
                            Description = "عملية فاشلة",
                            Message = "عملية فاشلة",
                        };
                    }
                }
            }
            catch (System.Exception ex)
            {
                responseSerivce = ex.Message;
                payRes = new SIPayRes()
                {
                    AddedMoney = Fees.ToString(),
                    BillingAccount = paymentList.account_number,
                    Code = "-1",
                    Description = "عملية فاشلة",
                    Message = "عملية فاشلة",
                };
            }
            return payRes;
        }
        public static decimal MasaryGetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/Masary/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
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
        private electricityEfinance send_invoice(Efinance_paymentlast paymentRequest)
        {
            paymentRequest.service_id = paymentRequest.service_id == "99008" ? "99007" : paymentRequest.service_id;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8100/api/MomkenElectricity/ElectricityPaymentlast");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(paymentRequest);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        public static decimal GetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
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

    }
}
