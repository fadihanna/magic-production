
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class NewsList
    {


        public NewsList()
    {
        NewsDet = new List<News>();

    }

      public   string Code { get; set; }
      public  string Message { get; set; }

        public List<News> NewsDet { get; set; }




       
    }
}