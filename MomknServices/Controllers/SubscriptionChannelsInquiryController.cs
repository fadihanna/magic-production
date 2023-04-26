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
    public class SubscriptionChannelsInquiryController : ApiController
    {
        DataTable DtMsg;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 162, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];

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
                return_message = "رقم طلب حركة مكرر" + " : " + message;
            }

            else if (message.Contains("706"))
            {
                return_message = "رقم الحساب غير موجود بالخدمة" + " : " + message;
            }
            else if (message.Contains("707"))
            {
                return_message = "المفوتر غير موجود " + " : " + message;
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
        public SubscriptionChannelsEfinance SubscriptionChannelsInquiry([FromBody] Efinance_SubscriptionChannels_model model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            string billingAccount = model.BillingAccount;
            string BillerID = model.ServiceID;
            string BillType = model.BillType;


            SubscriptionChannelsEfinance log_in = new SubscriptionChannelsEfinance();


            int request_id = 0;


            try
            {
                var result = "";

                int CenterId = Int32.Parse(CenterID);


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterId);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))

                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.billingAccount = billingAccount;

                }
                else
                {




                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{

                    // ;
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        request_id = get_request_id(billingAccount, int.Parse(BillerID), UserId);


                        //Integeration.Instance.DenominationID = DenominationId;
                        Integeration.Instance.GetPSC(PSC, DenominationId);
                        //PSC[0] = "http://164.160.104.66:7001/EfinanceServices/rest/services/";
                        var baseAddress = PSC[0] + "inquireBills";


                        var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                        http.ContentType = "application/json";
                        http.Method = "POST";
                        http.Timeout = int.Parse(PSC[1]);
                        using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        {
                            string json = new JavaScriptSerializer().Serialize(new
                            {

                                billingAcccount = billingAccount.ToString(),
                                transactionId = request_id.ToString(),
                                billerId = BillerID.ToString(),
                                billType = BillType.ToString()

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
                                List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());
                                DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                                object sumObject, sumObject_cnt, minAmountObject;

                                sumObject = myObjectDT.Compute("Sum(amount)", "");
                                sumObject_cnt = myObjectDT.Compute("Count(amount)", "");
                                minAmountObject = myObjectDT.Compute("Sum(minAmount)", "");

                                customerInfoSubscriptionChannels customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfoSubscriptionChannels>(o["customerInfo"].ToString());

                                decimal efinance_amount = 0;
                                foreach (var item in feesAmounts)
                                {
                                    efinance_amount = decimal.Parse(item.amount);
                                    log_in.EFinance_Fees = (efinance_amount).ToString();
                                }


                                //Get Momken fees
                                //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(sumObject.ToString())).ToString();
                                decimal added_money = 0;
                                DB_Fee.GetFees(DenominationId, decimal.Parse(sumObject.ToString()), int.Parse(CenterID), out added_money);




                                log_in.AddedMoney = (added_money + decimal.Parse(efinance_amount.ToString())).ToString();
                                log_in.minAmount = minAmountObject.ToString();
                                log_in.Account_number = billingAccount;

                                log_in.Default_Amount = (sumObject.ToString());
                                //Effinice payment + Effinice fees
                                log_in.Total_Amount = decimal.Parse(sumObject.ToString()) + decimal.Parse(efinance_amount.ToString()) + "";

                                log_in.UserId = UserId.ToString();
                                log_in.CenterID = CenterID.ToString();
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                log_in.Bill_Number = o["billNumber"].ToString();
                                log_in.billingAccount = o["billingAccount"].ToString();
                                log_in.Request_id_inquiry = request_id.ToString();
                                log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + decimal.Parse(log_in.AddedMoney)).ToString();
                                log_in.AddedTime = DateTime.Now.ToString();
                                log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                                log_in.Ref_Info = o["paymentRefInfo"].ToString();
                                log_in.CovergeEndDate = customerInfo_list.covergeEndDate;
                                log_in.ProgramName = customerInfo_list.programName;
                                log_in.RemainingLateDuesAfterPay = customerInfo_list.remainingLateDuesAfterPay;
                                log_in.AccountName = customerInfo_list.custmerName;
                                log_in.Invoices = paymentAmounts.ToList();




                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + customerInfo_list.custmerName + "',amount='" + decimal.Parse(log_in.totalWithAddedMoney) + "',Code='" + DtMsg.Rows[0][0].ToString() + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "',minAmount='" + minAmountObject.ToString() + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + billingAccount + "',ServicesId='" + ServId + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + result + "',transactions_types_id=19 where Id='" + request_id + "'");
                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();




                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                log_in.billingAccount = billingAccount;

                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + result.ToString() + "',ServicesId='" + ServId + "',transactions_types_id=19  where Id='" + request_id + "'");

                            }
                        }

                    }

                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        log_in.billingAccount = billingAccount;
                    }
                    //}
                    //else
                    //{

                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-203";
                    //    log_in.billingAccount = billingAccount;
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

                        log_in.Code = (httpResponse.StatusCode.ToString()).ToString();
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                    }

                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }
                log_in.billingAccount = billingAccount;
                log_in.Request_id_inquiry = request_id.ToString();
                log_in.UserId = UserId.ToString();
                log_in.CenterID = CenterID.ToString();
                log_in.billingAccount = billingAccount;


                log_in.Bill_Number = "";
             
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + log_in.Message + "',ServicesId='" + ServId + "',transactions_types_id=19  where Id='" + request_id + "'");

            }
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            return log_in;

        }

    }
}
