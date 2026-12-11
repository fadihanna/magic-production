using System;
using System.Collections.Generic;

namespace MomknServices.Models
{
    /// <summary>
    /// Enumeration representing the supported Telecom service providers.
    /// </summary>
    public enum TelecomProviderType
    {
        Unknown = 0,
        Landline = 1,              // المصرية للاتصالات - فواتير الأرضي (Telecom Egypt Landline)
        WeDsl = 2,                 // فواتير WE إنترنت (TE Data / WE DSL)
        OrangeMobile = 7,          // أورانج محمول أفراد (Orange Mobile Individuals)
        OrangeDsl = 22,            // أورانج DSL (Orange DSL / Link Egypt)
        EtisalatDsl = 24,          // اتصالات DSL (Etisalat DSL)
        VodafoneMobile = 26,       // فودافون محمول (Vodafone Mobile)
        EtisalatMobile = 29,       // اتصالات محمول (Etisalat Mobile)
        OrangeReseller = 49,       // أورانج ريسيلر (Orange Reseller)
        WeExtraQuota = 143,        // إضافة سعة وي (WE Extra Quota)
        VodafoneDsl = 198,         // فودافون DSL (Vodafone DSL)
        OrangeCorporate = 250,     // أورانج محمول شركات (Orange Mobile Corporate)
        WeMobile = 638,            // وي محمول (WE Mobile)
        UnifiedService = 9999      // خدمة موحدة عامة (NOOR DSL أو أي خدمة تعتمد BaseConnectionApiForServices)
    }

    /// <summary>
    /// Unified request model for Telecom Bill Inquiry.
    /// </summary>
    public class TelecomBillInquiryRequest : InquiryRequest
    {
        public TelecomBillInquiryRequest()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string Provider { get; set; }
        public string Tele_code { get; set; }
        public string Tele_number { get; set; }
        public string Mobile { get; set; }
        public string RequestID { get; set; }
        public string ServiceType { get; set; } // "mob", "int"
        public int? QuotaID { get; set; }
        public int? OrangeBillType { get; set; } // 0 = Individuals, 1 = Corporate
        public bool? IsCorporate { get; set; }
        public string Language { get; set; } = "ar";
    }

    /// <summary>
    /// Unified request model for Telecom Bill Fees calculation.
    /// </summary>
    public class TelecomBillFeesRequest : FeesRequest
    {
        public TelecomBillFeesRequest()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string Provider { get; set; }
        public string BillingAccount { get; set; }
        public string Tele_code { get; set; }
        public string Tele_number { get; set; }
        public string Mobile { get; set; }
        public string ServiceType { get; set; }
        public int? OrangeBillType { get; set; }
        public bool? IsCorporate { get; set; }
    }

    /// <summary>
    /// Unified request model for Telecom Bill Payment.
    /// </summary>
    public class TelecomBillPaymentRequest : PaymentRequest
    {
        public TelecomBillPaymentRequest()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string Provider { get; set; }
        public string Tele_code { get; set; }
        public string Tele_number { get; set; }
        public string Mobile { get; set; }
        public string RequestID { get; set; }
        public string ServiceType { get; set; }
        public int? QuotaID { get; set; }
        public int? OrangeBillType { get; set; }
        public bool? IsCorporate { get; set; }
        public decimal? TotalAmount { get; set; }
        public string ServiceVersion { get; set; }
        public string ServiceCharge { get; set; }
    }

    /// <summary>
    /// Unified response model for Telecom Bill Inquiry across all providers.
    /// Inherits standard InquiryResponse for complete compatibility with modern app clients.
    /// </summary>
    public class TelecomBillInquiryResponse : InquiryResponse
    {
        public TelecomBillInquiryResponse()
        {
            Data = new List<data>();
            Invoices = new List<Invoices>();
            Packages = new List<ExtraQuotaPackage>();
        }

        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Provider { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public string ProviderFooter { get; set; }
        public List<ExtraQuotaPackage> Packages { get; set; }
        public object RawResponse { get; set; }
    }

    /// <summary>
    /// Unified response model for Telecom Bill Fees across all providers.
    /// </summary>
    public class TelecomBillFeesResponse : FeesResponse
    {
        public TelecomBillFeesResponse()
        {
            Data = new List<data>();
        }

        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string StringBrn { get; set; }
        public string CenterID { get; set; }
        public string StringFees { get; set; }
        public string StringAmount { get; set; }
        public string StringTotalAmount { get; set; }
        public string StringCode { get; set; }
    }

    /// <summary>
    /// Unified response model for Telecom Bill Payment across all providers.
    /// Inherits SIPayRes for complete compatibility with payment verification and receipts.
    /// </summary>
    public class TelecomBillPaymentResponse : SIPayRes
    {
        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public decimal Fees { get; set; }
        public decimal TotalAmount { get; set; }
        public object RawResponse { get; set; }
    }
}
