using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class AccountList
    {
        public string account_number { get; set; }
        public double deposit { get; set; }
        public int credit { get; set; }
        public string type { get; set; }
    }

    public class AccountListData
    {
        public List<AccountList> account_list { get; set; }
    }

    public class AccountListRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public AccountListData data { get; set; }
    }
}