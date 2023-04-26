using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class InquiryInputParameterList
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public class TransactionInquiryData
    {
        public List<InquiryInputParameterList> input_parameter_list { get; set; }
        public int service_version { get; set; }
        public string account_number { get; set; }
        public int service_id { get; set; }
        public string external_id { get; set; }
    }

    public class TransactionInquiry
    {
        public string login { get; set; }
        public string password { get; set; }
        public string terminal_id { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public string language { get; set; }
        public TransactionInquiryData data { get; set; }
    }


}