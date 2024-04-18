using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Text;
using System.Configuration;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.Classes
{
    public class DataGenerateCardOutputDTO
    {
        public string transaction_id { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string date_time { get; set; }
        public List<List<TransactionPaymentRequestDetailsListOutputDTO>> details_list { get; set; }
    }

    public class GenerateCardOutputDTO
    {
        public bool success { get; set; }
        public string language { get; set; }
        public string action { get; set; }
        public int version { get; set; }
        public DataGenerateCardOutputDTO data { get; set; }
    }
    public class TransactionPaymentRequestDetailsListOutputDTO
    {

        public string key { get; set; }
        public string value { get; set; }
    }
    public class GenerateCardTestInputDTOO
    {
        public string lang { get; set; }
        public int service_id { get; set; }
        public int quantity { get; set; }
        public double amount { get; set; }
        public string external_id { get; set; }
    }
    public class BulkVoucherResponse
    {
        public string transactionId { get; set; }
        public List<VoucherDTO> vouchers { get; set; }
    }

    public class MomkenOrangeVoucherResponseDTO
    {
        public int code { get; set; }
        public string message { get; set; }
        public string providerResponse { get; set; }
        public string requestID { get; set; }
        public string providerTransactionID { get; set; }
        public string pin { get; set; }
        public string serialNumber { get; set; }
        public string expireDate { get; set; }
        public int providerID { get; set; }
    }
    public class VoucherDTO
    {
        public string pin { get; set; }
        public string serial { get; set; }
        public string transactionId { get; set; }
        public string providerTransactionID { get; set; }
    }
    public class VoucherIntegeration
    {
        public static string Inquiry_vouchers(string networkId, string Amount, string service_id_beee, int Count, int DenominationId, int userId, int requestId)
        {
            string result = "";
            try
            {

                int isStockAvailable = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                    "IsStockAvailable", service_id_beee, Amount, Count));
                List<VoucherDTO> voucherDTO = new List<VoucherDTO>();
                if (isStockAvailable == 1)
                {
                    for (int i = 0; i < Count; i++)
                    {
                        string databaseRes = Convert.ToString(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                            "GetVoucherFromStock", service_id_beee, Amount, userId, requestId));
                        voucherDTO.Add(new JavaScriptSerializer().Deserialize<BulkVoucherResponse>(databaseRes).vouchers.FirstOrDefault());
                    }
                    BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse() { vouchers = voucherDTO };
                    result = new JavaScriptSerializer().Serialize(bulkVoucherResponse);
                }
                else
                {
                    string baseAddress = @"http://localhost:8100/api/Momken/MomkenVoucher";
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "POST";
                    httpWebRequest.Timeout = 120000;

                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        string json = new JavaScriptSerializer().Serialize(new
                        {
                            network_id = networkId,
                            Service_ID = service_id_beee,
                            Value = Amount,
                            Count = Count.ToString()

                        });

                        streamWriter.Write(json);
                    }

                    HttpStatusCode statusCode;


                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                    }

                }
            }
            catch (System.Exception ex)
            {
                result = ex.Message;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }


        public static string Bee_vouchers(string query_result, string Amount, string service_id_beee, int Count, int DenominationId)
        {
            string result = "";
            try
            {
                string[] PSC = new string[4];
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/bulkVoucher/rest/service/";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0]);
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        transactionId = query_result,
                        serviceId = service_id_beee,
                        amount = Amount,
                        count = Count

                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();

                    //if (statusCode.ToString() == "OK")
                    //{

                    //    action_result = result;
                    //}
                    //else
                    //{
                    //    action_result = "";
                    //}
                }








            }
            catch (System.Exception ex)
            {
                result = ex.Message;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }
        public static GenerateCardOutputDTO Masary_Cards(string query_result, string Amount, string service_id_beee, int Count, int DenominationId, int newServiceID)
        {
            string baseAddress = "";
            GenerateCardOutputDTO result = null;
            try
            {
                baseAddress = @"http://localhost:8200/api/Masary/GenerateCards";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;
                //int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceIDFromDenominations", DenominationId).ToString());
                var beeValue = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceValueFromDenominations", DenominationId).ToString();
                double beeValueDecimal = !string.IsNullOrEmpty(beeValue) ? double.Parse(beeValue) : 0;
                GenerateCardTestInputDTOO topupRequest = new GenerateCardTestInputDTOO();
                topupRequest.lang = "ar";
                topupRequest.amount = beeValueDecimal == 0 ? double.Parse(Amount) * Count : beeValueDecimal * Count;        //inquiry
                topupRequest.service_id = newServiceID;// newServiceID;
                topupRequest.external_id = query_result;
                topupRequest.quantity = Count;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();

                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\logVoucherIntegration.txt";
                    //sb.Append(Environment.NewLine + "Response>>>" + json);

                    //// flush every 20 seconds as you do it
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\logVoucherIntegration.txt";
                    //sb.Append(Environment.NewLine + "Response>>>" + response);

                    //// flush every 20 seconds as you do it
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
                    result = new JavaScriptSerializer().Deserialize<GenerateCardOutputDTO>(response);
                }
            }
            catch (System.Exception ex)
            {
                result.success = false;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }
        public static GenerateCardOutputDTO Bee_Cards(string query_result, string Amount, string service_id_beee, int Count, int DenominationId)
        {
            string baseAddress = "";
            GenerateCardOutputDTO result = null;
            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/GenerateCards";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceIDFromDenominations", DenominationId).ToString());
                var beeValue = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceValueFromDenominations", DenominationId).ToString();
                double beeValueDecimal = !string.IsNullOrEmpty(beeValue) ? double.Parse(beeValue) : 0;
                GenerateCardTestInputDTOO topupRequest = new GenerateCardTestInputDTOO();
                topupRequest.lang = "ar";
                topupRequest.amount = beeValueDecimal == 0 ? double.Parse(Amount) * Count : beeValueDecimal * Count;        //inquiry
                topupRequest.service_id = newServiceID;// newServiceID;
                topupRequest.external_id = query_result;
                topupRequest.quantity = Count;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();

                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\logVoucherIntegration.txt";
                    //sb.Append(Environment.NewLine + "Response>>>" + json);

                    //// flush every 20 seconds as you do it
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\logVoucherIntegration.txt";
                    //sb.Append(Environment.NewLine + "Response>>>" + response);

                    //// flush every 20 seconds as you do it
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
                    result = new JavaScriptSerializer().Deserialize<GenerateCardOutputDTO>(response);
                }
            }
            catch (System.Exception ex)
            {
                result.success = false;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }
    }
}