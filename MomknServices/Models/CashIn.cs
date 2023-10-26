using System;


namespace MomknServices.Models
{
    public class CashIn
    {

    }

    public class CashInInqReq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";

        public string BillReference { get; set; }
        public string BillerId { get; set; }
      

    }

    public class CashInPayReq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string Amount { get; set; }
        public string RequestId { get; set; }
        public string HostTransactionId = "0";


    }


  
    public class CashInRes
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        } 
        private string allowopen;
        public string AllowOpen
        {
            get { return allowopen; }
            set { allowopen = value; }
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




        private string invoice_num = "";
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string allowpartial;
        public string AllowPartial
        {
            get { return allowpartial; }
            set { allowpartial = value; }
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

        private string ref_Info;
        public string Ref_Info
        {
            get { return ref_Info; }
            set { ref_Info = value; }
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


        private string servId = "";
        public string ServId
        {
            get { return servId; }
            set { servId = value; }
        }


        private Service serv;
        public Service Serv
        {
            get { return serv; }
            set { serv = value; }
        }
    }
    public class CashInInqModelRes
    {

        public string @ref { get; set; }
        public string code { get; set; }


        public DataModelRes d { get; set; }
    }
    public class DataModelRes
    {
        public string cashin_amount { get; set; }
        public string client_name { get; set; }
        public string bill_reference { get; set; }

        public string biller_name { get; set; }
        public string biller_id { get; set; }
        public string allow_partial_payment { get; set; }
        public string allow_open { get; set; }
        public string order_name { get; set; }

 
  
  
 
    }
}