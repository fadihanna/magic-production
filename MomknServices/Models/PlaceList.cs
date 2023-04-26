
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class PlaceList
    {


       public PlaceList()
        {
            Places = new List<Place>();
        }

        public List<Place> Places { get; set; }

        private string code;

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message;

        public string Message
        {
            get { return message; }
            set { message = value; }
        }

       
    }
}