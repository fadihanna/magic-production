
namespace MomknServices.Models
{
    public class Efinance_model
    {

        //public string Usernm { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }

        public string Language = "ar";
        public string account_number { get; set; }
        public string service_id { get; set; }
        public string billRecId { get; set; }
        public string paymentRefInfo { get; set; }
        public string AccountName { get; set; }
        public string accountName { get; set; }
        public string Address { get; set; }
        public string Bill_Number_val { get; set; }
        public string billingAccount { get; set; }
        public string request_id_inquiry { get; set; }
        public string sequences { get; set; }



    }

    public class Efinance_Card_model
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string Language = "ar";
        public string BillerID { get; set; }
        public string BillingAccount { get; set; }
        public string CardType { get; set; }
        public string CardData { get; set; }

        public string CardIdentifier { get; set; }


    }
    public class Efinance_model_Partial_Amount
    {

        //public string Usernm { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }

        public string Language = "ar";
        public string account_number { get; set; }
        public string service_id { get; set; }
        public string billRecId { get; set; }
        public string paymentRefInfo { get; set; }
        public string AccountName { get; set; }

        public string Bill_Number_val { get; set; }
        public string billingAccount { get; set; }
        public string request_id_inquiry { get; set; }
        public string amount { get; set; }



    }
    public class Efinance_Card_Calculate_Fees_model
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string BillRecID { get; set; }
        public string Language = "ar";
        public string TransactionID { get; set; }
        public string Amount { get; set; }

        public string MinAmount { get; set; } // added by george

        public string MaxAmount { get; set; } // added by george


    }


    public class university_model
    {

        public string Usernm { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string account_number { get; set; }
        public string service_id { get; set; }
        public string billRecId { get; set; }
        public string paymentRefInfo { get; set; }
        public string AccountName { get; set; }
        public string educationYear { get; set; }
        public string Bill_Number_val { get; set; }
        public string billingAccount { get; set; }
        public string request_id_inquiry { get; set; }
        public string sequences { get; set; }



    }

    public class TopUpModel
    {

        public string Code { get; set; }
        public string Message { get; set; }
        public string request_id { get; set; }
        public string ProviderTransactionId { get; set; }
        public string TransactionId { get; set; }
        public string msg { get; set; }
        public string Response { get; set; }
        public string status_text { get; set; }
        public bool? Success { get; set; }
        public decimal? ServiceCharge { get; set; }


    }

    public class Efinance_SubscriptionChannels_model
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string ServiceID { get; set; }
        public string BillingAccount { get; set; }
        public string BillType { get; set; }


    }


    public class Efinance_SubscriptionChannels_Calculate_Fees_model
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string PaymentAmounts { get; set; }
        public string TransactionID { get; set; }



    }

}