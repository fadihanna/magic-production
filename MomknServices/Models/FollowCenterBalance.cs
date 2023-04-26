using System;
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class FollowCenterBalance
    {
        

        private string rowNumber;
        public string RowNumber
        {
            get { return rowNumber; }
            set { rowNumber = value; }
        }

        private string centerId;
        public string CenterId
        {
            get { return centerId; }
            set { centerId = value; }
        }

      

      

        

        private string centerName;
        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }

        private string balance;
        public string Balance
        {
            get { return balance; }
            set { balance = value; }
        }

      




       
    }

    public class CenterList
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


        public CenterList()
        {
            Balances = new List<FollowCenterBalance>();
        }
        public List<FollowCenterBalance> Balances { get; set; }





    }



    public class FollowCenterTransfer
    {


        private string rowNumber;
        public string RowNumber
        {
            get { return rowNumber; }
            set { rowNumber = value; }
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

    }
    public class CenterTransferList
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

        private string totalSum;
        public string TotalSum
        {
            get { return totalSum; }
            set { totalSum = value; }
        }


        public CenterTransferList()
        {
            Balances = new List<FollowCenterTransfer>();
        }
        public List<FollowCenterTransfer> Balances { get; set; }





    }


    public class CenterBalanceReq
    {
        public string Language = "ar";
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public int Page { get; set; }
        public int CountPage { get; set; }

    }

    public class CenterTransferByDAteTimeReq
    {
        public string Language = "ar";
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string CenterIDTo { get; set; }
        public int Page { get; set; }
        public int CountPage { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        
    }
}