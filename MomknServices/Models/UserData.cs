using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class UserData
    {
        private string userName;
        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }

        private string accountID;
        public string AccountID
        {
            get { return accountID; }
            set { accountID = value; }
        }

        private string channelIdentifier;

        public string ChannelIdentifier
        {
            get { return channelIdentifier; }
            set { channelIdentifier = value; }
        }


        private string userId;

        public string UserId
        {
            get { return userId; }
            set { userId = value; }
        }


        public UserData GetLoginUser(HttpRequest req)
        {

            IEnumerable<string> headerValues = req.Headers.GetValues("LoginedUser");
            String LoginedUser = headerValues.FirstOrDefault();
            string[] words = LoginedUser.Split('|');
           
            this.UserName = words[0];
            this.AccountID = words[1];
            this.ChannelIdentifier = words[2];
            this.UserId= words[3];
            return this;
        }

    }
}