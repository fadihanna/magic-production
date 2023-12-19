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
using MomknServices.Classes;
using System.Web.Script.Serialization;
using System.Web;
using MomknServices.DBLayer;
using System.Configuration;

namespace MomknServices.Controllers
{
    public class Water_EfinanceController : ApiController
    {
        DataTable DtMsg;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 204, DenominationId = 0, UserId = 0;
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
        public electricityEfinance Water_Efinance(/*String UserName, string Password, string CenterID,*/ string account_number, string service_id, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            int request_id = 0;
            //customerInfoSubscriptionChannels customerInfo_list = new customerInfoSubscriptionChannels();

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



                    //decimal added_money = decimal.Parse( DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString());

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));
                    if (DenominationId != 0)
                    {
                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);

                        //Integeration.Instance.DenominationID = DenominationId;
                        //Integeration.Instance.GetPSC(PSC, DenominationId);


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

                        string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];
                        if (isBeeService == "1" && service_id != "99045")
                            Bee_Inquiry_Result(account_number, service_id);
                        else
                            Water_Efinance_Inquiry_Result(account_number, service_id);

                        DB.ExecuteNonQuery(ConnectionString2, "electricity_update", new JavaScriptSerializer().Serialize(log_in), request_id).ToString();

                        if (log_in.Code == "200")
                        {
                            //JObject o = JObject.Parse(result);

                            //if (!String.IsNullOrEmpty(o["customerInfo"].ToString()))
                            //    customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfoSubscriptionChannels>(o["customerInfo"].ToString());

                            //List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());
                            //List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());



                            ////DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                            //object sumObject;
                            //object sumObject_cnt;
                            //sumObject = paymentAmounts.Sum(item => double.Parse(item.amount));
                            //sumObject_cnt = paymentAmounts.Count;
                            //log_in.Amount = sumObject.ToString();
                            //decimal efinance_amount = 0;

                            //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(sumObject.ToString())).ToString();
                            //DB_Fee.GetFees(DenominationId, decimal.Parse(sumObject.ToString()), int.Parse(LoginedUser.AccountID), out added_money);

                            //foreach (var item in feesAmounts)
                            //{
                            //    efinance_amount = decimal.Parse(item.amount);
                            //    log_in.AddedMoney = (added_money + efinance_amount).ToString();

                            //}




                            //log_in.Total_Amount = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();

                            log_in.UserId = UserId.ToString();
                            log_in.CenterID = LoginedUser.AccountID.ToString();

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                            log_in.Account_number = account_number;
                            //log_in.billingAccount = o["billingAccount"].ToString();
                            //log_in.Request_id_inquiry = request_id.ToString();
                            //log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();
                            log_in.AddedTime = DateTime.Now.ToString();
                            //log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                            //log_in.Bill_Number_val = o["billNumber"].ToString();
                            //log_in.Due_Date = "";
                            log_in.AccountName = log_in.Address;
                            //log_in.Address = customerInfo_list.address;
                            //log_in.Bills_Count = sumObject_cnt.ToString();
                            //log_in.Bill_Number = o["billNumber"].ToString();
                            //log_in.Default_Amount = sumObject.ToString();
                            //log_in.EFinance_Fees = efinance_amount.ToString();
                            //log_in.Ref_Info = o["paymentRefInfo"].ToString();



                            //log_in.Invoices = paymentAmounts.ToList();

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',Address='" + log_in.Address + "',amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + log_in.Code + "',paymentAmounts='" + log_in.Default_Amount + "',feesAmounts='" + log_in.AddedMoney + "' where Id='" + request_id + "'");
                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                            //foreach (paymentAmounts obj in paymentAmounts)
                            //{

                            //    obj.shortDescAR = obj.shortDescAR.Replace("المبلغ المستحق عن ", string.Empty);


                            //}


                            //log_in.Invoices = paymentAmounts.ToList();


                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                            log_in.Account_number = account_number;

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + result.ToString() + "' where Id='" + request_id + "'");

                        }

                        //    }
                        //}
                        //else
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        //    log_in.Account_number = account_number;
                        //}

                        //}

                        //  else
                        //  {
                        //      log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                        //      log_in.Code = "-203";
                        //      log_in.Account_number = account_number;
                        //  }

                    }

                }


            }
            catch (WebException e)
            {

                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        if (!string.IsNullOrEmpty(httpResponse.StatusCode.ToString()))
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                }
                DB.ExecuteNonQuery(ConnectionString2, "electricity_update", e.Message, request_id).ToString();


            }
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            return log_in;

        }

        private electricityEfinance Bee_Inquiry_Result(string account_number, string service_id)
        {
            try
            {
                //in momkn 99007 is the service id 
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", service_id).ToString());


                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/BeeWater/WaterInquiry?AccountNumber={0}&ServiceId={1}&requestId={2}", account_number, newServiceID, string.Empty);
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
        private electricityEfinance Water_Efinance_Inquiry_Result(string account_number, string service_id)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/MomkenWater/WaterInquiry?account_number={0}&service_id={1}", account_number, service_id);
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
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return log_in;
        }
        public static decimal GetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/GetServiceCharge";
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
