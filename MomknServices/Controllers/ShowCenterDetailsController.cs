using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using MomknServices.Classes;
using System.Web;
using System.Data;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ShowCenterDetailsController : ApiController
    {
        //
        int UserId = 0;
        DataTable DtMsg;

        [HttpGet]
        [Tokenization]
        public ShowCenter ShowCenterDetails(string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //List<user> retVal = new List<user>();
            ShowCenter log_in = new ShowCenter();
            SqlDataReader DR = DB.ExecuteReader(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "get_center_name", int.Parse(LoginedUser.AccountID));
            //bool Valid = DR.Read();


            if (DR.Read())
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                log_in.Name = DR["CenterName"].ToString();
                log_in.OwnerName = DR["OwnerName"].ToString();


            }
            else
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                log_in.Name = DtMsg.Rows[0][1].ToString();
                log_in.OwnerName = "";

            }
            DR.Close();
            log_in.ReturnCode = DtMsg.Rows[0][0].ToString();
            return log_in;
        }


        [HttpGet]
        [Tokenization]
        public ShowCenter CenterDetails(string ToCenId, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //List<user> retVal = new List<user>();
            ShowCenter log_in = new ShowCenter();
            //SqlDataReader DR = DB.ExecuteReader(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "get_center_name", int.Parse(ToCenId));
            try
            {
                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "get_center_name", int.Parse(ToCenId));



                if (ds.Tables.Count > 0)
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        log_in.Name = ds.Tables[0].Rows[0]["CenterName"].ToString();
                        log_in.OwnerName = ds.Tables[0].Rows[0]["OwnerName"].ToString();
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                    }
                }
                else
                {

                    log_in.Name = "";
                    log_in.OwnerName = "";
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);

                }
            }
            catch
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
            }
            log_in.ReturnCode = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            return log_in;
        }

    }

}





