using System;
using System.Data;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{

    public class DB_CashServiceAccountInfo
    {

        public static string GetCashServiceAccountInfo(int AccountID, int InfoID)
        {
            try
            {
                return DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[GetCashServiceAccountInfo]", AccountID, InfoID).ToString();
            }
            catch
            {
                return "";
            }
        }

    }
    public class SystemConfiguration
    {


        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        private string _value;
        public string Value
        {
            get { return _value; }
            set { _value = value; }
        }


    }
    public class DB_SystemConfiguration
    {



        public static SystemConfiguration GetSystemConfiguration(int ID)
        {
            DataSet ds;
            SystemConfiguration Sc = new SystemConfiguration();
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetSystemConfiguration", ID);
            if (ds.Tables.Count > 0)
            {

                Sc.Name = ds.Tables[0].Rows[0][0].ToString();
                Sc.Value = ds.Tables[0].Rows[0][1].ToString();

            }
            return Sc;
        }
    }
    public class DB_PendingRequest
    {

        public static void AddPendingRequest(int NewRequestId, int TransactionId, string BillingAccount, int DepositeId, int ServiceTypeID, int DenominationID, decimal Amount, int Brn, string Sequence, string RequestRetry)
        {

            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[InsertPendingRequest]", NewRequestId, TransactionId, BillingAccount, DepositeId, ServiceTypeID, DenominationID, Amount, Brn, Sequence, RequestRetry).ToString();
        }
        public static int UpdatePengingPaymentCardStatus(int TransactionId, int PengingPaymentCardStatusID)
        {

            return int.Parse(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdatePengingPaymentCardStatus", TransactionId, PengingPaymentCardStatusID).ToString());
        }
        public static int GetPendingRequestStatus(string BillingAccount, int DenominationID, int RequestStatusID)
        {

            return int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetPendingRequestStatus", BillingAccount, DenominationID, RequestStatusID).ToString());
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
    public class DB_Request
    {


        public static int AddRequest(string HostTransactionId, int CenterId, int DenominationId,Single Amount,string BillingAccount,string ChannelID)
        {
            int NewRequestId = 0;

            NewRequestId = Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[AddRequest]", HostTransactionId, CenterId, DenominationId, Amount, BillingAccount, ChannelID));


            return NewRequestId;

        }

        public static void UpdateRequest(string TransactionId, int NewRequestId, string RRN, int RequestStatus, int UserId)
        {
            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateRequest]", TransactionId, NewRequestId, RRN, RequestStatus, UserId,null).ToString();
        }
        public static void UpdateRequest(string TransactionId, int NewRequestId, string RRN, int RequestStatus, int UserId, int ProviderServiceRequestID)
        {
            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateRequest]", TransactionId, NewRequestId, RRN, RequestStatus, UserId, ProviderServiceRequestID).ToString();
        }
        public static void UpdateRequestStatus(int RequestStatus, int NewRequestId)
        {

            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
        }
        public static void UpdateRequestAmount(decimal Amount, int NewRequestId)
        {

            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateRequestAmount]", Amount, NewRequestId).ToString();
        }
        public static int GetProviderRequestID(int TransactionId,int AccountId)
        {
            try
            {
                return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[GetProviderRequestID]", TransactionId,AccountId).ToString());
            }
            catch
            {
                return -1;
            }
        }

        public static int CheckDuplicateRequest(int DenominationID, int Status, string BillingAccount, decimal Amount)
        {
            try
            {
                return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_ConnectReplca(), "CheckDuplicateRequest", DenominationID, Status, BillingAccount, Amount).ToString());
            }
            catch
            {
                return -1;
            }
        }
    }
}