

namespace MomknServices.Models
{
    public class Invoice
    {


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

        private string PhoneNumber;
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

        private string Period;
        public string period
        {
            get { return Period; }
            set { Period = value; }
        }

        private string LastActiveADSLExpiryDate;
        public string lastActiveADSLExpiryDate
        {
            get { return LastActiveADSLExpiryDate; }
            set { LastActiveADSLExpiryDate = value; }
        }

        private string NewExpiryDateAfterRenewal;
        public string newExpiryDateAfterRenewal
        {
            get { return NewExpiryDateAfterRenewal; }
            set { NewExpiryDateAfterRenewal = value; }
        }

        private string Invoice_num;
        public string invoice_num 
        {
            get { return Invoice_num; }
            set { Invoice_num = value; }
        }

        private string BRN;
        public string brn
        {
            get { return BRN; }
            set { BRN = value; }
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

        private string TotalWithAddedMoney;
        public string totalWithAddedMoney
        {
            get { return TotalWithAddedMoney; }
            set { TotalWithAddedMoney = value; }
        }


        private string AddedMoney;
        public string addedmoney
        {
            get { return AddedMoney; }
            set { AddedMoney = value; }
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

        private string mobile;
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }
       
    }
}