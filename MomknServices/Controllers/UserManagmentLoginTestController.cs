using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using MomknServices.Classes;


namespace MomknServices.Controllers
{
    public class UserManagmentLoginTestController : ApiController
    {
       

        private static void Users_log_Insert(int CenterId, string User_name, string Password, string Source, string Local_ip, string Static_ip)
        {
            int running = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Users_login_Api", CenterId, User_name, Password, Source, Local_ip, Static_ip);

        }

        private static void Users_IMI_Insert(int CenterId, int UserId, string imi, string local_ip, string Global_ip)
        {
            int running = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "ImiCenters_Insert", CenterId, UserId, imi,local_ip,Global_ip);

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


        [HttpGet]
        [Tokenization]
        public userAll UserManagmentLoginTest(string UserName, string Password, string CenId, string Source = "Android", string imi = "None")
        {
            int count = 0;
            string LocalIpAddress= GetLocalIpAddress();
            string IPAddress=GetIPAddress();
                        userAll log_in = new userAll();
            SqlDataReader DR = DB.ExecuteReader(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "ValidateUser_without_ip", UserName, Password, CenId);
               if (DR.Read())
            {
                    log_in.Code = "200";
                    log_in.Message = "تم الدخول بنجاح";
                    log_in.centerId = Convert.ToInt32(DR["CenterId"]);
                    log_in.userRole = DR["RoleId"].ToString();
                    log_in.userName = DR["Name"].ToString();
                    log_in.userId = (int)DR["Id"];
                    log_in.balance = DR["Balance"].ToString();
                    log_in.login = UserName;
                    log_in.password = Password;
                    log_in.centername = DR["centername"].ToString();
                    log_in.Total_Points = DR["Total_Points"].ToString();
                    log_in.Balance_cash = DR["Balance_cash"].ToString();

                    Users_log_Insert(int.Parse(CenId), UserName, Password, Source, LocalIpAddress, IPAddress);

                    Users_IMI_Insert(int.Parse(CenId), (int)DR["Id"], imi, LocalIpAddress, IPAddress);
               
         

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
            DR.Close();

            return log_in;
        }

    }
}
