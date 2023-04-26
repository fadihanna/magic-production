using System.Web;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Models;
using MomknServices.Classes;
using System;


namespace MomknServices.Controllers
{
    public class CheckPasswordController : ApiController
    {

        Change_pass log_in = new Change_pass();
        int UserId = 0;
        //
        // GET: /UserManagment/



        [HttpGet]
        [Tokenization]

        public Change_pass CheckPassword(string ChannelId="")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
            
            try
            {



                SqlDataReader rdr = DB.ExecuteReader(ConnectionString2, CommandType.Text, "select Password_changed from Users where Id='" + int.Parse(UserId.ToString()) + "'");


                if (rdr.Read())
                {
                    string Password_changed = rdr["Password_changed"].ToString();

                    if (string.IsNullOrEmpty(Password_changed))
                    {
                        log_in.returnCode = "-1";
                        log_in.returnMessage = "لم يتم تغيير الباسورد";
                    }
                    else
                    {
                        log_in.returnCode = "200";
                        log_in.returnMessage = "تم تغيير الباسورد";
                    }
                   
                }
               


              

            }
            catch (System.Exception ex)
            {
                log_in.returnCode = "-1";
                log_in.returnMessage = "لم يتم تغيير الباسورد";
               
            }

            return log_in;

        }

   

       
    }
}
