using MomknServices.DBLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Xml.Serialization;


namespace MomkenService.Models.TamweelyResponse
{

    public class AccountId
    {
        public string billingAcct { get; set; }
        public string billerId { get; set; }
    }

    public class Status
    {
        public string statusCode { get; set; }
        public string shortDesc { get; set; }
    }

    public class RangeInfo
    {
        public string minAmt { get; set; }
        public string maxAmt { get; set; }
    }

    public class DisplayLabel
    {
        public string languagePref { get; set; }
        public string text { get; set; }
    }

    public class Msg
    {
        public string languagePref { get; set; }
        public string text { get; set; }
    }

    public class ShortDesc
    {
        public string languagePref { get; set; }
        public string text { get; set; }
    }

    public class CurAmt
    {
        public string sequence { get; set; }
        public string originalAmt { get; set; }
        public string amtDue { get; set; }
        public string curCode { get; set; }
        public string exactPmt { get; set; }
        public string pymtMode { get; set; }
        public RangeInfo rangeInfo { get; set; }
        public List<ShortDesc> shortDesc { get; set; }
        public string settleAccCode { get; set; }
    }

    public class BillInfo
    {
        public string billCategory { get; set; }
        public string serviceType { get; set; }
        public string billNumber { get; set; }
        public AccountId accountId { get; set; }
        public List<CurAmt> curAmt { get; set; }
        public DateTime dueDt { get; set; }
        public object openDt { get; set; }
        public string billRefInfo { get; set; }
    }

    public class BillRec
    {
        public string billUploadStatusCode { get; set; }
        public string billPresentmentStatusCode { get; set; }
        public List<DisplayLabel> displayLabel { get; set; }
        public List<Msg> msg { get; set; }
        public string ePayBillRecID { get; set; }
        public BillInfo billInfo { get; set; }
    }

    public class BillInqRs
    {
        public string recCount { get; set; }
        public BillRec billRec { get; set; }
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

    public class BankSvcRs
    {
        public Status status { get; set; }
        public string rqUID { get; set; }
        public BillInqRs billInqRs { get; set; }
    }

    public class Root
    {
        public SignonRq signonRq { get; set; }
        public BankSvcRs bankSvcRs { get; set; }
    }

    // end george

}
namespace MomknServices.Models.EfinancePay
{
    public class Values
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class AdditionInfo
    {
        public Values Values { get; set; }
    }
    // using System.Xml.Serialization;
    // XmlSerializer serializer = new XmlSerializer(typeof(EFBPS));
    // using (StringReader reader = new StringReader(xml))
    // {
    //    var test = (EFBPS)serializer.Deserialize(reader);
    // }

    [XmlRoot(ElementName = "SignonProfile")]
    public class SignonProfile
    {

        [XmlElement(ElementName = "Sender")]
        public string Sender { get; set; }

        [XmlElement(ElementName = "Receiver")]
        public int Receiver { get; set; }

        [XmlElement(ElementName = "MsgCode")]
        public string MsgCode { get; set; }
    }

    [XmlRoot(ElementName = "SignonRq")]
    public class SignonRq
    {

        [XmlElement(ElementName = "ClientDt")]
        public DateTime ClientDt { get; set; }

        [XmlElement(ElementName = "LanguagePref")]
        public string LanguagePref { get; set; }

        [XmlElement(ElementName = "SignonProfile")]
        public SignonProfile SignonProfile { get; set; }
    }

    [XmlRoot(ElementName = "Status")]
    public class Status
    {

        [XmlElement(ElementName = "StatusCode")]
        public int StatusCode { get; set; }

        [XmlElement(ElementName = "ShortDesc")]
        public string ShortDesc { get; set; }
    }

    [XmlRoot(ElementName = "PmtTransId")]
    public class PmtTransId
    {

        [XmlElement(ElementName = "PmtId")]
        public string PmtId { get; set; }

        [XmlElement(ElementName = "PmtIdType")]
        public string PmtIdType { get; set; }
    }

    [XmlRoot(ElementName = "PmtRecAdviceStatus")]
    public class PmtRecAdviceStatus
    {

        [XmlElement(ElementName = "PmtTransId")]
        public PmtTransId PmtTransId { get; set; }

        [XmlElement(ElementName = "SettlDt")]
        public DateTime SettlDt { get; set; }
    }

    [XmlRoot(ElementName = "PmtAdviceRs")]
    public class PmtAdviceRs
    {

        [XmlElement(ElementName = "PmtRecAdviceStatus")]
        public PmtRecAdviceStatus PmtRecAdviceStatus { get; set; }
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

    [XmlRoot(ElementName = "EFBPS")]
    public class EFBPS
    {

        [XmlElement(ElementName = "SignonRq")]
        public SignonRq SignonRq { get; set; }

        [XmlElement(ElementName = "BankSvcRs")]
        public BankSvcRs BankSvcRs { get; set; }
    }


}
namespace MomknServices.Models.EfinanceFees
{ // using System.Xml.Serialization;
  // XmlSerializer serializer = new XmlSerializer(typeof(EFBPS));
  // using (StringReader reader = new StringReader(xml))
  // {
  //    var test = (EFBPS)serializer.Deserialize(reader);
  // }

    [XmlRoot(ElementName = "SignonProfile")]
    public class SignonProfile
    {

        [XmlElement(ElementName = "Sender")]
        public string Sender { get; set; }

        [XmlElement(ElementName = "Receiver")]
        public int Receiver { get; set; }

        [XmlElement(ElementName = "MsgCode")]
        public string MsgCode { get; set; }
    }

    [XmlRoot(ElementName = "SignonRq")]
    public class SignonRq
    {

        [XmlElement(ElementName = "ClientDt")]
        public DateTime ClientDt { get; set; }

        [XmlElement(ElementName = "LanguagePref")]
        public string LanguagePref { get; set; }

        [XmlElement(ElementName = "SignonProfile")]
        public SignonProfile SignonProfile { get; set; }
    }

    [XmlRoot(ElementName = "Status")]
    public class Status
    {

        [XmlElement(ElementName = "StatusCode")]
        public int StatusCode { get; set; }

        [XmlElement(ElementName = "ShortDesc")]
        public string ShortDesc { get; set; }
    }

    [XmlRoot(ElementName = "FeesAmt")]
    public class FeesAmt
    {

        [XmlElement(ElementName = "Amt")]
        public string Amt { get; set; }

        [XmlElement(ElementName = "CurCode")]
        public int CurCode { get; set; }
    }

    [XmlRoot(ElementName = "FeeInqRs")]
    public class FeeInqRs
    {

        [XmlElement(ElementName = "EPayBillRecID")]
        public string EPayBillRecID { get; set; }

        [XmlElement(ElementName = "FeesAmt")]
        public FeesAmt FeesAmt { get; set; }
    }

    [XmlRoot(ElementName = "BankSvcRs")]
    public class BankSvcRs
    {

        [XmlElement(ElementName = "Status")]
        public Status Status { get; set; }

        [XmlElement(ElementName = "RqUID")]
        public string RqUID { get; set; }

        [XmlElement(ElementName = "FeeInqRs")]
        public FeeInqRs FeeInqRs { get; set; }
    }

    [XmlRoot(ElementName = "EFBPS")]
    public class EFBPS
    {

        [XmlElement(ElementName = "SignonRq")]
        public SignonRq SignonRq { get; set; }

        [XmlElement(ElementName = "BankSvcRs")]
        public BankSvcRs BankSvcRs { get; set; }
    }

}
namespace MomknServices.Models.Efinance
{ // using System.Xml.Serialization;
  // XmlSerializer serializer = new XmlSerializer(typeof(EFBPS));
  // using (StringReader reader = new StringReader(xml))
  // {
  //    var test = (EFBPS)serializer.Deserialize(reader);
  // }

    [XmlRoot(ElementName = "SignonProfile")]
    public class SignonProfile
    {

        [XmlElement(ElementName = "Sender")]
        public string Sender { get; set; }

        [XmlElement(ElementName = "Receiver")]
        public string Receiver { get; set; }

        [XmlElement(ElementName = "MsgCode")]
        public string MsgCode { get; set; }
    }

    [XmlRoot(ElementName = "SignonRq")]
    public class SignonRq
    {

        [XmlElement(ElementName = "ClientDt")]
        public DateTime ClientDt { get; set; }

        [XmlElement(ElementName = "LanguagePref")]
        public string LanguagePref { get; set; }

        [XmlElement(ElementName = "SignonProfile")]
        public SignonProfile SignonProfile { get; set; }
    }

    [XmlRoot(ElementName = "Status")]
    public class Status
    {

        [XmlElement(ElementName = "StatusCode")]
        public int StatusCode { get; set; }

        [XmlElement(ElementName = "ShortDesc")]
        public string ShortDesc { get; set; }
    }

    [XmlRoot(ElementName = "DisplayLabel")]
    public class DisplayLabel
    {

        [XmlElement(ElementName = "LanguagePref")]
        public string LanguagePref { get; set; }

        [XmlElement(ElementName = "Text")]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "Msg")]
    public class Msg
    {

        [XmlElement(ElementName = "LanguagePref")]
        public string LanguagePref { get; set; }

        [XmlElement(ElementName = "Text")]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "AccountId")]
    public class AccountId
    {

        [XmlElement(ElementName = "BillingAcct")]
        public string BillingAcct { get; set; }

        [XmlElement(ElementName = "BillerId")]
        public string BillerId { get; set; }
    }

    [XmlRoot(ElementName = "RangeInfo")]
    public class RangeInfo
    {

        [XmlElement(ElementName = "MinAmt")]
        public string MinAmt { get; set; }

        [XmlElement(ElementName = "MaxAmt")]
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

    [XmlRoot(ElementName = "CurAmt")]
    public class CurAmt
    {

        [XmlElement(ElementName = "Sequence")]
        public int Sequence { get; set; }

        [XmlElement(ElementName = "OriginalAmt")]
        public string OriginalAmt { get; set; }

        [XmlElement(ElementName = "AmtDue")]
        public string AmtDue { get; set; }

        [XmlElement(ElementName = "CurCode")]
        public int CurCode { get; set; }

        [XmlElement(ElementName = "ExactPmt")]
        public bool ExactPmt { get; set; }

        [XmlElement(ElementName = "PymtMode")]
        public string PymtMode { get; set; }

        [XmlElement(ElementName = "RangeInfo")]
        public RangeInfo RangeInfo { get; set; }

        [XmlElement(ElementName = "ShortDesc")]
        public List<ShortDesc> ShortDesc { get; set; }

        [XmlElement(ElementName = "SettleAccCode")]
        public string SettleAccCode { get; set; }
    }

    [XmlRoot(ElementName = "BillInfo")]
    public class BillInfo
    {

        [XmlElement(ElementName = "BillCategory")]
        public string BillCategory { get; set; }

        [XmlElement(ElementName = "ServiceType")]
        public string ServiceType { get; set; }

        [XmlElement(ElementName = "BillNumber")]
        public string BillNumber { get; set; }

        [XmlElement(ElementName = "AccountId")]
        public AccountId AccountId { get; set; }

        [XmlElement(ElementName = "CurAmt")]
        public List<CurAmt> CurAmt { get; set; }

        [XmlElement(ElementName = "DueDt")]
        public DateTime DueDt { get; set; }

        [XmlElement(ElementName = "BillRefInfo")]
        public string BillRefInfo { get; set; }
    }

    [XmlRoot(ElementName = "BillRec")]
    public class BillRec
    {

        [XmlElement(ElementName = "BillUploadStatusCode")]
        public string BillUploadStatusCode { get; set; }

        [XmlElement(ElementName = "BillPresentmentStatusCode")]
        public string BillPresentmentStatusCode { get; set; }

        [XmlElement(ElementName = "DisplayLabel")]
        public List<DisplayLabel> DisplayLabel { get; set; }

        [XmlElement(ElementName = "Msg")]
        public List<Msg> Msg { get; set; }

        [XmlElement(ElementName = "EPayBillRecID")]
        public string EPayBillRecID { get; set; }

        [XmlElement(ElementName = "BillInfo")]
        public BillInfo BillInfo { get; set; }
    }

    [XmlRoot(ElementName = "BillInqRs")]
    public class BillInqRs
    {

        [XmlElement(ElementName = "RecCount")]
        public int RecCount { get; set; }

        [XmlElement(ElementName = "BillRec")]
        public BillRec BillRec { get; set; }
    }

    [XmlRoot(ElementName = "BankSvcRs")]
    public class BankSvcRs
    {

        [XmlElement(ElementName = "Status")]
        public Status Status { get; set; }

        [XmlElement(ElementName = "RqUID")]
        public string RqUID { get; set; }

        [XmlElement(ElementName = "BillInqRs")]
        public BillInqRs BillInqRs { get; set; }
    }

    [XmlRoot(ElementName = "EFBPS")]
    public class EFBPS
    {

        [XmlElement(ElementName = "SignonRq")]
        public SignonRq SignonRq { get; set; }

        [XmlElement(ElementName = "BankSvcRs")]
        public BankSvcRs BankSvcRs { get; set; }
    }

}
namespace MomknServices.Models
{
    public class PaymentRequest
    {
        public string Language = "ar";

        public string Version { get; set; }

        public string ServiceListVersion { get; set; }
        public string BrnString { get; set; }
        public int Brn { get; set; }
        public string BillingAccount { get; set; }
        public decimal Amount { get; set; }

        public string HostTransactionId = "0";
        public DateTime localDate { get; set; }

        public PaymentRequest()
        {
            Data = new List<data>();
        }

        public List<data> Data { get; set; }
    }

    public class SIPayRes
    {

        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        private string invoice_num = "";
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message = "";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        public string ProviderFooter { get; set; }

        private string addedTime = DateTime.Now.ToString();
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }



        private string balanceNow = "";
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }



        private string totalwithaddedMoney;
        public string TotalWithAddedMoney
        {
            get { return totalwithaddedMoney; }
            set { totalwithaddedMoney = value; }
        }

        private string total_Amount;
        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }



        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string providerTransactionID;
        public string ProviderTransactionID
        {
            get { return providerTransactionID; }
            set { providerTransactionID = value; }
        }



        private string providerPaymentID;
        public string ProviderPaymentID
        {
            get { return providerPaymentID; }
            set { providerPaymentID = value; }
        }

        private string description;
        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        private string billingAccount;
        public string BillingAccount
        {
            get { return billingAccount; }
            set { billingAccount = value; }
        }
    }
    public class PayAmt
    {
        public string Sequence { get; set; }
        public string Amt { get; set; }
        public string CurCode { get; set; }
    }
}

namespace MomkenService.Models.ChamberPayment
{

    public class AdditionInfo
    {
        public Values Values { get; set; }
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

    public class EFBPS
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