using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class DenominationProviderConfiguration
    {

        public int ID { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public int DenominationProviderID { get; set; }

    }
}