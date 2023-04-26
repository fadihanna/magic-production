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



namespace MomknServices.Controllers
{
    public class ElectronicChargerNewController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;

        Echarge echarge_log = new Echarge();


     

        private string return_General_Settings()
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Charge from General_Settings where ID=1").ToString();
            return password;
        }


        private string return_General_Settings_network(string network_id)
        {
            string password="";

            if (network_id=="1")
            {

                password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select MobinilCharge from General_Settings where ID=1").ToString();
            
            }

            if (network_id == "2")
            {

                password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select VodafoneCharge from General_Settings where ID=1").ToString();

            }


            if (network_id == "3")
            {

                password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select EtisalatCharge from General_Settings where ID=1").ToString();

            }


            if (network_id == "4")
            {

                password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select WeCharge from General_Settings where ID=1").ToString();


            }

            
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



                return responseString;

            }
            catch (Exception ex)
            {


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


        private string E_charge_Bee(string request_id, string mobile, string amount, string service_id,string netwrok_id)
        {
            string msg = "";
         

            string providerID = return_General_Settings_network(netwrok_id);

            try
            {

                     var client = new WebClientEx();
                     client.Timeout = 360000; // Daft timeout period
                     client.Encoding = Encoding.UTF8;
                      var values = new NameValueCollection();

                      string url = "";
                    
                      if (providerID == "2")
                      {

                          url = "http://localhost:7001/Topup/service/topup?request_id=" + request_id + "&phone=" + mobile + "&amount=" + amount + "&service_id=" + service_id + "&user_name=" + return_user_tony2().ToString() + "&password=" + return_password_tony2().ToString() + "&providerID=" + providerID + "&terminalId=101";
                      }
                      else
                      {
                          providerID = "1";
                          url = "http://localhost:7001/Topup/service/topup?request_id=" + request_id + "&phone=" + mobile + "&amount=" + amount + "&service_id=" + service_id + "&user_name=" + return_user_tony().ToString() + "&password=" + return_password_tony().ToString() + "&providerID=" + providerID + "&terminalId=101";
                      }

                      var response = client.UploadValues(url, values);

                  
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


        private string return_user_tony()
        {
            string user;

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


            if (provider_company.ToString() == "4" && mobile_number.Length == 11)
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
                msg = "المصرية WE";
            }

            return msg;
        }



        [HttpGet]
        [Tokenization]
        public Echarge ElectronicChargerNew(/*String UserName, string Password, string CenterID,*/ string mobile_no, string value, string network_id, int cent_id = 0, string service_id = "0", string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            // string value_amount = value;
            string result = "";
            string network_name = network_id;
            int service_id_beee = 0;
            string response = "";
            int code_reg = 0;
            int valid_charge = 0;

            int valid_service_bee = 0;
            int valid_service_masary = 0;
            int bee_status = 0;
           
            string query_result_log = "";
            string Message_code = "-1";

        


            try
            {

                


                //SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                //bool Valid = DR.Read();
                //if (Valid)
                //{
                    UserId = int.Parse(LoginedUser.UserId);

                    int Amount;
                    int DepositeId;
                    int query_result = 0;
                    Amount = int.Parse(value.ToString());
                    Single cBalance = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString());
                    Single amt = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "return_topup_price", get_network_name(network_id), Amount, UserId).ToString());

                    bool valid2 = Validatenumber(network_id, mobile_no);

                    if (valid2)
                    {

                      
                        if (Amount <= 0)
                        {
                            echarge_log.Message = "قيمة غير مسموح لها بالشحن الالكتروني " +" "+"[رسالة رقم 1]";
                            echarge_log.Code = "-1";
                            echarge_log.Invoice_num = "-1";
                        }
                        else
                        {
                            if (amt <= cBalance)
                            {

                                valid_charge = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_charge", mobile_no.ToString()));

                                if (valid_charge == 0)
                                {

                                    query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log_bee",
                                                                          get_network_name(network_id), mobile_no.ToString(), Amount, response, code_reg,
                                                                         UserId).ToString());
                                    query_result_log = query_result.ToString();

                                    if (query_result > 0)
                                    {
                                        valid_service_bee = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_center", get_network_name(network_id), 1,LoginedUser.AccountID));
                     //start sending to bee
                                        if (valid_service_bee == 1)
                                        {

                                      
                                         service_id_beee = int.Parse(service_id);
                                        response = E_charge_Bee(query_result.ToString(), mobile_no.ToString(), Amount.ToString(), service_id_beee.ToString(),network_id);

                                        string resp = "";
                                        resp = response;

                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_electronic_charge_log",response,query_result);
                                        if (response.Contains("200") || string.IsNullOrEmpty(response))
                                        {
                                            code_reg = 1;
                                            response = response + " " + "برقم  حركة " + query_result.ToString();

                                            echarge_log.Code = "200";
                                            Message_code = "200";
                                            echarge_log.Mobile = mobile_no;

                                            echarge_log.Message = "تم الشحن الالكتروني بنجاح" + " " + "[رسالة رقم 2]";
                                       

                                            echarge_log.Value = Amount.ToString();

                                            DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_bee",
                                            get_network_name(network_id), mobile_no.ToString(), Amount, response, code_reg, UserId).ToString());

                                          
                                             bee_status = 1;
                                            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                                            echarge_log.Invoice_num = query_result_log.ToString();

                                           
                                           
                                            echarge_log.Service_name = "شحن" + " " + get_network_name(network_id);
                                      
                                            echarge_log.AddedTime = DateTime.Now.ToString();
                                            if (network_id == "2" || network_id == "3")
                                            {
                                                echarge_log.Value = (float.Parse(Amount.ToString()) *1.4286).ToString();
                                            }
                                            else
                                            {
                                                echarge_log.Value = Amount.ToString();

                                               
                                            }
                                            
                                           

                                        }

                                     

                                             else
                                          {

                                           
                                                bee_status = 0;
                                            }
                                        }

                                        else
                                        {
                                            string active_message = "خدمة ممكن  "+" : "+get_network_name(network_id)+" "+"غير مفعلة والموفر للخدمة شركة بي";
                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_electronic_charge_log",active_message,query_result);
                                        }


                                        //end sending bee and if not charged send to masary

                                        valid_service_masary = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_center", get_network_name(network_id), 2,LoginedUser.AccountID));

                                        if (valid_service_masary == 1 && bee_status == 0)
                                        {
                                            string msg_desc = "";

                                            response = get_netwrok_response(network_id, mobile_no, value.ToString());
                                            msg_desc = get_msg_provider(response);
                                            code_reg = int.Parse(get_code(response).ToString());


                                            if (code_reg == 2)
                                            {

                                                code_reg = 0;

                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log",
                                                                                      get_network_name(network_id), mobile_no.ToString(), Amount, response, code_reg,
                                                                                     UserId));

                                             

                                                echarge_log.Message = "الفئة غير متاحة الأن جرب لاحقا " + " " + "[رسالة رقم 4]"; 
                                                echarge_log.Code = "-1";
                                                echarge_log.Invoice_num = "-1";
                                                echarge_log.Mobile = mobile_no;
                                              
                                                echarge_log.Service_name = "شحن" + " " + get_network_name(network_id);
                                                echarge_log.Value = Amount.ToString();
                                               


                                            }
                                            else
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString
                                                   , "electronic_charge_proc_masary2", get_network_name(network_id), mobile_no.ToString(), Amount, response, code_reg, UserId));








                                                echarge_log.Message = "تم الشحن الالكتروني بنجاح" + " " + "[رسالة رقم 5]";
                                                echarge_log.Invoice_num = DepositeId.ToString();

                                                echarge_log.Code = "200";
                                                Message_code = "200";
                                                echarge_log.Mobile = mobile_no;
                                           
                                                echarge_log.Service_name = "شحن" + " " + get_network_name(network_id);
                                                echarge_log.AddedTime = DateTime.Now.ToString();
                                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                               // float num = ((float.Parse(Amount.ToString())) * 10) / 100;
                                               // echarge_log.Value = (float.Parse(Amount.ToString()) + num).ToString();
                                               // echarge_log.Value = Amount.ToString();
                                                if (network_id == "2" || network_id == "3")
                                                {
                                                    echarge_log.Value = (float.Parse(Amount.ToString()) * 1.4286).ToString();
                                                }
                                                else
                                                {
                                                    echarge_log.Value = Amount.ToString();


                                                }
                                            }
                                        }

                                        if (valid_service_masary == 0 && valid_service_bee == 0)
                                        {
                                            echarge_log.Message = "الفئة غير متاحة الأن جرب لاحقا " + " " + "[رسالة رقم 6]"; 
                                            echarge_log.Code = "-1";
                                            echarge_log.Invoice_num = "-1";
                                            echarge_log.Mobile = mobile_no;
                                            echarge_log.Value = Amount.ToString();
                                            echarge_log.Service_name = "شحن" + " " + get_network_name(network_id);
                                        }

                                    }
                                }
                                else
                                {
                                    echarge_log.Message = "خطأ: لايجوز شحن الرقم في ظرف دقيقتين واحدة مرتين" + " " + "[رسالة رقم 7]"; 
                                    echarge_log.Code = "-1";
                                    echarge_log.Invoice_num = "-1";
                                }
                                }


                                else
                                {
                                    echarge_log.Message = "لايسمح رصيدك بالشحن الالكتروني حيث القيمة المتاحة لهذه الفئة هي "+amt.ToString()+" "+"[رسالة رقم 8]";
                                    echarge_log.Code = "-1";
                                    echarge_log.Invoice_num = "-1";
                                }
                            }
                        

                    }



                    else
                    {
                        echarge_log.Message = " هناك خطأ في رقم المحمول مع اختيارك للشبكة !" + " " + "[رسالة رقم 9]"; 
                        echarge_log.Code = "-1";
                        echarge_log.Invoice_num = "-1";

                    }


                //}


                //else
                //{
                //    echarge_log.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !" + " " + "[رسالة رقم 10]"; 
                //    echarge_log.Code = "-1";
                //    echarge_log.Invoice_num = "-1";

                //}


            }
            catch (System.Exception ex)
            {
                if (Message_code == "200")
                {
                    echarge_log.Message = "تم الشحن الالكتروني بنجاح" + " " + "[رسالة رقم -11]";
                    echarge_log.Code = "200";
                    echarge_log.Invoice_num = query_result_log.ToString();
                }
                else
                {
                    echarge_log.Message = "طلبك قيد الانتظار  جاري التنفيذ" + " " + "[رسالة رقم -20]";
                    echarge_log.Code = "-20";
                    echarge_log.Invoice_num = query_result_log.ToString();
                }
                int DepositeId = 0;
                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
              , LoginedUser.AccountID, UserId, mobile_no, value, network_name + " " + "Api", response, ex.Message.ToString(), query_result_log));


            }




            return echarge_log;



        }
    }
}
