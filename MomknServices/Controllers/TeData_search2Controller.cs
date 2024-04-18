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
using System.Configuration;
using System.Text.RegularExpressions;

namespace MomknServices.Controllers
{
    public class TeData_search2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int UserId = 0;
        int ServId = 2, DenominationId = 0;
        Denomination D;

        string[] PSC = new string[4];
        DataTable DtMsg;
        DenominationServiceProvider DS;


        public static decimal GetServiceCharge(string externalId, int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/Masary/GetServiceCharge";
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
                DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");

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
                            int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID2", DenominationId, 0).ToString());
                            var NewRequestId = DB_Request.AddRequest("0", Convert.ToInt32(LoginedUser.AccountID), DenominationId, 0, UserId.ToString(), LoginedUser.ChannelIdentifier);


                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[TE_proc_log]",
                                                                          "TEDATA", Tele_code + Tele_number, Amount, "", 0, UserId
                                                                         , log_in.ServId, 19));

                            if (D.Partner == 7)//Masary
                            {
                                var response = WEInquiryMasary(NewRequestId, (Tele_code + Tele_number), newServiceID, int.Parse(Tele_number));
                                string amount = "";
                                string infoText = response.InfoText;
                                string pattern = @"القيمة المستحقة للفاتورة (\d+(\.\d+)?)";
                                Match match = Regex.Match(infoText, pattern);
                                amount = match.Groups[1].Value;
                                var amountValue = decimal.Parse(amount);
                                added_money = GetServiceCharge(NewRequestId.ToString(), newServiceID, double.Parse(amount));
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
                                    log_in.invoiceTotal = amountValue.ToString();
                                    log_in.accountName = Tele_code + "" + Tele_number;
                                    log_in.phoneNumber = Tele_code + "" + Tele_number;
                                    log_in.Tele_code = Tele_code;
                                    log_in.Tele_number = Tele_number;
                                    log_in.addedmoney = added_money.ToString();
                                    log_in.totalWithAddedMoney = (decimal.Parse(amountValue.ToString()) + added_money).ToString();
                                }
                                msg = js_file;
                                int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", LoginedUser.AccountID,
                                                       "", msg, "API"));

                            }
                            else if (D.Partner == 4)
                            {
                                khadamatyInquiryResponse _khadamatyInquiryResponse = new khadamatyInquiryResponse();
                                string response = Inquiry(Tele_code, Tele_number);
                                _khadamatyInquiryResponse =
                                         _khadamatyInquiryResponse = JsonConvert.DeserializeObject<khadamatyInquiryResponse>(response);
                                added_money = _khadamatyInquiryResponse.Fees;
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
        private TopUpResponse WEInquiryMasary(int request_id, string Tele_number, int denominationId, int number)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            TopUpResponse response = null;
            decimal added_money;
            try
            {
                baseAddress = @"http://localhost:8100/api/Masary/TransactionRequest";// PSC[0];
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
            string baseAddress = @"http://localhost:8100/api/Khadamaty/Inquery";// PSC[0];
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
