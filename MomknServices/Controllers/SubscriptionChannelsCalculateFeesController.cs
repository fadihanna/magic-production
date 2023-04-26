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
    public class SubscriptionChannelsCalculateFeesController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 162, DenominationId = 0, UserId = 0;
        DataTable DtMsg;


        private int get_request_id(string account_number, int biller_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                         biller_id).ToString());

            return req_id;
        }
        private string setmessage(string message)
        {
            string return_message = "";

            if (message.Contains("200"))
            {
                return_message = "نجح الاستعلام " + " : " + message;
            }

            else if (message.Contains("720"))
            {
                return_message = "حركة في انتظار التنفيذ " + " : " + message;
            }

            else if (message.Contains("401"))
            {
                return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            }



            else if (message.Contains("700"))
            {
                return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            }

            else if (message.Contains("400"))
            {
                return_message = "هناك بيانات غير صحيحة في الطلب " + " : " + message;
            }

            else if (message.Contains("701"))
            {
                return_message = "بياناتك غير صحيحة " + " : " + message;
            }

            else if (message.Contains("702"))
            {
                return_message = "قيمة مدفوعه غير صحيحة" + " : " + message;
            }

            else if (message.Contains("703"))
            {
                return_message = "رسوم خدمة غير صحيح" + " : " + message;
            }

            else if (message.Contains("704"))
            {
                return_message = "لايمكن دفع الفاتورة من فضلك جربها مع موفر الخدمة" + " : " + message;
            }

            else if (message.Contains("705"))
            {
                return_message = "رقم طلب الحركة مكرر" + " : " + message;
            }

            else if (message.Contains("706"))
            {
                return_message = "رقم الحساب غير موجود بالخدمة" + " : " + message;
            }
            else if (message.Contains("707"))
            {
                return_message = "الموفر غير موجود " + " : " + message;
            }
            else if (message.Contains("708"))
            {
                return_message = "الفاتورة تم دفعها من قبل" + " : " + message;
            }
            else if (message.Contains("709"))
            {
                return_message = "موفر الخدمة لديه الكثير من الطلبات جرب لاحقا" + " : " + message;

            }

            else if (message.Contains("710"))
            {
                return_message = "رقم المستعلم غير صحيح لاتمام عملية البحث" + " : " + message;
            }

            else if (message.Contains("711"))
            {
                return_message = "الفاتورة غير موجودة لاتمام عملية البحث" + " : " + message;
            }

            else if (message.Contains("500"))
            {
                return_message = "خطأ في هذا الرقم لتنفيذ البحث" + " : " + message;
            }



            else if (message.Contains("0"))
            {
                return_message = "خطأ في الاتصال" + " : " + message;
            }
            else
            {
                return_message = "هذا الرقم لايمكن تنفيذ الاستعلام عنه الأن جرب لاحقا" + " : " + message;
            }
            return return_message;
        }




        [HttpPost]
        [Tokenization]
        public SubscriptionChannelsEfinanceFees SubscriptionChannelsCalculateFees([FromBody] Efinance_SubscriptionChannels_Calculate_Fees_model model)
        //[HttpGet]
        //public ElectricityCardEfinanceFees ElectricityCardCalculateFees(string UserName, string Password, string CenterID, string BillRecID, string Amount, string TransactionID)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //string UserName = model.UserName;
            //string Password = model.Password;
            //string CenterID = model.CenterID;

            //inquireBills
            string TransactionID = model.TransactionID;

            SubscriptionChannelsEfinanceFees log_in = new SubscriptionChannelsEfinanceFees();
            int user_id = 0;
            string BillRecID = "", AccountName = "", billNumber = "";



            try
            {
                var result = "";
                decimal added_money = 0;
                string minAmount = "0", billingAccount = "", paymentAmounts_ = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {




                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{



                    myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", Int64.Parse(TransactionID));



                    //Check Found
                    if (myDataSet.Tables[0].Rows.Count > 0)
                    {
                        minAmount = Convert.ToString(myDataSet.Tables[0].Rows[0]["minAmount"]);
                        int BillerID = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["service_id"]);
                        billingAccount = Convert.ToString(myDataSet.Tables[0].Rows[0]["account_number"]);

                        BillRecID = Convert.ToString(myDataSet.Tables[0].Rows[0]["billRecId"]);
                        AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                        billNumber = Convert.ToString(myDataSet.Tables[0].Rows[0]["billNumber"]);
                        List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(Convert.ToString(paymentAmounts_));
                        //New Transaction ID For Calculate Fees
                        var D = DB_Denomination.GetDenominationsDetails(ServId);
                        DenominationId = D.ID;
                        int request_id = get_request_id(billingAccount, BillerID, user_id);

                        var baseAddress = "http://localhost:7001/EfinanceServices/rest/services/calculateFees";

                        var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes("momknEfinanceServiceAdmin:momknEfinanceServiceAdminPass")));

                        http.ContentType = "application/json";
                        http.Method = "POST";
                        http.Timeout = 1200000;

                        using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        {
                            string json = new JavaScriptSerializer().Serialize(new
                            {
                                transactionId = request_id.ToString().Trim(),
                                billerId = BillerID.ToString(),
                                billRecId = BillRecID.ToString().Trim(),
                                billingAccount = billingAccount,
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
                                List<paymentAmounts> paymentAmounts2 = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());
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
                                //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(log_in.Total_Amount)).ToString();
                                DB_Fee.GetFees(DenominationId, decimal.Parse(log_in.Total_Amount), int.Parse(LoginedUser.AccountID), out added_money);

                                //added_money = "0";

                                //Efinance Fees + Momken Fees
                                log_in.AddedMoney = added_money + (efinance_amount) + "";
                                //Efinance Fees + Momken Fees

                                //Total For Pay
                                log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + decimal.Parse(log_in.AddedMoney)).ToString();

                                log_in.EFinance_Fees = efinance_amount.ToString();



                                //Total For Card Amount


                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                log_in.Request_id_inquiry = request_id.ToString();
                                log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                                log_in.UserId = user_id.ToString();
                                log_in.CenterID = LoginedUser.AccountID.ToString();
                                log_in.Request_id_inquiry = request_id.ToString();
                                log_in.Invoices = paymentAmounts2.ToList();

                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(log_in.totalWithAddedMoney) + "',Code='" + log_in.Code + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + billingAccount + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "',Provider_Response='" + result + "',transactions_types_id=20 where Id='" + request_id + "'");
                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result.ToString() + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "',transactions_types_id=20  where Id='" + request_id + "'");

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
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + log_in.Message + "',ServicesId='" + ServId + "',transactions_types_id=20  where Id='" + log_in.Request_id_inquiry + "'");
            return log_in;



        }


    }
}
