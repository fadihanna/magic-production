using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace MomknServices.Models
{


    public class khadamatyInquiryResponse
    {
        public int ServiceId { get; set; }
        public int StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public string BillerStatus { get; set; }
        public decimal Amount { get; set; }
        public decimal Fees { get; set; }
        public string BillRefNumber { get; set; }
        public string AsyncRqUID { get; set; }
        public string ExtraBillInfo { get; set; }
        public List<PaymentRange> PaymentRange { get; set; }
        public List<BillInfo> BillInfo { get; set; }

    }
    public class PaymentRange
    {
        public decimal MaxAmt { get; set; }
        public decimal MinAmt { get; set; }
    }
    public class KhadamatyPaymentRequest
    {
        [JsonIgnore]
        public Auth Auth { get; set; }
        public int ServiceId { get; set; }
        public string SenderTrans { get; set; }
        public decimal Amount { get; set; }
        public string ServiceCount { get; set; }
        public string Fees { get; set; }
        public string Pin { get; set; }
        public string BillRefNumber { get; set; }
        public string AsyncRqUID { get; set; }
        public string ExtraBillInfo { get; set; }
        public List<string> Attachments { get; set; }
        public List<Fields> Fields { get; set; }

    }
    public class PaymentResponseMessage
    {
        public int ServiceId { get; set; }
        public int KHDTransId { get; set; }
        public string SenderTransId { get; set; }

        public string PaymentStatus { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Fees { get; set; }
        public decimal? NetAmount { get; set; }
        public int? ServiceCount { get; set; }
        public int? StatusCode { get; set; }
        public string Consumer { get; set; }
        public double Balance { get; set; }
        public string StatusDescription { get; set; }
        public List<FieldsDTO> Fields { get; set; }
        public Reciept Reciept { get; set; }

    }
    public class Reciept
    {
        public int InvoiceId { get; set; }
        public int ServiceId { get; set; }
        public string PmtType { get; set; }
        public string ServiceName { get; set; }
        public int ProviderId { get; set; }
        public string ProviderName { get; set; }
        public int Categoryid { get; set; }
        public int AgentCode { get; set; }
        public string AgentName { get; set; }
        public decimal Totalprice { get; set; }
        public decimal Fees { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime AddedTime { get; set; }
        public int ServiceCount { get; set; }
        public int Status { get; set; }
        public string Header { get; set; }
        public string InvoiceDescription { get; set; }
        public string Footer { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public List<FieldsRecieptDTO> Fields { get; set; }

    }
    public class FieldsRecieptDTO
    {
        public int SFId { get; set; }
        public string FieldName { get; set; }
        public string Value { get; set; }
        public int FieldType { get; set; }
        public int Rank { get; set; }
    }
    public class CalculatefeesRequest
    {
        [JsonIgnore]
        public Auth Auth { get; set; }
        public int ServiceId { get; set; }
        public decimal Amount { get; set; }
    }
    public class CalculateFeesResponseMessage
    {
        public int ServiceId { get; set; }
        public decimal Amount { get; set; }
        public int ServiceCount { get; set; }
        public int StatusCode { get; set; }
        public decimal Fees { get; set; }
        public string StatusDescription { get; set; }

    }
    public class FieldsDTO
    {
        public int SFId { get; set; }
        public string Lable { get; set; }
        public string Value { get; set; }
    }

    public class IngueryRequestDTO
    {
        public int ServiceId { get; set; }
        public List<InqFields> InqFields { get; set; }
    }
    public class Fields
    {
        public int SFId { get; set; }
        public string Value { get; set; }

    }
    public class khadamaty
    {
    }

    public class Auth
    {
        public string UserId;
        public string Password;
        public int AgentCode;
        public int AppId;

    }



    public class PetrotradeInq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string RegisterNo { get; set; }
        public string MobileNo { get; set; }


    }

    public class PetrotradePay
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string RequestId { get; set; }
        public string HostTransactionId = "0";


    }
    public class PetrotradeInquiryModel
    {
        private string billerStatus = "";
        public string BillerStatus
        {
            get { return billerStatus; }
            set { billerStatus = value; }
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


        private string ePay_Bill_Record_ID = "";

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }


        private string extraBillInfo = "";
        public string ExtraBillInfo
        {
            get { return extraBillInfo; }
            set { extraBillInfo = value; }
        }


        private string fees = "";
        public string Fees
        {
            get { return fees; }
            set { fees = value; }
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

        private string addedTime = DateTime.Now.ToString();
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string ref_Info;
        public string Ref_Info
        {
            get { return ref_Info; }
            set { ref_Info = value; }
        }

        private string requestId;
        public string RequestId
        {
            get { return requestId; }
            set { requestId = value; }
        }

        private List<Data> billInfo;
        public List<Data> BillInfo
        {
            get { return billInfo; }
            set { billInfo = value; }
        }
    }
    public class PetrotradePaymentModel
    {

        public string TransactionId { get; set; }

        public string TotalWithAddedMoney { get; set; }

        public string Total_Amount { get; set; }

        public string AddedMoney { get; set; }

        public string Code { get; set; }
        public string Message { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string Invoice_num { get; set; }
        public string AccountName { get; set; }
        public string FCRN { get; set; }
        public List<Data> BillInfo { get; set; }
    }
    public class PetrotradeModel
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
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


        private string invoice_num = "";
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string accountName = "";
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }

        private string fcrn = "";
        public string FCRN
        {
            get { return fcrn; }
            set { fcrn = value; }
        }
        private List<Data> billInfo;
        public List<Data> BillInfo
        {
            get { return billInfo; }
            set { billInfo = value; }
        }
    }


    public class InqFields
    {
        public int SFId;
        public string Label;
        public string Value;

    }

    public class BillInfo
    {
        public string item;
        public string value;
    }

    public class BTechOneInquiryReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string Language = "ar";


    }


    public class BTechOnePaymentReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string Language = "ar";
        public string RequestId { get; set; }
        public string HostTransactionId = "0";

    }

    public class BTechPaymentReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string BillsCount { get; set; }
        public string Language = "ar";
        public string RequestId { get; set; }
        public string HostTransactionId = "0";

    }


    public class BtechInquiryRes
    {

        public string BillInfo { get; set; }
        public string BillerStatus { get; set; }
        public string InquiryId { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string TotalAmount { get; set; }
    }

    public class BtechPaymentRes
    {
        public List<string> CustomerDataList { get; set; }
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string CustomerData { get; set; }
        public string PaymentCode { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string InvoiceNum { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string CenterID { get; set; }
        public string UserId { get; set; }

    }


    public class BTechInquiryReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string Language = "ar";
        public string BillsCount { get; set; }
    }



    public class LinkEgyptInq
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }

        public string Tele_code { get; set; }
        public string Tele_number { get; set; }


    }


    public class EducationInquiryReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string ServiceId { get; set; }
        public string SSN { get; set; }
    }
    public class EducationInquiryRes
    {
        public string BillInfo { get; set; }
        public string BillerStatus { get; set; }
        public string InquiryId { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string TotalAmount { get; set; }
    }

    public class EducationPaymentReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string SSN { get; set; }
        public string RequestId { get; set; }
        public string HostTransactionId = "0";
    }
    public class EducationrPaymentRes
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string CustomerData { get; set; }
        public string PaymentCode { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string InvoiceNum { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string CenterID { get; set; }
        public string UserId { get; set; }
        public string FCRN { get; set; }

    }

    public class EducationServicesReq
    {
        //public string CenterID { get; set; }
        //public string UserName { get; set; }
        //public string Password { get; set; }
        public string Language = "ar";

    }


    public class EducationServicesRes
    {
        public List<EducationService> ServiceList = new List<EducationService>();
        public string Code { get; set; }
        public string Message { get; set; }
    }


    public class EducationService
    {
        public string ServiceName { get; set; }
        public string ServiceId { get; set; }


    }




}



namespace MomknServices.Models.FawryDTO.Calcel
{
    public class ElectricityCancelInputDTO
    {
        public string BillerId { get; set; }

        public string billingAcct { get; set; }

        public string PosSerialNumber { get; set; }

        public string RequestId { get; set; }

        public string mobile { get; set; }

        public string billRefInfo { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string amount { get; set; }
    }


    public class CurAmt
    {
        public string Amt { get; set; }
        public string CurCode { get; set; }
    }

    public class CustomProperties
    {
        public CustomProperty CustomProperty { get; set; }
    }

    public class CustomProperty
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class DepAccIdFrom
    {
        public string AcctId { get; set; }
        public string AcctType { get; set; }
        public string SecureAcctKey { get; set; }
        public string AcctCur { get; set; }
    }

    public class ExtraBillingAcctKey
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ExtraBillingAcctKeys
    {
        public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
    }

    public class MsgRqHdr
    {
        public NetworkTrnInfo NetworkTrnInfo { get; set; }
        public string ClientTerminalSeqId { get; set; }
        public CustomProperties CustomProperties { get; set; }
    }

    public class NetworkTrnInfo
    {
        public string OriginatorCode { get; set; }
        public string TerminalId { get; set; }
    }

    public class PaySvcRq
    {
        public string RqUID { get; set; }
        public MsgRqHdr MsgRqHdr { get; set; }
        public PmtAddRq PmtAddRq { get; set; }
    }

    public class PmtAddRq
    {
        public PmtInfo PmtInfo { get; set; }
    }

    public class PmtInfo
    {
        public string NotifyMobile { get; set; }
        public string BillingAcct { get; set; }
        public string BillRefNumber { get; set; }
        public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
        public string BillerId { get; set; }
        public string BillTypeCode { get; set; }
        public string BankId { get; set; }
        public string PmtType { get; set; }
        public string DeliveryMethod { get; set; }
        public CurAmt CurAmt { get; set; }
        public DepAccIdFrom DepAccIdFrom { get; set; }
        public string PmtMethod { get; set; }
        public string PrcDt { get; set; }
        public string ProfileCode { get; set; }
        public PmtRevInfo PmtRevInfo { get; set; }
    }

    public class PmtRevInfo
    {
        public PmtStatus PmtStatus { get; set; }
    }

    public class PmtStatus
    {
        public string PmtStatusCode { get; set; }
    }

    public class Request
    {
        public SignonRq SignonRq { get; set; }
        public PaySvcRq PaySvcRq { get; set; }
    }

    public class CancelReqRoot
    {
        public Request Request { get; set; }
    }

    public class SignonProfile
    {
        public string Sender { get; set; }
        public string MsgCode { get; set; }
        public string Version { get; set; }
    }

    public class SignonRq
    {
        public DateTime ClientDt { get; set; }
        public string CustLangPref { get; set; }
        public SignonProfile SignonProfile { get; set; }
    }


}

namespace FawryAPI.ElectricityCancellResDTO
{
    public class Balance
    {
        [JsonProperty("Balance")]
        public string balance { get; set; }

        public string CurCode { get; set; }
    }

    public class CurAmt
    {
        public string Amt { get; set; }
        public string CurCode { get; set; }
    }

    public class CustomProperties
    {
        public List<CustomProperty> CustomProperty { get; set; }
    }

    public class CustomProperty
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class DepAccIdFrom
    {
        public string AcctId { get; set; }
        public string AcctType { get; set; }
        public string AcctCur { get; set; }
        public Balance Balance { get; set; }
    }

    public class ExtraBillingAcctKey
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ExtraBillingAcctKeys
    {
        public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
    }

    public class FeesAmt
    {
        public string Amt { get; set; }
        public string CurCode { get; set; }
    }

    public class MsgRqHdr
    {
        public NetworkTrnInfo NetworkTrnInfo { get; set; }
        public string ClientTerminalSeqId { get; set; }
        public CustomProperties CustomProperties { get; set; }
    }

    public class NetworkTrnInfo
    {
        public string OriginatorCode { get; set; }
        public string TerminalId { get; set; }
    }

    public class PaySvcRs
    {
        public string RqUID { get; set; }
        public string AsyncRqUID { get; set; }
        public MsgRqHdr MsgRqHdr { get; set; }
        public Status Status { get; set; }
        public PmtAddRs PmtAddRs { get; set; }
    }

    public class PmtAddRs
    {
        public PmtInfoVal PmtInfoVal { get; set; }
    }

    public class PmtInfo
    {
        public string CorrelationUID { get; set; }
        public string BillingAcct { get; set; }
        public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
        public string BillRefNumber { get; set; }
        public string NotifyMobile { get; set; }
        public string BillerId { get; set; }
        public string BillTypeCode { get; set; }
        public string BankId { get; set; }
        public string PmtType { get; set; }
        public string DeliveryMethod { get; set; }
        public CurAmt CurAmt { get; set; }
        public FeesAmt FeesAmt { get; set; }
        public DepAccIdFrom DepAccIdFrom { get; set; }
        public string PmtMethod { get; set; }
        public string PrcDt { get; set; }
        public PmtRevInfo PmtRevInfo { get; set; }
        public string ProfileCode { get; set; }
    }

    public class PmtInfoVal
    {
        public Status status { get; set; }
        public List<PmtTransId> PmtTransId { get; set; }
        public PmtInfo PmtInfo { get; set; }
    }

    public class PmtRevInfo
    {
        public PmtStatus PmtStatus { get; set; }
    }

    public class PmtStatus
    {
        public string PmtStatusCode { get; set; }
    }

    public class PmtTransId
    {
        public string PmtId { get; set; }
        public string PmtIdType { get; set; }
        public DateTime CreatedDt { get; set; }
    }

    public class Response
    {
        public SignonRs SignonRs { get; set; }
        public PaySvcRs PaySvcRs { get; set; }
    }

    public class ElectricityCancelResRoot
    {
        public Response Response { get; set; }
    }

    public class SignonProfile
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string MsgCode { get; set; }
        public string Version { get; set; }
    }

    public class SignonRs
    {
        public DateTime ClientDt { get; set; }
        public string CustLangPref { get; set; }
        public DateTime ServerDt { get; set; }
        public string Language { get; set; }
        public SignonProfile SignonProfile { get; set; }
    }

    public class Status
    {
        public string StatusCode { get; set; }
        public string Severity { get; set; }
        public string StatusDesc { get; set; }
    }

    public class Status2
    {
        public string StatusCode { get; set; }
        public string Severity { get; set; }
        public string StatusDesc { get; set; }
    }


}

namespace MomknServices.Models.FawryDTO.ElectricityInquiryReqDTO
{

    public class ElectricityInquiryInputDTO
    {

        public string billTypeCode { get; set; }

        public string ClientIdentifier { get; set; }

        public string cardBuffer { get; set; }

        public string billingAcct { get; set; }

        public string ElectricityCompany { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string requestId { get; set; }




    }



    ///////

    public class BillInqRq
    {
        public RecCtrlIn RecCtrlIn { get; set; }
        public string IncOpenAmt { get; set; }
        public string BillingAcct { get; set; }
        public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
        public string BankId { get; set; }
        public string BillTypeCode { get; set; }
        public string DeliveryMethod { get; set; }
        public string ProfileCode { get; set; }
    }

    public class CustomProperties
    {
        public List<CustomProperty> CustomProperty { get; set; }
    }

    public class CustomProperty
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ExtraBillingAcctKey
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ExtraBillingAcctKeys
    {
        public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
    }

    public class MsgRqHdr
    {
        public NetworkTrnInfo NetworkTrnInfo { get; set; }
        public CustomProperties CustomProperties { get; set; }
    }

    public class NetworkTrnInfo
    {
        public string OriginatorCode { get; set; }
        public string TerminalId { get; set; }
    }

    public class PresSvcRq
    {
        public string RqUID { get; set; }
        public MsgRqHdr MsgRqHdr { get; set; }
        public BillInqRq BillInqRq { get; set; }
    }

    public class RecCtrlIn
    {
        public string MaxRec { get; set; }
    }

    public class Request
    {
        public SignonRq SignonRq { get; set; }
        public string IsRetry { get; set; }
        public PresSvcRq PresSvcRq { get; set; }
    }

    public class InquiryReqRoot
    {
        public Request Request { get; set; }
    }

    public class SignonProfile
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string MsgCode { get; set; }
        public string Version { get; set; }
    }

    public class SignonRq
    {
        public DateTime ClientDt { get; set; }
        public string CustLangPref { get; set; }
        public string SuppressEcho { get; set; }
        public SignonProfile SignonProfile { get; set; }
    }



    namespace FawryAPI.ElectricityInquiryResDTO
    {

        public class BillInfo
        {
            public List<BillSummAmt> BillSummAmt { get; set; }
            public List<PaymentRange> PaymentRange { get; set; }
            public string RulesAwareness { get; set; }
            public string ExtraBillInfo { get; set; }
        }

        public class BillInqRs
        {
            public List<object> CustId { get; set; }
            public bool IncOpenAmt { get; set; }
            public string DeliveryMethod { get; set; }
            public List<BillRec> BillRec { get; set; }
            public string ProfileCode { get; set; }
        }

        public class BillRec
        {
            public string BillingAcct { get; set; }
            public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
            public string BillerId { get; set; }
            public int BillTypeCode { get; set; }
            public string BillRefNumber { get; set; }
            public BillInfo BillInfo { get; set; }
            public string BillStatus { get; set; }
        }

        public class BillSummAmt
        {
            public string BillSummAmtCode { get; set; }
            public CurAmt CurAmt { get; set; }
        }

        public class CurAmt
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class CustomProperties
        {
            public List<CustomProperty> CustomProperty { get; set; }
        }

        public class CustomProperty
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class ExtraBillingAcctKey
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class ExtraBillingAcctKeys
        {
            public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
        }

        public class Lower
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class MsgRqHdr
        {
            public NetworkTrnInfo NetworkTrnInfo { get; set; }
            public CustomProperties CustomProperties { get; set; }
        }

        public class NetworkTrnInfo
        {
            public string OriginatorCode { get; set; }
            public string TerminalId { get; set; }
        }

        public class PaymentRange
        {
            public Lower Lower { get; set; }
            public Upper Upper { get; set; }
        }

        public class PresSvcRs
        {
            public string RqUID { get; set; }
            public string AsyncRqUID { get; set; }
            public MsgRqHdr MsgRqHdr { get; set; }
            public Status Status { get; set; }
            public BillInqRs BillInqRs { get; set; }
        }

        public class Response
        {
            public SignonRs SignonRs { get; set; }
            public PresSvcRs PresSvcRs { get; set; }
        }

        public class ElectricityInquiryResRoot
        {
            public Response Response { get; set; }
        }


        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRs
        {
            public DateTime ClientDt { get; set; }
            public string CustLangPref { get; set; }
            public DateTime ServerDt { get; set; }
            public string Language { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }

        public class Status
        {
            public int StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }

        public class Upper
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }




    }


}





namespace MomknServices.Models.FawryDTO.FawryCSPInquiryDTO
{

    namespace FawryAPI.CSPBillerInquiryReqDTO
    {
        public class CSPBillerInquiryInputDTO
        {

            public string billTypeCode { get; set; }

            public string serviceType { get; set; }

            public string billingAcct { get; set; }


            public string requestId { get; set; }


            public string AsyncrequestId { get; set; }





        }


        public class BillerInqRq
        {
            public string BillTypeCode { get; set; }
            public string ServiceType { get; set; }
            public string PmtType { get; set; }
            public string ReturnPaymentRanges { get; set; }
            public string DeliveryMethod { get; set; }
            public string ReturnRegEX { get; set; }
        }

        public class MsgRqHdr
        {
            public NetworkTrnInfo NetworkTrnInfo { get; set; }
        }

        public class NetworkTrnInfo
        {
            public string OriginatorCode { get; set; }
        }

        public class PresSvcRq
        {
            public string RqUID { get; set; }
            public string AsyncRqUID { get; set; }
            public MsgRqHdr MsgRqHdr { get; set; }
            public BillerInqRq BillerInqRq { get; set; }
        }

        public class Request
        {
            public SignonRq SignonRq { get; set; }
            public string IsRetry { get; set; }
            public PresSvcRq PresSvcRq { get; set; }
        }

        public class CSPBillerInquiryReqRoot
        {
            public Request Request { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRq
        {
            public DateTime ClientDt { get; set; }
            public string CustLangPref { get; set; }
            public string SuppressEcho { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }


    }


    namespace FawryAPI.CSPBillerInquiryResDTO
    {
        public class BillerInfo
        {
            public int BillTypeCode { get; set; }
            public string Name { get; set; }
            public string PmtType { get; set; }
            public string ServiceType { get; set; }
            public string ServiceName { get; set; }
            public string BillTypeAcctLabel { get; set; }
            public BillTypeExtraRefKeys BillTypeExtraRefKeys { get; set; }
            public bool BillRefType { get; set; }
            public string ReceiptHeaderLang { get; set; }
            public string ReceiptHeader { get; set; }
            public string ReceiptFooterLang { get; set; }
            public string ReceiptFooter { get; set; }
            public PaymentRules PaymentRules { get; set; }
            public List<Fee> Fees { get; set; }
            public string BillTypeStatus { get; set; }
            public PaymentRanges PaymentRanges { get; set; }
            public string BillTypeDescription { get; set; }
            public bool AllowRctRePrint { get; set; }
            public bool OTPEnabled { get; set; }
            public bool? IsHidden { get; set; }
            public string ExtraInfo { get; set; }
            public RelatedProducts RelatedProducts { get; set; }
        }

        public class BillerInqRs
        {
            public RecCtrlOut RecCtrlOut { get; set; }
            public string DeliveryMethod { get; set; }
            public List<BillerRec> BillerRec { get; set; }
        }

        public class BillerRec
        {
            public string BillerId { get; set; }
            public string BillerName { get; set; }
            public List<BillerInfo> BillerInfo { get; set; }
            public string BillerStatus { get; set; }
        }

        public class BillTypeExtraRefKeys
        {
            public List<BillTypeRefKey> BillTypeRefKey { get; set; }
        }

        public class BillTypeRefKey
        {
            public string Key { get; set; }
            public string Label { get; set; }
            public bool Required { get; set; }
            public bool IsCnfrmRequired { get; set; }
            public bool IsPrintKeyPart { get; set; }
            public string InputMethod { get; set; }
        }

        public class Fee
        {
            public List<Tier> Tier { get; set; }
            public bool IsEmbeddedFees { get; set; }
        }

        public class FixedAmt
        {
            public int Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class Lower
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class PaymentRanges
        {
            public List<PaymentRangeType> PaymentRangeType { get; set; }
        }

        public class PaymentRangeType
        {
            public Lower Lower { get; set; }
            public Upper Upper { get; set; }
        }

        public class PaymentRules
        {
            public bool IsInqRqr { get; set; }
            public bool IsMobNtfy { get; set; }
            public bool IsFracAcpt { get; set; }
            public bool IsPrtAcpt { get; set; }
            public bool IsOvrAcpt { get; set; }
            public bool IsAdvAcpt { get; set; }
            public bool IsAcptCardPmt { get; set; }
        }

        public class PresSvcRs
        {
            public string RqUID { get; set; }
            public Status Status { get; set; }
            public BillerInqRs BillerInqRs { get; set; }
        }

        public class Product
        {
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public string ProductDescription { get; set; }
            public string ProductType { get; set; }
            public int ProductCost { get; set; }
            public int ProductTax { get; set; }
            public int Quantity { get; set; }
            public bool IsAxIntegrated { get; set; }
        }

        public class RecCtrlOut
        {
            public int MatchedRec { get; set; }
            public int SentRec { get; set; }
            public int Cursor { get; set; }
        }

        public class RelatedProducts
        {
            public List<Product> Product { get; set; }
        }

        public class Response
        {
            public SignonRs SignonRs { get; set; }
            public PresSvcRs PresSvcRs { get; set; }
        }

        public class CSPBillerInquiryResRoot
        {
            public Response Response { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRs
        {
            public DateTime ServerDt { get; set; }
            public string Language { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }

        public class Status
        {
            public int StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }

        public class Tier
        {
            public int LowerAmt { get; set; }
            public int UpperAmt { get; set; }
            public FixedAmt FixedAmt { get; set; }
        }

        public class Upper
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }


    }



    namespace FawryAPI.FawryCSPInquiryRequestDTO
    {
        public class FawryCSPInquiryRequestInput
        {
            public string billingAcct { get; set; }
            public string requestId { get; set; }

            public string billertypeCode { get; set; }

            public string extraBillingAcct { get; set; } = null;

            public string pmtType { get; set; }
        }



        public class BillInqRq
        {
            public bool IncOpenAmt { get; set; }
            public string BillingAcct { get; set; }


            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

            public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }



            public string BankId { get; set; }
            public int BillTypeCode { get; set; }
            public string DeliveryMethod { get; set; }
            public string PmtType { get; set; }
        }


        public class ExtraBillingAcctKey
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class ExtraBillingAcctKeys
        {
            public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
        }

        public class PresSvcRq
        {
            public string RqUID { get; set; }
            public BillInqRq BillInqRq { get; set; }
        }

        public class Request
        {
            public SignonRq SignonRq { get; set; }
            public PresSvcRq PresSvcRq { get; set; }
        }

        public class Root
        {
            public Request Request { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRq
        {
            public string CustLangPref { get; set; }
            public DateTime ClientDt { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }




    }




    namespace FawryAPI.FawryCSPInquiryResponseDTO
    {
        public class BillInfo
        {
            public List<BillSummAmt> BillSummAmt { get; set; }
            public List<PaymentRange> PaymentRange { get; set; }
            public string RulesAwareness { get; set; }
            public string ExtraBillInfo { get; set; }
        }

        public class BillInqRs
        {
            public List<object> CustId { get; set; }
            public bool IncOpenAmt { get; set; }
            public string PmtType { get; set; }
            public string DeliveryMethod { get; set; }
            public List<BillRec> BillRec { get; set; }
        }

        public class BillRec
        {
            public string BillingAcct { get; set; }
            public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
            public string BillerId { get; set; }
            public int BillTypeCode { get; set; }
            public string BillRefNumber { get; set; }
            public BillInfo BillInfo { get; set; }
            public string BillStatus { get; set; }
        }

        public class BillSummAmt
        {
            public string BillSummAmtCode { get; set; }
            public CurAmt CurAmt { get; set; }
        }

        public class CurAmt
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class CustomProperties
        {
            public List<CustomProperty> CustomProperty { get; set; }
        }

        public class CustomProperty
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class ExtraBillingAcctKey
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class ExtraBillingAcctKeys
        {
            public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
        }

        public class Lower
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class MsgRqHdr
        {
            public CustomProperties CustomProperties { get; set; }
        }

        public class PaymentRange
        {
            public Lower Lower { get; set; }
            public Upper Upper { get; set; }
        }

        public class PresSvcRs
        {
            public string RqUID { get; set; }
            public string AsyncRqUID { get; set; }
            public MsgRqHdr MsgRqHdr { get; set; }
            public Status Status { get; set; }
            public BillInqRs BillInqRs { get; set; }
        }

        public class Response
        {
            public SignonRs SignonRs { get; set; }
            public PresSvcRs PresSvcRs { get; set; }
        }

        public class Root
        {
            public Response Response { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRs
        {
            public DateTime ClientDt { get; set; }
            public string CustLangPref { get; set; }
            public DateTime ServerDt { get; set; }
            public string Language { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }

        public class Status
        {
            public int StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }

        public class Upper
        {
            public double Amt { get; set; }
            public string CurCode { get; set; }
        }



    }

}




namespace MomknServices.Models.FawryDTO.FawryPaymentDTO
{
    public class ElectricityPaymentInputDTO
    {

        public string serial { get; set; }

        public string mobile { get; set; }

        public string billrefinfo { get; set; }

        public string billerId { get; set; }

        public string amount { get; set; }

        public string requestId { get; set; }

        public string asyncRequestId { get; set; }

        public string billingAcct { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }



    }

    public class CurAmt
    {
        public string Amt { get; set; }
        public string CurCode { get; set; }
    }

    public class CustomProperties
    {
        public List<CustomProperty> CustomProperty { get; set; }
    }

    public class CustomProperty
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class DepAccIdFrom
    {
        public string AcctId { get; set; }
        public string AcctType { get; set; }
        public string SecureAcctKey { get; set; }
        public string AcctCur { get; set; }
    }

    public class ExtraBillingAcctKey
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ExtraBillingAcctKeys
    {
        public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
    }

    public class MsgRqHdr
    {
        public NetworkTrnInfo NetworkTrnInfo { get; set; }
        public string ClientTerminalSeqId { get; set; }
        public CustomProperties CustomProperties { get; set; }
    }

    public class NetworkTrnInfo
    {
        public string OriginatorCode { get; set; }
        public string TerminalId { get; set; }
    }

    public class PaySvcRq
    {
        public string RqUID { get; set; }
        public string AsyncRqUID { get; set; }
        public MsgRqHdr MsgRqHdr { get; set; }
        public PmtAddRq PmtAddRq { get; set; }
    }

    public class PmtAddRq
    {
        public PmtInfo PmtInfo { get; set; }
    }

    public class PmtInfo
    {
        //public string NotifyMobile { get; set; }
        public string BillingAcct { get; set; }
        public string BillRefNumber { get; set; }
        public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
        public string BillerId { get; set; }
        public string BillTypeCode { get; set; }
        public string BankId { get; set; }
        public string PmtType { get; set; }
        public string DeliveryMethod { get; set; }
        public CurAmt CurAmt { get; set; }
        public DepAccIdFrom DepAccIdFrom { get; set; }
        public string PmtMethod { get; set; }
        public string PrcDt { get; set; }
        public string ProfileCode { get; set; }
    }

    public class Request
    {
        public SignonRq SignonRq { get; set; }
        public PaySvcRq PaySvcRq { get; set; }
    }

    public class PaymentReqRoot
    {
        public Request Request { get; set; }
    }

    public class SignonProfile
    {
        public string Sender { get; set; }
        public string MsgCode { get; set; }
        public string Version { get; set; }
    }

    public class SignonRq
    {
        public DateTime ClientDt { get; set; }
        public string CustLangPref { get; set; }
        public SignonProfile SignonProfile { get; set; }
    }






    namespace FawryAPI.ElectricityPaymentResDTO
    {


        public class Balance
        {
            [JsonProperty("Balance")]
            public string balance { get; set; }
            public string CurCode { get; set; }
        }

        public class CurAmt
        {
            public string Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class CustomProperties
        {
            public List<CustomProperty> CustomProperty { get; set; }
        }

        public class CustomProperty
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class DepAccIdFrom
        {
            public string AcctId { get; set; }
            public string AcctType { get; set; }
            public string AcctCur { get; set; }
            public Balance Balance { get; set; }
        }

        public class ExtraBillingAcctKey
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class ExtraBillingAcctKeys
        {
            public List<ExtraBillingAcctKey> ExtraBillingAcctKey { get; set; }
        }

        public class FeesAmt
        {
            public string Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class MsgRqHdr
        {
            public NetworkTrnInfo NetworkTrnInfo { get; set; }
            public string ClientTerminalSeqId { get; set; }
            public CustomProperties CustomProperties { get; set; }
        }

        public class NetworkTrnInfo
        {
            public string OriginatorCode { get; set; }
            public string TerminalId { get; set; }
        }

        public class PaySvcRs
        {
            public string RqUID { get; set; }
            public string AsyncRqUID { get; set; }
            public MsgRqHdr MsgRqHdr { get; set; }
            public Status Status { get; set; }
            public PmtAddRs PmtAddRs { get; set; }
        }

        public class PmtAddRs
        {
            public PmtInfoVal PmtInfoVal { get; set; }
        }

        public class PmtInfo
        {
            public string CorrelationUID { get; set; }
            public string BillingAcct { get; set; }
            public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
            public string BillRefNumber { get; set; }
            public string NotifyMobile { get; set; }
            public string BillerId { get; set; }
            public string BillTypeCode { get; set; }
            public string BankId { get; set; }
            public string PmtType { get; set; }
            public string DeliveryMethod { get; set; }
            public CurAmt CurAmt { get; set; }
            public FeesAmt FeesAmt { get; set; }
            public DepAccIdFrom DepAccIdFrom { get; set; }
            public string PmtMethod { get; set; }
            public string PrcDt { get; set; }
            public string ProfileCode { get; set; }
            public string ExtraBillInfo { get; set; }
            public string BillEncryptInfo { get; set; }
        }

        public class PmtInfoVal
        {
            public Status status { get; set; }
            public List<PmtTransId> PmtTransId { get; set; }
            public PmtInfo PmtInfo { get; set; }
        }

        public class PmtTransId
        {
            public string PmtId { get; set; }
            public string PmtIdType { get; set; }
            public DateTime CreatedDt { get; set; }
        }

        public class Response
        {
            public SignonRs SignonRs { get; set; }
            public PaySvcRs PaySvcRs { get; set; }
        }

        public class ElectricityPaymentResRoot
        {
            public Response Response { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRs
        {
            public DateTime ClientDt { get; set; }
            public string CustLangPref { get; set; }
            public DateTime ServerDt { get; set; }
            public string Language { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }

        public class Status
        {
            public string StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }

        public class Status2
        {
            public string StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }


    }




    namespace FawryAPI.FawryCSPPaymentReqDTO
    {
        public class CSPPaymentInputDTO
        {
            public string billingAcct { get; set; }

            public string extraBillingAcct { get; set; }

            public string billerRefInfo { get; set; }

            //  public string notifyMobile { get; set; }

            public string requestId { get; set; }

            public string asyncRequestId { get; set; }

            public string posSerial { get; set; }

            public string billTypeCode { get; set; }

            public string amount { get; set; }

            public string paymentId { get; set; }




        }



        public class CurAmt
        {
            public string Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class CustomProperties
        {
            public List<CustomProperty> CustomProperty { get; set; }
        }

        public class CustomProperty
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class DepAccIdFrom
        {
            public string AcctId { get; set; }
            public string SecureAcctKey { get; set; }
            public string AcctType { get; set; }
            public string AcctCur { get; set; }
        }

        public class MsgRqHdr
        {
            public NetworkTrnInfo NetworkTrnInfo { get; set; }
            public string ClientTerminalSeqId { get; set; }
            public CustomProperties CustomProperties { get; set; }
        }

        public class NetworkTrnInfo
        {
            public string OriginatorCode { get; set; }
            public string TerminalId { get; set; }
        }

        public class PaySvcRq
        {
            public string RqUID { get; set; }
            public MsgRqHdr MsgRqHdr { get; set; }
            public PmtAddRq PmtAddRq { get; set; }
        }

        public class PmtAddRq
        {
            public List<PmtInfo> PmtInfo { get; set; }
        }

        public class PmtInfo
        {
            public string BillingAcct { get; set; }
            public string BillRefNumber { get; set; }
            //  public string NotifyMobile { get; set; }
            public string BillTypeCode { get; set; }
            public string BankId { get; set; }
            public string PmtType { get; set; }
            public string DeliveryMethod { get; set; }
            public CurAmt CurAmt { get; set; }
            public DepAccIdFrom DepAccIdFrom { get; set; }
            public string PmtMethod { get; set; }
            public string PrcDt { get; set; }
        }

        public class Request
        {
            public SignonRq SignonRq { get; set; }
            public string IsRetry { get; set; }
            public PaySvcRq PaySvcRq { get; set; }
        }

        public class CSPPaymentRootReq
        {
            public Request Request { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRq
        {
            public DateTime ClientDt { get; set; }
            public string CustLangPref { get; set; }
            public string SuppressEcho { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }




    }



    namespace FawryAPI.FawryCSPPaymentResDTO
    {
        public class Balance
        {
            [JsonProperty("Balance")]
            public double balance { get; set; }
            public string CurCode { get; set; }
        }

        public class CurAmt
        {
            public decimal Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class CustomProperties
        {
            public List<CustomProperty> CustomProperty { get; set; }
        }

        public class CustomProperty
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public class DepAccIdFrom
        {
            public string AcctId { get; set; }
            public string AcctType { get; set; }
            public string AcctCur { get; set; }
            public Balance Balance { get; set; }
        }

        public class FeesAmt
        {
            public decimal Amt { get; set; }
            public string CurCode { get; set; }
        }

        public class MsgRqHdr
        {
            public NetworkTrnInfo NetworkTrnInfo { get; set; }
            public string ClientTerminalSeqId { get; set; }
            public CustomProperties CustomProperties { get; set; }
        }

        public class NetworkTrnInfo
        {
            public string OriginatorCode { get; set; }
            public string TerminalId { get; set; }
        }

        public class PaySvcRs
        {
            public string RqUID { get; set; }
            public string AsyncRqUID { get; set; }
            public MsgRqHdr MsgRqHdr { get; set; }
            public Status Status { get; set; }
            public PmtAddRs PmtAddRs { get; set; }
        }

        public class PmtAddRs
        {
            public List<PmtInfoVal> PmtInfoVal { get; set; }
        }

        public class PmtInfo
        {
            public string CorrelationUID { get; set; }
            public string BillingAcct { get; set; }
            public int BillTypeCode { get; set; }
            public string BankId { get; set; }
            public string PmtType { get; set; }
            public string DeliveryMethod { get; set; }
            public CurAmt CurAmt { get; set; }
            public FeesAmt FeesAmt { get; set; }
            public DepAccIdFrom DepAccIdFrom { get; set; }
            public string PmtMethod { get; set; }
            public string PrcDt { get; set; }
        }

        public class PmtInfoVal
        {
            public Status status { get; set; }
            public List<PmtTransId> PmtTransId { get; set; }
            public PmtInfo PmtInfo { get; set; }
        }

        public class PmtTransId
        {
            public string PmtId { get; set; }
            public string PmtIdType { get; set; }
            public DateTime CreatedDt { get; set; }
        }

        public class Response
        {
            public SignonRs SignonRs { get; set; }
            public PaySvcRs PaySvcRs { get; set; }
        }

        public class CSPPaymentResRoot
        {
            public Response Response { get; set; }
        }

        public class SignonProfile
        {
            public string Sender { get; set; }
            public string Receiver { get; set; }
            public string MsgCode { get; set; }
            public string Version { get; set; }
        }

        public class SignonRs
        {
            public DateTime ServerDt { get; set; }
            public string Language { get; set; }
            public SignonProfile SignonProfile { get; set; }
        }

        public class Status
        {
            public int StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }

        public class Status2
        {
            public int StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }
    }
}

