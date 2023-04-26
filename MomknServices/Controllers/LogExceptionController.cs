using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using MomknServices.Classes;
using System.Web;
using System.Data;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class LogExceptionController : ApiController
    {
        Evoucher echarge_log = new Evoucher();
        int UserId = 0;
        DataTable DtMsg;
        [HttpGet]
        //[HttpPost]
        [Tokenization]
        public Change_pass InsertLogIssue(/*string UserName, string Password, string CenId,*/ string IssueMobiwire, string ApiMessage,string Source, string Language = "ar")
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
                   



                    int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", LoginedUser.AccountID,
                                                       IssueMobiwire, ApiMessage,Source));


                    if (status_action > 0)
                    {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                   
                    }
                    else
                    {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                }






                //}
                //else
                //{

                //    log_in.returnCode = "-1";
                //    log_in.returnMessage = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}
            }
            catch(Exception exp)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
            }
            log_in.returnCode = DtMsg.Rows[0][0].ToString(); 
            log_in.returnMessage = DtMsg.Rows[0][1].ToString() ;
            return log_in;
        }
        [HttpGet]
        [Tokenization]
        public Evoucher TestString(/*string UserName, string Password, string CenId*/ string ChannelId = "")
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



                    echarge_log.Mobile = "لشحن 30 دقيقه او وحدة" + " " + "\n" + "و كمان 20 ميجابايت واتس اب طول اليوم اطلب" +" "+"\n"+ "*858*" + "000" + "#" +" "+"\n"+ "للتحكم فى الكارت اطلب" + " "+"\n"+"*86#"+"\n";
                    echarge_log.Code = "200";
                    echarge_log.Message = "تمت العملية بنجاح";


                //}
                //else
                //{

                //    echarge_log.Code = "-1";
                //    echarge_log.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}
            }
            catch (Exception exp)
            {
                log_in.returnCode = "-1";
                log_in.returnMessage = exp.Message;
            }

            return echarge_log;
        }


    }
}
