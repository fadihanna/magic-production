using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Classes.Damen
{
    public class DamenPaymentDTO
    {
        public class DamenPaymentRequestRootDTO
        {
            public string ser_id { get; set; }
            public string request_type { get; set; }
            public string request_name { get; set; }
            public ServiceDataFileds serviceDataFileds { get; set; }
            public string inquire_id { get; set; }
            public string entity_transaction_id { get; set; }
        }
        public class ServiceDataFileds
        {
            public string customer_number { get; set; }
            public double amount { get; set; }
            public double service_charge { get; set; }
            public double extra_fees { get; set; }
            public string NATIONALID { get; set; }
            public string phone { get; set; }
            public string NationalID { get; set; }


        }


        public class Msg
        {
            public string UserMessage { get; set; }
            public string UserMessageAr { get; set; }
        }


        // Response
        public class Result
        {
            public UserServiceDataFileds userServiceDataFileds { get; set; }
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

        public class UserServiceDataFileds
        {
        }
    }
}