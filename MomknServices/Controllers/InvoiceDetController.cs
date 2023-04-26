using System;
using System.Collections.Generic;
using System.Web.Http;
using System.Data.SqlClient;
using System.Data;
using MomknServices.Classes;

namespace MomknServices.Controllers
{
    public class InvoiceDetController : ApiController
    {
    
            Dictionary<string, string> CaseInsensitiveDictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            [HttpGet]
        [Tokenization]

        public Dictionary<string, string> InvoiceDet(int Id, string ChannelId = "")
        {
            Dictionary<string, string> CaseInsensitiveDictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString);
          


                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;
                          cmd.CommandText = "GetInv_details";

                            cmd.CommandType = CommandType.StoredProcedure;
                           cmd.Parameters.AddWithValue("@Id", Id);

                      

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            foreach (DataRow row in dt.Rows)
                            {
                                foreach (DataColumn column in dt.Columns)
                                {
                                    CaseInsensitiveDictionary.Add(column.ColumnName, row[column].ToString());
                                }
                            }
                        }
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
