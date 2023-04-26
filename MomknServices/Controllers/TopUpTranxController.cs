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
    public class TopUpTranxController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;

        TopupType type = new TopupType();
        TopupCat cat = new TopupCat();
        DataTable DtMsg;


        [HttpPost]
        [Tokenization]
        public TopupValue Topup([FromBody] TopupFees model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            TopupValue echarge_log = new TopupValue();
            Single amt = 0;
            try
            {


                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{


                amt = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "return_topup_price", model.NetworkId, model.Value, model.Id).ToString());

                if (double.Parse(echarge_log.Value) < 0)
                    echarge_log.Value = "0.000";
                //المبلغ الكلي للتحصيل
                echarge_log.Amount = amt.ToString("0.000");

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                echarge_log.Amount = "0";

            }

            echarge_log.Message = DtMsg.Rows[0][1].ToString();
            echarge_log.Code = DtMsg.Rows[0][0].ToString();
            return echarge_log;

        }

        [HttpPost]
        [Tokenization]
        public TopupType TopupType([FromBody] TopupTypeInq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //string user_id = "0";
            try
            {

                string UserName = LoginedUser.UserName;
                //string Password = model.Password;
                string CenterID = LoginedUser.AccountID;
                string ServiceType = (model.ServiceType);
                string Provider = (model.Provider.ToString());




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

            type.Message = DtMsg.Rows[0][1].ToString();
            type.Code = DtMsg.Rows[0][0].ToString();
            return type;



        }

        [HttpPost]
        [Tokenization]
        public TopupCat TopupCategrory([FromBody] TopupCatInq model)
        {


            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);



            //string user_id = "0";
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

            cat.Message = DtMsg.Rows[0][1].ToString();
            cat.Code = DtMsg.Rows[0][0].ToString();
            return cat;

        }
    }
}

