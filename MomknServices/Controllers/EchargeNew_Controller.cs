using System;
using System.Web;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Data;
using System.Collections.Specialized;
using MomknServices.Classes;
using MomknServices.ClientAPIs;
using System.Configuration;

namespace MomknServices.Controllers
{
    public class EchargeNew_Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;

        Echarge echarge_log = new Echarge();
        IAccountsApi api;
        public EchargeNew_Controller()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        private string return_General_Settings()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Charge from General_Settings where ID=1").ToString();
            return password;
        }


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

        private string return_user_tony2()
        {
            string user;
            user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select User_Name from tony_account where ID=2").ToString();
            return user;
        }

        private string return_password_tony2()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Password from tony_account where ID=2").ToString();
            return password;
        }


        private string get_time_stamp()
        {

           
            string createdURL = "https://e-masary.net/topup/service?action=gettime&id=" + return_user().ToString().Trim()+ "&password=" + return_password().ToString().Trim();

            string responseString = "";

            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                myReq.Timeout = 360000;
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
                action = "topup";
            }
            if (network == "1")
            {
                action = "topupmobinil";
            }
            if (network == "2")
            {
                action = "topupvodafone";
            }


            return action.ToString();
        }


        private int return_Service_bee(string network)
        {
            int service_id_beee = 0;

            if (network == "2")
            {
                service_id_beee = 542;

            }

            if (network == "1")
            {
                service_id_beee = 8;

            }


            if (network == "3")
            {
                service_id_beee = 6;

            }


            return service_id_beee;
        }


        private string E_charge_Bee(string request_id, string mobile, string amount, string service_id)
        {
            string msg = "";

            try
            {

                     var client = new WebClientEx();
                     client.Timeout = 360000; // Daft timeout period
                     client.Encoding = Encoding.UTF8;
                      var values = new NameValueCollection();

                

                      var response = client.UploadValues("http://localhost:7001/Topup/service/topup?request_id=" + request_id + "&phone=" + mobile + "&amount=" + amount + "&service_id=" + service_id + "&user_name=" + return_user_tony().ToString() + "&password=" + return_password_tony().ToString() + "&terminalId=101", values);


                  
                    var responseString = System.Text.Encoding.UTF8.GetString(response); 

                    JObject o = JObject.Parse(responseString);

                    msg = o["Code"].ToString() + " " + o["Message"].ToString();

                


                




            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
            }

            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }

            return msg;
        }


        private MessageTopup E_charge_Bee_actions(string request_id, string mobile, string amount, string service_id)
        {
            MessageTopup info_charge = new MessageTopup();
            string providerID = return_General_Settings();
            string msg = "";
            string url = "";

            try
            {

                var client = new WebClientEx();
                client.Timeout = 360000; // Daft timeout period
                client.Encoding = Encoding.UTF8;
                var values = new NameValueCollection();


                info_charge.MessageRequestDate = DateTime.Parse(DateTime.Now.ToString());

       
                if (providerID == "2" && service_id != "542" && service_id != "8" && service_id != "104483" && service_id != "92510" && service_id != "92511" && service_id != "60141" && service_id != "60142")

                {

                    url = "http://localhost:7001/Topup/service/topup?request_id=" + request_id + "&phone=" + mobile + "&amount=" + amount + "&service_id=" + service_id + "&user_name=" + return_user_tony2().ToString() + "&password=" + return_password_tony2().ToString() + "&providerID=" + providerID + "&terminalId=101";
                }
                else
                {
                    providerID = "1";

                    url = "http://localhost:7001/Topup/service/topup?request_id=" + request_id + "&phone=" + mobile + "&amount=" + amount + "&service_id=" + service_id + "&user_name=" + return_user_tony().ToString() + "&password=" + return_password_tony().ToString() + "&providerID=" + providerID + "&terminalId=101";
                }

                info_charge.MessageRequest = url;

                var response = client.UploadValues(url, values);
              



                var responseString = System.Text.Encoding.UTF8.GetString(response);

                info_charge.MessageResponseDate = DateTime.Parse(DateTime.Now.ToString());

                info_charge.MessageResponse = responseString.ToString();
                JObject o = JObject.Parse(responseString);

              


                msg = o["Code"].ToString() + " " + o["Message"].ToString();

                info_charge.StateCode =int.Parse(o["Code"].ToString());
                info_charge.StateMessage = o["Message"].ToString();






            }
            catch (System.Exception ex)
            {
                info_charge.StateCode =-1;
                info_charge.StateMessage = ex.Message;
            }

            if (msg.Contains("The operation has timed out"))
            {
                info_charge.StateCode = 200;
                info_charge.StateMessage = "Empty";
            }

            return info_charge;
        }



        private string return_user_tony()
        {
            string user;
           // user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select User_Name from tony_account where ID=7").ToString();

            user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "get_user_masary", 7).ToString();
            return user;
        }

        private string return_password_tony()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "get_password_masary", 7).ToString();

            return password;
        }


        private string return_ip_tony()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select ip from tony_account where ID=7").ToString();
            return password;
        }

        private string get_netwrok_response(string provider_company, string mobile_number, string value)
        {

            string time_stamp_details = get_time_stamp().ToString().Trim();

            string createdURL = "https://e-masary.net/topup/service" + "?action=" + get_string(provider_company) + "&id="+return_user().ToString().Trim() + "&password="+return_password().ToString().Trim()+ "&msisdn=" + mobile_number + "&amount=" + value + "&Sendertrx=1234567895656" + "&timestamp=" + time_stamp_details;


            string responseString="";

            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                myReq.Timeout = 360000;
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();


                return responseString;

            }
            catch (Exception ex)
            {

                responseString = "هناك مشكلة في السداد عند مصاري ,timed out,-1,error:";
                //responseString = "الخدمة معطلة نرجو التجربة في وقت لاحق" + ex.Message;
                // MessageBox.SetMessage(ex.Message);

            }
            return responseString.ToString();
        }

        private bool Validatenumber(string provider_company, string mobile_number)
        {


            bool Valid = false;

            if (provider_company == "1" && mobile_number.Length == 11 )
            {

                Valid = true;

            }
            if (provider_company == "3" && mobile_number.Length == 11)
            {

                Valid = true;

            }

            if (provider_company.ToString() == "2" && mobile_number.Length == 11 )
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
                || message.Contains("-20011") || message.Contains("-20022") || message.Contains("-20053") || message.Contains("closed") || message.Contains("aborted") || message.Contains("Unable") || message.Contains("Internal Server") || message.Contains("Error") || message.Contains("underlying") || message.Contains("remote name") || message.Contains("timed out") || string.IsNullOrEmpty(message) || message.Contains("(404)") || message.Contains("error:"))
            {
                x = 2;
            }

            return x;
        }


        private string  get_msg_provider(string message)
        {
            string msg_desc ="";


            SqlDataReader rdr = DB.ExecuteReader(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select * from masary_msg");

            while (rdr.Read())
            {
                if (message.Contains(rdr["Code"].ToString().Trim()))
                {
                    msg_desc = rdr["message_ar"].ToString().Trim();

                }
            }

            if(string.IsNullOrEmpty(msg_desc))
            {
                msg_desc = "فشلت العملية في الوقت الحالي قم بالتجربة لاحقا";

            }

                
            return msg_desc;
          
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

            if (message == "4")
            {
                msg = "WE المصرية";
            }

            return msg;
        }



        private int get_network_service(string message)
        {
            int msg=1;

            if (message == "1")
            {
                msg = 1;
            }

            if (message == "2")
            {
                msg = 2;
            }

            if (message == "3")
            {
                msg = 3;
            }

           

            return msg;
        }




        [HttpGet]
        [Tokenization]
        public Echarge EchargeNew_(string mobile_no, int value, string network_id, int cent_id = 0, string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string result = "";
            string network_name = network_id;
            int service_id_beee = 0;
            string response = "";
            int code_reg = 0;
            int valid_charge = 0;

            int valid_service_bee = 0;
            int valid_service_masary = 0;
            int bee_status = 0;
            int masary_status = 0;
            string query_result_log = "";
            string Message_code = "-1";
            int RequestId = 0;
            string Request_First = "mobile_no: " + mobile_no + ": value " + value.ToString() + "network_id :" + network_id + "cent_id :" + cent_id + "serviceID :" + get_network_service(network_id);
            MessageTopup msginfo = new MessageTopup();
            try
            {


                SqlParameter[] arParms = new SqlParameter[14];

                arParms[0] = new SqlParameter("@userName", SqlDbType.NVarChar);
                arParms[0].Value = LoginedUser.UserName;


                arParms[1] = new SqlParameter("@password", SqlDbType.NVarChar);
                arParms[1].Value = "";

                arParms[2] = new SqlParameter("@centerID", SqlDbType.Int);
                arParms[2].Value = int.Parse(LoginedUser.AccountID);

                arParms[3] = new SqlParameter("@ip", SqlDbType.NVarChar);
                arParms[3].Value = HttpContext.Current.Request.UserHostAddress;

                arParms[4] = new SqlParameter("@mobileNumber", SqlDbType.NVarChar);
                arParms[4].Value = mobile_no;

                arParms[5] = new SqlParameter("@serviceID", SqlDbType.Int);
                arParms[5].Value = get_network_service(network_id);

                arParms[6] = new SqlParameter("@amount", SqlDbType.Float);
                arParms[6].Value = value;

                arParms[7] = new SqlParameter("@ProviderID", SqlDbType.Int);
                arParms[7].Value = 1;

                arParms[8] = new SqlParameter("@REQUEST", SqlDbType.NVarChar);
                arParms[8].Value = Request_First;

                arParms[9] = new SqlParameter("@lang", SqlDbType.Int);
                arParms[9].Value = 2;

                arParms[10] = new SqlParameter("@IsValidRequest", SqlDbType.Int);
                arParms[10].Direction = ParameterDirection.Output;

                arParms[11] = new SqlParameter("@RequestId", SqlDbType.Int);
                arParms[11].Direction = ParameterDirection.Output;

                arParms[12] = new SqlParameter("@RequestStatusCode", SqlDbType.NVarChar);
                arParms[12].Direction = ParameterDirection.Output;
                arParms[12].Size = 50;

                arParms[13] = new SqlParameter("@RequestStatusMessage", SqlDbType.NVarChar);
                arParms[13].Direction = ParameterDirection.Output;
                arParms[13].Size = 500;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.StoredProcedure, "insert_Topup_Request", arParms);


                int IsValidRequest = int.Parse(arParms[10].Value.ToString());
                 RequestId = int.Parse(arParms[11].Value.ToString());
                string RequestStatusCode = arParms[12].Value.ToString();
                string RequestStatusMessage = arParms[13].Value.ToString();

                if (RequestStatusCode == "200")
                {
                    service_id_beee = return_Service_bee(network_id);
                    msginfo = E_charge_Bee_actions(RequestId.ToString(), mobile_no.ToString(), value.ToString(), service_id_beee.ToString());

                    if (msginfo.StateCode == 200)
                    {
               

                        echarge_log.Code = "200";
                        Message_code = "200";
                        echarge_log.Mobile = mobile_no;

                        echarge_log.Message = "تم الشحن الالكتروني بنجاح";

                      
                        if (network_id == "2" || network_id == "3")
                        {
                            echarge_log.Value = (float.Parse(value.ToString()) * 1.429).ToString();
                        }
                        else
                        {
                            echarge_log.Value = value.ToString();


                        }

                        echarge_log.Service_name = "شحن" + " " + get_network_name(network_id);
                        echarge_log.AddedTime = DateTime.Now.ToString();
                        echarge_log.Invoice_num = RequestId.ToString();





                        SqlParameter[] arParms_payment = new SqlParameter[14];

                        arParms_payment[0] = new SqlParameter("@RequestId", SqlDbType.Int);
                        arParms_payment[0].Value = RequestId;


                        arParms_payment[1] = new SqlParameter("@ProviderStatusCode", SqlDbType.NVarChar);
                        arParms_payment[1].Value = msginfo.StateCode.ToString();

                        arParms_payment[2] = new SqlParameter("@ProviderRequest", SqlDbType.NVarChar);
                        arParms_payment[2].Value = msginfo.MessageRequest;

                        arParms_payment[3] = new SqlParameter("@ProviderResponse", SqlDbType.NVarChar);
                        arParms_payment[3].Value = msginfo.MessageResponse;

                        arParms_payment[4] = new SqlParameter("@ProviderRequestDate", SqlDbType.DateTime);
                        arParms_payment[4].Value =msginfo.MessageRequestDate;

                        arParms_payment[5] = new SqlParameter("@ProviderResponseDate", SqlDbType.DateTime);
                        arParms_payment[5].Value =msginfo.MessageResponseDate;

                        arParms_payment[6] = new SqlParameter("@lang", SqlDbType.Int);
                        arParms_payment[6].Value = 2;


                        arParms_payment[7] = new SqlParameter("@IsValidRequest", SqlDbType.Int);
                        arParms_payment[7].Direction = ParameterDirection.Output;



                        arParms_payment[8] = new SqlParameter("@RequestStatusCode", SqlDbType.NVarChar);
                        arParms_payment[8].Direction = ParameterDirection.Output;
                        arParms_payment[8].Size = 50;

                        arParms_payment[9] = new SqlParameter("@RequestStatusMessage", SqlDbType.NVarChar);
                        arParms_payment[9].Direction = ParameterDirection.Output;
                        arParms_payment[9].Size = 500;

                        DB.ExecuteNonQuery(ConnectionString2, CommandType.StoredProcedure, "PROCESS_TOPUP_REQUEST", arParms_payment);

                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();



                    }
                    else
                    {
                        

                        echarge_log.Message = "لايسمح بالشحن الأن جرب لاحقا ";

                        echarge_log.Code = msginfo.StateCode.ToString();
                    }

                }

                else
                {
                    echarge_log.Message = "طلبك غير مسموح بسبب" + " " + RequestStatusMessage;
                    echarge_log.Code = RequestStatusCode;
                   
                }

      



            }
            catch (System.Exception ex)
            {
               
                if (msginfo.StateCode == 200)
                {
                    echarge_log.Message = "تم الشحن الالكتروني بنجاح" + " " + "[رسالة رقم -11]"+ex.Message;
                    echarge_log.Code = "200";
                    echarge_log.Invoice_num = RequestId.ToString();
                }
                else
                {
                    echarge_log.Message = ex.Message;
                    echarge_log.Code = "-100";
                    echarge_log.Invoice_num = RequestId.ToString();
                }
                int DepositeId = 0;
                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
              , LoginedUser.AccountID, UserId, mobile_no, value, network_name + " " + "Api", response, ex.Message.ToString(), query_result_log));


            }




            return echarge_log;



        }
    }
}
