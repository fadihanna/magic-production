using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class Denomination
    {

        public int ID { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public decimal Value { get; set; }
        public int ServiceID { get; set; }
        public string OldDenominationID { get; set; }
        public int PaymentTypeID { get; set; }
        public int Status { get; set; }
        public int CurrencyID { get; set; }
        public decimal APIValue { get; set; }
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
        public int Interval { get; set; }
        public bool Inquirable { get; set; }

        public int BillPaymentModeID { get; set; }

        public string PathClass { get; set; }
        public int Partner { get; set; }
    }


    public class DenominationResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }

        public List<Denomination> DenominationList { get; set; }

    }
}