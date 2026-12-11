using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;


namespace MomknServices.Controllers
{
    public class AirServicesController : ApiController
    {
        DataTable DtMsg;
        DataSet ds = new DataSet();
        int UserId = 0, ProviderServiceRequestID = 0;
        Logging L = new Logging();
        CultureInfo CI = new CultureInfo("ar-EG");

        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        [HttpPost]
        [Tokenization]
        [Route("api/airservices/{ServiceID}/inquiry")]
        public InquiryResponse Inquiry([FromBody] InquiryRequest Model, int ServiceID)
        {
            InquiryResponse I = new InquiryResponse();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;
            if (ServiceID == 1300)
                I = VodafoneTopupRenewInquiry(LoginedUser, ServiceID, Model);

            return I;
        }

        [HttpPost]
        [Tokenization]
        [Route("api/airservices/{ServiceID}/payment")]
        public SIPayRes Payment([FromBody] PaymentRequest Model, int ServiceID)
        {
            SIPayRes Response = new SIPayRes();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            if (ServiceID == 1300)
                Response = VodafoneTopupRenewPayment(LoginedUser, ServiceID, Model);

            return Response;
        }

        private SIPayRes VodafoneTopupRenewPayment(UserData LoginedUser, int ServiceID, PaymentRequest model)
        {
            PaymentRes paymentRes = new PaymentRes();
            string TransactionId = "";
            int NewRequestId = 0;
            var log_in = new SIPayRes();
            InquiryResponse inquiryResponse = null;
            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(1130);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(1130);
                if (D != null)
                {
                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }

                        else if (model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                            NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(model.Amount.ToString()), model.BillingAccount, LoginedUser.ChannelIdentifier);
                            string ProviderResponse = DB_Log.GetLog(model.Brn, ((int)LogTypeID.ClientResponseInquire));
                            inquiryResponse = JsonConvert.DeserializeObject<MomknServices.Models.InquiryResponse>(ProviderResponse);

                            var sequence = model.Data.Where(x => x.key == "Sequence")?.FirstOrDefault().value;
                            var amount = model.Amount;
                            var providerAmount = inquiryResponse.Invoices.Where(inv => inv.Sequence.ToString() == sequence)?.FirstOrDefault().Amount;

                            if (amount != providerAmount)
                            {
                                log_in = new SIPayRes()
                                {
                                    Code = "-1",
                                    Message = "برجاء ادخال القيمة الصحيحة",
                                };
                                return log_in;
                            }

                            log_in = VodafoneOffersAcknowledgeAPI(model, inquiryResponse.StringBrn, sequence);
                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, model.BillingAccount);
                            L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            if (log_in.Code == "200")
                            {
                                paymentRes = new PaymentRes()
                                {
                                    Code = "200",
                                    Message = "عملية ناجحة تم ارسال العرض",
                                };
                            }
                            else if (log_in.Code == "-300")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                DB_Request.UpdateRequestStatus(4, NewRequestId);
                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, Convert.ToInt32(UserId));

                                paymentRes = new PaymentRes()
                                {
                                    Code = "-1",
                                    Message = paymentRes.Message,
                                };
                            }
                            else
                            {
                                DB_Request.UpdateRequestStatus(3, NewRequestId);
                                DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
            }
            return log_in;
        }
        private InquiryResponse VodafoneTopupRenewInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            InquiryResponse IR = new InquiryResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 280, LoginedUser.AccountID);
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();

                        IR = VodafoneOfferInquiryAPI(Model);
                        L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                        L.Exeucte();

                        if (IR.Code == 200)
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch (Exception exp)
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }
            }
            return IR;
        }
        private SIPayRes VodafoneOffersAcknowledgeAPI(PaymentRequest Model, string brn, string sequence)
        {
            SIPayRes paymentRes = new SIPayRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/VodafoneOffersAcknowledge");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                var invoiceDataList = new List<data>();
                var invoiceData = new data() { key = "Sequence", value = sequence };
                invoiceDataList.Add(invoiceData);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        billingAccount = Model.BillingAccount,
                        amount = Model.Amount,
                        brn = brn,
                        version = "1",
                        localDate = DateTime.Now.ToString(),
                        Data = invoiceDataList,
                        servicelistVersion = "1"

                    };
                    string jsonString = JsonConvert.SerializeObject(json);
                    streamWriter.Write(jsonString);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    paymentRes = new JavaScriptSerializer().Deserialize<SIPayRes>(response);
                }
            }
            catch (System.Exception ex)
            {
            }
            return paymentRes;
        }
        private InquiryResponse VodafoneOfferInquiryAPI(InquiryRequest Model)
        {
            InquiryResponse inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/VodafoneOffersInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(Model);
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                string response = string.Empty;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    response = streamReader.ReadToEnd();
                    //string response = "{\n  \"Code\": 200,\n  \"Message \": \"عمليه ناجحه\",\n  \"TotalAmount\": 0.0,\n  \"Brn\": 145858,\n  \"Data\": [],\n  \"Invoices\": [\n    {\n      \"Data\": [\n        {\n          \"key\": \"OriginalAmount\",\n          \"value\": \"35.0\",\n          \"name \": \"القيمة االصلية\"\n        },\n        {\n          \"key\": \"OfferName\",\n          \"value\": \" 0فليكس بدل1400 لمدة شهر مكافأتك 5 جنيه عرض تجديد الباقة: اشترك للعميل في، جدد باقتك و ليك \",\n          \"name \": \"اسم العرض \"\n        },\n        {\n          \"key\": \"PromoId\",\n          \"value\": \"123\",\n          \"name \": \"كود البرومو\"\n        },\n        {\n          \"key\": \"GiftSeqID\",\n          \"value\": \"9825279184\",\n          \"name \": \"كود الهدية\"\n        }\n      ],\n      \"Amount\": 35.0,\n      \"Sequence\": 28,\n      \"alias\": null\n    },\n    {\n      \"Data\": [\n        {\n          \"key\": \"OriginalAmount\",\n          \"value\": \"55.0\",\n          \"name \": \"القيمة االصلية\"\n        },\n        {\n          \"key\": \"OfferName\",\n          \"value\": \"خصم على باقة فليكس: اشترك للعميل في، حول على فليكس \",\n          \"name \": \"اسم العرض \"\n        },\n        {\n          \"key\": \"PromoId\",\n          \"value\": \"1\",\n          \"name \": \"كود البرومو\"\n        },\n        {\n          \"key\": \"GiftSeqID\",\n          \"value\": \"9825137431\",\n          \"name \": \"كود الهدية\"\n        }\n      ],\n      \"Amount\": 55.0,\n      \"Sequence\": 26,\n      \"alias\": null\n    }\n  ]\n}\n";// streamReader.ReadToEnd();
                    inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(response);

                }
                JObject jsonObject = JObject.Parse(response);
                JArray invoices = (JArray)jsonObject["Invoices"];
                StringBuilder descriptions = new StringBuilder();
                string description = string.Empty;
                List<data> data = new List<data>();
                foreach (JObject invoice in invoices)
                {
                    string offerDetails = (string)invoice["Data"][1]["value"];
                    double amount = (double)invoice["Amount"];
                    int sequence = (int)invoice["Sequence"];
                    data.Add(new Models.data() { key = "sequence", value = sequence.ToString(), name = "رقم العرض" });
                    description = Environment.NewLine + "**" + " رقم العرض" + sequence + "  " + (string)invoice["Data"][1]["name"] + offerDetails + " " + (string)invoice["Data"][0]["name"] + "  " + amount;
                    descriptions.Append(description);
                }
                inquiryResponse = new InquiryResponse()
                {
                    Code = 200,
                    Message = "عمليه ناجحه",
                    StringBrn = Convert.ToString(inquiryResponse.Brn),
                    Brn = ProviderServiceRequestID,
                    Invoices = inquiryResponse.Invoices,
                    BillingAccount = Model.BillingAccount,
                    Description = descriptions.ToString(),
                    Data = data
                };
            }
            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
        }
    }
}
