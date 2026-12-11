
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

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
        public string ElectricityCompany { get; set; }
        public string VendorIdentifier { get; set; }
        public string SectorIdentifier { get; set; }
        public string MeterIdentifier { get; set; }
        public string ClientIdentifier { get; set; }
        public string MetaData { get; set; }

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
        public string Mobile { get; set; }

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

namespace MomknServices.Models.FawryDTO.ElectricityInquiryReqDTO
{
    public class ElectricityInquiryInputDTO
    {
        public string billTypeCode { get; set; }

        public string ClientIdentifier { get; set; }

        public Dictionary<string, string> CardData { get; set; }

        public string billingAcct { get; set; }

        public string ElectricityCompany { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string requestId { get; set; }

        public Dictionary<string, string> CardBuffer { get; set; }

        public string MetaData { get; set; }


    }


    namespace MomknServices.Models.FawryDTO.ElectricityInquiryResDTO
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

namespace MomknServices.Models.FawryDTO.Cancel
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

namespace MomknServices.Models.FawryDTO.CancellResDTO
{

    public class Balance
    {
        [JsonProperty("Balance")]
        public string balance { get; set; }

        public string CurCode { get; set; }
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
        public double Amt { get; set; }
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
        public List<object> CustId { get; set; }
        public List<PmtInfoVal> PmtInfoVal { get; set; }
    }

    public class PmtInfo
    {
        public string CorrelationUID { get; set; }
        public string BillingAcct { get; set; }
        public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
        public string BillRefNumber { get; set; }
        public string NotifyMobile { get; set; }
        public string BillerId { get; set; }
        public int BillTypeCode { get; set; }
        public string BankId { get; set; }
        public string PmtType { get; set; }
        public string DeliveryMethod { get; set; }
        public CurAmt CurAmt { get; set; }
        public FeesAmt FeesAmt { get; set; }
        public DepAccIdFrom DepAccIdFrom { get; set; }
        public string PmtMethod { get; set; }
        public string PrcDt { get; set; }
        public PmtRevInfo PmtRevInfo { get; set; }
        public List<object> PmtTransId { get; set; }
    }

    public class PmtInfoVal
    {
        public Status status { get; set; }
        public List<PmtTransId> PmtTransId { get; set; }
        public PmtInfo PmtInfo { get; set; }
    }

    public class PmtRevInfo
    {
        public List<object> PmtTransId { get; set; }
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
        public int StatusCode { get; set; }
        public string Severity { get; set; }
        public string StatusDesc { get; set; }
    }



}
namespace MomknServices.Models.FawryDTO.ElectricityFawryPaymentDTO
{
    public class ElectricityPaymentInputDTO
    {

        public string serial { get; set; }

        public string mobile { get; set; }

        public string billrefinfo { get; set; }

        public string billerId { get; set; }

        public string billerTypeCode { get; set; }

        public string amount { get; set; }

        public string requestId { get; set; }

        public string asyncRequestId { get; set; }

        public string billingAcct { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string paymentId { get; set; }



    }


    namespace MomknServices.Models.ElectricityPaymentResDTO
    {

        public class Balance
        {
            [JsonProperty("Balance")]
            public double balance { get; set; }
            public string CurCode { get; set; }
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
            public double Amt { get; set; }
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
            public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
            public string BillRefNumber { get; set; }
            public string BillerId { get; set; }
            public int BillTypeCode { get; set; }
            public string BankId { get; set; }
            public string PmtType { get; set; }
            public string DeliveryMethod { get; set; }
            public CurAmt CurAmt { get; set; }
            public FeesAmt FeesAmt { get; set; }
            public DepAccIdFrom DepAccIdFrom { get; set; }
            public string PmtMethod { get; set; }
            public string PrcDt { get; set; }
            public string ExtraBillInfo { get; set; }
            public string BillEncryptInfo { get; set; }
            public string MerchantName { get; set; }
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




// Fawry Gas and Water
namespace MomknServices.Models.FawryDTO.WaterCancelReqDTO
{
    public class watercancelInputdto
    {

        public string billTypeCode { get; set; }
        public string asyncRequestId { get; set; }
        public string ClientIdentifier { get; set; }


        public string billingAcct { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string requestId { get; set; }
        public string MetaData { get; set; } // optional
        public Dictionary<string, string> CardData { get; set; }
        public string paymentId { get; set; }
        public string billrefInfo { get; set; }
        public string imie { get; set; }
        public string serial { get; set; }
        public string InputMethod { get; set; }
        public string WaterCompany { get; set; }
        public string AppVersion { get; set; }
        public string amount { get; set; }



    }
}
namespace MomknServices.Models.FawryDTO.WaterInquiryReqDTO
{
    public class WaterInquiryInputDTO
    {
        public string billTypeCode { get; set; }

        public string ClientIdentifier { get; set; }

        public Dictionary<string, string> CardData { get; set; }

        public string billingAcct { get; set; }

        public string WaterCompany { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string requestId { get; set; }

        public string MetaData { get; set; }

        public string AppVersion { get; set; }
        public string IMEI { get; set; }
        public string Serial { get; set; }
        public string InputMethod { get; set; }
        public string ClientTerminalSeqId { get; set; }
    }


}

namespace MomknServices.Models.FawryDTO.GasCancelReqDTO
{
    public class GasCancelInputdto
    {

        public string billTypeCode { get; set; }

        public string ClientIdentifier { get; set; }

        public string billingAcct { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string requestId { get; set; }
        public string MetaData { get; set; } // optional
        public Dictionary<string, string> CardData { get; set; }
        public string paymentId { get; set; }
        public string billrefInfo { get; set; }
        public string imie { get; set; }
        public string serial { get; set; }
        public string InputMethod { get; set; }
        public string GasCompany { get; set; }
        public string AppVersion { get; set; }
        public string amount { get; set; }
        public string asyncRequestId { get; set; } // optional


        // new 16-09-2024
        public string CustAddress { get; set; }
        public string asyncId { get; set; }
        public string ActivityName { get; set; }
        public string companyName { get; set; }
        public string Inq_TotalCreditAdjustment { get; set; }
        public string NOT_PRINT_INQ_INFO { get; set; }
        public string CustomerId { get; set; }
        public string chargeMaxAmount { get; set; }
        public string CustName { get; set; }
        public string LastChargeValue { get; set; }
        public string Inq_ErrCodeMsg { get; set; }
        public string Inq_AvailableCredit { get; set; }
        public string meterSerial { get; set; }
        public string CRN { get; set; }
        // new 16-09-2024

    }
}


namespace MomknServices.Models.FawryDTO.GasInquiryReqDTO
{
    public class GasInquiryInputDTO
    {
        public string billTypeCode { get; set; }

        public string ClientIdentifier { get; set; }

        public Dictionary<string, string> CardData { get; set; }

        public string billingAcct { get; set; }

        public string GasCompany { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string requestId { get; set; }

        public string MetaData { get; set; }

        public string AppVersion { get; set; }
        public string IMEI { get; set; }
        public string Serial { get; set; }
    }

}

namespace MomknServices.Models.FawryDTO.GasFawryPaymentDTO
{
    public class GasPaymentInputDTO
    {
        public string InputMethod { get; set; }
        public string AppVersion { get; set; }
        public Dictionary<string, string> CardData { get; set; }
        public string imie { get; set; }
        public string serial { get; set; }

        public string mobile { get; set; }

        public string billrefinfo { get; set; }

        public string billerId { get; set; }

        public string billerTypeCode { get; set; }

        public string amount { get; set; }

        public string requestId { get; set; }

        public string asyncRequestId { get; set; }

        public string billingAcct { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string paymentId { get; set; }
        public string ClientIdentifier { get; set; }
        public string GasCompany { get; set; }
        //
        public string CustAddress { get; set; }
        public string asyncId { get; set; }
        public string ActivityName { get; set; }
        public string companyName { get; set; }
        public string Inq_TotalCreditAdjustment { get; set; }
        public string NOT_PRINT_INQ_INFO { get; set; }
        public string CustomerId { get; set; }
        public string chargeMaxAmount { get; set; }
        public string CustName { get; set; }
        public string LastChargeValue { get; set; }
        public string Inq_ErrCodeMsg { get; set; }
        public string Inq_AvailableCredit { get; set; }
        public string meterSerial { get; set; }
        public string CRN { get; set; }
        //


    }
    namespace MomknServices.Models.GasPaymentResDTO
    {
        public class Balance
        {
            [JsonProperty("Balance")]
            public double balance { get; set; }
            public string CurCode { get; set; }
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

        public class DepAccIdFrom
        {
            public string AcctId { get; set; }
            public string AcctType { get; set; }
            public string AcctCur { get; set; }
            public Balance Balance { get; set; }
        }

        public class FeesAmt
        {
            public double Amt { get; set; }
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
            public List<object> CustId { get; set; }
            public List<PmtInfoVal> PmtInfoVal { get; set; }
        }

        public class PmtInfo
        {
            public string CorrelationUID { get; set; }
            public string BillingAcct { get; set; }
            public string BillRefNumber { get; set; }
            public int BillTypeCode { get; set; }
            public string PmtType { get; set; }
            public string DeliveryMethod { get; set; }
            public CurAmt CurAmt { get; set; }
            public FeesAmt FeesAmt { get; set; }
            public DepAccIdFrom DepAccIdFrom { get; set; }
            public string PmtMethod { get; set; }
            public string PrcDt { get; set; }
            public string ExtraBillInfo { get; set; }
            public string BillEncryptInfo { get; set; }
            public List<object> PmtTransId { get; set; }
            public string MerchantName { get; set; }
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

        public class GasPaymentResRoot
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

        public class Status2
        {
            public int StatusCode { get; set; }
            public string Severity { get; set; }
            public string StatusDesc { get; set; }
        }



    }


    namespace MomknServices.Models.FawryDTO.GasInquiryResDTO
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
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
        }

        public class BillRec
        {
            public string BillingAcct { get; set; }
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

        public class GasInquiryResRoot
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

namespace MomknServices.Models.FawryDTO.WaterInquiryResDTO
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

    public class WaterCardInquiryRes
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

    public class Upper
    {
        public double Amt { get; set; }
        public string CurCode { get; set; }
    }


}

namespace MomknServices.Models.FawryDTO.WaterFawryPaymentDTO
{
    public class WaterPaymentInputDTO
    {

        public string serial { get; set; }
        public string imie { get; set; }

        public string mobile { get; set; }

        public string billrefinfo { get; set; }

        public string billerId { get; set; }

        public string billerTypeCode { get; set; }

        public string amount { get; set; }

        public string requestId { get; set; }

        public string asyncRequestId { get; set; }

        public string billingAcct { get; set; }

        public string vendorIdentifier { get; set; }

        public string sectorIdentifier { get; set; }

        public string meterIdentifier { get; set; }

        public string paymentId { get; set; }
        public string InputMethod { get; set; }
        public Dictionary<string, string> cardData { get; set; }
        public string AppVersion { get; set; }
        public string ClientIdentifier { get; set; }
        public string WaterCompany { get; set; }
        public string MetaData { get; set; }
    }
}


namespace MomknServices.Models.FawryDTO.WaterPaymentResDTO
{

    public class Balance
    {
        [JsonProperty("Balance")]
        public double balance { get; set; }
        public string CurCode { get; set; }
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
        public double Amt { get; set; }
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
        public ExtraBillingAcctKeys ExtraBillingAcctKeys { get; set; }
        public string BillRefNumber { get; set; }
        public string BillerId { get; set; }
        public int BillTypeCode { get; set; }
        public string BankId { get; set; }
        public string PmtType { get; set; }
        public string DeliveryMethod { get; set; }
        public CurAmt CurAmt { get; set; }
        public FeesAmt FeesAmt { get; set; }
        public DepAccIdFrom DepAccIdFrom { get; set; }
        public string PmtMethod { get; set; }
        public string PrcDt { get; set; }
        public string ExtraBillInfo { get; set; }
        public string BillEncryptInfo { get; set; }
        public string MerchantName { get; set; }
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

    public class WaterCardPaymentResRoot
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

//
