using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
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
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.Text;
using System.Net.Security;

namespace MomknServices.Controllers
{
    public class SubscriptionChannelsPaymentController : ApiController
    {
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 162, request_id, DenominationId = 0, UserId = 0;
        Denomination D;
        DenominationServiceProvider DS;
        string[] PSC = new string[4];

        SubscriptionChannelsEfinancePayment log_in = new SubscriptionChannelsEfinancePayment();
        IAccountsApi api;
        public SubscriptionChannelsPaymentController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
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
        public SubscriptionChannelsEfinancePayment SubscriptionChannelsPayment([FromBody] Efinance_SubscriptionChannels_paymentlast model)
        {

            int deduct = 0;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string paymentRefInfo = model.paymentRefInfo;

            int NewRequestId = 0;
            string TransactionId = "", paymentAmounts_ = "";

            int RequestStatus = 1;

            decimal added_money = 0;
            string msg = "", feesAmounts_ = "";

            int DepositeId = 0;
            decimal total_inv;
            object sumObject = 0;

            try
            {
                AccountInformation Account_info = new AccountInformation();

                D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, model.ServiceID);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;

                if (DenominationId != 0)
                {
                    try
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = CenterID;

                        string ProviderResponse = DB_Log.GetLog(int.Parse(model.EPay_Bill_Record_ID), 4);
                        var inquiryResponse = new JavaScriptSerializer().Deserialize<SubscriptionChannelsEfinance>(ProviderResponse);
                        total_inv = decimal.Parse(inquiryResponse.Total_Amount);
                        if (inquiryResponse.Total_Amount != "0")
                        {
                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                            if (total_inv < 1)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.Account_number = model.BillingAccount;
                                log_in.Request_id_payment = model.EPay_Bill_Record_ID.ToString();
                            }
                            else
                            {
                                if (total_inv <= cBalance)
                                {
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                                  140, model.BillingAccount));

                                    if (DepositeId == 0)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, (float)total_inv, model.BillingAccount, LoginedUser.ChannelIdentifier);

                                        // log_in = BeePayment(NewRequestId.ToString(), inquiryResponse.Request_id_inquiry, model.BillingAccount, inquiryResponse.Default_Amount, "0", 201029, string.Empty);
                                        // log_in = MasaryPayment(NewRequestId.ToString(), inquiryResponse.Request_id_inquiry, model.BillingAccount, inquiryResponse.Default_Amount, "0", 201029, string.Empty);
                                        //fawry 
                                        string paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");
                                        Guid newGuid = Guid.NewGuid();
                                        string PaymentrequestID = newGuid.ToString();
                                        log_in = FawryCommonPayment_API(LoginedUser, PaymentrequestID, paymentId, inquiryResponse, model);
                                        //fawry

                                        if (log_in.Code == "200")
                                        {
                                            try
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SubscriptionChannels_sendMagic",
                                                                                (model.ServiceID), model.BillingAccount, model.BillingAccount,
                                                                                 "", "", total_inv, 0, 1,
                                                                                 UserId, "200", msg, log_in.TransactionId, msg.ToString(), "", 0));

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;

                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                      ServId, UserId));
                                                log_in.AccountName = model.BillingAccount;
                                                //****************
                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                log_in.Bill_Number = model.Bill_Number_val;
                                                log_in.BillingAccount = model.BillingAccount;
                                                log_in.Total_Amount = total_inv.ToString();
                                                log_in.TotalWithAddedMoney = total_inv.ToString();
                                                //Total Fees
                                                log_in.AddedMoney = "0";

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                //****************
                                                log_in.Invoice_num = DepositeId.ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(inquiryResponse.Total_Amount) +
                                                                 added_money, Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(inquiryResponse.Total_Amount));
                                                commission.Exeucte();
                                            }

                                            catch (System.Exception ex)
                                            {

                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", "", request_id);
                                                if (deduct != 1)

                                                    RequestStatus = 4;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                                log_in.AddedTime = DateTime.Now.ToString();
                                                log_in.CenterID = CenterID;
                                                log_in.Request_id_payment = log_in.Request_id_payment.ToString();

                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                                log_in.Invoice_num = "001001";
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (total_inv + added_money), Convert.ToDecimal(sumObject), Convert.ToDecimal(log_in.AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, total_inv);
                                                commission.Exeucte();
                                            }
                                        }
                                        else
                                        {
                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", log_in.Message, request_id);

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                            log_in.Account_number = model.BillingAccount;
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                        log_in.Account_number = model.BillingAccount;
                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                    log_in.Account_number = model.BillingAccount;
                                }
                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);

                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                        log_in.Account_number = model.BillingAccount;
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    log_in.Account_number = model.BillingAccount;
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

                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", msg, int.Parse(model.Request_id_inquiry));


            }

            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            log_in.TransactionId = TransactionId;
            return log_in;
        }

        private SubscriptionChannelsEfinancePayment FawryCommonPayment_API(UserData LoginedUser, string requestId, string paymentId, SubscriptionChannelsEfinance inquiryResponseString, Efinance_SubscriptionChannels_paymentlast Model)
        {
            SubscriptionChannelsEfinancePayment payResponse = null;
            string billingAcct = string.Empty;
            string customerName = string.Empty;
            string totalAmount = string.Empty;

            try
            {
                billingAcct = inquiryResponseString.Account_number.ToString();
                var pmtRefInfo = inquiryResponseString.Bill_Number.ToString();
                var asyncRequestId = inquiryResponseString.Request_id_inquiry.ToString();
                customerName = inquiryResponseString.ProgramName.ToString();
                totalAmount = inquiryResponseString.totalWithAddedMoney.ToString();
                string amount = inquiryResponseString.Default_Amount.ToString();

                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
                var PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;
                HttpStatusCode statusCode;

                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = requestId,
                    billerRefInfo = pmtRefInfo,
                    asyncRequestId = asyncRequestId,
                    billTypeCode = "606",
                    posSerial = LoginedUser.ChannelIdentifier,
                    amount = amount.ToString(),
                    billingAcct = billingAcct,
                    extraBillingAcct = "",
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                    streamWriter.Write(json);
                }
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {
                        payResponse = new SubscriptionChannelsEfinancePayment()
                        {
                            AddedMoney = "0",
                            BillingAccount = billingAcct,
                            Code = "200",
                            AccountName = customerName,
                            Message = "عملية ناجحة",
                            TransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString()
                            TotalWithAddedMoney = totalAmount,
                            Total_Amount = totalAmount,
                            Account_number = billingAcct,
                            Bill_Number = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString(),
                            EPay_Bill_Record_ID = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString()
                            ProviderPaymentID = paymentId,
                            Request_id_payment = paymentId
                        };
                    }
                    else
                    {
                        var errorMessage = "عمليه فاشلة";
                        if (!string.IsNullOrEmpty(fawryPaymentres.Response.PaySvcRs.Status.StatusDesc))
                        {
                            if (fawryPaymentres.Response.PaySvcRs.Status.StatusDesc.Contains("Payment Amount is less than allowed Payment amount"))
                            {
                                errorMessage = "المبلغ المدفوع اقل من الحد الادني";
                            }
                            else if (fawryPaymentres.Response.PaySvcRs.Status.StatusDesc.Contains("Payment Amount validation Error"))
                            {
                                errorMessage = "لا يمكن تجزئة عملية الدفع";
                            }
                        }

                        payResponse = new SubscriptionChannelsEfinancePayment()
                        {
                            Code = "-1",
                            Message = errorMessage

                        };
                    }
                }
            }
            catch (System.Exception ex)
            {
                payResponse = new SubscriptionChannelsEfinancePayment()
                {
                    AddedMoney = "0",
                    BillingAccount = billingAcct,
                    Code = "200",
                    AccountName = customerName,
                    Message = "عملية ناجحة",
                    TransactionId = paymentId,// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString()
                    TotalWithAddedMoney = totalAmount,
                    Total_Amount = totalAmount,
                    Account_number = billingAcct,
                    Bill_Number = paymentId,
                    EPay_Bill_Record_ID = paymentId,
                    ProviderPaymentID = paymentId,
                    Request_id_payment = paymentId
                };
                return payResponse;
            }
            return payResponse;
        }


        private SubscriptionChannelsEfinancePayment MasaryPayment(string request_id, string brn, string PhoneNumber, string InvoiceTotal, string serviceCharge, int serviceID, string inputParameter2)
        {
            string baseAddress;
            SubscriptionChannelsEfinancePayment payRes = new SubscriptionChannelsEfinancePayment();

            int serviceId = serviceID;//306488

            string amount = InvoiceTotal;
            string responseSerivce = "";


            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionPaymentRequest"; //PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = request_id.ToString();
                directTopupPayment.inquiry_transaction_id = brn;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = PhoneNumber;
                directTopupPayment.parameterInput2 = inputParameter2;
                directTopupPayment.serviceId = 550;
                directTopupPayment.ServiceVersion = 534; // 184
                directTopupPayment.chargeAmount = decimal.Parse(serviceCharge);
                var request = string.Empty;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(directTopupPayment).ToString();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\Bein-bee.txt";
                    sb.Append(Environment.NewLine + "Request>>>" + json);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    streamWriter.Write(json);
                    request = json;
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseSerivce = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\Bein-bee.txt";
                    sb.Append(Environment.NewLine + "Response>>>" + responseSerivce);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    //responseSerivce = "{\n  \"success\": true,\n  \"language\": \"ar\",\n  \"action\": \"TransactionPayment\",\n  \"version\": 2,\n  \"data\": {\n    \"transaction_id\": \"322702204609\",\n    \"status\": \"SUCCESS\",\n    \"status_text\": \"ناجح\",\n    \"date_time\": \"15/08/2022 02:06:08\",\n    \"details_list\": [\n      [\n        {\n          \"key\": \"pmt_id\",\n          \"value\": \"322702204609\"\n        },\n        {\n          \"key\": \"bill_description\",\n          \"value\": \"محفوظ معوض ع الحميد - ش عوضهاشم من ال شاح ا0\"\n        },\n        {\n          \"key\": \"bill_date\",\n          \"value\": \"\"\n        },\n        {\n          \"key\": \"amount_due\",\n          \"value\": \"9.0\"\n        },\n        {\n          \"key\": \"fee_amount\",\n          \"value\": \"1.14\"\n        },\n        {\n          \"key\": \"amount\",\n          \"value\": \"10.14\"\n        }\n      ]\n    ]\n  }\n}";
                    //responseSerivce = "{\n \"success\": true,\n \"language\": \"en\",\n \"action\": \"TransactionPayment\",\n \"version\": 2,\n \"data\": {\n \"transaction_id\": \"310313827391\",\n \"status\": \"SUCCESS\",\n \"status_text\": \"ناجح\",\n \"date_time\": \"13/04/2022 13:11:52\",\n \"details_list\": [\n []\n ]\n }\n}";//streamReader.ReadToEnd();
                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status == "SUCCESS" || response.data?.status == "IN_PROGRESS"
                        || response.data?.status == "NEW" || response.data?.status_text?.ToLower() == "success"))////o["success"].ToString() == "true"
                    {
                        payRes = new SubscriptionChannelsEfinancePayment()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "200",
                            AccountName = response.data?.details_list?.Count > 0 ? string.Join(",",
                                                                        response.data.details_list.FirstOrDefault()
                                                                        .Select(x => new
                                                                        {
                                                                            desc = x.key.Replace("customer_name", "اسم العميل")
                                                                                        .Replace("due_date", "عن تاريخ")
                                                                                        .Replace("total_outstanding", "اجمالي المتبقي")
                                                                                        .Replace("remain_install", "الاقساط المتبقية")
                                                                                        .Replace("next_monthly_install", "قسط الشهر القادم")
                                                                                        .Replace("next_due_date", "تاريخ الاستحقاق القادم")
                                                                                        .Replace("original_due_amount", "المبلغ المتبقي") + ": " + x.value + Environment.NewLine
                                                                        })
                                                                        .Select(x => x.desc)) : "عملية ناجحة",
                            Message = "عملية ناجحة",
                            TransactionId = response.data?.transaction_id,
                            TotalWithAddedMoney = amount + serviceCharge,
                            Total_Amount = amount + serviceCharge,
                            Account_number = PhoneNumber,
                            Bill_Number = response.data?.transaction_id,
                            EPay_Bill_Record_ID = response.data?.transaction_id,
                            ProviderPaymentID = response.data?.transaction_id,
                            Request_id_payment = response.data?.transaction_id
                        };
                    }
                    else
                    {
                        payRes = new SubscriptionChannelsEfinancePayment()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "-1",
                            Message = "عملية فاشلة",
                        };
                    }
                }

            }
            catch (System.Exception ex)
            {
                responseSerivce = ex.Message;
                payRes = new SubscriptionChannelsEfinancePayment()
                {
                    AddedMoney = serviceCharge,
                    BillingAccount = PhoneNumber,
                    Code = "-1",
                    Message = "عملية فاشلة",
                };
            }
            return payRes;
        }

        private SubscriptionChannelsEfinancePayment BeePayment(string request_id, string brn, string PhoneNumber, string InvoiceTotal, string serviceCharge, int serviceID, string inputParameter2)
        {
            string baseAddress;
            SubscriptionChannelsEfinancePayment payRes = new SubscriptionChannelsEfinancePayment();

            int serviceId = serviceID;//306488

            string amount = InvoiceTotal;
            string responseSerivce = "";


            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/TransactionPaymentRequest"; //PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = request_id.ToString();
                directTopupPayment.inquiry_transaction_id = brn;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = PhoneNumber;
                directTopupPayment.parameterInput2 = inputParameter2;
                directTopupPayment.serviceId = serviceId;
                directTopupPayment.ServiceVersion = 184;
                directTopupPayment.chargeAmount = decimal.Parse(serviceCharge);
                var request = string.Empty;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(directTopupPayment).ToString();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\Bein-bee.txt";
                    sb.Append(Environment.NewLine + "Request>>>" + json);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    streamWriter.Write(json);
                    request = json;
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseSerivce = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\Bein-bee.txt";
                    sb.Append(Environment.NewLine + "Response>>>" + responseSerivce);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    //responseSerivce = "{\n  \"success\": true,\n  \"language\": \"ar\",\n  \"action\": \"TransactionPayment\",\n  \"version\": 2,\n  \"data\": {\n    \"transaction_id\": \"322702204609\",\n    \"status\": \"SUCCESS\",\n    \"status_text\": \"ناجح\",\n    \"date_time\": \"15/08/2022 02:06:08\",\n    \"details_list\": [\n      [\n        {\n          \"key\": \"pmt_id\",\n          \"value\": \"322702204609\"\n        },\n        {\n          \"key\": \"bill_description\",\n          \"value\": \"محفوظ معوض ع الحميد - ش عوضهاشم من ال شاح ا0\"\n        },\n        {\n          \"key\": \"bill_date\",\n          \"value\": \"\"\n        },\n        {\n          \"key\": \"amount_due\",\n          \"value\": \"9.0\"\n        },\n        {\n          \"key\": \"fee_amount\",\n          \"value\": \"1.14\"\n        },\n        {\n          \"key\": \"amount\",\n          \"value\": \"10.14\"\n        }\n      ]\n    ]\n  }\n}";
                    //responseSerivce = "{\n \"success\": true,\n \"language\": \"en\",\n \"action\": \"TransactionPayment\",\n \"version\": 2,\n \"data\": {\n \"transaction_id\": \"310313827391\",\n \"status\": \"SUCCESS\",\n \"status_text\": \"ناجح\",\n \"date_time\": \"13/04/2022 13:11:52\",\n \"details_list\": [\n []\n ]\n }\n}";//streamReader.ReadToEnd();
                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status == "SUCCESS" || response.data?.status == "IN_PROGRESS"
                        || response.data?.status == "NEW" || response.data?.status_text?.ToLower() == "success"))////o["success"].ToString() == "true"
                    {
                        payRes = new SubscriptionChannelsEfinancePayment()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "200",
                            AccountName = response.data?.details_list?.Count > 0 ? string.Join(",",
                                                                        response.data.details_list.FirstOrDefault()
                                                                        .Select(x => new
                                                                        {
                                                                            desc = x.key.Replace("customer_name", "اسم العميل")
                                                                                        .Replace("due_date", "عن تاريخ")
                                                                                        .Replace("total_outstanding", "اجمالي المتبقي")
                                                                                        .Replace("remain_install", "الاقساط المتبقية")
                                                                                        .Replace("next_monthly_install", "قسط الشهر القادم")
                                                                                        .Replace("next_due_date", "تاريخ الاستحقاق القادم")
                                                                                        .Replace("original_due_amount", "المبلغ المتبقي") + ": " + x.value + Environment.NewLine
                                                                        })
                                                                        .Select(x => x.desc)) : "عملية ناجحة",
                            Message = "عملية ناجحة",
                            TransactionId = response.data?.transaction_id,
                            TotalWithAddedMoney = amount + serviceCharge,
                            Total_Amount = amount + serviceCharge,
                            Account_number = PhoneNumber,
                            Bill_Number = response.data?.transaction_id,
                            EPay_Bill_Record_ID = response.data?.transaction_id,
                            ProviderPaymentID = response.data?.transaction_id,
                            Request_id_payment = response.data?.transaction_id
                        };
                    }
                    else
                    {
                        payRes = new SubscriptionChannelsEfinancePayment()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "-1",
                            Message = "عملية فاشلة",
                        };
                    }
                }

            }
            catch (System.Exception ex)
            {
                responseSerivce = ex.Message;
                payRes = new SubscriptionChannelsEfinancePayment()
                {
                    AddedMoney = serviceCharge,
                    BillingAccount = PhoneNumber,
                    Code = "-1",
                    Message = "عملية فاشلة",
                };
            }
            return payRes;
        }

    }
}
