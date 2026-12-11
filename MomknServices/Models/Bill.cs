using System;
using System.Collections.Generic;


namespace MomknServices.Models
{


    public class Bill
    {
        public string ProviderFooter { get; set; }

        private string customFlag;
        public string CustomFlag
        {
            get { return customFlag; }
            set { customFlag = value; }
        }
        public List<data> data { get; set; }
        public List<string> CustomerDataList { get; set; }
        private string rowNumber;
        public string RowNumber
        {
            get { return rowNumber; }
            set { rowNumber = value; }
        }

        private string balance_id;
        public string Balance_id
        {
            get { return balance_id; }
            set { balance_id = value; }
        }


        private string clientname;
        public string ClientName
        {
            get { return clientname; }
            set { clientname = value; }
        }
   

        private string clientphone;
        public string ClientPhone
        {
            get { return clientphone; }
            set { clientphone = value; }
        }

        private string invoice_num;
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string addedMoney;
        public string Addedmoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        private string total_Amount;
        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }



        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }


        public string serv_name;
        public string Service_name
        {
            get { return serv_name; }
            set { serv_name = value; }
        }

        private string servId;
        public string ServId
        {
            get { return servId; }
            set { servId = value; }
        }

        private string fieldName;
        public string FieldName
        {
            get { return fieldName; }
            set { fieldName = value; }
        }

        private string type;
        public string Type
        {
            get { return type; }
            set { type = value; }
        }
    }

    public class BillList
    {


        public BillList()
        {
            Billes = new List<Bill>();
        }

        public List<Bill> Billes { get; set; }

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

        private int totalCount;

        public int TotalCount
        {
            get { return totalCount; }
            set { totalCount = value; }
        }
        
    }


    public class BillReq
    {
        public string Language = "ar";
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public int Page { get; set; }
        public int CountPage { get; set; }

        public int ServId { get; set; }

        public DateTime From { get; set; }
        public DateTime To { get; set; }

    }


  
}