using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models.ABA
{
    public class ABAInquiryRequest
    {
        public string username { get; set; }
        public string password { get; set; }
        public string sender { get; set; }
        public DateTime clientDt { get; set; }
        public string billingAcct { get; set; }
    }
    public class BillAmt
    {
        public decimal amt { get; set; }
    }

    public class BillInfo
    {
        public BillAmt billAmt { get; set; }
    }

    public class BillRec
    {
        public string billingAcct { get; set; }
        public BillInfo billInfo { get; set; }
    }

    public class CustomProperty
    {
        public string key { get; set; }

        public string value { get; set; }
    }

    public class ABAInquiryResponce
    {
        public Status status { get; set; }
        public string serverDt { get; set; }
        public List<CustomProperty> customProperties { get; set; }
        public List<BillRec> billRec { get; set; }
    }

    public class PmtAmt
    {
        public decimal amt { get; set; }
    }

    public class PmtInfo
    {
        public string billingAcct { get; set; }
        public PmtAmt pmtAmt { get; set; }
    }

    public class PmtRec
    {
        public PmtInfo pmtInfo { get; set; }
    }

    public class ABAPaymentRequest
    {
        public string username { get; set; }
        public string password { get; set; }
        public string sender { get; set; }
        public DateTime clientDt { get; set; }
        public string rqUID { get; set; }
        public List<PmtRec> pmtRec { get; set; }
    }

    public class ABAPaymentResponce
    {
        public Status status { get; set; }
        public string msgCode { get; set; }
        public string serverDt { get; set; }
        public string rqUID { get; set; }
        public List<CustomProperty> customProperties { get; set; }
    }

    public class Status
    {
        public string statusCode { get; set; }
        public string description { get; set; }
    }
}