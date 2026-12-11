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
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetailsCustom(D.ID);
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
                                        else if (DS.Partner == 6)
                                            // Beesend_invoice(model);
                                            FawryPayment(model, LoginedUser, DS.NameAr);
                                        else
                                            MasarySwitchPayment(model);
                                        //else
                                        //    send_invoice(model);

                                        //if (Validates.CheckJSON(cls.MessageDetails))
                                        //{
                                        if (log_in.Code == "200")
                                        {
                                            // إنشاء مسار ملف اللوج مع تاريخ اليوم
                                            string logFilePath = System.IO.Path.Combine(
                                                System.AppDomain.CurrentDomain.BaseDirectory,
                                                "Logs",
                                                $"TransactionLog_{DateTime.Now.ToString("yyyy-MM-dd")}.txt"
                                            );

                                            // دالة مساعدة لتسجيل اللوج
                                           
                                            try
                                            {
                                                WriteLog($"=== بدء المعاملة ===");
                                                WriteLog($"service_id: {service_id}, account_number: {account_number}, Amount: {Amount}, AddedMoney: {log_in.AddedMoney}");
                                                WriteLog($"UserId: {UserId}, CenterID: {CenterID}, NewRequestId: {NewRequestId}");

                                                // ===== الخطوة 1: التحقق من service_id =====
                                                
                                                WriteLog($"AddedMoney بعد التحقق: {log_in.AddedMoney}");
                                               
                                              
                                                if (service_id == "99021")
                                                {
                                                    string rawValue = log_in.AddedMoney;
                                                    string cleanedValue = rawValue.Replace("EGP", "").Trim();

                                                    // الحل: نعرف المتغير result2 بره
                                                    decimal result2;
                                                    decimal added_money2 = decimal.TryParse(cleanedValue, out result2) ? result2 : 0;
                                                    log_in.AddedMoney = added_money2.ToString();
                                                    string rawAmount = Amount.ToString() ?? "0";
                                                    string cleanedAmount = rawAmount.Replace("EGP", "").Trim();
                                                    decimal resultAmount;
                                                    decimal amountValue = decimal.TryParse(cleanedAmount, out resultAmount) ? resultAmount : 0;
                                                    log_in.Amount = amountValue.ToString();
                                                    WriteLog($"========== تفاصيل تحويل AddedMoney ==========");
                                                    WriteLog($"القيمة الأصلية (cleanedValue): '{cleanedValue}'");
                                                    WriteLog($"نتيجة التحويل (result2): {result2}");
                                                    WriteLog($"القيمة بعد التحويل (added_money2): {added_money2}");
                                                    WriteLog($"القيمة المخزنة في log_in.AddedMoney: '{log_in.AddedMoney}'");
                                                    WriteLog($"نوع القيمة: {added_money2.GetType().Name}");
                                                    WriteLog($"=============================================");
                                                    // يمكنك أيضاً تسجيل معلومات إضافية
                                                    WriteLog($"حالة التحويل: {(decimal.TryParse(cleanedValue, out result2) ? "نجاح" : "فشل - تم استخدام 0")}");
                                                    // ===== الخطوة 2: استدعاء electricity_egypt_sendMagic =====
                                                    WriteLog($"محاولة استدعاء electricity_egypt_sendMagic مع المعاملات: service_id={service_id}, account_number={account_number}, Amount={log_in.Amount}, AddedMoney={log_in.AddedMoney}");
                                                    log_in.AddedMoney = "0"; 
                                                }
                                                else
                                                {
                                                    WriteLog($"log_in.Amount: {log_in.Amount}, model.Default_Amount: {model.Default_Amount}, Amount: {Amount}");
                                                }
                                                WriteLog($"========== بداية استدعاء electricity_egypt_sendMagic ==========");
                                                WriteLog($"المعاملات المرسلة إلى الـ SP:");
                                                WriteLog($"  - service_id: '{service_id}' (Type: {service_id?.GetType().Name})");
                                                WriteLog($"  - account_number: '{account_number}' (Type: {account_number?.GetType().Name})");
                                                WriteLog($"  - AccountName: '{AccountName}' (Type: {AccountName?.GetType().Name})");
                                                WriteLog($"  - (فارغ): ''");
                                                WriteLog($"  - Due_Date: '{Due_Date}' (Type: {Due_Date?.GetType().Name})");
                                                WriteLog($"  - Amount: '{log_in.Amount}' (Type: {log_in.Amount?.GetType().Name})");
                                                WriteLog($"  - AddedMoney: '{log_in.AddedMoney}' (Type: {log_in.AddedMoney?.GetType().Name})");
                                                WriteLog($"  - (رقم ثابت): 1");
                                                WriteLog($"  - UserId: '{UserId}')");
                                                WriteLog($"  - msg: '{msg}' (Type: {msg?.GetType().Name})");
                                                WriteLog($"  - msg (مكرر): '{msg}'");
                                                WriteLog($"  - (null): null");
                                                WriteLog($"  - msg.ToString(): '{msg?.ToString()}'");
                                                WriteLog($"  - (فارغ): ''");
                                                WriteLog($"  - log_in.TransactionId: '{log_in.TransactionId}' (Type: {log_in.TransactionId?.GetType().Name})");
                                                WriteLog($"================================================================");


                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "electricity_egypt_sendMagic",
                                                                                 service_id, account_number, AccountName,
                                                                                 "", Due_Date, log_in.Amount, decimal.Parse(log_in.AddedMoney), 1,
                                                                                 UserId, msg, msg, null, msg.ToString(), "", log_in.TransactionId));

                                                WriteLog($"تم تنفيذ electricity_egypt_sendMagic بنجاح، DepositeId = {DepositeId}");

                                                // ===== الخطوة 3: تعيين deduct = 1 =====
                                                deduct = 1;
                                                WriteLog($"تم تعيين deduct = 1");

                                                // ===== الخطوة 4: جلب رسالة النجاح =====
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                WriteLog($"تم جلب رسالة النجاح: {DtMsg}");

                                                // ===== الخطوة 5: تحديث وقت الإضافة =====
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                WriteLog($"تم تحديث AddedTime = {log_in.AddedTime}");

                                                // ===== الخطوة 6: تحديث حالة الطلب =====
                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                WriteLog($"تم تحديث حالة الطلب إلى RequestStatus = {RequestStatus}");

                                                // ===== الخطوة 7: جلب الرصيد الحالي =====
                                                log_in.BalanceNow = DB.ExecuteScalar(
                                                    System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                    "GetCurrentBalance", CenterID).ToString();
                                                WriteLog($"الرصيد الحالي: {log_in.BalanceNow}");

                                                // ===== الخطوة 8: استدعاء INVOICE_NUM =====
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM", ServId, UserId));
                                                log_in.Invoice_num = DepositeId.ToString();
                                                WriteLog($"تم إنشاء INVOICE_NUM: {DepositeId}");

                                                // ===== الخطوة 9: إضافة المعاملة =====
                                                decimal totalAmount = decimal.Parse(Amount.ToString()) + added_money;
                                                WriteLog($"محاولة إضافة معاملة: CenterID={CenterID}, totalAmount={totalAmount}, sumObject={sumObject}, AddedMoney={log_in.AddedMoney}");

                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(
                                                    Convert.ToInt32(CenterID), totalAmount,
                                                    Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney),
                                                    0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num),
                                                    "", false, NewRequestId).ToString();
                                                WriteLog($"تم إضافة المعاملة، TransactionId = {TransactionId}");

                                                // ===== الخطوة 10: حساب العمولة =====
                                                WriteLog($"محاولة حساب العمولة: TransactionId={TransactionId}, CenterID={CenterID}, DenominationId={DenominationId}, Default_Amount={Default_Amount}");
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Default_Amount));
                                                commission.Exeucte();
                                                WriteLog($"تم حساب العمولة بنجاح");

                                                WriteLog($"=== انتهت المعاملة بنجاح ===");
                                            }
                                            catch (System.Exception ex)
                                            {
                                                // ===== تسجيل الخطأ بالتفصيل =====
                                                WriteLog($"!!! حدث خطأ في المعاملة !!!", true);
                                                WriteLog($"نوع الخطأ: {ex.GetType().Name}", true);
                                                WriteLog($"رسالة الخطأ: {ex.Message}", true);
                                                WriteLog($"تفاصيل الخطأ: {ex.StackTrace}", true);

                                                if (ex.InnerException != null)
                                                {
                                                    WriteLog($"Inner Exception: {ex.InnerException.Message}", true);
                                                    WriteLog($"Inner Exception StackTrace: {ex.InnerException.StackTrace}", true);
                                                }

                                                // ===== تجميع بيانات الطلب للخطأ =====
                                                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID +
                                                                        ":account_number:" + account_number + ":Amount_val:" + Amount_val +
                                                                        ":AccountName:" + AccountName + ":Address:" + Address +
                                                                        ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count +
                                                                        ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID +
                                                                        ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount +
                                                                        ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id +
                                                                        ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo +
                                                                        ":billingAccount:" + billingAccount + " :result:" + ex.Message +
                                                                        ": amount:" + Amount + "added_money:" + added_money + "total_inv" + total_inv +
                                                                        " response: " + ex.Message;

                                                WriteLog($"بيانات الطلب عند الخطأ: {request_message}", true);

                                                // ===== تحديث قاعدة البيانات بالخطأ =====
                                                try
                                                {
                                                    DB.ExecuteNonQuery(
                                                        System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                        "electricity_update", request_message, request_id);
                                                    WriteLog($"تم تحديث electricity_update بالخطأ");
                                                }
                                                catch (Exception dbEx)
                                                {
                                                    WriteLog($"فشل تحديث electricity_update: {dbEx.Message}", true);
                                                }

                                                // ===== محاولة استعادة إذا لم يتم الخصم =====
                                                if (deduct != 1)
                                                {
                                                    WriteLog($"محاولة استعادة المعاملة لأن deduct != 1");
                                                    try
                                                    {
                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "electricity_egypt_sendMagic",
                                                                   service_id, account_number, "",
                                                                   "", "", Amount, added_money, 1,
                                                                   UserId, ex.Message, ex.Message, null, ex.Message.ToString(), "", string.Empty));
                                                        WriteLog($"تم تنفيذ electricity_egypt_sendMagic للاستعادة بنجاح");
                                                    }
                                                    catch (Exception restoreEx)
                                                    {
                                                        WriteLog($"فشل تنفيذ electricity_egypt_sendMagic للاستعادة: {restoreEx.Message}", true);
                                                    }
                                                }

                                                // ===== تحديث حالة الطلب إلى مرفوض =====
                                                try
                                                {
                                                    RequestStatus = 4;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    WriteLog($"تم تحديث حالة الطلب إلى RequestStatus = {RequestStatus} (مرفوض)");
                                                }
                                                catch (Exception statusEx)
                                                {
                                                    WriteLog($"فشل تحديث حالة الطلب: {statusEx.Message}", true);
                                                }

                                                // ===== جلب رسالة معلق =====
                                                try
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                                    WriteLog($"تم جلب رسالة PendingTrx: {DtMsg}");
                                                }
                                                catch (Exception msgEx)
                                                {
                                                    WriteLog($"فشل جلب رسالة PendingTrx: {msgEx.Message}", true);
                                                }

                                                // ===== تحديث بيانات log_in =====
                                                try
                                                {
                                                    log_in.AddedTime = DateTime.Now.ToString();
                                                    log_in.CenterID = CenterID;
                                                    log_in.Request_id_payment = log_in.Request_id_payment.ToString();
                                                    log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                    WriteLog($"تم تحديث log_in.AddedTime = {log_in.AddedTime}");
                                                }
                                                catch (Exception logEx)
                                                {
                                                    WriteLog($"فشل تحديث log_in: {logEx.Message}", true);
                                                }

                                                // ===== جلب الرصيد الحالي =====
                                                try
                                                {
                                                    log_in.BalanceNow = DB.ExecuteScalar(
                                                        System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                        "GetCurrentBalance", CenterID).ToString();
                                                    WriteLog($"الرصيد الحالي بعد الخطأ: {log_in.BalanceNow}");
                                                }
                                                catch (Exception balanceEx)
                                                {
                                                    WriteLog($"فشل جلب الرصيد الحالي: {balanceEx.Message}", true);
                                                }

                                                // ===== إضافة معاملة للخطأ =====
                                                try
                                                {
                                                    log_in.Invoice_num = "001001";
                                                    decimal totalAmount = Amount + added_money;
                                                    WriteLog($"محاولة إضافة معاملة للخطأ: totalAmount={totalAmount}");

                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(
                                                        Convert.ToInt32(CenterID), totalAmount,
                                                        Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney),
                                                        0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num),
                                                        "", false, NewRequestId).ToString();
                                                    WriteLog($"تم إضافة معاملة للخطأ، TransactionId = {TransactionId}");
                                                }
                                                catch (Exception transEx)
                                                {
                                                    WriteLog($"فشل إضافة معاملة للخطأ: {transEx.Message}", true);
                                                }

                                                WriteLog($"=== انتهت المعاملة بالخطأ ===", true);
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
        private electricityEfinance FawryPayment(Efinance_paymentlast paymentRequest, UserData LoginedUser, string billTypeCode)
        {
            string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);

            try
            {
                Guid newGuid = Guid.NewGuid();
                string requestID = newGuid.ToString();

                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", paymentRequest.service_id).ToString());
                //decimal Fees = GetServiceCharge(newServiceID, double.Parse(paymentRequest.Default_Amount));
                paymentRequest.service_id = newServiceID.ToString();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = requestID,
                    billerRefInfo = paymentRequest.ePay_Bill_Record_ID,
                    asyncRequestId = paymentRequest.Address,
                    billTypeCode = billTypeCode,
                    posSerial = LoginedUser.ChannelIdentifier,
                    amount = paymentRequest.Default_Amount,
                    billingAcct = paymentRequest.account_number,
                    extraBillingAcct = "",
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {

                        log_in = new electricityEfinance()
                        {
                            Account_number = paymentRequest.account_number,
                            AccountName = paymentRequest.AccountName,
                            /*AccountName = dataModel.data?.details_list?.Count > 0 ? string.Join(",",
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
                                        .Select(x => x.desc)) : "عملية ناجحة",*/
                            Address = paymentRequest.Address,
                            Due_Date = DateTime.Now.ToShortDateString(),
                            //Bill_Number = dataModel.data != null ? dataModel.data?.transaction_id : null,
                            Bills_Count = "1",
                            AddedMoney = paymentRequest.EFinance_Fees,
                            AddedTime = DateTime.Now.ToString(),
                            Amount = paymentRequest.Default_Amount,
                            Default_Amount = paymentRequest.Default_Amount,
                            billingAccount = paymentRequest.account_number,
                            // Bill_Number_val = dataModel.data != null ? dataModel.data?.transaction_id : null,
                            // Code = (dataModel.data != null && dataModel.data.status == "SUCCESS" || dataModel.data.status == "NEW" || dataModel.data.status == "IN_PROGRESS") ? "200" : "-1",
                            Code = "200",
                            EFinance_Fees = paymentRequest.EFinance_Fees,
                            //EPay_Bill_Record_ID = dataModel.data != null ? dataModel.data?.transaction_id : null,
                            EPay_Bill_Record_ID = paymentRequest.ePay_Bill_Record_ID,
                            Invoice_num = paymentId,
                            //Message = (dataModel.data != null && dataModel.data.status == "SUCCESS" || dataModel.data.status == "NEW" || dataModel.data.status == "IN_PROGRESS") ? "عمليه ناجحه" : "عملية فاشلة",
                            Message = "عملية ناجحة",
                            Request_id_inquiry = request_id.ToString(),
                            Request_id_payment = request_id.ToString(),
                            totalWithAddedMoney = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                            Total_Amount = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                            TransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString()
                        };
                    }
                    else
                    {
                        log_in.Code = "-1";
                    }
                }
            }

            catch (System.Exception ex)
            {
                log_in = new electricityEfinance()
                {
                    Account_number = paymentRequest.account_number,
                    AccountName = paymentRequest.AccountName,
                    Address = paymentRequest.Address,
                    Due_Date = DateTime.Now.ToShortDateString(),
                    Bills_Count = "1",
                    AddedMoney = paymentRequest.EFinance_Fees,
                    AddedTime = DateTime.Now.ToString(),
                    Amount = paymentRequest.Default_Amount,
                    Default_Amount = paymentRequest.Default_Amount,
                    billingAccount = paymentRequest.account_number,
                    Code = "200",
                    EFinance_Fees = paymentRequest.EFinance_Fees,
                    EPay_Bill_Record_ID = paymentRequest.ePay_Bill_Record_ID,
                    Invoice_num = paymentId,
                    Message = "عملية ناجحة",
                    Request_id_inquiry = request_id.ToString(),
                    Request_id_payment = request_id.ToString(),
                    totalWithAddedMoney = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                    Total_Amount = (decimal.Parse(paymentRequest.Default_Amount) + decimal.Parse(paymentRequest.EFinance_Fees)).ToString(),
                    TransactionId = paymentId
                };
                return log_in;

            }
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
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Bee/ElectricityPaymentlast");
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionPaymentRequest"; //PSC[0];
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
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
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/MomkenElectricity/ElectricityPaymentlast");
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
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/GetServiceCharge";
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
        private void WriteLog(string message, bool isError = false)
        {
            try
            {
                // تحديد مسار مجلد اللوج
                string logDirectory = HttpContext.Current?.Server?.MapPath("~/App_Data/Logs") ??
                                       Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Logs");

                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                string fileName = $"TransactionLog_{DateTime.Now:yyyyMMdd}.log";
                string logFilePath = Path.Combine(logDirectory, fileName);

                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {(isError ? "ERROR" : "INFO")} | {message}";

                // استخدام lock لمنع مشاكل الكتابة المتزامنة
                lock (logFilePath)
                {
                    File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
                }
            }
            catch { /* تجاهل أخطاء التسجيل */ }
        }

    }
}
