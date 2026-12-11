using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class TEDataInquiryResponse
    {
        public string TransactionId { get; set; }
        public string returnCode { get; set; }
        public string returnMessage { get; set; }
        public string invoiceTotal { get; set; }
        public string accountName { get; set; }
        public string phoneNumber { get; set; }
        public string message { get; set; }
        public string period { get; set; }
        public string lastActiveADSLExpiryDate { get; set; }
        public string newExpiryDateAfterRenewal { get; set; }
        public string invoice_num { get; set; }
        public string brn { get; set; }
        public string Tele_code { get; set; }
        public string Tele_number { get; set; }
        public string totalWithAddedMoney { get; set; }
        public string addedmoney { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string Request_id { get; set; }
        public int ServId { get; set; }


    }
}