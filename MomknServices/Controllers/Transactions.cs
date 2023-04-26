using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using MomknServices.Classes;
using System.Data;
using MomknServices.DBLayer;
using System.Web;

namespace MomknServices.Controllers
{
    public class TransactionsController : ApiController
    {
        DataTable DtMsg;
        int UserId = 0;
        [HttpPost]
        [ActionName("transactions")]
        public MainResponse Transactions([FromBody] Authentication Model, int id, string Language = "ar")
        {
            MainResponse M = new Models.MainResponse();
            try
            {
                if (Validates.Authenticate(Model.UserName, Model.Password, Model.AccountID.ToString(), out UserId))
                {

                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdatePengingPaymentCardStatus", id, 3);
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);

                }
            }
            catch
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            M.Message = DtMsg.Rows[0][1].ToString();
            M.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            return M;

        }

    }
}
