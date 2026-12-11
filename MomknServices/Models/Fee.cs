using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{

    public class ServiceFees
    {
        public string Code { get; set; }
        public decimal DefaultFees { get; set; }
        public List<FeesDetail> Fees { get; set; }
    }
    public class FeesDetail
    {
        public decimal From { get; set; }
        public decimal To { get; set; }
        public decimal Charge { get; set; }
        public decimal Slap { get; set; }
        public bool Percentage { get; set; }
    }

    public class Fee
    {
      
        private int feesTypeID;
        public int FeesTypeID
        {
            get { return feesTypeID; }
            set { feesTypeID = value; }
        }

        private string feesTypeName;
        public string FeesTypeName
        {
            get { return feesTypeName; }
            set { feesTypeName = value; }
        }


        private decimal fees;
        public decimal Fees
        {
            get { return fees; }
            set { fees = value; }
        }
   

    }

    public class FeesResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }

        public FeesResponse()
        {
            Data = new List<data>();
        }

        public List<data> Data { get; set; }
        public decimal Amount { get; set; }
        public decimal Fees { get; set; }
        public decimal TotalAmount { get; set; }
        public int Brn { get; set; }

    }

    public class FeesRequest
    {

        public FeesRequest()
        {
            Data = new List<data>();
        }


        public decimal Amount { get; set; }
        public string Version { get; set; }

        public string ServiceListVersion { get; set; }


        public List<data> Data { get; set; }

        public int Brn { get; set; }


        public string Language = "ar";

    }

    public class FeesBalanceRequest
    {

        public FeesBalanceRequest()
        {
            Data = new List<data>();
        }

        public int AccountIDTo { get; set; }
        public decimal Amount { get; set; }
        public string Version { get; set; }

        public string ServiceListVersion { get; set; }


        public List<data> Data { get; set; }

        public int Brn { get; set; }


        public string Language = "ar";

    }

}