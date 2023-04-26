
using System.Collections.Generic;


namespace MomknServices.Models
{
    




   
    public class Reason
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        private string id;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }
    }


    public class ReasonList
    {
        public ReasonList()
        {
            Reasons = new List<Reason>();
        }

        public List<Reason> Reasons { get; set; }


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
  

    public class RefundInq
    {

        public string Language = "ar";
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public int ServId { get; set; }
       
             
    }


  

   
}