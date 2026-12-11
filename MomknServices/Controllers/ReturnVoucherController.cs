using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ReturnVoucherController : ApiController
    {
        DataTable DtMsg;
        [HttpGet]
        [Tokenization]

        public ServList Get(string Provider_Num, string Language = "ar")
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
            int ServiceId = 0;

            ServList balList = new ServList();


            ServiceId = GetData.MapVoucherServiceId(Convert.ToInt32(Provider_Num));

            try
            {

                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "[ReturnActiveVouchers]", ServiceId);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Serv log_ver = new Serv();


                    log_ver.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    log_ver.Value_money = ds.Tables[0].Rows[i]["Value"].ToString();
                    log_ver.Service_ID = ds.Tables[0].Rows[i]["Service_ID"].ToString();
                    log_ver.Deduct = ds.Tables[0].Rows[i]["Price"].ToString();

                    log_ver.Provider = ds.Tables[0].Rows[i]["Provider"].ToString();
                    log_ver.ServiceType = ds.Tables[0].Rows[i]["NameAr"] != null && ds.Tables[0].Rows[i]["NameAr"] != DBNull.Value ? ds.Tables[0].Rows[i]["NameAr"].ToString() : "1";

                    log_ver.Status_code = "200";
                    log_ver.Status_message = "success";
                    balList.Services.Add(log_ver);
                }

                if (ds.Tables[0].Rows.Count > 0)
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
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

            }
            balList.Message = DtMsg.Rows[0][1].ToString();
            balList.Code = DtMsg.Rows[0][0].ToString();
            return balList;

        }

    }
}
