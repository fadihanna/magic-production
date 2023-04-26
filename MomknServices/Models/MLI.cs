using System;
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class MLI
    {
 
    }

    public class MLIInqReq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string BillReference { get; set; }
        public string BillerId { get; set; }
        public string ReturnList { get; set; }
      

    }

    public class MLIPayReq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string Amount { get; set; }
        public string RequestId { get; set; }
        public string Mobile { get; set; }
        public string Reference { get; set; }
        public string HostTransactionId = "0";

        

    }


    public class Policy
    {
        private string totalwithaddedMoney;
        public string TotalWithAddedMoney
        {
            get { return totalwithaddedMoney; }
            set { totalwithaddedMoney = value; }
        }

        private string total_Amount;
        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }

        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string reference;
        public string Reference
        {
            get { return reference; }
            set { reference = value; }
        }
    }
  
    public class MLIRes
    {

        public MLIRes()
        {
            Invoices = new List<Policy>();
        }
        public List<Policy> Invoices { get; set; }

        private string invoice_num = "";
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message = "";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private string accountName;
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }

        private string addedTime = DateTime.Now.ToString();
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string requestId;
        public string RequestId
        {
            get { return requestId; }
            set { requestId = value; }
        }

        private string balanceNow = "";
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

        private Service serv;
        public Service Serv
        {
            get { return serv; }
            set { serv = value; }
        }

        private string billReference;
        public string BillReference
        {
            get { return billReference; }
            set { billReference = value; }
        }



    }

    public class MLIPayRes
    {

        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        private string invoice_num = "";
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message = "";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private string accountName;
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }

        private string addedTime = DateTime.Now.ToString();
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string requestId;
        public string RequestId
        {
            get { return requestId; }
            set { requestId = value; }
        }

        private string balanceNow = "";
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

        private Service serv;
        public Service Serv
        {
            get { return serv; }
            set { serv = value; }
        }

        private string totalwithaddedMoney;
        public string TotalWithAddedMoney
        {
            get { return totalwithaddedMoney; }
            set { totalwithaddedMoney = value; }
        }

        private string total_Amount;
        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }



        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string billReference;
        public string BillReference
        {
            get { return billReference; }
            set { billReference = value; }
        }

    }



    public class MLIModelRes
    {

        public string @ref { get; set; }
        public string code { get; set; }
       

        public DataMLIRes data { get; set; }
        public string id { get; set; }
    }

    public class DataMLIRes
    {
        public string policyOwnerName { get; set; }
        public string depositeAmtTillDate { get; set; }
        public string due_amount { get; set; }
        public string premiumAmountDue { get; set; }
       


    }
}