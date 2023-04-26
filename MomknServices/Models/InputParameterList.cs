using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class InputParameterList
    {
        public int service_id { get; set; }
        public string key { get; set; }
        public string name { get; set; }
        public string name_ar { get; set; }
        public int position { get; set; }
        public bool visible { get; set; }
        public bool required { get; set; }
        public string parameter_type { get; set; }
        public bool client_id { get; set; }
        public string default_value { get; set; }
        public int min_length { get; set; }
        public int max_length { get; set; }
        public bool confirm_required { get; set; }
    }

    public class InputParameterListData
    {
        public List<InputParameterList> input_parameter_list { get; set; }
    }

    public class InputParameterListRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public InputParameterListData data { get; set; }
    }


}