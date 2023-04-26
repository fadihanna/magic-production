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
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class TeData_search2_Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId;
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

        private string return_ip()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select ip from tony_account where ID=1").ToString();
            return password;
        }


        private string get_msg_provider(string message)
        {
            string msg_desc = "";


            SqlDataReader rdr = DB.ExecuteReader(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select * from masary_msg");

            while (rdr.Read())
            {
                if (message.Contains(rdr["Code"].ToString().Trim()))
                {
                    msg_desc = rdr["message_ar"].ToString().Trim();

                }
            }

            if (string.IsNullOrEmpty(msg_desc))
            {
                msg_desc = "فشلت العملية في الوقت الحالي قم بالتجربة لاحقا";

            }


            return msg_desc;

        }

        [HttpGet]
       
        public TeData TeData_search2_(String UserName, string Password, string CenterID, string Tele_code, string Tele_number, int type = 1)
        {
            TeData log_in = new TeData();
            try
            {
                string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                //decimal added_money = 0;
                //DB_Fee.GetFees(ServId, 0, int.Parse(CenterID), out added_money);

                SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                 bool Valid = DR.Read();
                 if (Valid)
                 {


                     if (type == 1)
                     {
                         var client = new WebClient();
                         client.Encoding = Encoding.UTF8;


                         //string statusCode = "";
                        // string Total = "";

                         string js_file = "";


                         var url = "http://" + return_ip().ToString().Trim() + "/TEData/service/bill?request_id=1&telephone_code=" + Tele_code + "&phone=" + Tele_number.ToString() + "&user_name=tony&password=1234";

                         var content = client.DownloadString(url);
                         js_file = content.ToString();


                         JObject o = JObject.Parse(js_file);

                   
                        // js_file = get_netwrok_response(Tele_code+Tele_number);


                         //string[] words = js_file.Split(' ');
                         //statusCode = words[2].ToString();
                         //Total = words[23].ToString();

                         if (o["Code"].ToString() != "200")
                         {

                             log_in.returnCode ="-1";
                             //log_in.returnMessage = "السداد غير متاح لهذا الرقم";
                             log_in.invoiceTotal = "0";
                             log_in.accountName = "";
                             log_in.phoneNumber = Tele_code + "" + Tele_number;
                       
                             //log_in.message = get_msg_provider(js_file);
                             log_in.returnMessage = "فشلت العملية بسبب " + o["Code"].ToString() + o["Message"].ToString();
                             log_in.message = "فشلت العملية بسبب " + o["Code"].ToString() + o["Message"].ToString();



                         }
                         else
                         {

                             log_in.returnCode = "200";
                             log_in.returnMessage = "السداد متاح لهذا الرقم";
                             log_in.message = "السداد متاح لهذا الرقم";

                             log_in.invoiceTotal = o["Total_Amount"].ToString();
                             log_in.accountName = o["Customer_Name"].ToString();
                             log_in.phoneNumber = Tele_code + "" + Tele_number;
                             //log_in.brn = words[28].ToString();
                             log_in.period = o["End_Date"].ToString();
                             log_in.lastActiveADSLExpiryDate = o["End_Date"].ToString();
                             log_in.newExpiryDateAfterRenewal = o["End_Date"].ToString();

                           
                                 //for (int i = 38; i < words.Length; i++)
                                 //{
                                 //    log_in.lastActiveADSLExpiryDate = log_in.lastActiveADSLExpiryDate + words[i];
                                 //    log_in.newExpiryDateAfterRenewal = log_in.newExpiryDateAfterRenewal + words[i];
                                 //}
                         
                             log_in.message = "السداد متاح";

                             log_in.Tele_code = Tele_code;
                             log_in.Tele_number = Tele_number;

                             log_in.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + decimal.Parse(added_money)).ToString();
                             log_in.addedmoney = added_money.ToString();



                         }


                     }
                 }
                 else
                 {
                     log_in.returnCode = "-1";
                     log_in.returnMessage = " بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة !";
                     log_in.message = " بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة !";
                    
                 }
            }
            catch (System.Exception ex)
            {
                log_in.message = "لايسمح بسداد الرقم";
                log_in.returnCode = "-6";
                log_in.returnMessage = "لايسمح بسداد الرقم";
                log_in.invoiceTotal = "";
                log_in.accountName = "";
                log_in.phoneNumber = Tele_code + Tele_number;


                //log_in.message = "لاتوجد فواتير مستحقة علي هذا الرقم";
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

            string createdURL = "https://e-masary.net/topup/service" + "?action=billinquiry" + "&id="+return_user().ToString().Trim() + "&password="+return_password().ToString().Trim()+ "&msisdn=" + Tele_number + "&btc=117";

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
