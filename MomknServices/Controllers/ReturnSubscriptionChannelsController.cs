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
    public class ReturnSubscriptionChannelsController : ApiController
    {

        int UserId = 0;
        DataTable DtMsg;

        [HttpGet]
        [Tokenization]
        public ChannelsList Get(/*string UserName, string Password, string CenId*/string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            ChannelsList clList = new ChannelsList();


            try
            {

                int cenId = Int32.Parse(LoginedUser.AccountID);


                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, CommandType.StoredProcedure, "GetSubscriptionChannels");
                if (myDataSet.Tables.Count > 0)
                {
                    if (myDataSet.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < myDataSet.Tables[0].Rows.Count; i++)
                        {
                            Channel c = new Channel();
                            c.Service_Name = Convert.ToString(myDataSet.Tables[0].Rows[i]["Service_Name"]);
                            c.Payment_Type = Convert.ToInt32(myDataSet.Tables[0].Rows[i]["Payment_Type"]);
                            c.Service_ID = Convert.ToInt32(myDataSet.Tables[0].Rows[i]["service_id"]);

                            clList.Channels.Add(c);
                        }
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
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

        [HttpGet]
        [Tokenization]
        public PaymentTypeList Get(/*string UserName, string Password, string CenId,*/ int service_id, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            PaymentTypeList plList = new PaymentTypeList();


            try
            {

                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetEfinanceServicesMini", service_id);
                if (myDataSet.Tables.Count > 0)
                {
                    if (myDataSet.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < myDataSet.Tables[0].Rows.Count; i++)
                        {
                            PaymentType p = new PaymentType();
                            p.ID = Convert.ToInt32(myDataSet.Tables[0].Rows[i]["Id"]);
                            p.Payment_Type = Convert.ToString(myDataSet.Tables[0].Rows[i]["Payment_Type"]);


                            plList.PaymentTypes.Add(p);
                        }
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }
                //}
                //else
                //{

                //    plList.Code = "-1";
                //    plList.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}

            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

            }
            plList.Code = DtMsg.Rows[0][0].ToString();
            plList.Message = DtMsg.Rows[0][1].ToString();
            return plList;

        }

    }
}
