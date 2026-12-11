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
using static MomknServices.Classes.Damen.CardDTO.CardDTO;
using MomknServices.DBLayer;
using System.Net.Security;
using MomknServices.Models;
using System.Security.Cryptography;
using System.Threading.Tasks;
using MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.CSPPaymentResVoucherDTO;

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
                    string baseAddress = @"http://45.240.88.121:8900/api/Momken/MomkenVoucher";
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

        public static string Damen_vouchers(string networkId, string Amount, int Count, string HostTransactiontId, int AccountID, string ChannelIdentifier, int DenominationID, float Value, int NewRequestID)
        {
            string result = "";
            try
            {
                string servID = string.Empty;
                string requestName = string.Empty;
                BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse
                {
                    transactionId = null,
                    vouchers = new List<VoucherDTO>()
                };

                switch (networkId)
                {
                    case "3":
                        servID = "2158";
                        requestName = "etisalat_pay";
                        break;
                    case "4":
                        servID = "1856";
                        requestName = "voucher_pay";
                        break;
                    case "2":
                        switch (Amount)
                        {
                            case "16.5":
                                servID = "1902";
                                requestName = "PmtAddRq";
                                break;
                            case "13":
                                servID = "1858";
                                requestName = "PmtAddRq";
                                break;
                            case "19.5":
                                servID = "1903";
                                requestName = "PmtAddRq";
                                break;
                            case "26":
                                servID = "1904";
                                requestName = "PmtAddRq";
                                break;
                            case "200":
                                servID = "1940";
                                requestName = "PmtAddRq";
                                break;
                            case "50":
                                servID = "1608";
                                requestName = "PmtAddRq";
                                break;
                            case "100":
                                servID = "1609";
                                requestName = "PmtAddRq";
                                break;
                            case "25":
                                servID = "1894";
                                requestName = "PmtAddRq";
                                break;
                            case "5":
                                servID = "2198";
                                requestName = "PmtAddRq";
                                break;
                            case "15":
                                servID = "2199";
                                requestName = "PmtAddRq";
                                break;
                            case "19":
                                servID = "2200";
                                requestName = "PmtAddRq";
                                break;
                            case "22.5":
                                servID = "2201";
                                requestName = "PmtAddRq";
                                break;
                            case "30":
                                servID = "2202";
                                requestName = "PmtAddRq";
                                break;
                            default:
                                throw new Exception($"Invalid Amount for networkId 2: {Amount}");
                        }
                        break;
                    default:
                        throw new Exception("Invalid networkId");
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                for (int i = 0; i < Count; i++)
                {
                    if (i > 0)
                    {
                        NewRequestID = DB_Request.AddRequest(HostTransactiontId, AccountID, DenominationID, Value, "", ChannelIdentifier);
                    }

                    var requestBody = new Damen.CardDTO.CardDTO.DamenCardRequestRoot
                    {
                        ser_id = servID,
                        request_type = "P",
                        request_name = requestName,
                        entity_transaction_id = NewRequestID.ToString(),
                        serviceDataFileds = new ServiceDataFileds
                        {
                            quantity = 1,
                            amount = decimal.Parse(Amount),
                            service_charge = 0
                        }
                    };

                    var jsonRequest = new JavaScriptSerializer().Serialize(requestBody);
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create("http://45.240.88.121:8900/api/Damen/GenerateCard");
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "POST";
                    httpWebRequest.Timeout = 120000;

                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        streamWriter.Write(jsonRequest);
                        streamWriter.Flush();
                    }

                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                        var log_in = new JavaScriptSerializer().Deserialize<DamenCardResponseRoot>(result);

                        // Check if the response status indicates success
                        if (log_in?.status?.code == "success" && log_in?.result?.userServiceDataFileds != null)
                        {
                            var voucher = new VoucherDTO
                            {
                                pin = log_in.result.userServiceDataFileds.pin_code,
                                serial = log_in.result.userServiceDataFileds.serial_number,
                                transactionId = log_in.result.formatedReferance_id,
                                providerTransactionID = null
                            };

                            bulkVoucherResponse.vouchers.Add(voucher);
                        }
                        else
                        {
                            // Handle failure - return the actual error response
                            string errorMessage = log_in?.status?.msg?.UserMessage ?? "Unknown error";
                            string errorMessageAr = log_in?.status?.msg?.UserMessageAr ?? "خطأ غير معروف";

                            // Return a structured error response that can be detected by the calling code
                            var errorResponse = new
                            {
                                status = "error",
                                code = log_in?.status?.code ?? "UnknownError",
                                message = errorMessage,
                                messageAr = errorMessageAr,
                                level = log_in?.status?.level ?? ""
                            };

                            return new JavaScriptSerializer().Serialize(errorResponse);
                        }
                    }
                }

                return new JavaScriptSerializer().Serialize(bulkVoucherResponse);
            }
            catch (System.Exception ex)
            {
                // Return error response for exceptions
                var errorResponse = new
                {
                    status = "error",
                    code = "Exception",
                    message = ex.Message,
                    messageAr = "حدث خطأ في النظام"
                };
                return new JavaScriptSerializer().Serialize(errorResponse);
            }
        }
        public static string FawryCommonPayment_API(string networkId, string Amount, int Count, string HostTransactiontId, int AccountID, string ChannelIdentifier, Denomination D, float Value, int NewRequestID)
        {
            string result = "";
            string billingAcct = string.Empty;
            string customerName = string.Empty;
            string billTypCode = string.Empty;

            BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse
            {
                transactionId = null,
                vouchers = new List<VoucherDTO>()
            };
            List<int> EtisalatVoucherBTC = new List<int>() { 1465, 1466, 1467, 1468, 1469, 1470, 1471, 1676, 1677, 1678, 1679, 1680, 1681, 1682, 1683,1770 };
            List<int> EtisalathekayaBTC = new List<int>() { 1684, 1685, 1686, 1687, 1688, 1689, 1690, 1691 };
            List<int> VodafoneVoucherBTC = new List<int>() { 417, 418, 419, 420, 1439, 1440, 1441, 1442, 1651, 1652, 1655, 1653, 1654 };

            if (EtisalatVoucherBTC.Contains(D.ID))
                billTypCode = "133";
            if (EtisalathekayaBTC.Contains(D.ID))
                billTypCode = "1333";
            if (VodafoneVoucherBTC.Contains(D.ID))
                billTypCode = "1310";
            if (D.ID == 1656)
            { billTypCode = "1315"; Amount = "74.29"; }
            else if (D.ID == 1657)
            { billTypCode = "1311"; Amount = "114.29"; }
            else if (D.ID == 1658)
            { billTypCode = "1312"; Amount = "164.29"; }
            else if (D.ID == 1659)
            { billTypCode = "1313"; Amount = "250"; }
            else if (D.ID == 1660)
            { billTypCode = "1314"; Amount = "492.86"; }

            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });

                for (int i = 0; i < Count; i++)
                {
                    string paymentId = NewRequestID + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");
                    var pmtid = DateTime.Now.ToString("yyyyMMddhhmmss");
                    Guid newGuid = Guid.NewGuid();
                    string requestId = newGuid.ToString();

                    if (i > 0)
                    {
                        NewRequestID = DB_Request.AddRequest(HostTransactiontId, AccountID, D.ID, Value, pmtid, ChannelIdentifier);
                    }

                    var PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPPaymentVoucher");

                    // ========== بداية الـ Retry Logic ==========
                    int maxRetries = 2; // أقصى عدد مرات إعادة المحاولة (يعني 3 محاولات كحد أقصى)
                    bool requestSuccess = false;
                    string response = "";

                    for (int attempt = 0; attempt <= maxRetries; attempt++)
                    {
                        try
                        {
                            var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));
                            httpWebRequest.ContentType = "application/json";
                            httpWebRequest.Method = "POST";
                            httpWebRequest.Timeout = 180000;
                            HttpStatusCode statusCode;

                            var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                            {
                                requestId = requestId,
                                billTypeCode = billTypCode,
                                asyncRequestId = requestId,
                                amount = Amount.ToString(),
                                billingAcct = "",
                                paymentId = paymentId
                            };

                            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                                streamWriter.Write(json);
                            }

                            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                            statusCode = httpResponse.StatusCode;

                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                response = streamReader.ReadToEnd();
                            }

                            // لو الـ Response فيها النص ده، نعتبرها فشل ونعيد المحاولة
                            if (response.Contains("A connection attempt failed because the connected party did not properly respond") ||
                                response.Contains("did not properly respond after a period of time") ||
                                response.Contains("failed to respond"))
                            {
                                if (attempt < maxRetries)
                                {
                                    // سجل المحاولة الفاشلة
                                    var filePath = @"C:\DB\topupexception.txt";
                                    StringBuilder sb = new StringBuilder();
                                    sb.Append(Environment.NewLine + "محاولة فاشلة - هعيد المحاولة مرة تانيه | RequestID: " + NewRequestID + " | attempt: " + attempt + " | dt: " + DateTime.Now);
                                    File.AppendAllText(filePath, sb.ToString());

                                      Task.Delay(1000); // استنى 1 ثانية قبل المحاولة الجديدة
                                    continue; // ارجع جرب تاني
                                }
                                else
                                {
                                    // خلصت المحاولات، سجل الفشل النهائي
                                    var filePath = @"C:\DB\topupexception.txt";
                                    StringBuilder sb = new StringBuilder();
                                    sb.Append(Environment.NewLine + "فشلت كل المحاولات | RequestID: " + NewRequestID + " | attempts: " + (maxRetries + 1) + " | dt: " + DateTime.Now);
                                    File.AppendAllText(filePath, sb.ToString());
                                    throw new Exception(response);
                                }
                            }

                            // لو وصلنا هنا، يبقى الـ Response سليمة
                            var fawryPaymentres = new JavaScriptSerializer().Deserialize<CSPPaymentResRoot>(response);

                            if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                            {
                                var voucher = new VoucherDTO
                                {
                                    pin = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal.FirstOrDefault().VouchInfo.VouchPIN,
                                    serial = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal.FirstOrDefault().VouchInfo.VouchSN,
                                    transactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),
                                    providerTransactionID = null
                                };

                                try
                                {
                                    voucher.pin = DecryptVoucher("v5gqV0WobnCniZ3EMQSGUVgmJSOzrv28", voucher.pin);
                                }
                                catch { }

                                bulkVoucherResponse.vouchers.Add(voucher);
                                requestSuccess = true;
                                break; // نجحنا، نخرج من حلقة المحاولات
                            }
                        }
                        catch (Exception ex)
                        {
                            response = ex.Message;

                            var filePath = @"C:\DB\topupexception.txt";
                            StringBuilder sb = new StringBuilder();
                            sb.Append(Environment.NewLine + "Exception في المحاولة | RequestID: " + NewRequestID + " | attempt: " + attempt + " | dt: " + DateTime.Now + " | Error: " + ex.Message);
                            File.AppendAllText(filePath, sb.ToString());

                            if (attempt < maxRetries)
                            {
                                  Task.Delay(1000);
                                continue;
                            }
                            throw;
                        }
                    }

                    if (!requestSuccess)
                    {
                        // لو فشلت كل المحاولات، نسجل ونكمل للـ i التالية
                        var filePath = @"C:\DB\topupexception.txt";
                        StringBuilder sb = new StringBuilder();
                        sb.Append(Environment.NewLine + "فشل كامل للطلب | RequestID: " + NewRequestID + " | هنتخطاه ونكمل الباقي");
                        File.AppendAllText(filePath, sb.ToString());
                    }
                    // ========== نهاية الـ Retry Logic ==========
                }

                if (bulkVoucherResponse.vouchers.Count > 0)
                    return new JavaScriptSerializer().Serialize(bulkVoucherResponse);
            }
            catch (System.Exception ex)
            {
                var filePath = @"C:\DB\topupexception.txt";
                StringBuilder sb = new StringBuilder();
                sb.Append(Environment.NewLine + "خطأ عام في الفنكشن | RequestID: " + NewRequestID + " | Error: " + ex.Message);
                File.AppendAllText(filePath, sb.ToString());
            }
            return result;
        }
        public static string DecryptVoucher(string base64Key, string encryptedValue)
        {
            const string algorithm = "TripleDES";

            byte[] key = Convert.FromBase64String(base64Key);
            byte[] cipherBytes = Convert.FromBase64String(encryptedValue);

            using (var tdes = TripleDES.Create())
            {
                tdes.Key = key;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var decryptor = tdes.CreateDecryptor())
                {
                    byte[] decodedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(decodedBytes);
                }
            }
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GenerateCards";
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
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/GenerateCards";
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