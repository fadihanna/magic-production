using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Classes.Damen
{
    public class DamenInquiryDTO
    {
        public class DamenInquiryRequestRootDTO
        {
            public string ser_id { get; set; }
            public string request_type { get; set; }
            public string request_name { get; set; }
            public ServiceDataFileds serviceDataFileds { get; set; }
        }
        public class ServiceDataFileds
        {
            public string customer_number { get; set; }
            public string NATIONALID { get; set; }
            public string NationalID { get; set; }

        }



        public class Msg
        {
            public string UserMessage { get; set; }
            public string UserMessageAr { get; set; }
        }

        public class Result
        {
            public UserServiceDataFileds userServiceDataFileds { get; set; }
            public string inquire_id { get; set; }
        }

        public class DamenInquiryResponseRootDTO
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
            [JsonProperty("info_text")]
            public string info_text { get; set; }

            [JsonProperty("TotalAmtDue")]
            public double TotalAmtDue { get; set; }

            [JsonProperty("billIssueDate")]
            public string billIssueDate { get; set; }

            [JsonProperty("billing_amount")]
            public double billing_amount { get; set; }

            [JsonProperty("CLIENTNAME")]
            public string CLIENTNAME { get; set; }

            [JsonProperty("clientName")]
            public string clientName { get; set; }

            [JsonProperty("NATIONALID")]
            public string NATIONALID { get; set; }

            [JsonProperty("NationalID")]
            public string NationalID { get; set; }

            [JsonProperty("DUEDATE")]
            public DateTime DUEDATE { get; set; }

            [JsonProperty("dueDate")]
            public string dueDate { get; set; }

            [JsonProperty("PELANTIES")]
            public int PELANETIES { get; set; }

            [JsonProperty("paneltyAmount")]
            public string paneltyAmount { get; set; }

            [JsonProperty("NEXTMONTHLYDUEDATE")]
            public DateTime NEXTMONTHLYDUEDATE { get; set; }

            [JsonProperty("CUSTOMERDUEAMOUNT")]
            public int CUSTOMERDUEAMOUNT { get; set; }

            [JsonProperty("TOTALOUTSTANDING")]
            public int TOTALOUTSTANDING { get; set; }

            [JsonProperty("PAIDAMOUNT")]
            public int PAIDAMOUNT { get; set; }

            [JsonProperty("NUMBEROFREMAININGINSTALLMENTS")]
            public int NUMBEROFREMAININGINSTALLMENTS { get; set; }

            [JsonProperty("NEXTMONTHLYDUEINSTALLMENT")]
            public int NEXTMONTHLYDUEINSTALLMENT { get; set; }

            [JsonProperty("PRIMIUM_NO")]
            public int PRIMIUM_NO { get; set; }

            [JsonProperty("current_amount")]
            public double current_amount { get; set; }

            [JsonProperty("amount")]
            public string amount { get; set; }
            [JsonProperty("customer_info")]
            public string customer_info { get; set; }
            
            public string dueInstallmentAmount { get; set; }
            public string dueInstallmentDate { get; set; }
            public string penaltyAmount { get; set; }
            public string outstandingAmount { get; set; }
            public string paidAmount { get; set; }
            public string maxPayAmount { get; set; }
            public string minPayAmount { get; set; }
        }


    }
}
