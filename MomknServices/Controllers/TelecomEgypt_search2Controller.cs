using System;
using System.Collections.Generic;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using System.Text;
using System.Net;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;
using System.Configuration;

namespace MomknServices.Controllers
{
    public class TelecomEgypt_search2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 1, DenominationId = 0;
        int UserId = 0;
        DataTable DtMsg;
        string[] PSC = new string[4];
        string js_file = "";
        DenominationServiceProvider DS;
        Denomination D;



        private int return_request_id(string Tele_code, string PhoneNumber, string UserId)
        {




            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_proc_log_Telecom",
                                                                         "TELECOM", Tele_code + PhoneNumber, 0, 0, 0,
                                                                         UserId));

            return DepositeId;




        }


        private string Inquiry(string PhoneCode, string PhoneNumber)
        {
            string responseString = "";

            IngueryRequestDTO _IngueryRequest = new IngueryRequestDTO();
            _IngueryRequest.ServiceId = 1;
            List<InqFields> inqFields = new List<InqFields>();
            InqFields Code = new InqFields();
            Code.SFId = 46;
            Code.Value = PhoneCode;
            InqFields Number = new InqFields();
            Number.SFId = 2;
            Number.Value = PhoneNumber;
            inqFields.Add(Code);
            inqFields.Add(Number);
            _IngueryRequest.InqFields = inqFields;
            string baseAddress = @"http://localhost:8100/api/Khadamaty/Inquery";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 60000;


            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(_IngueryRequest).ToString();

                streamWriter.Write(json);
            }

            HttpStatusCode statusCode;
            var httpResponse = (HttpWebResponse)http.GetResponse();
            statusCode = httpResponse.StatusCode;

            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                responseString = streamReader.ReadToEnd();

                return responseString;
            }




        }


        private khadamatyInquiryResponse search_telecom(string Tele_code, string PhoneNumber)
        {
            string result = Inquiry(Tele_code, PhoneNumber);
            khadamatyInquiryResponse dataModel = JsonConvert.DeserializeObject<khadamatyInquiryResponse>(result);
            return dataModel;
        }


        [HttpGet]
        [Tokenization]

        public Telecom TelecomEgypt_search2(string Tele_code, string Tele_number, int type = 1, string provider_company = "1", string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            TopUpResponse topUpRes = new TopUpResponse();
            if (string.IsNullOrEmpty(provider_company))
            {
                provider_company = "1";
            }

            Telecom log_in = new Telecom();

            ServId = 1;
            int ReqId = 0;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                log_in.phoneNumber = Tele_code + "" + Tele_number;

            }
            else
            {
                decimal added_money = 0;
                try
                {
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, 0));
                    D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");

                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                        }
                        else if (type == 1)
                        {
                            if (D.Partner == 3)//bee
                            {
                                DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, 0));

                                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                                if (DenominationId != 0)
                                {
                                    if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                                    }
                                    else if (type == 1)
                                    {

                                        ReqId = return_request_id(Tele_code, Tele_number, UserId.ToString());

                                        topUpRes = WEInquiryBee(0, Tele_code, Tele_number, 50524, 0);//Bee Bill Payment Id


                                        string js_file = new JavaScriptSerializer().Serialize(topUpRes).ToString();
                                        if (Validates.CheckJSON(js_file))
                                        {
                                            //JObject o = JObject.Parse(js_file);
                                            if (topUpRes.success == true && (topUpRes.StatusText == "ناجح" || topUpRes?.StatusText?.ToLower() == "success"))
                                            {
                                                //DB_Fee.GetFees(DenominationId, decimal.Parse(o["amount"].ToString()), int.Parse(LoginedUser.AccountID), out added_money);
                                                added_money = topUpRes.chargeAmount;// GetServiceCharge("0", 50524,)
                                                log_in.accountName = Tele_code + Tele_number; //o["customerName"].ToString();
                                                log_in.phoneNumber = Tele_code + Tele_number;
                                                log_in.invoiceTotal = topUpRes.amount.ToString();// o["amount"].ToString();
                                                log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                log_in.Tele_code = Tele_code;
                                                log_in.Tele_number = Tele_number;
                                                log_in.addedmoney = added_money.ToString();
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.brn = topUpRes.inquiry_transaction_id;

                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(topUpRes.Code.ToString()), DS.ServiceProviderID, Language);
                                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", topUpRes.StatusText.ToString());
                                                log_in.invoiceTotal = "";
                                                log_in.accountName = "";
                                                log_in.phoneNumber = Tele_code + Tele_number;


                                            }
                                        }
                                    }
                                }
                            }
                            else if (D.Partner == 4)//khadamty 
                            {
                                ReqId = return_request_id(Tele_code, Tele_number, UserId.ToString());

                                khadamatyInquiryResponse _khadamatyInquiryResponse = new khadamatyInquiryResponse();
                                _khadamatyInquiryResponse = search_telecom(Tele_code, Tele_number);


                                string js_file = new JavaScriptSerializer().Serialize(_khadamatyInquiryResponse).ToString();
                                if (Validates.CheckJSON(js_file))
                                {
                                    if ((_khadamatyInquiryResponse.BillerStatus == "عملية ناجحة" || _khadamatyInquiryResponse.BillerStatus == "Succeded") && (_khadamatyInquiryResponse.StatusDescription == "عملية ناجحة"))
                                    {
                                        //DB_Fee.GetFees(DenominationId, decimal.Parse(o["amount"].ToString()), int.Parse(LoginedUser.AccountID), out added_money);
                                        added_money = _khadamatyInquiryResponse.Fees;// GetServiceCharge("0", 50524,)
                                        log_in.accountName = Tele_code + Tele_number; //o["customerName"].ToString();
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                        log_in.invoiceTotal = _khadamatyInquiryResponse.Amount.ToString();// o["amount"].ToString();
                                        log_in.totalWithAddedMoney = (decimal.Parse(log_in.invoiceTotal) + added_money).ToString();
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;
                                        log_in.addedmoney = added_money.ToString();
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.brn = ReqId.ToString();

                                    }
                                    else if (_khadamatyInquiryResponse.BillerStatus.Trim() == "لا توجد فواتير على العميل")
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse("-43"), DS.ServiceProviderID, Language);

                                        DtMsg.Rows[0][1] = _khadamatyInquiryResponse.BillerStatus;
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                    }
                                    else if (_khadamatyInquiryResponse.BillerStatus.Contains("خطأ"))
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse("-43"), DS.ServiceProviderID, Language);

                                        DtMsg.Rows[0][1] = _khadamatyInquiryResponse.StatusDescription;
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(topUpRes.Code.ToString()), DS.ServiceProviderID, Language);
                                        DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", topUpRes.StatusText.ToString());
                                        log_in.invoiceTotal = "";
                                        log_in.accountName = "";
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                    }
                                }
                            }
                        }
                        int action_request = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log_Telecom set charge_status='" + js_file + "' where Id='" + ReqId + "'"));


                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                    }



                }

                catch (System.Exception ex)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                    log_in.invoiceTotal = "";
                    log_in.accountName = "";
                    log_in.phoneNumber = Tele_code + Tele_number;


                }
            }

            log_in.message = string.IsNullOrEmpty(topUpRes.InfoText) ? DtMsg.Rows[0][1].ToString() : topUpRes.InfoText;
            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            return log_in;
        }


        private TopUpResponse WEInquiryBee(int request_id, string Tele_code, string Tele_number, int denominationId, int number)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            TopUpResponse response = null;
            decimal added_money;
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                //Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/Vodafone/bill?";
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = denominationId;// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = (Tele_code + Tele_number);

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\log.txt";
                    sb.Append(Environment.NewLine + json);

                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\log.txt";
                    sb.Append(Environment.NewLine + responseString);

                    // flush every 20 seconds as you do it
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                    //Logging Client Request
                    Logging L = new Logging();
                    L = new Logging(responseString, int.Parse(Tele_number), 6);
                    L.Exeucte();
                    return response;
                }
            }


            catch (System.Exception ex)
            {

                return null;
            }
            return response;
        }
    }
}