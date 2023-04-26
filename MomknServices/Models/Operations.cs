
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class Operations
    {
        

        private string id;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }


        private string centerId;
        public string CenterId
        {
            get { return centerId; }
            set { centerId = value; }
        }


        private string action_name;
        public string Action_name
        {
            get { return action_name; }
            set { action_name = value; }
        }


        private string amount_value;
        public string Amount_value
        {
            get { return amount_value; }
            set { amount_value = value; }
        }
    

     




       
    }

    public class OperationsList
    {
        public List<Operations> Operations { get; set; }


        public OperationsList()
        {
            Operations = new List<Operations>();
        }



        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }



    }
}