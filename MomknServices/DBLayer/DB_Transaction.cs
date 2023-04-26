using System;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_Transaction
    {
        public static string AddTransactions(int AccountFrom,decimal TotalAmount,decimal OriginalAmount,decimal Fees,int AccountTo,string DenominationID,int InvoiceID,string OriginalTrx,Boolean IsReserved,int RequestId)
        {
            string TransactionID = "";

            TransactionID = DB.ExecuteScalar(DB_Connection.DB_Connect(), "[AddTransactions]", AccountFrom,TotalAmount,OriginalAmount,Fees,AccountTo,DenominationID,InvoiceID,OriginalTrx,IsReserved,RequestId).ToString();


            return TransactionID;

        }

        public static string AddTransactionsTransfer(int AccountFrom, decimal TotalAmount, decimal OriginalAmount, decimal Fees, int AccountTo, string DenominationID, int InvoiceID, string OriginalTrx, Boolean IsReserved, int RequestID)
        {
            string TransactionID = "";

            TransactionID = DB.ExecuteScalar(DB_Connection.DB_Connect(), "[AddTransactionsTransfer]", AccountFrom, TotalAmount, OriginalAmount, Fees, AccountTo, DenominationID, InvoiceID, OriginalTrx, IsReserved, RequestID).ToString();


            return TransactionID;

        }
    }
}