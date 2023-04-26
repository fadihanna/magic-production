
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_ResponseCode
    {
        public string GetMessage(int Code,int ServId)
        {
           

          
          return (DB.ExecuteScalar(DB_Connection.DB_Connect(), "GetMessageByCodeAndServId", Code,ServId).ToString());


      

        }
    }
}