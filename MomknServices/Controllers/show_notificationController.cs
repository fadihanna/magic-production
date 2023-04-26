using System;
using System.Collections.Generic;

using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;

using System.Data;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class show_notificationController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;

        Notification echarge_log = new Notification();

        DataTable DtMsg;

        [HttpGet]
        [Tokenization]
        public List<Notification> show_notification(string Services_ID, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Notification couc = new Notification();
            List<Notification> vou = new List<Notification>();


            try
            {

                SqlDataReader rdr = DB.ExecuteReader(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select * from notification where (Centers_ID='" + LoginedUser.AccountID + "' or Centers_ID=0) and Services_ID='" + Services_ID + "' and active=1");

                if (rdr.HasRows)
                {

                    while (rdr.Read())
                    {

                        couc = new Notification();
                        couc.code = "200";
                        couc.ID = rdr["ID"].ToString();
                        couc.msg = rdr["msg"].ToString();
                        couc.Services_ID = rdr["Services_ID"].ToString();
                        couc.Centers_ID = rdr["Centers_ID"].ToString();
                        couc.active = rdr["active"].ToString();
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                        vou.Add(couc);



                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }
                rdr.Close();
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

            }

            couc = new Notification();
            couc.code = DtMsg.Rows[0][0].ToString();
            couc.msg = DtMsg.Rows[0][1].ToString();
            vou.Add(couc);

            return vou;

        }
    }
}
