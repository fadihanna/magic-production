using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Web;
namespace MomknServices.Controllers
{
    public class BalanceReportController : ApiController
    {

        //string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnectionReplca"].ConnectionString;
        int UserId = 0;
        DataTable DtMsg;
        [HttpGet]
        [Tokenization]
        public BalanceList Get(string from_date, string to_date, string Id, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            if (Id == null)
                Id = "-1";
            if (Id != "-1")
            {
                from_date = ("01/01/1900");
                to_date = ("01/01/1900");
            }
            BalanceList balList = new BalanceList();




            try
            {

                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{

                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetBalanceReportNew", (from_date), (to_date), LoginedUser.AccountID, Id);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Balance obj_Service = new Balance();
                            obj_Service.Id = ds.Tables[0].Rows[i]["Id"].ToString();
                            obj_Service.CenterId = ds.Tables[0].Rows[i]["CenterId"].ToString();
                            obj_Service.Before = ds.Tables[0].Rows[i]["Before"].ToString();
                            obj_Service.Descrp = ds.Tables[0].Rows[i]["Descrp"].ToString();
                            obj_Service.AddedTime = ds.Tables[0].Rows[i]["AddedTime"].ToString();
                            obj_Service.Amount = ds.Tables[0].Rows[i]["Amount"].ToString();
                            obj_Service.InvId = ds.Tables[0].Rows[i]["InvId"].ToString();
                            obj_Service.Added = ds.Tables[0].Rows[i]["Added"].ToString();
                            obj_Service.Sub = ds.Tables[0].Rows[i]["Sub"].ToString();
                            obj_Service.After = ds.Tables[0].Rows[i]["After"].ToString();
                            obj_Service.ServName = ds.Tables[0].Rows[i]["ServName"].ToString();
                            obj_Service.UserId = ds.Tables[0].Rows[i]["UserId"].ToString();

                            obj_Service.Tel = ds.Tables[0].Rows[i]["tel"].ToString();
                            obj_Service.ServId = ds.Tables[0].Rows[i]["ServId"].ToString();
                            obj_Service.FieldName = GetData.ReturnFieldName(Convert.ToInt32(obj_Service.ServId));

                            balList.Balances.Add(obj_Service);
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
              

            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }


            balList.Message = DtMsg.Rows[0][1].ToString();
            balList.Code = (DtMsg.Rows[0][0].ToString());
            return balList;
        }



        [HttpGet]
        [Tokenization]
        public BalanceList GetWithoutDesc(string from_date, string to_date, string Id, string MSerial, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            if (Id == null)
                Id = "-1";
            if (Id != "-1")
            {
                from_date = ("01/01/1900");
                to_date = ("01/01/1900");
            }
            BalanceList balList = new BalanceList();




            try
            {

                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{

                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetBalanceReportNew", (from_date), (to_date), LoginedUser.AccountID, Id);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Balance obj_Service = new Balance();
                            obj_Service.Id = ds.Tables[0].Rows[i]["Id"].ToString();
                            obj_Service.CenterId = ds.Tables[0].Rows[i]["CenterId"].ToString();
                            obj_Service.Before = ds.Tables[0].Rows[i]["Before"].ToString();
                            obj_Service.Descrp = "";
                            obj_Service.AddedTime = ds.Tables[0].Rows[i]["AddedTime"].ToString();
                            obj_Service.Amount = ds.Tables[0].Rows[i]["Amount"].ToString();
                            obj_Service.InvId = ds.Tables[0].Rows[i]["InvId"].ToString();
                            obj_Service.Added = ds.Tables[0].Rows[i]["Added"].ToString();
                            obj_Service.Sub = ds.Tables[0].Rows[i]["Sub"].ToString();
                            obj_Service.After = ds.Tables[0].Rows[i]["After"].ToString();
                            obj_Service.ServName = ds.Tables[0].Rows[i]["ServName"].ToString();
                            obj_Service.UserId = ds.Tables[0].Rows[i]["UserId"].ToString();

                            obj_Service.Tel = ds.Tables[0].Rows[i]["tel"].ToString();
                            obj_Service.ServId = ds.Tables[0].Rows[i]["ServId"].ToString();
                            obj_Service.FieldName = GetData.ReturnFieldName(Convert.ToInt32(obj_Service.ServId));

                            balList.Balances.Add(obj_Service);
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

            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            balList.Message = DtMsg.Rows[0][1].ToString();
            balList.Code = (DtMsg.Rows[0][0].ToString());
            return balList;
        }


    }
}
