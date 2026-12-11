using System;
using System.Collections.Generic;


namespace MomknServices.Models
{
  
    public class TopUpReq
    {
        public string Language = "ar";
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public int Page { get; set; }
        public int CountPage { get; set; }

        public string  BillingAccount { get; set; }

        public DateTime From { get; set; }
        public DateTime To { get; set; }

    }
    public class TopUpList
    {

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


        private int totalCount;
        public int TotalCount
        {
            get { return totalCount; }
            set { totalCount = value; }
        }



        public TopUpList()
        {
            TopUpDetails = new List<TopUpDetail>();
        }
        public List<TopUpDetail> TopUpDetails { get; set; }





    }


    public class TopUpDetail
    {
        public string ProviderFooter { get; set; }

        private string rowNumber;
        public string RowNumber
        {
            get { return rowNumber; }
            set { rowNumber = value; }
        }


        private string serviceName;
        public string ServiceName
        {
            get { return serviceName; }
            set { serviceName = value; }
        }

        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        private string invoiceID;
        public string InvoiceID
        {
            get { return invoiceID; }
            set { invoiceID = value; }
        }


        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }



        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

     

        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }



        private string totalAmount;
        public string TotalAmount
        {
            get { return totalAmount; }
            set { totalAmount = value; }
        }

        private string billingAccount;
        public string BillingAccount
        {
            get { return billingAccount; }
            set { billingAccount = value; }
        }

    }
}