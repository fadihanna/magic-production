using System;
using System.Data;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_AccountDenominationLimit
    {


      
      
        public static int IsLimitExceeded(int AccountID, int DenominationID,decimal Amount)
        {
            try
            {
                return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), CommandType.Text, "SELECT [dbo].[IsLimitExceeded] ("+AccountID+","+DenominationID+","+Amount+")"));
            }
            catch
            {
                return -1;
            }
        }

    }
}