using System;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_ProviderServiceResponse
    {


        public static int AddProviderServiceReponse(int ProviderServiceRequestID, decimal TotalAmount)
        {
            
                return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[AddProviderServiceResponse]", ProviderServiceRequestID, TotalAmount));
           
        }
        public static decimal GetAmountProviderServiceReponse(int ProviderServiceRequestID)
        {
            return Convert.ToDecimal(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[GetTotalAmountProviderServiceReponse]", ProviderServiceRequestID));
        }
        //public static void UpdateRequest(string TransactionId, int NewRequestId, string RRN, int RequestStatus, int UserId)
        //{


        //    DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateRequest]", TransactionId, NewRequestId, RRN, RequestStatus, UserId).ToString();



        //}
        //public static void UpdateRequestStatus(int RequestStatus, int NewRequestId)
        //{


        //    DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();


        //}


    }
}