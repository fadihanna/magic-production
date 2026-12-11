

namespace MomknServices.Models
{
    public class Telecom
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        private string ReturnCode;
        public string returnCode
        {
            get { return ReturnCode; }
            set { ReturnCode = value; }
        }

        private string ReturnMessage;
        public string returnMessage
        {
            get { return ReturnMessage; }
            set { ReturnMessage = value; }
        }

        private string InvoiceTotal;
        public string invoiceTotal
        {
            get { return InvoiceTotal; }
            set { InvoiceTotal = value; }
        }

        private string AccountName;
        public string accountName
        {
            get { return AccountName; }
            set { AccountName = value; }
        }

        public string PhoneNumber;
        public string phoneNumber
        {
            get { return PhoneNumber; }
            set { PhoneNumber = value; }
        }
        private string Message;
        public string message
        {
            get { return Message; }
            set { Message = value; }
        }


        private string Invoice_num;
         public string invoice_num 
        {
            get { return Invoice_num; }
            set { Invoice_num = value; }
        }

         private string BRN="";
         public string brn
         {
             get { return BRN; }
             set { BRN = value; }
         }


         private string AddedMoney;
         public string addedmoney
         {
             get { return AddedMoney; }
             set { AddedMoney = value; }
         }


         private string TotalWithAddedMoney;
         public string totalWithAddedMoney
         {
             get { return TotalWithAddedMoney; }
             set { TotalWithAddedMoney = value; }
         }


         private string tele_code;
         public string Tele_code
         {
             get { return tele_code; }
             set { tele_code = value; }
         }

         private string tele_number;
         public string Tele_number
         {
             get { return tele_number; }
             set { tele_number = value; }
         }

         private string addedTime;
         public string AddedTime
         {
             get { return addedTime; }
             set { addedTime = value; }
         }

         private string balanceNow="";
         public string BalanceNow
         {
             get { return balanceNow; }
             set { balanceNow = value; }
         }


        private string providerFooter;

        public string ProviderFooter
        {
            get { return providerFooter; }
            set { providerFooter = value; }
        }

    }
}