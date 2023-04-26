using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using MomknServices.Classes;
using MomknEncryption;
using System.Web;
namespace MomknServices.Controllers
{
    public class ChangePassController : ApiController
    {
        int UserId = 0;


        [HttpGet]
        [Tokenization]
        public Change_pass ChangePass( string Password,string NewPass, string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Change_pass log_in = new Change_pass();
           
   

            //if (Validates.Authenticate(LoginedUser.UserId, Password, LoginedUser., out UserId))
            //{


                if (NewPass.Length >= 6)
                {
                    if(!Password.Equals(NewPass))
                    {
                        NewPass = Hash.Encrypt(NewPass);
                        Password= Hash.Encrypt(Password);
                        int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "change_pass", UserId,
                                                           Password.ToString(), int.Parse(LoginedUser.AccountID), NewPass.ToString()));


                        if (status_action > 0)
                        {

                            log_in.returnCode = "200";
                            log_in.returnMessage = "تم تغيير كلمة المرور بنجاح";
                        }
                        else
                        {
                            log_in.returnCode = "-1";
                            log_in.returnMessage = "هناك مشكلة في تغيير كلمة المرور بالشكل السليم";
                        }
                    }
                    else
                    {
                         log_in.returnCode = "-1";
                         log_in.returnMessage = "يجب ان لا تكون كلمه المرور القديمه مطابقه لكلمه المرور الجديده";
                    }

                }

                else
                {
                    log_in.returnCode = "-1";
                    log_in.returnMessage = "يجب ان لايقل كلمة المرور عن 6 ارقام";
                }
               
               
             

            //}
            //else
            //{

            //    log_in.returnCode = "-1";
            //    log_in.returnMessage = "تأكد من كلمة المرور القديمة";

            //}


            return log_in;
        }


    }
}
