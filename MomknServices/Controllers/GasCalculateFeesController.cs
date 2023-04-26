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

namespace MomknServices.Controllers
{
    public class GasCalculateFeesController : ApiController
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

        public electricityEfinance GasCalculateFees([FromBody] Efinance_model model)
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
            List<paymentAmounts> paymentAmounts_all = new List<paymentAmounts>();
            List<paymentAmounts> paymentAmounts = new List<paymentAmounts>();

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
                    decimal added_money = 0;
                    //if (Validates.Authenticate(Usernm, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, service_id));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {


                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);


                        DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));


                        paymentAmounts_ = myDataSet_electricity.Tables[0].Rows[0]["paymentAmounts"].ToString();

                        paymentAmounts_all = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_.ToString());

                        Char delimiter = ',';
                        String[] sequences_value = sequences.Split(delimiter);


                        foreach (var seq_val in sequences_value)
                        {
                            paymentAmounts myItem = paymentAmounts_all.Where(d => d.sequence == seq_val).FirstOrDefault();



                            if (myItem != null)
                            {
                                paymentAmounts.Add(myItem);
                            }

                        }

                        //Integeration.Instance.DenominationID = DenominationId;
                        Integeration.Instance.GetPSC(PSC, DenominationId);
                        //PSC[0] = "http://164.160.104.66:7001/EfinanceServices/rest/services/";
                        var baseAddress = PSC[0] + "calculateFees";

                        var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                        http.ContentType = "application/json";
                        http.Method = "POST";
                        http.Timeout = int.Parse(PSC[1]);

                        using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        {
                            string json = new JavaScriptSerializer().Serialize(new
                            {

                                billingAccount = account_number,
                                transactionId = request_id,
                                billerId = service_id,
                                billRecId = billRecId,
                                paymentAmounts

                            });

                            streamWriter.Write(json);
                        }

                        HttpStatusCode statusCode;


                        var httpResponse = (HttpWebResponse)http.GetResponse();
                        statusCode = httpResponse.StatusCode;
                        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            result = streamReader.ReadToEnd();
                            if (statusCode.ToString() == "OK")
                            {
                                JObject o = JObject.Parse(result);
                                List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());
                                paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());
                                //DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                                object sumObject;
                                object sumObject_cnt;
                                sumObject = paymentAmounts.Sum(item => double.Parse(item.amount));
                                sumObject_cnt = paymentAmounts.Count;
                                log_in.Amount = sumObject.ToString();
                                decimal efinance_amount = 0;

                                //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(sumObject.ToString())).ToString();
                                DB_Fee.GetFees(DenominationId, decimal.Parse(sumObject.ToString()), int.Parse(CenterID), out added_money);

                                foreach (var item in feesAmounts)
                                {
                                    efinance_amount = decimal.Parse(item.amount);
                                    log_in.AddedMoney = (decimal.Parse(added_money.ToString()) + efinance_amount).ToString();
                                }



                                log_in.Total_Amount = (decimal.Parse(sumObject.ToString()) + added_money + efinance_amount).ToString();

                                log_in.UserId = UserId.ToString();
                                log_in.CenterID = CenterID.ToString();

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                log_in.Account_number = account_number;
                                log_in.Request_id_inquiry = request_id.ToString();
                                log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + added_money+ efinance_amount).ToString();
                                log_in.AddedTime = DateTime.Now.ToString();
                                log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                                log_in.Bill_Number_val = Bill_Number_val;
                                log_in.Due_Date = "";
                                log_in.AccountName = AccountName;
                                log_in.billingAccount = billingAccount;
                                log_in.Address = Address;
                                log_in.Bills_Count = sumObject_cnt.ToString();
                                log_in.Bill_Number = Bill_Number_val;
                                log_in.Default_Amount = sumObject.ToString();
                                log_in.EFinance_Fees = efinance_amount.ToString();
                                log_in.Ref_Info = paymentRefInfo;
                                log_in.Request_id_inquiry = request_id.ToString();
                                log_in.Invoices = paymentAmounts.ToList();

                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + Account_info.AccountName + "',Address='" + Account_info.Address + "',amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + log_in.Code + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "' where Id='" + request_id + "'");
                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                                foreach (paymentAmounts obj in paymentAmounts)
                                {

                                    obj.shortDescAR = obj.shortDescAR.Replace("المبلغ المستحق عن ", string.Empty);


                                }

                                log_in.Invoices = paymentAmounts.ToList();


                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                log_in.Account_number = account_number;

                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result.ToString() + "' where Id='" + request_id + "'");



                            }

                        }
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
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                }
                log_in.Account_number = account_number;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + log_in.Message + "' where Id='" + request_id + "'");


            }
            log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            return log_in;

        }


    }
}
