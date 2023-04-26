using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class BeeTransaction
    {
        public string transaction_id { get; set; }
        public string customer_number { get; set; }
        public double amount { get; set; }
        public string date { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
    }

    public class TransactionData
    {
        public BeeTransaction transaction { get; set; }
    }

    public class TransactionRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public TransactionData data { get; set; }
    }


}