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
using System.Net.Http;
using MomknServices.Classes.Damen;
using System.Linq;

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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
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
                                //DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_log_update", js_file, DepositeId));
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
                                
                            }
                            else if (D.Partner == 15) // Damen
                            {
                                var response = WEInquiryDamen(Tele_code, Tele_number);
                                if (response != null)
                                {
                                    if (response.returnCode == "200")
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.invoiceTotal = (response.invoiceTotal).ToString();
                                        log_in.accountName = Tele_code + "" + Tele_number;
                                        log_in.phoneNumber = Tele_code + "" + Tele_number;
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.addedmoney = response.addedmoney.ToString();
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + decimal.Parse(response.addedmoney)).ToString();
                                    }
                                }

                            }
                            else if (D.Partner == 6)
                            {
                                var response = FawryInquiry(Tele_code, Tele_number);
                                if (response != null)
                                {
                                    if (response.returnCode == "200")
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.invoiceTotal = (response.invoiceTotal).ToString();
                                        log_in.accountName = Tele_code + "" + Tele_number;
                                        log_in.phoneNumber = Tele_code + "" + Tele_number;
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.addedmoney = response.addedmoney.ToString();
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + decimal.Parse(response.addedmoney)).ToString();
                                    }
                                }
                            }
                            else
                            {
                                var response = WEInquiryMomken(Tele_number, Tele_code);
                                if (response != null)
                                {
                                    if (response.returnCode == "200")
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.invoiceTotal = (response.invoiceTotal).ToString();
                                        log_in.accountName = Tele_code + "" + Tele_number;
                                        log_in.phoneNumber = Tele_code + "" + Tele_number;
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.addedmoney = response.addedmoney.ToString();
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + decimal.Parse(response.addedmoney)).ToString();
                                    }
                                }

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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionRequest";// PSC[0];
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
        private TEDataInquiryResponse WEInquiryMomken(string Tele_number, string Tele_code)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            TEDataInquiryResponse response = null;
            string msg = "";
            int insertdId = 0;

            responseString = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                baseAddress = string.Format("http://45.240.88.121:8900/api/Momken/TEDataBillInquiry?Tele_code={0}&Tele_number={1}", Tele_code, Tele_number);
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "GET";
                http.Timeout = 120000;

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();

                    //Logging Client Request
                    Logging L = new Logging();
                    L = new Logging(responseString, int.Parse(Tele_number), 5);
                    L.Exeucte();
                    response = new JavaScriptSerializer().Deserialize<TEDataInquiryResponse>(responseString);
                    return response;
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
            string baseAddress = @"http://45.240.88.121:8900/api/Khadamaty/Inquery";// PSC[0];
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
        private TEDataInquiryResponse WEInquiryDamen(string Telecode, string TeleNumber)
        {
            TEDataInquiryResponse log_in = new TEDataInquiryResponse();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string baseAddress = "http://45.240.88.121:8900/api/Damen/Inquiry";

                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(120000);

                    var request = new DamenInquiryDTO.DamenInquiryRequestRootDTO
                    {
                        ser_id = "630",
                        request_type = "I",
                        request_name = "ADSL_renew_inq",
                        serviceDataFileds = new DamenInquiryDTO.ServiceDataFileds
                        {
                            customer_number = Telecode + TeleNumber
                        }
                    };

                    var requestJson = JsonConvert.SerializeObject(request);
                    var jsonContent = new StringContent(
                        new JavaScriptSerializer().Serialize(request),
                        Encoding.UTF8,
                        "application/json");

                    HttpResponseMessage response = httpClient.PostAsync(baseAddress, jsonContent).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var responseString = response.Content.ReadAsStringAsync().Result;
                        var responseDto = JsonConvert.DeserializeObject<DamenInquiryDTO.DamenInquiryResponseRootDTO>(responseString);

                        if (responseDto != null)
                        {
                            log_in.Tele_code = Telecode;
                            log_in.Tele_number = TeleNumber;
                            log_in.TransactionId = responseDto.result?.inquire_id;
                            log_in.Request_id = responseDto.result?.inquire_id;
                            log_in.brn = responseDto.result?.inquire_id;
                            log_in.invoice_num = responseDto.result?.inquire_id;
                            log_in.returnCode = responseDto.status?.level == "0" ? "200" : responseDto.status?.code;
                            log_in.message = responseDto.status?.msg.UserMessageAr;
                            log_in.invoiceTotal = responseDto.result?.userServiceDataFileds?.billing_amount.ToString() ?? "0";
                            log_in.AddedTime = DateTime.Now.ToString();
                            log_in.BalanceNow = "0";
                            log_in.addedmoney = GetServiceCharge(630, log_in.invoiceTotal); // Default if the service charge request fails
                            log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + decimal.Parse(log_in.addedmoney)).ToString();


                        }
                    }
                    else
                    {
                        log_in.returnCode = ((int)response.StatusCode).ToString();
                        log_in.message = "Error retrieving data";
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle exception as needed
                log_in.message = ex.Message;
            }

            return log_in;
        }
        public string GetServiceCharge(int servid, string amount)
        {
            string fees = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Damen/GetServiceCharge?servid={0}&amount={1}", servid, amount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    fees = new JavaScriptSerializer().Deserialize<string>(response);
                }
            }
            // Create the object to be sent in the POST body
            catch (Exception ex)
            {
                // Handle error (optional)
                throw new Exception("Request failed with status: " + ex.ToString());
            }
            return fees;
        }
        private TEDataInquiryResponse FawryInquiry(string Telecode, string TeleNumber)
        {
            string responseString = "";
            TEDataInquiryResponse tEDataInquiryResponse = new TEDataInquiryResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string baseAddress = @"http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry";
                var httpRequest = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                httpRequest.ContentType = "application/json";
                httpRequest.Method = "POST";
                httpRequest.Timeout = 120000;
                Guid guid = Guid.NewGuid();
                var inquiryRequest = new
                {
                    requestId = guid.ToString(),
                    billingAcct = Telecode + TeleNumber,
                    billertypeCode = 117,
                    extraBillingAcct = ""
                };

                using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(inquiryRequest);
                    streamWriter.Write(json);
                }

                using (var httpResponse = (HttpWebResponse)httpRequest.GetResponse())
                {
                    HttpStatusCode statusCode = httpResponse.StatusCode;

                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        responseString = streamReader.ReadToEnd();
                        MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root dataModel
    = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(responseString);
                        Logging L = new Logging();
                        L = new Logging(responseString, int.Parse(Telecode + TeleNumber), 8);
                        L.Exeucte();
                        var fees = dataModel.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                        var curAmt = dataModel.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();

                        tEDataInquiryResponse.addedmoney = fees.ToString();
                        tEDataInquiryResponse.Tele_code = Telecode;
                        tEDataInquiryResponse.invoiceTotal = curAmt.ToString();
                        tEDataInquiryResponse.returnCode = dataModel.Response.PresSvcRs.Status.StatusCode.ToString();
                        tEDataInquiryResponse.phoneNumber = Telecode + TeleNumber;
                        tEDataInquiryResponse.totalWithAddedMoney = (decimal.Parse(tEDataInquiryResponse.invoiceTotal) + fees).ToString();
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, "AR");
                        tEDataInquiryResponse.Tele_number = TeleNumber;
                        tEDataInquiryResponse.addedmoney = fees.ToString();
                        tEDataInquiryResponse.AddedTime = DateTime.Now.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                responseString = $"Error: {ex.Message}";
            }

            return tEDataInquiryResponse;
        }

    }
}
