using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class OutputParameterList
    {
        public int service_id { get; set; }
        public string key { get; set; }
        public string name { get; set; }
        public string name_ar { get; set; }
        public int position { get; set; }
        public bool visible { get; set; }
        public bool printable { get; set; }
    }

    public class OutputParameterListData
    {
        public List<OutputParameterList> output_parameter_list { get; set; }
    }

    public class OutputParameterListRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public OutputParameterListData data { get; set; }
    }


}