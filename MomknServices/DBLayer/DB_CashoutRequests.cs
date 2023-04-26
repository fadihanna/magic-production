using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_CashoutRequests
    {
        public static int AddCashoutRequest(int ID, int AccountFrom, int AccountTo, int UserID, decimal Amount, decimal Fees, int DenominationID, string OTP, int TransactionID, CashoutStatus CashoutStatus, string Mobile)
        {
            return int.Parse(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[ManageCashoutRequest]", ID, AccountFrom, AccountTo, UserID, Amount, Fees, DenominationID, OTP, TransactionID, CashoutStatus, Mobile).ToString());
        }

        public static CheckCashoutReturnStatus CheckCashoutRequest(int AccountFrom, string OTP)
        {
            return (CheckCashoutReturnStatus)int.Parse(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[CheckCashoutOTP]",AccountFrom, OTP).ToString());
        }
        public static List<CashoutRequest> GetCashoutRequestByID(int ID)
        {
            DataSet ds;
            var list = new List<CashoutRequest>();

            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetCashoutRequestByID", ID);
            if (ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
                    {
                        list.Add(new CashoutRequest
                        {
                            ID = int.Parse(ds.Tables[i].Rows[j][0].ToString()),
                            AccountIDFrom = int.Parse(ds.Tables[i].Rows[j][1].ToString()),
                            AccountIDTo = int.Parse(ds.Tables[i].Rows[j][2].ToString()),
                            UserID = int.Parse(ds.Tables[i].Rows[j][3].ToString()),
                            Amount = decimal.Parse(ds.Tables[i].Rows[j][4].ToString()),
                            Fees = decimal.Parse(ds.Tables[i].Rows[j][5].ToString()),
                            Status = (CashoutStatus)int.Parse(ds.Tables[i].Rows[j][6].ToString()),
                            DenominationID = int.Parse(ds.Tables[i].Rows[j][7].ToString()),
                            OTP = ds.Tables[i].Rows[j][8].ToString(),
                            //TransactionID = int.Parse(ds.Tables[i].Rows[j][9].ToString()),
                            CreationDate = Convert.ToDateTime(ds.Tables[i].Rows[j][10].ToString()),
                            Mobile = ds.Tables[i].Rows[j][11].ToString(),
                        });
                    }
                }
            }
            return list;
        }
    }

    public enum CashoutStatus : short
    {
        Initiated = 1,
        Confirmed = 2,
        Cancelled = 3
    }
    public enum CheckCashoutReturnStatus : short
    {
        DateExpired = 1,
        Success = 2,
        NotExist = 3
    }

    public class CashoutRequest
    {
        public int ID { get; set; }
        public int AccountIDFrom { get; set; }
        public int AccountIDTo { get; set; }
        public int UserID { get; set; }
        public decimal Amount { get; set; }
        public decimal Fees { get; set; }
        public int DenominationID { get; set; }
        public string OTP { get; set; }
        public int TransactionID { get; set; }
        public CashoutStatus Status { get; set; }
        public DateTime CreationDate { get; set; }
        public string Mobile { get; set; }
    }
}