
namespace MomknServices.Models
{
    public class Centers
    {


        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

       

       

        private string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }


        private string status;
        public string Status
        {
            get { return status; }
            set { status = value; }
        }
       

       
    }

    public class UserRequest
    {

        public string ChannelId = "";
        private string centerName;
        public string CenterName
        {

            get { return centerName; }
            set { centerName = value; }
        }

        private string mobile;
        public string Mobile
        {

            get { return mobile; }
            set { mobile = value; }
        }


        private int ssn;
        public int SSN
        {

            get { return ssn; }
            set { ssn = value; }
        }



        private string city;
        public string City
        {

            get { return city; }
            set { city = value; }
        }


        private string address;
        public string Address
        {

            get { return address; }
            set { address = value; }
        }
     
    }

    public class UserRequestSMS
    {

        public string ChannelId = "";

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

        private string otp;
        public string OTP
        {
            get { return otp; }
            set { otp = value; }
        }

        private string id;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

    }


    public class UserRequestOTP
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

        private string otp="0";
        public string OTP
        {
            get { return otp; }
            set { otp = value; }
        }

        private string id;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        private string channelID ;
        public string ChannelID
        {
            get { return channelID; }
            set { channelID = value; }
        }

        private int channelType;
        public int ChannelType
        {
            get { return channelType; }
            set { channelType = value; }
        }

        private string language = "ar";
        public string Language
        {
            get { return language; }
            set { language = value; }
        }
    }

    public class UserResponsetOTP
    {

        private int Id;
        public int ID
        {
            get { return Id; }
            set { Id = value; }
        }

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


        private string status;
        public string Status
        {
            get { return status; }
            set { status = value; }
        }


        private string token;
        public string Token
        {
            get { return token; }
            set { token = value; }
        }
    }
}