using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Classes.Damen
{
    public class PamentGenericDTO
    {
        public class DamenPaymentRequestRootDTO
        {
            public string ser_id { get; set; }
            public string request_type { get; set; }
            public string request_name { get; set; }
            public Dictionary<string, string> serviceDataFileds { get; set; }
            public string inquire_id { get; set; }
            public string entity_transaction_id { get; set; }
        }

        public class Msg
        {
            public string UserMessage { get; set; }
            public string UserMessageAr { get; set; }
        }

        public class Result
        {
            public Dictionary<string, string> userServiceDataFileds { get; set; }
            public string balance { get; set; }
            public string referance_id { get; set; }
            public string formatedReferance_id { get; set; }
            public string inquire_id { get; set; }
        }

        public class DamenPaymentResponseRootDTO
        {
            public Result result { get; set; }
            public Status status { get; set; }
        }

        public class Status
        {
            public string level { get; set; }
            public string code { get; set; }
            public Msg msg { get; set; }
        }
    }
}