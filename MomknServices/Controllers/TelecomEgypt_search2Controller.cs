using System;
using System.Collections.Generic;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using System.Text;
using System.Net;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;
using System.Configuration;
using System.Linq;
using MomknServices.Classes.Damen;

namespace MomknServices.Controllers
{
    public class TelecomEgypt_search2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 1, DenominationId = 0;
        int UserId = 0;
        DataTable DtMsg;
        string[] PSC = new string[4];
        string js_file = "";
        DenominationServiceProvider DS;
        Denomination D;



        private int return_request_id(string Tele_code, string PhoneNumber, string UserId)
        {




            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_proc_log_Telecom",
                                                                         "TELECOM", Tele_code + PhoneNumber, 0, 0, 0,
                                                                         UserId));

            return DepositeId;




        }


        private string Inquiry(string PhoneCode, string PhoneNumber)
        {
            string responseString = "";

            IngueryRequestDTO _IngueryRequest = new IngueryRequestDTO();
            _IngueryRequest.ServiceId = 1;
            List<InqFields> inqFields = new List<InqFields>();
            InqFields Code = new InqFields();
            Code.SFId = 46;
            Code.Value = PhoneCode;
            InqFields Number = new InqFields();
            Number.SFId = 2;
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


        private khadamatyInquiryResponse search_telecom(string Tele_code, string PhoneNumber)
        {
            string result = Inquiry(Tele_code, PhoneNumber);
            khadamatyInquiryResponse dataModel = JsonConvert.DeserializeObject<khadamatyInquiryResponse>(result);
            return dataModel;
        }
        private MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root FawryInquiryResponse(string billingAccount, string requestId)
        {
            string result = FawryInquiry(billingAccount, requestId);


            MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root dataModel
                = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(result);


            return dataModel;
        }
        private string FawryInquiry(string billingAccount, string requestId)
        {
            string responseString = "";

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string baseAddress = @"http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry";
                var httpRequest = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                httpRequest.ContentType = "application/json";
                httpRequest.Method = "POST";
                httpRequest.Timeout = 120000;

                var inquiryRequest = new
                {
                    requestId = requestId,
                    billingAcct = billingAccount,
                    billertypeCode = 114,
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
                        Logging L = new Logging();
                        L = new Logging(responseString, int.Parse(billingAccount), 6);
                        L.Exeucte();
                    }
                }
            }
            catch (Exception ex)
            {
                responseString = $"Error: {ex.Message}";
            }

            return responseString;
        }

        [HttpGet]
        [Tokenization]

        public Telecom TelecomEgypt_search2(string Tele_code, string Tele_number, int type = 1, string provider_company = "1", string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            TopUpResponse topUpRes = new TopUpResponse();
            if (string.IsNullOrEmpty(provider_company))
            {
                provider_company = "1";
            }

            Telecom log_in = new Telecom();

            ServId = 1;
            int ReqId = 0;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                log_in.phoneNumber = Tele_code + "" + Tele_number;

            }
            else
            {
                decimal added_money = 0;
                try
                {
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, 0));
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
                          
                            if (D.Partner == 3)//bee
                            {
                                DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, 0));

                                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                                if (DenominationId != 0)
                                {
                                    if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                                    }
                                    else if (type == 1)
                                    {

                                        ReqId = return_request_id(Tele_code, Tele_number, UserId.ToString());

                                        topUpRes = WEInquiryBee(0, Tele_code, Tele_number, 50524, 0);//Bee Bill Payment Id


                                        string js_file = new JavaScriptSerializer().Serialize(topUpRes).ToString();
                                        if (Validates.CheckJSON(js_file))
                                        {
                                            //JObject o = JObject.Parse(js_file);
                                            if (topUpRes.success == true && (topUpRes.StatusText == "ناجح" || topUpRes?.StatusText?.ToLower() == "success"))
                                            {
                                                //DB_Fee.GetFees(DenominationId, decimal.Parse(o["amount"].ToString()), int.Parse(LoginedUser.AccountID), out added_money);
                                                added_money = topUpRes.chargeAmount;// GetServiceCharge("0", 50524,)
                                                log_in.accountName = Tele_code + Tele_number; //o["customerName"].ToString();
                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                log_in.invoiceTotal = topUpRes.amount.ToString();// o["amount"].ToString();
                                                log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                log_in.Tele_code = Tele_code;
                                                log_in.Tele_number = Tele_number;
                                                log_in.addedmoney = added_money.ToString();
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.brn = topUpRes.inquiry_transaction_id;

                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(topUpRes.Code.ToString()), DS.ServiceProviderID, Language);
                                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", topUpRes.StatusText.ToString());
                                                log_in.invoiceTotal = "";
                                                log_in.accountName = "";
                                                log_in.phoneNumber = Tele_code + Tele_number;


                                            }
                                        }
                                    }
                                }
                            }
                            else if (D.Partner == 6)
                            {
                                ReqId = return_request_id(Tele_code, Tele_number, UserId.ToString());
                                Guid guid = Guid.NewGuid();

                                MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root _khadamatyInquiryResponse = new MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root();
                                _khadamatyInquiryResponse = FawryInquiryResponse(Tele_code + Tele_number, guid.ToString());

                                if (_khadamatyInquiryResponse != null && _khadamatyInquiryResponse.Response.PresSvcRs.Status.StatusCode == 200)
                                {


                                    string js_file = new JavaScriptSerializer().Serialize(_khadamatyInquiryResponse).ToString();
                                    if (Validates.CheckJSON(js_file))
                                    {
                                        var fees = _khadamatyInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                                        var curAmt = _khadamatyInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();

                                        added_money = decimal.Parse(fees.ToString());// GetServiceCharge("0", 50524,)
                                        log_in.accountName = Tele_code + Tele_number; //o["customerName"].ToString();
                                        log_in.invoiceTotal = curAmt.ToString();// o["amount"].ToString();
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.addedmoney = added_money.ToString();
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.brn = ReqId.ToString();
                                    }
                                }
                            }
                            else if (D.Partner == 4)//khadamty 
                            {
                                ReqId = return_request_id(Tele_code, Tele_number, UserId.ToString());

                                khadamatyInquiryResponse _khadamatyInquiryResponse = new khadamatyInquiryResponse();
                                _khadamatyInquiryResponse = search_telecom(Tele_code, Tele_number);


                                string js_file = new JavaScriptSerializer().Serialize(_khadamatyInquiryResponse).ToString();
                                if (Validates.CheckJSON(js_file))
                                {
                                    if ((_khadamatyInquiryResponse.BillerStatus == "عملية ناجحة" || _khadamatyInquiryResponse.BillerStatus == "Succeded") && (_khadamatyInquiryResponse.StatusDescription == "عملية ناجحة"))
                                    {
                                        //DB_Fee.GetFees(DenominationId, decimal.Parse(o["amount"].ToString()), int.Parse(LoginedUser.AccountID), out added_money);
                                        added_money = _khadamatyInquiryResponse.Fees;// GetServiceCharge("0", 50524,)
                                        log_in.accountName = Tele_code + Tele_number; //o["customerName"].ToString();
                                        log_in.invoiceTotal = _khadamatyInquiryResponse.Amount.ToString();// o["amount"].ToString();
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.addedmoney = added_money.ToString();
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.brn = ReqId.ToString();

                                    }
                                    else if (_khadamatyInquiryResponse.BillerStatus.Trim() == "لا توجد فواتير على العميل")
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse("-43"), DS.ServiceProviderID, Language);

                                        DtMsg.Rows[0][1] = _khadamatyInquiryResponse.BillerStatus;
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                    }
                                    else if (_khadamatyInquiryResponse.BillerStatus.Contains("خطأ"))
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse("-43"), DS.ServiceProviderID, Language);

                                        DtMsg.Rows[0][1] = _khadamatyInquiryResponse.StatusDescription;
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(topUpRes.Code.ToString()), DS.ServiceProviderID, Language);
                                        DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", topUpRes.StatusText.ToString());
                                        log_in.invoiceTotal = "";
                                        log_in.accountName = "";
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                    }
                                }
                            }
                            else if (D.Partner == 15)//Damen
                            {
                                var response = WEInquiryDamen(Tele_code, Tele_number);
                                if (response != null)
                                {
                                    if (response.returnCode == "200")
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.addedmoney = response.addedmoney.ToString();
                                        log_in.accountName = Tele_code + Tele_number;
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                        log_in.invoiceTotal = (response.invoiceTotal).ToString();
                                        added_money = decimal.Parse(response.addedmoney);
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.brn = ReqId.ToString();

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
                                        log_in.addedmoney = response.addedmoney.ToString();// GetServiceCharge("0", 50524,)
                                        log_in.accountName = Tele_code + Tele_number; //o["customerName"].ToString();
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                        log_in.invoiceTotal = (response.invoiceTotal).ToString();
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.brn = ReqId.ToString();

                                    }
                                }
                            }
                        }
                        int action_request = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log_Telecom set charge_status='" + js_file + "' where Id='" + ReqId + "'"));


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


                }
            }

            log_in.message = string.IsNullOrEmpty(topUpRes.InfoText) ? DtMsg.Rows[0][1].ToString() : topUpRes.InfoText;
            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            return log_in;
        }


        private TopUpResponse WEInquiryBee(int request_id, string Tele_code, string Tele_number, int denominationId, int number)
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = denominationId;// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = (Tele_code + Tele_number);

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\log.txt";
                    sb.Append(Environment.NewLine + json);

                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\log.txt";
                    sb.Append(Environment.NewLine + responseString);

                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                    //Logging Client Request
                    Logging L = new Logging();
                    L = new Logging(responseString, int.Parse(Tele_number), 6);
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
                baseAddress = string.Format("http://45.240.88.121:8900/api/MomkenDSL/TelecomEgyptDSLInquiry?Tele_code={0}&Tele_number={1}&provider_company={2}", Tele_code, Tele_number, "1");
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
                        ser_id = "856",
                        request_type = "I",
                        request_name = "landline_inq",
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
                        Logging L = new Logging();
                        L = new Logging(responseString, int.Parse(Telecode + TeleNumber), 6);
                        L.Exeucte();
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
                            log_in.addedmoney = GetServiceCharge(856, log_in.invoiceTotal); // Default if the service charge request fails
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
    }
}