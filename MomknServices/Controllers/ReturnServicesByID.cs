using System.Web;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ReturnServicesByIDController : ApiController
    {

        int UserId = 0;
        DataTable DtMsg;

        [HttpGet]
        [Tokenization]
        public ServicesList GetServicesByID(/*string UserName, string Password, string CenId,*/ string Source, int Id, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            ServicesList slList = new ServicesList();
            try
            {


                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{
                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "SelectServicesByID", Id);
                if (ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        Service s = new Service();

                        s.Name = ds.Tables[0].Rows[i][1].ToString();
                        s.ID = ds.Tables[0].Rows[i][0].ToString();

                        slList.Services.Add(s);
                    }

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }


                //}
                //else
                //{

                //    slList.Code = "-1";
                //    slList.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            slList.Code = DtMsg.Rows[0][0].ToString();
            slList.Message = DtMsg.Rows[0][1].ToString();
            return slList;

        }

    }
}
