using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class TransactionDetails
    {
        public string provider_name { get; set; }
        public string service_name { get; set; }
        public string customer_number { get; set; }
        public double amount { get; set; }
        public double total_amount { get; set; }
        public string date_time { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string provider_response_code { get; set; }
        public List<List<object>> details_list { get; set; }
    }

    public class TransactionDetailsData
    {
        public TransactionDetails transaction_details { get; set; }
    }

    public class TransactionDetailsRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public TransactionDetailsData data { get; set; }
    }


}