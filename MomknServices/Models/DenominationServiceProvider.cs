using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class DenominationServiceProvider
    {

        public int ID { get; set; }
        public int DenominationID { get; set; }
        public int ServiceProviderID { get; set; }
        public decimal Balance { get; set; }
        public int Status { get; set; }
        public string ProviderCode { get; set; }
        public decimal ProviderAmount { get; set; }
        public int OldServiceId { get; set; }
        public bool ProviderHasFees { get; set; }
        public string NameAr { get; set; }
        public int Partner { get; set; }

    }
}