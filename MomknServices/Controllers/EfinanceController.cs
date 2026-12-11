using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;
using System.Configuration;
using System.Text.RegularExpressions;

namespace MomknServices.Controllers
{
    public class EfinanceController : ApiController
    {
        DataTable DtMsg;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 140, DenominationId = 0, UserId;

        string[] PSC = new string[4];
        electricityEfinance log_in = new electricityEfinance();




        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                         serv_id).ToString());
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set ServicesId='" + ServId + "',transactions_types_id=22 where Id='" + req_id + "'");

            return req_id;
        }





        private AccountInformation get_account_info(string request_id_inquiry)
        {
            AccountInformation Account_info = new AccountInformation();
            try
            {


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));

                Account_info.AccountName = myDataSet.Tables[0].Rows[0]["AccountName"].ToString();
                Account_info.Address = myDataSet.Tables[0].Rows[0]["Address"].ToString();

            }
            catch (System.Exception)
            {

            }

            return Account_info;
        }



        [HttpPost]
        [Tokenization]

        public electricityEfinance Efinance([FromBody] Efinance_model model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string result_details = "";
            string Usernm = LoginedUser.UserName;
            result_details = Usernm;
            //string Password = model.Password;
            //result_details = Password;
            string CenterID = LoginedUser.AccountID;
            result_details = CenterID;
            string account_number = model.account_number;
            result_details = account_number;
            string service_id = model.service_id;
            result_details = service_id;
            string billRecId = model.billRecId;
            result_details = billRecId;
            string paymentRefInfo = model.paymentRefInfo;
            result_details = paymentRefInfo;
            string AccountName = model.AccountName;
            result_details = AccountName;
            string Address = model.Address;
            result_details = Address;
            string Bill_Number_val = model.Bill_Number_val;
            result_details = Bill_Number_val;
            string billingAccount = model.billingAccount;
            result_details = billingAccount;
            string request_id_inquiry = model.request_id_inquiry;
            result_details = request_id_inquiry;
            string sequences = model.sequences;
            result_details = sequences;

            AccountInformation Account_info = new AccountInformation();

            Account_info = get_account_info(request_id_inquiry);
            string paymentAmounts_ = "";
            int request_id = 0;
            //List<paymentAmounts> paymentAmounts_all = new List<paymentAmounts>();
            //List<paymentAmounts> paymentAmounts = new List<paymentAmounts>();

            var fawryResult = new electricityEfinance();

            try
            {
                var result = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, int.Parse(CenterID));
                Boolean ServActive = Convert.ToBoolean(DB.ExecuteScalar(ConnectionString2, "GetEfinanceServicesStatues", ServId, service_id));
                if ((!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"])) || (!ServActive))

                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.Account_number = account_number;

                }
                else
                {



                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                    decimal added_money;
                    //if (Validates.Authenticate(model.Usernm, Password, CenterID, out UserId))
                    //{


                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetailsCustom(DenominationId);

                    if (DenominationId != 0)
                    {
                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);

                        //string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];
                        //if (isBeeService == "1" && service_id != "99019")
                        if (service_id == "99021")
                            Efinance_Inquiry_Result(model, request_id);
                        else if (DS.Partner == 6)
                            //   BeeElectricityInquiry(request_id, account_number, int.Parse(model.service_id));
                            fawryResult = FawryFees(request_id_inquiry, account_number, int.Parse(service_id));

                        else
                            MasarySwitchInquiry(request_id, account_number, int.Parse(model.service_id));
                        //BeeElectricityInquiry(request_id, account_number, int.Parse(model.service_id));
                        //else
                        //    Efinance_Inquiry_Result(model, request_id);

                        //DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));


                        //paymentAmounts_ = myDataSet_electricity.Tables[0].Rows[0]["paymentAmounts"].ToString();

                        //paymentAmounts_all = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_.ToString());

                        Char delimiter = ',';
                        String[] sequences_value = sequences.Split(delimiter);


                        //foreach (var seq_val in sequences_value)
                        //{
                        //    paymentAmounts myItem = paymentAmounts_all.Where(d => d.sequence == seq_val).FirstOrDefault();



                        //    if (myItem != null)
                        //    {
                        //        paymentAmounts.Add(myItem);
                        //    }

                        //}

                        //Integeration.Instance.DenominationID = DenominationId;
                        //Integeration.Instance.GetPSC(PSC, DenominationId);
                        ////PSC[0] = "http://164.160.104.66:7001/Electricity/rest/electricityService/";
                        //var baseAddress = PSC[0] + "calculateFees";

                        //var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        //http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                        //http.ContentType = "application/json";
                        //http.Method = "POST";
                        //http.Timeout = int.Parse(PSC[1]);

                        //using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        //{
                        //    string json = new JavaScriptSerializer().Serialize(new
                        //    {

                        //        billingAcccount = account_number,
                        //        transactionId = request_id,
                        //        billerId = service_id,
                        //        billRecId = billRecId,
                        //        paymentAmounts

                        //    });

                        //    streamWriter.Write(json);
                        //}

                        //HttpStatusCode statusCode;


                        //var httpResponse = (HttpWebResponse)http.GetResponse();
                        //statusCode = httpResponse.StatusCode;
                        //using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        //{
                        //    result = streamReader.ReadToEnd();
                        //    if (statusCode.ToString() == "OK")
                        //    {
                        //        JObject o = JObject.Parse(result);
                        //        List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());
                        //        paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());
                        //        DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                        //        object sumObject;
                        //        object sumObject_cnt;
                        //        sumObject = paymentAmounts.Sum(item => double.Parse(item.amount));
                        //        sumObject_cnt = paymentAmounts.Count;
                        //         log_in.Amount = sumObject.ToString();
                        //decimal efinance_amount = 0;

                        //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(sumObject.ToString())).ToString();
                        //        DB_Fee.GetFees(DenominationId, decimal.Parse(log_in.Amount), int.Parse(CenterID), out added_money);



                        //foreach (var item in feesAmounts)
                        //{
                        //    efinance_amount = decimal.Parse(item.amount);
                        //    log_in.AddedMoney = (added_money + efinance_amount).ToString();
                        //}

                        //log_in.Total_Amount = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();

                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = CenterID.ToString();

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                        //log_in.Account_number = account_number;
                        //log_in.Request_id_inquiry = request_id.ToString();
                        //log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();
                        log_in.AddedTime = DateTime.Now.ToString();
                        //log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                        //log_in.Bill_Number_val = Bill_Number_val;
                        //log_in.Due_Date = "";
                        //log_in.AccountName = AccountName;
                        //log_in.billingAccount = billingAccount;
                        //log_in.Address = Address;
                        //log_in.Bills_Count = sumObject_cnt.ToString();
                        //log_in.Bill_Number = Bill_Number_val;
                        //log_in.Default_Amount = sumObject.ToString();
                        //log_in.EFinance_Fees = efinance_amount.ToString();
                        //log_in.Ref_Info = paymentRefInfo;
                        log_in.Request_id_inquiry = request_id.ToString() + "|" + log_in.Request_id_inquiry;
                        //log_in.Invoices = paymentAmounts.ToList();

                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',Address='" + log_in.Address + "',amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + DtMsg.Rows[0][0].ToString() + "',paymentAmounts='" + log_in.Amount + "',feesAmounts='" + log_in.AddedMoney + "' where Id='" + request_id + "'");


                        //foreach (paymentAmounts obj in paymentAmounts)
                        //{

                        //    obj.shortDescAR = obj.shortDescAR.Replace("المبلغ المستحق عن ", string.Empty);
                        //}


                        //log_in.Invoices = paymentAmounts.ToList();


                        //}
                        //else
                        //{
                        //DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        //log_in.Account_number = account_number;

                        //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result.ToString() + "' where Id='" + request_id + "'");

                        //}

                        //}
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        log_in.Account_number = account_number;
                    }
                    //}

                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة  !";
                    //    log_in.Code = "-203";
                    //    log_in.Account_number = account_number;
                    //}

                }

            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

            }
            log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + log_in.Message + "' where Id='" + request_id + "'");
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

            return log_in;

        }

        private electricityEfinance FawryFees(string request_id, string accountNumber, int serviceID)
        {
            try
            {
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", serviceID).ToString());

                DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", request_id);

                var billingAccount = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["account_number"]);
                var Amount = Convert.ToDecimal(myDataSet_electricity.Tables[0].Rows[0]["amount"].ToString());
                var Amount_val = Amount.ToString();
                var originalAmount = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["paymentAmounts"]);
                var fees = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["feesAmounts"]);
                var asyncRequestId = Convert.ToString(myDataSet_electricity.Tables[0].Rows[0]["billRecId"]);

                log_in = new electricityEfinance();
                log_in.Account_number = accountNumber;
                log_in.Due_Date = string.Empty;
                log_in.Bill_Number = string.Empty;
                log_in.Bills_Count = "1";
                log_in.EPay_Bill_Record_ID = asyncRequestId;
                log_in.Bill_Number_val = string.Empty;
                log_in.Ref_Info = accountNumber;
                log_in.Default_Amount = originalAmount != null ? originalAmount.ToString() : null;
                log_in.EFinance_Fees = fees.ToString();
                log_in.Request_id_inquiry = request_id.ToString();
                log_in.Code = "200";
                log_in.Message = "عمليه ناجحه";
                log_in.Amount = log_in.Default_Amount;
                log_in.AddedMoney = fees.ToString();
                var total = Math.Round(decimal.Parse(originalAmount) + decimal.Parse(fees.ToString()), 3);
                log_in.Total_Amount = total.ToString();
                log_in.totalWithAddedMoney = log_in.Total_Amount;
                log_in.AddedTime = DateTime.Now.ToString();
                log_in.billingAccount = accountNumber;
                var Invoices = new List<paymentAmounts>();
                Invoices.Add(new paymentAmounts()
                {
                    amount = log_in.Amount,
                    currentCode = "818",
                    // minAmount = inquiryResponse.data?.min_amount.ToString(),
                    shortDescEN = DateTime.Now.ToShortDateString(),
                    shortDescAR = DateTime.Now.ToShortDateString(),
                    paymentMode = "RANGE",
                    sequence = log_in.Bills_Count
                });
                log_in.Invoices = Invoices;


            }

            catch (System.Exception ex)
            {
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + ex.Message.ToString() + "' where Id='" + request_id + "'");
            }
            return log_in;

        }

        private electricityEfinance BeeElectricityInquiry(int request_id, string accountNumber, int serviceID)
        {
            try
            {
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", serviceID).ToString());


                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Bee/ElectricityInquiry?AccountNumber={0}&ServiceId={1}", accountNumber, newServiceID);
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
                    TransactionInqueryRequestOutputDTO inquiryResponse = JsonConvert.DeserializeObject<TransactionInqueryRequestOutputDTO>(response);
                    decimal Fees = GetServiceCharge(newServiceID, inquiryResponse.data.amount);

                    log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);

                    log_in = new electricityEfinance();
                    log_in.Account_number = accountNumber;
                    log_in.AccountName = inquiryResponse.data?.info_text.Split('\n')[0];
                    log_in.Address = inquiryResponse.data?.info_text.Split('\n')[0];
                    log_in.Due_Date = string.Empty;
                    log_in.Bill_Number = string.Empty;       //
                    log_in.Bills_Count = "1";// inquiryResponse.data?.info_text.Split(@"\n")[0];       //
                    log_in.EPay_Bill_Record_ID = "";       //
                    log_in.Bill_Number_val = string.Empty;       //
                    log_in.Ref_Info = accountNumber;       //
                    log_in.Default_Amount = inquiryResponse.data?.amount != null ? inquiryResponse.data?.amount.ToString() : null;
                    log_in.EFinance_Fees = Fees.ToString(); //
                    log_in.Request_id_inquiry = request_id.ToString();
                    log_in.Code = inquiryResponse.data?.status == 2 || inquiryResponse.data?.status == 1 ? "200" : "-1";
                    log_in.Message = log_in.Code == "200" ? "عمليه ناجحه" : inquiryResponse.data?.info_text;
                    log_in.Amount = log_in.Default_Amount;
                    log_in.AddedMoney = Fees.ToString();//
                    var total = Math.Round(decimal.Parse((inquiryResponse.data?.amount + double.Parse(Fees.ToString())).ToString()), 3);
                    log_in.Total_Amount = total.ToString();
                    log_in.totalWithAddedMoney = log_in.Total_Amount;
                    log_in.AddedTime = DateTime.Now.ToString();
                    log_in.billingAccount = accountNumber;
                    log_in.TransactionId = inquiryResponse.data.transaction_id;
                    log_in.Request_id_inquiry = inquiryResponse.data.transaction_id;
                    log_in.Request_id_payment = inquiryResponse.data.transaction_id;
                    var Invoices = new List<paymentAmounts>();
                    Invoices.Add(new paymentAmounts()
                    {
                        amount = log_in.Amount,
                        currentCode = "818",
                        minAmount = inquiryResponse.data?.min_amount.ToString(),
                        shortDescEN = DateTime.Now.ToShortDateString(),
                        shortDescAR = DateTime.Now.ToShortDateString(),
                        paymentMode = "RANGE",
                        sequence = log_in.Bills_Count
                    });
                    log_in.Invoices = Invoices;

                }
            }

            catch (System.Exception ex)
            {
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + ex.Message.ToString() + "' where Id='" + request_id + "'");
            }
            return log_in;
        }
        public static decimal GetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {

                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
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

        private InquiryResponse MasarySwitchInquiry(int request_id, string accountNumber, int serviceId)
        {
            int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewMasaryServiceID", serviceId).ToString());

            string responseString = "", baseAddress = "";
            InquiryResponse inquiryResponse = null;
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
                topupRequest.serviceId = newServiceID;// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = accountNumber.ToString();
                topupRequest.parameterInput2 = string.Empty;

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
                    var response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                    string amount = "";
                    string infoText = response.InfoText;
                    string pattern = @"القيمة المستحقة للفاتورة (\d+(\.\d+)?)";
                    Match match = Regex.Match(infoText, pattern);
                    amount = match.Groups[1].Value;
                    var amountValue = decimal.Parse(amount);

                    decimal Fees = MasaryGetServiceCharge(newServiceID, double.Parse(amount));

                    log_in = new electricityEfinance();
                    log_in.Account_number = accountNumber;
                    log_in.AccountName = response.InfoText.Split('\n')[0];
                    log_in.Address = response.InfoText.Split('\n')[0];
                    log_in.Due_Date = string.Empty;
                    log_in.Bill_Number = string.Empty;       //
                    log_in.Bills_Count = "1";// inquiryResponse.data?.info_text.Split(@"\n")[0];       //
                    log_in.EPay_Bill_Record_ID = "";       //
                    log_in.Bill_Number_val = string.Empty;       //
                    log_in.Ref_Info = accountNumber;       //
                    log_in.Default_Amount = amount;
                    log_in.EFinance_Fees = Fees.ToString(); //
                    log_in.Request_id_inquiry = request_id.ToString();
                    log_in.Code = response.success && (response.StatusText == "ناجح" || response.StatusText?.ToLower() == "success" || response.StatusText == "IN_PROGRESS"
                        || response.StatusText?.ToLower() == "new") ? "200" : "-1";
                    log_in.Message = log_in.Code == "200" ? "عمليه ناجحه" : response.InfoText;
                    log_in.Amount = log_in.Default_Amount;
                    log_in.AddedMoney = Fees.ToString();//
                    var total = Math.Round((amountValue + Fees), 3);
                    log_in.Total_Amount = total.ToString();
                    log_in.totalWithAddedMoney = log_in.Total_Amount;
                    log_in.AddedTime = DateTime.Now.ToString();
                    log_in.billingAccount = accountNumber;
                    log_in.TransactionId = response.inquiry_transaction_id;
                    log_in.Request_id_inquiry = response.inquiry_transaction_id;
                    log_in.Request_id_payment = response.inquiry_transaction_id;
                    var Invoices = new List<paymentAmounts>();
                    Invoices.Add(new paymentAmounts()
                    {
                        amount = log_in.Amount,
                        currentCode = "818",
                        minAmount = log_in.Amount,
                        shortDescEN = DateTime.Now.ToShortDateString(),
                        shortDescAR = DateTime.Now.ToShortDateString(),
                        paymentMode = "RANGE",
                        sequence = log_in.Bills_Count
                    });
                    log_in.Invoices = Invoices;

                    return inquiryResponse;
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return inquiryResponse;
        }
        public static decimal MasaryGetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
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

        private electricityEfinance Efinance_Inquiry_Result(Efinance_model Model, int request_id)
        {
            try
            {
                Model.service_id = Model.service_id == "99008" ? "99007" : Model.service_id;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenElectricity/EfinanceElectricityInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(Model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);
                }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, "ar");
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + ex.Message.ToString() + "' where Id='" + request_id + "'");
            }
            return log_in;
        }
    }
}
