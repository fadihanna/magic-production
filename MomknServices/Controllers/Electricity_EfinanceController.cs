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
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;

namespace MomknServices.Controllers
{
    public class Electricity_EfinanceController : ApiController
    {
        DataTable DtMsg;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 140, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];

        electricityEfinance log_in = new electricityEfinance();




        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                         serv_id).ToString());

            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set ServicesId='" + ServId + "',transactions_types_id=19 where Id='" + req_id + "'");
            return req_id;
        }




        [HttpGet]
        [Tokenization]

        public electricityEfinance Electricity_Efinance(/*String UserName, string Password, string CenterID,*/ string account_number, string service_id, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);
            int request_id = 0;

            decimal totalAmount = 0;
            string accName = string.Empty;
            string address = string.Empty;
            string code = string.Empty;
            string amt = string.Empty;
            string addMon = string.Empty;

            electricityEfinance fawryResult = null;

            try
            {
                var result = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);
                Boolean ServActive = Convert.ToBoolean(DB.ExecuteScalar(ConnectionString2, "GetEfinanceServicesStatues", ServId, service_id));
                if ((!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"])) || (!ServActive))

                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Account_number = account_number;

                }
                else
                {

                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                    decimal added_money = 0;

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetailsCustom(DenominationId);
                    bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));

                    if (DenominationId != 0 && valid3)
                    {
                        //DB_Fee.GetFees(DenominationId, 0, int.Parse(LoginedUser.AccountID), out added_money);


                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);

                        //string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];
                        //if (isBeeService == "1" && service_id != "99019")
                        if (service_id == "99021")
                        {
                            Electricity_Efinance_Inquiry_Result(request_id, account_number, int.Parse(service_id));

                            string rawValue = log_in.AddedMoney;
                            string cleanedValue = rawValue.Replace("EGP", "").Trim();

                            // الحل: نعرف المتغير result2 بره
                            decimal result2;
                            decimal added_money2 = decimal.TryParse(cleanedValue, out result2) ? result2 : 0;

                            log_in.AddedMoney = added_money2.ToString();
                        }
                        else if (DS.Partner == 6)
                        {
                            fawryResult = FawryInquiry(request_id, account_number, int.Parse(service_id), DS.NameAr);
                        }
                        else
                        {
                            MasarySwitchInquiry(request_id, account_number, int.Parse(service_id));
                        }


                        added_money = !string.IsNullOrEmpty(log_in.AddedMoney) ? decimal.Parse(log_in.AddedMoney) : 0;
                        //Integeration.Instance.DenominationID = DenominationId;
                        //Integeration.Instance.GetPSC(PSC, DenominationId);
                        //PSC[0] = "http://164.160.104.66:7001/Electricity/rest/electricityService/";
                        //var baseAddress = PSC[0] + "inquireBills";

                        //var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        //http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                        //http.ContentType = "application/json";
                        //http.Method = "POST";
                        //http.Timeout = int.Parse(PSC[1]); 

                        //using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        //{
                        //    string json = new JavaScriptSerializer().Serialize(new
                        //    {

                        //        billingAcccount = account_number.ToString(),
                        //        transactionId = request_id.ToString(),
                        //        billerId = service_id.ToString()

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
                        //        customerInfo customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfo>(o["customerInfo"].ToString());
                        //        List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());
                        //        List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());



                        //        DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                        //        object sumObject;
                        //        object sumObject_cnt;
                        //        sumObject = paymentAmounts.Sum(item => double.Parse(item.amount));
                        //        sumObject_cnt = paymentAmounts.Count;
                        //        log_in.Amount = sumObject.ToString();
                        //        decimal efinance_amount = 0;

                        //        //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(sumObject.ToString())).ToString();
                        //        DB_Fee.GetFees(DenominationId, decimal.Parse(sumObject.ToString()), int.Parse(LoginedUser.AccountID), out added_money);

                        //        foreach (var item in feesAmounts)
                        //        {
                        //            efinance_amount = decimal.Parse(item.amount);
                        //            log_in.AddedMoney = (decimal.Parse(added_money.ToString()) + efinance_amount).ToString();

                        //        }




                        //        log_in.Total_Amount = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();

                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID.ToString();

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                        log_in.Account_number = account_number;
                        //log_in.billingAccount = o["billingAccount"].ToString();
                        //log_in.Request_id_inquiry = request_id.ToString();
                        log_in.Request_id_payment = request_id.ToString();
                        //log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();
                        log_in.AddedTime = DateTime.Now.ToString();
                        //log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                        //log_in.Bill_Number_val = o["billNumber"].ToString();
                        log_in.Due_Date = "";
                        //log_in.AccountName = customerInfo_list.arabicName;
                        //log_in.Address = customerInfo_list.address;
                        //log_in.Bills_Count = sumObject_cnt.ToString();
                        //log_in.Bill_Number = o["billNumber"].ToString();
                        //log_in.Default_Amount = sumObject.ToString();
                        //log_in.EFinance_Fees = efinance_amount.ToString();
                        //log_in.Ref_Info = o["paymentRefInfo"].ToString();



                        //log_in.Invoices = paymentAmounts.ToList();
                        if (fawryResult == null)
                        {
                            totalAmount = !string.IsNullOrEmpty(log_in.Total_Amount) ? decimal.Parse(log_in.Total_Amount) : 0;
                            accName = !string.IsNullOrEmpty(log_in.AccountName) ? log_in.AccountName : string.Empty;
                            address = !string.IsNullOrEmpty(log_in.Address) ? log_in.Address : string.Empty;
                            code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : string.Empty;
                            amt = !string.IsNullOrEmpty(log_in.Amount) ? log_in.Amount : string.Empty;
                            addMon = !string.IsNullOrEmpty(log_in.AddedMoney) ? log_in.AddedMoney : string.Empty;
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + accName + "',Address='" + address + "',amount='" + totalAmount + "',Code='" + log_in.Code + "',paymentAmounts='" + log_in.Amount + "',feesAmounts='" + addMon + "',RequestIdInquiry='" + log_in.Request_id_inquiry + "' where Id='" + request_id + "'");
                        }
                        else // fawry new 
                        {
                            totalAmount = !string.IsNullOrEmpty(log_in.Total_Amount) ? decimal.Parse(log_in.Total_Amount) : 0;
                            accName = !string.IsNullOrEmpty(log_in.TransactionId) ? log_in.AccountName : string.Empty;
                            // address = !string.IsNullOrEmpty(log_in.Ref_Info) ? log_in.Ref_Info : string.Empty; // billref
                            code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : string.Empty;
                            amt = !string.IsNullOrEmpty(log_in.Amount) ? log_in.Amount : string.Empty;
                            addMon = !string.IsNullOrEmpty(log_in.AddedMoney) ? log_in.AddedMoney : string.Empty;
                            string asyncRequestId = !string.IsNullOrEmpty(log_in.Address) ? log_in.Address : string.Empty;
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + accName + "', billRecId='" + log_in.EPay_Bill_Record_ID + "', account_number='" + account_number + "', Address='" + asyncRequestId + "',amount='" + totalAmount + "',Code='" + log_in.Code + "',paymentAmounts='" + log_in.Amount + "',feesAmounts='" + addMon + "',RequestIdInquiry='" + log_in.Request_id_inquiry + "' where Id='" + request_id + "'");
                        }
                        //foreach (paymentAmounts obj in paymentAmounts)
                        //{

                        //    obj.shortDescAR = obj.shortDescAR.Replace("المبلغ المستحق عن ", string.Empty);


                        //}


                        //log_in.Invoices = paymentAmounts.ToList();


                        //}
                        //else
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                        //    log_in.Account_number = account_number;

                        //    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result.ToString() + "' where Id='" + request_id + "'");

                        //}

                        //}
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        log_in.Account_number = account_number;
                    }
                    //}

                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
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
                        try
                        {
                            HttpWebResponse httpResponse = (HttpWebResponse)response;
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, Language);
                        }
                        catch
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                        }
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                }


                log_in.Account_number = account_number;

            }
            if (string.IsNullOrEmpty(log_in.Amount))
            {
                log_in.Amount = "0";
            }
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + code + "',Provider_Response='" + log_in.Message + "' where Id='" + request_id + "'");
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

            return log_in;

        }

        private electricityEfinance FawryInquiry(int request_id, string accountNumber, int serviceID, string billTypeCode)
        {
            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();
            string response = "";

            try
            {
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", serviceID).ToString());

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestID,
                    billingAcct = accountNumber,
                    billertypeCode = billTypeCode,
                    extraBillingAcct = ""
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput);
                    streamWriter.Write(json);
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();
                    MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                    fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);

                    if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                    {
                        var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                        var originalAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                        var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                        var extraBillingAcctKey = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey[0]?.Value?.ToString() ?? "";
                        var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();
                        var customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                        var minAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.PaymentRange.FirstOrDefault().Lower.ToString();
                        log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);

                        log_in = new electricityEfinance();
                        log_in.Account_number = accountNumber;
                        log_in.AccountName = customerName;
                        log_in.Address = asyncRequestId;
                        log_in.Due_Date = string.Empty;
                        log_in.Bill_Number = string.Empty;
                        log_in.Bills_Count = "1";
                        log_in.Bill_Number_val = string.Empty;
                        log_in.Ref_Info = billref;
                        log_in.Default_Amount = originalAmount;
                        log_in.EFinance_Fees = fees;
                        log_in.Request_id_inquiry = request_id.ToString();
                        log_in.Code = "200";
                        log_in.Message = "عمليه ناجحه";
                        log_in.Amount = log_in.Default_Amount;
                        log_in.AddedMoney = fees;
                        var total = decimal.Parse(originalAmount) + decimal.Parse(fees);
                        log_in.Total_Amount = total.ToString();
                        log_in.totalWithAddedMoney = log_in.Total_Amount;
                        log_in.AddedTime = DateTime.Now.ToString();
                        log_in.billingAccount = accountNumber;
                        log_in.TransactionId = asyncRequestId.ToString();
                        log_in.Request_id_payment = asyncRequestId.ToString();
                        log_in.EPay_Bill_Record_ID = billref.ToString();

                        var Invoices = new List<paymentAmounts>();
                        Invoices.Add(new paymentAmounts()
                        {
                            amount = log_in.Amount,
                            currentCode = "818",
                            minAmount = minAmount,
                            shortDescEN = DateTime.Now.ToShortDateString(),
                            shortDescAR = DateTime.Now.ToShortDateString(),
                            paymentMode = "RANGE",
                            sequence = log_in.Bills_Count
                        });
                        log_in.Invoices = Invoices;

                    }
                    else
                    {
                        log_in.Code = "-1";
                        log_in.Message = "عمليه فاشلة";
                    }
                }
            }
            catch (System.Exception ex)
            {
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + ex.Message.ToString() + "' where Id='" + request_id + "'");
            }
            return log_in;

        }

        private electricityEfinance Electricity_Efinance_Inquiry_Result(int request_id, string accountNumber, int serviceID)
        {
            try
            {
                //in momkn 99007 is the service id 
                serviceID = serviceID == 99008 ? 99007 : serviceID;

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenElectricity/ElectricityInquiry?AccountNumber={0}&ServiceId={1}", accountNumber, serviceID);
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
                    log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);
                }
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

