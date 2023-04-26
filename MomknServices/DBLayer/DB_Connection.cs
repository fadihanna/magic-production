
using System.Data.SqlClient;

namespace MomknServices.DBLayer
{
    public static class DB_Connection
    {
       private  static string MainConnection;
       private static string ReplcaConnection;

        public static string DB_Connect()
        {
          return  MainConnection = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        }
        public static string DB_ConnectReplca()
        {
            return ReplcaConnection = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnectionReplca"].ConnectionString;
        }
        public static string DB_ConnectReplca2()
        {
            return ReplcaConnection = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnectionReplca_2"].ConnectionString;
        }

        public static SqlConnection DB_SQLConnectReplca()
        {
            SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnectionReplca"].ConnectionString);
            return con;
        }

        public static SqlConnection DB_SQLConnect()
        {
            SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString);
            con.Open();
            return con;
        }

    }
}