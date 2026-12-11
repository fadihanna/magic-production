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
using System.Text.RegularExpressions;
using MomknServices.Constants;
using MomknServices.IntegerationLayer;

namespace MomknServices.Controllers
{
    public class UniversityInquiryController : ApiController
    {
        DataTable DtMsg;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 142, DenominationId = 0, UserId = 0, MinSequence;
        string[] PSC = new string[4];

        universityEfinance log_in = new universityEfinance();




        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                            account_number, userid,
                                                                         Convert.ToString(serv_id), 22, DBNull.Value, ServId));

            return req_id;
        }

        private BeeInquiryResponse BeeElectricityInquiry(int serviceID, string accountNumber)
        {
            BeeInquiryResponse topUpResponse = new BeeInquiryResponse();
            try
            {
                //in momkn 99007 is the service id 
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", serviceID).ToString());

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenEducation/BeeUniversityInquiry?serviceID={0}&billingAccount={1}", newServiceID, accountNumber);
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
                    topUpResponse = new JavaScriptSerializer().Deserialize<BeeInquiryResponse>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return topUpResponse;
        }
        private universityEfinance University_EfinanceInquiry(string account_number, string service_id, string Language = "ar")
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenEducation/Inquiry?account_number={0}&service_id={1}", account_number, service_id);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();///"{\n \"Account_number\":\"1211120060100348\",\n \"AccountName\":\"NotAvailable\",\n \"collageName\":\"كلية التربية أسوان\",\n \"educationYear\":\"الفرقة الثالثة\",\n \"Bill_Number\":\"142096-33\",\n \"Bills_Count\":\"1\",\n \"EPay_Bill_Record_ID\":\"43f4fba8-60fe4475-84d8-fba9fff94951\",\n \"Bill_Number_val\":\"142096-33\",\n \"Default_Amount\":\"91.75\",\n \"EFinance_Fees\":\"123.45\",\n \"Request_id_inquiry\":\"225334635\",\n \"Ref_Info\":\"\",\n \"Code\":\"200\",\n \"Message\":\"Success\",\n \"Amount\":\"91.75\",\n \"AddedMoney\":\"123.45\",\n \"Total_Amount\":\"215.20\",\n \"Request_id_payment\": null,\n \"Invoice_num\": null,\n \"UserId\":\"190\",\n \"CenterID\":\"100\",\n \"totalWithAddedMoney\":\"215.20\",\n \"AddedTime\":\"8/19/2017 6:03:06\",\n \"BalanceNow\":\"2418.13\",\n \"billingAccount\":\"12111200601003\",\n \"Invoices\": [\n    {\n     \"amount\":\"91.75\",\n     \"currentCode\":\"818\",\n     \"minAmount\":\"91.75\",\n     \"paymentMode\":\"RANGE\",\n     \"sequence\":\"1\",\n     \"shortDescAR\":\" دراسية مصروفات\",\n     \"shortDescEN\":\"College fees\"\n    }\n  ]\n}\n";// 
                    log_in = new JavaScriptSerializer().Deserialize<universityEfinance>(response);
                }
            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return log_in;
        }

        [HttpPost]
        [Tokenization]
        public universityEfinance UniversityInquiry([FromBody] Efinance_model model)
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

            int request_id = 0;

            string paymentAmounts_ = "";
            List<paymentAmounts> paymentAmounts_all = new List<paymentAmounts>();

            List<paymentAmounts> paymentAmounts = new List<paymentAmounts>();

            try
            {
                var result = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, int.Parse(CenterID));

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.Account_number = account_number;

                }
                else
                {



                    decimal added_money = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString());

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);

                        var inquiryResponseString = DB_Log.GetLog(int.Parse(model.request_id_inquiry), ((int)LogTypeID.MyResponseInquire));
                        log_in = JsonConvert.DeserializeObject<universityEfinance>(inquiryResponseString);

                        if (log_in.Code == "200")
                        {
                            decimal customFees = 5m;
                            if (service_id == "645")
                                customFees = decimal.Parse(log_in.Amount) * 0.0228m;
                            else if (service_id == "99927" || service_id == "99926" || service_id == "11221" || service_id == "11365" || service_id == "11366") // efinance api fees RABENA YOSTOR 
                            {
                                customFees = decimal.Parse(log_in.AddedMoney);
                            }
                            else if (service_id == "11523")
                            {
                                customFees = decimal.Parse(log_in.Amount) * 0.0228M;
                            }
                            else // efinance
                            {
                                if (decimal.Parse(log_in.Amount) > 10000M)
                                {
                                    customFees = decimal.Parse(log_in.Amount) * 0.01M;

                                    if (customFees > 110M)
                                    {
                                        customFees = 110M;
                                    }
                                }
                                else
                                {
                                    customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.University, decimal.Parse(log_in.Amount));
                                    //customFees = decimal.Parse(log_in.AddedMoney);
                                }
                            }
                            log_in.AddedMoney = customFees.ToString();
                            var totalAmount = decimal.Parse(log_in.Amount) + customFees;
                            log_in.Total_Amount = log_in.totalWithAddedMoney = totalAmount.ToString();

                            log_in.UserId = UserId.ToString();
                            log_in.CenterID = CenterID.ToString();

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                            log_in.Request_id_inquiry = request_id.ToString() + "|" + log_in.Request_id_inquiry;
                            log_in.AddedTime = DateTime.Now.ToString();
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + DtMsg.Rows[0][0].ToString() + "',paymentAmounts='" + log_in.Amount + "',feesAmounts='" + log_in.AddedMoney + "' where Id='" + request_id + "'");
                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            log_in.Account_number = account_number;

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + ",Provider_Response='" + result.ToString() + "',ServicesId='" + ServId + "'where Id='" + request_id + "'");

                        }

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        log_in.Account_number = account_number;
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

                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);

                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }


                log_in.Account_number = account_number;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + e.Message + "' where Id='" + request_id + "'");


            }
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            return log_in;

        }

    }
}
