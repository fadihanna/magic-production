
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Models;
using MomknServices.Classes;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ReturnServicesEDenoationsController : ApiController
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



                SqlDataReader rdr = DB.ExecuteReader(ConnectionString2, CommandType.Text, "select * from Efinance_Services where ID between 19 and 20");


                while (rdr.Read())
                {
                    Serv log_ver = new Serv();
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    log_ver.Name = rdr["Service_Name"].ToString();
                    log_ver.Value_money = "0";
                    log_ver.Deduct = "0";
                    log_ver.Service_ID = rdr["service_id"].ToString();
                    log_ver.Provider = rdr["Provider_ID"].ToString();
                    log_ver.Status_code = DtMsg.Rows[0][0].ToString();
                    log_ver.Status_message = DtMsg.Rows[0][1].ToString();
                    balList.Services.Add(log_ver);

                }

                rdr.Close();



            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }

            return balList;

        }



     

   

       
    }
}
