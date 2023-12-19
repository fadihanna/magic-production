using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class TopupRequest
    {
        public string lang { get; set; }
        public int serviceId { get; set; }
        public double amount { get; set; }
        public string parameterInput { get; set; }
        public string parameterInput2 { get; set; }
        public string externalId { get; set; }
        public bool IsPayAfterInquire { get; set; }
    }
    public class OrangeChargingOnAirDataInputDTO
    {
        public string EXTREFNUM { get; set; }
        public string MSISDN2 { get; set; }
        public string Amount { get; set; }
        public string Selector { get; set; }
    }
    public class TopUpResponse
    {
        public int? StatusCode { get; set; }
        public int? Code { get; set; }
        public string Message { get; set; }
        public bool success { get; set; }
        public object transaction_id { get; set; }
        public int ServiceVersion { get; set; }
        public decimal chargeAmount { get; set; }
        public decimal amount { get; set; }
        public string parameterInput { get; set; }
        public string StatusText { get; set; }
        public string status { get; set; }
        public string InfoText { get; set; }
        public string inquiry_transaction_id { get; set; }
    }

    public class RequestTestOutPutDTO
    {
        public bool success { get; set; }
        public string transaction_id { get; set; }
        public int ServiceVersion { get; set; }
        public double chargeAmount { get; set; }

        public double amount { get; set; }
        public string parameterInput { get; set; }
        public string StatusText { get; set; }
        public string InfoText { get; set; }
        public string inquiry_transaction_id { get; set; }
    }
    public class DirectTopupPayment
    {
        public string lang { get; set; }
        public int ServiceVersion { get; set; }
        public int serviceId { get; set; }
        public decimal chargeAmount { get; set; }
        public decimal amount { get; set; }
        public string externalId { get; set; }
        public string parameterInput { get; set; }
        public string parameterInput2 { get; set; }
        public string inquiry_transaction_id { get; set; }
    }
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class DirectPaymnentResponseData
    {
        public string transaction_id { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string date_time { get; set; }
        public List<List<KeyValueObj>> details_list { get; set; }
    }
    public class KeyValueObj
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public class DirectPaymnentResponse
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public DirectPaymnentResponseData data { get; set; }
    }

    public class DataGenerateCardOutputDTO
    {
        public string transaction_id { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string date_time { get; set; }
        public List<List<TransactionPaymentRequestDetailsListOutputDTO>> details_list { get; set; }
    }

    public class GenerateCardOutputDTO
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public DataGenerateCardOutputDTO data { get; set; }
    }
    public class TransactionPaymentRequestDetailsListOutputDTO
    {

        public string key { get; set; }
        public string value { get; set; }
    }
    public class GenerateCardTestInputDTO
    {
        public string lang { get; set; }
        public int service_id { get; set; }
        public int quantity { get; set; }
        public double amount { get; set; }
        public string external_id { get; set; }
    }
    public class TransactionInqueryRequestDataOutputDTO
    {
        public string transaction_id { get; set; }
        public int status { get; set; }
        public string status_text { get; set; }
        public string date_time { get; set; }
        public string info_text { get; set; }
        public double amount { get; set; }
        public double min_amount { get; set; }
        public double max_amount { get; set; }
    }
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class PaymentResponseData
    {
        public string transaction_id { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string date_time { get; set; }
        public List<List<object>> details_list { get; set; }
    }

    public class PaymentResponseRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public PaymentResponseData data { get; set; }
    }

    /**************/

    public class GetServiceListModel
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public DataServiceOutputDTO data { get; set; }
    }

    public class ServiceChargeListOutputDTO
    {
        public double from { get; set; }
        public double to { get; set; }
        public double charge { get; set; }
        public double slap { get; set; }
        public bool percentage { get; set; }
    }

    public class ServiceListOutputDTO
    {
        public int id { get; set; }
        public int provider_id { get; set; }
        public string name { get; set; }
        public string name_ar { get; set; }
        public string price_type { get; set; }
        public List<double> service_value_list { get; set; }
        public int sort_order { get; set; }
        public bool inquiry_required { get; set; }
        public List<ServiceChargeListOutputDTO> service_charge_list { get; set; }
        public double? min_value { get; set; }
        public double? max_value { get; set; }
        public double? default_value { get; set; }
    }

    public class DataServiceOutputDTO
    {
        public List<ServiceListOutputDTO> service_list { get; set; }
    }

    /*****************/
    public class TOPUPElectronicChargerOutputDTO
    {
        public string TransactionId { get; set; }
        public string Message { get; set; }
        public string Invoice_num { get; set; }
        public string Code { get; set; }
        public string Mobile { get; set; }
        public string Value { get; set; }
        public string Service_name { get; set; }
        public string totalWithAddedMoney { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string ProviderTransactionId { get; set; }
    }
    public class RequestResponseLog
    {
        public int Id { get; set; }
        public int RequestType { get; set; }
        public string RequestTypeName { get; set; }
        public string ServiceID { get; set; }
        public string Mobile { get; set; }
        public string TransactionID { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
        public string Amount { get; set; }
        public int Status { get; set; }
        public string RequestID { get; set; }
        public string ErrorCode { get; set; }
    }

    public enum RequestType
    {
        Topup = 1,
        Voucher = 2,
        Bill = 3,
        WEInternetExtension = 4,
        Inquiry = 5,
        Fees = 6,
        Payment = 7
    }

    public enum LogTypeID
    {
        MyRequestInquire = 1,
        MyResponseInquire = 2,
        ClientResponseInquire = 3,
        MyRequestPayment = 1,
        MyResponsePayment = 2,
        ClientResponsePayment = 3
    }

    /********************************/

    public class FeesOutputDTO
    {
        public string value { get; set; }
        public string amount { get; set; }
        public string code { get; set; }
        public string message { get; set; }
    }
    public class TransactionPaymentRequestDataOutputDTO
    {
        public string transaction_id { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string date_time { get; set; }
        public List<List<TransactionPaymentRequestDetailsListOutputDTO>> details_list { get; set; }
    }

    public class TransactionPaymentRequestOutputDTO
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public TransactionPaymentRequestDataOutputDTO data { get; set; }
    }
    public class BeeInquiryResponse
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public InquiryResponseData data { get; set; }
    }
    public class InquiryResponseData
    {
        public string transaction_id { get; set; }
        public int status { get; set; }
        public string status_text { get; set; }
        public string date_time { get; set; }
        public string info_text { get; set; }
        public double amount { get; set; }
        public double min_amount { get; set; }
        public double max_amount { get; set; }
    }


    public class MasaryRequest
    {
        public string lang { get; set; }
        public int serviceId { get; set; }
        public double amount { get; set; }
        public List<string> parameterInput { get; set; }
        public string externalId { get; set; }
        public bool IsPayAfterInquire { get; set; }
    }
    public class TransactionInqueryRequestOutputDTO
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public TransactionInqueryRequestDataOutputDTO data { get; set; }
    }
}
