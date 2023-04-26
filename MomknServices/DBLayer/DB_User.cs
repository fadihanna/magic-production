
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;



namespace MomknServices.DBLayer
{
    public class DB_User
    {
       

        public DataSet ValidateUser(string UserName, string Password, string CenterID)
        {

           DataSet myDataSet;

           return  myDataSet = DB.ExecuteDataset(DB_Connection.DB_Connect(), "ValidateUser_withreqip", UserName, Password, (CenterID), HttpContext.Current.Request.UserHostAddress);
           
        }
    }
}