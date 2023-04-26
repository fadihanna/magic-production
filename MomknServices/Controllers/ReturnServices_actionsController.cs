
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Models;
using MomknServices.Classes;



namespace MomknServices.Controllers
{
    public class ReturnServices_actionsController : ApiController
    {

      




        [HttpGet]
        [Tokenization]

        public ServList Get(string Provider_Num, string ChannelId = "")
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
            string Provider_name="";

            ServList balList = new ServList();
            try
            {

                if (Provider_Num == "1")
                {
                    Provider_name = "فودافون";
                }


                if (Provider_Num == "2")
                {
                    Provider_name = "موبينيل";
                }


                if (Provider_Num == "3")
                {
                    Provider_name = "إتصالات";
                }

                SqlDataReader rdr = DB.ExecuteReader(ConnectionString2, CommandType.Text, "select * from Masary_Sev where Provider='" + Provider_name + "'");


                while (rdr.Read())
                {
                    Serv log_ver = new Serv();

                    log_ver.Name = rdr["Name"].ToString();
                    log_ver.Value_money = rdr["Value"].ToString();
                    log_ver.Deduct =  rdr["Price"].ToString();
                    log_ver.Provider = Provider_name;
                    log_ver.Status_code="200";
                    log_ver.Status_message="success";
                    balList.Services.Add(log_ver);

                }
                


              

            }
            catch (System.Exception ex)
            {
               
               
            }

            return balList;

        }

   

       
    }
}
