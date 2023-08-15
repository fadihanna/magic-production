using MomknServices.DBLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
  
    public class InquiryResponse
    {
        public InquiryResponse()
        {
            Data = new List<data>();
        }

       
        public int Code { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
        public string BillingAccount { get; set; }
        public string NationalId { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal fees { get; set; }
        public decimal MaxAmount { get; set; } = 100000;
        public int Brn { get; set; }
        public string StringBrn { get; set; }
        public List<data> Data { get; set; }

        public List<Invoices> Invoices { get; set; }

    }

    public class Invoices
    {
        public Invoices()
        {
            Data = new List<data>();
        }

        public List<data> Data { get; set; }
        public decimal Amount { get; set; }
        public decimal openAmount { get; set; }
        public int Sequence { get; set; }

    }

    public class InquiryRequest
    {

        public InquiryRequest()
        {
            Data = new List<data>();
        }

        public string BillingAccount { get; set; }
        public string Version { get; set; }
        public string NationalId { get; set; }
        public string DateFrom { get; set; }

        public string DateTo { get; set; }

        public string ServiceListVersion { get; set; }

        public List<data> Data { get; set; }

    }
}