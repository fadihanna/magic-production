using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class CategoryList
    {
        public int id { get; set; }
        public string name { get; set; }
        public string name_ar { get; set; }
    }

    public class CategoryListData
    {
        public List<CategoryList> category_list { get; set; }
    }

    public class CategoryListRoot
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public CategoryListData data { get; set; }
    }
}