using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;
using System.Data;

namespace MomknServices.Controllers
{
    public class SubscriptionMoneyBoxController : ApiController
    {
        DataTable DtMsg;
        int UserId = 0;
        [HttpGet]
        //[HttpPost]
        [Tokenization]
        public Change_pass InsertMoneyBox(/*string UserName, string Password, string CenId*/string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //List<user> retVal = new List<user>();
            Change_pass log_in = new Change_pass();
            try
            {

                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{

                int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "moneybox_request", LoginedUser.AccountID, UserId));


                if (status_action > 0)
                {

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedRequest, 0, Language);
                }

                //}
                //else
                //{

                //    log_in.returnCode = "-1";
                //    log_in.returnMessage = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}
            }
            catch (Exception exp)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            return log_in;
        }


    }
}
