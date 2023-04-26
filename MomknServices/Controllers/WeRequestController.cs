
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Drawing;
using System.IO;





namespace MomknServices.Controllers
{
    public class WeRequestController : ApiController
    {
     

        [HttpGet]
      
        public WEReport WeRequest(string ReqParam)
        {
         
            WEReport log_in = new WEReport();
            SqlDataReader DR = DB.ExecuteReader(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Get_Tedata_Report", ReqParam);
           


            if (DR.Read())
            {
                log_in.Code = "200";
                log_in.Message = DR["state"].ToString();

                log_in.ClientPhone = DR["ClientPhone"].ToString();
                log_in.TotalPrice = DR["TotalPrice"].ToString();

                log_in.SimbaReceipt = DR["TransInv"].ToString();
                log_in.RequestId = DR["faw_BillerId"].ToString();

                log_in.MokmnInvoiceId = DR["Id"].ToString();
                log_in.AddedTime = DR["AddedTime"].ToString();

                log_in.Tel_code = DR["tel_code"].ToString();
                log_in.Tel_number = DR["tel_number"].ToString();
                log_in.WEResponse = DR["Provider_Response"].ToString();

               



            }
            else
            {

                log_in.Code = "-1";
                log_in.Message = "لايوجد نتيجة استعلامك بهذا الرقم  ";
              

            }

            DR.Close();
            return log_in;
        }


    }
}
