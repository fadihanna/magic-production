using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class InquiryBill
    {

        public int ID { get; set; }
        public decimal Amount { get; set; }
        public int Sequence { get; set; }
        public int ProviderServiceResponseID { get; set; }
     

    }
}