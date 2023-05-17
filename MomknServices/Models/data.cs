using MomknServices.Models.Efinance;
using MomknServices.Models.EfinancePay;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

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

        private string refundTransactionID = "";
        public string RefundTransactionID
        {
            get { return refundTransactionID; }
            set { refundTransactionID = value; }
        }

        private string refundDate = "";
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
        private string hostTransactionID = "";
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
        private string language = "ar";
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

    namespace MomknServices.Models.EfinancePrepaidCard
    {
        // [XmlRoot(ElementName = "EFBPS")]
        public class EFBPSResponse
        {
            public Efinance.SignonRq SignonRq { get; set; }
            public BankSvcRs BankSvcRs { get; set; }
        }


        // [XmlRoot(ElementName = "Status")]
        public class Status
        {
            public string StatusCode { get; set; }
            public string ShortDesc { get; set; }
        }

        // [XmlRoot(ElementName = "DisplayLabel")]
        public class DisplayLabel
        {
            public string LanguagePref { get; set; }
            public string Text { get; set; }
        }


        //  [XmlRoot(ElementName = "Msg")]
        public class Msg
        {
            public string LanguagePref { get; set; }
            public string Text { get; set; }
        }


        public class RangeInfo
        {
            public string MinAmt { get; set; }
            public string MaxAmt { get; set; }
        }

        [XmlRoot(ElementName = "ShortDesc")]
        public class ShortDesc
        {
            [XmlElement(ElementName = "LanguagePref")]
            public string LanguagePref { get; set; }
            [XmlElement(ElementName = "Text")]
            public string Text { get; set; }
        }

        public class CurAmt
        {
            public string Sequence { get; set; }
            public string OriginalAmt { get; set; }
            public string AmtDue { get; set; }
            public string CurCode { get; set; }
            public string ExactPmt { get; set; }
            public string PymtMode { get; set; }
            public RangeInfo RangeInfo { get; set; }
            public List<ShortDesc> ShortDesc { get; set; }
            public string SettleAccCode { get; set; }
        }

        public class BillInfo
        {
            public string BillCategory { get; set; }
            public string ServiceType { get; set; }
            public string BillNumber { get; set; }
            public AccountId AccountId { get; set; }
            public CurAmt CurAmt { get; set; }
            public string DueDt { get; set; }
            public string BillRefInfo { get; set; }
        }

        public class BillRec
        {
            public string BillUploadStatusCode { get; set; }
            public string BillPresentmentStatusCode { get; set; }
            public List<DisplayLabel> DisplayLabel { get; set; }
            public List<Msg> Msg { get; set; }
            public string EPayBillRecID { get; set; }
            public BillInfo BillInfo { get; set; }
        }

        public class BillInqRs
        {
            public string RecCount { get; set; }
            public BillRec BillRec { get; set; }
        }

        public class BankSvcRs
        {
            public Status Status { get; set; }
            public string RqUID { get; set; }
            public BillInqRs BillInqRs { get; set; }
        }
    }


    namespace MomknServices.Models.EfinancePrepaidCardFees // fees
    {
        public class SignonProfileResponse
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
        }

        public class SignonRqResponse
        {
            [XmlElement(ElementName = "ClientDt")]
            public string ClientDt { get; set; }
            [XmlElement(ElementName = "LanguagePref")]
            public string LanguagePref { get; set; }
            [XmlElement(ElementName = "SignonProfile")]
            public EfinanceFees.SignonProfile SignonProfile { get; set; }
        }

        public class Status
        {
            public string StatusCode { get; set; }
            public string ShortDesc { get; set; }
        }

        public class FeesAmt
        {
            public string Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class FeeInqRs
        {
            public string EPayBillRecID { get; set; }
            public FeesAmt FeesAmt { get; set; }
        }

        public class BankSvcRs
        {
            public Status Status { get; set; }
            public string RqUID { get; set; }
            public FeeInqRs FeeInqRs { get; set; }
        }

        public class EFBPSResponse
        {
            public SignonRqResponse SignonRq { get; set; }
            public BankSvcRs BankSvcRs { get; set; }
        }

    }

    namespace MomkenService.Models.Payment
    {

        // response 

        [XmlRoot(ElementName = "EFBPS")]
        public class EFBPSResponse
        {
            [XmlElement(ElementName = "SignonRq")]
            public EfinancePay.SignonRq SignonRq { get; set; }
            [XmlElement(ElementName = "BankSvcRs")]
            public BankSvcRs BankSvcRs { get; set; }
        }


        [XmlRoot(ElementName = "Status")]
        public class Status
        {
            [XmlElement(ElementName = "StatusCode")]
            public string StatusCode { get; set; }
            [XmlElement(ElementName = "ShortDesc")]
            public string ShortDesc { get; set; }
        }



        [XmlRoot(ElementName = "PmtRecAdviceStatus")]
        public class PmtRecAdviceStatus
        {
            [XmlElement(ElementName = "PmtTransId")]
            public PmtTransId PmtTransId { get; set; }
        }

        [XmlRoot(ElementName = "Values")]
        public class Values
        {
            [XmlElement(ElementName = "Key")]
            public string Key { get; set; }
            [XmlElement(ElementName = "Value")]
            public string Value { get; set; }
        }

        [XmlRoot(ElementName = "AdditionInfo")]
        public class AdditionInfo
        {
            [XmlElement(ElementName = "Values")]
            public List<Values> Values { get; set; }
        }

        [XmlRoot(ElementName = "PmtAdviceRs")]
        public class PmtAdviceRs
        {
            [XmlElement(ElementName = "PmtRecAdviceStatus")]
            public PmtRecAdviceStatus PmtRecAdviceStatus { get; set; }
            [XmlElement(ElementName = "AdditionInfo")]
            public AdditionInfo AdditionInfo { get; set; }
        }

        [XmlRoot(ElementName = "BankSvcRs")]
        public class BankSvcRs
        {
            [XmlElement(ElementName = "Status")]
            public Status Status { get; set; }
            [XmlElement(ElementName = "RqUID")]
            public string RqUID { get; set; }
            [XmlElement(ElementName = "PmtAdviceRs")]
            public PmtAdviceRs PmtAdviceRs { get; set; }
        }
    }

    namespace MomkenService.Models.GasPayment
    {

        public class AdditionInfo
        {
            public Values values { get; set; }
        }

        public class BankSvcRs
        {
            public Status status { get; set; }
            public string rqUID { get; set; }
            public PmtAdviceRs pmtAdviceRs { get; set; }
        }

        public class PmtAdviceRs
        {
            public PmtRecAdviceStatus pmtRecAdviceStatus { get; set; }
            public AdditionInfo additionInfo { get; set; }
        }

        public class PmtRecAdviceStatus
        {
            public PmtTransId pmtTransId { get; set; }
        }

        public class PmtTransId
        {
            public string pmtId { get; set; }
            public string pmtIdType { get; set; }
        }

        public class Root
        {
            public SignonRq signonRq { get; set; }
            public BankSvcRs bankSvcRs { get; set; }
        }

        public class SignonProfile
        {
            public string sender { get; set; }
            public string receiver { get; set; }
            public string msgCode { get; set; }
        }

        public class SignonRq
        {
            public DateTime clientDt { get; set; }
            public string languagePref { get; set; }
            public SignonProfile signonProfile { get; set; }
        }

        public class Status
        {
            public string statusCode { get; set; }
            public string shortDesc { get; set; }
        }

        public class Values
        {
            public string key { get; set; }
            public string value { get; set; }
        }


    }

    namespace MomkenService.Models.Cancel
    {

        // response 

        [XmlRoot(ElementName = "EFBPS")]
        public class EFBPSResponse
        {
            [XmlElement(ElementName = "SignonRq")]
            public EfinancePay.SignonRq SignonRq { get; set; }
            [XmlElement(ElementName = "BankSvcRs")]
            public BankSvcRs BankSvcRs { get; set; }
        }

        [XmlRoot(ElementName = "Status")]
        public class Status
        {
            [XmlElement(ElementName = "StatusCode")]
            public int StatusCode { get; set; }
            [XmlElement(ElementName = "ShortDesc")]
            public string ShortDesc { get; set; }
        }

        [XmlRoot(ElementName = "BankSvcRs")]
        public class BankSvcRs
        {
            [XmlElement(ElementName = "Status")]
            public Status Status { get; set; }
            [XmlElement(ElementName = "RqUID")]
            public string RqUID { get; set; }
        }






    }

    namespace MomknServices.Models.GasPay
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class AdditionInfo
        {
            public List<Values> Values { get; set; }
        }

        public class BankSvcRs
        {
            public Status Status { get; set; }
            public string RqUID { get; set; }
            public PmtAdviceRs PmtAdviceRs { get; set; }
        }

        public class PmtAdviceRs
        {
            public PmtRecAdviceStatus PmtRecAdviceStatus { get; set; }
            public AdditionInfo AdditionInfo { get; set; }
        }

        public class PmtRecAdviceStatus
        {
            public PmtTransId PmtTransId { get; set; }
        }

        public class PmtTransId
        {
            public string PmtId { get; set; }
            public string PmtIdType { get; set; }
        }

        public class Root
        {
            public SignonRq SignonRq { get; set; }
            public BankSvcRs BankSvcRs { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
        }

        public class SignonRq
        {
            public DateTime ClientDt { get; set; }
            public string LanguagePref { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }

        public class Status
        {
            public string StatusCode { get; set; }
            public string ShortDesc { get; set; }
        }

        public class Values
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }
    }
}





