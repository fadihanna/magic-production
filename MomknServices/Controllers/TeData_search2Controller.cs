using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using Newtonsoft.Json;

namespace MomknServices.Controllers
{
    public class TeData_search2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int UserId = 0;
        int ServId = 2, DenominationId = 0;
        string[] PSC = new string[4];
        DataTable DtMsg;
        DenominationServiceProvider DS;


        public static decimal GetServiceCharge(string externalId, int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
                topupRequest.external_id = externalId;
                topupRequest.quantity = 0;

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
                    string response = streamReader.ReadToEnd();

                    result = decimal.Parse(response);
                }
            }
            catch (System.Exception ex)
            {
                return 0;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }

        [HttpGet]
        [Tokenization]
        public TeData TeData_search2(/*String UserName, string Password, string CenterID, */string Tele_code, string Tele_number, int type = 1, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string msg = "";

            TeData log_in = new TeData();
            bool valid_Khadamaty = false, valid_wakty = false, valid_WE = false;
            Single Amount = 0;
            int DepositeId = 0;
            try
            {

                decimal added_money = 0;

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{

                DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                if (DenominationId != 0)
                {
                    if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                    }
                    else if (type == 1)
                    {


                        string js_file = "";

                        valid_WE = Convert.ToBoolean(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "enabled_Service_center", 2, LoginedUser.AccountID));

                        if (valid_WE)
                        {
                            log_in.ServId = 2;
                            //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", log_in.ServId).ToString();
                            //DB_Fee.GetFees(DenominationId, 1, int.Parse(LoginedUser.AccountID), out added_money);
                            int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID2", DenominationId, 0).ToString());
                            var NewRequestId = DB_Request.AddRequest("0", Convert.ToInt32(LoginedUser.AccountID), DenominationId, 0, UserId.ToString(), LoginedUser.ChannelIdentifier);


                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[TE_proc_log]",
                                                                          "TEDATA", Tele_code + Tele_number, Amount, "", 0, UserId
                                                                         , log_in.ServId, 19));
                            khadamatyInquiryResponse _khadamatyInquiryResponse = new khadamatyInquiryResponse();
                            string response = Inquiry(Tele_code, Tele_number);
                            _khadamatyInquiryResponse =
                                     _khadamatyInquiryResponse = JsonConvert.DeserializeObject<khadamatyInquiryResponse>(response);
                            //var response = WEInquiryBee(NewRequestId, (Tele_code + Tele_number), newServiceID, int.Parse(Tele_number));
                            added_money = _khadamatyInquiryResponse.Fees;// GetServiceCharge("0", newServiceID, Amount);




                            js_file = new JavaScriptSerializer().Serialize(response).ToString();


                            DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_log_update", js_file, DepositeId));
                            Boolean isJson = Validates.CheckJSON(js_file);

                            if (!isJson)
                            {


                                DtMsg = DB_MessageMapping.GetMessage(-3, DS.ServiceProviderID, Language);
                                log_in.invoiceTotal = "0";
                                log_in.accountName = "";
                                log_in.phoneNumber = Tele_code + "" + Tele_number;
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                log_in.invoiceTotal = (_khadamatyInquiryResponse.Amount).ToString();
                                log_in.accountName = Tele_code + "" + Tele_number;
                                log_in.phoneNumber = Tele_code + "" + Tele_number;
                                log_in.Tele_code = Tele_code;
                                log_in.Tele_number = Tele_number;
                                log_in.addedmoney = added_money.ToString();
                                log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                            }
                            msg = js_file;
                            int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", LoginedUser.AccountID,
                                                   "", msg, "API"));
                        }

                        valid_wakty = false;//s Convert.ToBoolean(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "enabled_Service_center", 189, LoginedUser.AccountID));
                        //valid_wakty2 = true;
                        if (valid_wakty)
                        {
                            log_in.ServId = 189;
                            //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", log_in.ServId).ToString();
                            DB_Fee.GetFees(DenominationId, 1, int.Parse(LoginedUser.AccountID), out added_money);
                            js_file = Inquiry(Tele_number, Tele_code);
                            JObject o = JObject.Parse(js_file);


                            if (o["status"].ToString() != "1")
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                                log_in.invoiceTotal = "0";
                                log_in.accountName = "";
                                log_in.phoneNumber = Tele_code + "" + Tele_number;

                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["status"].ToString()), DS.ServiceProviderID, Language);
                                msg = "Code : " + o["status"].ToString() + "Message : " + o["data"].ToString();


                            }
                            else
                            {
                                string Data = o["data"].ToString();
                                JObject oo = JObject.Parse(Data);
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                log_in.invoiceTotal = oo["billValue"].ToString();
                                log_in.accountName = oo["customerName"].ToString();
                                log_in.phoneNumber = Tele_code + "" + Tele_number;



                                log_in.Tele_code = Tele_code;
                                log_in.Tele_number = Tele_number;
                                log_in.totalWithAddedMoney = (Convert.ToInt32(log_in.invoiceTotal) + Convert.ToInt32(added_money)).ToString();

                                log_in.addedmoney = added_money.ToString();
                                msg = "Code : " + o["status"].ToString() + "Message : " + o["data"].ToString() + "Customer_Name : " + oo["customerName"].ToString() + "Total_Amount : " + oo["billValue"].ToString();


                            }

                            int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", LoginedUser.AccountID,
                                                   "", msg, "API"));
                        }
                        valid_Khadamaty = false;// Convert.ToBoolean(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "enabled_Service_center", 187, LoginedUser.AccountID));

                        if (valid_Khadamaty == true)
                        {
                            log_in.ServId = 187;
                            //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", log_in.ServId).ToString();
                            DB_Fee.GetFees(DenominationId, 1, int.Parse(LoginedUser.AccountID), out added_money);
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[TE_proc_log]",
                                                                             "TEDATA", Tele_code + Tele_number, Amount, "", 0, UserId
                                                                            , log_in.ServId, 19));

                            js_file = Khadamaty(Tele_code, Tele_number);
                            DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_log_update", js_file, DepositeId));

                            JObject o = JObject.Parse(js_file);

                            var list = new JavaScriptSerializer().Deserialize<List<BillInfo>>(o["BillInfo"].ToString());


                            if (o["StatusCode"].ToString() != "1" || list.Count == 0)
                            {

                                log_in.returnCode = "-1";
                                log_in.invoiceTotal = "0";
                                log_in.accountName = "";
                                log_in.phoneNumber = Tele_code + "" + Tele_number;


                                if (o["StatusCode"].ToString() == "2003")
                                {
                                    DtMsg.Rows[0][1] = o["PaymentStatus"].ToString();
                                    DtMsg.Rows[0][0] = -3;
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, Language);

                                }
                                msg = "Code : " + o["StatusCode"].ToString() + "StatusDescription : " + o["StatusDescription"].ToString();
                            }
                            else
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                log_in.invoiceTotal = o["Amount"].ToString();

                                foreach (var kv in list)
                                {

                                    if (kv.item == "إسم العميل")
                                    {

                                        log_in.accountName = kv.value;
                                    }
                                }
                                if (string.IsNullOrEmpty(log_in.accountName) || string.IsNullOrWhiteSpace(log_in.accountName))
                                {
                                    log_in.accountName = "Unknown";
                                }
                                log_in.phoneNumber = Tele_code + "" + Tele_number;
                                log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();



                                log_in.Tele_code = Tele_code;
                                log_in.Tele_number = Tele_number;


                                log_in.addedmoney = added_money.ToString();
                                msg = "Code : " + o["StatusCode"].ToString() + "Message : " + o["StatusDescription"].ToString() + "Customer_Name : " + log_in.accountName + "Total_Amount : " + o["Amount"].ToString();


                            }

                            int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", LoginedUser.AccountID,
                                                   "", msg, "API"));
                        }
                        if (valid_Khadamaty == false && valid_wakty == false && valid_WE == false)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                            log_in.phoneNumber = Tele_code + "" + Tele_number;

                        }
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                log_in.invoiceTotal = "";
                log_in.accountName = "";
                log_in.phoneNumber = Tele_code + Tele_number;

                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\logExc.txt";
                sb.Append(Environment.NewLine + "Request>>>" + ex.Message);

                // flush every 20 seconds as you do it
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();
            }
            log_in.message = DtMsg.Rows[0][1].ToString();
            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            return log_in;
        }



        private TopUpResponse WEInquiryBee(int request_id, string Tele_number, int denominationId, int number)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            TopUpResponse response = null;
            decimal added_money;
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                //Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/Vodafone/bill?";
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = denominationId;// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = Tele_number.ToString();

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
                    responseString = streamReader.ReadToEnd();

                    //Logging Client Request
                    Logging L = new Logging();
                    L = new Logging(responseString, number, 5);
                    L.Exeucte();
                    response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                    return response;
                }
            }


            catch (System.Exception ex)
            {

                return null;
            }
            return response;
        }

        private string WE_Inquiry(string Tele_code, string Tele_number, string requestId)
        {
            string action_result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/ADSLService/rest/services/";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "inquiry");
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {


                        telephoneNumber = Tele_code + Tele_number,
                        transactionId = requestId

                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();

                    if (statusCode.ToString() == "OK")
                    {
                        action_result = result;
                    }
                    else
                    {
                        action_result = result + statusCode.ToString();

                    }

                }
            }
            catch (Exception e)
            {
                action_result = e.Message;
            }
            return action_result;
        }
        private string Khadamaty(string Tele_code, string Tele_number)
        {
            string action_result = "";
            khadamatyIntegration TeDataChargeIntegration = new khadamatyIntegration();
            InqFields Code = new InqFields();
            InqFields Number = new InqFields();


            List<InqFields> InquiryFields = new List<InqFields>();

            Code.SFId = 22;
            Code.Value = Tele_code;
            Code.Label = "كود المحافظة";

            Number.SFId = 5;
            Number.Value = Tele_number;
            Number.Label = "تليفون الخدمة";

            InquiryFields.Add(Number);
            InquiryFields.Add(Code);


            TeDataChargeIntegration.serviceId = 2;

            TeDataChargeIntegration.inqFields = InquiryFields;

            action_result = TeDataChargeIntegration.Inquiry();
            return action_result;
        }

        private string Wakty(string Tele_number, string Tele_code)
        {
            string result = "";

            var client = new WebClient();
            client.Encoding = Encoding.UTF8;
            var url = "http://wakty.com/webservice/momken_topup/billenquiry/562318/23465/7785/" + Tele_number + "/" + Tele_code.Remove(0, 1) + "/38251487";
            var content = client.DownloadString(url);
            result = content.ToString();

            return result;

        }
        private string Inquiry(string PhoneCode, string PhoneNumber)
        {
            string responseString = "";

            IngueryRequestDTO _IngueryRequest = new IngueryRequestDTO();
            _IngueryRequest.ServiceId = 2;
            List<InqFields> inqFields = new List<InqFields>();
            InqFields Code = new InqFields();
            Code.SFId = 22;
            Code.Value = PhoneCode;
            InqFields Number = new InqFields();
            Number.SFId = 5;
            Number.Value = PhoneNumber;
            inqFields.Add(Code);
            inqFields.Add(Number);
            _IngueryRequest.InqFields = inqFields;
            string baseAddress = @"http://localhost:8600/api/Khadamaty/Inquery";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 60000;


            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(_IngueryRequest).ToString();

                streamWriter.Write(json);
            }

            HttpStatusCode statusCode;
            var httpResponse = (HttpWebResponse)http.GetResponse();
            statusCode = httpResponse.StatusCode;

            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                responseString = streamReader.ReadToEnd();

                return responseString;
            }
        }
    }
}
