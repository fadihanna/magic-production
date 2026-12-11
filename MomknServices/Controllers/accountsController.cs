using MomknEncryption;
using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Web;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Web;
using MomknServices.IntegerationLayer;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using MomknServices.Classes.ProviderSMS;
using MomknServices.ClientAPIs;
using System.Configuration;
using MomknServices.Models.SwaggerModels;
using static MomknServices.Models.Location;
using System.Globalization;
using System.Text;
using System.IO;
using System.Data.SqlClient;

namespace MomknServices.Controllers
{
    public class accountsController : ApiController
    {
        Logging L = new Logging();
        DataTable DtMsg;
        DataSet ds = new DataSet();
        DataSet dsUser = new DataSet();
        int AccountType = 0, UserId = 0, ExpirationPeriod = 0, Count = 0;
        bool HasLimitedAccess = false, MustChangePassword = false;
        string ServerIP, AccountIP;
        string mobile_no = "", otp = "", CenterName = "";
        IAccountsApi api;
        public accountsController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        CultureInfo CI = new CultureInfo("ar-EG");

        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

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
        public AccountResponse authenticate([FromBody] AuthenticationDAO model)
        {
            int cent = 0;
            ServerIP = GetLocalIpAddress();
            AccountIP = GetIPAddress();
            //if (model.AccountID == 67 || model.AccountID == 6162)
            //{
            //    StringBuilder sb = new StringBuilder();
            //    var filePath = @"C:\DB\imie.txt";
            //    sb.Append(Environment.NewLine + "Response>>>" + model.AccountID + " " + model.ChannelID + " " + model.UserName + " " + model.Password + " " + Hash.Encrypt(model.Password));

            //    // flush every 20 seconds as you do it
            //    File.AppendAllText(filePath, sb.ToString());
            //    sb.Clear();
            //}
            AccountResponse AccountRes = new Models.AccountResponse();
            //
            try
            {
                if (Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out UserId))
                {
                    ds = DB.ExecuteDataset(ConnectionString2, "GetAccountChannel", model.AccountID, model.ChannelType);

                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            AccountType = int.Parse((DB.ExecuteScalar(ConnectionString2, "GetAccountType", model.AccountID).ToString()));

                            dsUser = DB.ExecuteDataset(ConnectionString2, "GetUserData", model.AccountID, model.UserName);
                            if (dsUser.Tables.Count > 0)
                            {
                                if (dsUser.Tables[0].Rows.Count > 0)
                                {
                                    UserId = int.Parse(dsUser.Tables[0].Rows[0][0].ToString());
                                    CenterName = dsUser.Tables[0].Rows[0][1].ToString();
                                    MustChangePassword = bool.Parse(dsUser.Tables[0].Rows[0][2].ToString());
                                    if (UserId > 0)
                                    {
                                        HasLimitedAccess = bool.Parse(ds.Tables[0].Rows[0][0].ToString());
                                        ExpirationPeriod = int.Parse(ds.Tables[0].Rows[0][1].ToString());
                                        if (AccountType == (int)DB_AccountType.AccountType.Entity && model.ChannelCategory == 2)
                                        {
                                            model.ChannelID = AccountIP;

                                        }

                                        //Count = int.Parse((DB.ExecuteScalar(ConnectionString2, "ValidateChannelID", model.AccountID, model.ChannelType, model.ChannelID, HasLimitedAccess, UserId, ServerIP, AccountIP, model.Version, model.SystemInfo, model.Longitude, model.Latitude).ToString()));
                                        Count = int.Parse((DB.ExecuteScalar(ConnectionString2, "ValidateChannelID", model.AccountID, model.ChannelType, model.ChannelID, model.serial, HasLimitedAccess, UserId, ServerIP, AccountIP, model.Version, model.SystemInfo, model.Longitude, model.Latitude).ToString()));
                                        int count2 = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "ValidateSales", model.AccountID).ToString());

                                        if (false)
                                        {
                                            var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "no auth" };
                                            throw new HttpResponseException(msg);

                                        }
                                        else if ((Count == 1) || count2==0 ||
                                             model.UserName == "Ali" || model.UserName == "user" || model.UserName == "Ahmed" || model.UserName == "mo" || model.UserName == "ehab" || model.AccountID == 17 || model.AccountID == 33 || model.AccountID==17238 || model.AccountID == 17238)
                                        {
                                            if (!MustChangePassword)
                                            {
                                                AccountRes.Token = GetToken.GenerateToken(model.UserName, model.AccountID, model.ChannelID, ExpirationPeriod, UserId);
                                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[InsertToken]", AccountRes.Token, model.ChannelID, model.AccountID, UserId);
                                                AccountRes.AccountId = model.AccountID;
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                                //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ManageAccountLocation]", model.AccountID, model.Longitude,model.Latitude).ToString();
                                                AccountRes.AcountType = AccountType;
                                                AccountRes.AccountName = CenterName;
                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateCountResetPassword", model.AccountID);
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MustChangePassword, 0, model.Language);
                                            }


                                            AccountRes.LocalDate = model.LocalDate;
                                            AccountRes.ServerDate = DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));

                                            AccountRes.ServiceVersion = model.ServiceVersion;
                                            string batchFrom = ConfigurationManager.AppSettings["BatchFrom"];
                                            string batchTo = ConfigurationManager.AppSettings["BatchTo"];
                                            string batchAccountsFilePath = ConfigurationManager.AppSettings["BatchAccounts"];
                                            var result = File.ReadAllText(batchAccountsFilePath);
                                            BatchAccounts batchAccounts = JsonConvert.DeserializeObject<BatchAccounts>(result);
                                            if (model.AccountID > int.Parse(batchFrom) && model.AccountID <= int.Parse(batchTo))
                                                AccountRes.Version = DB.ExecuteScalar(ConnectionString2, "GetChannelTypeAPPsVersionCustom", model.ChannelType).ToString();
                                            else if (batchAccounts.Accounts.Contains(model.AccountID))
                                                AccountRes.Version = DB.ExecuteScalar(ConnectionString2, "GetChannelTypeAPPsVersionCustom", model.ChannelType).ToString();
                                            else
                                                AccountRes.Version = DB.ExecuteScalar(ConnectionString2, "GetChannelTypeAPPsVersion", model.ChannelType).ToString();

                                            var stringCenter = DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                CommandType.Text, "select id from tempVersion where Id='" + model.AccountID.ToString() + "'");
                                            if (stringCenter != null && !string.IsNullOrEmpty(stringCenter?.ToString()))
                                            {

                                                cent = int.Parse(stringCenter.ToString());
                                                if (cent != 0)
                                                {
                                                    AccountRes.Version = (int.Parse(AccountRes.Version) + 1).ToString();
                                                    var query = DB.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "delete from tempVersion where id = " + "'" + model.AccountID.ToString() + "'");

                                                }
                                            }
                                        }
                                        else if (Count > 1)
                                        {

                                            mobile_no = (DB.ExecuteScalar(ConnectionString2, "GetUserMobile", UserId).ToString());
                                            otp = GetData.GenerateRandomNumeric(6);//"123456";// model.Password;// 
                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateOTP]", Count, otp).ToString();
                                            //victorysms.getMessage("Momkn OTP: " + otp, "E", mobile_no);
                                            //ProviderSMS.Send("Momkn OTP: " + otp, mobile_no);
                                            var xx = victorysms.getMessage("Magic OTP: " + otp, "A", mobile_no);

                                            AccountRes.ID = Count;
                                            AccountRes.AccountId = model.AccountID;
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MustInputOTP, 0, model.Language);

                                            AccountRes.LocalDate = model.LocalDate;
                                            AccountRes.ServerDate = DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                                            AccountRes.AcountType = AccountType;
                                            AccountRes.AccountName = CenterName;
                                            AccountRes.ServiceVersion = model.ServiceVersion;
                                            AccountRes.Version = DB.ExecuteScalar(ConnectionString2, "GetChannelTypeAPPsVersion", model.ChannelType).ToString();

                                            //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ManageAccountLocation]", model.AccountID, model.Longitude, model.Latitude).ToString();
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

                                    try
                                    {
                                        // new implementation for warehouse & serial
                                        var serialVersion = checkVersionSerial(int.Parse(model.Version));
                                        if (serialVersion && model.SystemInfo.Contains("PAX")) // version 100 or above
                                        {
                                            // get mandob from accountrelationmapping
                                            var salesRep = DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                            CommandType.Text, "select parentid from accountrelationmapping where accountid=" + model.AccountID);

                                            salesRep = salesRep ?? 0;

                                            // check if centerid is in device table in merchant centerid
                                            var device = GetDeviceWarehouse(model.AccountID, model.serial);
                                            if (device == null) // insert as device is new and not in device table
                                            {
                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddDeviceWarehouseMagicServices", model.serial, model.AccountID, 1, salesRep);
                                                // insert new device record
                                            }
                                            else if (device.MerchantCenterId == null || device.MerchantCenterId == 0)
                                            {
                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateDeviceWarehouseMagicServices", model.serial, model.AccountID, 1, salesRep);
                                                // update centerid 
                                            }
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                    }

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
                else
                {
                    if (UserId == -1)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveAccount, 0, model.Language);

                    }
                    else
                    {
                        var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "no auth" };
                        throw new HttpResponseException(msg);
                    }
                }
            }
            catch (HttpResponseException ex)
            {
                var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "no auth" };
                throw new HttpResponseException(msg);
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                AccountRes.Message = DtMsg.Rows[0][1].ToString();
                AccountRes.Code = int.Parse(DtMsg.Rows[0][0].ToString());
                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.AccountID,
                                                          "imi :" + model.ChannelID, ex.Message, "authenticate");
            }
            AccountRes.Message = DtMsg.Rows[0][1].ToString();
            AccountRes.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            return AccountRes;

        }

        private bool checkVersionSerial(int version)
        {
            if (version >= 100)
                return true;
            return false;
        }

        private DeviceWarehouseDTO GetDeviceWarehouse(int accountId, string serial)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            // Using a parameterized query to avoid SQL injection
            string sqlQuery = "SELECT SerialNumber, MerchantCenterId FROM A_Device WHERE MerchantCenterId = @accountId or SerialNumber = @serial";

            // Execute query
            DataSet ds = DB.ExecuteDataset(connectionString, CommandType.Text, sqlQuery,
                new SqlParameter("@accountId", accountId),
                new SqlParameter("@serial", serial));

            // Check if dataset contains data
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                return new DeviceWarehouseDTO
                {
                    SerialNumber = ds.Tables[0].Rows[0]["SerialNumber"].ToString(),
                    MerchantCenterId = Convert.ToInt32(ds.Tables[0].Rows[0]["MerchantCenterId"])
                };
            }

            return null; // No data found
        }

        public class DeviceWarehouseDTO
        {
            public int ID { get; set; }
            //public string? IMEI { get; set; }
            public int DeviceTypeID { get; set; }
            public DateTime ReceivedDateProvider { get; set; }
            public int StatusID { get; set; }
            public string SerialNumber { get; set; }
            // public string? IMEI2 { get; set; }
            public int StoreCenterId { get; set; }
            public int MerchantCenterId { get; set; }
            public string Notes { get; set; }
            public string FinancialStatus { get; set; }
        }


        [HttpPost]
        public AccountResponse changepassword([FromBody] ChangePasswordRequest model)
        {

            AccountResponse ChangeRes = new Models.AccountResponse();

            if (Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out UserId))
            {

                AccountType = int.Parse((DB.ExecuteScalar(ConnectionString2, "GetAccountType", model.AccountID).ToString()));

                dsUser = DB.ExecuteDataset(ConnectionString2, "GetUserData", model.AccountID, model.UserName);
                if (dsUser.Tables.Count > 0)
                {
                    if (dsUser.Tables[0].Rows.Count > 0)
                    {
                        UserId = int.Parse(dsUser.Tables[0].Rows[0][0].ToString());
                        CenterName = dsUser.Tables[0].Rows[0][1].ToString();

                        if (model.NewPassword.Length >= 6)
                        {
                            if (!model.Password.Equals(model.NewPassword))
                            {
                                model.NewPassword = Hash.Encrypt(model.NewPassword);
                                model.Password = Hash.Encrypt(model.Password);
                                int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "change_pass", UserId,
                                                                   model.Password.ToString(), model.AccountID, model.NewPassword));


                                if (status_action > 0)
                                {
                                    ChangeRes.Token = GetToken.GenerateToken(model.UserName, model.AccountID, model.ChannelID, ExpirationPeriod, UserId);
                                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[InsertToken]", ChangeRes.Token, model.ChannelID, model.AccountID, UserId);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    ChangeRes.AccountId = model.AccountID;



                                    ChangeRes.AcountType = AccountType;
                                    ChangeRes.AccountName = CenterName;

                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);

                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.CannotUsedOldPassword, 0, model.Language);

                            }

                        }

                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidPasswordFormat, 0, model.Language);
                        }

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
            else
            {
                var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "no auth" };
                throw new HttpResponseException(msg);
            }


            ChangeRes.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            ChangeRes.Message = DtMsg.Rows[0][1].ToString();


            return ChangeRes;
        }

        [HttpPost]
        public UserResponsetOTP confirmotp([FromBody] UserRequestOTP model)
        {
            UserResponsetOTP U = new UserResponsetOTP();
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
                        MustChangePassword = bool.Parse(dsUser.Tables[0].Rows[0][2].ToString());
                        if (!MustChangePassword)
                        {
                            ds = DB.ExecuteDataset(ConnectionString2, "GetAccountChannel", model.AccountID, model.ChannelType);
                            if (ds.Tables.Count > 0)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    int ExpirationPeriod = int.Parse(ds.Tables[0].Rows[0][1].ToString());
                                    U.Token = GetToken.GenerateToken(model.UserName, model.AccountID, model.ChannelID, ExpirationPeriod, UserId);
                                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[InsertToken]", U.Token, model.ChannelID, model.AccountID, UserId);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateCountResetPassword", model.AccountID);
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
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MustChangePassword, 0, model.Language);

                        }
                    }
                    else if (count == -1)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.TimeExceedLimit, 0, model.Language);
                        U.Status = "Fail";
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidOTP, 0, model.Language);
                        U.Status = "Fail";
                    }

                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                    U.Status = "Fail";
                }
            }
            catch (Exception ex)
            {
                U.Message = ex.Message;
                U.Code = -204;
                U.Status = "Fail";
                //int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.CenterID,
                //                                       "", request, "ConfirmSMS"));
            }
            U.Message = DtMsg.Rows[0][1].ToString();
            U.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            return U;
        }



        [HttpPost]
        public UserResponsetOTP resendotp([FromBody] UserRequestOTP model)
        {
            UserResponsetOTP U = new UserResponsetOTP();
            try
            {



                if (Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out UserId))
                {


                    if (model.OTP == "0")
                    {
                        string otp = GetData.GenerateRandomNumeric(6);//"123456";// 
                        //@UserID int, @AccountID int, @ChannelID nvarchar(100),@LocalIP nvarchar(100), @AccountIP nvarchar(100))
                        Count = int.Parse(DB.ExecuteScalar(ConnectionString2, "ResendOTPs", model.Id, UserId, model.AccountID, model.ChannelID, GetLocalIpAddress(), GetIPAddress()).ToString());
                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateOTP]", Count, otp).ToString();
                        if (Count > 0)
                        {

                            string mobile_no = (DB.ExecuteScalar(ConnectionString2, "GetUserMobile", UserId).ToString());
                            //ProviderSMS.Send("Momkn OTP: " + otp, mobile_no);
                            victorysms.getMessage("Magic OTP: " + otp, "A", mobile_no);
                            //victorysms.getMessage("Momkn OTP: " + otp, "E", mobile_no);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                            U.Status = "Success";
                            U.ID = Count;
                            int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.AccountID,
                                                      "API", otp, "SMS"));
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.TrialsExceedLimit, 0, model.Language);
                            U.Status = "Fail";
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                        U.Status = "Fail";
                    }


                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                    U.Status = "Fail";
                }
            }
            catch (Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                U.Status = "Fail";
            }
            U.Message = DtMsg.Rows[0][1].ToString();
            U.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            return U;

        }




        [HttpPost]
        public VersionAction checkversion([FromBody] VersionRequest model)
        {
            VersionAction log_ver = new VersionAction();
            try
            {
                if (Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out UserId))
                {
                    ds = DB.ExecuteDataset(ConnectionString2, "SelectChannelTypes", model.ID);

                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            log_ver.VersionNumber = ds.Tables[0].Rows[0][0].ToString();
                            log_ver.Application_name = ds.Tables[0].Rows[0][1].ToString();
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                    }
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                }

            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

            }
            log_ver.Message = DtMsg.Rows[0][1].ToString();
            log_ver.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            return log_ver;

        }


        [HttpPost]
        public string changeversion([FromBody] VersionRequest model)
        {


            try
            {


                if (Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out UserId))
                {
                    int ds = DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update ChannelTypes set  Version='" + model.Version + "' where ID='" + model.ID + "'");

                    if (ds > 0)
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);


                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);

                    }

                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                }

            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            return DtMsg.Rows[0][1].ToString();

        }



        [HttpPost]
        [Tokenization]
        public WaffarhaResponse CheckVoucher(int DenominationID, [FromBody] WaffarhaCheckVoucherRequest model)
        {

            int ProviderServiceReponseID = 0, ProviderServiceRequestID = 0;
            WaffarhaResponse WR = new WaffarhaResponse();
            if (!string.IsNullOrEmpty(model.Coupon))
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationID);

                string[] PSC = new string[4];
                UserData LoginedUser = new Models.UserData();
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.Coupon, null, DenominationID, int.Parse(LoginedUser.UserId));

                //Logging Client Request
                L = new Logging(JsonConvert.SerializeObject(model) + "-DenominationID:" + DenominationID, ProviderServiceRequestID, 1);
                L.Exeucte();

                Integeration.Instance.GetPSC(PSC, DenominationID);

                WaffarhaCheckVoucher WCV = new WaffarhaCheckVoucher();
                DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationID);
                DataRow[] dr = dt.Select("Name= 'Auth_key'");
                WCV.auth_key = (dr[0][1].ToString());
                WCV.coupon = model.Coupon;
                WCV.serial_number = int.Parse(LoginedUser.AccountID);

                //Logging Provider Request
                L = new Logging(JsonConvert.SerializeObject(WCV) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                L.Exeucte();

                string Response = IL_Middleware.Connect(WCV, PSC, "mw-available", "Basic ");

                //Logging Provider Response
                L = new Logging(Response, ProviderServiceRequestID, 4);
                L.Exeucte();

                if (Validates.CheckJSON(Response))
                {
                    try
                    {
                        JObject o = JObject.Parse(Response);
                        if (o["StatusCode"].ToString() == "200")
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                            WR.Amount = decimal.Parse(o["Amt"].ToString());
                            WR.CouponType = o["coupon_type"].ToString();
                            WR.StartDate = o["start_date"].ToString();
                            WR.EndDate = o["end_date"].ToString();
                            WR.OfferName = o["offer_name"].ToString();

                            //Add ProviderServiceResponse
                            ProviderServiceReponseID = DB_ProviderServiceResponse.AddProviderServiceReponse(ProviderServiceRequestID, WR.Amount);
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                }



            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, model.Language);

            WR.Brn = ProviderServiceRequestID;
            WR.Message = DtMsg.Rows[0][1].ToString();
            WR.Code = int.Parse(DtMsg.Rows[0][0].ToString());

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(WR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }
            return WR;
        }

        [HttpPost]
        [Tokenization]
        public WaffarhaResponse ActivateVoucher(int DenominationID, [FromBody] WaffarhaActiveVoucherRequest model)
        {
            string TransactionId = "";
            int RequestStatus = 0, ProviderServiceRequestID = 0;
            decimal TotalAmount = 0;

            if (model.Brn != 0)
                TotalAmount = DB_ProviderServiceResponse.GetAmountProviderServiceReponse(model.Brn);

            WaffarhaResponse WR = new WaffarhaResponse();
            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationID);
            if (!string.IsNullOrEmpty(model.Coupon))
            {
                if (Validates.CheckMobileNumber(model.BillingAccount))
                {
                    string[] PSC = new string[4];
                    UserData LoginedUser = new Models.UserData();
                    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);



                    //Add New Request
                    int NewRequestId = DB_Request.AddRequest("0", Convert.ToInt32(LoginedUser.AccountID), DenominationID, float.Parse(TotalAmount.ToString()), model.Coupon, LoginedUser.ChannelIdentifier);




                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.Coupon, null, DenominationID, int.Parse(LoginedUser.UserId));
                    // DB_ProviderServiceRequestParam.AddProviderServiceRequestParam(ProviderServiceRequestID, "", model.BillingAccount);
                    //Logging Client Request
                    L = new Logging(JsonConvert.SerializeObject(model) + "-DenominationID:" + DenominationID + "-Coupon:" + model.Coupon + "-BillingAccount:" + model.BillingAccount, ProviderServiceRequestID, 1);
                    L.Exeucte();

                    Integeration.Instance.GetPSC(PSC, DenominationID);

                    WaffarhaActiveVoucher WACV = new WaffarhaActiveVoucher();
                    DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationID);
                    DataRow[] dr = dt.Select("Name= 'Auth_key'");
                    WACV.auth_key = (dr[0][1].ToString());
                    WACV.coupon = model.Coupon;
                    WACV.serial_number = int.Parse(LoginedUser.AccountID);
                    WACV.user_mobile = model.BillingAccount;
                    WACV.transaction_id = NewRequestId.ToString();
                    //Logging Provider Request
                    L = new Logging(JsonConvert.SerializeObject(WACV) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                    L.Exeucte();

                    string Response = IL_Middleware.Connect(WACV, PSC, "mw-activate", "Basic ");

                    //Logging Provider Response
                    L = new Logging(Response, ProviderServiceRequestID, 4);
                    L.Exeucte();

                    if (Validates.CheckJSON(Response))
                    {
                        try
                        {
                            JObject o = JObject.Parse(Response);
                            if (o["StatusCode"].ToString() == "200")
                            {
                                RequestStatus = 2;
                                WR.Brn = NewRequestId;
                                //Add New Transaction
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                WR.Amount = decimal.Parse(o["Amt"].ToString());
                                WR.CouponType = o["coupon_type"].ToString();
                                WR.StartDate = o["start_date"].ToString();
                                WR.EndDate = o["end_date"].ToString();
                                WR.OfferName = o["offer_name"].ToString();
                                WR.TransactionId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Waffarha_send", NewRequestId, LoginedUser.UserId, model.BillingAccount, o.ToString(), model.Coupon, WR.Amount)).ToString();
                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), 0, WR.Amount, 0, 0, DenominationID.ToString(), int.Parse(WR.TransactionId), "", false, NewRequestId).ToString();

                                if (model.Brn == 0)
                                    DB_Request.UpdateRequestAmount(WR.Amount, NewRequestId);
                                //WR.TransactionId = TransactionId;
                            }
                            else
                            {
                                RequestStatus = 3;
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);
                            }

                        }
                        catch
                        {
                            RequestStatus = 3;
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        }
                    }
                    else
                    {
                        RequestStatus = 3;
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, int.Parse(LoginedUser.UserId));

                }
                else
                {

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, model.Language);
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, model.Language);



            WR.Message = DtMsg.Rows[0][1].ToString();
            WR.Code = int.Parse(DtMsg.Rows[0][0].ToString());

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(WR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return WR;
        }


        [HttpPost]
        [Tokenization]
        [Route("api/accounts/{AccountID}/location")]
        public LocationResponse Location([FromBody] LocationRequest model, int AccountID)
        {
            LocationResponse LR = new LocationResponse();
            try
            {
                if (!String.IsNullOrEmpty(model.Latitude) && !String.IsNullOrEmpty(model.Longitude))
                {
                    UserData LoginedUser = new Models.UserData();
                    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
                    if (LoginedUser.AccountID == AccountID.ToString())
                    {
                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ManageAccountLocation]", AccountID, model.Longitude, model.Latitude).ToString();
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, model.Language);
            }
            catch
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            LR.Message = DtMsg.Rows[0][1].ToString();
            LR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            return LR;
        }

        [HttpGet]
        [Tokenization]
        [Route("api/balance/{balanceType}")]
        public BalancesResponse GetBalances(int balanceType = 1)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            var responesModel = api.ApiAccountsAccountIdBalancesBalanceTypeIdGet(int.Parse(LoginedUser.AccountID), balanceType);

            return new BalancesResponse
            {
                Code = (int)responesModel.Code,
                Message = responesModel.Message,
                TotalBalance = (decimal)responesModel.TotalBalance,
                TotalAvailableBalance = (decimal)responesModel.TotalAvailableBalance,
                Points = 0
            };
        }

        [HttpGet]
        [Tokenization]
        [Route("api/accounts/{AccountID}/accounts")]
        public SubTreeList subtree(int AccountID, int Page, int CountPage)
        {
            UserResponsetOTP U = new UserResponsetOTP();
            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;

            SubTreeList SL = new Models.SubTreeList();

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            ds = DB.ExecuteDataset(ConnectionString2, "GetSubTreeMagicPercentage", AccountID, LoginedUser.AccountID, Page, CountPage);
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        SubTree S = new Models.SubTree();
                        S.RowNo = int.Parse(ds.Tables[0].Rows[i][0].ToString());
                        S.AccountID = int.Parse(ds.Tables[0].Rows[i][1].ToString());
                        S.AccountName = (ds.Tables[0].Rows[i][2].ToString());
                        S.TotalBalance = ds.Tables[0].Rows[i][3] != null ? decimal.Parse(ds.Tables[0].Rows[i][3].ToString()) : 0;
                        S.AccountTypeID = int.Parse(ds.Tables[0].Rows[i][4].ToString());
                        //S.AccountProfileID = ds.Tables[0].Rows[i][5] != null ? int.Parse(ds.Tables[0].Rows[i][5].ToString()) : 1;
                        S.ColorCode = (ds.Tables[0].Rows[i][6].ToString());
                        S.ChildCount = int.Parse(ds.Tables[0].Rows[i][7].ToString());
                        S.IsBalanceAboveAverage = bool.Parse(ds.Tables[0].Rows[i][8].ToString());
                        if (ds.Tables[0].Rows[i][9] != DBNull.Value && ds.Tables[0].Rows[i][9] != null)
                        {
                            // If not null, parse the value
                            S.CashBalance = decimal.Parse(ds.Tables[0].Rows[i][9].ToString());
                        }
                        else
                        {
                            // If null, assign a default value
                            S.CashBalance = 0;
                        }
                        SL.SubTree.Add(S);

                    }
                    SL.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
            }
            SL.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            SL.Message = DtMsg.Rows[0][1].ToString();
            return SL;

        }


        [HttpPost]
        [Route("api/accounts/{AccountID}/ResetPassword")]
        public MainResponse ResetPassword(int AccountID, [FromBody] LoginData model)
        {
            MainResponse MR = new MainResponse();
            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;

            try
            {
                DataSet UserData = DB.ExecuteDataset(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetUserData", AccountID, model.Login);
                if (UserData.Tables.Count > 0)
                {
                    if (UserData.Tables[0].Rows.Count > 0)
                    {
                        if (!String.IsNullOrEmpty(UserData.Tables[0].Rows[0][4].ToString()))
                        {

                            string SSN = UserData.Tables[0].Rows[0][4].ToString();

                            if (SSN.Length == 14 && SSN.Substring(10, 4) == model.SSN)
                            {
                                if (int.Parse(UserData.Tables[0].Rows[0][3].ToString()) < 2)
                                {
                                    string password = GetData.GenerateRandomNumeric(6);//"123456";// 
                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdatePassword", UserData.Tables[0].Rows[0][0].ToString(), Hash.Encrypt(password));

                                    DataSet ds = DB.ExecuteDataset(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "send_password", UserData.Tables[0].Rows[0][0].ToString());
                                    string user_name = ds.Tables[0].Rows[0]["user_name"].ToString();
                                    //password = ds.Tables[0].Rows[0]["password"].ToString();
                                    string mobile_num = ds.Tables[0].Rows[0]["mobile_num"].ToString();
                                    string center_id = ds.Tables[0].Rows[0]["center_id"].ToString();
                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateCountResetPassword", AccountID);


                                    //ProviderSMS.Send(get_invoice_message(user_name, password, center_id).ToString(), mobile_num);
                                    victorysms.getMessage(get_invoice_message(user_name, password, center_id).ToString(), "A", mobile_num);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MessageSentMoMobileNumber, 0, CI.Name);
                                }
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.CannotProceedRequestPleaseContactCallCenter, 0, CI.Name);
                            }
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidNationalID, 0, CI.Name);
                        }
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, CI.Name);
                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
            }


            catch (Exception exp)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
            }

            MR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            MR.Message = DtMsg.Rows[0][1].ToString();
            return MR;

        }


        [HttpPost]
        [Route("api/accounts/{AccountID}/Mobile")]
        public Object GetMobile(int AccountID, [FromBody] LoginData model)
        {

            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;

            try
            {
                DataSet UserData = DB.ExecuteDataset(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetUserData", AccountID, model.Login);
                if (UserData.Tables.Count > 0)
                {
                    if (UserData.Tables[0].Rows.Count > 0)
                    {

                        mobile_no = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetUserMobile", UserData.Tables[0].Rows[0][0].ToString()).ToString();
                        mobile_no = "********" + mobile_no.Substring(8, 3);
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
            }


            catch (Exception exp)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
            }



            return new { Code = int.Parse(DtMsg.Rows[0][0].ToString()), Message = DtMsg.Rows[0][1].ToString(), Mobile = mobile_no };

        }
        private string get_invoice_message(string name, string pass, string center_id)
        {
            string msg = "اسم المستخدم :" + name + "وكلمة المرور :" + pass + " ورقم المركز: " + center_id;

            return msg;


        }
        public class DirectLoginRequest
        {
            public string UserName { get; set; }
            public string Password { get; set; }
            public int AccountID { get; set; }
            public int ChannelType { get; set; } = 2;
            public string ChannelID { get; set; }
            public string Language { get; set; } = "ar";
        }
        [HttpPost]
        [Route("api/accounts/direct-login")]
        [Route("api/accounts/DirectLogin")]
        public AccountResponse DirectLogin([FromBody] DirectLoginRequest model)
        {
            var response = new AccountResponse();
            if (model == null || string.IsNullOrWhiteSpace(model.UserName) || string.IsNullOrWhiteSpace(model.Password) || model.AccountID <= 0)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model != null ? model.Language : "ar");
                response.Code = int.Parse(DtMsg.Rows[0][0].ToString());
                response.Message = DtMsg.Rows[0][1].ToString();
                return response;
            }

            string lang = string.IsNullOrWhiteSpace(model.Language) ? "ar" : model.Language;
            string serverIp = GetLocalIpAddress();
            string clientIp = GetIPAddress();
            string channelIdentifier = clientIp;
            int channelType = model.ChannelType > 0 ? model.ChannelType : 2;
            int userId = 0;

            try
            {
                if (!Validates.Authenticate(model.UserName, model.Password, model.AccountID.ToString(), out userId))
                {
                    LogDirectLoginIp(model.AccountID, clientIp, userId == -1 ? "Failed: InActiveAccount" : "Failed: InvalidCredentials");
                    if (userId == -1)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveAccount, 0, lang);
                        response.Code = int.Parse(DtMsg.Rows[0][0].ToString());
                        response.Message = DtMsg.Rows[0][1].ToString();
                        return response;
                    }

                    throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "Invalid credentials" });
                }

                DataSet dsChannel = DB.ExecuteDataset(ConnectionString2, "GetAccountChannel", model.AccountID, channelType);
                if (dsChannel == null || dsChannel.Tables.Count == 0 || dsChannel.Tables[0].Rows.Count == 0)
                {
                    LogDirectLoginIp(model.AccountID, clientIp, "Failed: ChannelNotConfigured");
                    throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "Channel not configured" });
                }

                int accountType = int.Parse(DB.ExecuteScalar(ConnectionString2, "GetAccountType", model.AccountID).ToString());
                DataSet dsAccountUser = DB.ExecuteDataset(ConnectionString2, "GetUserData", model.AccountID, model.UserName);
                if (dsAccountUser == null || dsAccountUser.Tables.Count == 0 || dsAccountUser.Tables[0].Rows.Count == 0)
                {
                    LogDirectLoginIp(model.AccountID, clientIp, "Failed: UserNotFound");
                    throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "User not found" });
                }

                userId = int.Parse(dsAccountUser.Tables[0].Rows[0][0].ToString());
                string accountName = dsAccountUser.Tables[0].Rows[0][1].ToString();
                bool mustChangePassword = bool.Parse(dsAccountUser.Tables[0].Rows[0][2].ToString());
                if (userId <= 0)
                {
                    LogDirectLoginIp(model.AccountID, clientIp, "Failed: InvalidUserId");
                    throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "Invalid user" });
                }

                bool hasLimitedAccess = bool.Parse(dsChannel.Tables[0].Rows[0][0].ToString());
                int expirationPeriod = int.Parse(dsChannel.Tables[0].Rows[0][1].ToString());

                int channelCount = int.Parse(DB.ExecuteScalar(ConnectionString2, "ValidateChannelID",
                    model.AccountID, channelType, channelIdentifier, string.Empty, hasLimitedAccess, userId,
                    serverIp, clientIp, string.Empty, "DirectIntegration", string.Empty, string.Empty).ToString());

                if (hasLimitedAccess && channelCount != 1)
                    if (channelCount != 1)
                    {
                        LogDirectLoginIp(model.AccountID, clientIp, "Blocked: UnauthorizedIP (Count=" + channelCount + ")");
                        throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "IP not authorized for direct integration" });
                    }

                if (mustChangePassword)
                {
                    LogDirectLoginIp(model.AccountID, clientIp, "Blocked: MustChangePassword");
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MustChangePassword, 0, lang);
                    response.Code = int.Parse(DtMsg.Rows[0][0].ToString());
                    response.Message = DtMsg.Rows[0][1].ToString();
                    return response;
                }

                response.Token = GetToken.GenerateToken(model.UserName, model.AccountID, channelIdentifier, expirationPeriod, userId);
                DB.ExecuteScalar(ConnectionString2, "[InsertToken]", response.Token, channelIdentifier, model.AccountID, userId);
                DB.ExecuteNonQuery(ConnectionString2, "UpdateCountResetPassword", model.AccountID);
                LogDirectLoginIp(model.AccountID, clientIp, "Success");

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, lang);
                response.Code = int.Parse(DtMsg.Rows[0][0].ToString());
                response.Message = DtMsg.Rows[0][1].ToString();
                response.AccountId = model.AccountID;
                response.AccountName = accountName;
                response.AcountType = accountType;
                response.ServerDate = DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                response.LocalDate = response.ServerDate;
                return response;
            }
            catch (HttpResponseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                LogDirectLoginIp(model.AccountID, clientIp, "Exception: " + ex.Message);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, lang);
                response.Code = int.Parse(DtMsg.Rows[0][0].ToString());
                response.Message = DtMsg.Rows[0][1].ToString();
                DB.ExecuteScalar(ConnectionString2, "InsertLogIssue", model.AccountID, "ip :" + channelIdentifier, ex.Message, "direct-login");
                return response;
            }
        }

        private static void LogDirectLoginIp(int accountId, string clientIp, string statusMessage)
        {
            try
            {
                DB.ExecuteScalar(ConnectionString2, "InsertLogIssue", accountId, "ClientIP: " + (clientIp ?? "unknown"), statusMessage, "direct-login");
            }
            catch { }
        }
    }
}
