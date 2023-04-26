using System;
using System.Collections.Generic;


namespace MomknServices.Models


{

    public class Authentication
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string AccountID { get; set; }
    }

    public class MainResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }

    }
    public class data
    {
        public string key { get; set; }
        public string value { get; set; }

        public string name { get; set; }
        public static data SetData(string _key, string _value)
        {
            data d = new Models.data();
            d.key = _key;
            d.value = _value;
            return d;
        }
        public static data SetData(string _key, string _value, string _name)
        {
            data d = new Models.data();
            d.key = _key;
            d.value = _value;
            d.name = _name;
            return d;
        }
    }

    public class CheckTransactionRes
    {
        private string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }
        private string transactionID;
        public string TransactionID
        {
            get { return transactionID; }
            set { transactionID = value; }
        }

        private string hostTransactionID;
        public string HostTransactionID
        {
            get { return hostTransactionID; }
            set { hostTransactionID = value; }
        }


        private string invoiceID;
        public string InvoiceID
        {
            get { return invoiceID; }
            set { invoiceID = value; }
        }

        private string refundTransactionID="";
        public string RefundTransactionID
        {
            get { return refundTransactionID; }
            set { refundTransactionID = value; }
        }

        private string refundDate="";
        public string RefundDate
        {
            get { return refundDate; }
            set { refundDate = value; }
        }


        private string serviceName = "";
        public string ServiceName
        {
            get { return serviceName; }
            set { serviceName = value; }
        }

        private string transactionDate = "";
        public string TransactionDate
        {
            get { return transactionDate; }
            set { transactionDate = value; }
        }

        private string pin = "";
        public string Pin
        {
            get { return pin; }
            set { pin = value; }
        }

        private string serial = "";
        public string Serial
        {
            get { return serial; }
            set { serial = value; }
        }

        private string billingAccount = "";
        public string BillingAccount
        {
            get { return billingAccount; }
            set { billingAccount = value; }
        }

        private decimal amount = 0;
        public decimal Amount
        {
            get { return amount; }
            set { amount = value; }
        }
    }

    public class CheckTransactionReq
    {
        //private string userName;
        //public string UserName
        //{
        //    get { return userName; }
        //    set { userName = value; }
        //}

        //private string password;
        //public string Password
        //{
        //    get { return password; }
        //    set { password = value; }
        //}
        //private string centerID;
        //public string CenterID
        //{
        //    get { return centerID; }
        //    set { centerID = value; }
        //}
        private string hostTransactionID="";
        public string HostTransactionID
        {
            get { return hostTransactionID; }
            set { hostTransactionID = value; }
        }

        private string invoiceID ;
        public string InvoiceID
        {
            get { return invoiceID; }
            set { invoiceID = value; }
        }
        private string language="ar";
        public string Language
        {
            get { return language; }
            set { language = value; }
        }



    }

    public class Packages
    {
        public string amount { get; set; }
        public string id { get; set; }
        public string name { get; set; }
     
    }

   
    public class Electricity
    {
       
        public string billNumber { get; set; }
      
        public string billRecId { get; set; }
      
        public string paymentRefInfo { get; set; }
   
        public string transactionId { get; set; }

    }

    public class ElectricityPayments
    {
       
        public string billingAcccount { get; set; }
        
        public string transactionId { get; set; }
       
        public string billerId { get; set; }
      
        public string billNumber { get; set; }
        public string billRecId { get; set; }
        public string paymentRefInfo { get; set; }

        public feesAmounts feesAmounts { get; set; }


        public List<paymentAmounts> paymentAmounts { get; set; }



    }

    public class MessageInfo
    {
        public int StateCode { get; set; }
        public string StateMessage { get; set; }
        public string MessageDetails { get; set; }
        public string Amount { get; set; }
        public string feesAmounts { get; set; }
        public string paymentAmounts { get; set; }
    }

    public class MessageInfoDetails
    {
        public int StateCode { get; set; }
        public string StateMessage { get; set; }
        public string MessageDetails { get; set; }
        public string Amount { get; set; }
        public string feesAmounts { get; set; }
        public string paymentAmounts { get; set; }
        public string request_id { get; set; }
    }

    public class ElectricityPaymentsMessageInfoDetails
    {
        public int StateCode { get; set; }
        public string StateMessage { get; set; }
        public string MessageDetails { get; set; }
        public string providerPaymentId { get; set; }
        public string CardData { get; set; }
        public string request_id { get; set; }
        public string Amount { get; set; }
        public string MomknPaymentId { get; set; }
    }

    public class SubscriptionChannelsPaymentsMessageInfoDetails
    {
        public int StateCode { get; set; }
        public string StateMessage { get; set; }
        public string MessageDetails { get; set; }
        public string providerPaymentId { get; set; }

        public string request_id { get; set; }
        public string Amount { get; set; }

    }


    public class AccountInformation
    {
       
        public string AccountName { get; set; }
        public string Address { get; set; }
       
    }



    public class MessageTopup
    {
        public int StateCode { get; set; }
        public string StateMessage { get; set; }
        public string MessageRequest { get; set; }
        public string MessageResponse { get; set; }

        public DateTime MessageRequestDate { get; set; }
        public DateTime MessageResponseDate { get; set; }

       
    }


    public class customerInfo
    {
        public string address { get; set; }
        public string arabicName { get; set; }
        public string englishName { get; set; }

        public string customerCode { get; set; }




    }
    public class customerInfoElectricityCard
    {

        public string customerName { get; set; }
        public string customerCode { get; set; }
        public string minAmount { get; set; }
        public string totalDeducts { get; set; }
        public string prepaidAmount { get; set; }
       
    }

    public class customerInfoSubscriptionChannels
    {
        public string address { get; set; }
        public string covergeEndDate { get; set; }
        public string custmerName { get; set; }
        public string programName { get; set; }
        public string remainingLateDuesAfterPay { get; set; }

    }


    public class customerInformation
    {
        public string collageName { get; set; }
        public string arabicName { get; set; }
        public string educationYear { get; set; }
        public string englishName { get; set; }
    }


    public class feesAmounts
    {
        public string amount { get; set; }
        public string currentCode { get; set; }
    }

    public class feesAmountslist
    {
        public feesAmounts feesAmounts;

    }
    //[Serializable]
    public class paymentAmounts
    {
        public string amount { get; set; }
        public string currentCode { get; set; }
        public string minAmount { get; set; }
        public string paymentMode { get; set; }
        public string sequence { get; set; }

        public string shortDescAR { get; set; }
        public string shortDescEN { get; set; }
    }


        public class paymentCardAmounts
    {
        public string amount { get; set; }
        public string currentCode { get; set; }
      
        public string sequence { get; set; }

    }

 
    public class paymentAmountslist
    {
        public paymentAmounts paymentAmounts;
    }

    public class Voucher 
    {
        public string network_id { get; set; }
        public string Service_ID { get; set; }
        public string Value { get; set; }
        public int Count { get; set; }
        public string HostTransactiontId = "0";

        public string Language = "ar";



    }

    public class Data
    {
        public string Item { get; set; }
        public string Value { get; set; }
    }


}
