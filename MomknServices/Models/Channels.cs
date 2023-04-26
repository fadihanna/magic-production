
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class Channel
    {


        private string service_name;
        public string Service_Name
        {
            get { return service_name; }
            set { service_name = value; }
        }


        private int service_id;
        public int Service_ID
        {
            get { return service_id; }
            set { service_id = value; }
        }

        private int payment_type;
        public int Payment_Type
        {
            get { return payment_type; }
            set { payment_type = value; }
        }
    }

    public class ChannelsList
    {


        public ChannelsList()
        {
            Channels = new List<Channel>();
        }

        public List<Channel> Channels { get; set; }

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



    public class PaymentType
    {


        private int Id;
        public int ID
        {
            get { return Id; }
            set { Id = value; }
        }

        private string payment_type;
        public string Payment_Type
        {
            get { return payment_type; }
            set { payment_type = value; }
        }
    }

    public class PaymentTypeList
    {


        public PaymentTypeList()
        {
            PaymentTypes = new List<PaymentType>();
        }

        public List<PaymentType> PaymentTypes { get; set; }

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