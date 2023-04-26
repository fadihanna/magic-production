using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class CategoryServiceList
    {
        public int category_id { get; set; }
        public int service_id { get; set; }
    }

    public class CategoryServiceListData
    {
        public List<CategoryServiceList> category_service_list { get; set; }
    }

    public class CategoryServiceListRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public CategoryServiceListData data { get; set; }
    }


}