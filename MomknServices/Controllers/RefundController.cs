
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Web;
using System;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class RefundController : ApiController
    {
        DataTable DtMsg;
        int UserId = 0;
        [HttpPost]
        [Tokenization]
        public ReasonList GetReason([FromBody] RefundInq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            ReasonList rl = new ReasonList();
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            try
            {

                //string UserName = model.UserName;
                //string Password = model.Password;
                //string CenterID = model.CenterID;
                int ServId = (model.ServId);

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "GetRefundReasonsByServId", ServId);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    Reason r = new Reason();

                    r.Name = ds.Tables[0].Rows[i][1].ToString();
                    r.Id = ds.Tables[0].Rows[i][0].ToString();
                    rl.Reasons.Add(r);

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
                //    rl.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    rl.Code = "-203";

                //}

            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

            }

            rl.Code = DtMsg.Rows[0][0].ToString();
            rl.Message = DtMsg.Rows[0][1].ToString();
            return rl;

        }
    }
}
