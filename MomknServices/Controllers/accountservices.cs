using System;
using System.Web;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Net.Http;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace MomknServices.Controllers
{
    public class accountservicesController : ApiController
    {

        UserResponsetOTP U = new UserResponsetOTP();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataSet dsUser, ds;
        int UserId=0;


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

        [HttpPost]
        public UserResponsetOTP confirmotp([FromBody] UserRequestOTP model)
        {
            
            try
            {
                
            
                int count = 0;
               
               
              
                if (Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out UserId))
                {
                    dsUser = DB.ExecuteDataset(ConnectionString2, "GetUserData", model.AccountID, model.UserName);
                    UserId = int.Parse(dsUser.Tables[0].Rows[0][0].ToString());
                    count = int.Parse(DB.ExecuteScalar(ConnectionString2, "ConfirmOTP", model.Id, model.OTP, model.ChannelID, UserId).ToString());

                    if (count > 0)
                    {
                        ds = DB.ExecuteDataset(ConnectionString2, "GetAccountChannel", model.AccountID, model.ChannelType);
                        if (ds.Tables.Count > 0)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                int ExpirationPeriod = int.Parse(ds.Tables[0].Rows[0][1].ToString());
                                U.Token = GetToken.GenerateToken(model.UserName, model.AccountID, model.ChannelID, ExpirationPeriod, UserId);
                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[InsertToken]", U.Token, model.ChannelID, model.AccountID, UserId);
                                U.Message = "تمت العمليه بنجاح";
                                U.Code = "200";
                                U.Status = "Success";
                            }
                            else
                            {
                                var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "no auth" };
                                throw new HttpResponseException(msg);
                            }
                        }
                        else
                        {
                            var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "no auth" };
                            throw new HttpResponseException(msg);
                        }
                              
                    }
                    else if (count == -1)
                    {
                        U.Message = "لقد تجاوز الوقت الحد المسموح به";
                        U.Code = "-207";
                        U.Status = "Fail";
                    }
                    else
                    {
                        U.Message = "خطأ في رقم المصادقة";
                        U.Code = "-208";
                        U.Status = "Fail";
                    }

                }
                else
                {
                    U.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    U.Code = "-1";
                    U.Status = "Fail";
                }
            }
            catch(Exception ex)
            {
                U.Message = ex.Message ;
                U.Code = "-204";
                U.Status = "Fail";
                //int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.CenterID,
                //                                       "", request, "ConfirmSMS"));
            }

            return U;

        }


        [HttpPost]
        public UserResponsetOTP resendotp([FromBody] UserRequestOTP model)
        {
            try
            {
               
                int count = 0;
               
                if (Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out UserId))
                {
                   

                    if (model.OTP == "0")
                    {
                        string otp = GetData.GenerateRandomNumeric(6);
                        //@UserID int, @AccountID int, @ChannelID nvarchar(100),@LocalIP nvarchar(100), @AccountIP nvarchar(100))
                        count = int.Parse(DB.ExecuteScalar(ConnectionString2, "ResendOTPs", model.Id,UserId,model.AccountID,model.ChannelID,GetLocalIpAddress(), GetIPAddress()).ToString());
                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateOTP]", count, otp).ToString();
                        if (count>0)
                        {
                           
                            string mobile_no = (DB.ExecuteScalar(ConnectionString2, "GetUserMobile",UserId).ToString());
                            victorysms.getMessage("Momkn OTP: " + otp, "E", mobile_no);
                            U.Message = "تمت العمليه بنجاح";
                            U.Code = "200";
                            U.Status = "Success";
                            U.ID = count;
                            int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.AccountID,
                                                      "API", otp, "SMS"));
                        }
                        else
                        {
                            U.Message = "لقد تجاوز عدد الرسايل المسموح به";
                            U.Code = "-207";
                            U.Status = "Fail";
                        }
                    }
                    else
                    {
                        U.Message = "خطأ في البيانات المرسلة!";
                        U.Code = "-1";
                        U.Status = "Fail";
                    }
                   

                }
                else
                {
                    U.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    U.Code = "-1";
                    U.Status = "Fail";
                }
            }
            catch (Exception ex)
            {
                U.Message = ex.Message;
                U.Code = "-204";
                U.Status = "Fail";
            }

            return U;

        }
    }
}
