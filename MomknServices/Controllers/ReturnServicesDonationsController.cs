
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Models;
using MomknServices.Classes;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ReturnServicesDonationsController : ApiController
    {

        DataTable DtMsg;
        [HttpGet]

        [Tokenization]
        public ServList Get(string Language = "ar")
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            ServList balList = new ServList();


            try
            {

                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from Bee_donations_provider where Active=1");

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Serv log_ver = new Serv();

                    log_ver.Name = ds.Tables[0].Rows[i]["ProviderName_ar"].ToString();
                    log_ver.Value_money = "0";
                    log_ver.Deduct = "0";
                    log_ver.Service_ID = ds.Tables[0].Rows[i]["ProviderID"].ToString();
                    log_ver.Provider = ds.Tables[0].Rows[i]["ProviderName_ar"].ToString();

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    log_ver.Status_code = DtMsg.Rows[0][0].ToString();
                    log_ver.Status_message = DtMsg.Rows[0][1].ToString();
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


            balList.Code = DtMsg.Rows[0][0].ToString();
            balList.Message = DtMsg.Rows[0][1].ToString();

            return balList;

        }



        [HttpGet]
        [Tokenization]
        public ServList Get(string ProviderID, string Language = "ar")
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
          

            ServList balList = new ServList();
            try
            {

                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "SelectBee_Sev_donations",ProviderID);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Serv log_ver = new Serv();

                   

                    log_ver.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    log_ver.Value_money = ds.Tables[0].Rows[i]["added_money"].ToString();
                    log_ver.Deduct = ds.Tables[0].Rows[i]["Donation_Val"].ToString();
                    log_ver.Provider = ds.Tables[0].Rows[i]["Provider"].ToString();
                    log_ver.Service_ID = ds.Tables[0].Rows[i]["Service_ID"].ToString();
                    log_ver.Biller_Id = ds.Tables[0].Rows[i]["Name_en"].ToString();
                    log_ver.ServiceType = ds.Tables[0].Rows[i]["ServiceType"].ToString();
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    log_ver.Status_code = DtMsg.Rows[0][0].ToString();
                    log_ver.Status_message = DtMsg.Rows[0][1].ToString();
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

            balList.Code = DtMsg.Rows[0][0].ToString();
            balList.Message = DtMsg.Rows[0][1].ToString();
            return balList;

        }

   

       
    }
}
