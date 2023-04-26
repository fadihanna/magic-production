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
    public class TransferPointsController : ApiController
    {

        GlobalService gserv = new GlobalService();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        int ServId = 163;
        DataTable DtMsg;


        [HttpGet]
        [Tokenization]

        public GlobalService TransferPoints(/*String UserName, string Password, string CenterID,*/string amount, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            ServId = 163;


            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                }
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{

                    DataSet myDSet = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select top (1)* from PointsReplace where CenterId='" + int.Parse(LoginedUser.AccountID) + "' and acccept=0 order by AddedTime desc");
                    if (myDSet.Tables[0].Rows.Count == 0)
                    {
                        int DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "points_replace_request", int.Parse(LoginedUser.AccountID),
                                                      int.Parse(amount), 0, 0, UserId));

                        if (DepositeId != -1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                        }
                        else
                        {
                            myDataSet = DB.ExecuteDataset(ConnectionString2, "GetAccountDetail", LoginedUser.AccountID);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                           
                        }
                        gserv.Invoice_num = DepositeId.ToString();
                    }
                    else
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PreviousRequestUnderProcess, 0, Language);
                        gserv.Invoice_num = "0";

                    }

                    gserv.Value = amount;
                    gserv.Service_name = "استبدال نقاط ";
                    gserv.AddedTime = DateTime.Now.ToString();

                    gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                    //}

                    //else
                    //{
                    //    gserv.Message = "خطأ: بياناتك للدخول خاطئة من فضلك قم بمراجعه الشركة! ";
                    //    gserv.Invoice_num = "-1";
                    //    gserv.Code = "-1";

                    //}
                }

            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                gserv.Invoice_num = "-5";
            }
            gserv.Message = DtMsg.Rows[0][1].ToString();
            gserv.Code = DtMsg.Rows[0][0].ToString();
            return gserv;

        }


    }
}
