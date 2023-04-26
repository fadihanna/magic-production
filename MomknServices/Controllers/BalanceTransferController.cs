using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;

using System.Data;
using System.Web;
using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.Models;

namespace MomknServices.Controllers
{
    public class BalanceTransferController : ApiController
    {


       

     
       

        [HttpGet]
        [Tokenization]
        public string BalanceTransfer(int tocentid,string amount,int UserId, string ChannelId = "")
        {
             UserData LoginedUser = new UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string log_in = "";
            try
            {
                int cnt = 0;
             

                Single Amount_val;
                int cent = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select CenterId from Users where Id='" + LoginedUser.UserId + "'").ToString());

                cnt = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select isnull(count(*),0) from Centers_dependants where Center='" + cent + "' and CenterId='" + tocentid + "'").ToString());

               if (cnt > 0)
               {

                   Single cBalance =
                  Single.Parse(
                      DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent).ToString());


                   Amount_val = Single.Parse(amount);
                   int DepositeId = 0;
                   if (Amount_val <= 0)
                   {
                       log_in = "لايمكن ان تكون القيمة أقل من او تساوي 0";
                   }

                   if (Amount_val > cBalance)
                   {
                       log_in = "لايمكن ان تكون القيمة للتحويل اكبر من رصيدك";
                   }

                   else
                   {
                       DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "SendTransfeer2",
                                                               tocentid, Amount_val,
                                                               LoginedUser.UserId));
                       log_in = "نجح تحويل الرصيد";

                   }
               }
               else
               {
                   log_in = "غير مسموح لك بالتحويل لهذا المركز";
               }
               
                

            }
            catch (System.Exception ex)
            {
                log_in = ex.Message;
            }





            return log_in;



        }
    }
}
