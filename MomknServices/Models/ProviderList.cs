using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class ProviderList
    {
        public int id { get; set; }
        public string name { get; set; }
        public string name_ar { get; set; }
    }

    public class ProviderListData
    {
        public int service_version { get; set; }
        public List<ProviderList> provider_list { get; set; }
    }

    public class ProviderListRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public ProviderListData data { get; set; }
    }


}