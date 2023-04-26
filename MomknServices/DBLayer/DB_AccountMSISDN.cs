
using System.Data;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;


namespace MomknServices.DBLayer
{
    public class DB_AccountMSISDN
    {

        public static string GetAccountMSISDN(int AccountID)
        {
            try
            {
                return DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[GetAccountMSISDN]", AccountID).ToString();
            }
            catch
            {
                return "";
            }
        }
       
    }
}