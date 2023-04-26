

namespace MomknServices.Models
{
    public class VersionAction
    {
        private string application_name;
        public string Application_name
        {
            get { return application_name; }
            set { application_name = value; }
        }


        private string versionNumber;
        public string VersionNumber
        {
            get { return versionNumber; }
            set { versionNumber = value; }
        }

        private int code;
        public int Code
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

       
    }


    public class VersionRequest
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


        private int id;
        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        private int version=0;
        public int Version
        {
            get { return version; }
            set { version = value; }
        }
        private string language = "ar";
        public string Language
        {
            get { return language; }
            set { language = value; }
        }
    }
}