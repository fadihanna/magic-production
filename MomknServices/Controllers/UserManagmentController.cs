using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using MomknServices.Classes;
using System.Data;
using MomknEncryption;

namespace MomknServices.Controllers
{
    public class UserManagmentController : ApiController
    {
        
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        private static void Users_log_Insert(int CenterId, string User_name, string Password, string Source, string Local_ip, string Static_ip,string Imi )
        {
            int running = DB.ExecuteNonQuery(ConnectionString2, "Users_login_Api", CenterId, User_name, Password, Source, Local_ip, Static_ip, Imi);

        }

        private string GetIPAddress()
        {
            System.Web.HttpContext context = System.Web.HttpContext.Current;
            string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipAddress))
            {
                string[] addresses = ipAddress.Split(',');
                if (addresses.Length != 0)
                {
                    return addresses[0];
                }
            }

            return context.Request.ServerVariables["REMOTE_ADDR"];
        }

        private string GetLocalIpAddress()
        {
            UnicastIPAddressInformation mostSuitableIp = null;

            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (var network in networkInterfaces)
            {
                if (network.OperationalStatus != OperationalStatus.Up)
                    continue;

                var properties = network.GetIPProperties();

                if (properties.GatewayAddresses.Count == 0)
                    continue;

                foreach (var address in properties.UnicastAddresses)
                {
                    if (address.Address.AddressFamily != AddressFamily.InterNetwork)
                        continue;

                    if (IPAddress.IsLoopback(address.Address))
                        continue;

                    if (!address.IsDnsEligible)
                    {
                        if (mostSuitableIp == null)
                            mostSuitableIp = address;
                        continue;
                    }

                    // The best IP is the IP got from DHCP server
                    if (address.PrefixOrigin != PrefixOrigin.Dhcp)
                    {
                        if (mostSuitableIp == null || !mostSuitableIp.IsDnsEligible)
                            mostSuitableIp = address;
                        continue;
                    }

                    return address.Address.ToString();
                }
            }

            return mostSuitableIp != null
                ? mostSuitableIp.Address.ToString()
                : "";
        }
        private static int Users_IMI_Insert(int CenterId, int UserId, string imi, string local_ip, string Global_ip,string Otp)
        {
            try
            {
                return int.Parse(DB.ExecuteScalar(ConnectionString2, "ImiCenters_Insert", CenterId, UserId, imi, local_ip, Global_ip, Otp).ToString());
            }
            catch
            {
                return 0;
            }
        }

        [HttpGet]
        [Tokenization]
        public userAll UserManagment(string UserName, string Password, string CenId, string Source = "Android", string imi = "None")
        {

            userAll log_in = new userAll();
            if (Source == "Mobile" || Source == "Pax_Android" || Source == "Mobiwire")
            {
                log_in.Code = "-1";
                log_in.Message = "برجاء إستخدام التطبيق الجديد ل ممكن!";
                log_in.centerId = 0;
                log_in.userRole = "0";
                log_in.userName = "0";
                log_in.userId = 0;
                log_in.balance = "0";
                log_in.login = "0";
                log_in.password = "0";
            }
            else
            {
                int count = 0;
                string LocalIpAddress = GetLocalIpAddress();
                string IPAddress = GetIPAddress();
              
                DataSet ds = DB.ExecuteDataset(ConnectionString2, "ValidateUser_without_ip", UserName, Hash.Encrypt(Password), CenId);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        log_in.centerId = Convert.ToInt32(ds.Tables[0].Rows[0]["CenterId"]);
                        log_in.userRole = ds.Tables[0].Rows[0]["RoleId"].ToString();
                        log_in.userName = ds.Tables[0].Rows[0]["Name"].ToString();
                        log_in.userId = (int)ds.Tables[0].Rows[0]["Id"];
                        log_in.balance = ds.Tables[0].Rows[0]["Balance"].ToString();
                        log_in.login = UserName;
                        log_in.password = Password;
                        log_in.centername = ds.Tables[0].Rows[0]["centername"].ToString();
                        log_in.Total_Points = ds.Tables[0].Rows[0]["Total_Points"].ToString();
                        log_in.Balance_cash = ds.Tables[0].Rows[0]["Balance_cash"].ToString();
                        log_in.Type = ds.Tables[1].Rows[0][0].ToString();
                        string mobile_no = (DB.ExecuteScalar(ConnectionString2, "GetUserMobile", log_in.userId).ToString());

                        //ValidateUser_with_imi
                        Users_log_Insert(int.Parse(CenId), UserName, Password, Source, LocalIpAddress, IPAddress, imi);
                        string otp = GetData.GenerateRandomNumeric(6);//"123456";// 
                        log_in.Id = Users_IMI_Insert(int.Parse(CenId), (int)ds.Tables[0].Rows[0]["Id"], imi, LocalIpAddress, IPAddress, otp).ToString();
                        count = int.Parse(DB.ExecuteScalar(ConnectionString2, "ValidateUser_with_imi", CenId, imi).ToString());
                        if (count == 1)
                        {
                            log_in.Code = "200";
                            log_in.Message = "تم الدخول بنجاح";

                        }
                        else
                        {

                            log_in.Code = "209";
                            log_in.Message = "هذا الكود غير موجود سابقا!";
                            log_in.centerId = 0;
                            log_in.userRole = "0";
                            log_in.userName = "0";
                            log_in.userId = 0;
                            log_in.balance = "0";
                            log_in.login = "0";
                            log_in.password = "0";
                            log_in.Type ="0";




                        }




                    }
                }
               

                else
                {
                    log_in.Code = "-1";
                    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    log_in.centerId = 0;
                    log_in.userRole = "0";
                    log_in.userName = "0";
                    log_in.userId = 0;
                    log_in.balance = "0";
                    log_in.login = "0";
                    log_in.password = "0";

                }
              
            }

            return log_in;
        }



        [HttpPost]
        public userAll UserManagment([FromBody] Authenticate model)
        {
            
            int count = 0;
            string LocalIpAddress = GetLocalIpAddress();
            string IPAddress = GetIPAddress();
       
            userAll log_in = new userAll();
            model.Password = Hash.Encrypt(model.Password);
            DataSet ds = DB.ExecuteDataset(ConnectionString2, "ValidateUser_without_ip", model.UserName, model.Password, model.CenterID);

            if (ds.Tables.Count > 0 && !string.IsNullOrEmpty(model.IMI)&& model.IMI!="NULL")
            {
                log_in.Version = DB.ExecuteScalar(ConnectionString2, "GetVersionNumber", model.Source.ToLower()).ToString();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    log_in.centerId = Convert.ToInt32(ds.Tables[0].Rows[0]["CenterId"].ToString());
                    log_in.userRole = ds.Tables[0].Rows[0]["RoleId"].ToString();
                    log_in.userName = ds.Tables[0].Rows[0]["Name"].ToString();
                    log_in.userId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                    log_in.balance = ds.Tables[0].Rows[0]["Balance"].ToString();
                    log_in.login = model.UserName;
                    
                    log_in.centername = ds.Tables[0].Rows[0]["centername"].ToString();
                    log_in.Total_Points = ds.Tables[0].Rows[0]["Total_Points"].ToString();
                    log_in.Balance_cash = ds.Tables[0].Rows[0]["Balance_cash"].ToString();

                    
                    log_in.Type = ds.Tables[1].Rows[0][0].ToString();
                    string mobile_no = (DB.ExecuteScalar(ConnectionString2, "GetUserMobile", log_in.userId).ToString());

                    //ValidateUser_with_imi
                    Users_log_Insert(int.Parse(model.CenterID), model.UserName, model.Password, model.Source, LocalIpAddress, IPAddress, model.IMI);
                    string otp = GetData.GenerateRandomNumeric(6);//"123456";// 
                    log_in.Id = Users_IMI_Insert(int.Parse(model.CenterID), log_in.userId, model.IMI, LocalIpAddress, IPAddress, otp).ToString();
                    count = int.Parse(DB.ExecuteScalar(ConnectionString2, "ValidateUser_with_imi", model.CenterID, model.IMI).ToString());
                    if (count == 1)
                    {
                        log_in.Code = "200";
                        log_in.Message = "تم الدخول بنجاح";

                    }
                    else if (count == 0)
                    {
                      
                        if ((model.Source.ToLower() == "mobile" || model.Source == "mobiwire" || model.Source == "pax" || model.Source == "pax_bank_masr")&& int.Parse(log_in.Version) > int.Parse(model.Version))
                        {
                            
                                log_in.Code = "200";
                        }
                        else
                        {
                            log_in.Code = "209";
                            log_in.Message = "ادخال كود التفعيل لتسجيل الحساب";




                            victorysms.getMessage("Magic OTP: " + otp, "A", mobile_no);

                            int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.CenterID,
                                                               "API", otp, "SMS"));
                        }
                        log_in.centerId = 0;
                        log_in.userRole = "0";
                        log_in.userName = "0";
                        log_in.userId = 0;
                        log_in.balance = "0";
                        log_in.login = "0";
                        log_in.password = "0";
                    }

                    else
                    {
                        log_in.Code = "210";
                        log_in.Message = "عفوا لا يجوز الدخول الان";
                        log_in.centerId = 0;
                        log_in.userRole = "0";
                        log_in.userName = "0";
                        log_in.userId = 0;
                        log_in.balance = "0";
                        log_in.login = "0";
                        log_in.password = "0";
 
                    }


                }
                else
                {
                    log_in.Code = "-1";
                    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    log_in.centerId = 0;
                    log_in.userRole = "0";
                    log_in.userName = "0";
                    log_in.userId = 0;
                    log_in.balance = "0";
                    log_in.login = "0";
                    log_in.password = "0";

                }
               

                
            }
          
          
               
            return log_in;
        }

       
    }
}
