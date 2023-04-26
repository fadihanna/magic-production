using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class PointsCategorieController : ApiController
    {

        DataTable DtMsg;
        int UserId=0;

        [HttpGet]
        [Tokenization]
        public CategoriesList GetPointsCategorie(/*string UserName, string Password, string CenId*/string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            CategoriesList clList = new CategoriesList();
            try
            {
               

                 //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                 //{
                     DataSet ds;

                     ds = DB.ExecuteDataset(ConnectionString2, "SelectPointsCategorie");
                     if (ds.Tables.Count > 0)
                     {
                         for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                         {
                             Categorie c = new Categorie();

                             c.CategorieNumber =Convert.ToInt32( ds.Tables[0].Rows[i][1].ToString());
                             c.ID = ds.Tables[0].Rows[i][0].ToString();

                             clList.Categories.Add(c);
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

                 //    clList.Code = "-1";
                 //    clList.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                 //}
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

            }
            clList.Code = DtMsg.Rows[0][0].ToString();
            clList.Message = DtMsg.Rows[0][1].ToString();

            return clList;

        }
  
    }
}
