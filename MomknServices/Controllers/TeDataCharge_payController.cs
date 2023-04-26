using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Text;
using System.Drawing;
using System.IO;
using System.Data;
using System.Threading.Tasks;
using System.Collections.Specialized;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class TeDataCharge_payController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        int ServId = 143;
        string customer_name = "";
        //
        // GET: /UserManagment/

        //public ActionResult Index()
        //{
        //    return View();
        //}
        //public static string ConnectionString
        //{
        //    get
        //    {
        //        return System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        //    }
        //}
        //public string UserManagment(string name, int ID = 1)
        //{
        //    return HttpUtility.HtmlEncode("Hello " + name + ", ID: " + ID);
        //}

        private string return_user()
        {
            string user;
            user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select User_Name from Masary_account where ID=1").ToString();
            return user;
        }

        private string return_password()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Password from Masary_account where ID=1").ToString();
            return password;
        }


        private string return_user_tony()
        {
            string user;
            user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select User_Name from tony_account where ID=1").ToString();
            return user;
        }

        private string return_password_tony()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Password from tony_account where ID=1").ToString();
            return password;
        }


        private string return_ip_tony()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select ip from tony_account where ID=1").ToString();
            return password;
        }

        private string return_ip()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select ip from tony_account where ID=1").ToString();
            return password;
        }

        private string send_invoice(string Tele_number, string Tele_code, string InvoiceTotal)
        {
            string msg = "";

            try
            {

                using (var client = new WebClient())
                {

                    var values = new NameValueCollection();


                    //var response = client.UploadValues("http://197.44.51.2:9080/TEData/bill?request_id=10001&phone=" + Tele_number + "&telephone_code=" + Tele_code + "&amount=" + InvoiceTotal, values);

                    var response = client.UploadValues("http://" + return_ip_tony().ToString().Trim() + "/TEData/bill?request_id=10001&phone=" + Tele_number + "&telephone_code=" + Tele_code + "&user_name=" + return_user_tony().ToString().Trim() + "&password=" + return_password_tony().ToString().Trim() + "&amount=" + InvoiceTotal.ToString(), values);


                    var responseString = Encoding.Default.GetString(response);


                    JObject o = JObject.Parse(responseString);

                    msg = o["Code"] + ":" + o["Message"].ToString();



                }





            }
            catch (System.Exception)
            {

            }
            return msg;
        }



        [HttpGet]

        public TeData TeDataCharge_pay(String UserName, string Password, string CenterID, string Tele_code, string Tele_number, string amount_val, int type = 1)
        {
            string js_file = "";

            TeData log_in = new TeData();


            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;
            var D = DB_Denomination.GetDenominationsDetails(ServId);
            DB_Fee.GetFees(D.ID, decimal.Parse(amount_val), int.Parse(CenterID), out added_money);

            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    log_in.message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                    log_in.returnMessage = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                    log_in.returnCode = "-203";
                    log_in.phoneNumber = Tele_code + "" + Tele_number;

                }
                else
                {

                    SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                    bool Valid = DR.Read();
                    if (Valid)
                    {

                        UserId = int.Parse(DR["Id"].ToString());

                        if (type == 1)
                        {


                            var client = new WebClientEx();

                            client.Timeout = 600000;
                            client.Encoding = Encoding.UTF8;


                            var url = "http://" + return_ip().ToString().Trim() + "/TEData/service/topup?request_id=1&telephone_code=" + Tele_code + "&phone=" + Tele_number + "&amount=" + amount_val + "&user_name=tony&password=1234";

                            var content = client.DownloadString(url);
                            js_file = content.ToString();


                            JObject o = JObject.Parse(js_file);

                            if (o["Code"].ToString() != "200")
                            {
                                log_in.returnCode = "-1";
                                log_in.returnMessage = "فشل الاستعلام في الوقت الحالي جرب لاحقا";
                                log_in.message = "فشل الاستعلام في الوقت الحالي جرب لاحقا";
                            }
                            else
                            {
                                log_in.invoice_num = "";



                                log_in.returnCode = "200";
                                log_in.returnMessage = "تم الأستعلام بنجاح";
                                log_in.message = "تم الأستعلام بنجاح";
                                log_in.phoneNumber = Tele_code + Tele_number;
                                log_in.Tele_code = Tele_code;
                                log_in.Tele_number = Tele_number;
                                log_in.addedmoney = added_money.ToString();
                                log_in.AddedTime = DateTime.Now.ToString();
                                log_in.invoiceTotal = o["Total_Amount"].ToString();


                                try
                                {
                                    if (!string.IsNullOrEmpty(o["Customer_Name"].ToString()))
                                    {
                                        log_in.accountName = o["Customer_Name"].ToString();
                                    }
                                    else
                                    {
                                        // cust_row.Visible = false;
                                    }
                                }
                                catch (System.Exception ex2)
                                {
                                    //cust_row.Visible = false;
                                }


                                // log_in.accountName = customer_name;




                            }
                        }
                        else
                        {
                            log_in.returnCode = "-7";
                            log_in.returnMessage = "انت لاتستخدم الاستعلام لبحث شحن طلقة";
                            log_in.message = "انت لاتستخدم الاستعلام لبحث شحن طلقة";
                        }
                    }
                    else
                    {
                        log_in.returnCode = "-6";
                        log_in.returnMessage = "بيانات خاطئة جرب ببيانات مستخدم حقيقة";
                        log_in.message = "بيانات خاطئة جرب ببيانات مستخدم حقيقة";
                    }
                }
            }
            catch (System.Exception ex)
            {
                log_in.returnCode = "-5";
                log_in.returnMessage = "فشل الاستعلام في الوقت الحالي جرب لاحقا";
                log_in.message = "فشل الاستعلام في الوقت الحالي جرب لاحقا";
            }







            return log_in;

        }


        [HttpGet]

        public TeData TeDataCharge_pay(String UserName, string Password, string CenterID, string Tele_code, string Tele_number, string amount_val, string cust_name, int type = 2)
        {
            //string js_file = "";

            TeData log_in = new TeData();
            Single Amount = 0;
            int DepositeId = 0;
            int code_reg = 0;
            string response = "";
            int request_id;
            string msg = "";
            string message_title = "";
            string Message_code = "";

            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;
            var D = DB_Denomination.GetDenominationsDetails(ServId);
            DB_Fee.GetFees(D.ID, decimal.Parse(amount_val), int.Parse(CenterID), out added_money);

            try
            {
                SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                bool Valid = DR.Read();
                if (Valid)
                {
                    UserId = int.Parse(DR["Id"].ToString());



                    Single cBalance = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString());


                    Amount = Single.Parse(amount_val);


                    string Total = "";
                    Total = Amount.ToString();
                    log_in.invoiceTotal = Amount.ToString();
                    log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                    if (type == 2)
                    {

                        if (Amount <= 0)
                        {
                            log_in.message = "لاتجوز القيمة السداد ب 0 !";
                            log_in.returnMessage = "لاتجوز القيمة السداد ب 0!";
                            log_in.returnCode = "-1";
                        }

                        if (Amount > cBalance)
                        {
                            log_in.message = "رصيدك لايسمح بالسداد !";
                            log_in.returnMessage = "رصيدك لايسمح بالسداد";
                            log_in.returnCode = "-1";

                        }

                        else
                        {
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_invoice",
                                                      ServId, Tele_code + Tele_number));

                            if (DepositeId == 0)
                            {
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_proc_log",
                                                                        "TEDATA_charge", Tele_code + Tele_number, Amount, response, code_reg,
                                                                       UserId));


                                request_id = DepositeId;


                                var client = new WebClient();


                                var values = new NameValueCollection();



                                var response_actions = client.UploadValues("http://" + return_ip().ToString().Trim() + "/TEData/service/topup?request_id=" + DepositeId.ToString() + "&phone=" + Tele_number + "&telephone_code=" + Tele_code + "&user_name=tony&password=1234" + "&amount=" + amount_val, values);


                                //var response_actions = client.UploadValues("http://" + return_ip().ToString().Trim() + "/TEData/service/bill?request_id=10001&phone=" + Tele_number.Text + "&telephone_code=" + Tele_code.Text + "&user_name=" + return_user().ToString().Trim() + "&password=" + return_password().ToString().Trim() + "&amount=" + InvoiceTotal.Text.ToString(), values);
                                //http://localhost:7001/TEData/service/bill?request_id=1&phone =3402133 &telephone_code=055&amount=120&user_name=tony&password=1234

                                var responseString = Encoding.Default.GetString(response_actions);

                                message_title = responseString.ToString();

                                JObject o = JObject.Parse(responseString);

                                Message_code = o["Code"].ToString();

                                msg = message_title;

                                string ReceiptNumber = "0";

                                try
                                {

                                    if (!string.IsNullOrEmpty(o["ReceiptNumber"].ToString()))
                                    {
                                        ReceiptNumber = o["ReceiptNumber"].ToString();
                                    }

                                }
                                catch (System.Exception exp)
                                {
                                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log set charge_status='" + exp.Message + "' where Id='" + request_id + "'"));
                                }


                                if (Message_code == "200")
                                {
                                    //DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_send3",
                                    //                                Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                    //                                 decimal.Parse(added_money)
                                    //                                 , 1,
                                    //                                 UserId, customer_name, msg, ReceiptNumber, Message_code, message_title));

                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_charge",
                                                               Tele_code, Tele_number, decimal.Parse(Amount.ToString()),
                                                                added_money
                                                                , 1,
                                                                UserId, msg, ReceiptNumber, request_id));

                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Etisalat_pay",
                                                                     msg, 143));


                                    log_in.invoice_num = DepositeId.ToString();



                                    log_in.returnCode = "200";
                                    log_in.returnMessage = "تم السداد بنجاح";
                                    log_in.message = "تم السداد بنجاح";


                                    log_in.accountName = customer_name;
                                    log_in.phoneNumber = Tele_code + Tele_number;
                                    log_in.Tele_code = Tele_code;
                                    log_in.Tele_number = Tele_number;
                                    log_in.addedmoney = added_money.ToString();
                                    log_in.AddedTime = DateTime.Now.ToString();
                                    log_in.brn = ReceiptNumber;

                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Etisalat_pay",
                                                                msg, 2));



                                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log set charge_status='" + message_title + "' where Id='" + request_id + "'"));

                                    // DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log set charge_status='" + message_title + "' where Id='" + request_id + "'"));
                                }

                                else
                                {
                                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log set charge_status='" + message_title + "' where Id='" + request_id + "'"));

                                    log_in.message = " هناك مشكلة في السداد الأن !";
                                    log_in.returnMessage = "  هناك مشكلة في السداد الأن !";
                                    log_in.returnCode = "-1";

                                }

                                //DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Tedata_egypt_send2",
                                //                                        "", Tele_code + Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                //                                        decimal.Parse(added_money)
                                //                                        , 1,
                                //                                        UserId, "", ""));




                                //  string js_file = "";

                                //  msg = send_invoice(Tele_number, Tele_code, Amount.ToString());
                                // string statusCode;


                                // js_file = msg;

                                //  statusCode = "200";



                                //string acc = "";




                                //DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Etisalat_pay",
                                //                  msg, 2));
















                            }
                            else
                            {
                                log_in.message = " الرقم مسدد منذ خمس دقائق !";
                                log_in.returnMessage = " الرقم مسدد منذ خمس دقائق !";
                                log_in.returnCode = "-1";

                            }
                        }
                    }
                }
                else
                {
                    log_in.message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    log_in.returnMessage = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    log_in.returnCode = "-1";

                }

            }
            catch (System.Exception ex)
            {
                log_in.message = "لايسمج بالسداد";
                log_in.returnMessage = "لايسمج بالسداد";
                log_in.returnCode = "-1";



            }





            return log_in;

        }


        private string get_time_stamp()
        {

            // var url = "https://e-masary.net/topup/service?action=gettime&id=34164&password=qwaszx2587";
            //  string createdURL = "https://e-masary.net/topup/service?action=gettime&id=116618&password=WRUF6MB1";
            string createdURL = "https://e-masary.net/topup/service?action=gettime&id=" + return_user().ToString().Trim() + "&password=" + return_password().ToString().Trim();

            string responseString = "";

            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                myReq.Timeout = 60000;
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();


                // MessageBox.SetMessage(responseString);

                return responseString;

            }
            catch (Exception ex)
            {


                //  responseString = "الخدمة معطلة نرجو التجربة في وقت لاحق" + ex.Message;
                //  MessageBox.SetMessage(responseString);

            }
            return responseString;

        }

        private string get_netwrok_response(string Tele_number)
        {

            string time_stamp_details = get_time_stamp().ToString().Trim();

            string createdURL = "https://e-masary.net/topup/service" + "?action=billinquiry" + "&id=" + return_user().ToString().Trim() + "&password=" + return_password().ToString().Trim() + "&msisdn=" + Tele_number + "&btc=117";

            string responseString = createdURL;

            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                myReq.Timeout = 60000;
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();


                string statusCode = "";
                string Total = "";

                string js_file = "";
                js_file = responseString;

                string[] words = js_file.Split(' ');
                statusCode = words[2].ToString();
                Total = words[23].ToString();

                responseString = words[17].ToString();
                return responseString;

            }
            catch (Exception ex)
            {


                //responseString = "الخدمة معطلة نرجو التجربة في وقت لاحق" + ex.Message;
                // MessageBox.SetMessage(ex.Message);

            }
            return responseString;
        }


        private string get_amount(string Tele_code, string Tele_number)
        {
            string amount = "";

            var client = new WebClient();
            client.Encoding = Encoding.UTF8;
            string js_file = "";

            var url = "http://" + return_ip().ToString().Trim() + "/TEData/service/bill?request_id=1&telephone_code=" + Tele_code + "&phone=" + Tele_number.ToString() + "&user_name=tony&password=1234";

            var content = client.DownloadString(url);
            js_file = content.ToString();


            JObject o = JObject.Parse(js_file);

            amount = o["Total_Amount"].ToString();
            customer_name = o["Customer_Name"].ToString();
            return amount;



        }

        private string send_netwrok_response(string brn, string InvoiceTotal, string Tele_number)
        {

            string time_stamp_details = get_time_stamp().ToString().Trim();

            string createdURL = "https://e-masary.net/topup/service" + "?action=billpayment" + "&id=" + return_user().ToString().Trim() + "&password=" + return_password().ToString().Trim() + "&btc=117&brn=" + brn + "&amount=" + InvoiceTotal + "&nmobile=" + Tele_number + "&timestamp=" + time_stamp_details;

            string responseString = createdURL;

            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                myReq.Timeout = 60000;
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();


                return responseString;

            }
            catch (Exception ex)
            {


                //responseString = "الخدمة معطلة نرجو التجربة في وقت لاحق" + ex.Message;
                // MessageBox.SetMessage(ex.Message);

            }
            return responseString;
        }
    }
}
