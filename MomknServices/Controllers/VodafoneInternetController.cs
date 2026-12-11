using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Data;
using MomknServices.Classes;
using System.Collections.Specialized;
using System.Data.SqlClient;
using MomknServices.DBLayer;
using System.Web;
using System.IO;
using System.Web.Script.Serialization;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using MomknServices.Classes.Damen;
using System.Net.Http;
using Newtonsoft.Json;

namespace MomknServices.Controllers
{
    public class VodafoneInternetController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 198, request_id = 0, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        vodafone log_in = new vodafone();
        Denomination D;
        DenominationServiceProvider DS;
        DataTable DtMsg;
        DenominationProviderConfiguration DPC;

        IAccountsApi api;
        public VodafoneInternetController()
        {

            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);

        }

        private int get_request_id(string Tele_number, string UserId, int transactions_types_id)
        {




            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[TE_proc_log]",
                                                                                  "Vodafone Internet", Tele_number, 0, "", 0, UserId

                                                                                 , ServId, transactions_types_id));


            return DepositeId;




        }

        private vodafoneInquiry Inquiry_Result(string Tele_number, string UserId, string CenterId)
        {
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();
            string js_file = "";
            decimal added_money;
            int request_id = 0;
            try
            {


                request_id = get_request_id(Tele_number, UserId, 19);
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var client = new WebClient();
                var url = PSC[0] + "request_id=" + request_id + "&serviceId=4906" + "&mobile=" + Tele_number.ToString() + "&userName=" + PSC[2] + "&password=" + PSC[3] + "&terminalId=101";



                var content = client.DownloadString(url);
                js_file = content.ToString();
                JObject o = JObject.Parse(js_file);

                if (o["Code"].ToString() == "200")
                {
                    log_in_vodafone.Code = o["Code"].ToString();
                    log_in_vodafone.Message = js_file;
                    log_in_vodafone.Mobile = Tele_number;

                    log_in_vodafone.brn = o["billReferenceNumber"].ToString();
                    log_in_vodafone.Request_id = o["billReferenceNumber"].ToString();



                    log_in_vodafone.InvoiceTotal = o["Total_Amount"].ToString();
                    DB_Fee.GetFees(D.ID, decimal.Parse(o["Total_Amount"].ToString()), int.Parse(CenterId), out added_money);
                    if (decimal.Parse(o["Total_Amount"].ToString()) <= 0)
                    {
                        log_in_vodafone.AddedMoney = added_money.ToString();
                        //DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterId, decimal.Parse(o["Total_Amount"].ToString())).ToString();
                        log_in_vodafone.Tot_added = (decimal.Parse(o["Total_Amount"].ToString()) + decimal.Parse(log_in_vodafone.AddedMoney)).ToString();
                        log_in_vodafone.Total_Amount = (decimal.Parse(o["Total_Amount"].ToString()) + decimal.Parse(log_in_vodafone.AddedMoney)).ToString();
                        log_in_vodafone.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + decimal.Parse(log_in_vodafone.AddedMoney)).ToString();
                    }
                    else
                    {
                        log_in_vodafone.AddedMoney = added_money.ToString();
                        //DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterId, float.Parse(o["Total_Amount"].ToString())).ToString();
                        log_in_vodafone.Tot_added = (decimal.Parse(o["Total_Amount"].ToString()) + decimal.Parse(log_in_vodafone.AddedMoney)).ToString();
                        log_in_vodafone.Total_Amount = (decimal.Parse(o["Total_Amount"].ToString()) + decimal.Parse(log_in_vodafone.AddedMoney)).ToString();
                        log_in_vodafone.totalWithAddedMoney = (decimal.Parse(o["Total_Amount"].ToString()) + decimal.Parse(log_in_vodafone.AddedMoney)).ToString();

                    }

                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterId).ToString();
                    log_in.AddedTime = DateTime.Now.ToString();

                    DB.ExecuteNonQuery(ConnectionString2, "TE_log_update", log_in_vodafone.Message, request_id);

                }
                else
                {
                    log_in_vodafone.Code = o["Code"].ToString();
                    log_in_vodafone.Message = o["Message"].ToString();
                    DB.ExecuteNonQuery(ConnectionString2, "TE_log_update", log_in_vodafone.Message, request_id);



                }


            }


            catch (System.Exception ex)
            {
                log_in_vodafone.Code = "-100";
                log_in_vodafone.Message = ex.Message;
                DB.ExecuteNonQuery(ConnectionString2, "TE_log_update", ex.Message, request_id);
            }

            return log_in_vodafone;

        }
        private vodafoneInquiry Vodafone_Inquiry_ResultDamen(string mobile)
        {
            vodafoneInquiry vodafoneInquiry = new vodafoneInquiry();

            try
            {
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                //string baseAddress = "http://45.240.88.121:8900/api/Damen/Inquiry";

                //using (var httpClient = new HttpClient())
                //{
                //    httpClient.Timeout = TimeSpan.FromMilliseconds(120000);
                //    var request = new DamenInquiryDTO.DamenInquiryRequestRootDTO
                //    {
                //        ser_id = "1594",
                //        request_type = "I",
                //        request_name = "BillInqRq",
                //        serviceDataFileds = new DamenInquiryDTO.ServiceDataFileds
                //        {
                //            customer_number = mobile
                //        }
                //    };

                //    var requestJson = JsonConvert.SerializeObject(request);
                //    var jsonContent = new StringContent(
                //        new JavaScriptSerializer().Serialize(request),
                //        Encoding.UTF8,
                //        "application/json");

                //    HttpResponseMessage response = httpClient.PostAsync(baseAddress, jsonContent).Result;

                //    if (response.IsSuccessStatusCode)
                //    {
                //        var responseString = response.Content.ReadAsStringAsync().Result;

                //        var responseDto = new JavaScriptSerializer().Deserialize<DamenInquiryDTO.DamenInquiryResponseRootDTO>(responseString);

                //        if (responseDto != null)
                //        {
                //            vodafoneInquiry.Customer_Code = mobile;
                //            vodafoneInquiry.Mobile = mobile;
                //            vodafoneInquiry.Request_id = responseDto.result?.inquire_id;
                //            vodafoneInquiry.brn = responseDto.result?.inquire_id;
                //            vodafoneInquiry.Invoice_num = responseDto.result?.inquire_id;
                //            vodafoneInquiry.Code = responseDto.status?.level == "0" ? "200" : responseDto.status?.code;
                //            vodafoneInquiry.Message = responseDto.status?.msg.UserMessageAr;
                //            vodafoneInquiry.Amount = responseDto.result?.userServiceDataFileds?.current_amount.ToString() ?? "0";
                //            vodafoneInquiry.AddedTime = DateTime.Now.ToString();
                //            vodafoneInquiry.AddedMoney = vodafoneInquiry.Amount == "0" ? "0" : GetServiceCharge(1594, vodafoneInquiry.Amount);
                //            vodafoneInquiry.totalWithAddedMoney = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();
                //            vodafoneInquiry.Total_Amount = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();
                //            vodafoneInquiry.InvoiceTotal = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();

                //        }
                //    }
                //    else
                //    {
                //        vodafoneInquiry.Code = ((int)response.StatusCode).ToString();
                //        vodafoneInquiry.Message = "Error retrieving data";
                //    }
                //}
                vodafoneInquiry.Customer_Code = mobile;
                vodafoneInquiry.Mobile = mobile;
                vodafoneInquiry.Code =   "200"  ;
                vodafoneInquiry.Message = "عملية ناجحة";
                vodafoneInquiry.Amount =   "0";
                vodafoneInquiry.AddedTime = DateTime.Now.ToString();
                vodafoneInquiry.AddedMoney = vodafoneInquiry.Amount == "0" ? "0" : GetServiceCharge(1934, vodafoneInquiry.Amount);
                vodafoneInquiry.totalWithAddedMoney = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();
                vodafoneInquiry.Total_Amount = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();
                vodafoneInquiry.InvoiceTotal = (decimal.Parse(vodafoneInquiry.AddedMoney) + decimal.Parse(vodafoneInquiry.Amount)).ToString();

            }
            catch (Exception ex)
            {
                // Log or handle exception as needed
                vodafoneInquiry.Message = ex.Message;
            }

            return vodafoneInquiry;
        }


        public static decimal GetServiceCharge(string externalId, int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 12000;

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
        private vodafoneInquiry send_invoiceTopUp(string brn, string PhoneNumber, string UserId, string InvoiceTotal, string providerID)
        {

            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();

            string msg = "";
            request_id = get_request_id(PhoneNumber, UserId, 1);

            string responseString = "", baseAddress = "";


            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);

                baseAddress = PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);


                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        requestID = request_id,
                        requestDate = DateTime.Now,
                        phone = PhoneNumber,
                        amount = InvoiceTotal,
                        userName = PSC[2],
                        password = PSC[3],
                        providerID = providerID,
                        terminalID = providerID
                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    JObject o = JObject.Parse(responseString);
                    msg = o["code"].ToString() + " " + o["message"].ToString();
                    log_in_vodafone.Message = o["message"].ToString();
                    log_in_vodafone.Code = o["code"].ToString();
                    //if (netwrok_id == "4")
                    if (log_in_vodafone.Code == "200")
                        log_in_vodafone.ProviderTransactionId = o["providerTransactionID"].ToString();
                }


                //var client = new WebClientEx();
                //client.Timeout = int.Parse(PSC[1]); // Daft timeout period
                //client.Encoding = Encoding.UTF8;
                //var values = new NameValueCollection();

                //string url = "";
                //url = PSC[0] + "request_id=" + request_id + "&phone=" + PhoneNumber + "&amount=" + InvoiceTotal + "&service_id=542&user_name=" + PSC[2] + "&password=" + PSC[3] + "&providerID=4&terminalId=101";


                //var response = client.UploadValues(url, values);


                //responseString = System.Text.Encoding.UTF8.GetString(response);

                //log_in_vodafone.Message = responseString;
                //log_in_vodafone.Mobile = PhoneNumber;


                //log_in_vodafone.Request_id = "0";


                //JObject o = JObject.Parse(responseString);
                //log_in_vodafone.Code = o["Code"].ToString();

                //msg = o["Code"].ToString() + " " + o["Message"].ToString();


                //log_in_vodafone.ProviderTransactionId = o["ProviderTransactionId"].ToString();




            }
            catch (System.Exception ex)
            {
                responseString = ex.Message;
                log_in_vodafone.Message = responseString;
                log_in_vodafone.Request_id = "0";
                log_in_vodafone.Code = "-1";
            }

            if (msg.Contains("The operation has timed out"))
            {
                msg = "";
            }









            return log_in_vodafone;
        }
        //private vodafoneInquiry send_invoice(string brn, string PhoneNumber, string UserId, string InvoiceTotal)
        //{

        //    vodafoneInquiry log_in_vodafone = new vodafoneInquiry();

        //    string serviceId = "45810";
        //    string phone = PhoneNumber.ToString();

        //    string amount = InvoiceTotal;
        //    string terminalId = "101";
        //    string responseString = "";
        //    request_id = get_request_id(PhoneNumber, UserId, 1);


        //    try
        //    {
        //        var client = new WebClient();

        //        client.Encoding = Encoding.UTF8;


        //        Integeration.Instance.DenominationID = DenominationId;
        //        Integeration.Instance.GetPSC(PSC);

        //        string url = PSC[0] + "/Vodafone/bill";
        //        var json_ = "{ \"serviceId\": \"" + serviceId + "\",\"requestId\": \"" + request_id.ToString() + "\",\"mobileNumber\": \"" + phone + "\",\"userName\": \"" + PSC[2] + "\",\"password\": \"" + PSC[3] + "\",\"amount\": \"" + amount + "\",\"terminalId\": \"" + terminalId + "\",\"billReferenceNumber\": \"" + brn + "\" }";

        //        client.Headers.Add(HttpRequestHeader.ContentType, "application/json");


        //        var response = client.UploadString(new Uri(url), "POST", json_);

        //        responseString = response.ToString();

        //        JObject o = JObject.Parse(response);

        //        log_in_vodafone.Message = responseString;
        //        log_in_vodafone.Mobile = PhoneNumber;
        //        log_in_vodafone.Code = o["Code"].ToString();

        //        log_in_vodafone.Request_id = "0";

        //    }
        //    catch (System.Exception ex)
        //    {
        //        responseString = ex.Message;
        //        log_in_vodafone.Message = responseString;
        //        log_in_vodafone.Request_id = "0";
        //        log_in_vodafone.Code = "-1";
        //    }
        //    return log_in_vodafone;
        //}

        [HttpGet]
        [Tokenization]

        public vodafone VodafoneInternet(/*String UserName, string Password, string CenterID,*/ string RequestID, string Tele_code, string Tele_number, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            log_in.ServId = ServId.ToString();
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();
            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Mobile = Tele_code + Tele_number;

                }
                else
                {

                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                    decimal added_money = 0;

                    D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                    bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));

                    if (DenominationId != 0 && valid3)
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;
                        if (D.Partner == 2)
                        {
                            log_in_vodafone = Inquiry_Result(Tele_code + Tele_number, log_in.UserId, log_in.CenterID);
                        }
                        else if (D.Partner == 15)
                        {
                            log_in_vodafone = Vodafone_Inquiry_ResultDamen(Tele_code + Tele_number);
                        }
                        else
                        {
                            log_in_vodafone = Inquiry_Result(Tele_code + Tele_number, log_in.UserId, log_in.CenterID);
                        }

                        DB_Fee.GetFees(DenominationId, decimal.Parse(log_in_vodafone.InvoiceTotal), int.Parse(LoginedUser.AccountID), out added_money);

                        if (log_in_vodafone.Code != "200")
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                            log_in.Mobile = Tele_code + Tele_number;
                            log_in.Request_id = RequestID;
                        }
                        else
                        {
                            log_in.Customer_Code = "";
                            log_in.Amount = log_in_vodafone.InvoiceTotal;
                            log_in.AddedMoney = log_in_vodafone.AddedMoney;
                            log_in.Total_Amount = log_in_vodafone.Total_Amount;
                            log_in.totalWithAddedMoney = log_in_vodafone.Total_Amount;
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                            log_in.Mobile = Tele_code + Tele_number;
                            log_in.brn = log_in_vodafone.Request_id;
                            log_in.Request_id = RequestID;


                        }

                    }
                    else
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        log_in.Mobile = Tele_code + Tele_number;
                    }
                    //}
                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة !";
                    //    log_in.Code = "-203";
                    //    log_in.Mobile = Tele_code + Tele_number;
                    //    log_in.Request_id = RequestID;
                    //}
                }


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                log_in.Mobile = Tele_code + Tele_number;
                log_in.Request_id = RequestID;


            }
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            return log_in;

        }

        [HttpGet]
        [Tokenization]

        public vodafone VodafoneInternet(/*String UserName, string Password, string CenterID,*/ string RequestID, string Tele_code, string Tele_number, string Amount, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            log_in.ServId = ServId.ToString();
            vodafone log_in_vodafone = new vodafone();
            string msg = "";
            decimal Amount_, Tax;
            int DepositeId;
            decimal total_inv;
            Amount_ = decimal.Parse(Amount);

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;





            D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");

            //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(Amount)).ToString();
            decimal added_money = 0;
            //DB_Fee.GetFees(D.ID, decimal.Parse(Amount), int.Parse(LoginedUser.AccountID), out added_money);

            Tax = decimal.Parse(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Price from Services where Id=" + ServId).ToString());
            Amount_ = decimal.Parse(Math.Round(Amount_ / Tax, 2).ToString());

            if (D.Partner == 2)
            {
                var fees = GetBillServicesFees(ServId, Amount);
                log_in.AddedMoney = fees.Fees;// added_money.ToString();
                added_money = decimal.Parse(fees.Fees);
                log_in.AddedMoney = added_money.ToString();
            }
            else if (D.Partner == 15)
            {
                /*var fees = GetServiceCharge(1594, Amount);
                added_money = decimal.Parse(fees);*/

                if (decimal.Parse(Amount) >= 1M && decimal.Parse(Amount) <= 199M)
                    added_money = 7;
                else if (decimal.Parse(Amount) >= 199.01M && decimal.Parse(Amount) <= 350M)
                    added_money = 9;
                else if (decimal.Parse(Amount) >= 350.01M && decimal.Parse(Amount) <= 499M)
                    added_money = 12;
                else if (decimal.Parse(Amount) >= 499.01M && decimal.Parse(Amount) <= 1000000M)
                    added_money = 17;

                log_in.AddedMoney = added_money.ToString();
            }
            total_inv = decimal.Parse(Amount) + added_money;


            if ((Amount_ % 0.5M) > 0)
            {
                int intProviderAmount = (int)Amount_;
                if ((Amount_ - intProviderAmount) < 0.5M)
                {
                    Amount_ = decimal.Parse((intProviderAmount + 0.5) + "");
                }
                else
                {
                    Amount_ = intProviderAmount + 1;
                }

            }


            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));

                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DPC = DB_DenominationProviderConfiguration.GetDenominationProviderConfigurationDetails(D.ID);
                DenominationId = D.ID;
                if (DenominationId != 0)
                {
                    try
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;

                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                            log_in.Mobile = Tele_code + Tele_number;

                        }

                        else
                        {
                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                                  ServId, Tele_code + Tele_number));
                            int valid_time = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                            "ValidTimeGAPByCenterIDAndDenominationId2", Tele_code + Tele_number, LoginedUser.AccountID, D.ID));
                            if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                                log_in.Mobile = Tele_code + Tele_number;
                                log_in.Request_id = RequestID;
                            }
                            else
                            if (total_inv > cBalance)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                log_in.Mobile = Tele_code + Tele_number;
                                log_in.Request_id = RequestID;
                            }
                            else if (float.Parse(Amount) < float.Parse(D.MinValue.ToString()) || float.Parse(Amount) > float.Parse(D.MaxValue.ToString()))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = Tele_code + Tele_number;
                                log_in.Request_id = RequestID;
                            }
                            else if (DepositeId != 0)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = Tele_code + Tele_number;
                                log_in.Request_id = RequestID;
                            }
                            else if (valid_time != 0)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Mobile = Tele_code + Tele_number;
                                log_in.Request_id = RequestID;
                            }
                            else
                            {

                                NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, (float)Amount_, Tele_code + Tele_number, LoginedUser.ChannelIdentifier);



                                //hold api

                                //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel
                                //(
                                //    amount: (double)total_inv
                                //));

                                if (D.Partner == 2)
                                {
                                    log_in_vodafone = send_invoice_momkn("", Tele_code, Tele_number, Amount.ToString());
                                }
                                else if (D.Partner == 15)
                                {
                                    log_in_vodafone = Vodafone_Payment_ResultDamen(NewRequestId.ToString(), Tele_code + Tele_number, Amount.ToString(), added_money.ToString());

                                    added_money = decimal.Parse(log_in.AddedMoney);
                                }

                                var providerTransactionId = log_in_vodafone.TransactionId;

                                string json = new JavaScriptSerializer().Serialize(log_in_vodafone).ToString();

                                //if (Validates.CheckJSON(log_in_vodafone.Message))
                                //{

                                if (log_in_vodafone.Code == "200" || log_in_vodafone.Code == "-300" || string.IsNullOrEmpty(log_in_vodafone.Message) || log_in_vodafone.Message.Contains("underlying connection was closed"))
                                {
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "vodafone_Int_sendMagic",
                                                              msg, Tele_code + Tele_number.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                             log_in_vodafone.AddedMoney
                                                              , 1,
                                                              UserId, "", providerTransactionId));

                                    log_in.Amount = log_in_vodafone.Amount;

                                    log_in.Total_Amount = log_in_vodafone.Total_Amount;// (decimal.Parse(Amount.ToString()) + decimal.Parse(added_money)).ToString();
                                    log_in.totalWithAddedMoney = log_in_vodafone.totalWithAddedMoney;// (decimal.Parse(Amount.ToString()) + decimal.Parse(added_money)).ToString();

                                    log_in.AddedTime = DateTime.Now.ToString();
                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                    //log_in.Customer_Code = "";
                                    log_in.Mobile = Tele_code + Tele_number;
                                    log_in.brn = log_in_vodafone.Request_id;
                                    log_in.Request_id = RequestID;
                                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateProviderResponse", DepositeId, log_in_vodafone.Message, 0);
                                    log_in.Invoice_num = DepositeId.ToString();

                                    //if(log_in_vodafone.Code == "200")
                                    //{
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                    RequestStatus = 2;
                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                 added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                    //confirm api

                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, total_inv);
                                    commission.Exeucte();
                                    //}
                                    //else if (log_in_vodafone.Code == "-1")
                                    //{
                                    //    //if (msg.Contains("timed out"))
                                    //    //{
                                    //    DtMsg = DB_MessageMapping.GetMessage(int.Parse(log_in_vodafone.Code), DS.ServiceProviderID, Language);
                                    //    DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", log_in_vodafone.Message);
                                    //    RequestStatus = 2;
                                    //        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                    //                             decimal.Parse(added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                    //    //}
                                    //}
                                    //DB_RequestProviderDetails.AddRequestProviderDetail(NewRequestId, log_in_vodafone.ProviderTransactionId);
                                    if (log_in_vodafone.Code != "200")
                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertInvoiceNotPaid", "Vodafone Internet", Tele_code.ToString() + Tele_number.ToString(), Amount, added_money, (decimal.Parse(Amount.ToString()) + added_money).ToString(), log_in.UserId, LoginedUser.AccountID, ServId, DepositeId, msg).ToString();
                                }
                                else if (log_in_vodafone.Message.Contains("timed out"))
                                {
                                    //if (msg.Contains("timed out"))
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "vodafone_Int_send",
                                                             msg, Tele_code + Tele_number.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                             added_money
                                                             , 1,
                                                             UserId, ""));
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(log_in_vodafone.Code), DS.ServiceProviderID, Language);
                                    DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", log_in_vodafone.Message);
                                    RequestStatus = 4;
                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                        added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(DepositeId), "", false, NewRequestId).ToString();
                                    //confirm api
 
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(log_in_vodafone.Code), DS.ServiceProviderID, Language);
                                    log_in.Mobile = Tele_code + Tele_number;
                                    log_in.Request_id = RequestID;
                                    RequestStatus = 3;
                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    //refund api

                                    api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId);

                                }
                                //}
                                //else
                                //{
                                //    if (msg.Contains("timed out"))
                                //    {
                                //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "vodafone_Int_send",
                                //                                  msg, Tele_code + Tele_number.ToString(), DateTime.Now.ToString(), decimal.Parse(Amount_.ToString()),
                                //                                  decimal.Parse(added_money)
                                //                                  , 1,
                                //                                  UserId, ""));

                                //        log_in.Amount = Amount.ToString();

                                //        log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + decimal.Parse(added_money)).ToString();
                                //        log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + decimal.Parse(added_money)).ToString();
                                //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                //        log_in.AddedTime = DateTime.Now.ToString();
                                //        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                //        log_in.Customer_Code = "";
                                //        log_in.Mobile = Tele_code + Tele_number;
                                //        log_in.brn = log_in_vodafone.Request_id;
                                //        log_in.Request_id = RequestID;
                                //        DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "UpdateProviderResponse", DepositeId, log_in_vodafone.Message, 0);
                                //        log_in.Invoice_num = DepositeId.ToString();
                                //        RequestStatus = 2;
                                //        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                //                             decimal.Parse(added_money)), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                //    }
                                //    else
                                //    {
                                //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                //        RequestStatus = 3;
                                //        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                //    }
                                //}
                                DB.ExecuteNonQuery(ConnectionString2, "TE_log_update", log_in_vodafone.Message, request_id);


                                //log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                //log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                //log_in.Amount = Amount.ToString();
                                log_in.AddedTime = DateTime.Now.ToString();
                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                //log_in.Customer_Code = "";
                                //log_in.Mobile = Tele_code + Tele_number;
                                log_in.brn = log_in_vodafone.Request_id;
                                log_in.Request_id = RequestID;

                                log_in.Invoice_num = DepositeId.ToString();

                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {

                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                        log_in.Mobile = Tele_code + Tele_number;
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                    log_in.Mobile = Tele_code + Tele_number;
                }
                //}
                //else
                //{
                //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                //    log_in.Code = "-203";
                //    log_in.Mobile = Tele_code + Tele_number;
                //}


            }
            catch (System.Exception ex)
            {

                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Customer_Code = "";
                log_in.Amount = Amount.ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                log_in.Mobile = Tele_code + Tele_number;
                log_in.AddedTime = DateTime.Now.ToString();
                log_in.brn = "";

                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
               // victorysms.getMessage("el7a2 mosiba vodafone adsl Damen" + ex.Message.ToString() + ex.InnerException, "A", "01221578887");

                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
               , LoginedUser.AccountID, log_in.UserId, Tele_code + Tele_number, Amount, "Vodafone Internet Api", log_in_vodafone.Message, ex.Message.ToString(), "0"));
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            log_in.Message = !string.IsNullOrEmpty(log_in_vodafone.Message) ? log_in_vodafone.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in_vodafone.Code) ? log_in_vodafone.Code : DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, Convert.ToInt32(LoginedUser.UserId));
            log_in.TransactionId = TransactionId;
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
        private FeesModel GetBillServicesFees(int servId, string amount)
        {
            FeesModel feesModel = new FeesModel();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/GetServicesFees?servId={0}&amount={1}", servId, amount);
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
                    feesModel = new JavaScriptSerializer().Deserialize<FeesModel>(response);
                }
            }

            catch (System.Exception ex)
            {
            }

            return feesModel;
        }
        private vodafone send_invoice_momkn(string RequestID, string Tele_code, string Tele_number, string amount)
        {
            vodafone log_in_vodafone = new vodafone();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenDSL/VodafoneDSLPayment?RequestID={0}&Tele_code={1}&Tele_number={2}&Amount={3}", request_id, Tele_code, Tele_number, amount);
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
                    log_in_vodafone = new JavaScriptSerializer().Deserialize<vodafone>(response);
                }
            }

            catch (System.Exception ex)
            {
                log_in_vodafone.Code = "-100";
            }

            return log_in_vodafone;
        }
        private TopUpModel send_invoice(string request_id, string tele_number, string amount, int serviceID)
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
                baseAddress = PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = double.Parse(amount);
                topupRequest.serviceId = serviceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = tele_number;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);

                    insertdId = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", null,
                    ((int)RequestType.Bill), "vodafoneInternet", serviceID.ToString(), tele_number, null, json, null, decimal.Parse(amount), null, request_id, null, 1).ToString());
                }
                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    //responseString = "{\"success\":true,\"transaction_id\":\"314422707336\",\"ServiceVersion\":184,\"chargeAmount\":3.0002,\"amount\":0,\"parameterInput\":\"01114405065\",\"StatusText\":\"ناجح\",\"InfoText\":null,\"inquiry_transaction_id\":null}";// streamReader.ReadToEnd();

                    responseString = streamReader.ReadToEnd();

                    TopUpResponse response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                    msg = statusCode.ToString() + " " + responseString;
                    model.Code = response.success == true && (response.StatusText == "ناجح" || response?.StatusText?.ToLower() == "success") ? "200" : "-3";// o["statusCode"].ToString();
                    model.Message = !string.IsNullOrEmpty(response.InfoText) ? response.InfoText : response.StatusText;
                    model.ServiceCharge = response.chargeAmount;
                    model.status_text = response.StatusText;
                    model.Success = response.success;
                    model.ProviderTransactionId = response.transaction_id != null ? response.transaction_id.ToString() : null;

                    var isupdated = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", insertdId,
                null, null, null, null, null, null, responseString, null, null, null, null, 0).ToString());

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
        private vodafone Vodafone_Payment_ResultDamen(string requestID, string mobile, string totalAmount, string AddedMoney)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                 string tempaddedMoney = GetServiceCharge(1934, totalAmount);
                // Create request body in the required DTO format
                var requestBody = new DamenPaymentDTO.DamenPaymentRequestRootDTO
                {
                    ser_id = "1934",
                    request_type = "P",
                    request_name = "PmtAddRq",
                    entity_transaction_id = requestID,
                    serviceDataFileds = new DamenPaymentDTO.ServiceDataFileds
                    {
                        customer_number = mobile,
                        amount = double.Parse(totalAmount),
                        service_charge = double.Parse(tempaddedMoney)
                    }
                };

                // Serialize the request body to JSON
                var jsonRequest = new JavaScriptSerializer().Serialize(requestBody);

                // Create the HTTP request
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("http://45.240.88.121:8900/api/Damen/Payment");
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                // Write the request body to the stream
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(jsonRequest);
                    streamWriter.Flush();
                }

                HttpStatusCode statusCode;

                // Execute the request and get the response
                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        string response = streamReader.ReadToEnd();

                        // Deserialize the response into DamenPaymentResponseRootDTO
                        var log_in = new JavaScriptSerializer().Deserialize<DamenPaymentDTO.DamenPaymentResponseRootDTO>(response);
                        // Map the response to your Etisalat object (assuming conversion logic)
                        vodafone vodafoneResultResult = new vodafone
                        {
                            Customer_Code = mobile,
                            Mobile = mobile,
                            TransactionId = log_in.result?.formatedReferance_id,
                            Request_id = log_in.result?.formatedReferance_id,
                            brn = log_in.result?.formatedReferance_id,
                            Invoice_num = log_in.result?.formatedReferance_id,
                            Code = log_in.status?.level == "0" ? "200" : log_in.status?.code,
                            Message = log_in.status?.msg.UserMessageAr,
                            AddedTime = DateTime.Now.ToString(),
                            BalanceNow = "0",
                            Amount = totalAmount,
                            Total_Amount = (decimal.Parse(AddedMoney) + decimal.Parse(totalAmount)).ToString(),
                            totalWithAddedMoney = (decimal.Parse(AddedMoney) + decimal.Parse(totalAmount)).ToString(),
                            AddedMoney = AddedMoney.ToString()
                        };

                        return vodafoneResultResult;
                    }
                }
            }
            catch (Exception ex)
            {
               // victorysms.getMessage("el7a2 mosiba vodafone adsl Damen" + ex.Message.ToString() + ex.InnerException, "A", "01221578887");

                // Log or handle the exception as needed
                return null;
            }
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
    }
}
