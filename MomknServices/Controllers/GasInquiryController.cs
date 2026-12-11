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

namespace MomknServices.Controllers
{
    public class GasInquiryController : ApiController
    {
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 206, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        electricityEfinance log_in = new electricityEfinance();
        DenominationServiceProvider DS;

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
        public electricityEfinance GasInquiry(/*String UserName, string Password, string CenterID,*/ string account_number, string service_id, string meter_reading, string Language = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            int request_id = 0;
            customerInfoSubscriptionChannels customerInfo_list = new customerInfoSubscriptionChannels();

            try
            {
                //var result = "";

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
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);

                        //Integeration.Instance.DenominationID = DenominationId;
                        //Integeration.Instance.GetPSC(PSC, DenominationId);

                        ////PSC[0]= "http://164.160.104.66:7001/EfinanceServices/rest/services/";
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
                        //        billerId = service_id.ToString(),
                        //        meterReading = meter_reading

                        //    });

                        //    streamWriter.Write(json);
                        //}

                        //HttpStatusCode statusCode;


                        //var httpResponse = (HttpWebResponse)http.GetResponse();
                        //statusCode = httpResponse.StatusCode;
                        //using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        //{
                        //    result = streamReader.ReadToEnd();

                        Gas_Inquiry_Result(account_number, service_id, meter_reading, request_id);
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
                            //    log_in.AddedMoney = (decimal.Parse(added_money.ToString()) + efinance_amount).ToString();

                            //}




                            //log_in.Total_Amount = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();

                            log_in.UserId = UserId.ToString();
                            log_in.CenterID = LoginedUser.AccountID.ToString();

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                            //log_in.Account_number = account_number;
                            //log_in.billingAccount = o["billingAccount"].ToString();
                            //log_in.Request_id_inquiry = request_id.ToString();
                            //log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();
                            //log_in.AddedTime = DateTime.Now.ToString();
                            //log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                            //log_in.Bill_Number_val = o["billNumber"].ToString();
                            log_in.Due_Date = "";
                            //log_in.AccountName = customerInfo_list.custmerName;
                            //log_in.Address = customerInfo_list.address;
                            //log_in.Bills_Count = sumObject_cnt.ToString();
                            //log_in.Bill_Number = o["billNumber"].ToString();
                            //log_in.Default_Amount = sumObject.ToString();
                            //log_in.EFinance_Fees = efinance_amount.ToString();
                            //log_in.Ref_Info = o["paymentRefInfo"].ToString();



                            //log_in.Invoices = paymentAmounts.ToList();

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',Address='" + log_in.Address + "',amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + log_in.Code + "',paymentAmounts='" + log_in.Amount + "',feesAmounts='" + log_in.AddedMoney + "' where Id='" + request_id + "'");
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

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + new JavaScriptSerializer().Serialize(log_in) + "' where Id='" + request_id + "'");

                        }
                    }
                    //}
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                        log_in.Account_number = account_number;
                    }

                    //}

                    //  else
                    //  {
                    //      log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //      log_in.Code = "-203";
                    //      log_in.Account_number = account_number;
                    //  }

                }

            }
            catch (Exception e)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                DB.ExecuteNonQuery(ConnectionString2, "electricity_update", e.Message, request_id).ToString();
            }
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            return log_in;
        }

        private electricityEfinance Gas_Inquiry_Result(string account_number, string service_id, string meter_reading, int request_id, string Language = "")
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenGas/GasInquiry?account_number={0}&service_id={1}&meterReading={2}", account_number, service_id, meter_reading);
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

            catch (WebException e)
            {
                string Message = "";
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        if (response != null)
                        {
                            HttpWebResponse httpResponse = (HttpWebResponse)response;
                            using (var streamReader = new StreamReader(response.GetResponseStream()))
                                Message = streamReader.ReadToEnd();
                            if (httpResponse.StatusCode.ToString() == "InternalServerError")
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, Language);

                        }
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
            return log_in;
        }
    }
}
