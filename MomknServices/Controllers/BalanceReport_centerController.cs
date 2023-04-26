using System;
using System.Web.Http;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.DBLayer;
using MomknServices.Classes;
using System.Web;
namespace MomknServices.Controllers
{
    public class BalanceReport_centerController : ApiController
    {

   
        int UserId = 0;
        [HttpGet]

        [Tokenization]
        public BalanceList Get( string InvId, DateTime fromDate, DateTime toDate, string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            BalanceList balList = new BalanceList();


        

            if (string.IsNullOrEmpty(fromDate.ToString()))
            {
                fromDate = DateTime.Now;
            }
            if (string.IsNullOrEmpty(toDate.ToString()))
            {
                toDate = DateTime.Now;
            }


            try
            {
                
                 //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                 //{

                     SqlCommand cmd = new SqlCommand("GetBalanceReport_bills", DB_Connection.DB_SQLConnectReplca());
            

                     cmd.CommandType = CommandType.StoredProcedure;

                     cmd.Parameters.AddWithValue("@CenId", LoginedUser.AccountID);
                     cmd.Parameters.AddWithValue("@InvId", InvId);
                     cmd.Parameters.AddWithValue("@from", fromDate);
                     cmd.Parameters.AddWithValue("@to", toDate);

                   
                     DB_Connection.DB_SQLConnectReplca().Open();
                     SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                     while (rdr.Read())
                     {
                         
                         Balance obj_Service = new Balance();
                         obj_Service.Id = rdr["Id"].ToString();
                         obj_Service.CenterId = rdr["CenterId"].ToString();
                         obj_Service.Before = rdr["Before"].ToString();
                         obj_Service.Descrp = rdr["Descrp"].ToString();
                         obj_Service.AddedTime = rdr["AddedTime"].ToString();
                         obj_Service.Amount = rdr["Amount"].ToString();
                         obj_Service.InvId = rdr["InvId"].ToString();
                         obj_Service.Added = rdr["Added"].ToString();
                         obj_Service.Sub = rdr["Sub"].ToString();
                         obj_Service.After = rdr["After"].ToString();
                         obj_Service.ServName = rdr["ServName"].ToString();
                         obj_Service.UserId = rdr["UserId"].ToString();

                         obj_Service.Tel = rdr["tel"].ToString();


                        
                         balList.Balances.Add(obj_Service);
                     }
                 //}
                 //else
                 //{
                 //    Balance obj_Service = new Balance();
                 //    obj_Service.Id = "-1";
                 //    obj_Service.ServName = "بيانات المركز غير صحيحة";
                 //    balList.Balances.Add(obj_Service);


                 //}
            }

            finally
            {
                DB_Connection.DB_SQLConnectReplca().Close();
                DB_Connection.DB_SQLConnectReplca().Dispose();
            }

            return balList;
        }


    }
}
