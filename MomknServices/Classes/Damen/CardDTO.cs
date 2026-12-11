using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Classes.Damen.CardDTO
{
    public class CardDTO
    {
        public class Msg
        {
            public string UserMessage { get; set; }
            public string UserMessageAr { get; set; }
        }

        public class ProviderData
        {
        }

        public class Result
        {
            public UserServiceDataFileds userServiceDataFileds { get; set; }
            public string balance { get; set; }
            public string referance_id { get; set; }
            public string formatedReferance_id { get; set; }
            public string pool_name { get; set; }
            public ProviderData providerData { get; set; }
        }

        public class DamenCardResponseRoot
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
            public string pin_code { get; set; }
            public string pinCode { get; set; }
            public string serial_number { get; set; }
            public DateTime expire_date { get; set; }
        }
        public class DamenCardRequestRoot
        {
            public string ser_id { get; set; }
            public string request_type { get; set; }
            public string request_name { get; set; }
            public ServiceDataFileds serviceDataFileds { get; set; }
            public string entity_transaction_id { get; set; }
        }

        public class ServiceDataFileds
        {
            public int quantity { get; set; }
            public decimal amount { get; set; }
            public decimal service_charge { get; set; }
        }
    }
}