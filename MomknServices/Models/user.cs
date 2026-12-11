
using System;
using System.Collections.Generic;

namespace MomknServices.Models
{
    public class user
    {
        public int UserId;

        public int userId
        {
            get { return UserId; }
            set { UserId = value; }
        }

        public string UserName;
        public string userName
        {
            get { return UserName; }
            set { UserName = value; }
        }

        public string Login;
        public string login
        {
            get { return Login; }
            set { Login = value; }
        }

        public string Password;
        public string password
        {
            get { return Password; }
            set { Password = value; }
        }

        public string UserRole;
        public string userRole
        {
            get { return UserRole; }
            set { UserRole = value; }
        }
        public int CenterId;

        public int centerId
        {
            get { return CenterId; }
            set { CenterId = value; }
        }
        string Balance;
        public string balance
        {
            get { return Balance; }
            set { Balance = value; }
        }

        string center_name;
        public string centername
        {
            get { return center_name; }
            set { center_name = value; }
        }

        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string balance_cash;
        public string Balance_cash
        {
            get { return balance_cash; }
            set { balance_cash = value; }
        }


    }

    public class userAll
    {
        public int UserId;

        public int userId
        {
            get { return UserId; }
            set { UserId = value; }
        }

        public string UserName;
        public string userName
        {
            get { return UserName; }
            set { UserName = value; }
        }

        public string Login;
        public string login
        {
            get { return Login; }
            set { Login = value; }
        }

        public string Password;
        public string password
        {
            get { return Password; }
            set { Password = value; }
        }

        public string UserRole;
        public string userRole
        {
            get { return UserRole; }
            set { UserRole = value; }
        }
        public int CenterId;

        public int centerId
        {
            get { return CenterId; }
            set { CenterId = value; }
        }
        string Balance;
        public string balance
        {
            get { return Balance; }
            set { Balance = value; }
        }

        string center_name;
        public string centername
        {
            get { return center_name; }
            set { center_name = value; }
        }

        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }


        private string total_Points;
        public string Total_Points
        {
            get { return total_Points; }
            set { total_Points = value; }
        }

        private string balance_cash;
        public string Balance_cash
        {
            get { return balance_cash; }
            set { balance_cash = value; }
        }

        private string type;
        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        private string version;
        public string Version
        {
            get { return version; }
            set { version = value; }
        }

        private string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }


        private string id;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }
    }

    public class CentersBalance
    {
      

        

       
       
        public int CenterId;

        public int centerId
        {
            get { return CenterId; }
            set { CenterId = value; }
        }
        string Balance;
        public string balance
        {
            get { return Balance; }
            set { Balance = value; }
        }

        string center_name;
        public string centername
        {
            get { return center_name; }
            set { center_name = value; }
        }

       


        private string total_Points;
        public string Total_Points
        {
            get { return total_Points; }
            set { total_Points = value; }
        }


        private decimal target;
        public decimal Target
        {
            get { return target; }
            set { target = value; }
        }


        private int news;
        public int News
        {
            get { return news; }
            set { news = value; }
        }
        private string balance_cash;
        public string Balance_cash
        {
            get { return balance_cash; }
            set { balance_cash = value; }
        }


        string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }
    }


    public class Authenticate
    {
        private string userName;
        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        private string password;
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        private string centerID;
        public string CenterID
        {
            get { return centerID; }
            set { centerID = value; }
        }

        private string version;
        public string Version
        {
            get { return version; }
            set { version = value; }
        }
        private string source;
        public string Source
        {
            get { return source; }
            set { source = value; }
        }
        private string imi;
        public string IMI
        {
            get { return imi; }
            set { imi = value; }
        }


        private string longitude;
        public string Longitude
        {
            get { return longitude; }
            set { longitude = value; }
        }

        private string latitude;
        public string Latitude
        {
            get { return latitude; }
            set { latitude = value; }
        }
    }


    public class BatchAccounts
    {
        public List<int> Accounts { get; set; }
    }

    public class AuthenticationDAO
    {
        public string serial { get; set; } = null;

        private string userName;
        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        private string password;
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        private int accountID;
        public int AccountID
        {
            get { return accountID; }
            set { accountID = value; }
        }

        private int channelCategory;
        public int ChannelCategory
        {
            get { return channelCategory; }
            set { channelCategory = value; }
        }

        private int channelType;
        public int ChannelType
        {
            get { return channelType; }
            set { channelType = value; }
        }

        private string channelID="";
        public string ChannelID
        {
            get { return channelID; }
            set { channelID = value; }
        }

        private DateTime localDate;
        public DateTime LocalDate
        {
            get { return localDate; }
            set { localDate = value; }
        }

        private string version="";
        public string Version
        {
            get { return version; }
            set { version = value; }
        }

        private string serviceVersion;
        public string ServiceVersion
        {
            get { return serviceVersion; }
            set { serviceVersion = value; }
        }

        private string longitude="";
        public string Longitude
        {
            get { return longitude; }
            set { longitude = value; }
        }

        private string latitude="";
        public string Latitude
        {
            get { return latitude; }
            set { latitude = value; }
        }

        private string language = "ar";
        public string Language
        {
            get { return language; }
            set { language = value; }
        }
        private string systemInfo;
        public string SystemInfo
        {
            get { return systemInfo; }
            set { systemInfo = value; }
        }
    }


    public class ChangePasswordRequest
    {
        private string userName;
        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        private string password;
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        private int accountID;
        public int AccountID
        {
            get { return accountID; }
            set { accountID = value; }
        }

      

        private int channelType;
        public int ChannelType
        {
            get { return channelType; }
            set { channelType = value; }
        }

        private string channelID = "";
        public string ChannelID
        {
            get { return channelID; }
            set { channelID = value; }
        }



        private string newPassword = "";
        public string NewPassword
        {
            get { return newPassword; }
            set { newPassword = value; }
        }


        private string language = "ar";
        public string Language
        {
            get { return language; }
            set { language = value; }
        }

    }


  

    public class AccountResponse
    {

        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }


        private int code;
        public int Code
        {
            get { return code; }
            set { code = value; }
        }


        private int accountId;
        public int AccountId
        {
            get { return accountId; }
            set { accountId = value; }
        }


        private DateTime localDate;
        public DateTime LocalDate
        {
            get { return localDate; }
            set { localDate = value; }
        }


        private DateTime serverDate;
        public DateTime ServerDate
        {
            get { return serverDate; }
            set { serverDate = value; }
        }


        private string token;
        public string Token
        {
            get { return token; }
            set { token = value; }
        }

        private string accountName;
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }


        private int acountType;
        public int AcountType
        {
            get { return acountType; }
            set { acountType = value; }
        }

        private int Id;
        public int ID
        {
            get { return Id; }
            set { Id = value; }
        }


        private string serviceVersion;
        public string ServiceVersion
        {
            get { return serviceVersion; }
            set { serviceVersion = value; }
        }


        private string version;
        public string Version
        {
            get { return version; }
            set { version = value; }
        }

      
    }


    public class LoginData
    {
        public string Login { get; set; }
        public string SSN = "";
    }

}