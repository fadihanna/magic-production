using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using MomknServices.DBLayer;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class EDenoationsPaymentController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 148, UserId = 0;

        electricityEfinance log_in = new electricityEfinance();
        IAccountsApi api;
        public EDenoationsPaymentController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }



        public int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                         serv_id).ToString());

            return req_id;
        }





        private MessageInfo checkEligibility_valid(string request_id_inquiry, string account_number, int service_id, int userid, string Bill_Number, string ePay_Bill_Record_ID, string billRecId, string paymentRefInfo, string billingAccount)
        {



            MessageInfo cls = new MessageInfo();
            string feesAmounts_ = "";
            string paymentAmounts_ = "";
            string amount_ = "";

            var result = "";
            int request_id = get_request_id(account_number, service_id, userid);

            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));


                feesAmounts_ = myDataSet.Tables[0].Rows[0]["feesAmounts"].ToString();
                paymentAmounts_ = myDataSet.Tables[0].Rows[0]["paymentAmounts"].ToString();
                amount_ = myDataSet.Tables[0].Rows[0]["amount"].ToString();
                cls.Amount = amount_.ToString();


                var baseAddress = "http://localhost:7001/DonationsEfinance/rest/donationsService/paymentBills";

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes("momknEfinanceDonationsAdmin:momknEfinanceDonationsAdminPass")));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 1200000;

                List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(feesAmounts_.ToString());
                List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_.ToString());

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {








                    string json_new = new JavaScriptSerializer().Serialize(new
                    {

                        transactionId = request_id,
                        billerId = service_id,
                        billNumber = Bill_Number,
                        billRecId = ePay_Bill_Record_ID,
                        billingAcccount = billingAccount,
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

                    if (statusCode.ToString() == "OK")
                    {
                        cls.StateCode = 200;
                        cls.MessageDetails = result;
                        cls.StateMessage = "sucsseed";




                    }
                    else
                    {
                        cls.StateCode = -1;
                        cls.MessageDetails = result;
                        cls.StateMessage = result;



                    }







                }




            }
            catch (System.Exception ex)
            {

                cls.StateCode = -1;
                cls.MessageDetails = ex.Message;
            }

            return cls;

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



        [HttpPost]
        [Tokenization]

        public electricityEfinance EDenoationsPayment([FromBody] Efinance_payment model)
        {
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



            decimal added_money = 0;

            Single Amount = 0;
            int DepositeId = 0;

            int request_id = 0;
            int user_id = 0;
            MessageInfo cls = new MessageInfo();

            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Default_Amount.ToString())).ToString();
                DB_Fee.GetFees(ServId, decimal.Parse(Default_Amount), int.Parse(LoginedUser.AccountID), out added_money);


                log_in.UserId = UserId.ToString();
                log_in.CenterID = CenterID;




                Single total_inv;
                Amount = Single.Parse(Amount_val.ToString());
                total_inv = Amount + Single.Parse(added_money.ToString());

                request_id = get_request_id(account_number, int.Parse(service_id), user_id);

                Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                if (Amount < 10)
                {
                    log_in.Message = " لايسمح بقيمة زيرو واقل قيمة للسداد لكل فواتيرالتبرغات بأقل من  10 جنيها !";
                    log_in.Code = "-201";
                    log_in.Account_number = account_number;
                    log_in.Request_id_payment = request_id.ToString();
                }

                else
                {
                    if (total_inv <= cBalance)
                    {
                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                      140, account_number));

                        //hold api

                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), request_id, 1, new Models.SwaggerModels.HoldBalanceModel(amount: total_inv));


                        if (DepositeId == 0)
                        {
                            cls = checkEligibility_valid(request_id_inquiry, account_number, int.Parse(service_id), user_id, Bill_Number_val, ePay_Bill_Record_ID, ePay_Bill_Record_ID, paymentRefInfo, billingAccount);

                            if (cls.StateCode == 200)
                            {
                                Amount = Single.Parse(cls.Amount);

                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceDenoations_egypt_send",
                                                                 service_id, account_number, "",
                                                                 "", Due_Date, Amount, added_money, 1,
                                                                 user_id, cls.MessageDetails, cls.MessageDetails, null, request_id.ToString()));

                                //confirm api

                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), request_id, new List<int?> { 0 }));


                                string msg = "";




                                log_in.Account_number = account_number.ToString();

                                log_in.Due_Date = Due_Date;
                                log_in.Bill_Number_val = Bill_Number_val;
                                log_in.Bills_Count = Bills_Count;
                                log_in.Default_Amount = Default_Amount;
                                log_in.EFinance_Fees = EFinance_Fees;
                                log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                log_in.billingAccount = billingAccount;

                                log_in.Amount = Amount.ToString();
                                log_in.AddedMoney = added_money.ToString();
                                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();


                                log_in.Code = "200";
                                log_in.Message = "تم السداد بنجاح";
                                log_in.AddedTime = DateTime.Now.ToString();
                                log_in.CenterID = CenterID;
                                log_in.Request_id_payment = request_id.ToString();
                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                      ServId, UserId));

                                log_in.Invoice_num = DepositeId.ToString();
                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                int result = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay",
                                                             msg, 148));
                            }
                            else
                            {
                                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":account_number:" + account_number + ":Amount_val:" + Amount_val + ":AccountName:" + AccountName + ":Address:" + Address + ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount + ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id + ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo + ":billingAccount:" + billingAccount;

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, int.Parse(request_id_inquiry));
                                //refund api

                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), request_id));


                                log_in.Message = "هناك مشكلة في السداد";
                                log_in.Code = "-206";
                                log_in.Account_number = account_number;
                            }



                        }
                        else
                        {
                            log_in.Message = "هناك فاتورة مسددة لهذا الرقم من فتره خمسة دقائق";
                            log_in.Code = "-206";
                            log_in.Account_number = account_number;

                        }




                    }
                    else
                    {
                        log_in.Message = "رصيدك لايسمح بالسداد  !";
                        log_in.Code = "-202";
                        log_in.Account_number = account_number;

                    }
                }
                //    }
                ////}
                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    log_in.Account_number = account_number;
                //}


            }
            catch (WebException e)
            {

                using (WebResponse response = e.Response)
                {
                    HttpWebResponse httpResponse = (HttpWebResponse)response;


                    log_in.Message = setmessage(httpResponse.StatusCode.ToString());

                }

                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":account_number:" + account_number + ":Amount_val:" + Amount_val + ":AccountName:" + AccountName + ":Address:" + Address + ":Due_Date:" + Due_Date + ":Bills_Count:" + Bills_Count + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":Default_Amount" + Default_Amount + ":EFinance_Fees:" + EFinance_Fees + ":service_id:" + service_id + ":request_id_inquiry:" + request_id_inquiry + ":paymentRefInfo:" + paymentRefInfo + ":billingAccount:" + billingAccount;


                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, int.Parse(request_id_inquiry));





                log_in.Code = "-1";


            }

            return log_in;

        }











    }
}
