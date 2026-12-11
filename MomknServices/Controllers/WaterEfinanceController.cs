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
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;

namespace MomknServices.Controllers
{
    public class WaterEfinanceController : ApiController
    {
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 204, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        electricityEfinance log_in = new electricityEfinance();
        electricityEfinance fawryResult = null;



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

        public electricityEfinance WaterEfinance([FromBody] Efinance_model model)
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
            int request_id = 0;
            Account_info = get_account_info(request_id_inquiry);
            string paymentAmounts_ = "";
            //List<paymentAmounts> paymentAmounts_all = new List<paymentAmounts>();
            //List<paymentAmounts> paymentAmounts = new List<paymentAmounts>();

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

                    //if (Validates.Authenticate(Usernm, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, service_id));
                     Denomination D = DB_Denomination.GetDenominationsDetailsCustom(DenominationId);
                    if (DenominationId != 0)
                    {


                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);

                        string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];
                        if (D.Partner == 6) // fawry sharqya water
                        {
                            fawryResult = FawryInquiry(request_id, account_number, D.NameAr);
                        }
                        else if(service_id == "99040" || service_id == "99045")
                        {
                            Efinance_Inquiry_Result(model, request_id);
                        }
                        else if (isBeeService == "1" && service_id != "99045")
                        {
                            Bee_Inquiry_Result(account_number, service_id);
                        }
                        else
                        {
                            Efinance_Inquiry_Result(model, request_id);
                        }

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
                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                        //foreach (paymentAmounts obj in paymentAmounts)
                        //{

                        //    obj.shortDescAR = obj.shortDescAR.Replace("المبلغ المستحق عن ", string.Empty);



                        //}



                        //log_in.Invoices = paymentAmounts.ToList();


                        //}
                        //else
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        //    log_in.Account_number = account_number;

                        //    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result.ToString() + "' where Id='" + request_id + "'");



                        //}

                        //}
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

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
                log_in.Account_number = account_number;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + DtMsg.Rows[0][1].ToString() + "' where Id='" + request_id + "'");


            }
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            return log_in;

        }

        private electricityEfinance FawryInquiry(int request_id, string accountNumber, string serviceID)
        {
            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();
            string response = "";
            string message = string.Empty;
            try
            {
                //int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", serviceID).ToString());
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                HttpStatusCode statusCode;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestID,
                    billingAcct = accountNumber,
                    billertypeCode = serviceID,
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
                        message = fawryRes?.Response?.PresSvcRs?.Status?.StatusDesc?.ToString();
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
                            shortDescEN = "مدفوعات شركة المياة",
                            shortDescAR = "Water Payment",
                            paymentMode = "RANGE",
                            sequence = log_in.Bills_Count
                        });
                        log_in.Invoices = Invoices;

                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(message))
                        {
                            log_in.Code = "-1";
                            log_in.Message = message;
                        }
                        else
                        {
                            log_in.Code = "-1";
                            log_in.Message = "عمليه فاشلة";
                        }
                    }

                }
            }
            catch (System.Exception ex)
            {
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + ex.Message.ToString() + "' where Id='" + request_id + "'");
            }
            return log_in;

        }


        private electricityEfinance Bee_Inquiry_Result(string account_number, string service_id)
        {
            try
            {
                //in momkn 99007 is the service id 
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", service_id).ToString());


                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/BeeWater/WaterInquiry?AccountNumber={0}&ServiceId={1}&requestId={2}", account_number, newServiceID, string.Empty);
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
                    var fees = GetServiceCharge(int.Parse(service_id), inquiryResponse.data.amount);
                    log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);

                    log_in.Account_number = account_number;
                    log_in.AccountName = string.Empty;
                    log_in.Address = string.Empty;
                    log_in.Due_Date = string.Empty;
                    log_in.Bill_Number = inquiryResponse.data?.transaction_id;       //
                    log_in.Bills_Count = "1";// inquiryResponse.data?.info_text.Split(@"\n")[0];       //
                    log_in.EPay_Bill_Record_ID = "";       //
                    log_in.Bill_Number_val = inquiryResponse.data?.transaction_id;       //
                    log_in.Ref_Info = account_number;       //
                    log_in.Default_Amount = inquiryResponse.data?.amount != null ? inquiryResponse.data?.amount.ToString() : null;
                    log_in.EFinance_Fees = fees.ToString(); //
                    log_in.Code = inquiryResponse.data?.status == 2 || inquiryResponse.data?.status == 1 ? "200" : "-1";
                    log_in.Message = log_in.Code == "200" ? "عمليه ناجحه" : inquiryResponse.data?.info_text;
                    log_in.Amount = log_in.Default_Amount;
                    log_in.AddedMoney = fees.ToString();//
                    var total = Math.Round(decimal.Parse((inquiryResponse.data?.amount + double.Parse(fees.ToString())).ToString()), 3);

                    log_in.Total_Amount = total.ToString();
                    log_in.totalWithAddedMoney = log_in.Total_Amount;
                    log_in.AddedTime = DateTime.Now.ToString();
                    log_in.billingAccount = account_number;
                    log_in.Request_id_inquiry = inquiryResponse.data.transaction_id;
                    log_in.Request_id_payment = inquiryResponse.data.transaction_id;
                    var Invoices = new List<paymentAmounts>();
                    Invoices.Add(new paymentAmounts()
                    {
                        amount = log_in.Amount,
                        currentCode = "818",
                        minAmount = inquiryResponse.data?.min_amount.ToString(),
                        shortDescEN = "مدفوعات شركة المياة",
                        shortDescAR = "Water Payment",
                        paymentMode = "RANGE",
                        sequence = log_in.Bills_Count
                    });
                    log_in.Invoices = Invoices;
                    //log_in = new JavaScriptSerializer().Deserialize<electricityEfinance>(response);
                    //string result = response.Content.ReadAsStringAsync().Result;
                }
            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return log_in;
        }
        private electricityEfinance Efinance_Inquiry_Result(Efinance_model Model, int request_id)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenWater/EfinanceWaterInquiry");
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
    }
}
