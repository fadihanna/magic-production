
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class TopupValue
    {

        private string value_amount;
        public string Value
        {
            get { return value_amount; }
            set { value_amount = value; }
        }


        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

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


    public class TopupFees
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string Value { get; set; }
        public string NetworkId { get; set; }
        public string Id { get; set; }


    }


    public class TopupType
    {
        public TopupType()
        {
            Topup = new List<TopupList>();
        }
        public List<TopupList> Topup { get; set; }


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
    public class TopupList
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


    public class TopupCat
    {
        public TopupCat()
        {
            Topup = new List<TopupCatList>();
        }
       
        public List<TopupCatList> Topup { get; set; }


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
    public class TopupCatList
    {
        private string val;
        public string Val
        {
            get { return val; }
            set { val = value; }
        }

        private string price;
        public string Price
        {
            get { return price; }
            set { price = value; }
        }

        private string id;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }
    }

    public class TopupTypeInq
    {


        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar"; 
        public int Provider { get; set; }
        public string ServiceType { get; set; }
             
    }
    public class TopupCatInq
    {


        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public int Id { get; set; }
      
    }
}