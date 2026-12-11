using System;
using System.Collections.Generic;

namespace MomknServices.Models
{
    public class SubTree
    {
      

        private int accountID;
        public int AccountID
        {
            get { return accountID; }
            set { accountID = value; }
        }

        private string accountName;
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }

        private decimal totalBalance;
        public decimal TotalBalance
        {
            get { return totalBalance; }
            set { totalBalance = value; }
        }

        private int accountTypeID;
        public int AccountTypeID
        {
            get { return accountTypeID; }
            set { accountTypeID = value; }
        }

        private int accountProfileID;
        public int AccountProfileID
        {
            get { return accountProfileID; }
            set { accountProfileID = value; }
        }

        private string colorCode;
        public string ColorCode
        {
            get { return colorCode; }
            set { colorCode = value; }
        }
        public decimal CashBalance { get; set; }
        private int rowNo;
        public int RowNo
        {
            get { return rowNo; }
            set { rowNo = value; }
        }

        private int childCount;
        public int ChildCount
        {
            get { return childCount; }
            set { childCount = value; }
        }
        private bool isBalanceAboveAverage;
        public bool IsBalanceAboveAverage
        {
            get { return isBalanceAboveAverage; }
            set { isBalanceAboveAverage = value; }
        }
    }

    public class SubTreeList
    {

        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private int code;
        public int Code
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

        public SubTreeList()
        {
            SubTree = new List<SubTree>();
        }
        public List<SubTree> SubTree { get; set; }





    }

   
}