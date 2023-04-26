
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Models;
using MomknServices.Classes;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ReturnBanksController : ApiController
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

                ds = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "SELECT * FROM Banks");

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Serv log_ver = new Serv();
                    log_ver.Name = ds.Tables[0].Rows[i]["Bank_name"].ToString();

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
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
