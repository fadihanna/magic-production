using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using MomknServices.Classes;
using System.Data;
using System.Web;
using System;
using MomknServices.DBLayer;
using System.Text;
using System.IO;

namespace MomknServices.Controllers
{
    public class CentersPointsController : ApiController
    {
        int UserId = 0;
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;




        [HttpGet]
        [Tokenization]

        public CentersBalance CentersPoints(string Source = "Android", string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);
            //
            CentersBalance log_in = new CentersBalance();

            //bool Valid = DR.Read();
            //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
            //{
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetAccountDetail", LoginedUser.AccountID);
            log_in.centerId = int.Parse(LoginedUser.AccountID);

            log_in.balance = myDataSet.Tables[0].Rows[0]["Balance"].ToString();

            log_in.centername = myDataSet.Tables[0].Rows[0]["CenterName"].ToString();
            log_in.Total_Points = myDataSet.Tables[0].Rows[0]["Total_Points"].ToString();
            log_in.Balance_cash = myDataSet.Tables[0].Rows[0]["Balance_cash"].ToString();
            log_in.News = myDataSet.Tables[0].Rows[0]["News"] != null ? int.Parse(myDataSet.Tables[0].Rows[0]["News"].ToString()) : 0;
            log_in.Target = decimal.Parse(myDataSet.Tables[1].Rows[0]["Target"].ToString());

            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

            log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();



            //}
            //else
            //{

            //    log_in.centerId = 0;

            //    log_in.balance = "0";

            //    log_in.Total_Points = "0";
            //    log_in.Balance_cash = "0";
            //    log_in.Code = "-1";
            //    log_in.Message = "خطأ";
            //}


            return log_in;
        }

    }
}
