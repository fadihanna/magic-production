using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using MomknServices.Models;
using MomknServices.DBLayer;

namespace MomknServices.Classes
{
    public class Commission
    {

        private int commissionTypeID;
        public int CommissionTypeID
        {
            get { return CommissionTypeID; }
            set { commissionTypeID = value; }
        }

        private string commissionTypeName;
        public string CommissionTypeName
        {
            get { return commissionTypeName; }
            set { commissionTypeName = value; }
        }


        private decimal commissions;
        public decimal Commissions
        {
            get { return commissions; }
            set { commissions = value; }
        }

        private int transactionID;
        public int TransactionID
        {
            get { return transactionID; }
            set { transactionID = value; }
        }

        private int accountID;
        public int AccountID
        {
            get { return accountID; }
            set { accountID = value; }
        }

        private int denominationID;
        public int DenominationID
        {
            get { return denominationID; }
            set { denominationID = value; }
        }

        private decimal originalAmount;
        public decimal OriginalAmount
        {
            get { return originalAmount; }
            set { originalAmount = value; }
        }
        public Commission()
        {

        }
        public Commission(int _TransactionID, int _AccountID, int _DenominationID, decimal _OriginalAmount)
        {
            transactionID = _TransactionID;
            accountID = _AccountID;
            denominationID = _DenominationID;
            originalAmount = _OriginalAmount;
        }
        public void Add()
        {
            DB_Commissions.AddCommissions(transactionID, accountID, denominationID, originalAmount);
        }
        public void Exeucte()
        {
            Thread workerThread2 = new Thread(Add);
            workerThread2.Start();
        }

    }

    public class CommissionResponse
    {

        public CommissionResponse()
        {
            Data = new List<data>();
        }

        public List<data> Data { get; set; }
        public decimal Amount { get; set; }
        public decimal Commissions { get; set; }
        public decimal TotalAmount { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }

    }
}