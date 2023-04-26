
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

using MomknServices.Models;

using System.Data;
using System.Web;
using MomknServices.Classes;
using System;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ReturnServicesWaterController : ApiController
    {

        DataTable DtMsg;
        int UserId = 0;

        [HttpGet]
        [Tokenization]

        public ServList Get(/*string UserName, string Password, string CenterID,*/int ServId, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            ServList balList = new ServList();

            try
            {

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{



                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from Efinance_Services where (BillActive=1 or CardChargeActive=1) and ServId =" + ServId);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Serv log_ver = new Serv();



                    log_ver.Name = ds.Tables[0].Rows[i]["Service_Name"].ToString();
                    log_ver.Value_money = "0";
                    log_ver.Deduct = "0";
                    log_ver.Service_ID = ds.Tables[0].Rows[i]["service_id"].ToString();
                    log_ver.Provider = ds.Tables[0].Rows[i]["Provider_ID"].ToString();
                    log_ver.Biller_Id = ds.Tables[0].Rows[i]["Biller_Id"].ToString();
                    log_ver.Status_code = "200";
                    log_ver.Status_message = "success";
                    balList.Services.Add(log_ver);
                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }


                //}
                //else
                //{

                //    balList.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    balList.Code = "-203";
                //}


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            balList.Code = DtMsg.Rows[0][0].ToString();
            balList.Message = DtMsg.Rows[0][1].ToString();

            return balList;

        }

    }
}
