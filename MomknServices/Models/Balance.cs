using System;
using System.Collections.Generic;

namespace MomknServices.Models
{
    public class Balance
    {
        

        private string id;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        private string centerId;
        public string CenterId
        {
            get { return centerId; }
            set { centerId = value; }
        }

        private string before;
        public string Before
        {
            get { return before; }
            set { before = value; }
        }

        private string descrp;
        public string Descrp
        {
            get { return descrp; }
            set { descrp = value; }
        }

        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string userId;
        public string UserId
        {
            get { return userId; }
            set { userId = value; }
        }

        private string centerName;
        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }

        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        private string invId;
        public string InvId
        {
            get { return invId; }
            set { invId = value; }
        }

        private string added;
        public string Added
        {
            get { return added; }
            set { added = value; }
        }


        private string sub;
        public string Sub
         {
             get { return sub; }
             set { sub = value; }
         }


        private string after;
        public string After
        {
            get { return after; }
            set { after = value; }
        }


        private string servName;
        public string ServName
        {
            get { return servName; }
            set { servName = value; }
        }

        private string servId;
        public string ServId
        {
            get { return servId; }
            set { servId = value; }
        }


        private string tel;
        public string Tel
        {
            get { return tel; }
            set { tel = value; }
        }


        private string fieldName;
        public string FieldName
        {
            get { return fieldName; }
            set { fieldName = value; }
        }


      



    }

    public class BalanceList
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


        public BalanceList()
        {
            Balances = new List<Balance>();
        }
        public List<Balance> Balances { get; set; }





    }

    public class StatementReq
    {
        public string Language = "ar";
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public int Page { get; set; }
        public int CountPage { get; set; }

        public int TransactionId { get; set; }

        public DateTime From { get; set; }
        public DateTime To { get; set; }

    }


    public class StatementDetailReq
    {
        public string Language = "ar";
        private string invId;
        public string InvId
        {
            get { return invId; }
            set { invId = value; }
        }



        private string servId;
        public string ServId
        {
            get { return servId; }
            set { servId = value; }
        }
    }
}