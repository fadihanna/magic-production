using FawryAPI.ElectricityCancellResDTO;
using MomknServices.Classes;
using MomknServices.Constants;
using MomknServices.DBLayer;
using MomknServices.IntegerationLayer;
using MomknServices.Models;
using MomknServices.Models.FawryDTO.WaterCancelReqDTO;
using MomknServices.Models.FawryDTO.WaterFawryPaymentDTO;
using MomknServices.Models.FawryDTO.WaterInquiryReqDTO;
using MomknServices.Models.FawryDTO.WaterInquiryResDTO;
using MomknServices.Models.FawryDTO.WaterPaymentResDTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.Controllers
{
    public class WaterCardFawryController : ApiController
    {
        Logging L = new Logging();
        DenominationServiceProvider DS;
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int DenominationId = 0, UserId = 0;

        int ServiceID = 203;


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
        public ElectricityCardEfinance WaterCardInquiry([FromBody] Efinance_Card_model model) // fawry Water card
        {
            try
            {
                UserData LoginedUser = new Models.UserData();
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
                UserId = Convert.ToInt32(LoginedUser.UserId);
                string UserName = LoginedUser.UserName;
                string Password = model.Password;
                string CenterID = LoginedUser.AccountID;
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\watercardMagicService.txt";
                sb.Append(Environment.NewLine + " WaterCArd Inquiry Init>>> " + new JavaScriptSerializer().Serialize(model));
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();

                string TransactionId = "";
                int status = 1;
                int NewRequestId = 0;

                Guid newGuid = Guid.NewGuid();
                string requestID = newGuid.ToString();

                string serviceType = "";
                string billingAccount = string.Empty;
                string BillerID = model.BillerID;
                string CardData = model.CardData;
                string CardType = model.CardType;
                CardData = CardData.Replace(" ", "+").Trim();
                string IMIE = LoginedUser.ChannelIdentifier;
                string SuccessMessage = "";
                string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);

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
                    Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID, 0, BillerID);

                    if (D != null)
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, ServiceID, int.Parse(UserId.ToString()));

                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + model.BillingAccount + "  " + "CardBuffer:" + JsonConvert.SerializeObject(model.CardData) + " " + "RequestID:" + requestID, ProviderServiceRequestID, 1);
                        L.Exeucte();

                        try
                        {
                            Dictionary<string, string> Card = GetCardData(model.CardData);

                            string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/WaterInquiry");
                            ServicePointManager.ServerCertificateValidationCallback = new
                            RemoteCertificateValidationCallback
                            (
                               delegate { return true; }
                            );
                            var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                            httpRequest.ContentType = "application/json";

                            httpRequest.Method = "POST";
                            httpRequest.Timeout = 120000;
                            //httpRequest.ContentLength = 0;
                            if (string.IsNullOrEmpty(model.MetaData))
                            {
                                model.MetaData = "";
                            }
                            WaterInquiryInputDTO waterInquiryInputDTO = new WaterInquiryInputDTO()
                            {
                                requestId = requestID,
                                billingAcct = model.BillingAccount,
                                CardData = Card,
                                WaterCompany = model.ElectricityCompany,
                                meterIdentifier = model.MeterIdentifier,
                                billTypeCode = "575",
                                vendorIdentifier = model.VendorIdentifier,
                                ClientIdentifier = model.ClientIdentifier,
                                sectorIdentifier = model.SectorIdentifier,
                                MetaData = model.MetaData,
                                AppVersion = "3.10.252.444",
                                IMEI = LoginedUser.ChannelIdentifier,
                                Serial = LoginedUser.ChannelIdentifier,
                                InputMethod = "WSC",
                                ClientTerminalSeqId = paymentId
                            };

                            if (string.IsNullOrEmpty(model.MetaData))
                            {
                                waterInquiryInputDTO.MetaData = "";
                            }

                            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(waterInquiryInputDTO);
                                streamWriter.Write(json);
                            }
                            HttpStatusCode statusCode;

                            var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                            statusCode = httpResponse.StatusCode;

                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                response = streamReader.ReadToEnd();
                                // response = "{\"Response\":{\"SignonRs\":{\"ClientDt\":\"2024-09-04T08:22:17.198\",\"CustLangPref\":\"ar-eg\",\"ServerDt\":\"2024-09-04T14:35:46.934\",\"Language\":\"ar-eg\",\"SignonProfile\":{\"Sender\":\"FNFC\",\"Receiver\":\"FNFC_MOB\",\"MsgCode\":\"BillInqRs\",\"Version\":\"V1.0\"}},\"PresSvcRs\":{\"RqUID\":\"03a4f4cc-ce46-488b-b424-8ac9dc0452f6\",\"AsyncRqUID\":\"00569c2e-1f52-45c2-9ef8-2cde72c01e55\",\"MsgRqHdr\":{\"NetworkTrnInfo\":{\"OriginatorCode\":\"FNFC\",\"TerminalId\":\"108146\"},\"CustomProperties\":{\"CustomProperty\":[{\"Key\":\"ClientIdentifier\",\"Value\":\"\"},{\"Key\":\"ElectrictyCompany\",\"Value\":\"1GM\"},{\"Key\":\"PosSerialNumber\",\"Value\":\"352019336276542\"},{\"Key\":\"IMEI\",\"Value\":\"352019336276542\"},{\"Key\":\"AppVer\",\"Value\":\"7.13.4\"},{\"Key\":\"ESCFBT01\",\"Value\":\"H4sIAAAAAAAAAO2XaW4bMQyFr8RNIvmT2u5/pNKJ09iBXBdoDTSoPgPm+Gl51jIzVKdu1ketHdfQIGcoTFy5whtSZIjSKJxX5arVojTfazGKyoCH7Nrfsuboah0nLSfHOa2tkFmCY5lnk25Y0iR7McBBba7eBxCqx4hVHztf+78D1KD6nfJinvmvAl1zhkJ7RK6D5MAASsEa7ODtWf9TZxMqVgKdJOepjBWIRaOhNdBn/mSzuVldYTnZC0vrwiZT88uhKjKtnG3v+bfqyEXSyKWcLKHK3r0R0AjnFT4KFS5gNTvQLkazjcVcYnnkcgJGCHJd3mpt2GBMd4S2OufgCVrNFR/NeUzw4a0vRGZcdQ6eLqMBzVXHKNNKqyCgaWd/Ov9/Z5WP//E//sf/+B//7+VPPSshEGi+UR1Na+Z1ypL5nVO+/SdnWfIRm/f1fnXp/Bp7foACBTITuRaReiYw+OrxfQ86X1JfzpwsLtEDOCPxIDIgAcH5oCX+Irf+D7jfP4Gf+R4u2TWQhrdtHtaip5n1rf3nfdq/nJdua9c3L946vgb7cqJ622eY86QbtW3VvlURbaPSVuWtKlu1bNW6VXWr2lZ1fHASyMcaOvwsxI/flyh8eW7d17vERtLf45KMbLR+a7ccDofD4XA4HA6Hw+FwOPyL/AAdUsbUACAAAA==\"},{\"Key\":\"ESCFBT01\",\"Value\":\"H4sIAAAAAAAAAO2XaW4bMQyFr8RNIvmT2u5/pNKJ09iBXBdoDTSoPgPm+Gl51jIzVKdu1ketHdfQIGcoTFy5whtSZIjSKJxX5arVojTfazGKyoCH7Nrfsuboah0nLSfHOa2tkFmCY5lnk25Y0iR7McBBba7eBxCqx4hVHztf+78D1KD6nfJinvmvAl1zhkJ7RK6D5MAASsEa7ODtWf9TZxMqVgKdJOepjBWIRaOhNdBn/mSzuVldYTnZC0vrwiZT88uhKjKtnG3v+bfqyEXSyKWcLKHK3r0R0AjnFT4KFS5gNTvQLkazjcVcYnnkcgJGCHJd3mpt2GBMd4S2OufgCVrNFR/NeUzw4a0vRGZcdQ6eLqMBzVXHKNNKqyCgaWd/Ov9/Z5WP//E//sf/+B//7+VPPSshEGi+UR1Na+Z1ypL5nVO+/SdnWfIRm/f1fnXp/Bp7foACBTITuRaReiYw+OrxfQ86X1JfzpwsLtEDOCPxIDIgAcH5oCX+Irf+D7jfP4Gf+R4u2TWQhrdtHtaip5n1rf3nfdq/nJdua9c3L946vgb7cqJ622eY86QbtW3VvlURbaPSVuWtKlu1bNW6VXWr2lZ1fHASyMcaOvwsxI/flyh8eW7d17vERtLf45KMbLR+a7ccDofD4XA4HA6Hw+FwOPyL/AAdUsbUACAAAA==\"},{\"Key\":\"CustAddress\",\"Value\":\"               الدير القليوبية\"},{\"Key\":\"asyncId\",\"Value\":\"6616c00a-83ba-41f7-a1c9-7bd028c27e21\"},{\"Key\":\"ActivityName\",\"Value\":\"منزلى\"},{\"Key\":\"companyName\",\"Value\":\"GasMasr\"},{\"Key\":\"Inq_TotalCreditAdjustment\",\"Value\":\"0.00\"},{\"Key\":\"IMEI\",\"Value\":\"352019336276542\"},{\"Key\":\"NOT_PRINT_INQ_INFO\",\"Value\":\"true\"},{\"Key\":\"AppVer\",\"Value\":\"7.13.4\"},{\"Key\":\"CustomerId\",\"Value\":\"8259\"},{\"Key\":\"chargeMaxAmount\",\"Value\":\"2000.00\"},{\"Key\":\"PosSerialNumber\",\"Value\":\"352019336276542\"},{\"Key\":\"CustName\",\"Value\":\"جمال ابراهيم السيد الشرقاوى\"},{\"Key\":\"LastChargeValue\",\"Value\":\"550.00\"},{\"Key\":\"Inq_ErrCodeMsg\",\"Value\":\"Success\"},{\"Key\":\"Inq_AvailableCredit\",\"Value\":\"3776.56\"},{\"Key\":\"ElectrictyCompany\",\"Value\":\"1GM\"},{\"Key\":\"meterSerial\",\"Value\":\"62073\"},{\"Key\":\"CRN\",\"Value\":\"11/20/15/08/13/001\"}]}},\"Status\":{\"StatusCode\":200,\"Severity\":\"Info\",\"StatusDesc\":\"Success.\"},\"BillInqRs\":{\"CustId\":[],\"IncOpenAmt\":true,\"DeliveryMethod\":\"MOB\",\"BillRec\":[{\"BillingAcct\":\"wsiM1mwf16KTBQ==\",\"BillerId\":\"100\",\"BillTypeCode\":597,\"BillRefNumber\":\"70a6ae9d-d5d1-4a41-a26d-2b21e9180076\",\"BillInfo\":{\"BillSummAmt\":[{\"BillSummAmtCode\":\"TotalAmtDue\",\"CurAmt\":{\"Amt\":10.00,\"CurCode\":\"EGP\"}},{\"BillSummAmtCode\":\"Fees\",\"CurAmt\":{\"Amt\":3.00,\"CurCode\":\"EGP\"}}],\"PaymentRange\":[{\"Lower\":{\"Amt\":1.00,\"CurCode\":\"EGP\"},\"Upper\":{\"Amt\":100000.00,\"CurCode\":\"EGP\"}}],\"RulesAwareness\":\"petrotrade Gas\",\"ExtraBillInfo\":\"اسم العميل: جمال ابراهيم السيد الشرقاوى;كود العميل: 11/20/15/08/13/001;رقم العداد: 62073;تاريخ اخر شحنة: 04/10/2024 12:43:18 PM;اجمالي تسوية الخصم: 0.00;إجمالي الغرامات: 0.00;\"},\"BillStatus\":\"BillUnpaid\"}]}}}}";

                                sb = new StringBuilder();
                                sb.Append(Environment.NewLine + " WaterCArd Inquiry>>> " + new JavaScriptSerializer().Serialize(waterInquiryInputDTO));
                                sb.Append(Environment.NewLine + " WaterCArd Inquiry>>> " + response);
                                File.AppendAllText(filePath, sb.ToString());
                                sb.Clear();

                                if (statusCode.ToString() == "OK")
                                {
                                    WaterCardInquiryRes waterCardInquiryResRoot = new WaterCardInquiryRes();
                                    waterCardInquiryResRoot = new JavaScriptSerializer().Deserialize<WaterCardInquiryRes>(response);

                                    if (waterCardInquiryResRoot != null && waterCardInquiryResRoot.Response.PresSvcRs.Status.StatusCode == 200)
                                    {
                                        string amountDue = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo?.BillSummAmt?.Where(x => x.BillSummAmtCode == "TotalAmtDue")?.FirstOrDefault()?.CurAmt?.Amt.ToString();

                                        log_in.UserId = UserId.ToString();
                                        log_in.CenterID = CenterID.ToString();
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.Account_number = model.CardType;
                                        log_in.AccountName = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                        log_in.Description = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                        log_in.Ref_Info = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillRefNumber;
                                        log_in.Code = "200";
                                        log_in.Message = "عملية ناجحة";
                                        log_in.minAmount = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.PaymentRange[0].Lower.Amt.ToString();
                                        log_in.maxAmount = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.PaymentRange[0].Upper.Amt.ToString();
                                        log_in.totalWithAddedMoney = "";
                                        log_in.billingAccount = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillingAcct;
                                        log_in.Total_Amount = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                                        log_in.Test = paymentId;
                                        log_in.Request_id_inquiry = ProviderServiceRequestID.ToString();
                                        log_in.AddedMoney = waterCardInquiryResRoot.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                                        log_in.AsyncRequestId = waterCardInquiryResRoot.Response.PresSvcRs.AsyncRqUID.ToString();
                                        log_in.customerCode = log_in.billingAccount;
                                        log_in.prepaidAmount = amountDue;
                                        log_in.TotalDeducts = amountDue;
                                        //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                                    }
                                    else
                                    {
                                        log_in.Code = "-1";
                                        log_in.Description = waterCardInquiryResRoot.Response.PresSvcRs?.Status?.StatusDesc + " " +
                                            waterCardInquiryResRoot.Response.PresSvcRs?.Status?.StatusCode;
                                        if (string.IsNullOrEmpty(log_in.Description))
                                        {
                                            log_in.Message = "خطا عام";
                                        }
                                        else
                                            log_in.Message = log_in.Description;

                                    }
                                }
                            }

                            L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                            L.Exeucte();
                        }
                        catch (Exception e)
                        {

                            L = new Logging(e.Message, ProviderServiceRequestID, 4);
                            L.Exeucte();

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(UserId.ToString()));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                    }
                }


                /*if (string.IsNullOrEmpty(log_in.Description))
                {
                    log_in.Code = "-1";
                    log_in.Message = "هذا ليس كارت شحن";
                    return log_in;
                }*/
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
        public ElectricityCardEfinanceFees WaterCardCalculateFees([FromBody] Efinance_Card_Calculate_Fees_model model)
        {

            StringBuilder sb = new StringBuilder();
            var filePath = @"C:\DB\watercardMagicService.txt";
            sb.Append(Environment.NewLine + " WaterCArd Fees Init>>> " + new JavaScriptSerializer().Serialize(model));
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            model.Mobile = string.IsNullOrEmpty(model.Mobile) ? "0128" + GetData.GenerateRandomNumeric(7).ToString() : model.Mobile;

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
            // string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);

            var fees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.PrePaidWaterFawry, decimal.Parse(model.Amount));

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
                        // Request_id_inquiry = model.Test.ToString(),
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
        public ElectricityCardEfinancePayment WaterCardPayment([FromBody] Efinance_Card_paymentlast model)
        {
            StringBuilder sb = new StringBuilder();
            var filePath = @"C:\DB\watercardMagicService.txt";
            sb.Append(Environment.NewLine + " WaterCArd Payment Init>>> " + new JavaScriptSerializer().Serialize(model));
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            model.Mobile = string.IsNullOrEmpty(model.Mobile) ? "0128" + GetData.GenerateRandomNumeric(7).ToString() : model.Mobile;
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string BillerTypeCode = "575";

            string TransactionId = "";
            int status = 4;
            int NewRequestId = 0;
            var log_in = new ElectricityCardEfinancePayment();
            string result = "";
            string PaymentURLAddress = "";
            string paymentRefInfo = model.PaymentRefInfo;
            string cancelURLAddress = string.Empty;

            var amt = decimal.Parse(model.EfinancePaymentAmt);
            // var fees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.PrePaidElectricity, amt);
            var fees = decimal.Parse(model.EfinanceFees);
            Guid newGuid = Guid.NewGuid();
            string PaymentrequestID = newGuid.ToString();
            Dictionary<string, string> Card = GetCardData(model.CardData);
            WaterPaymentInputDTO waterPaymentInputDTO = null;
            decimal TotalAmount = 0M;
            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServiceID, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServiceID, 0, model.BillerID));

                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {

                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                        TotalAmount = Convert.ToDecimal(model.EfinancePaymentAmt) + Convert.ToDecimal(model.EfinanceFees);

                        if (TotalAmount <= cBalance)
                        {
                            int brn = 0;
                            string description = string.Empty;
                            int ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, brn, DenominationId, int.Parse(UserId.ToString()));
                            model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(UserId.ToString()), DenominationId);

                            L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "BillingAccount : " + model.BillingAccount + "-DenominationID:" + DenominationId + "-TotalAmount:" + TotalAmount + "-HostTransactionId:" + model.HostTransactionId + "-Balance:" + cBalance + "-Amount:" + amt + "-Fees:" + fees + "-RequestID:" + PaymentrequestID + "-PMTID:" + model.Request_id_inquiry, ProviderServiceRequestID, 1);
                            L.Exeucte();

                            NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), ServiceID, float.Parse(model.EfinancePaymentAmt), model.BillingAccount, LoginedUser.ChannelIdentifier);

                            PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/WaterPayment");
                            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });

                            var http = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));
                            http.ContentType = "application/json";
                            http.Method = "POST";
                            http.Timeout = 180000;
                            //http.ContentLength = 0;
                            if (string.IsNullOrEmpty(model.MetaData))
                            {
                                model.MetaData = "";
                            }
                            waterPaymentInputDTO = new WaterPaymentInputDTO()
                            {
                                serial = LoginedUser.ChannelIdentifier,
                                mobile = model.Mobile,
                                billrefinfo = paymentRefInfo, //"f61b92e8-6c0d-4fe1-8fc7-08d93dceb761",//paymentRefInfo,
                                billerId = "567", // uat //"100", //"100",//model.BillerID,//////////////////////////////////////////////////////////////////////////
                                billerTypeCode = BillerTypeCode/*model.BillerID*//*"616"*/, // uat 
                                amount = amt.ToString(),
                                requestId = PaymentrequestID, // "78219e72-750e-4d4a-a891-c8c0ab12c842",,
                                billingAcct = model.BillingAccount,//"4CF16A2069C436010E0E",//,
                                vendorIdentifier = model.vendorIdentifier,// ,//,
                                sectorIdentifier = model.sectorIdentifier, //"0",//
                                meterIdentifier = model.meterIdentifier,//"0",
                                paymentId = model.Request_id_inquiry, //"CD214011129",
                                asyncRequestId = model.AsyncRequestId,
                                InputMethod = "WSC",
                                cardData = Card,
                                imie = LoginedUser.ChannelIdentifier,
                                AppVersion = "3.10.252.444",
                                ClientIdentifier = model.ClientIdentifier,
                                WaterCompany = model.WaterCompany,
                                MetaData = model.MetaData,
                            };

                            if (string.IsNullOrEmpty(model.MetaData))
                            {
                                waterPaymentInputDTO.MetaData = "";
                            }

                            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(waterPaymentInputDTO);
                                streamWriter.Write(json);
                            }
                            HttpStatusCode statusCode;
                            var httpResponse = (HttpWebResponse)http.GetResponse();
                            statusCode = httpResponse.StatusCode;
                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {

                                result = streamReader.ReadToEnd();
                                L = new Logging(JsonConvert.SerializeObject(result), ProviderServiceRequestID, 4);
                                L.Exeucte();
                                sb = new StringBuilder();
                                sb.Append(Environment.NewLine + " WaterCArd Payment>>> " + PaymentURLAddress);
                                sb.Append(Environment.NewLine + " WaterCArd Payment>>> " + result);
                                File.AppendAllText(filePath, sb.ToString());
                                sb.Clear();

                                if (statusCode.ToString() == "OK")
                                {

                                    var payment = new JavaScriptSerializer().Deserialize<WaterCardPaymentResRoot>(result);

                                    if (payment.Response.PaySvcRs.Status.StatusCode == 81 || payment.Response.PaySvcRs.Status.StatusDesc.Contains("timeout"))
                                    {
                                        cancelURLAddress = "http://45.240.88.121:8900/api/Fawry/WaterCancel";

                                        if (string.IsNullOrEmpty(model.MetaData))
                                        {
                                            model.MetaData = "";
                                        }
                                        newGuid = Guid.NewGuid();
                                        string cancelRequestID = newGuid.ToString();

                                        watercancelInputdto watercancelInputdto = new watercancelInputdto()
                                        {
                                            CardData = Card,
                                            AppVersion = waterPaymentInputDTO.AppVersion,
                                            WaterCompany = model.WaterCompany,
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
                                            billTypeCode = BillerTypeCode,
                                            paymentId = model.Request_id_inquiry,
                                            InputMethod = "WSC",
                                            asyncRequestId = model.AsyncRequestId,
                                            MetaData = model.MetaData
                                        };
                                        DateTime chargeDate = DateTime.Now;
                                        int chargeQueue = Convert.ToInt32(
                                         DB.ExecuteScalar(ConnectionString2, "AddChargeQueue", CenterID, UserId,
                                       JsonConvert.SerializeObject(watercancelInputdto), JsonConvert.SerializeObject(result), PaymentURLAddress, cancelURLAddress, chargeDate.ToString(), model.Request_id_inquiry, Convert.ToDecimal(log_in.TotalWithAddedMoney), 0));
                                        log_in.Code = "-1";
                                        return log_in;
                                    }

                                    if (payment != null && payment.Response.PaySvcRs.Status.StatusCode == 200)
                                    {
                                        newGuid = Guid.NewGuid();
                                        string cancelRequestID = newGuid.ToString();


                                        cancelURLAddress = "http://45.240.88.121:8900/api/Fawry/WaterCancel";

                                        if (string.IsNullOrEmpty(model.MetaData))
                                        {
                                            model.MetaData = "";
                                        }
                                        watercancelInputdto watercancelInputdto = new watercancelInputdto()
                                        {
                                            CardData = Card,
                                            AppVersion = waterPaymentInputDTO.AppVersion,
                                            WaterCompany = model.WaterCompany,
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
                                            billTypeCode = BillerTypeCode,
                                            paymentId = model.Request_id_inquiry,
                                            InputMethod = "WSC",
                                            asyncRequestId = model.AsyncRequestId,
                                            MetaData = model.MetaData
                                        };

                                        string ProviderResponse = DB_Log.GetLog(Convert.ToInt32(model.EPay_Bill_Record_ID), 2);
                                        var electricityCardFawry = JsonConvert.DeserializeObject<ElectricityCardEfinance>(ProviderResponse);

                                        log_in = new ElectricityCardEfinancePayment()
                                        {
                                            AddedMoney = fees.ToString(),
                                            AddedTime = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt"),
                                            BillingAccount = model.BillingAccount,
                                            Code = "200",
                                            Message = "عمليه ناجحه",
                                            ProviderPaymentID = payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(), //model.Request_id_inquiry,
                                            Total_Amount = amt.ToString(),
                                            TransactionId = payment.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),//model.Request_id_inquiry,
                                            Account_number = "",
                                            TotalWithAddedMoney = (amt + fees).ToString(),
                                            Bill_Number = model.Bill_Number_val,
                                            MomknPaymentId = "",
                                            CenterID = CenterID,
                                            UserId = UserId.ToString(),
                                            Request_id_payment = model.Request_id_inquiry, //pmtid,
                                            CardData = payment.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal?.FirstOrDefault().PmtInfo?.BillEncryptInfo?.ToString(), // card meta data/buffer ---------------------------------------------
                                            PaymentRefInfo = model.PaymentRefInfo,
                                            CardMetaData = payment.Response?.PaySvcRs?.MsgRqHdr?.CustomProperties?.CustomProperty?.FirstOrDefault(x => x.Key == "CardMetadata")?.Value.ToString(),
                                            AccountName = electricityCardFawry.Description.Replace(";", Environment.NewLine) + ";" + payment.Response.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtInfo?.ExtraBillInfo,
                                            EPay_Bill_Record_ID = payment.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString()
                                            ,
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
                                }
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

                                AddChargeQueue(model, Card, LoginedUser, waterPaymentInputDTO, amt, TotalAmount, PaymentURLAddress, result, DepositeId);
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

            catch (WebException e)
            {
                StringBuilder sbb = new StringBuilder();
                var filePathh = @"C:\DB\watercardMagicService.txt";
                sbb.Append(Environment.NewLine + "response payment exceptionn=>>>>> " + e.Message + Environment.NewLine);
                File.AppendAllText(filePathh, sbb.ToString());
                sbb.Clear();
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            return log_in;
        }
        private ElectricityCardEfinancePayment AddChargeQueue(Efinance_Card_paymentlast model, Dictionary<string, string> CardData, UserData LoginedUser, WaterPaymentInputDTO waterPaymentInputDTO, decimal amt, decimal TotalAmount, string PaymentURLAddress, string result, int invoiceId = 0)
        {
            ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();
            if (string.IsNullOrEmpty(model.MetaData))
            {
                model.MetaData = "";
            }
            Guid newGuid = Guid.NewGuid();
            string cancelRequestID = newGuid.ToString();
            string cancelURLAddress = "http://45.240.88.121:8900/api/Fawry/WaterCancel";

            watercancelInputdto watercancelInputdto = new watercancelInputdto()
            {
                CardData = CardData,
                AppVersion = waterPaymentInputDTO.AppVersion,
                WaterCompany = model.WaterCompany,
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
                billTypeCode = waterPaymentInputDTO.billerTypeCode,
                paymentId = model.Request_id_inquiry,
                InputMethod = "WSC",
                asyncRequestId = model.AsyncRequestId,
                MetaData = model.MetaData
            };

            //added watercancelrequestbody in request column in chargequeue table
            log_in.ProviderFooter = "powered by fawry";
            DateTime chargeDate = DateTime.Now;
            int chargeQueue = Convert.ToInt32(
             DB.ExecuteScalar(ConnectionString2, "AddChargeQueue", LoginedUser.AccountID, UserId,
           JsonConvert.SerializeObject(watercancelInputdto), JsonConvert.SerializeObject(result), PaymentURLAddress, cancelURLAddress, chargeDate.ToString(), model.Request_id_inquiry, Convert.ToDecimal(log_in.TotalWithAddedMoney), invoiceId));
            log_in.Code = "-1";
            log_in.Message = "خطأ عام سيتم الغاء العملية";
            return log_in;
        }

        [HttpPost]
        public ElectricityCardEfinancePayment WaterCardCancelPayment([FromBody] Efinance_Card_paymentlast model) // should i update this model or not
        {
            ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();
            string CenterID = model.CenterID;
            //Payment Log ID
            string request_id_inquiry = model.Request_id_inquiry;

            string CardType = model.CardType;
            string billingAccount = model.BillingAccount;
            string BillerID = model.BillerID;
            string paymentRefInfo = model.PaymentRefInfo;

            var PmtID = model.PmtID ?? model.Request_id_inquiry;

            StringBuilder sb = new StringBuilder();
            var filePath = @"C:\DB\watercardMagicService.txt";
            sb.Append(Environment.NewLine + " WaterCArd Cancel Init>>> " + new JavaScriptSerializer().Serialize(model));
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();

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
        [Tokenization]
        public MainResponse Confirm(/*[FromBody] Authentication Model,*/ string paymentId, string Language = "ar")
        {
            MainResponse M = new Models.MainResponse();
            try
            {
                var query = DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "delete from CardQueue where PaymentId = " + "'" + paymentId + "'");
                var insert = DB.ExecuteScalar(ConnectionString2, "AddCardConfirm", paymentId, 2, DateTime.Now);

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                M.Message = DtMsg.Rows[0][1].ToString();
                M.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            }
            catch
            {
                var cancelResponse = CancelPayment(paymentId);
                //   DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                M.Message = "خطأ عام";
                M.Code = cancelResponse;
            }
            return M;
        }

        public int CancelPayment(string paymentId)
        {
            try
            {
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
                http.Timeout = 120000;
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

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\watercardMagicService.txt";
                    sb.Append(Environment.NewLine + " WaterCArd Cancel>>> " + cancelURL);
                    sb.Append(Environment.NewLine + " WaterCArd Cancel>>> " + requestBody);
                    sb.Append(Environment.NewLine + " WaterCArd Cancel>>> " + result);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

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
                            string Description = $"رد حركة شحن كارت المياه يوم | AUTO_REFUND {currentDate} عدد: {Qty} رقم عملية: {invoiceId} بقيمة ({amount})";
                            int refundfinal = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "RefundFailedTrandactions", Description));
                        }
                        removeQueue(paymentId);
                    }
                    /*else if (statusCode.ToString() == "OK") // comment this condition on 16-09-2024 before testing gas second session after finishing water // 200 httpstatus but timeout in response description
                    {
                        removeQueue(paymentId);
                    }*/
                    return int.Parse(cancel.Response.PaySvcRs.Status.StatusCode);
                }
            }
            catch (Exception ex)
            {
                return -1;
                throw ex;
            }
        }
        public void removeQueue(string paymentId)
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
    }

}

