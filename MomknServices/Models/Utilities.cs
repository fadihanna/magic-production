using System;
using System.Collections.Generic;

namespace MomknServices.Models
{
    /// <summary>
    /// Enumeration representing the supported Utilities categories.
    /// </summary>
    public enum UtilityCategory
    {
        Unknown = 0,
        Electricity = 1,
        Water = 2,
        Gas = 3
    }

    /// <summary>
    /// Unified service item returned by GetServices for Electricity, Water, and Gas.
    /// </summary>
    public class UtilityServiceItem : Serv
    {
        public string Category { get; set; }
        public int ParentServiceId { get; set; }
        public bool SupportsFeesStep { get; set; }
        public bool SupportsPartialBills { get; set; }
        public bool SupportsAddReading { get; set; }
    }

    /// <summary>
    /// Unified response model for Utilities GetServices.
    /// </summary>
    public class UtilityServicesResponse
    {
        public UtilityServicesResponse()
        {
            Services = new List<UtilityServiceItem>();
        }

        public string Code { get; set; }
        public string Message { get; set; }
        public string Category { get; set; }
        public List<UtilityServiceItem> Services { get; set; }
    }

    /// <summary>
    /// Unified request model for Utilities Inquiry (Electricity, Water, Gas).
    /// </summary>
    public class UtilityInquiryRequest : InquiryRequest
    {
        public UtilityInquiryRequest()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string Category { get; set; }          // "electricity", "water", "gas"
        public string Account_number { get; set; }    // Legacy Electricity/Water field
        public string RegisterNo { get; set; }        // Legacy Petrotrade field
        public string MobileNo { get; set; }          // Legacy Petrotrade field
        public string Mobile { get; set; }
        public string Request_id_inquiry { get; set; } // Optional: for bill selection / partial inquiry
        public string BillRecId { get; set; }
        public string PaymentRefInfo { get; set; }
        public string Sequences { get; set; }
        public string Language { get; set; } = "ar";
    }

    /// <summary>
    /// Unified request model for Utilities Fees calculation (Electricity, Water, Gas).
    /// </summary>
    public class UtilityFeesRequest : FeesRequest
    {
        public UtilityFeesRequest()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string Category { get; set; }
        public string BillingAccount { get; set; }
        public string Account_number { get; set; }
        public string Request_id_inquiry { get; set; }
        public string BillRecId { get; set; }
        public string PaymentRefInfo { get; set; }
        public string Sequences { get; set; }
    }

    /// <summary>
    /// Unified request model for Utilities Payment (Electricity, Water, Gas).
    /// </summary>
    public class UtilityPaymentRequest : PaymentRequest
    {
        public UtilityPaymentRequest()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string Category { get; set; }
        public string Account_number { get; set; }
        public string AccountName { get; set; }
        public string Address { get; set; }
        public string Due_Date { get; set; }
        public string Bills_Count { get; set; }
        public string EPay_Bill_Record_ID { get; set; }
        public string Bill_Number_val { get; set; }
        public string Default_Amount { get; set; }
        public string EFinance_Fees { get; set; }
        public string Request_id_inquiry { get; set; }
        public string PaymentRefInfo { get; set; }
        public string Network_id { get; set; }
        public string Mobile_no { get; set; }
        public string RequestId { get; set; } // Petrotrade legacy format "ourRequestId|transactionId"
    }

    /// <summary>
    /// Unified response model for Utilities Inquiry across Electricity, Water, and Gas.
    /// </summary>
    public class UtilityInquiryResponse : InquiryResponse
    {
        public UtilityInquiryResponse()
        {
            Data = new List<data>();
            Invoices = new List<Invoices>();
        }

        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Category { get; set; }
        public string Provider { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public decimal Amount { get; set; }
        public string RequestIdInquiry { get; set; }
        public string EPayBillRecordId { get; set; }
        public string PaymentRefInfo { get; set; }
        public string BillsCount { get; set; }
        public string ProviderFooter { get; set; }
        public object RawResponse { get; set; }
    }

    /// <summary>
    /// Unified response model for Utilities Fees across Electricity, Water, and Gas.
    /// </summary>
    public class UtilityFeesResponse : FeesResponse
    {
        public UtilityFeesResponse()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Category { get; set; }
        public string StringBrn { get; set; }
        public string CenterID { get; set; }
        public string StringFees { get; set; }
        public string StringAmount { get; set; }
        public string StringTotalAmount { get; set; }
        public string StringCode { get; set; }
        public string RequestIdInquiry { get; set; }
    }

    /// <summary>
    /// Unified response model for Utilities Payment across Electricity, Water, and Gas.
    /// </summary>
    public class UtilityPaymentResponse : SIPayRes
    {
        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Category { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public decimal Fees { get; set; }
        public decimal TotalAmount { get; set; }
        public object RawResponse { get; set; }
    }
}
