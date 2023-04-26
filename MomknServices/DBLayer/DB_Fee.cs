using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using MomknServices.Models;

namespace MomknServices.DBLayer
{
    public class DB_Fee
    {

        public static List<Fee> GetFees(int DenominationID, decimal OriginalAmount, int AccountID, out decimal Sum)
        {

            DataSet ds;
            Sum = 0;
            List<Fee> Fees = new List<Fee>();

            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetFees", DenominationID, OriginalAmount, AccountID, "ar", 1, 1);
            if (ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
                    {
                        Fee F = new Fee();
                        F.FeesTypeID = int.Parse(ds.Tables[i].Rows[j][0].ToString());
                        F.FeesTypeName = ds.Tables[i].Rows[j][1].ToString();
                        F.Fees = decimal.Parse(ds.Tables[i].Rows[j][2].ToString());
                        Fees.Add(F);
                        Sum += F.Fees;
                    }
                }
            }



            return Fees;
        }

        public static DataSet GetAccountTransferFees(int AccTypeBalanceTransConfigID, int InTreeFlag, decimal amount)
        {
            return DB.ExecuteDataset(DB_Connection.DB_SQLConnect(), "GetAccountTransferFees", AccTypeBalanceTransConfigID, InTreeFlag, amount);

        }
        public static decimal GetTransferBalanceFees(int AccountFromID, int AccountToID, decimal Amount)
        {
            return decimal.Parse(DB.ExecuteScalar(DB_Connection.DB_SQLConnect(), "GetTransferBalanceFees", AccountFromID, AccountToID, Amount).ToString());

        }
    }
}