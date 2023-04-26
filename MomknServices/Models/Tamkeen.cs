using System;


namespace MomknServices.Models
{
    public class Tamkeen
    {

    }

    class InquiryLoan
    {

        public string billingAcccount { get; set; }
        public string transactionId { get; set; }
        public string cardType { get; set; }
        public string billerId { get; set; }
        public string cardData { get; set; }
    }


    class PaymentLoan
    {
        public string billingAccount { get; set; }
        public decimal amount { get; set; }

        public string requestID { get; set; }
        public string userName { get; set; }
        public string password { get; set; }

        public string accountNumber { get; set; }
        

    }
}