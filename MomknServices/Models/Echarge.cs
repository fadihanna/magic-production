

namespace MomknServices.Models
{
    public class Echarge
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

      

        private string invoice_num;
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }


        private string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }
        public string ProviderFooter { get; set; }
        private string mobile;
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        private string val;
        public string Value
        {
            get { return val; }
            set { val = value; }
        }

        private string serv_name;
        public string Service_name
        {
            get { return serv_name; }
            set { serv_name = value; }
        }


        private string TotalWithAddedMoney;
        public string totalWithAddedMoney
        {
            get { return TotalWithAddedMoney; }
            set { TotalWithAddedMoney = value; }
        }


        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string balanceNow;
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

       
          private string providertransactionId;
          public string ProviderTransactionId
          {
              get { return providertransactionId; }
              set { providertransactionId = value; }
          }

       
    }
}