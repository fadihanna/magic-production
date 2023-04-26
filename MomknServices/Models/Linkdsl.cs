using System;


namespace MomknServices.Models
{
    public class Linkdsl
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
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

        private string customer_Code;
        public string Customer_Code
        {
            get { return customer_Code; }
            set { customer_Code = value; }
        }

        private string customer_name;
        public string Customer_name
        {
            get { return customer_name; }
            set { customer_name = value; }
        }

        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string total_Amount;
        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }

        private string mobile;
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        private string phone;
        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        private string request_id;
        public string Request_id
        {
            get { return request_id; }
            set { request_id = value; }
        }

        private string invoice_num;
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string userId;
         public string UserId
        {
            get { return userId; }
            set { userId = value; }
        }


         private string centerID;
         public string CenterID
         {
             get { return centerID; }
             set { centerID = value; }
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

         private string addedTime=DateTime.Now.ToString();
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

         private string servId;
         public string ServId
         {
             get { return servId; }
             set { servId = value; }
         }

       
    }

    public class OrangeInquiryADSLOutputDTO
    {
        public string statusCode { get; set; }
        public string statusDescription { get; set; }
        public string pgId { get; set; }
        public string totalDueAmount { get; set; }
        public string minAmount { get; set; }
        public string fullLandline { get; set; }
        public string dslUsername { get; set; }
        public string ucId { get; set; }
        public string csId { get; set; }

    }
    public class OrangePaymentADSLOutputDTO
    {
        public string statusCode { get; set; }
        public string statusDescription { get; set; }
        public string externalTrxId { get; set; }
        public string branchId { get; set; }
        public string landlineNumber { get; set; }
        public string ucId { get; set; }
        public string requestedAmount { get; set; }
        public string adslInquiryPgId { get; set; }
        public string pgId { get; set; }
        public int creditedAmount { get; set; }
        public int debitedAmount { get; set; }
        public string fullLandline { get; set; }
        public string dslUsername { get; set; }
        public string csId { get; set; }

    }
}