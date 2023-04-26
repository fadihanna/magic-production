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
using System.Collections.Specialized;



namespace MomknServices.Controllers
{
    public class Evoucher_2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;

        Evoucher echarge_log = new Evoucher();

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

        private string get_time_stamp()
        {

            // var url = "https://e-masary.net/topup/service?action=gettime&id=34164&password=qwaszx2587";
            string createdURL = "https://e-masary.net/topup/service?action=gettime&id="+return_user().ToString().Trim()+"&password="+return_password().ToString().Trim();

            string responseString = "";

            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                myReq.Timeout = 300000;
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




        private string get_string(string network)
        {
            string action = "";
            if (network == "3")
            {
                action = "voucheretisalat";
            }
            if (network == "1")
            {
                action = "vouchermobinil";
            }
            if (network == "2")
            {
                action = "vouchervodafone";
            }


            return action.ToString();
        }



        private string get_netwrok_response(string provider_company, string value)
        {

            string time_stamp_details = get_time_stamp().ToString().Trim();

           // string createdURL = "https://e-masary.net/topup/service" + "?action=" + get_string(provider_company) + "&id=116618" + "&password=qwaszx2587" + "&msisdn=" + mobile_number+ "&amount=" + value + "&Sendertrx=1234567895656" + "&timestamp=" + time_stamp_details;


            string createdURL = "https://e-masary.net/topup/service" + "?action=" + get_string(provider_company) + "&id="+return_user().ToString().Trim() + "&password="+return_password().ToString().Trim() + "&msisdn=&amount=" + value + "&Sendertrx=1234567895656" + "&timestamp=" + time_stamp_details;

            string responseString = "";

            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                myReq.Timeout = 300000;
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();


                return responseString;

            }
            catch (Exception ex)
            {

                responseString = "هناك مشكلة عند موفر الخدمة ,timed out,-1,error:";
                //responseString = "الخدمة معطلة نرجو التجربة في وقت لاحق" + ex.Message;
                // MessageBox.SetMessage(ex.Message);

            }
            return responseString;
        }

        private bool Validatenumber(string provider_company, string mobile_number)
        {


            bool Valid = false;


            if (provider_company == "1" && mobile_number.Length == 11 && mobile_number.StartsWith("012"))
            {

                Valid = true;

            }

            if (provider_company == "3" && mobile_number.Length == 11 && mobile_number.StartsWith("011"))
            {

                Valid = true;

            }
            //&& Valid_val_vodafone()

            if (provider_company.ToString() == "2" && mobile_number.Length == 11 && mobile_number.StartsWith("010"))
            {

                Valid = true;

            }

            return Valid;
        }

        private int get_code(string message)
        {
            int x = 1;
          
            if (message.Contains("-1") || message.Contains("-2") || message.Contains("-4") || message.Contains("-5") || message.Contains("-6") || message.Contains("-90")
                 || message.Contains("-3")
                || message.Contains("-10") || message.Contains("-100") || message.Contains("-0201") || message.Contains("-16") || message.Contains("-15")
                || message.Contains("-500") || message.Contains("-503") || message.Contains("-504") || message.Contains("-505") || message.Contains("-506") || message.Contains("-502")
                || message.Contains("-501") || message.Contains("-20001") || message.Contains("-20005") || message.Contains("-20006") || message.Contains("-20002") || message.Contains("-20003")
                || message.Contains("-20011") || message.Contains("-20022") || message.Contains("-20053") || string.IsNullOrEmpty(message) || message.Contains("timed") || message.Contains("closed") || message.Contains("aborted") || message.Contains("Unable") || message.Contains("Internal Server") || message.Contains("Error") || message.Contains("remote name") ||message.Contains("(404)")|| message.Contains("error:") || message.Contains("timed out"))

            //|| message.Contains("Unable")
            {
                x = 2;
            }

            return x;
        }

        private string get_network_name(string message)
        {
            string msg = "";

            if (message=="1")
            {
                msg = "موبينيل";
            }

            if (message == "2")
            {
                msg = "فودافون";
            }

            if (message == "3")
            {
                msg = "إتصالات";
            }

            return msg;
        }


        private string get_voucher(string message,string voucher)
        {
            string msg = "";

            if (message == "1")
            {
               // msg = "موبينيل";
                msg = "#102*" + voucher + "#";
            }

            if (message == "2")
            {
               // msg = "فودافون";
                msg = "*858*" + voucher + "#";

            }

            if (message == "3")
            {
               // msg = "إتصالات";
                msg = "*556*" + voucher + "#";
            }

            return msg;
        }


        private string return_price_id(string prov_id,string amount_val)
        {
            string serv_id = "";
            serv_id = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Price from Masary_Sev where Provider='" + prov_id + "' and  Value='" + float.Parse(amount_val) + "'").ToString();
            return serv_id;

        }


        [HttpGet] 
        public Evoucher Evoucher_2(String UserName, string Password, string CenterID,  string value, string network_id, int cent_id = 0)
        {
            string result="";
            string ID_ = "";
            string network_name = network_id;
            int valid_service_masary = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_voucher", get_network_name(network_id), 2));

            try
            {
                if (valid_service_masary == 1)
                {



                    int code_reg = 0;
                    string message = "انتبه ... احتمال وجود خطأ في اختيار الشبكة او في قيمة الشحن او لايمكن استخدام خدمة الشحن لنفس الرقم خلال 5 دقائق ";


                    SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                    bool Valid = DR.Read();
                    if (Valid)
                    {
                        UserId = int.Parse(DR["Id"].ToString());

                        Single Amount;
                        int DepositeId;

                        Single cBalance = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString());
                        Single amt_val = Single.Parse(return_price_id(get_network_name(network_id), value));
                        // bool valid2 = Validatenumber(network_id, mobile_no);

                        //if (valid2)
                        //{

                        Amount = float.Parse(value.ToString());
                        if (Amount <= 0)
                        {
                            echarge_log.Message = "قيمة غير مسموح لها طباعة الكروت" + " From Momkn 1 " + " " + "[رسالة رقم 1]";
                            echarge_log.Code = "-1";
                            echarge_log.Voucher_num = "-1";
                            echarge_log.Serial = "-1";
                            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();


                        }
                        else
                        {
                            if (amt_val <= cBalance)
                            {
                                string response = get_netwrok_response(network_id, value.ToString());
                                code_reg = int.Parse(get_code(response).ToString());
                                if (code_reg == 2)
                                {


                                    //echarge_log.Message = "فشلت العملية هناك مشكلة في طباعه الكارت بهذه القيمة الان" + " From Momkn 1 ";
                                    //echarge_log.Code = "-1";
                                    //echarge_log.Voucher_num = "-1";
                                    //echarge_log.Serial = "-1";

                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log",
                                                                       get_network_name(network_id), "", 0, response + " " + " From Momkn 1 " + " : value of" + Amount.ToString(), code_reg,
                                                                       UserId));

                                    ID_ = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select TOP 1 Bee_Serv_ID from Masary_Sev where Provider='" + get_network_name(network_id) + "' and Value='" + value + "'").ToString();

                                    //  if (string.IsNullOrEmpty(ID_))

                                    if (string.IsNullOrEmpty(ID_) || ID_ == "0" || ID_ == DBNull.Value.ToString())
                                    {
                                        echarge_log.Message = "فشلت العملية لهذه الفئة الأن جرب لاحقا بعد فترة قصيرة" + " From Momkn 1 " + " " + "[رسالة رقم 2]";
                                        echarge_log.Code = "-1";
                                        echarge_log.Voucher_num = "-1";
                                        echarge_log.Serial = "-1";
                                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();

                                    }
                                    else
                                    {
                                        if (int.Parse(ID_) > 0)
                                        {

                                            echarge_log = Bee_serv_execute(ID_, UserName, Password, CenterID, value, network_id, cent_id, UserId);


                                        }
                                    }

                                    // return echarge_log;

                                }
                                else
                                {
                                    string[] words = response.Split(' ');

                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher",
                                                                        get_network_name(network_id), "", Amount, response, code_reg,
                                                                         UserId, words[0].ToString(), words[1].ToString(), words[2].ToString()));





                                    //DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc",
                                    //                                      network_name, mobile_no, Amount, "في انتظار الشحن", 0, UserId).ToString());


                                    echarge_log.Message = "تم طباعه الكارت بنجاح" + " From Momkn 1 " + " " + "[رسالة رقم 3]";
                                    echarge_log.Invoice_num = DepositeId.ToString();
                                    echarge_log.Voucher_num = words[1].ToString();
                                    echarge_log.Serial = words[2].ToString();
                                    echarge_log.Code = "200";
                                   
                                    if (float.Parse(value.ToString()) <= 3)
                                    {
                                        echarge_log.Value = value.ToString();
                                    }
                                    else
                                    {
                                        float num = ((float.Parse(value)) * 10) / 100;
                                        echarge_log.Value = (float.Parse(value.ToString()) + num).ToString();
                                    }
                                    echarge_log.Service_name = " كارت" + " " + get_network_name(network_id);
                                    echarge_log.Mobile = get_voucher(network_id, words[1].ToString());
                                    echarge_log.AddedTime = DateTime.Now.ToString();
                                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();

                                }
                            }
                            else
                            {
                                echarge_log.Message = "لايسمح رصيدك بطباعه الكارت حيث القيمة المطلوب خصمها هي " + amt_val.ToString() + " From Momkn 1 " + " " + "[رسالة رقم 4]";
                                echarge_log.Voucher_num = "-1";
                                echarge_log.Serial = "-1";
                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();

                            }
                        }


                    }

                    else
                    {
                        echarge_log.Message = " بياناتك غير صحيحة !" + " From Momkn 1 " + " " + "[رسالة رقم 5]";
                        echarge_log.Code = "-1";
                        echarge_log.Voucher_num = "-1";
                        echarge_log.Serial = "-1";
                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();


                    }
                    //send_sms(DepositeId.ToString());

                    // }


                    // else
                    //  {
                    //    echarge_log.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    echarge_log.Code = "-1";
                    //   echarge_log.Invoice_num = "-1";

                    ///}
                    ///}
                    ///}
                }
                else
                {
                    echarge_log.Message = "الخدمة مغلقة الان من فضلك جرب لاحقا !";
                    echarge_log.Code = "-1";
                    echarge_log.Voucher_num = "-1";
                    echarge_log.Serial = "-1";
                        
                }
                

            }
            catch (System.Exception ex)
            {
               // result = ex.Message;
                //echarge_log.Message = " هناك مشكلة ما في استخدام الكروت الان !" + " From Momkn 1 " + " " + "[رسالة رقم 6]";
                echarge_log.Message = " : فشلت الحركة الأن قم بالتجربة في وقت لاحق 6" + DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();

                echarge_log.Code = "-1";
                echarge_log.Voucher_num = "-1";
                echarge_log.Serial = "-1";
                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();

            }





            return echarge_log;



        }

        private Evoucher Bee_serv_execute(string ID_, String UserName, string Password, string CenterID, string value, string network_id, int cent_id = 0, int UserId = 0)
        {
            string action_result = "";
            string response = "";
            try
            {

                int service_id_beee = 0;
                int code_reg = 0;

                string message = "انتبه ... احتمال وجود خطأ في اختيار الشبكة او في قيمة الشحن او لايمكن استخدام خدمة الشحن لنفس الرقم خلال 5 دقائق ";
                string vou_no = "";
                string serial_no = "";
                string ProviderTransactionId = "";
                Single Amount = 0;
                Single Amount_real = Single.Parse(return_price_id_bee(ID_));
                int DepositeId;
                int query_result;
                string providerId = "";
                Amount = float.Parse(return_value_id(ID_).ToString());
                //  int amt = int.Parse(Amount.ToString());
                service_id_beee = int.Parse(return_serv_id(ID_));


                Single cBalance = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString());

                if (Amount <= 0)
                {
                    echarge_log.Message = "قيمة غير مسموح لها طباعة الكروت" + " From Momkn 2 " + " " + "[رسالة رقم 7]"; 
                    echarge_log.Code = "-1";
                    echarge_log.Voucher_num = "-1";
                    echarge_log.Serial = "-1";
                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();
                    
                }

                else
                {
                    if (Amount_real <= cBalance)
                    {




                        query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log_bee_2",
                                                                  get_network_name(network_id), "", 0, "From Momkn 2 :" + "value is :" + Amount.ToString(), code_reg,
                                                                  UserId).ToString());

                        //  Response.Write(query_result);

                        if (query_result > 0)
                        {

                            string resp = "";
                            var client = new WebClientEx();
                            client.Timeout = 300000; // Daft timeout period
                            //  {
                            action_result = "http://" + return_ip_tony().ToString().Trim() + "/Voucher/service?request_id=" + query_result + "&amount=" + Amount.ToString() + "&service_id=" + service_id_beee + "&user_name=" + return_user_tony().ToString() + "&password=" + return_password_tony().ToString();
                            // Response.Write("<br>"+action_result);
                            var values = new NameValueCollection();
                            var rese = client.UploadValues(action_result, values);
                            //   var responseString = Encoding.Default.GetString(rese);
                            var responseString = System.Text.Encoding.UTF8.GetString(rese);
                            JObject o = JObject.Parse(responseString);
                            response = o["Code"].ToString() + " " + o["Message"].ToString();
                            if (response.Contains("200") || string.IsNullOrEmpty(response))
                            {
                                vou_no = o["pin"].ToString();
                                serial_no = o["serial_number"].ToString();
                                ProviderTransactionId = o["ProviderTransactionId"].ToString();
                                providerId = o["providerId"].ToString();

                                echarge_log.Code = "200";
                                echarge_log.Voucher_num = vou_no;
                                echarge_log.Serial = serial_no;

                                resp = response + ": From Momkn 2 "+": value of "+Amount.ToString();

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update electronic_charge_log set charge_status='" + resp + "' where Id='" + query_result + "'");

                                code_reg = 1;


                                response = response + " " + "برقم  حركة " + query_result.ToString() + "برقم :" + vou_no + "[رسالة رقم 8]";

                                //DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher2",
                                //                                  get_network_name(network_id), "", Amount, response, code_reg,
                                //                                 UserId, ProviderTransactionId, vou_no, serial_no, 1, int.Parse(ID_)));

                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_tony",
                                                               get_network_name(network_id), "", Amount, response, code_reg,
                                                              UserId, ProviderTransactionId, vou_no, serial_no, int.Parse(providerId), int.Parse(ID_)));

                                echarge_log.Message = "تم طباعه الكارت بنجاح " + " From Momkn 2 " + " " + "[رسالة رقم 8]";
                                echarge_log.Invoice_num = DepositeId.ToString();
                                echarge_log.Voucher_num = vou_no;
                                echarge_log.Serial = serial_no;
                                echarge_log.Code = "200";
                                if (float.Parse(value.ToString()) <= 3)
                                {
                                    echarge_log.Value = value.ToString();
                                }
                                else
                                {
                                    float num = ((float.Parse(value)) * 10) / 100;
                                    echarge_log.Value = (float.Parse(value.ToString()) + num).ToString();
                                }
                                echarge_log.Service_name = " كارت" + " " + get_network_name(network_id);
                                echarge_log.Mobile = get_voucher(network_id, vou_no);
                                echarge_log.AddedTime = DateTime.Now.ToString();
                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();


                                // Response.Redirect("E_charger_voucher_copy.aspx");

                            }

                            else
                            {

                                resp = response + ": From Momkn 2" + ": value of " + Amount.ToString() + "[رسالة رقم 9]";

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update electronic_charge_log set charge_status='" + resp + "' where Id='" + query_result + "'");

                                echarge_log.Message = "هناك مشكلة في طباعة هذه الفئة الأن" + " From Momkn 2 " + " " + "[رسالة رقم 9]";
                                echarge_log.Code = "-1";
                                echarge_log.Voucher_num = "-1";
                                echarge_log.Serial = "-1";
                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();


                                // MessageBox.SetMessage("للأسف فشلت العملية في هذا الوقت من فضلك جرب بعد فتره قصيرة");


                            }
                        }
                        else
                        {
                            echarge_log.Message = "مشكلة في تنفيذ الحركة الأن" + " From Momkn 2 " + " " + "[رسالة رقم 10]";
                            echarge_log.Code = "-1";
                            echarge_log.Voucher_num = "-1";
                            echarge_log.Serial = "-1";
                            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();


                            //  MessageBox.SetMessage("مشكلة في تنفيذ الحركة للوقت الحالي" + query_result.ToString());
                        }

                    }
                    else
                    {
                        echarge_log.Message = "لايسمح رصيدك بطباعه الكارت حيث القيمة المطلوب خصمها هي " + Amount_real.ToString() + " From Momkn 2 " + " " + "[رسالة رقم 11]";
                        echarge_log.Voucher_num = "-1";
                        echarge_log.Serial = "-1";
                        echarge_log.Code = "-1";
                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();


                        //MessageBox.SetMessage("خطأ: الرصيد لا يسمح بارسال الكارت! حيث قيمة الكارت المطلوب خصمها هي " + Amount_real.ToString(), centers.Messages.MessageType.Warning);

                    }

                }

            }
            catch (System.Exception ex)
            {
               // echarge_log.Message = "مشكلة ما" + " From Momkn 2 " + " " + "[رسالة رقم 12]";
               // echarge_log.Message = " : قم بمراجعة كشف حسابك للكروت رسالة رقم [12] حيث من الممكن ان تكون الحركة نفذت ورصيدك الحالي" + DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();

                //echarge_log.Message = " : قم بمراجعة كشف حسابك للكروت رسالة رقم [12] حيث من الممكن ان تكون الحركة نفذت ورصيدك الحالي" + DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();
                echarge_log.Message = " : فشلت الحركة الأن قم بالتجربة في وقت لاحق 12" + DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();

                echarge_log.Code = "-1";
                echarge_log.Voucher_num = "-1";
                echarge_log.Serial = "-1";
                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString();


                //MessageBox.SetMessage(ex.Message);
                //+ " : " + ID_.ToString() + action_result.ToString()

                // Response.Redirect("E_charger_voucher_copy.aspx");
            }

            return echarge_log;

        }

        private string return_serv_id(string ID_)
        {
            string serv_id = "";
            serv_id = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Service_ID from Bee_Sev where ID='" + int.Parse(ID_) + "'").ToString();
            return serv_id;

        }

        private string return_value_id(string ID_)
        {
            string serv_id = "";
            serv_id = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Value from Bee_Sev where ID='" + int.Parse(ID_) + "'").ToString();
            return serv_id;

        }

        private string return_price_id_bee(string ID_)
        {
            string serv_id = "";
            serv_id = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Price from Bee_Sev where ID='" + int.Parse(ID_) + "'").ToString();
            return serv_id;

        }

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

    }
}
