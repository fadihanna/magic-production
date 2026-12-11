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
        public decimal MaxAmount { get; set; } =1000000;
        public int Brn { get; set; }
        public string StringBrn { get; set; }
        public List<data> Data { get; set; }

        public List<Invoices> Invoices { get; set; }
        public string epaybillrec { get; set; }
        //  public string MobileNumber { get; set; } // added by george for fawry
        public string asyncReqyestId { get; set; } // added by george for fawry
        public string extraBillingAcctKey { get; set; } // added by george for fawry
        public string pmtrefInfo { get; set; } // added by george for fawry
        public string billerTypeCode { get; set; } // added by george for fawry
        public string extraBillingAcctKey2 { get; set; } // added by george for fawry insurance
        public string extraBillingAcctKey3 { get; set; } //added by george for fawry insurance
        public string extraBillingAcctKey4 { get; set; } // added by george for fawry insurance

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
        public string ExtraFlag { get; set; }
        public string DateFrom { get; set; }

        public string DateTo { get; set; }

        public string ServiceListVersion { get; set; }

        public List<data> Data { get; set; }

    }
}