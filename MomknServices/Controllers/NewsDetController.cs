
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using System;

namespace MomknServices.Controllers
{
    public class NewsDetController : ApiController
    {
        DataTable DtMsg;

        [HttpGet]
        [Tokenization]

        public NewsList Get(string Language = "ar")
        {
            int centerId = 0;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            centerId = Convert.ToInt32(LoginedUser.AccountID);

            NewsList balList = new NewsList();
            SqlConnection conn = new SqlConnection
                (System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString);

            try
            {
                DataSet ds;
                DataSet dsUPG;
                int newsCounter = 0;

                // 1. جلب الأخبار العادية
                ds = DB.ExecuteDataset(conn, "NewsGetMarquee", 0, centerId);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    News obj_Service = new News();
                    obj_Service.News_Id = ds.Tables[0].Rows[i]["News_Id"].ToString();
                    obj_Service.News_Title = ds.Tables[0].Rows[i]["News_Title"].ToString();
                    obj_Service.News_BreifDescription = ds.Tables[0].Rows[i]["News_BreifDescription"].ToString();
                    balList.NewsDet.Add(obj_Service);
                    newsCounter++;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }

                // 2. جلب عمليات UPG لليوم
                dsUPG = DB.ExecuteDataset(conn, "UPGNotificationNews", centerId);

                for (int i = 0; i < dsUPG.Tables[0].Rows.Count; i++)
                {
                    News obj_Service = new News();
                    obj_Service.News_Id = dsUPG.Tables[0].Rows[i]["ID"].ToString();
                    obj_Service.News_Title = dsUPG.Tables[0].Rows[i][1].ToString(); // 'تم شراء رصيد بنجاح'
                    obj_Service.News_BreifDescription = dsUPG.Tables[0].Rows[i]["News_BreifDescription"].ToString();
                    balList.NewsDet.Add(obj_Service);
                    newsCounter++;
                }
                // تحديد الرسالة المناسبة بناءً على عدد الأخبار
                if (newsCounter > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }

            }
            catch (System.Exception ex)
            {
                // تسجيل الخطأ
                System.Diagnostics.Debug.WriteLine($"Error in Get News: {ex.Message}");
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }

            balList.Code = DtMsg.Rows[0][0].ToString();
            balList.Message = DtMsg.Rows[0][1].ToString();

            return balList;
        }
    }
}
