using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ElectricityCardCalculateFeesController : ApiController
    {
        Denomination D;
        DenominationServiceProvider DS;
        string request_id_db = "0";
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 160, UserId = 0, req_id, DenominationId = 0;
        string[] PSC = new string[4];
        DataTable DtMsg;

        private int get_request_id(string account_number, int serv_id, string request_id_inquiry)
        {

            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                          account_number, UserId,
                                                                       Convert.ToString(serv_id), 20, request_id_inquiry, 160));

            return req_id;
        }




        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinanceFees ElectricityCardCalculateFees([FromBody] Efinance_Card_Calculate_Fees_model model)

        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            bool flag = true;
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string Amount = model.Amount;
            //inquireBills
          

            string TransactionID = model.TransactionID;

            ElectricityCardEfinanceFees log_in = new ElectricityCardEfinanceFees();

            string BillRecID = "", AccountName = "", billNumber = "", minAmount = "0", billingAccount = "", totalDeducts = "0", count_trans = "0";

            decimal added_money = 0;

            try
            {
                var result = "";


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))

                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);

                }
                else
                {



                    //added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{

                    //Check Dupplicate Transaction
                    count_trans = (DB.ExecuteScalar(ConnectionString2, "CountElectricityCardTransaction", int.Parse(TransactionID), 20).ToString());
                    if (count_trans == "0")
                    {
                        myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", Int64.Parse(TransactionID));
                        minAmount = Convert.ToString(myDataSet.Tables[0].Rows[0]["minAmount"]);
                        int BillerID = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["service_id"]);
                        D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerID.ToString());
                        DenominationId = D.ID;
                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                        //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));

                        billingAccount = Convert.ToString(myDataSet.Tables[0].Rows[0]["account_number"]);
                        totalDeducts = Convert.ToString(myDataSet.Tables[0].Rows[0]["totalDeducts"]);
                        BillRecID = Convert.ToString(myDataSet.Tables[0].Rows[0]["billRecId"]);
                        AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                        billNumber = Convert.ToString(myDataSet.Tables[0].Rows[0]["billNumber"]);

                        if (decimal.Parse(Amount) < decimal.Parse(minAmount))
                        {
                            //log_in.Message = "القيمة المراد شحنها اقل من الحد الادني !";
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), decimal.Parse(minAmount), D.MaxValue, D.Interval);
                            flag = false;
                        }
                        else if (float.Parse(Amount) < float.Parse(minAmount) || float.Parse(Amount) > float.Parse(D.MaxValue.ToString()))
                        {
                            //log_in.Message = "لا يسمح بشحن قيمه اكبر من" + MaxLimit + " جنيها ";
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), decimal.Parse(minAmount), D.MaxValue, D.Interval);
                            flag = false;
                        }
                        //Check minamount
                        if (flag)
                        {
                            //New Transaction ID For Calculate Fees
                            int request_id = get_request_id(billingAccount, BillerID, TransactionID);

                            request_id_db = request_id.ToString();

                            //Integeration.Instance.DenominationID = DenominationId;
                            Integeration.Instance.GetPSC(PSC, DenominationId);
                            //PSC[0] = "http://164.160.104.66:7001/ElectricityCardsRecharge/rest/electricityCardService/";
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

                                    billRecId = BillRecID.ToString().Trim(),
                                    transactionId = request_id.ToString().Trim(),
                                    amount = Amount.Trim()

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
                                    List<paymentCardAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentCardAmounts>>(o["paymentAmounts"].ToString());
                                    DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                                    object sumObject;
                                    object sumObject_cnt;
                                    sumObject = myObjectDT.Compute("Sum(amount)", "");
                                    sumObject_cnt = myObjectDT.Compute("Count(amount)", "");

                                    //Payment From Effinince
                                    log_in.Default_Amount = sumObject.ToString();


                                    decimal efinance_amount = 0;
                                    foreach (var item in feesAmounts)
                                    {
                                        efinance_amount = decimal.Parse(item.amount);
                                        log_in.AddedMoney = (efinance_amount).ToString();
                                    }


                                    //Total Payment Without (Momken Fees and Efinance Fees)
                                    log_in.Total_Amount = decimal.Parse(log_in.Default_Amount) + "";

                                    //Get Momkenfees
                                    DB_Fee.GetFees(DenominationId, decimal.Parse(log_in.Default_Amount), int.Parse(CenterID), out added_money);

                                    //Efinance Fees + Momken Fees
                                    log_in.AddedMoney = added_money + (efinance_amount) + "";
                                    //Efinance Fees + Momken Fees

                                    //Total For Pay
                                    log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + decimal.Parse(log_in.AddedMoney)).ToString();

                                    log_in.EFinance_Fees = efinance_amount.ToString();

                                    //TotalDeducts
                                    log_in.TotalDeducts = totalDeducts;

                                    //Total For Card Amount
                                    log_in.CardAmount = (decimal.Parse(sumObject.ToString()) - decimal.Parse(totalDeducts)).ToString();

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    log_in.Request_id_inquiry = request_id.ToString();
                                    log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                                    log_in.UserId = UserId.ToString();
                                    log_in.CenterID = CenterID.ToString();
                                    log_in.Request_id_inquiry = request_id.ToString();
                                    log_in.Invoices = paymentAmounts.ToList();

                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(log_in.totalWithAddedMoney) + "',Code='" + DtMsg.Rows[0][0].ToString() + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "',totalDeducts='" + (totalDeducts) + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + billingAccount + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "',Provider_Response='" + result + "'where Id='" + request_id + "'");
                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();



                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result.ToString() + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "'where Id='" + request_id + "'");

                                }

                            }
                        }

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedRequest, 0, model.Language);
                        
                    }

                    //}
                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-203";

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

                int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", CenterID, "", e.Message, "ElectricityCardCalculateFees"));
             

            }

            log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + log_in.Message + "' where Id='" + request_id_db + "'");

            return log_in;

        }

    }
}
