using MomknServices.Controllers;
using System;
using System.Collections.Generic;

namespace MomknServices.Models
{
    public class Zaha
    {

    }

    class InquiryZaha
    {

        public string billingAccount { get; set; }
        public int requestID { get; set; }
        public string userName { get; set; }
        public string password { get; set; }
        public InquiryZaha()
        {
            data = new List<SwitchData>();
        }
      
        public List<SwitchData> data { get; set; }
    }


    class PaymentZaha : InquiryZaha
    {
      

        public decimal amount { get; set; }
        

    }
}