using System;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;

namespace MomknServices.DBLayer
{
    public class DB_UPG
    {
       


        public int ReturnRequestID(int CenterId, float Amt,string Mobile ,int TransactionsTypesId, int? SystemReference, int ServId, int? InvId,int? UPGLogID)
        {
            int Req_Id = 0;

            Req_Id = Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "InsertUPGLog", CenterId, Amt,Mobile,TransactionsTypesId,SystemReference, ServId,InvId,UPGLogID));


            return Req_Id;
        }



        public DataSet TransactionDetails(int MerchantReference,int CenterID)
        {
            DataSet TransactionDetails;
            TransactionDetails = DB.ExecuteDataset(DB_Connection.DB_Connect(), "UPG_TransactionDetails", MerchantReference, CenterID);

            return TransactionDetails;

        }
        public DataSet NotCheckedTrxn(int CenterID,string from,string to)
        {
            DataSet NotCheckedTrxn;
            NotCheckedTrxn = DB.ExecuteDataset(DB_Connection.DB_Connect(), "[UPGNotCheckedTransactions]", CenterID, from, to);

            return NotCheckedTrxn;

        }

        public void UpdateUPGTransaction(int RequestID, int? SystemReference, string Response,int? InvId)
        {
            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateUPGLog]", RequestID, SystemReference, Response, InvId);
        }

        public int SumbitTransaction(string RequestID,Single Amount,Single AddedMoney,int UserID,string Payer,string PayerName,int SystemReference) 
        {
            int InvoiceNumber;
            InvoiceNumber = Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "UPG_send", RequestID, Amount,AddedMoney,UserID,Payer,PayerName, SystemReference));

            return InvoiceNumber;
        
        
        }

        public int RefundTransaction(string RequestID, Single Amount, Single AddedMoney, int UserID, string Payer, string PayerName, int SystemReference)
        {
            int InvoiceNumber;
            InvoiceNumber = Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "UPG_Refund", RequestID, Amount, AddedMoney, UserID, Payer, PayerName, SystemReference));

            return InvoiceNumber;


        }

    }
}
