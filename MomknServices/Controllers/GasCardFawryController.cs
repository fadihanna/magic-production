using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Models.MomknServices.Models.EfinancePrepaidCard;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;
using System.Reflection;
using System.Xml.Serialization;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Security;
using System.Linq;
using System.Security;
using MomknServices.Models.MomknServices.Models.EfinancePrepaidCardFees;
using System.Collections.Generic;
using MomknServices.Client;
using System.Web.Util;
using System.Web.Http.Results;
using System.Web.UI.WebControls;
using MomknServices.Models.MomkenService.Models.Cancel;
using System.Text;
using MomknServices.Models.Efinance;
using MomknServices.Models.FawryDTO.GasFawryPaymentDTO.MomknServices.Models.GasPaymentResDTO;
using MomknServices.Models.FawryDTO.GasFawryPaymentDTO;
using MomknServices.Models.FawryDTO.GasFawryPaymentDTO.MomknServices.Models.FawryDTO.GasInquiryResDTO;
using MomknServices.Models.FawryDTO.GasInquiryReqDTO;
using MomknServices.Models.FawryDTO.GasCancelReqDTO;
using FawryAPI.ElectricityCancellResDTO;
using MomknServices.IntegerationLayer;
using MomknServices.Constants;

namespace MomknServices.Controllers
{
    public class GasCardFawryController : ApiController
    {
        Logging L = new Logging();
        DenominationServiceProvider DS;
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int DenominationId = 0, UserId = 0;

        int ServiceID = 205;

        public Dictionary<string, string> GetCardData(string cardData)
        {
            Dictionary<string, string> cardBuffers = new Dictionary<string, string>();

            if (cardData.Length < 1024)
            {
                cardBuffers.Add("ESCFBT01", cardData);
                return cardBuffers;
            }

            int chunksNum;

            if (cardData.Length % 1024 == 0)
                chunksNum = cardData.Length / 1024;
            else
            {
                chunksNum = (cardData.Length / 1024) + 1;
            }

            for (int i = 1; i <= chunksNum; i++)
            {
                String meterFeedbackKey = "ESCFBT0";
                meterFeedbackKey += i;
                int chunkLength = i * 1024;
                int previousChunkLength = (i - 1) * 1024;
                if (chunkLength > cardData.Length)
                    chunkLength = cardData.Length;
                int cutLength = Math.Min(chunkLength, cardData.Length - previousChunkLength);
                if (cutLength > 1024)
                {
                    cutLength = 1024;
                }
                String chunkData = cardData.Substring(previousChunkLength, cutLength);
                cardBuffers.Add(meterFeedbackKey, chunkData);
            }
            return cardBuffers;
        }

        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinance GasCardInquiry([FromBody] Efinance_Card_model model) // efinance gas card
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\gascardMagicService.txt";
                sb.Append(Environment.NewLine + " GasCArd Inquiry Init>>> " + new JavaScriptSerializer().Serialize(model));
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();

                UserData LoginedUser = new Models.UserData();
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
                UserId = Convert.ToInt32(LoginedUser.UserId);
                string UserName = LoginedUser.UserName;
                string Password = model.Password;
                string CenterID = LoginedUser.AccountID;
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
                string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);
                string TransactionId = "";
                int status = 1;
                int NewRequestId = 0;
                Guid newGuid = Guid.NewGuid();
                string requestID = newGuid.ToString();
                string serviceType = "";
                string billingAccount = model.CardIdentifier + "-" + model.BillingAccount;
                string BillerID = model.BillerID;
                string CardData = model.CardData;
                string CardType = model.CardType;
                CardData = CardData.Replace(" ", "+").Trim();
                string IMIE = LoginedUser.ChannelIdentifier;

                var log_in = new ElectricityCardEfinance();

                int ProviderServiceRequestID = 0;
                int brn = 0;
                string response = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServiceID, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else // active service
                {
                    // Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID, 0, BillerID);
                    Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID, 0, BillerID);

                    if (D != null)
                    {

                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, D.ID, int.Parse(UserId.ToString()));

                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + D.ID + "-BillingAccount:" + billingAccount + "  " + "CardBuffer:" + JsonConvert.SerializeObject(CardData) + " " + "RequestID:" + requestID, ProviderServiceRequestID, 1);
                        L.Exeucte();

                        try
                        {
                            Dictionary<string, string> Card = GetCardData(model.CardData);
                            string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/GasInquiry");
                            ServicePointManager.ServerCertificateValidationCallback = new
                            RemoteCertificateValidationCallback
                            (
                               delegate { return true; }
                            );
                            var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                            httpRequest.ContentType = "application/json";

                            httpRequest.Method = "POST";
                            httpRequest.Timeout = 180000;
                            if (string.IsNullOrEmpty(model.MetaData))
                            {
                                model.MetaData = "";
                            }
                            GasInquiryInputDTO gasInquiryInputDTO = new GasInquiryInputDTO()
                            {
                                requestId = requestID,
                                billingAcct = model.BillingAccount,
                                CardData = Card,
                                GasCompany = model.ElectricityCompany,
                                billTypeCode = D.NameAr,
                                ClientIdentifier = model.ClientIdentifier,
                                MetaData = model.MetaData,
                                AppVersion = "7.13.4",
                                IMEI = LoginedUser.ChannelIdentifier,
                                Serial = LoginedUser.ChannelIdentifier,
                            };
                            if (string.IsNullOrEmpty(model.MetaData))
                            {
                                gasInquiryInputDTO.MetaData = "";
                            }

                            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(gasInquiryInputDTO);
                                streamWriter.Write(json);
                            }
                            HttpStatusCode statusCode;
                            var httpResponse = (HttpWebResponse)httpRequest.GetResponse();

                            statusCode = httpResponse.StatusCode;

                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                response = streamReader.ReadToEnd();
                                L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                                L.Exeucte();
                            }

                            if (statusCode.ToString() == "OK")
                            {
                                GasInquiryResRoot gasCardInquiryResRoot = new GasInquiryResRoot();
                                gasCardInquiryResRoot = new JavaScriptSerializer().Deserialize<GasInquiryResRoot>(response);

                                if (gasCardInquiryResRoot != null && gasCardInquiryResRoot.Response.PresSvcRs.Status.StatusCode == 200)
                                {
                                    string amountDue = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo?.BillSummAmt?.Where(x => x.BillSummAmtCode == "TotalAmtDue")?.FirstOrDefault()?.CurAmt?.Amt.ToString();
                                    log_in.UserId = LoginedUser.UserId.ToString();
                                    log_in.CenterID = LoginedUser.AccountID.ToString();
                                    log_in.AddedTime = DateTime.Now.ToString();
                                    log_in.Account_number = model.CardType;
                                    log_in.AccountName = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                                    log_in.Description = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                                    log_in.Ref_Info = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber;
                                    log_in.Code = "200";
                                    log_in.Message = "عملية ناجحة";
                                    log_in.minAmount = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.PaymentRange.FirstOrDefault().Lower.Amt.ToString();
                                    log_in.maxAmount = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.PaymentRange.FirstOrDefault().Upper.Amt.ToString();
                                    log_in.totalWithAddedMoney = "";
                                    log_in.billingAccount = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillingAcct;
                                    log_in.Total_Amount = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                                    log_in.Request_id_inquiry = ProviderServiceRequestID.ToString();
                                    log_in.AddedMoney = gasCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                                    log_in.AsyncRequestId = gasCardInquiryResRoot.Response.PresSvcRs.AsyncRqUID.ToString();
                                    log_in.customerCode = log_in.billingAccount;
                                    log_in.prepaidAmount = amountDue;
                                    log_in.TotalDeducts = amountDue;
                                    log_in.Test = paymentId;
                                    log_in.CustAddress = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "CustAddress")?.Value?.ToString();
                                    log_in.asyncId = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "asyncId")?.Value?.ToString();
                                    log_in.ActivityName = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "ActivityName")?.Value?.ToString();
                                    log_in.companyName = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "companyName")?.Value?.ToString();
                                    log_in.Inq_TotalCreditAdjustment = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "Inq_TotalCreditAdjustment")?.Value?.ToString();
                                    log_in.NOT_PRINT_INQ_INFO = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "NOT_PRINT_INQ_INFO")?.Value?.ToString();
                                    log_in.CustomerId = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "CustomerId")?.Value?.ToString();
                                    log_in.chargeMaxAmount = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "chargeMaxAmount")?.Value?.ToString();
                                    log_in.CustName = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "CustName")?.Value?.ToString();
                                    log_in.LastChargeValue = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "LastChargeValue")?.Value?.ToString();
                                    log_in.Inq_ErrCodeMsg = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "Inq_ErrCodeMsg")?.Value?.ToString();
                                    log_in.Inq_AvailableCredit = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "Inq_AvailableCredit")?.Value?.ToString();
                                    log_in.meterSerial = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "meterSerial")?.Value?.ToString();
                                    log_in.CRN = gasCardInquiryResRoot?.Response?.PresSvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "CRN")?.Value?.ToString();
                                }
                                else
                                {
                                    log_in.Code = "-1";
                                    log_in.Description = gasCardInquiryResRoot.Response.PresSvcRs?.Status?.StatusDesc + " " +
                                        gasCardInquiryResRoot.Response.PresSvcRs?.Status?.StatusCode;
                                    if (string.IsNullOrEmpty(log_in.Description))
                                    {
                                        log_in.Message = "خطا عام";
                                    }
                                    else
                                        log_in.Message = log_in.Description;

                                }
                            }
                            L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                            L.Exeucte();

                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                    }
                }
                if (string.IsNullOrEmpty(log_in.Description))
                {
                    log_in.Code = "-1";
                    log_in.Message = "خطأ عام";
                    return log_in;
                }
                if (log_in.Code == "200")
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(UserId.ToString()));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                }
                return log_in;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinanceFees GasCardFees([FromBody] Efinance_Card_Calculate_Fees_model model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string ProviderResponse = DB_Log.GetLog(Convert.ToInt32(model.TransactionID), 2);
            var waterCardFawry = JsonConvert.DeserializeObject<ElectricityCardEfinance>(ProviderResponse);
            string Amount = model.Amount;
            Double amount = Convert.ToDouble(Amount);
            Double MinAmount = Convert.ToDouble(model.MinAmount);
            Double MaxAmount = Convert.ToDouble(model.MaxAmount);
            var log_in = new ElectricityCardEfinanceFees();

            string BillRecID = "", AccountName = "", billNumber = "", added_money = "", minAmount = "0", billingAccount = "", totalDeducts = "0", count_trans = "0";

            //   var fees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.PrePaidElectricity, decimal.Parse(model.Amount));
            // var fees = waterCardFawry.AddedMoney;
            var fees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.PrePaidGasFawry, decimal.Parse(model.Amount));

            // string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);

            if (amount > MaxAmount)
            {
                log_in.Code = "-1";
                log_in.Message = "لا يمكن ان تكون القيمة اكبر من " + model.MaxAmount;
                return log_in;
            }
            else if (amount < MinAmount)
            {
                log_in.Code = "-1";
                log_in.Message = "لا يمكن ان تكون القيمة اقل من " + model.MinAmount;
                return log_in;
            }
            try
            {
                var result = "";
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAccount, null, ServiceID, UserId);
                L = new Logging(JsonConvert.SerializeObject(waterCardFawry) + ":" + "FawryFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                L.Exeucte();

                if (waterCardFawry != null)
                {
                    var xx = new List<paymentCardAmounts>();
                    xx.Add(new paymentCardAmounts() { amount = model.Amount, sequence = "1", currentCode = "818" });

                    log_in = new ElectricityCardEfinanceFees()
                    {
                        AddedMoney = (fees).ToString(),
                        Default_Amount = model.Amount,
                        Amount = model.Amount,
                        Total_Amount = Convert.ToString(Convert.ToDecimal(model.Amount) + Convert.ToDecimal(fees)),
                        totalWithAddedMoney = Convert.ToString(Convert.ToDecimal(model.Amount) + Convert.ToDecimal(fees)),
                        EFinance_Fees = fees.ToString(),
                        CardAmount = Convert.ToString(Convert.ToDecimal(model.Amount)),
                        Message = "عملية ناجحة",
                        Code = "200",
                        Invoices = xx,
                        Mobile = model.Mobile,
                        EPay_Bill_Record_ID = model.TransactionID
                    };
                    L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                    L.Exeucte();
                }
                else
                {
                    log_in.Code = "-1";
                    log_in.Message = "خطا عام";
                }
            }
            catch (WebException e)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            return log_in;
        }

        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinancePayment GasCardPayment([FromBody] Efinance_Card_paymentlast model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string billerId = string.Empty;
            string TransactionId = "";
            int status = 4;
            int NewRequestId = 0;
            var log_in = new ElectricityCardEfinancePayment();
            string result = "";
            string PaymentURLAddress = "";
            var pmtid = model.PaymentID;
            string ePay_Bill_Record_ID = model.EPay_Bill_Record_ID;
            string paymentRefInfo = model.PaymentRefInfo;
            var amt = decimal.Parse(model.EfinancePaymentAmt);
            var fees = decimal.Parse(model.EfinanceFees);
            Guid newGuid = Guid.NewGuid();
            string PaymentrequestID = newGuid.ToString();
            string cancelURLAddress = string.Empty;
            string appVersion = "";
            Dictionary<string, string> CardData = GetCardData(model.CardData);
            decimal TotalAmount = 0M;
            GasPaymentInputDTO gasPaymentInputDTO = null;
            Dictionary<string, string> Card = GetCardData(model.CardData);
            string ProviderResponse = DB_Log.GetLog(Convert.ToInt32(model.HostTransactionId), 2);
            var waterCardFawry = JsonConvert.DeserializeObject<ElectricityCardEfinance>(ProviderResponse);

            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServiceID, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                    Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID, 0, model.BillerID); // new
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServiceID, 0, model.BillerID));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        if (D.ID == 730) // petrotrade
                            billerId = "287";
                        else if (D.ID == 731) // tawa
                            billerId = "135";
                        else if (D.ID == 732) // natgas
                            billerId = "187";

                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                        TotalAmount = Convert.ToDecimal(model.EfinancePaymentAmt) + Convert.ToDecimal(model.EfinanceFees);

                        if (TotalAmount <= cBalance)
                        {
                            int brn = 0;
                            string description = string.Empty;
                            int ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, brn, DenominationId, int.Parse(UserId.ToString()));
                            model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(UserId.ToString()), DenominationId);

                            L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "BillingAccount : " + model.BillingAccount + "-DenominationID:" + DenominationId + "-TotalAmount:" + TotalAmount + "-HostTransactionId:" + model.HostTransactionId + "-Balance:" + cBalance + "-Amount:" + amt + "-Fees:" + fees + "-RequestID:" + PaymentrequestID + "-PMTID:" + pmtid, ProviderServiceRequestID, 1);
                            L.Exeucte();

                            NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), ServiceID, float.Parse(model.EfinancePaymentAmt), model.BillingAccount, LoginedUser.ChannelIdentifier);

                            PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/GasPayment");
                            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
                            var httpRequest = (HttpWebRequest)WebRequest.Create(PaymentURLAddress);
                            httpRequest.ContentType = "application/json";
                            httpRequest.Method = "POST";
                            httpRequest.Timeout = 180000;
                            gasPaymentInputDTO = new GasPaymentInputDTO()
                            {
                                InputMethod = "GASSC",
                                GasCompany = model.WaterCompany,
                                imie = LoginedUser.ChannelIdentifier,
                                AppVersion = "7.13.4",
                                CardData = Card,
                                serial = LoginedUser.ChannelIdentifier,
                                mobile = model.Mobile,
                                billrefinfo = model.PaymentRefInfo,
                                billerId = billerId, //"287", // uat               // 
                                billerTypeCode = D.NameAr, //"5611", 
                                amount = model.EfinancePaymentAmt.ToString(),
                                requestId = PaymentrequestID,
                                asyncRequestId = model.AsyncRequestId,
                                billingAcct = model.BillingAccount,
                                paymentId = model.Request_id_inquiry,
                                ClientIdentifier = model.ClientIdentifier,
                                CustAddress = waterCardFawry.CustAddress,
                                ActivityName = waterCardFawry.ActivityName,
                                asyncId = waterCardFawry.asyncId,
                                chargeMaxAmount = waterCardFawry.chargeMaxAmount,
                                companyName = waterCardFawry.companyName,
                                CRN = waterCardFawry.CRN,
                                CustName = waterCardFawry.CustName,
                                CustomerId = waterCardFawry.CustomerId,
                                Inq_AvailableCredit = waterCardFawry.Inq_AvailableCredit,
                                Inq_ErrCodeMsg = waterCardFawry.Inq_ErrCodeMsg,
                                Inq_TotalCreditAdjustment = waterCardFawry.Inq_TotalCreditAdjustment,
                                LastChargeValue = waterCardFawry.LastChargeValue,
                                meterSerial = waterCardFawry.meterSerial,
                                NOT_PRINT_INQ_INFO = waterCardFawry.NOT_PRINT_INQ_INFO
                            };
                            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(gasPaymentInputDTO);
                                streamWriter.Write(json);
                            }
                            HttpStatusCode statusCode;
                            var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                            statusCode = httpResponse.StatusCode;
                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                result = streamReader.ReadToEnd();

                                if (string.IsNullOrEmpty(result))
                                {
                                    log_in.Code = "-1";
                                    log_in.Message = "العملية فاشلة";
                                    return log_in;
                                }
                                L = new Logging(JsonConvert.SerializeObject(result), ProviderServiceRequestID, 4);
                                L.Exeucte();
                            }
                            if (statusCode.ToString() == "OK")
                            {
                                var payment = new JavaScriptSerializer().Deserialize<GasPaymentResRoot>(result);
                                if (payment.Response.PaySvcRs.Status.StatusCode == 81 || payment.Response.PaySvcRs.Status.StatusDesc.Contains("timeout"))
                                {
                                    if (string.IsNullOrEmpty(model.MetaData))
                                    {
                                        model.MetaData = "";
                                    }
                                    log_in = AddChargeQueue(model, CardData, LoginedUser, gasPaymentInputDTO, amt, TotalAmount, PaymentURLAddress, result);
                                    return log_in;
                                }
                                if (payment != null && payment.Response.PaySvcRs.Status.StatusCode == 200)
                                {
                                    ProviderResponse = DB_Log.GetLog(Convert.ToInt32(model.EPay_Bill_Record_ID), 2);
                                    var gasCardFawry = JsonConvert.DeserializeObject<ElectricityCardEfinance>(ProviderResponse);

                                    log_in = new ElectricityCardEfinancePayment()
                                    {
                                        AddedMoney = fees.ToString(),
                                        AddedTime = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt"),
                                        BillingAccount = model.BillingAccount,
                                        Code = "200",
                                        Message = "عمليه ناجحه",
                                        ProviderPaymentID = payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal?.FirstOrDefault().PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(),
                                        Total_Amount = amt.ToString(),
                                        TransactionId = payment.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal?.FirstOrDefault().PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),
                                        Account_number = "",
                                        TotalWithAddedMoney = TotalAmount.ToString(),
                                        Bill_Number = model.Bill_Number_val,
                                        MomknPaymentId = "",
                                        CenterID = LoginedUser.AccountID,
                                        UserId = UserId.ToString(),
                                        Request_id_payment = model.Request_id_inquiry,
                                        CardData = payment.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal?.FirstOrDefault().PmtInfo?.BillEncryptInfo?.ToString(), // card meta data/buffer ---------------------------------------------
                                        PaymentRefInfo = model.PaymentRefInfo,
                                        CardMetaData = payment.Response?.PaySvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "CardMetadata")?.Value.ToString(),
                                        AccountName = gasCardFawry.Description.Replace(";", Environment.NewLine) + ";" + payment.Response.PaySvcRs?.PmtAddRs?.PmtInfoVal?[0].PmtInfo?.ExtraBillInfo,
                                        EPay_Bill_Record_ID = payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal?.FirstOrDefault().PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(),
                                        Invoice_num = payment.Response.PaySvcRs.PmtAddRs?.PmtInfoVal[0]?.PmtInfo?.ExtraBillInfo?.ToString()
                                    };
                                }
                                else
                                {
                                    log_in.Code = "-1";
                                    log_in.Message = payment.Response.PaySvcRs?.Status?.StatusDesc + " " +
                                        payment.Response.PaySvcRs?.Status?.StatusCode;
                                    if (string.IsNullOrEmpty(log_in.Message))
                                        log_in.Message = "خطا عام";
                                }

                                if (log_in.Code == "200")
                                {
                                    int DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "PrepaidCardOnLine_sendMagic", CenterID, log_in.TotalWithAddedMoney, UserId, model.BillingAccount, ServiceID, TotalAmount, fees, string.Empty, description, log_in.TransactionId).ToString());
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), TotalAmount, decimal.Parse(model.EfinancePaymentAmt), decimal.Parse(log_in.AddedMoney), 0, DenominationId.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    log_in.Invoice_num = DepositeId.ToString();
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(model.EfinancePaymentAmt));
                                    commission.Exeucte();
                                    status = 2;
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", status, UserId);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    AddChargeQueue(model, CardData, LoginedUser, gasPaymentInputDTO, amt, TotalAmount, PaymentURLAddress, result, DepositeId);
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                                    status = 3;
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, status, int.Parse(UserId.ToString()));
                                }
                                L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                                L.Exeucte();
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                log_in.BillingAccount = model.BillingAccount;
                            }
                        }
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                }
            }
            catch (WebException e)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            return log_in;
        }
        [HttpPost]
        public ElectricityCardEfinancePayment GasCardCancelPayment([FromBody] Efinance_Card_paymentlast model)
        {
            ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();
            string CenterID = model.CenterID;
            //Payment Log ID
            string request_id_inquiry = model.Request_id_inquiry;

            string CardType = model.CardType;
            string billingAccount = model.BillingAccount;
            //string BillerID = model.BillerID;
            string BillerID = model.BillerID;

            string paymentRefInfo = model.PaymentRefInfo;

            var PmtID = model.PmtID ?? model.Request_id_inquiry;

            try
            {
                var cancelResponse = CancelPayment(PmtID);

                log_in.UserId = UserId.ToString();
                log_in.CenterID = CenterID;

                Cancelation C = new Cancelation();
                C.AccountNumber = billingAccount;
                C.BillingAccount = billingAccount;
                C.CardType = CardType;
                C.PaymentRefInfo = paymentRefInfo;
                C.RequestIdInquiry = request_id_inquiry;
                C.ServiceId = BillerID;
                C.ServId = ServiceID;
                C.UserId = UserId;
                C.CenterId = CenterID;
                C.PaymentHostTransactionId = model.HostTransactionId;

                log_in.Code = cancelResponse.ToString();
                if (log_in.Code == "200")
                    log_in.Message = "فشلت العملية وتم استرداد القيمة";
                else if (log_in.Code == "-206")
                    log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                else if (log_in.Code == "-205")
                    log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                else if (log_in.Code == "-207")
                    log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                else if (log_in.Code == "-208")
                    log_in.Message = " يوجد طلب إلغاء سابقاً " + request_id_inquiry;
                else
                {
                    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    log_in.Code = "-203";
                    log_in.BillingAccount = billingAccount;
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
                        log_in.Message = GetData.SetMessage(e.Message, ServiceID);
                    }
                }
                else
                {
                    log_in.Message = e.Message;

                    log_in.Code = "-203";
                }
            }
            return log_in;

        }
        [HttpPost]
        public MainResponse Confirm(string paymentId, string Language = "ar")
        {
            MainResponse M = new Models.MainResponse();
            try
            {
                var query = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "delete from CardQueue where PaymentId = " + "'" + paymentId + "'");
                var insert = DB.ExecuteScalar(ConnectionString2, "AddCardConfirm", paymentId, 1, DateTime.Now);

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                M.Message = DtMsg.Rows[0][1].ToString();
                M.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            }
            catch
            {
                var cancelResponse = CancelPayment(paymentId);
                M.Message = "خطأ عام";
                M.Code = cancelResponse;
            }
            return M;
        }

        private int CancelPayment(string paymentId)
        {
            try
            {
                string providerTransactionId = string.Empty;

                string cancelURL = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "SELECT CancelURL FROM CardQueue where PaymentId=" + paymentId).ToString();
                // request body
                string requestBody = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "SELECT Request FROM CardQueue where PaymentId=" + paymentId).ToString();
                ServicePointManager.ServerCertificateValidationCallback = new
                                  RemoteCertificateValidationCallback
                                  (
                                     delegate { return true; }
                                  );
                var http = (HttpWebRequest)WebRequest.Create(new Uri(cancelURL));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;
                HttpStatusCode statusCode;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    streamWriter.Write(requestBody);
                }

                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string result = streamReader.ReadToEnd();
                    var cancel = new JavaScriptSerializer().Deserialize<ElectricityCancelResRoot>(result);

                    if (cancel.Response.PaySvcRs.Status.StatusCode == "200" /*|| cancel.Response.PaySvcRs.Status.StatusCode == "2602"*/)
                    {
                        int centerId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "SELECT CenterId FROM CardQueue where PaymentId = " + "'" + paymentId + "'"));
                        string invoiceId = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select InvoiceId from CardQueue where PaymentId =" + "'" + paymentId + "'").ToString();
                        decimal income = 0M;
                        int Qty = 1;
                        decimal amount = Convert.ToDecimal(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "SELECT Amount FROM CardQueue where PaymentId = " + "'" + paymentId + "'"));
                        if (amount != 0)
                        {
                            var finalAmount = amount - income;
                            int refund = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "insertRefundTBLPortal", centerId, "", finalAmount));
                            string currentDate = DateTime.Now.ToString("d-M-yyyy");

                            try
                            {
                                if (!string.IsNullOrEmpty(invoiceId))
                                {
                                    providerTransactionId = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "SELECT top 1 providertransactionId FROM Balance nolock where invid=" + invoiceId + "and providerid = 6 order by 1 desc").ToString();
                                    invoiceId = providerTransactionId;
                                }
                            }
                            catch { }
                            string Description = $"رد حركة شحن كارت الغاز يوم | AUTO_REFUND {currentDate} عدد: {Qty} رقم عملية: {invoiceId} بقيمة ({amount})";
                            int refundfinal = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "RefundFailedTrandactions", Description));
                        }
                        removeQueue(paymentId);
                    }
                    return int.Parse(cancel.Response.PaySvcRs.Status.StatusCode);
                }
            }
            catch (Exception ex)
            {
                return -1;
                throw ex;
            }
        }
        private void removeQueue(string paymentId)
        {
            try
            {
                var query = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "delete from CardQueue where PaymentId = " + "'" + paymentId + "'");
                var query2 = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update  CardHistory set IsSuccess = " + 0 + "where PaymentId = " + "'" + paymentId + "'"); // 0 failed trans and was canceled
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private ElectricityCardEfinancePayment AddChargeQueue(Efinance_Card_paymentlast model, Dictionary<string, string> CardData, UserData LoginedUser, GasPaymentInputDTO gasPaymentInputDTO, decimal amt, decimal TotalAmount, string PaymentURLAddress, string result, int invoiceId = 0)
        {
            ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();
            string cancelURLAddress = "http://45.240.88.121:8900/api/Fawry/GasCancel";
            if (string.IsNullOrEmpty(model.MetaData))
            {
                model.MetaData = "";
            }
            Guid newGuid = Guid.NewGuid();
            string cancelRequestID = newGuid.ToString();

            GasCancelInputdto gascancelInputdto = new GasCancelInputdto()
            {
                CardData = CardData,
                AppVersion = "7.13.4",
                GasCompany = model.WaterCompany,
                ClientIdentifier = model.ClientIdentifier,
                billingAcct = model.BillingAccount,
                serial = LoginedUser.ChannelIdentifier,
                imie = LoginedUser.ChannelIdentifier,
                requestId = cancelRequestID,
                billrefInfo = model.PaymentRefInfo,
                vendorIdentifier = model.vendorIdentifier,
                sectorIdentifier = model.sectorIdentifier,
                meterIdentifier = model.meterIdentifier,
                amount = Convert.ToString(amt),
                billTypeCode = gasPaymentInputDTO.billerTypeCode,
                paymentId = model.Request_id_inquiry,
                InputMethod = "GASSC",
                asyncRequestId = model.AsyncRequestId,
                MetaData = model.MetaData,
                CustAddress = gasPaymentInputDTO.CustAddress,
                ActivityName = gasPaymentInputDTO.ActivityName,
                asyncId = gasPaymentInputDTO.asyncId,
                chargeMaxAmount = gasPaymentInputDTO.chargeMaxAmount,
                companyName = gasPaymentInputDTO.companyName,
                CRN = gasPaymentInputDTO.CRN,
                CustName = gasPaymentInputDTO.CustName,
                CustomerId = gasPaymentInputDTO.CustomerId,
                Inq_AvailableCredit = gasPaymentInputDTO.Inq_AvailableCredit,
                Inq_ErrCodeMsg = gasPaymentInputDTO.Inq_ErrCodeMsg,
                Inq_TotalCreditAdjustment = gasPaymentInputDTO.Inq_TotalCreditAdjustment,
                LastChargeValue = gasPaymentInputDTO.LastChargeValue,
                meterSerial = gasPaymentInputDTO.meterSerial,
                NOT_PRINT_INQ_INFO = gasPaymentInputDTO.NOT_PRINT_INQ_INFO
            };
            DateTime chargeDate = DateTime.Now;
            int chargeQueue = Convert.ToInt32(
             DB.ExecuteScalar(ConnectionString2, "AddChargeQueue", LoginedUser.AccountID, UserId,
            JsonConvert.SerializeObject(gascancelInputdto), JsonConvert.SerializeObject(result), PaymentURLAddress, cancelURLAddress, chargeDate.ToString(), model.Request_id_inquiry, TotalAmount, invoiceId));
            log_in.Code = "-1";
            log_in.Message = "خطأ عام سيتم الغاء العملية";
            return log_in;
        }
    }
}

