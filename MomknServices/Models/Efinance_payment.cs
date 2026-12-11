

namespace MomknServices.Models
{
    public class Efinance_payment
    {



        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string Language = "ar";

        public string account_number { get; set; }

        public string Amount_val { get; set; }
        public string AccountName { get; set; }
        public string Address { get; set; }
        public string Due_Date { get; set; }
        public string Bills_Count { get; set; }
        public string ePay_Bill_Record_ID { get; set; }


        public string Bill_Number_val { get; set; }
        public string Default_Amount { get; set; }
        public string EFinance_Fees { get; set; }
        public string service_id { get; set; }
        public string request_id_inquiry { get; set; }
        public string paymentRefInfo { get; set; }
        public string billingAccount { get; set; }
        public string HostTransactionId = "0";




    }


    public class Efinance_paymentlast
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string Language = "ar";
        public string account_number { get; set; }

        public string Amount_val { get; set; }
        public string AccountName { get; set; }
        public string Address { get; set; }
        public string Due_Date { get; set; }
        public string Bills_Count { get; set; }
        public string ePay_Bill_Record_ID { get; set; }


        public string Bill_Number_val { get; set; }
        public string Default_Amount { get; set; }
        public string EFinance_Fees { get; set; }
        public string service_id { get; set; }
        public string request_id_inquiry { get; set; }
        public string paymentRefInfo { get; set; }
        public string billingAccount { get; set; }


        public string network_id { get; set; }
        public string mobile_no { get; set; }
        public string HostTransactionId = "0";



    }

    public class Efinance_Card_paymentlast
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string Language = "ar";

        public string EPay_Bill_Record_ID { get; set; }


        public string Bill_Number_val { get; set; }

        public string BillerID { get; set; }
        public string Request_id_inquiry { get; set; }
        public string PaymentRefInfo { get; set; }
        public string BillingAccount { get; set; }
        public string Mobile { get; set; }

        public string CardType { get; set; }
        public string HostTransactionId = "0";

        public string PaymentID { get; set; } // added by george
        public string EfinanceFees { get; set; } // added by george

        public string EfinancePaymentAmt { get; set; } // added by george

        public string PmtID { get; set; } // added by george
        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string AsyncRequestId { get; set; } // gas and water fawry
        public string CardData { get; set; } // gas and water fawry
        public string ClientIdentifier { get; set; } // fawry gas and water
        public string WaterCompany { get; set; } // fawry gas and water     
        public string MetaData { get; set; } // fawry gas and water
    }
    public class Efinance_Card_Inquiry_paymentlast
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }

        public string Language = "ar";

        public string Request_id_payment { get; set; }
        public string Request_id_inquiry { get; set; }
        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }


    }

    public class Efinance_SubscriptionChannels_paymentlast
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";

        public string BillingAccount { get; set; }
        public string Bill_Number_val { get; set; }

        public string EPay_Bill_Record_ID { get; set; }

        public string paymentRefInfo { get; set; }


        public string ServiceID { get; set; }
        public string Request_id_inquiry { get; set; }
        public string HostTransactionId = "0";
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string BillerTypeCode { get; set; }
        public string Mobile { get; set; }





    }

}