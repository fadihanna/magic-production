using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class TransactionInputParameterList
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public class TransactionPaymentData
    {
        public List<TransactionInputParameterList> input_parameter_list { get; set; }
        public int service_version { get; set; }
        public string account_number { get; set; }
        public int service_id { get; set; }
        public string external_id { get; set; }
        public double amount { get; set; }
        public double service_charge { get; set; }
        public double total_amount { get; set; }
    }

    public class TransactionPayment
    {
        public string login { get; set; }
        public string password { get; set; }
        public string terminal_id { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public string language { get; set; }
        public TransactionPaymentData data { get; set; }
    }
}