using MomknServices.Models;
using System;
using System.Collections.Generic;
using System.Data;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_PendingRequestTest
    {



        public static void AddPendingRequest(int NewRequestId, int TransactionId, string BillingAccount, int DepositeId, int ServiceTypeID, int DenominationID, decimal Amount, int Brn, string Sequence, string RequestRetry)
        {

            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[InsertPendingRequest]", NewRequestId, TransactionId, BillingAccount, DepositeId, ServiceTypeID, DenominationID, Amount, Brn, Sequence, RequestRetry).ToString();
        }
        public static int UpdatePengingPaymentCardStatus(int TransactionId,int PengingPaymentCardStatusID)
        {

           return   int.Parse(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdatePengingPaymentCardStatus", TransactionId, PengingPaymentCardStatusID).ToString());
        }
        public static int GetPendingRequestStatus(string BillingAccount, int DenominationID,int RequestStatusID)
        {

            return int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetPendingRequestStatus", BillingAccount, DenominationID,RequestStatusID).ToString());
        }

        public static int GetPengingPaymentCardStatus(int TransactionId)
        {
            try
            {
                return int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetPengingPaymentCardStatus", TransactionId).ToString());
            }
            catch
            {
                return -1;
            }
        }
    }
}