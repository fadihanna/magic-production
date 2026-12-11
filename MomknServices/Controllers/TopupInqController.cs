
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Web;
using System;
using System.Linq;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class TopupInqController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        DataTable DtMsg;
        TopupType type = new TopupType();
        TopupCat cat = new TopupCat();



        private string get_network_name(string message)
        {
            string msg = "";

            if (message == "1")
            {
                msg = "موبينيل";
            }

            if (message == "2")
            {
                msg = "فودافون";
            }

            if (message == "3")
            {
                msg = "إتصالات";
            }

            if (message == "4")
            {
                msg = "المصرية WE";
            }

            return msg;
        }




        [HttpPost]
        [Tokenization]
        public TopupType TopupType([FromBody] TopupTypeInq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            try
            {

                string UserName = LoginedUser.UserName;
                //string Password = model.Password;
                string CenterID = LoginedUser.AccountID;
                string ServiceType = (model.ServiceType);
                string Provider = get_network_name(model.Provider.ToString());




                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "SelectTopUpType", Provider, ServiceType);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    TopupList tl = new TopupList();

                    tl.Name = ds.Tables[0].Rows[i][0].ToString();
                    tl.Id = ds.Tables[0].Rows[i][1].ToString();
                    type.Topup.Add(tl);

                }

                //customization for Etisalat Aqwa kart Mega sequence 
                if (model.Provider == 3)
                {
                    //TopupList item = type.Topup.Where(x => x.Id == "89").FirstOrDefault();
                    //type.Topup.Remove(item);
                    //type.Topup.Insert(1, item);

                    //TopupList item2 = type.Topup.Where(x => x.Id == "563").FirstOrDefault();
                    //type.Topup.Remove(item2);
                    //type.Topup.Insert(3, item2);
                }
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }

                //}
                //else
                //{
                //    type.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    type.Code = "-203";

                //}

            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            type.Code = DtMsg.Rows[0][0].ToString();
            type.Message = DtMsg.Rows[0][1].ToString();
            return type;



        }

        [Tokenization]
        public TopupCat TopupCategrory([FromBody] TopupCatInq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {

                string UserName = LoginedUser.UserName;
                //string Password = model.Password;
                string CenterID = LoginedUser.AccountID;
                int Id = (model.Id);



                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "SelectTopUpCategrory", Id);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    TopupCatList tl = new TopupCatList();
                  //  tl.Price = ds.Tables[0].Rows[i][2].ToString()+ "  " + ds.Tables[0].Rows[i][3].ToString();
                    tl.Price = ds.Tables[0].Rows[i][2].ToString();
                    tl.Val = ds.Tables[0].Rows[i][1].ToString();
                    tl.Id = ds.Tables[0].Rows[i][0].ToString();
                    cat.Topup.Add(tl);

                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }

                //}
                //else
                //{
                //    cat.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    cat.Code = "-203";

                //}

            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            cat.Code = DtMsg.Rows[0][0].ToString();
            cat.Message = DtMsg.Rows[0][1].ToString();
            return cat;

        }
    }
}

