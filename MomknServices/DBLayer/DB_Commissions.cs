using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using MomknServices.Models;
using MomknServices.DBLayer;

namespace MomknServices.Classes
{
    public class DB_Commissions
    {

        public static List<Commission> GetCommissions(int DenominationID, decimal OriginalAmount, int AccountID, out decimal Sum)
        {

            DataSet ds;
            Sum = 0;
            List<Commission> Commissions = new List<Commission>();

            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetCommissions", DenominationID, OriginalAmount, AccountID);
            if (ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
                    {
                        Commission C = new Commission();
                        C.CommissionTypeID = int.Parse(ds.Tables[i].Rows[j][0].ToString());
                        C.CommissionTypeName = ds.Tables[i].Rows[j][1].ToString();
                        C.Commissions = decimal.Parse(ds.Tables[i].Rows[j][2].ToString());
                        Commissions.Add(C);
                        Sum += C.Commissions;
                    }
                }
            }
            return Commissions;
        }

        public static void AddCommissions(int TransactionID, int AccountID, int DenominationID, decimal OriginalAmount)
        {
            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "AddCommission", TransactionID, AccountID, DenominationID, OriginalAmount).ToString();
        }
    }
}