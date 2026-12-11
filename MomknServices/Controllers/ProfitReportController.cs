using System.Web;
using System.Web.Http;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ProfitReportController : ApiController
    {

        DataTable DtMsg;
        int UserId = 0;
        [HttpGet]

        [Tokenization]
        public BalanceList Get(string from_date, string to_date, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            BalanceList balList = new BalanceList();

        
            SqlConnection conn = new SqlConnection
            (System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnectionReplca"].ConnectionString);

            try
            {

                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand("GetBalanceReport_profit",conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@from", from_date);
                cmd.Parameters.AddWithValue("@to", to_date);
                cmd.Parameters.AddWithValue("@CenId", LoginedUser.AccountID);
                SqlDataAdapter adapt = new SqlDataAdapter(cmd);
                adapt.Fill(dt);
               
                if (dt.Rows.Count > 0)
                {

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Balance obj_Service = new Balance();
                        obj_Service.Id = dt.Rows[i]["Id"].ToString();
                        obj_Service.CenterId = dt.Rows[i]["CenterId"].ToString();
                        obj_Service.Before = dt.Rows[i]["Before"].ToString();
                        obj_Service.Descrp = dt.Rows[i]["Descrp"].ToString();
                        obj_Service.AddedTime = dt.Rows[i]["AddedTime"].ToString();
                        obj_Service.Amount = dt.Rows[i]["Amount"].ToString();
                        obj_Service.InvId = dt.Rows[i]["InvId"].ToString();
                        obj_Service.Added = dt.Rows[i]["Added"].ToString();
                        obj_Service.Sub = dt.Rows[i]["Sub"].ToString();
                        obj_Service.After = dt.Rows[i]["After"].ToString();
                        obj_Service.ServName = dt.Rows[i]["ServName"].ToString();
                        obj_Service.UserId = dt.Rows[i]["UserId"].ToString();

                        obj_Service.Tel = dt.Rows[i]["tel"].ToString();
                        
                        balList.Balances.Add(obj_Service);
                    }

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }

            }
               

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }

            balList.Message = DtMsg.Rows[0][1].ToString();
            balList.Code = DtMsg.Rows[0][0].ToString();
            return balList;
        }


    }
}
