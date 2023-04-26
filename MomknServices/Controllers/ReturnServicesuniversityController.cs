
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
    public class ReturnServicesuniversityController : ApiController
    {

        DataTable DtMsg;
        [HttpGet]

        [Tokenization]
        public ServList Get(string Language = "ar")
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
            ServList balList = new ServList();
            try
            {



                SqlDataReader rdr = DB.ExecuteReader(ConnectionString2, CommandType.Text, "SELECT * FROM Efinance_Services where ServId=142 and Active=1");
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
            balList.Message = DtMsg.Rows[0][1].ToString();
            balList.Code = DtMsg.Rows[0][0].ToString();
            return balList;

        }



     

   

       
    }
}
