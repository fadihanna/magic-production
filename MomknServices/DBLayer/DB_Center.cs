
using System.Collections.Generic;
using System.Data;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;


namespace MomknServices.DBLayer
{
    public class DB_Center
    {

        public decimal GetCurrentBalance(int CenterID)
        {
            decimal Balance = 0;

            Balance = decimal.Parse(DB.ExecuteScalar(DB_Connection.DB_Connect(), "GetCurrentBalance", CenterID).ToString());


            return Balance;
        }
        public static DataSet GetCenter(int AccountID)
        {
            DataSet CenterDataDS = DB.ExecuteDataset(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCenterData", AccountID);
            return CenterDataDS;
        }

        public static Dictionary<int, string> GetAccountByMobile(string mobile)
        {
            DataSet ds;
            var list = new Dictionary<int, string>();

            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetAccountIdByMobile", mobile);
            if (ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
                    {
                        list.Add(int.Parse(ds.Tables[i].Rows[j][0].ToString()), ds.Tables[i].Rows[j][1].ToString());
                    }
                }
            }
            //var data = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetAccountIdByMobile", mobile).ToString();
            return list;
        }
    }
}