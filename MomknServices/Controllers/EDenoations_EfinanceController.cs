using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using System.Reflection;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class EDenoations_EfinanceController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 148, UserId;

        electricityEfinance log_in = new electricityEfinance();


        private string return_user_tony()
        {
            string user;
            user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select User_Name from tony_account where ID=7").ToString();
            return user;
        }

        private string return_password_tony()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Password from tony_account where ID=7").ToString();
            return password;
        }


        private string return_ip_tony()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select ip from tony_account where ID=7").ToString();
            return password;
        }

        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                         serv_id).ToString());

            return req_id;
        }



        private string send_invoice(int request_id, string account_number, string Amount, string ePay_Bill_Record_ID, string Bill_Number_val, string Default_Amount, string EFinance_Fees)
        {

            string ePay_Bill_Record_ID_ = "ePay Bill Record ID";
            string Bill_Number_ = "Bill Number";
            string Default_Amount_ = "Default Amount";
            string EFinance_Fees_ = "EFinance Fees";



            int service_id = 36625;


            string responseString = "";
            var json_ = "{ \"account_number\": \"" + account_number + "\",\"amount\": \"" + Amount + "\",\"service_Id\": \"" + service_id + "\",\"request_Id\": \"" + request_id + "\",\"user_Name\": \"" + return_user_tony().ToString() + "\",\"password\": \"" + return_password_tony().ToString() + "\", \"data\": [" + "{ \"key\": \"" + ePay_Bill_Record_ID_ + "\", \"value\": \"" + ePay_Bill_Record_ID + "\" },{ \"key\": \"" + Bill_Number_ + "\", \"value\": \"" + Bill_Number_val + "\" },{ \"key\": \"" + Default_Amount_ + "\", \"value\": \"" + Default_Amount + "\" },{ \"key\": \"" + EFinance_Fees_ + "\", \"value\": \"" + EFinance_Fees + "\" }" + "]" + "}";



            try
            {

                using (var client = new WebClient())
                {




                    string url = "http://" + return_ip_tony().ToString().Trim() + "/Electricity/bill";

                    client.Headers.Add(HttpRequestHeader.ContentType, "application/json");


                    var response = client.UploadString(new Uri(url), "POST", json_);

                    responseString = response.ToString();






                }



            }
            catch (System.Exception ex)
            {
                responseString = ex.Message;
            }
            return responseString;
        }

        private static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }


        [HttpGet]
        [Tokenization]


        public electricityEfinance EDenoations_Efinance(string account_number, string service_id, string amount, string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {
                var result = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    log_in.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";

                    log_in.Code = "-203";
                    log_in.Account_number = account_number;

                }
                else
                {


                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                    decimal added_money = 0;
                    DB_Fee.GetFees(ServId, decimal.Parse(amount), int.Parse(LoginedUser.AccountID), out added_money);


                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{



                    int request_id = get_request_id(account_number, int.Parse(service_id), UserId);

                    var baseAddress = "http://localhost:7001/DonationsEfinance/rest/donationsService/inquireBills";

                    var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                    http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes("momknEfinanceDonationsAdmin:momknEfinanceDonationsAdminPass")));
                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = 1200000;

                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {
                        string json = new JavaScriptSerializer().Serialize(new
                        {

                            billingAcccount = account_number.ToString(),
                            transactionId = request_id.ToString(),
                            billerId = service_id.ToString(),
                            amount = amount.ToString()

                        });

                        streamWriter.Write(json);
                    }

                    HttpStatusCode statusCode;


                    var httpResponse = (HttpWebResponse)http.GetResponse();
                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                        if (statusCode.ToString() == "OK")
                        {
                            JObject o = JObject.Parse(result);
                            List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());
                            List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());



                            DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                            object sumObject;
                            object sumObject_cnt;
                            sumObject = myObjectDT.Compute("Sum(amount)", "");
                            sumObject_cnt = myObjectDT.Compute("Count(amount)", "");
                            log_in.Amount = sumObject.ToString();
                            decimal efinance_amount = 0;

                            //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(sumObject.ToString())).ToString();
                            DB_Fee.GetFees(ServId, decimal.Parse(log_in.Amount), int.Parse(LoginedUser.AccountID), out added_money);


                            foreach (var item in feesAmounts)
                            {
                                efinance_amount = decimal.Parse(item.amount);
                                log_in.AddedMoney = (decimal.Parse(added_money.ToString()) + efinance_amount).ToString();
                            }




                            log_in.Total_Amount = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();

                            log_in.UserId = UserId.ToString();
                            log_in.CenterID = LoginedUser.AccountID;

                            log_in.Code = "200";
                            log_in.Message = "Success";
                            log_in.Account_number = account_number;
                            log_in.billingAccount = o["billingAccount"].ToString();
                            log_in.Request_id_inquiry = request_id.ToString();
                            log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();
                            log_in.AddedTime = DateTime.Now.ToString();
                            log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                            log_in.Bill_Number_val = o["billNumber"].ToString();
                            log_in.Due_Date = "";

                            log_in.Bills_Count = sumObject_cnt.ToString();
                            log_in.Bill_Number = o["billNumber"].ToString();
                            log_in.Default_Amount = sumObject.ToString();
                            log_in.EFinance_Fees = efinance_amount.ToString();
                            log_in.Ref_Info = o["paymentRefInfo"].ToString();



                            log_in.Invoices = paymentAmounts.ToList();

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + log_in.Code + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "' where Id='" + request_id + "'");
                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                            foreach (paymentAmounts obj in paymentAmounts)
                            {

                                obj.shortDescAR = obj.shortDescAR.Replace("المبلغ المستحق عن ", string.Empty);


                            }


                            log_in.Invoices = paymentAmounts.ToList();










                        }
                        else
                        {
                            log_in.Message = "غير مسموح بالسداد لهذا الرقم بسبب !" + " : " + result;
                            log_in.Code = "-203";
                            log_in.Account_number = account_number;




                        }





                    }

                    //}

                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-203";
                    //    log_in.Account_number = account_number;
                    //}

                }




            }
            catch (WebException e)
            {
                using (WebResponse response = e.Response)
                {
                    HttpWebResponse httpResponse = (HttpWebResponse)response;


                    log_in.Message = setmessage(httpResponse.StatusCode.ToString());

                }



                log_in.Code = "-203";
                log_in.Account_number = account_number;

            }

            return log_in;

        }






        //[HttpGet]
        //[HttpPost]

        //public electricityEfinance Electricity_Efinance(String UserName, string Password, string CenterID, string account_number, string Amount_val, string AccountName, string Address, string Due_Date, string Bills_Count, string ePay_Bill_Record_ID, string Bill_Number_val, string Default_Amount, string EFinance_Fees, string service_id, string request_id_inquiry, string paymentRefInfo, string billingAccount)
        //{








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


                var baseAddress = "http://localhost:7001/Electricity/rest/electricityService/paymentBills";

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes("momknEfinanceElectricityAdmin:momknEfinanceElectricityAdminPass")));

                http.ContentType = "application/json";
                http.Method = "POST";



                List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(feesAmounts_.ToString());
                List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_.ToString());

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
                return_message = "موفر الخدمة لديه الكثير من الطلبات جرب لاحقا" + " : " + message;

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

    }
}
