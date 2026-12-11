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
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;

namespace MomknServices.Controllers
{
    public class SubscriptionChannelsInquiryController : ApiController
    {
        DataTable DtMsg;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 162, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        int ProviderServiceRequestID = 0;
        Logging L = new Logging();
        private int get_request_id(string account_number, int biller_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                         biller_id).ToString());

            return req_id;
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

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);
                Boolean ServActive = Convert.ToBoolean(DB.ExecuteScalar(ConnectionString2, "GetEfinanceServicesStatues", ServId, model.ServiceID));
                if ((!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"])) || (!ServActive))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.Account_number = billingAccount;

                }
                else
                {

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, model.ServiceID));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, service_id));
                    if (DenominationId != 0)
                    {
                        TopUpResponse beeResponse = null;
                        request_id = get_request_id(billingAccount, int.Parse(BillerID), UserId);
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, int.Parse(model.ServiceID), int.Parse(LoginedUser.UserId));

                        // var beeResponse = BeeInquiry(request_id, model.BillingAccount, "", "");
                        /*var beeResponse = MasaryInquiry(request_id, model.BillingAccount, "", "");
                        log_in.Code = beeResponse.StatusText == "ناجح" || beeResponse.StatusText == "success" ? "200" : "-1";*/

                        //fawry
                        beeResponse = FawryInquiry(request_id, model.BillingAccount);
                        log_in.Code = beeResponse.Code.ToString();

                        DB.ExecuteNonQuery(ConnectionString2, "electricity_update", new JavaScriptSerializer().Serialize(log_in), request_id).ToString();

                        if (log_in.Code == "200")
                        {
                            log_in.Account_number = beeResponse.parameterInput;
                            log_in.AccountName = string.Empty;
                            log_in.Bill_Number = beeResponse?.inquiry_transaction_id?.ToString();       //
                            log_in.EPay_Bill_Record_ID = ProviderServiceRequestID.ToString();       //
                            log_in.Ref_Info = beeResponse.parameterInput;       //
                            log_in.Default_Amount = beeResponse.amount.ToString();
                            log_in.EFinance_Fees = beeResponse.chargeAmount.ToString(); //
                            log_in.Message = log_in.Code == "200" ? "عمليه ناجحه" : "عملية فاشلة";
                            log_in.AddedMoney = beeResponse.chargeAmount.ToString();//
                            log_in.Total_Amount = (beeResponse.amount + beeResponse.chargeAmount).ToString();
                            log_in.totalWithAddedMoney = log_in.Total_Amount;
                            log_in.AddedTime = DateTime.Now.ToString();
                            log_in.billingAccount = log_in.Account_number;
                            log_in.ProgramName = beeResponse.InfoText;
                            log_in.Request_id_inquiry = beeResponse.StatusText /*beeResponse.inquiry_transaction_id.ToString()*/;
                            var Invoices = new List<paymentAmounts>();
                            Invoices.Add(new paymentAmounts()
                            {
                                amount = log_in.Default_Amount,
                                currentCode = "818",
                                minAmount = log_in.Default_Amount.ToString(),
                                shortDescEN = "بي ان سبورتس",
                                shortDescAR = "Bein Sports",
                                paymentMode = "RANGE",
                                sequence = "1"
                            });
                            log_in.ProgramName = log_in.ProgramName.Replace(";", "\n")
                                                                                        .Replace("Client Name", "اسم العميل")
                                                                                        .Replace("Program Name", "نوع الاشتراك")
                                                                                        .Replace("Coverage End Date", "تاريخ الانتهاء")
                                                                                        .Replace("Remaining Late Dues after pay", "الايام المتبقية")
                                                                                        .Replace("EFinance fees", "مصاريف الخدمة ");
                            log_in.Invoices = Invoices;

                            log_in.UserId = UserId.ToString();
                            log_in.CenterID = LoginedUser.AccountID.ToString();

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                            //fawry
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.ProgramName + "', billRecId='" + log_in.EPay_Bill_Record_ID + "', account_number='" + model.BillingAccount + "', Address='" + log_in.Request_id_inquiry + "',amount='" + log_in.Default_Amount + "',Code='" + log_in.Code + "',paymentAmounts='" + log_in.Total_Amount + "',feesAmounts='" + log_in.AddedMoney + "',RequestIdInquiry='" + log_in.Bill_Number + "' where Id='" + request_id + "'");
                            //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',Address='" + model.BillingAccount + "',amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + log_in.Code + "',paymentAmounts='" + log_in.Default_Amount + "',feesAmounts='" + log_in.AddedMoney + "' where Id='" + request_id + "'");
                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                            L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 4);
                            L.Exeucte();
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            log_in.Account_number = model.BillingAccount;

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + DtMsg.Rows[0][0].ToString() + "',Provider_Response='" + result.ToString() + "' where Id='" + request_id + "'");

                        }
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
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }
                DB.ExecuteNonQuery(ConnectionString2, "electricity_update", e.Message, request_id).ToString();


            }
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            return log_in;

        }

        public TopUpResponse FawryInquiry(int request_Id, string Tele_number)
        {
            SubscriptionChannelsEfinance inquiryResponse = null;
            TopUpResponse topUpResponse = null;

            string responseString = "", baseAddress = "";
            Guid newGuid = Guid.NewGuid();
            string fawryRequestId = newGuid.ToString();
            string message = string.Empty;

            try
            {
                baseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = fawryRequestId,
                    billingAcct = Tele_number,
                    billertypeCode = "606",
                    extraBillingAcct = ""
                };

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput).ToString();
                    streamWriter.Write(json);
                }
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                    fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(responseString);
                    if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                    {
                        var customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                        var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                        var originalAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                        var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                        var extraBillingAcctKey = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey[0]?.Value?.ToString() ?? "";
                        var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();
                        var total = decimal.Parse(originalAmount) + decimal.Parse(fees);
                        message = fawryRes.Response.PresSvcRs.Status.StatusDesc.ToString();
                        var extrabillInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec?.FirstOrDefault().BillInfo?.ExtraBillInfo.ToString();

                        topUpResponse = new TopUpResponse()
                        {
                            parameterInput = Tele_number,
                            inquiry_transaction_id = billref,
                            amount = decimal.Parse(originalAmount),
                            chargeAmount = decimal.Parse(fees),
                            Message = "عملية ناجحة",
                            Code = 200,
                            InfoText = extrabillInfo,
                            StatusText = asyncRequestId
                        };
                    }
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return topUpResponse;
        }

        public TopUpResponse MasaryInquiry(int request_id, string Tele_number, string parameterInput2, string serviceId)
        {
            string responseString = "", baseAddress = "";
            TopUpResponse topUpResponse = null;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = 550;// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = Tele_number.ToString();
                topupRequest.parameterInput2 = parameterInput2;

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
                    responseString = streamReader.ReadToEnd();
                    topUpResponse = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return topUpResponse;
        }

        private TopUpResponse BeeInquiry(int request_id, string Tele_number, string parameterInput2, string serviceId)
        {
            string responseString = "", baseAddress = "";
            TopUpResponse topUpResponse = null;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = 201029;// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = Tele_number.ToString();
                topupRequest.parameterInput2 = parameterInput2;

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
                    responseString = streamReader.ReadToEnd();
                    topUpResponse = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return topUpResponse;
        }
    }
}
