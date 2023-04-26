using System;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_ProviderServiceRequest
    {


        public static int AddProviderServiceRequest(int RequestTypeID , int ProviderServiceRequestStatusID,string BillingAccount, int? Brn ,int DenominationID, int CreatedBy)
        {
                return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[AddProviderServiceRequest]", RequestTypeID, ProviderServiceRequestStatusID, Brn, DenominationID, CreatedBy, BillingAccount));
        }

        public static void UpdateCallBackWEMagic(int ID)
        {

            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateCallBackWEMagic]", ID).ToString();

        }
        public static void UpdateProviderServiceRequestStatus(int ID, int ProviderServiceRequestStatusID,int UpdatedBy)
        {

            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateProviderServiceRequestStatus]", ID, ProviderServiceRequestStatusID, UpdatedBy).ToString();

        }
        public static void UpdateProviderServiceRequestStatusMagic(int ID, int ProviderServiceRequestStatusID, int UpdatedBy, int brn)
        {

            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateProviderServiceRequestStatusMagic]", ID, ProviderServiceRequestStatusID, UpdatedBy, brn).ToString();

        }
        public static int GetCountProviderServiceRequest(int RequestTypeID, int Brn,int ProviderServiceRequestStatusID,int DenominationID, int UserID)
        {
            return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[GetCountProviderServiceRequest]", RequestTypeID, Brn, ProviderServiceRequestStatusID,DenominationID, UserID));
        }
        public static string GetProviderServiceRequestBillingAccount(int Brn,int UserID,int DenominationID)
        {
            try
            {
                return DB.ExecuteScalar(DB_Connection.DB_Connect(), "[GetProviderServiceRequestBillingAccount]", Brn, UserID, DenominationID).ToString();
            }
            catch
            {
                return "";
            }
        }
        public static string GetProviderServiceRequestBillingAccountMagic(int Id,int UserID,int DenominationID)
        {
            try
            {
                return DB.ExecuteScalar(DB_Connection.DB_Connect(), "[GetProviderServiceRequestBillingAccountMagic]", Id, UserID, DenominationID).ToString();
            }
            catch
            {
                return "";
            }
        }
        public static int GetMaxProviderServiceRequest(int Brn,int RequestTypeID)
        {
            try
            {
                return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[GetMaxProviderServiceRequest]", Brn, RequestTypeID).ToString());
            }
            catch
            {
                return -1;
            }
        }

    }
}