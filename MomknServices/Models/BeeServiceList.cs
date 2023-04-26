using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ServiceChargeList
    {
        public double from { get; set; }
        public int to { get; set; }
        public double charge { get; set; }
        public double slap { get; set; }
        public bool percentage { get; set; }
    }

    public class BeeServiceList
    {
        public int id { get; set; }
        public int provider_id { get; set; }
        public string name { get; set; }
        public string name_ar { get; set; }
        public string price_type { get; set; }
        public List<double> service_value_list { get; set; }
        public int sort_order { get; set; }
        public bool inquiry_required { get; set; }
        public List<ServiceChargeList> service_charge_list { get; set; }
        public double? min_value { get; set; }
        public double? max_value { get; set; }
        public double? default_value { get; set; }
    }

    public class ServiceListData
    {
        public List<BeeServiceList> service_list { get; set; }
    }

    public class ServiceListRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public ServiceListData data { get; set; }
    }


}