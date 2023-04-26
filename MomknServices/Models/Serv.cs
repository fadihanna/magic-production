
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class Serv
    {

        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        private string val_money;
        public string Value_money
        {
            get { return val_money; }
            set { val_money = value; }
        }

        private string deduct;
        public string Deduct
        {
            get { return deduct; }
            set { deduct = value; }
        }

        private string provider;
        public string Provider
        {
            get { return provider; }
            set { provider = value; }
        }


        private string status_code;
        public string Status_code
        {
            get { return status_code; }
            set { status_code = value; }
        }

        private string status_message;
        public string Status_message
        {
            get { return status_message; }
            set { status_message = value; }
        }

        private string balance_now;
        public string Balance_now
        {
            get { return balance_now; }
            set { balance_now = value; }
        }


        private string invoice_num;
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string service_ID;
        public string Service_ID
        {
            get { return service_ID; }
            set { service_ID = value; }
        }

        private string biller_Id;
        public string Biller_Id
        {
            get { return biller_Id; }
            set { biller_Id = value; }
        }
        private string serviceType;
        public string ServiceType
        {
            get { return serviceType; }
            set { serviceType = value; }
        }

    }

    public class ServList
    {


        public ServList()
        {
            Services = new List<Serv>();
        }

        public List<Serv> Services { get; set; }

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