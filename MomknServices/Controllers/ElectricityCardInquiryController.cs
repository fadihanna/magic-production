using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ElectricityCardInquiryController : ApiController
    {
        DenominationServiceProvider DS;
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 160;
        int req_id, DenominationId = 0, UserId = 0;
        static string[] PSC = new string[4];
        private int get_request_id(string account_number, int serv_id)
        {




            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                          account_number, UserId,
                                                                       Convert.ToString(serv_id), 19, DBNull.Value, ServId));


            return req_id;
        }


        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinance ElectricityCardInquiry([FromBody] Efinance_Card_model model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            string BillerID = model.BillerID;
            string billingAccount = model.BillingAccount;
            string CardData = model.CardData;
            string CardType = model.CardType;

            ElectricityCardEfinance log_in = new ElectricityCardEfinance();


            int request_id = 0;
            int user_id = 0;
            try
            {
                var result = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);
                Boolean ServActive = Convert.ToBoolean(DB.ExecuteScalar(ConnectionString2, "GetEfinanceServicesStatues", ServId, BillerID));


                if ((!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"])) || (!ServActive))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.billingAccount = billingAccount;

                }
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{



                    request_id = get_request_id(billingAccount, int.Parse(BillerID));
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    //Integeration.Instance.DenominationID = DenominationId;
                    Integeration.Instance.GetPSC(PSC, DenominationId);
                    //PSC[0] = "http://164.160.104.66:7001/ElectricityCardsRecharge/rest/electricityCardService/";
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

                            billingAcccount = billingAccount.ToString().Trim(),
                            transactionId = request_id.ToString().Trim(),
                            cardType = CardType.Trim(),
                            billerId = BillerID.ToString().Trim(),
                            cardData = CardData.Trim()


                        });

                        streamWriter.Write(json);
                    }

                    HttpStatusCode statusCode;

                    //var httpResponse = "{ \"billNumber\": \"292\",\"billRecId\": \"19686cef-f319-43f2-9cb5-47f3373dd8fc\",\"billingAccount\": \"GT-971283633B43670103FFFF\",\"customerInfo\": null,\"paymentRefInfo\": \"971283633B43670103FFFF-292\",\"transactionId\": \"1287554\"}";
                    var httpResponse = (HttpWebResponse)http.GetResponse();

                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                        if (statusCode.ToString() == "OK")
                        {

                            JObject o = JObject.Parse(result);

                            customerInfoElectricityCard customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfoElectricityCard>(o["customerInfo"].ToString());


                            decimal minAmount = 0, totalDeducts = 0;

                            //Get Momken fees
                            minAmount = decimal.Parse(customerInfo_list.minAmount);
                            totalDeducts = decimal.Parse(customerInfo_list.totalDeducts);

                            log_in.TotalDeducts = totalDeducts.ToString();
                            log_in.minAmount = minAmount.ToString();
                            log_in.Account_number = billingAccount;

                            log_in.Total_Amount = "0";

                            log_in.UserId = user_id.ToString();
                            log_in.CenterID = CenterID.ToString();
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                            log_in.Bill_Number = o["billNumber"].ToString();
                            log_in.billingAccount = o["billingAccount"].ToString();
                            log_in.Request_id_inquiry = request_id.ToString();
                            log_in.totalWithAddedMoney = (decimal.Parse(customerInfo_list.totalDeducts)).ToString();
                            log_in.AddedTime = DateTime.Now.ToString();
                            log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                            log_in.AccountName = customerInfo_list.customerName;
                            log_in.customerCode = customerInfo_list.customerCode;

                            log_in.prepaidAmount = customerInfo_list.prepaidAmount;

                            log_in.Ref_Info = o["paymentRefInfo"].ToString();


                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + customerInfo_list.customerName + "',amount=0 ,Code='" + DtMsg.Rows[0][0].ToString() + "',totalDeducts='" + (totalDeducts) + "',minAmount='" + minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + billingAccount + "',ServicesId='" + ServId + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + result + "'where Id='" + request_id + "'");
                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            log_in.billingAccount = billingAccount;

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + ",Provider_Response='" + result.ToString() + "',ServicesId='" + ServId + "'where Id='" + request_id + "'");




                        }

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
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);

                        }
                        else

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
               
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }
                log_in.billingAccount = billingAccount;
                log_in.Request_id_inquiry = request_id.ToString();
                log_in.UserId = user_id.ToString();
                log_in.CenterID = CenterID.ToString();
                log_in.billingAccount = billingAccount;

                log_in.Account_number = CardType;
                log_in.AccountName = CardData;
                log_in.Bill_Number = BillerID;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + DtMsg.Rows[0][1].ToString() + "',Message='" + e.Message + "',ServicesId='" + ServId + "' where Id='" + request_id + "'");


            }
            log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();

            return log_in;

        }

    }
}
