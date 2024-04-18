using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Data;
using System.Collections.Specialized;
using MomknServices.Classes;
using NLog;
using MomknServices.DBLayer;
using System.Web;
using System.IO;
using System.Web.Script.Serialization;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using MomknServices.IntegerationLayer;
using Newtonsoft.Json;
using System.Threading;
using System.Linq;
using System.Xml;
using MomknServices.Classes.DAO;
using MomknServices.Models.FawryDTO.Calcel;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO;
using System.Reflection;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;

namespace MomknServices.Controllers
{
    public class ElectronicCharger2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0, error = 0, ProviderServiceRequestID = 0;
        private static Logger logger = LogManager.GetCurrentClassLogger();
        Echarge echarge_log = new Echarge();
        string[] PSC = new string[4];
        Log l = new Log();
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        DenominationProviderConfiguration DPC;
        Logging L = new Logging();

        public ElectronicCharger2Controller()
        {

        }

        private int return_Service_bee(string network, string value)
        {
            int service_id_beee = 0;
            service_id_beee = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "CheckTopUpValue", get_network_name(network, 0), value).ToString());
            return service_id_beee;
        }
        private TopUpModel RenewOrangeQuote(string request_id, string mobile, string amount)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            string msg = "";
            int insertdId = 0;

            responseString = "";
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                baseAddress = @"http://localhost:8100/api/Orange/Renewal";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;

                OrangeChargingOnAirDataInputDTO topupRequest = new OrangeChargingOnAirDataInputDTO();
                topupRequest.MSISDN2 = mobile;
                topupRequest.Amount = amount;
                topupRequest.EXTREFNUM = request_id;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();//"{\"success\":true,\"transaction_id\":\"315523252918\",\"ServiceVersion\":184,\"chargeAmount\":0,\"amount\":0,\"parameterInput\":\"01558305025\",\"StatusText\":\"ناجح\",\"InfoText\":null,\"inquiry_transaction_id\":null}";// 
                    model = new JavaScriptSerializer().Deserialize<TopUpModel>(responseString);
                }
            }
            catch (WebException ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }

            model.msg = msg;
            model.Response = msg;
            return model;
        }
        private TopUpModel RenewOrangeGOQuoteFawry(string request_id, string mobile, string amount, string serial)// decimal totalAmount, string ExtraBillInfo, out string providerResponse, string extrabillingacctkey, string paymentRequestId) // api
        {
            BtechInquiryRes OrangeGOPakeges = GetRenewValue_Fawryinquiry(mobile);
            string billTypeCode = "12271";
            string providerResponse = "";
            Guid newGuid = Guid.NewGuid();
            string guidString = newGuid.ToString();
            string paymentId = request_id + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");
            TopUpModel paymentRes = new TopUpModel();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8100/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;


                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = guidString,
                    billerRefInfo = OrangeGOPakeges.BillInfo,
                    asyncRequestId = OrangeGOPakeges.InquiryId,
                    billTypeCode = billTypeCode,
                    posSerial = serial,
                    amount = amount,
                    billingAcct = mobile,
                    extraBillingAcct = "",
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);

                    StringBuilder sb = new StringBuilder();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    //string response = "{\n  \"Response\": {\n    \"SignonRs\": {\n      \"ServerDt\": \"2023-09-05T18:49:56.236\",\n      \"Language\": \"ar-eg\",\n      \"SignonProfile\": {\n        \"Sender\": \"MAGICPAY\",\n        \"Receiver\": \"MAGICPAY_INT\",\n        \"MsgCode\": \"PmtAddRs\",\n        \"Version\": \"MAGICPAY\"\n      }\n    },\n    \"PaySvcRs\": {\n      \"RqUID\": \"9b2a2ccc-b121-4e25-8242-7886c6c9b36f\",\n      \"AsyncRqUID\": \"9edb8e1b-74af-4595-9f19-d674bf4983f1\",\n      \"MsgRqHdr\": {\n        \"NetworkTrnInfo\": {\n          \"OriginatorCode\": \"MAGICPAY\",\n          \"TerminalId\": \"14055434\"\n        },\n        \"ClientTerminalSeqId\": \"24160050154556-09052023\",\n        \"CustomProperties\": {\n          \"CustomProperty\": [\n            {\n              \"Key\": \"CustRefNum\",\n              \"Value\": \"100004593495\"\n            },\n            {\n              \"Key\": \"TrxDate\",\n              \"Value\": \"Tue Sep 05 18:49:54.882 EEST 2023\"\n            }\n          ]\n        }\n      },\n      \"Status\": {\n        \"StatusCode\": 200,\n        \"Severity\": \"Info\",\n        \"StatusDesc\": \"Success.\"\n      },\n      \"PmtAddRs\": {\n        \"PmtInfoVal\": [\n          {\n            \"status\": {\n              \"StatusCode\": 200,\n              \"Severity\": \"Info\",\n              \"StatusDesc\": \"Success.\"\n            },\n            \"PmtTransId\": [\n              {\n                \"PmtId\": \"8034de15-b3fa-4993-8b79-65c2d14a69ca\",\n                \"PmtIdType\": \"FPTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:56.196\"\n              },\n              {\n                \"PmtId\": \"5ade73ee-eff6-412d-a404-267c3b42b69b\",\n                \"PmtIdType\": \"BNKPTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:54.882\"\n              },\n              {\n                \"PmtId\": \"8967759741\",\n                \"PmtIdType\": \"BNKDTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:55.166\"\n              },\n              {\n                \"PmtId\": \"100004593495\",\n                \"PmtIdType\": \"FCRN\",\n                \"CreatedDt\": \"2023-09-05T18:49:54.882\"\n              }\n            ],\n            \"PmtInfo\": {\n              \"CorrelationUID\": \"5ade73ee-eff6-412d-a404-267c3b42b69b\",\n              \"BillingAcct\": \"5167584\",\n              \"BillRefNumber\": \"89f1ff49-01d0-4b01-807a-ec1a9d11ec52\",\n              \"BillTypeCode\": 768,\n              \"BankId\": \"MAGICPAY\",\n              \"DeliveryMethod\": \"INT\",\n              \"CurAmt\": {\n                \"Amt\": 233.00,\n                \"CurCode\": \"EGP\"\n              },\n              \"FeesAmt\": {\n                \"Amt\": 9.50,\n                \"CurCode\": \"EGP\"\n              },\n              \"DepAccIdFrom\": {\n                \"AcctId\": \"14055434\",\n                \"AcctType\": \"Default\",\n                \"AcctCur\": \"EGP\",\n                \"Balance\": {\n                  \"Balance\": 50756.61,\n                  \"CurCode\": \"EGP\"\n                }\n              },\n              \"PmtMethod\": \"Cash\",\n              \"PrcDt\": \"2016-07-24\",\n              \"MerchantName\": \"MAGICPAY\"\n            }\n          }\n        ]\n      }\n    }\n  }\n}";// streamReader.ReadToEnd();
                    providerResponse = response;
                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {

                        paymentRes = new TopUpModel()
                        {
                            Code = "200",
                            Message = "عمليه ناجحه",
                            ProviderTransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString() paymentId,
                            msg = "تجديد باقة GO أورانج"
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return paymentRes;
        }
        private BtechInquiryRes GetRenewValue_Fawryinquiry(string mobile_no)
        {
            string extraBillingAcct = "";
            BtechInquiryRes inquiryRes = new BtechInquiryRes();
            try
            {
                Guid newGuid = Guid.NewGuid();
                string guidString = newGuid.ToString();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = guidString,
                    billingAcct = mobile_no,
                    billertypeCode = "12271",
                    extraBillingAcct = extraBillingAcct
                };
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    if (statusCode.ToString() == "OK")
                    {
                        MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                        fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);

                        if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                        {

                            var customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                            var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                            var originalAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                            var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                            var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();

                            inquiryRes = new BtechInquiryRes()
                            {
                                Code = "200",
                                Message = "عمليه ناجحه" + customerName,
                                Amount = originalAmount,
                                BillInfo = billref,
                                InquiryId = asyncRequestId
                            };
                        }
                        else
                        {
                            inquiryRes = new BtechInquiryRes()
                            {
                                Code = "-1",
                                Message = "عمليه فاشلة"
                            };
                        }
                    }
                }
            }

            catch (System.Exception ex)
            {
            }

            return inquiryRes;
        }
        private TopUpModel BeeRequest(string request_id, string mobile, string amount, int DenominationId, string providerID, string serviceID, string network_id)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            string msg = "";
            int insertdId = 0;

            responseString = "";
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/Topup/";
                baseAddress = @"http://localhost:8100/api/Masary/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;
                //int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID", serviceID).ToString());
                var provider = network_id == "4" ? "المصرية WE" : null;
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID", serviceID, provider).ToString());

                string[] a = amount.Split(new char[] { '.' });
                var modifyAmout = a.Length > 1 && a[1].StartsWith("0") ? Math.Round(double.Parse(amount), 1) : Math.Round(double.Parse(amount), 2);

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = modifyAmout;
                topupRequest.serviceId = newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = mobile;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);

                    insertdId = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", null,
                    ((int)RequestType.Topup), "ElectronicCharge2", newServiceID.ToString(), null, null, json, null, decimal.Parse(amount), null, request_id, null, 1).ToString());
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();//"{\"success\":true,\"transaction_id\":\"315523252918\",\"ServiceVersion\":184,\"chargeAmount\":0,\"amount\":0,\"parameterInput\":\"01558305025\",\"StatusText\":\"ناجح\",\"InfoText\":null,\"inquiry_transaction_id\":null}";// 
                    JObject o = JObject.Parse(responseString);
                    TopUpResponse response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                    msg = statusCode.ToString() + " " + responseString;
                    model.Code = (response.success == true && (response.StatusText == "ناجح" || response.StatusText == "جديد" || response?.StatusText?.ToLower() == "success" || response?.StatusText == "IN_PROGRESS" || response?.StatusText == "NEW" || response?.StatusText?.ToLower() == "success")) ? "200" : "-3";// o["statusCode"].ToString();
                    model.Message = responseString;
                    model.ServiceCharge = response.chargeAmount;
                    model.status_text = response.StatusText;
                    model.Success = response.success;
                    model.ProviderTransactionId = response != null && response.transaction_id != null ? response.transaction_id.ToString() : string.Empty;


                    var isupdated = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", insertdId,
                null, null, null, null, ProviderServiceRequestID.ToString(), null, responseString, null, null, null, null, 0).ToString());
                    //if (netwrok_id == "4")
                    //    if (model.Code == "200" && o["providerTransactionID"] != null)
                    //        model.ProviderTransactionId = o["providerTransactionID"].ToString();
                }
            }
            catch (WebException ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }

            model.msg = msg;
            model.Response = msg;
            return model;
        }
        private TopUpResponse InquiryForTopup(string mobile, int serviceId, string amount, string externalId)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            TopUpResponse response = null;

            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = double.Parse(amount);        //inquiry
                topupRequest.serviceId = serviceId;// newServiceID;
                topupRequest.externalId = externalId;
                topupRequest.parameterInput = mobile;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\IsInquiryRequired.txt";
                    sb.Append(Environment.NewLine + json);
                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\IsInquiryRequired.txt";
                    sb.Append(Environment.NewLine + responseString);
                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                    //Logging Client Request
                    Logging L = new Logging();
                    L = new Logging(responseString, int.Parse(mobile), 6);
                    L.Exeucte();
                    return response;
                }
            }


            catch (System.Exception ex)
            {

                return null;
            }
            return response;
        }
        public bool IsInquiryRequired(int serviceId)
        {
            //var apiURL = @"http://localhost:8100/api/TransactionPaymentRequest/CheckIsInquiryRequired?serviceID=" + serviceId;


            //RestSharp.IRestClient client = new RestSharp.RestClient(apiURL);
            //RestSharp.IRestRequest request = new RestSharp.RestRequest("get", RestSharp.Method.GET);
            //request.AddParameter("serviceID", serviceId);

            //RestSharp.IRestResponse<bool> response = client.Execute<bool>(request);

            //return response.Data.ToString();
            string[] services = { "509163", "509171", "509180", "509189", "509191", "509194", "509197" };
            return services.Contains(serviceId.ToString());
        }
        private TopUpModel send_invoice(string request_id, string brn, string PhoneNumber, string InvoiceTotal, string serviceCharge, string ServiceVersion, int serviceID)
        {
            string baseAddress;
            TopUpModel model = new TopUpModel();

            int serviceId = serviceID;//306488
            //string phone = PhoneNumber.ToString();

            string amount = InvoiceTotal;
            string responseString = "";
            string responseSerivce = "";
            string msg = "";


            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionPaymentRequest"; //PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;
                //var newServiceID = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[GetVoucherBeeServiceID]", DenominationId));

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = request_id.ToString();
                directTopupPayment.inquiry_transaction_id = brn;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = PhoneNumber;
                directTopupPayment.serviceId = serviceId;
                directTopupPayment.ServiceVersion = int.Parse(ServiceVersion);
                directTopupPayment.chargeAmount = decimal.Parse(serviceCharge);
                var request = string.Empty;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(directTopupPayment).ToString();
                    streamWriter.Write(json);
                    request = json;
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\IsInquiryRequired.txt";
                    sb.Append(Environment.NewLine + request);
                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseSerivce = streamReader.ReadToEnd();

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\IsInquiryRequired.txt";
                    sb.Append(Environment.NewLine + responseSerivce);
                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status_text?.ToLower() == "success"))
                    {
                        responseString = streamReader.ReadToEnd();
                        JObject o = JObject.Parse(responseString);
                        TopUpResponse topUpResponse = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                        msg = statusCode.ToString() + " " + responseString;
                        model.Code = (topUpResponse.success == true && (topUpResponse.StatusText == "ناجح" || topUpResponse?.StatusText?.ToLower() == "success")) ? "200" : "-3";// o["statusCode"].ToString();
                        model.Message = responseString;
                        model.ServiceCharge = topUpResponse.chargeAmount;
                        model.status_text = topUpResponse.StatusText;
                        model.Success = topUpResponse.success;
                        model.ProviderTransactionId = topUpResponse != null && topUpResponse.transaction_id != null ? topUpResponse.transaction_id.ToString() : string.Empty;
                    }
                    else
                    {
                        model.Code = "-100";
                        model.Message = response.data?.status_text;
                    }
                }

            }
            catch (WebException ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }

            model.msg = msg;
            model.Response = msg;
            return model;
        }
        private TopUpModel Bee(string request_id, string mobile, string amount, int DenominationId, string providerID, string serviceID, string network_id)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            string msg = "";
            int insertdId = 0;

            responseString = "";
            try
            {
                baseAddress = "http://localhost:8100/api/Masary/TransactionRequest";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;
                //int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID", serviceID).ToString());
                var provider = network_id == "4" ? "المصرية WE" : null;
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID", serviceID, provider).ToString());

                if (IsInquiryRequired(newServiceID))
                {
                    var xx = IsInquiryRequired(newServiceID).ToString();
                    var inquireResponse = InquiryForTopup(mobile, newServiceID, amount, "0");
                    return send_invoice(request_id, inquireResponse.inquiry_transaction_id, mobile, inquireResponse.amount.ToString(), inquireResponse.chargeAmount.ToString(), inquireResponse.ServiceVersion.ToString(), newServiceID);
                }
                else
                {
                    string[] a = amount.Split(new char[] { '.' });
                    var modifyAmout = a.Length > 1 && a[1].StartsWith("0") ? Math.Round(double.Parse(amount), 1) : Math.Round(double.Parse(amount), 2);

                    TopupRequest topupRequest = new TopupRequest();
                    topupRequest.lang = "ar";
                    topupRequest.amount = modifyAmout;
                    topupRequest.serviceId = newServiceID;
                    topupRequest.externalId = request_id.ToString();
                    topupRequest.parameterInput = mobile;

                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {
                        string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                        streamWriter.Write(json);

                        insertdId = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", null,
                        ((int)RequestType.Topup), "ElectronicCharge2", newServiceID.ToString(), null, null, json, null, decimal.Parse(amount), null, request_id, null, 1).ToString());
                    }

                    HttpStatusCode statusCode;
                    var httpResponse = (HttpWebResponse)http.GetResponse();
                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        responseString = streamReader.ReadToEnd();//"{\"success\":true,\"transaction_id\":\"315523252918\",\"ServiceVersion\":184,\"chargeAmount\":0,\"amount\":0,\"parameterInput\":\"01558305025\",\"StatusText\":\"ناجح\",\"InfoText\":null,\"inquiry_transaction_id\":null}";// 
                        JObject o = JObject.Parse(responseString);
                        TopUpResponse response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                        msg = statusCode.ToString() + " " + responseString;
                        model.Code = (response.success == true && (response.StatusText == "ناجح" || response.StatusText == "جديد" || response?.StatusText?.ToLower() == "success" || response?.StatusText == "IN_PROGRESS" || response?.StatusText == "NEW" || response?.StatusText?.ToLower() == "success")) ? "200" : "-3";// o["statusCode"].ToString();
                        model.Message = model.Code == "200" ? "عملية ناجحة" : "عملية فاشلة";
                        model.ServiceCharge = response.chargeAmount;
                        model.status_text = response.StatusText;
                        model.Success = response.success;
                        model.ProviderTransactionId = response != null && response.transaction_id != null ? response.transaction_id.ToString() : string.Empty;


                        var isupdated = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", insertdId,
                    null, null, null, null, ProviderServiceRequestID.ToString(), null, responseString, null, null, null, null, 0).ToString());
                        //if (netwrok_id == "4")
                        //    if (model.Code == "200" && o["providerTransactionID"] != null)
                        //        model.ProviderTransactionId = o["providerTransactionID"].ToString();
                    }
                }
            }
            catch (WebException ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }

            model.msg = msg;
            model.Response = msg;
            return model;
        }
        private TopUpModel E_charge_Bee(string request_id, string mobile, string amount, int DenominationId, string providerID, string serviceID, int networkId, decimal originalAmount)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            string msg = "";
            int insertdId = 0;

            responseString = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                baseAddress = string.Format("http://localhost:8100/api/Momken/ElectronicCharger?MobileNo={0}&Amount={1}&NetworkId={2}&serviceID={3}&requestId={4}&originalAmount={5}", mobile, amount, networkId, serviceID, request_id, originalAmount);
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "GET";
                http.Timeout = 120000;

                //insertdId = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", null,
                //((int)RequestType.Topup), "ElectronicCharge2", 0, null, null, baseAddress, null, decimal.Parse(amount), null, request_id, null, 1).ToString());

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    TOPUPElectronicChargerOutputDTO dataModel = JsonConvert.DeserializeObject<TOPUPElectronicChargerOutputDTO>(responseString);
                    if (dataModel != null)
                    {
                        MomkenOrangeTopupResponseDTO momkenOrangeTopupResponseDTO = new MomkenOrangeTopupResponseDTO
                        {
                            code = int.Parse(dataModel.Code),
                            message = dataModel.Message,
                            providerID = networkId,
                            providerTransactionID = dataModel.TransactionId
                        };
                        string responseMomkenString = JsonConvert.SerializeObject(momkenOrangeTopupResponseDTO);
                        JObject o = JObject.Parse(responseMomkenString);
                        msg = o["code"].ToString() + " " + o["message"].ToString();
                        model.Code = o["code"].ToString();
                        model.Message = o["message"].ToString();

                        //var isupdated = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", insertdId,
                        //null, null, null, null, ProviderServiceRequestID.ToString(), null, responseString, null, null, null, null, 0).ToString());
                        //if (netwrok_id == "4")
                        if (model.Code == "200" && o["providerTransactionID"] != null)
                            model.ProviderTransactionId = o["providerTransactionID"].ToString();
                    }
                }
            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }

            model.msg = msg;
            model.Response = msg;
            return model;
        }
        private TopUpModel E_charge_Orange(string request_id, string mobile, string amount, string providerID, string serviceID, int networkId, decimal originalAmount)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            string msg = "";
            int insertdId = 0;
            responseString = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                baseAddress = string.Format("http://localhost:8100/api/Orange/ElectronicCharger?MobileNo={0}&Amount={1}&NetworkId={2}&serviceID={3}&requestId={4}&originalAmount={5}", mobile, amount, networkId, serviceID, request_id, originalAmount);
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                http.ContentType = "application/json";
                http.Method = "GET";
                http.Timeout = 120000;
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                string[] responseArray = { "200", "201", "202", "203", "204", "205", "207", "208", "209", "210", "211", "213", "214", "216", "222", "600", "601", "603", "3071" };
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    XmlDocument xmltest = new XmlDocument();
                    xmltest.LoadXml(responseString);
                    string TXNSTATUS = xmltest.GetElementsByTagName("TXNSTATUS")[0].InnerXml;
                    string mESSAGE = xmltest.GetElementsByTagName("MESSAGE")[0].InnerXml;
                    string EXTREFNUM = xmltest.GetElementsByTagName("EXTREFNUM")[0].InnerXml;
                    string TXNID = xmltest.GetElementsByTagName("TXNID")[0].InnerXml;
                    MomkenOrangeTopupResponseDTO momkenOrangeTopupResponseDTO = new MomkenOrangeTopupResponseDTO
                    {
                        code = responseArray.Contains(TXNSTATUS) ? 200 : int.Parse(TXNSTATUS),
                        message = responseArray.Contains(TXNSTATUS) ? "عملية ناجحة" : mESSAGE,
                        providerID = 1,
                        providerTransactionID = TXNID
                    };
                    string responseOrangeString = JsonConvert.SerializeObject(momkenOrangeTopupResponseDTO);
                    JObject o = JObject.Parse(responseOrangeString);
                    msg = o["code"].ToString() + " " + o["message"].ToString();
                    model.Code = o["code"].ToString();
                    model.Message = o["message"].ToString();
                    if (model.Code == "200" && o["providerTransactionID"] != null)
                        model.ProviderTransactionId = o["providerTransactionID"].ToString();
                }

            }
            catch (System.Exception ex)
            {
                msg = ex.Message;
                model.Code = "-1";
            }
            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }

            model.msg = msg;
            model.Response = msg;
            return model;
        }
        private TopUpModel E_charge_Fawry(string request_id, string mobile, string amount, string serial, string billTypeCode)// decimal totalAmount, string ExtraBillInfo, out string providerResponse, string extrabillingacctkey, string paymentRequestId) // api
        {

            string providerResponse = "";
            string amountwithtax = string.Format("{0:0.##}", (decimal.Parse(amount) * 1.4286m));
            Guid newGuid = Guid.NewGuid();
            string guidString = newGuid.ToString();
            string paymentId = request_id + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");
            TopUpModel paymentRes = new TopUpModel();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8100/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = guidString,
                    billTypeCode = billTypeCode,
                    posSerial = serial,
                    amount = amountwithtax,
                    billingAcct = mobile,
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);

                    StringBuilder sb = new StringBuilder();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    //string response = "{\n  \"Response\": {\n    \"SignonRs\": {\n      \"ServerDt\": \"2023-09-05T18:49:56.236\",\n      \"Language\": \"ar-eg\",\n      \"SignonProfile\": {\n        \"Sender\": \"MAGICPAY\",\n        \"Receiver\": \"MAGICPAY_INT\",\n        \"MsgCode\": \"PmtAddRs\",\n        \"Version\": \"MAGICPAY\"\n      }\n    },\n    \"PaySvcRs\": {\n      \"RqUID\": \"9b2a2ccc-b121-4e25-8242-7886c6c9b36f\",\n      \"AsyncRqUID\": \"9edb8e1b-74af-4595-9f19-d674bf4983f1\",\n      \"MsgRqHdr\": {\n        \"NetworkTrnInfo\": {\n          \"OriginatorCode\": \"MAGICPAY\",\n          \"TerminalId\": \"14055434\"\n        },\n        \"ClientTerminalSeqId\": \"24160050154556-09052023\",\n        \"CustomProperties\": {\n          \"CustomProperty\": [\n            {\n              \"Key\": \"CustRefNum\",\n              \"Value\": \"100004593495\"\n            },\n            {\n              \"Key\": \"TrxDate\",\n              \"Value\": \"Tue Sep 05 18:49:54.882 EEST 2023\"\n            }\n          ]\n        }\n      },\n      \"Status\": {\n        \"StatusCode\": 200,\n        \"Severity\": \"Info\",\n        \"StatusDesc\": \"Success.\"\n      },\n      \"PmtAddRs\": {\n        \"PmtInfoVal\": [\n          {\n            \"status\": {\n              \"StatusCode\": 200,\n              \"Severity\": \"Info\",\n              \"StatusDesc\": \"Success.\"\n            },\n            \"PmtTransId\": [\n              {\n                \"PmtId\": \"8034de15-b3fa-4993-8b79-65c2d14a69ca\",\n                \"PmtIdType\": \"FPTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:56.196\"\n              },\n              {\n                \"PmtId\": \"5ade73ee-eff6-412d-a404-267c3b42b69b\",\n                \"PmtIdType\": \"BNKPTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:54.882\"\n              },\n              {\n                \"PmtId\": \"8967759741\",\n                \"PmtIdType\": \"BNKDTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:55.166\"\n              },\n              {\n                \"PmtId\": \"100004593495\",\n                \"PmtIdType\": \"FCRN\",\n                \"CreatedDt\": \"2023-09-05T18:49:54.882\"\n              }\n            ],\n            \"PmtInfo\": {\n              \"CorrelationUID\": \"5ade73ee-eff6-412d-a404-267c3b42b69b\",\n              \"BillingAcct\": \"5167584\",\n              \"BillRefNumber\": \"89f1ff49-01d0-4b01-807a-ec1a9d11ec52\",\n              \"BillTypeCode\": 768,\n              \"BankId\": \"MAGICPAY\",\n              \"DeliveryMethod\": \"INT\",\n              \"CurAmt\": {\n                \"Amt\": 233.00,\n                \"CurCode\": \"EGP\"\n              },\n              \"FeesAmt\": {\n                \"Amt\": 9.50,\n                \"CurCode\": \"EGP\"\n              },\n              \"DepAccIdFrom\": {\n                \"AcctId\": \"14055434\",\n                \"AcctType\": \"Default\",\n                \"AcctCur\": \"EGP\",\n                \"Balance\": {\n                  \"Balance\": 50756.61,\n                  \"CurCode\": \"EGP\"\n                }\n              },\n              \"PmtMethod\": \"Cash\",\n              \"PrcDt\": \"2016-07-24\",\n              \"MerchantName\": \"MAGICPAY\"\n            }\n          }\n        ]\n      }\n    }\n  }\n}";// streamReader.ReadToEnd();
                    providerResponse = response;
                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {

                        paymentRes = new TopUpModel()
                        {
                            Code = "200",
                            Message = "عمليه ناجحه",
                            ProviderTransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString() paymentId,
                            msg = "شحن على الهواء"
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return paymentRes;
        }

        private TopUpModel Khadamaty_Charge(string RequestID, string PhoneNumber, string TotalAmount)
        {
            TopUpModel topUpModel = new TopUpModel();
            //NewRequestId.ToString()
            string responseString = "";
            KhadamatyPaymentRequest _PaymentRequest = new KhadamatyPaymentRequest();
            _PaymentRequest.ServiceId = 225;
            List<Fields> inqFields = new List<Fields>();
            Fields Code = new Fields();
            Code.SFId = 971;
            Code.Value = PhoneNumber;
            inqFields.Add(Code);
            _PaymentRequest.Fields = inqFields;
            _PaymentRequest.Amount = decimal.Parse(TotalAmount);
            _PaymentRequest.Fees = "0";
            _PaymentRequest.SenderTrans = RequestID;
            string baseAddress = @"http://localhost:8100/api/Khadamaty/Payment";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 180000;
            try
            {
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(_PaymentRequest).ToString();

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var res = streamReader.ReadToEnd();

                    responseString = new JavaScriptSerializer().Serialize(res).ToString();
                    PaymentResponseMessage dataModel = JsonConvert.DeserializeObject<PaymentResponseMessage>(res);
                    topUpModel.Code = (dataModel.StatusCode == 1) ? "200" : "-1";
                    topUpModel.ProviderTransactionId = (!string.IsNullOrEmpty(dataModel.KHDTransId.ToString())) ? dataModel.KHDTransId.ToString() : "";
                    topUpModel.Message = (!string.IsNullOrEmpty(dataModel.StatusDescription)) ? dataModel.StatusDescription : "";
                    topUpModel.msg = topUpModel.Code + " " + topUpModel.Message;
                }
            }
            catch (Exception ex)
            {
                topUpModel.msg = ex.Message;
                topUpModel.Code = "-1";
            }
            return topUpModel;
        }
        private bool Validatenumber(string provider_company, string mobile_number)
        {
            bool Valid = false;

            int count = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "SelectCountForbiddenNumbers", mobile_number).ToString());

            if (count == 0)
            {
                if (mobile_number.Length == 11)
                {
                    Valid = true;
                }
            }

            return Valid;
        }

        private string get_network_name(string message, int type)
        {
            string msg = "";

            if (message == "1" && type == 0)
            {
                msg = "موبينيل";
            }
            else if (message == "1" && type == 1)
            {
                msg = "اورنج";
            }
            else if (message == "2")
            {
                msg = "فودافون";
            }
            else if (message == "3")
            {
                msg = "إتصالات";
            }
            else if (message == "4")
            {
                msg = "المصرية WE";
            }

            return msg;
        }

        private bool ValidateSales(int centerId)
        {
            bool Valid = true;

            int count = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "ValidateSales", centerId).ToString());

            if (count == 0)
            {
                Valid = false;
            }

            return Valid;
        }

        [HttpGet]
        [Tokenization]
        public Echarge ElectronicCharger2(/*String UserName, string Password, string CenterID, */string mobile_no, string value, string network_id, string isRenew = "0", int cent_id = 0, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            if (network_id == "2" && isRenew == "1")
            {
                value = string.Concat(value, ".01");
            }
            decimal OriginalAmount = 0, amt = 0, cBalance = 0;
            double value_amount = double.Parse(value);
            l.LoggerFile = "taskTopUpLogger";
            TopUpModel Modeltopup = new TopUpModel();
            string amount_bee = value, network_name = network_id, response = "", query_result_log = "0", TransactionId = "";
            decimal Fees = 0;

            int service_id_beee = 0, code_reg = 0, valid_charge = 0, valid_service_bee = 0, valid_service_masary = 0, valid_service_khadamaty = 0, NewRequestId = 0, RequestStatus = 1;

            error = 0;
            bool flag = true;

            if (mobile_no == null || value == null || mobile_no.Length == 0 || value.Length == 0)
            {
                throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.BadRequest));
            }
            int ServiceId = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetTopUpServId", "TopUp", get_network_name(network_id, 0)).ToString());
            service_id_beee = return_Service_bee(network_id, value_amount.ToString());

            D = DB_Denomination.GetDenominationsDetailsCustom(ServiceId, decimal.Parse(value), service_id_beee.ToString());
            bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));
            //this is to remove 9,7 charge
            if (D != null && valid3 && D.ID != 156 && D.ID != 161 && D.ID != 39 && D.ID != 1003 && D.ID != 1011)
            {
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DPC = DB_DenominationProviderConfiguration.GetDenominationProviderConfigurationDetails(D.ID);

                try
                {
                    DataTable dt = DB_Denomination.GetDenominationsDetailsByServiceEntityIDMagic(GetData.GetNetworkName(int.Parse(network_id)), decimal.Parse(value));
                    //DB_Fee.GetFees(int.Parse(dt.Rows[0][0].ToString()), decimal.Parse(dt.Rows[0][1].ToString()), int.Parse(LoginedUser.AccountID), out Fees);
                    int[] megaArray = { 118, 119, 120, 121, 122, 132, 133, 134, 181, 182, 183, 208, 209, 210, 215 };
                    int[] unitsArray = { 123, 124, 125, 126, 127, 135, 136, 137, 178, 179, 180, 211, 212, 213, 216 };
                    int[] bee_demaghTanya = { 452, 453, 454, 455, 456, 457 };
                    int[] bee_megaX = { 469, 470, 471, 472, 473 };
                    int[] bee_video = { 474, 475, 476, 477, 478 };

                    string serviceID = dt.Rows[0][2].ToString();
                    if (network_id == "1")
                    {
                        if (unitsArray.Contains(int.Parse(serviceID)) || megaArray.Contains(int.Parse(serviceID)) || isRenew == "2")
                            Fees = 0;
                        else if (serviceID == "270" || serviceID == "271" || serviceID == "272")
                        {
                            Fees = 0.5M;
                        }
                        else
                            Fees = decimal.Parse(value) * .4286m;
                    }
                    else if (network_id == "3")
                    {
                        if (bee_demaghTanya.Contains(int.Parse(serviceID)))
                            Fees = 0;
                    }
                    else
                        Fees = GetServiceCharge(int.Parse(network_id), value);

                    if (Fees == 0 && isRenew != "2")
                        DB_Fee.GetFees(int.Parse(dt.Rows[0][0].ToString()), decimal.Parse(dt.Rows[0][1].ToString()), int.Parse(LoginedUser.AccountID), out Fees);

                    OriginalAmount = decimal.Parse(dt.Rows[0][1].ToString());
                    amt = decimal.Parse(dt.Rows[0][1].ToString()) + decimal.Parse(Fees.ToString());
                    amt = decimal.Parse(Math.Round(amt, 3).ToString());
                    //string message = "انتبه ... احتمال وجود خطأ في اختيار الشبكة او في قيمة الشحن او لايمكن استخدام خدمة الشحن لنفس الرقم خلال 5 دقائق ";

                    int DepositeId, query_result = 0;

                    cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                    int ServId = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetTopUpServId", "TopUp", get_network_name(network_id, 0)).ToString());

                    bool valid2 = Validatenumber(network_id, mobile_no);

                    if (valid2)
                    {
                        if (D.ID != 0)
                        {
                            try
                            {
                                if (OriginalAmount <= 0)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    echarge_log.Invoice_num = "-1";
                                    flag = false;

                                }
                                else if (amt > cBalance)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                    echarge_log.Invoice_num = "-1";

                                    echarge_log.AddedTime = DateTime.Now.ToString();
                                    flag = false;

                                }
                                else if (ServId == 0)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                    echarge_log.Mobile = mobile_no;
                                    echarge_log.Invoice_num = "0";
                                    flag = false;
                                }
                                else if (OriginalAmount < decimal.Parse(D.MinValue.ToString()) || OriginalAmount > decimal.Parse(D.MaxValue.ToString()))
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    echarge_log.Mobile = mobile_no;
                                    echarge_log.Invoice_num = "0";
                                    flag = false;

                                }
                                else if (!Validates.CheckTopUpLimit(get_network_name(network_id, 0), int.Parse(LoginedUser.AccountID)))
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ExceededLimit, 0, Language);
                                    echarge_log.Mobile = mobile_no;
                                    echarge_log.Invoice_num = "0";
                                    flag = false;

                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateCenterActive", LoginedUser.AccountID, 0);
                                    try
                                    {
                                        victorysms.getMessage(LoginedUser.AccountID.ToString(), "A", "01285875862");
                                    }
                                    catch
                                    { }
                                }

                                if (flag)
                                {
                                    valid_charge = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_charge", mobile_no.ToString()));

                                    if (valid_charge == 0 || network_id == "1")
                                    {
                                        NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(OriginalAmount.ToString()), mobile_no, LoginedUser.ChannelIdentifier);
                                        //Task.Run(() =>
                                        query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertElectronicChargeLog",
                                                                              get_network_name(network_id, 0), mobile_no.ToString(), OriginalAmount, amt, response, code_reg,
                                                                             UserId, ServId).ToString());
                                        query_result_log = query_result.ToString();
                                        error = 1;

                                        if (query_result > 0)
                                        {
                                            valid_service_bee = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_center", get_network_name(network_id, 0), 1, LoginedUser.AccountID));

                                            if (valid_service_bee == 1)
                                            {
                                                if (network_id == "1")
                                                    amount_bee = Math.Round(amt, 2).ToString();
                                                //New Update    
                                                else if (network_id == "2")
                                                {
                                                    if (value_amount == 5.1)
                                                        amount_bee = "3.51";
                                                    else if (value_amount == 5.2)
                                                        amount_bee = "3.52";
                                                    else if (value_amount == 10.1)
                                                        amount_bee = "7.01";
                                                    else if (value_amount == 10.2)
                                                        amount_bee = "7.02";
                                                    else if (value_amount == 7.03 || value_amount == 4.01 || value_amount == 25.01 || value_amount == 6.01 || value_amount == 6.1 ||
                                                             value_amount == 25.01 || value_amount == 35.01 || value_amount == 60.01 || value_amount == 80.01 || value_amount == 5.01 ||
                                                             value_amount == 100.01 || value_amount == 150.01 || value_amount == 200.01 || value_amount == 2.51 || value_amount == 7.04 ||
                                                             value_amount == 9.01 || value_amount == 13.51 || value_amount == 14.01 || value_amount == 15.01 || value_amount == 30.01 || value_amount == 45.01 || value_amount == 70.01)
                                                        amount_bee = value_amount.ToString();
                                                    else
                                                        amount_bee = OriginalAmount.ToString();
                                                }

                                                else if (network_id == "3")
                                                {
                                                    if (service_id_beee == 6)
                                                    {
                                                        amount_bee = OriginalAmount.ToString();

                                                    }
                                                    else if (service_id_beee == 139) { amount_bee = D.Value.ToString(); }
                                                    else if (service_id_beee == 140) { amount_bee = "9.27"; }
                                                    else if (service_id_beee == 141) { amount_bee = "18.55"; }
                                                    else if (service_id_beee == 142) { amount_bee = "27.82"; }
                                                    else if (service_id_beee == 143) { amount_bee = "35"; }
                                                    else if (service_id_beee == 144) { amount_bee = "13.25"; }
                                                    else if (service_id_beee == 145) { amount_bee = "26.5"; }
                                                    else if (service_id_beee == 146) { amount_bee = "39.75"; }
                                                    else if (service_id_beee == 147) { amount_bee = "50"; }
                                                    else if (service_id_beee == 148) { amount_bee = "17.22"; }
                                                    else if (service_id_beee == 149) { amount_bee = "34.45"; }
                                                    else if (service_id_beee == 150) { amount_bee = "51.67"; }
                                                    else if (service_id_beee == 151) { amount_bee = "65"; }
                                                    else if (service_id_beee == 152) { amount_bee = "26.5"; }
                                                    else if (service_id_beee == 153) { amount_bee = "53"; }
                                                    else if (service_id_beee == 154) { amount_bee = "79.5"; }
                                                    else if (service_id_beee == 155) { amount_bee = "100"; }
                                                    else if (service_id_beee == 156) { amount_bee = "39.75"; }
                                                    else if (service_id_beee == 157) { amount_bee = "79.5"; }
                                                    else if (service_id_beee == 158) { amount_bee = "119.25"; }
                                                    else if (service_id_beee == 159) { amount_bee = "150"; }
                                                    else if (service_id_beee == 160) { amount_bee = "53"; }
                                                    else if (service_id_beee == 161) { amount_bee = "106"; }
                                                    else if (service_id_beee == 162) { amount_bee = "159"; }
                                                    else if (service_id_beee == 163) { amount_bee = "200"; }
                                                    else
                                                    {
                                                        string[] Number = value_amount.ToString().Split('.');
                                                        amount_bee = Math.Floor(Convert.ToDecimal(value_amount)).ToString();
                                                        amount_bee = Number[0];
                                                    }
                                                }
                                                else
                                                    amount_bee = OriginalAmount.ToString();

                                                if (network_id == "2" && isRenew == "1")
                                                {
                                                    //this was used until 17-7
                                                    var provider = network_id == "4" ? "المصرية WE" : null;
                                                    int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID", serviceID, provider).ToString());

                                                    if (newServiceID != 613599)//for vodafone flex topup
                                                        Modeltopup = BeeRequest(NewRequestId.ToString(), mobile_no.ToString(), value_amount.ToString(), D.ID, DPC.Value, service_id_beee.ToString(), network_id);
                                                    else
                                                    {
                                                        var paymentResponse = Payment_Momkn(mobile_no, "781");
                                                        var responseString = new JavaScriptSerializer().Serialize(paymentResponse);
                                                        //get amount value from provider response
                                                        amt = decimal.Parse(paymentResponse.Total_Amount);
                                                        Modeltopup = new TopUpModel()
                                                        {
                                                            Code = paymentResponse.Code,
                                                            Message = paymentResponse.Message,
                                                            ProviderTransactionId = paymentResponse.TransactionId,
                                                            TransactionId = paymentResponse.TransactionId,
                                                            Success = paymentResponse.Code == "200",
                                                            ServiceCharge = decimal.Parse(paymentResponse.AddedMoney),
                                                            Response = responseString,
                                                            msg = responseString,
                                                            status_text = "ناجح"
                                                        };
                                                    }
                                                }
                                                else
                                                {
                                                    if (isRenew == "1")
                                                        Modeltopup = RenewOrangeQuote(NewRequestId.ToString(), mobile_no.ToString(), OriginalAmount.ToString());
                                                    else if (isRenew == "2")
                                                        Modeltopup = RenewOrangeGOQuoteFawry(NewRequestId.ToString(), mobile_no.ToString(), OriginalAmount.ToString(), LoginedUser.ChannelIdentifier);
                                                    else
                                                    {
                                                        int[] demaghTanya = { 1310, 1311, 1312, 1313, 1314, 1315 };
                                                        int[] megaX = { 1325, 1326, 1327, 1328, 1329 };
                                                        int[] video = { 1330, 1331, 1332, 1333, 1334 };
                                                        if (false)
                                                        {
                                                            Modeltopup = Bee(NewRequestId.ToString(), mobile_no.ToString(), amount_bee.ToString(), D.ID, DPC.Value, service_id_beee.ToString(), network_id);
                                                        }
                                                        else if (demaghTanya.Contains(D.ID) || megaX.Contains(D.ID) || video.Contains(D.ID))//D.ID==181 && network_id=="3"etisalat    //D.ID == 144 && network_id == "2" Vodafone
                                                        {
                                                            Modeltopup = Bee(NewRequestId.ToString(), mobile_no.ToString(), OriginalAmount.ToString(), D.ID, DPC.Value, service_id_beee.ToString(), network_id);
                                                        }
                                                        else
                                                        {
                                                            if (network_id == "1")//Orange
                                                                Modeltopup = E_charge_Orange(NewRequestId.ToString(), mobile_no.ToString(), value_amount.ToString(), DPC.Value, service_id_beee.ToString(), int.Parse(network_id), OriginalAmount);
                                                            else if (network_id == "4")//We
                                                                Modeltopup = Khadamaty_Charge(NewRequestId.ToString(), mobile_no.ToString(), value_amount.ToString());
                                                            //else if (network_id == "2" && D.ID == 144) //fawry
                                                            //    Modeltopup = E_charge_Fawry(NewRequestId.ToString(), mobile_no.ToString(), OriginalAmount.ToString(), LoginedUser.ChannelIdentifier, D.NameAr);
                                                            else // ٍVodafone & Etisalat
                                                                Modeltopup = E_charge_Bee(NewRequestId.ToString(), mobile_no.ToString(), value_amount.ToString(), D.ID, DPC.Value, service_id_beee.ToString(), int.Parse(network_id), OriginalAmount);
                                                        }
                                                    }
                                                }
                                                response = Modeltopup.msg;

                                                string resp = "";
                                                resp = response;
                                                error = 2;

                                                if (Modeltopup.Code == "200" || Modeltopup.Code == "-300" || string.IsNullOrEmpty(response) || response.Contains("underlying connection was closed"))
                                                {
                                                    code_reg = 1;
                                                    response = response + " " + "برقم  حركة " + query_result.ToString();

                                                    echarge_log.Code = "200";

                                                    echarge_log.Mobile = mobile_no;
                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                    //if (amount_bee == amt.ToString())
                                                    echarge_log.Value = Fees.ToString();
                                                    if (isRenew == "1")
                                                    {
                                                        amt = OriginalAmount;
                                                    }
                                                    if (network_id == "2" && isRenew == "1")
                                                    {
                                                        amt = amt + (amt * 0.429m);
                                                    }
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertElectronicChargeMagic",
                                                    get_network_name(network_id, 0), mobile_no.ToString(), OriginalAmount, amt, response, code_reg, UserId, query_result, ServId, Modeltopup.ProviderTransactionId).ToString());
                                                    error = 3;
                                                    echarge_log.Invoice_num = DepositeId.ToString();
                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Math.Round(amt, 3).ToString()), Convert.ToDecimal(OriginalAmount.ToString()), Fees, 0, D.ID.ToString(), Convert.ToInt32(echarge_log.Invoice_num), "", false, NewRequestId).ToString();


                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, amt);
                                                    commission.Exeucte();
                                                    try
                                                    {
                                                        DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_bee_aw_Income_new",
                                                                                       DepositeId, OriginalAmount, ServId, LoginedUser.AccountID, UserId, amt, mobile_no);
                                                        error = 4;
                                                    }
                                                    catch
                                                    {
                                                        error = 5;
                                                    }

                                                    if (Modeltopup.Code == "-300")
                                                    {
                                                        RequestStatus = 4;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    }
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                                                    //bee_status = 1;

                                                    error = 6;
                                                    echarge_log.Invoice_num = DepositeId.ToString();
                                                    echarge_log.Service_name = "شحن" + " " + get_network_name(network_id, 1);
                                                    echarge_log.AddedTime = DateTime.Now.ToString();
                                                    echarge_log.totalWithAddedMoney = Math.Round(amt, 3).ToString();

                                                    //For We
                                                    if (network_id == "4")
                                                    {
                                                        echarge_log.ProviderTransactionId = D.ID + "-" + NewRequestId;
                                                    }
                                                    else
                                                    {
                                                        echarge_log.ProviderTransactionId = "";
                                                    }
                                                }

                                                else
                                                {
                                                    //New Update
                                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(Modeltopup.Code), DS.ServiceProviderID, Language);
                                                    DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", Modeltopup.Message);
                                                    echarge_log.Invoice_num = "-1";
                                                    echarge_log.Mobile = mobile_no;
                                                    echarge_log.Value = Fees.ToString();
                                                    echarge_log.Service_name = "شحن" + " " + get_network_name(network_id, 1);
                                                    echarge_log.BalanceNow = cBalance.ToString();
                                                    echarge_log.AddedTime = DateTime.Now.ToString();
                                                    //bee_status = 0;
                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update electronic_charge_log set charge_status='" + response + "',Provider_Response='" + Modeltopup.Response + "' where Id='" + query_result + "'");
                                                }
                                            }

                                            else
                                            {
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                string active_message = "خدمة ممكن  " + " : " + get_network_name(network_id, 1) + " " + "غير مفعلة والموفر للخدمة شركة " + get_network_name(network_id, 1);
                                                if (network_id != "4")
                                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_electronic_charge_log", active_message, query_result);
                                            }

                                            //end sending bee and if not charged send to masary

                                            //to send WE topup to khadamaty
                                            valid_service_khadamaty = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_center", get_network_name(network_id, 0), 3, LoginedUser.AccountID));

                                            if (valid_service_bee == 0 && valid_service_khadamaty == 1)
                                            {
                                                Modeltopup = WeToUp(NewRequestId.ToString(), mobile_no, amount_bee, service_id_beee.ToString(), D.ID, DPC.Value, UserId);

                                                response = Modeltopup.msg;

                                                string resp = "";
                                                resp = response;
                                                if (Modeltopup.Code == "200" || Modeltopup.Code == "-300" || string.IsNullOrEmpty(response) || response.Contains("underlying connection was closed"))
                                                {
                                                    code_reg = 1;
                                                    response = response + " " + "برقم  حركة " + query_result.ToString();

                                                    echarge_log.Code = "200";

                                                    echarge_log.Mobile = mobile_no;
                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                    //if (amount_bee == amt.ToString())
                                                    echarge_log.Value = Fees.ToString();

                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertElectronicCharge",
                                                    get_network_name(network_id, 0), mobile_no.ToString(), OriginalAmount, amt, response, code_reg, UserId, query_result, ServId).ToString());
                                                    error = 3;
                                                    echarge_log.Invoice_num = DepositeId.ToString();
                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Math.Round(amt, 3).ToString()), Convert.ToDecimal(OriginalAmount.ToString()), Fees, 0, D.ID.ToString(), Convert.ToInt32(echarge_log.Invoice_num), "", false, NewRequestId).ToString();
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, amt);
                                                    commission.Exeucte();
                                                    try
                                                    {
                                                        DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_bee_aw_Income_new",
                                                                                       DepositeId, OriginalAmount, ServId, LoginedUser.AccountID, UserId, amt, mobile_no);
                                                        error = 4;
                                                    }
                                                    catch
                                                    {
                                                        error = 5;
                                                    }

                                                    if (Modeltopup.Code == "-300")
                                                    {
                                                        RequestStatus = 4;

                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    }
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                    //bee_status = 1;

                                                    error = 6;
                                                    echarge_log.Invoice_num = DepositeId.ToString();

                                                    echarge_log.Service_name = "شحن" + " " + get_network_name(network_id, 1);

                                                    echarge_log.AddedTime = DateTime.Now.ToString();


                                                    echarge_log.totalWithAddedMoney = Math.Round(amt, 3).ToString();
                                                    //For We
                                                    if (network_id == "4")
                                                    {
                                                        echarge_log.ProviderTransactionId = D.ID + "-" + NewRequestId;
                                                    }
                                                    else
                                                    {
                                                        echarge_log.ProviderTransactionId = "";
                                                    }
                                                }
                                                else
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(Modeltopup.Code), DS.ServiceProviderID, Language);
                                                    code_reg = 0;

                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    //DtMsg = DB_MessageMapping.GetMessage(int.Parse(Modeltopup.Code), DS.ServiceProviderID, Language);
                                                    //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", Modeltopup.Message);
                                                    echarge_log.Invoice_num = "-1";
                                                    echarge_log.Mobile = mobile_no;

                                                    echarge_log.Service_name = "شحن" + " " + get_network_name(network_id, 1);
                                                    echarge_log.Value = OriginalAmount.ToString();
                                                    echarge_log.BalanceNow = cBalance.ToString();
                                                    echarge_log.AddedTime = DateTime.Now.ToString();
                                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_electronic_charge_log", Modeltopup.Message, query_result);

                                                }
                                            }

                                            if (valid_service_masary == 0 && valid_service_bee == 0 && valid_service_khadamaty == 0)
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                                                echarge_log.Invoice_num = "-1";
                                                echarge_log.Mobile = mobile_no;
                                                echarge_log.Value = OriginalAmount.ToString();
                                                echarge_log.Service_name = "شحن" + " " + get_network_name(network_id, 1);
                                                echarge_log.BalanceNow = cBalance.ToString();
                                                echarge_log.AddedTime = DateTime.Now.ToString();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                        echarge_log.Invoice_num = "-1";
                                        echarge_log.BalanceNow = cBalance.ToString();
                                        echarge_log.AddedTime = DateTime.Now.ToString();
                                    }
                                }
                            }
                            catch (SqlException sqlex)
                            {
                                if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                                echarge_log.AddedTime = DateTime.Now.ToString();
                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                            echarge_log.AddedTime = DateTime.Now.ToString();
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, Language);
                        echarge_log.Invoice_num = "-1";
                        echarge_log.BalanceNow = cBalance.ToString();
                        echarge_log.AddedTime = DateTime.Now.ToString();
                    }
                }
                catch (System.Exception ex)
                {
                    echarge_log.Message = ex.Message;

                    if (echarge_log.Code == "200")
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                        echarge_log.Invoice_num = query_result_log.ToString();
                        RequestStatus = 4;
                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Math.Round(amt, 3).ToString()), Convert.ToDecimal(OriginalAmount.ToString()), Fees, 0, D.ID.ToString(), Convert.ToInt32(echarge_log.Invoice_num), "", false, NewRequestId).ToString();
                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                        echarge_log.Invoice_num = query_result_log.ToString();
                        RequestStatus = 3;

                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                    }
                    echarge_log.Mobile = mobile_no;
                    echarge_log.Value = value.ToString();
                    echarge_log.BalanceNow = cBalance.ToString();
                    echarge_log.AddedTime = DateTime.Now.ToString();
                    echarge_log.Service_name = "شحن" + " " + get_network_name(network_id, 1);
                    int DepositeId = 0;
                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_electronic_charge_log", response, query_result_log);

                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                  , LoginedUser.AccountID, UserId, mobile_no, value, network_name + " " + "Api", response, ex.Message.ToString() + " Error : " + error, query_result_log));
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
            }

            echarge_log.BalanceNow = (DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
            echarge_log.AddedTime = DateTime.Now.ToString();
            echarge_log.Value = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "return_topup_originalAmount", get_network_name(network_id, 0), value, UserId).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);

            if (RequestStatus == 3)
            {
                //refund api
                //Task.Run(() => 
                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
            }
            echarge_log.TransactionId = TransactionId;
            echarge_log.Message = !string.IsNullOrEmpty(Modeltopup.Message) ? Modeltopup.Message : DtMsg.Rows[0][1].ToString();
            echarge_log.Code = DtMsg.Rows[0][0].ToString();
            return echarge_log;
        }

        public TopUpModel WeToUp(string RequestId, string MobileNumber, string Amount, string service_id_beee, int DenomenationID, string providerID, int UserId)
        {

            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, MobileNumber, null, D.ID, UserId);

            //Insert CallBack
            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", RequestId, DenomenationID, MobileNumber);

            //Logging Provider Request
            L = new Logging(DenomenationID + "-" + RequestId + ":" + MobileNumber + ":" + Amount.ToString() + ":" + DenomenationID + ":" + providerID + ":" + service_id_beee + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
            L.Exeucte();


            TopUpModel Modeltopup = E_charge_Bee(DenomenationID + "-" + RequestId, MobileNumber, Amount.ToString(), DenomenationID, providerID, service_id_beee, 4, decimal.Parse(Amount));

            //Logging Provider Response
            L = new Logging(JsonConvert.SerializeObject(Modeltopup), ProviderServiceRequestID, 4);
            L.Exeucte();

            //Boolean isJson = Validates.CheckJSON(Modeltopup.Message);

            if (Modeltopup.Code == "200")
            {
                Thread.Sleep(7000);
                // search about the response of the call back and deserialize it
                DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", RequestId);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][1].ToString()))
                        {
                            if (ds.Tables[0].Rows[0][0].ToString() == "2")
                            {
                                Modeltopup.Code = "200";
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                            }
                            else if (ds.Tables[0].Rows[0][0].ToString() == "4")
                            {
                                Modeltopup.Code = "-300";
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                            }
                            else
                            {
                                Modeltopup.Code = ds.Tables[0].Rows[0][1].ToString();
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                            }
                        }
                        else
                        {
                            //Check Status
                            int Brn = ProviderServiceRequestID;
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, MobileNumber, Brn, D.ID, UserId);
                            string responseString = WE_CheckTransaction("ChkTrxn" + DenomenationID + "-" + RequestId, DenomenationID + "-" + RequestId, ProviderServiceRequestID);


                            if (Validates.CheckJSON(responseString))
                            {
                                JObject CheckTrxnO = JObject.Parse(responseString);
                                if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                {
                                    Modeltopup.ProviderTransactionId = CheckTrxnO["providerPaymentId"].ToString();
                                    Modeltopup.Code = "200";
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                                }
                                else
                                {
                                    Modeltopup.Code = "0";
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                                }

                            }
                            else if (responseString.Contains("timed out"))
                            {
                                Modeltopup.Code = "-300";
                            }
                            else if (responseString.Contains("720"))
                            {
                                Modeltopup.Code = "-300";
                            }
                            else
                            {
                                Modeltopup.Code = "0";
                            }
                        }

                    }
                    else
                    {
                        //Check Status
                        int Brn = ProviderServiceRequestID;
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, MobileNumber, Brn, D.ID, UserId);
                        string responseString = WE_CheckTransaction("ChkTrxn" + DenomenationID + "-" + RequestId, DenomenationID + "-" + RequestId, ProviderServiceRequestID);


                        if (Validates.CheckJSON(responseString))
                        {
                            JObject CheckTrxnO = JObject.Parse(responseString);
                            if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                            {
                                Modeltopup.ProviderTransactionId = CheckTrxnO["providerPaymentId"].ToString();
                                Modeltopup.Code = "200";
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                            }
                            else
                            {
                                Modeltopup.Code = "0";
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                            }
                        }
                        else if (responseString.Contains("timed out") || String.IsNullOrEmpty(Modeltopup.Response))
                        {
                            Modeltopup.Code = "-300";
                        }
                        else if (responseString.Contains("720"))
                        {
                            Modeltopup.Code = "-300";
                        }
                        else
                        {
                            Modeltopup.Code = "0";
                        }
                    }
                }
                else
                {
                    //Check Status
                    int Brn = ProviderServiceRequestID;
                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, MobileNumber, Brn, D.ID, UserId);
                    string responseString = WE_CheckTransaction("ChkTrxn" + DenomenationID + "-" + RequestId, DenomenationID + "-" + RequestId, ProviderServiceRequestID);


                    if (Validates.CheckJSON(responseString))
                    {
                        JObject CheckTrxnO = JObject.Parse(responseString);
                        if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                        {
                            Modeltopup.ProviderTransactionId = CheckTrxnO["providerPaymentId"].ToString();
                            Modeltopup.Code = "200";
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, UserId);
                        }
                        else
                        {
                            Modeltopup.Code = "0";
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
                        }

                    }
                    else if (responseString.Contains("timed out"))
                    {
                        Modeltopup.Code = "-300";
                    }
                    else if (responseString.Contains("720"))
                    {
                        Modeltopup.Code = "-300";
                    }
                    else
                    {
                        Modeltopup.Code = "0";
                    }
                }

                //}
                //else
                //{
                //    Modeltopup.Code = "-300";
                //}
            }
            else if (Modeltopup.Response.Contains("timed out") || String.IsNullOrEmpty(Modeltopup.Response))
            {
                Modeltopup.Code = "-300";

            }
            else
            {
                Modeltopup.Code = "0";
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, UserId);
            }
            return Modeltopup;
        }
        private string WE_CheckTransaction(string RequestID, string PaymentRequestID, int ProviderServiceRequestID)
        {
            DataTable dt = new DataTable();
            DataRow[] dr;
            dt = Integeration.Instance.GetPSCByID(PSC, 61);
            //PSC[0]= "http://10.90.3.158:7001/WEService/rest/services/queryTransaction";
            //PSC[2] = "momknWEServiceAdmin";
            //PSC[3]= "momknWEServiceAdminPass";



            CheckStausTopUp CST = new CheckStausTopUp();
            CST.paymentTransactionId = PaymentRequestID;
            CST.transactionId = RequestID;
            dr = dt.Select("Name= 'userName'");
            CST.providerDetails.userName = dr[0][1].ToString();
            dr = dt.Select("Name= 'pass'");
            CST.providerDetails.pass = dr[0][1].ToString();
            dr = dt.Select("Name= 'shortCode'");
            CST.providerDetails.shortCode = dr[0][1].ToString();


            //Logging Provider Request
            L = new Logging(JsonConvert.SerializeObject(CST) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
            L.Exeucte();


            //PSC[0] = "http://localhost:7001/WEService/rest/servicesTest/queryTransaction";
            string Response = IL_Middleware.Connect(CST, PSC, "", "Basic ");

            //Logging Provider Response
            L = new Logging(Response, ProviderServiceRequestID, 4);
            L.Exeucte();
            return Response;
        }
        public static decimal GetServiceCharge(int NetworkId, string amount)
        {
            string response = string.Empty;
            decimal charge = 0;
            FeesOutputDTO feesOutputDTO = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/GetFees?NetworkId={0}&Amount={1}", NetworkId, amount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();
                    feesOutputDTO = new JavaScriptSerializer().Deserialize<FeesOutputDTO>(response);
                    charge = decimal.Parse(feesOutputDTO.value);
                }
            }
            catch (Exception ex) { }
            return charge;
        }
        private InquiryResponse Inquiry_Momkn(int ServiceID, string mobile_no)
        {
            InquiryRequest inquiryRequest = new InquiryRequest()
            {
                BillingAccount = mobile_no,
                Data = new List<data>(),
                ServiceListVersion = "1",
                Version = "1"
            };
            InquiryResponse inquiryResponse = new InquiryResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/WEBillInquiry?serviceID={0}", ServiceID);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(inquiryRequest);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging("VodafoneFlex Inquiry Response >> " + " " + ServiceID.ToString() + " " + response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                    inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(response);
                    foreach (var item in inquiryResponse.Data)
                    {
                        item.name = item.value;
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
        }
        private SIPayRes Payment_Momkn(string mobile_no, string serviceId)
        {
            var inquireResponse = Inquiry_Momkn(781, mobile_no);
            var invoices = inquireResponse.Invoices;
            var selectedInvoice = invoices.Where(x => x.Data.Any(p => p.key == "Bundle")).FirstOrDefault();
            var data = selectedInvoice.Data;
            var amount = selectedInvoice.Amount;
            var dataObjInq = new data()
            {
                key = "Sequence",
                value = selectedInvoice.Sequence.ToString()
            };
            PaymentRequest paymentRequest = new PaymentRequest()
            {
                Amount = amount,
                BillingAccount = mobile_no,
                Brn = inquireResponse.Brn,
                localDate = DateTime.Now,
                ServiceListVersion = "1",
                Version = "1"
            };
            paymentRequest.Data.Add(dataObjInq);
            SIPayRes paymentResponse = new SIPayRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8100/api/Momken/WEBillPayment?serviceId={0}", serviceId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                if (serviceId == "786")
                {
                    var dataObj = new data()
                    {
                        key = "Sequence",
                        value = "1"
                    };
                    paymentRequest.Data.Add(dataObj);
                }
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(paymentRequest);
                    L = new Logging("VodafoneFlex: Request Payment >>" + " " + serviceId + " " + json_new, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging("VodafoneFlex: Response Payment >> " + serviceId + " " + response, ProviderServiceRequestID, ((int)LogTypeID.MyRequestPayment));
                    L.Exeucte();
                    paymentResponse = new JavaScriptSerializer().Deserialize<SIPayRes>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return paymentResponse;
        }
    }
}
