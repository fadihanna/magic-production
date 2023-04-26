using System;
using System.Collections.Generic;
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
    public class ElectricityCardInquiryPaymentController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataTable DtMsg;
        DenominationServiceProvider DS;
        int req_id, DenominationId = 0, UserId = 0;
        static string[] PSC = new string[4];
        ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();



        private ElectricityPaymentsMessageInfoDetails InquiryEligibility_valid(string request_id_payment, string account_number, int BillerID, int user_id, int request_id)
        {




            ElectricityPaymentsMessageInfoDetails cls = new ElectricityPaymentsMessageInfoDetails();
            string feesAmounts_ = "", AccountName = "", paymentAmounts_ = "", amount_ = "", billNumber = "";

            var result = "";

            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_payment));


                feesAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["feesAmounts"]);
                paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                amount_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                billNumber = Convert.ToString(myDataSet.Tables[0].Rows[0]["billNumber"]);
                DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", 160, 0, BillerID));



                if (!string.IsNullOrEmpty(amount_) && Single.Parse(amount_) > 0)
                {
                    //Integeration.Instance.DenominationID = DenominationId;
                    Integeration.Instance.GetPSC(PSC, DenominationId);

                    var baseAddress = PSC[0] + "inquiryPayment";
                    var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                    http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = int.Parse(PSC[1]);



                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {



                        string json_new = new JavaScriptSerializer().Serialize(new
                        {




                            paymnetTransactionId = request_id_payment.ToString(),
                            transactionId = request_id.ToString()

                        });


                        streamWriter.Write(json_new);
                    }

                    HttpStatusCode statusCode;

                    var httpResponse = (HttpWebResponse)http.GetResponse();

                    statusCode = httpResponse.StatusCode;

                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();

                        if (Convert.ToString(statusCode) == "OK")
                        {

                            JObject o = JObject.Parse(result);

                            cls.StateCode = 200;
                            cls.MessageDetails = result;
                            cls.StateMessage = "sucsseed";
                            cls.request_id = request_id.ToString();
                            cls.providerPaymentId = o["providerPaymentId"].ToString();
                            cls.CardData = o["cardData"].ToString();
                            cls.MomknPaymentId = o["momknPaymentId"].ToString();
                            cls.Amount = Convert.ToString(amount_);


                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',billNumber='" + billNumber + "',Provider_Response='" + result + "'where Id='" + request_id + "'");



                        }
                        else
                        {

                            cls.StateCode = -1;
                            cls.MessageDetails = result;
                            cls.StateMessage = result;
                            cls.request_id = request_id.ToString();
                            cls.providerPaymentId = "";
                            cls.Amount = Convert.ToString(amount_);
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',billNumber='" + billNumber + "',Provider_Response='" + result + "'where Id='" + request_id + "'");




                        }







                    }
                }
                else
                {

                    cls.StateCode = -1;
                    cls.MessageDetails = "القيمة فارغة";
                    cls.StateMessage = "القيمة فارغة";
                    cls.request_id = request_id.ToString();



                }




            }
            catch (System.Exception ex)
            {
                cls.StateCode = -1;
                cls.MessageDetails = ex.Message;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',billNumber='" + billNumber + "',Provider_Response='" + result + "' where Id='" + request_id + "'");


            }

            return cls;

        }
        private int get_request_id(string account_number, int serv_id, string request_id_inquiry)
        {



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                                   account_number, UserId,
                                                                                Convert.ToString(serv_id), 21, request_id_inquiry, 160));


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
        public ElectricityCardEfinancePayment ElectricityCardInquiryPayment([FromBody] Efinance_Card_Inquiry_paymentlast model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            //string request_id_inquiry = model.Request_id_inquiry;
            //Payment Log ID
            string request_id_payment = model.Request_id_payment;




            string TotalAmount = "0", AddedMoney = "0", paymentAmounts_ = "";




            int user_id = 0, invoice_id = 0;
            ElectricityPaymentsMessageInfoDetails cls = new ElectricityPaymentsMessageInfoDetails();

            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{


                log_in.UserId = UserId.ToString();
                log_in.CenterID = CenterID;

                Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                request_id_payment = (DB.ExecuteScalar(ConnectionString2, "CheckElectricityCardTransaction", int.Parse(request_id_payment)).ToString());

                if (request_id_payment != "0" && request_id_payment != "-1")
                {

                    DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_payment));

                    if (myDataSet.Tables[0].Rows.Count > 0)
                    {

                        if (Convert.ToInt32(myDataSet.Tables[0].Rows[0]["InvId"]) != 0)
                        {
                            int BillerID = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["service_id"]);
                            string account_number = Convert.ToString(myDataSet.Tables[0].Rows[0]["account_number"]);
                            string billNumber = Convert.ToString(myDataSet.Tables[0].Rows[0]["billNumber"]);
                            string ePay_Bill_Record_ID = Convert.ToString(myDataSet.Tables[0].Rows[0]["billRecId"]);

                            int request_id = get_request_id(account_number, BillerID, request_id_payment);


                            cls = InquiryEligibility_valid(request_id_payment, account_number, BillerID, user_id, request_id);
                            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                            if (cls.StateCode == 200)
                            {


                                try
                                {

                                    TotalAmount = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                                    paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);


                                    List<paymentCardAmounts> routes_list = new JavaScriptSerializer().Deserialize<List<paymentCardAmounts>>(paymentAmounts_);
                                    DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(paymentAmounts_);
                                    object sumObject;
                                    object sumObject_cnt;
                                    sumObject = myObjectDT.Compute("Sum(amount)", "");
                                    sumObject_cnt = myObjectDT.Compute("Count(amount)", "");

                                    AddedMoney = decimal.Parse(TotalAmount) - decimal.Parse(sumObject.ToString()) + "";
                                    invoice_id = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["InvId"]);

                                    log_in.Account_number = myDataSet.Tables[0].Rows[0]["account_number"].ToString();
                                    log_in.AccountName = myDataSet.Tables[0].Rows[0]["AccountName"].ToString();
                                    log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                    log_in.Bill_Number = billNumber;

                                    log_in.BillingAccount = myDataSet.Tables[0].Rows[0]["account_number"].ToString();

                                    log_in.Total_Amount = TotalAmount;
                                    log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount) + decimal.Parse(AddedMoney)).ToString();
                                    log_in.AddedMoney = AddedMoney;

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                    log_in.AddedTime = DateTime.Now.ToString();
                                    log_in.CenterID = CenterID;
                                    log_in.Request_id_payment = cls.request_id.ToString();

                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                    log_in.ProviderPaymentID = cls.providerPaymentId;
                                    log_in.CardData = cls.CardData;
                                    log_in.MomknPaymentId = cls.MomknPaymentId;

                                    log_in.Invoice_num = invoice_id.ToString();


                                }

                                catch (System.Exception ex)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                }


                            }
                            else
                            {

                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(cls.StateCode.ToString()), DS.ServiceProviderID, model.Language);
                               
                            }

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1] + model.Request_id_payment;

                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                        DtMsg.Rows[0][1] = DtMsg.Rows[0][1] + model.Request_id_payment;

                    }
                }

                else
                {

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                    DtMsg.Rows[0][1] = DtMsg.Rows[0][1] + model.Request_id_payment;
                }


                //}

                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    //log_in.BillingAccount = billingAccount;
                //}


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

            }
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            return log_in;

        }

    }
}
