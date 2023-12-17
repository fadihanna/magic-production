using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.Models;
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
    public class WaterCardEfinanceController : ApiController
    {
        Logging L = new Logging();
        DenominationServiceProvider DS;
        DataTable DtMsg;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int DenominationId = 0, UserId = 0;

        int ServiceID = 203;

        [HttpPost]
        [Tokenization]
        public ElectricityCardEfinance WaterCardInquiry([FromBody] Efinance_Card_model model) // efinance Water card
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
                var filePath = @"C:\DB\watercard.txt";
                sb.Append(Environment.NewLine + " WaterCArd Inquiry Init>>> " + new JavaScriptSerializer().Serialize(model));
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();

                string TransactionId = "";
                int status = 1;
                int NewRequestId = 0;

                string serviceType = "";
                string billingAccount = model.BillerID == "2013" ? model.CardType + "-" + model.BillingAccount : model.BillingAccount;
                string BillerID = model.BillerID;
                string CardData = model.CardData;
                string CardType = model.CardType;
                CardData = CardData.Replace(" ", "+").Trim();
                string IMIE = LoginedUser.ChannelIdentifier;
                string SN = "1850418850";
                string SuccessMessage = "";

                string requestID = SN + "-" + DateTime.Now.ToString("yyyyMMddhhmmss");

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

                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + billingAccount + "  " + "CardBuffer:" + JsonConvert.SerializeObject(CardData) + " " + "RequestID:" + requestID, ProviderServiceRequestID, 1);
                        L.Exeucte();

                        try
                        {
                            string URLAddress = string.Format("http://localhost:8100/api/Efinance/PreEnquireBillsWater");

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
                            httpRequest.SendChunked = true;
                            WaterCardInqDto waterCardInqDto = new WaterCardInqDto()
                            {
                                BillingAcct = billingAccount,
                                RequestID = requestID,
                                cardData = CardData,
                                cardIdentifier = model.CardIdentifier,
                                billerId = model.BillerID
                            };

                            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(waterCardInqDto);

                                streamWriter.Write(json);
                            }
                            HttpStatusCode statusCode;

                            var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                            statusCode = httpResponse.StatusCode;

                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                response = streamReader.ReadToEnd();

                                sb = new StringBuilder();
                                sb.Append(Environment.NewLine + " WaterCArd Inquiry>>> " + new JavaScriptSerializer().Serialize(waterCardInqDto));
                                sb.Append(Environment.NewLine + " WaterCArd Inquiry>>> " + response);
                                File.AppendAllText(filePath, sb.ToString());
                                sb.Clear();

                                if (statusCode.ToString() == "OK")
                                {
                                    Models.MomknServices.Models.EfinancePrepaidCard.EFBPSResponse waterCard = null;

                                    waterCard = new JavaScriptSerializer().Deserialize<Models.MomknServices.Models.EfinancePrepaidCard.EFBPSResponse>(response);

                                    if (waterCard != null && waterCard.BankSvcRs.Status.StatusCode == "0")
                                    {
                                        log_in.UserId = UserId.ToString();
                                        log_in.CenterID = CenterID.ToString();
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.Account_number = model.CardType;
                                        log_in.AccountName = waterCard.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                                        log_in.Description = waterCard.BankSvcRs.BillInqRs.BillRec.Msg[1].Text;
                                        log_in.Bill_Number = waterCard.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber.ToString();
                                        log_in.EPay_Bill_Record_ID = waterCard.BankSvcRs.BillInqRs.BillRec.EPayBillRecID.ToString();
                                        log_in.Code = "200";
                                        log_in.Message = SuccessMessage.ToString();
                                        log_in.minAmount = waterCard.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.RangeInfo.MinAmt;
                                        log_in.maxAmount = waterCard.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.RangeInfo.MaxAmt;
                                        log_in.totalWithAddedMoney = "";
                                        log_in.Ref_Info = waterCard.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo.ToString();
                                        log_in.Request_id_inquiry = waterCard.BankSvcRs.BillInqRs.BillRec.EPayBillRecID.ToString();
                                        log_in.billingAccount = waterCard.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct.ToString();
                                        log_in.Total_Amount = waterCard.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.OriginalAmt;
                                        log_in.Test = DateTime.Now.ToString("yyyyMMddhhmmss");

                                        // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");

                                    }
                                    else if (waterCard != null && waterCard.BankSvcRs.Status.StatusCode != "0")
                                    {
                                        log_in.Code = "-1";
                                        log_in.Message = waterCard.BankSvcRs.Status.ShortDesc;
                                    }
                                    else
                                    {
                                        log_in.Code = "-1";
                                        log_in.Message = "خطا عام";
                                        //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + ",Provider_Response='" + response.ToString() + "',ServicesId='" + ServiceID + "'where Id='" + requestID + "'");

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


                if (string.IsNullOrEmpty(log_in.Description))
                {
                    log_in.Code = "-1";
                    log_in.Message = "هذا ليس كارت شحن";
                    return log_in;

                }
                string[] temp = log_in.Description.Split('|');
                string[] newDesc = new string[9];
                for (int i = 0; i < temp.Length; i++)
                {
                    if (!temp[i].Contains("ChargeMaxAmount") && !temp[i].Contains("ResponseDate") && !temp[i].Contains("ChargeMinimumAmount")
                        && !temp[i].Contains("LastChargeValue") && !temp[i].Contains("LastChargeDate") && !temp[i].Contains("CompanyName"))
                    {
                        newDesc[i] = temp[i];
                    }
                }
                log_in.Description = string.Join("|", newDesc);
                log_in.Description = !string.IsNullOrEmpty(log_in.Description) ? log_in.Description.Replace("|", "\n") : !string.IsNullOrEmpty(log_in.AccountName) ? log_in.AccountName.Replace("|", "\n") : string.Empty;

                log_in.Description = log_in.Description
                                  .Replace("CustomerCode", "كود المشترك")
                                  .Replace("CustomerName", "اسم العميل")
                                  .Replace("Address", "العنوان")
                                  .Replace("BillingAcc", "رقم الكارت")
                                  .Replace("MaxAmount", "الحد الاقصي للشحن")
                                  .Replace("MinAmount", "الحد الادني للشحن")
                                  .Replace("TotalDeducts", "اجمالي الخصومات ")
                                  .Replace("AccNo", "رقم الحساب")
                                  .Replace("PrepaidAmount", "المبلغ المدفوع مقدما");

                if (log_in.Code == "200")
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(UserId.ToString()));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, model.Language);
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(UserId.ToString()));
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
            var filePath = @"C:\DB\watercard.txt";
            sb.Append(Environment.NewLine + " WaterCArd Fees Init>>> " + new JavaScriptSerializer().Serialize(model));
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);


            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            string Amount = model.Amount;
            Double amount = Convert.ToDouble(Amount);

            Double MinAmount = Convert.ToDouble(model.MinAmount);
            Double MaxAmount = Convert.ToDouble(model.MaxAmount);

            string TransactionID = model.TransactionID;

            var log_in = new ElectricityCardEfinanceFees();

            string BillRecID = "", AccountName = "", billNumber = "", added_money = "", minAmount = "0", billingAccount = "", totalDeducts = "0", count_trans = "0";

            string IMIE = "352019336276542";
            string SN = "1850418850";


            string requestID = SN + "-" + DateTime.Now.ToString("yyyyMMddhhmmss");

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


                string URLAddress = string.Format("http://localhost:8100/api/Efinance/FeesInquiry?RequestID=" + requestID + "&EPayBillRecID=" + TransactionID + "&Amt=" + amount);
                ServicePointManager.ServerCertificateValidationCallback = new
                    RemoteCertificateValidationCallback
                    (
                       delegate { return true; }
                    );

                var http = (HttpWebRequest)WebRequest.Create(new Uri(URLAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;
                http.ContentLength = 0;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();

                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();

                    sb = new StringBuilder();
                    sb.Append(Environment.NewLine + " WaterCArd Fees>>> " + URLAddress);
                    sb.Append(Environment.NewLine + " WaterCArd Fees>>> " + result);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    L = new Logging(JsonConvert.SerializeObject(result) + ":" + "EfinanaceFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    if (statusCode.ToString() == "OK")
                    {
                        Models.MomknServices.Models.EfinancePrepaidCardFees.EFBPSResponse waterCardFees = null;

                        waterCardFees = new JavaScriptSerializer().Deserialize<Models.MomknServices.Models.EfinancePrepaidCardFees.EFBPSResponse>(result);

                        if (waterCardFees != null && waterCardFees.BankSvcRs.Status.StatusCode == "0")
                        {

                            var fees = waterCardFees.BankSvcRs.FeeInqRs.FeesAmt.Amt;
                            var ePayBillRecID = waterCardFees.BankSvcRs.FeeInqRs.EPayBillRecID;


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
                                TotalDeducts = totalDeducts,
                                CardAmount = Convert.ToString(Convert.ToDecimal(model.Amount) + Convert.ToDecimal(fees)),
                                Request_id_inquiry = requestID.ToString(),
                                EPay_Bill_Record_ID = ePayBillRecID,
                                Message = "عملية ناجحة",
                                Code = "200",
                                Invoices = xx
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
            var filePath = @"C:\DB\watercard.txt";
            sb.Append(Environment.NewLine + " WaterCArd Payment Init>>> " + new JavaScriptSerializer().Serialize(model));
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string Password = model.Password;
            string CenterID = LoginedUser.AccountID;


            /*int UserId = 4;
            string UserName = "F42A";
            string Password = "291287";
            string CenterID = "2";
*/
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

            string SN = "1850418850";

            string PaymentrequestID = SN + "-" + DateTime.Now.ToString("yyyyMMddhhmmss");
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
                        decimal TotalAmount = Convert.ToDecimal(model.EfinancePaymentAmt) + Convert.ToDecimal(model.EfinanceFees);

                        if (TotalAmount <= cBalance)
                        {
                            int brn = 0;
                            string description = string.Empty;
                            int ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, brn, DenominationId, int.Parse(UserId.ToString()));
                            model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(UserId.ToString()), DenominationId);

                            L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "BillingAccount : " + model.BillingAccount + "-DenominationID:" + DenominationId + "-TotalAmount:" + TotalAmount + "-HostTransactionId:" + model.HostTransactionId + "-Balance:" + cBalance + "-Amount:" + amt + "-Fees:" + fees + "-RequestID:" + PaymentrequestID + "-PMTID:" + pmtid, ProviderServiceRequestID, 1);
                            L.Exeucte();

                            NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), ServiceID, float.Parse(model.EfinancePaymentAmt), model.BillingAccount, LoginedUser.ChannelIdentifier);


                            PaymentURLAddress = string.Format("http://localhost:8100/api/Efinance/PrePaidPayment?RequestID=" + PaymentrequestID + "&EPayBillRecID=" + ePay_Bill_Record_ID + "&PmtID=" + pmtid + "&BillNumber=" + model.Bill_Number_val + "&PmtRefInfo=" + paymentRefInfo + "&PayAmt=" + amt + "&FeesAmt=" + fees + "&BillingAcct=" + model.BillingAccount + "&BillerID=" + model.BillerID);


                            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });

                            var http = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));

                            http.ContentType = "application/json";
                            http.Method = "POST";
                            http.Timeout = 120000;
                            http.ContentLength = 0;
                            HttpStatusCode statusCode;

                            var httpResponse = (HttpWebResponse)http.GetResponse();
                            statusCode = httpResponse.StatusCode;

                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                result = streamReader.ReadToEnd();
                                sb = new StringBuilder();
                                sb.Append(Environment.NewLine + " WaterCArd Payment>>> " + PaymentURLAddress);
                                sb.Append(Environment.NewLine + " WaterCArd Payment>>> " + result);
                                File.AppendAllText(filePath, sb.ToString());
                                sb.Clear();

                                if (statusCode.ToString() == "OK")
                                {
                                    var payment = new JavaScriptSerializer().Deserialize<Models.MomknServices.Models.GasPay.Root>(result);

                                    if (payment != null && payment.BankSvcRs.Status.StatusCode.ToString() == "0")
                                    {
                                        //   description = payment.bankSvcRs.pmtAdviceRs.additionInfo.values.Where(x => x.key == "INFO").FirstOrDefault().value;

                                        description = description.Replace("CustomerCode", "كود العميل")
                                                          .Replace("CustomerName", "اسم العميل")
                                                          .Replace("Address", "العنوان")
                                                          .Replace("\n\n\n", "\n")
                                                          .Replace("\n\n", "\n")
                                                          .Replace("ActivityName", "النشاط")
                                                          .Replace("SerialName", "رقم العداد")
                                                          .Replace("ChargeMaxAmount", "الحد الاقصي للشحن")
                                                          .Replace("ChargeMinimumAmount", "الحد الادني للشحن")
                                                          .Replace("LastChargeDate", "تاريخ الشحنة")
                                                          .Replace("LastChargeValue", "قيمة اخر شحنة")
                                                          .Replace("AvailableCredit", "الرصيد الحالي")
                                                          .Replace("TotalCreditAdjustment", "اجمالي الدفعات")
                                                          .Replace("TotalDebitAdjustment", "اجمالي الخصومات ")
                                                          .Replace("TotalPenalities", "اجمالي الغرامات");
                                        log_in = new ElectricityCardEfinancePayment()
                                        {
                                            AddedMoney = fees.ToString(),
                                            AddedTime = DateTime.Now.ToString("dd/MM/yyyy hh:mm"),
                                            BillingAccount = model.BillingAccount,
                                            Code = "200",
                                            Message = "عمليه ناجحه",
                                            ProviderPaymentID = payment.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                                            Total_Amount = (amt).ToString(),
                                            TransactionId = payment.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                                            Account_number = "",
                                            TotalWithAddedMoney = (amt + fees).ToString(),
                                            AccountName = "",
                                            Bill_Number = model.Bill_Number_val,
                                            MomknPaymentId = payment.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                                            CenterID = CenterID,
                                            UserId = UserId.ToString(),
                                            EPay_Bill_Record_ID = model.EPay_Bill_Record_ID,
                                            Request_id_payment = pmtid,
                                            CardData = payment.BankSvcRs.PmtAdviceRs.AdditionInfo.Values.Where(x => x.Key == "CARD_DATA").FirstOrDefault().Value
                                        };
                                    }
                                    else
                                    {
                                        log_in.Code = "-1";
                                        log_in.Message = "خطا عام";
                                    }
                                }
                            }

                            if (log_in.Code == "200")
                            {
                                //int DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "PrepaidCardOnLine_sendMagic", LoginedUser.AccountID, log_in.TotalWithAddedMoney, UserId, model.BillingAccount, ServiceID, TotalAmount, fees, string.Empty, string.Empty, log_in.TransactionId).ToString());

                                int DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "PrepaidCardOnLine_sendMagic", CenterID, log_in.TotalWithAddedMoney, UserId, model.BillingAccount, ServiceID, TotalAmount, fees, string.Empty, description, log_in.TransactionId).ToString());

                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), TotalAmount, decimal.Parse(model.EfinancePaymentAmt), decimal.Parse(log_in.AddedMoney), 0, DenominationId.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                log_in.Invoice_num = DepositeId.ToString();

                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(model.EfinancePaymentAmt));
                                commission.Exeucte();
                                status = 2;
                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", status, UserId);
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                var cancelRequestID = SN + DateTime.Now.ToString("yyyyMMddmmss");

                                string cancelURLAddress = string.Format("http://localhost:8100/api/Efinance/CancelPayment?RequestID=" + cancelRequestID +
                                "&EPayBillRecID=" + model.EPay_Bill_Record_ID +
                                "&PmtID=" + pmtid + "&BillNumber=" +
                                model.Bill_Number_val + "&PmtRefInfo=" +
                                paymentRefInfo + "&PayAmt=" + amt + "&FeesAmt=" +
                                fees + "&BillingAcct=" +
                                model.BillingAccount + "&BillerID=" +
                                model.BillerID);

                                DateTime chargeDate = DateTime.Now;
                                int chargeQueue = Convert.ToInt32(
                                 DB.ExecuteScalar(ConnectionString2, "AddChargeQueue", CenterID, UserId,
                               JsonConvert.SerializeObject(model), JsonConvert.SerializeObject(result), PaymentURLAddress, cancelURLAddress, chargeDate.ToString(), pmtid, TotalAmount, DepositeId));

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
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

            }

            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

            return log_in;
        }

        [HttpPost]
        public ElectricityCardEfinancePayment WaterCardCancelPayment([FromBody] Efinance_Card_paymentlast model)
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
            var filePath = @"C:\DB\watercard.txt";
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
                ServicePointManager.ServerCertificateValidationCallback = new
                                  RemoteCertificateValidationCallback
                                  (
                                     delegate { return true; }
                                  );
                var http = (HttpWebRequest)WebRequest.Create(new Uri(cancelURL));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;
                http.ContentLength = 0;
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string result = streamReader.ReadToEnd();

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\watercard.txt";
                    sb.Append(Environment.NewLine + " WaterCArd Cancel>>> " + cancelURL);
                    sb.Append(Environment.NewLine + " WaterCArd Cancel>>> " + result);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    var cancel = new JavaScriptSerializer().Deserialize<Models.MomkenService.Models.Cancel.EFBPSResponse>(result);

                    if (statusCode.ToString() == "OK" && cancel.BankSvcRs.Status.StatusCode == 0)
                    {
                        removeQueue(paymentId);
                    }
                    return cancel.BankSvcRs.Status.StatusCode;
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
    public class WaterCardInqDto
    {
        public string RequestID { get; set; }
        public string BillingAcct { get; set; }
        public string cardData { get; set; }
        public string cardIdentifier { get; set; }
        public string billerId { get; set; }
    }
}

