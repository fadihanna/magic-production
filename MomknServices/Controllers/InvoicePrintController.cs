using System;
using System.Collections.Generic;
using System.Web.Http;
using System.Data.SqlClient;
using System.Data;
using MomknServices.Classes;

namespace MomknServices.Controllers
{
    public class InvoicePrintController : ApiController
    {

        Dictionary<string, string> CaseInsensitiveDictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);


        [HttpGet]

        [Tokenization]
        public string InvoicePrint(int Id, string ChannelId = "")
        {

            string CaseInsensitiveDictionary = "";
            try
            {
                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString);



                conn.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;

                    cmd.CommandText = "GetInv_details_print";

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", Id);


                    CaseInsensitiveDictionary = cmd.ExecuteScalar().ToString();

                }
                conn.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return CaseInsensitiveDictionary;
        }

    }

}
