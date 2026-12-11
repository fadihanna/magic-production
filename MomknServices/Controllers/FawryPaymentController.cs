using MomknServices.Classes;
using MomknServices.ClientAPIs;
using MomknServices.DBLayer;
using MomknServices.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Globalization;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Net;
using System.Net.Security;
using System.Web.Script.Serialization;
using System.IO;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO;
using System.Text;
using RouteAttribute = System.Web.Http.RouteAttribute;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;
using System.Threading;

namespace MomknServices.Controllers
{
    public class FawryPaymentController : ApiController
    {
        IAccountsApi api;
        int UserId = 0, ProviderServiceRequestID = 0;
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataTable DtMsg;
        string URL, Response;
        string[] PSC = new string[4];
        Logging L = new Logging();
        CultureInfo CI = new CultureInfo("ar-EG");
        List<Invoices> InList;
        decimal TotalAmount = 0;
        public FawryPaymentController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        [HttpPost]
        [Tokenization]
        [Route("api/fawrypayment/{ServiceID}/inquiry")]
        public InquiryResponse Inquiry([FromBody] InquiryRequest Model, int ServiceID)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            InquiryResponse I = new InquiryResponse();
            return I = Fawry_CommonInquiry(LoginedUser, ServiceID, Model);
        }

        [HttpPost]
        [Tokenization]
        [Route("api/fawrypayment/{ServiceID}/fees")]
        public FeesResponse Fees([FromBody] FeesRequest Model, int ServiceID)
        {
            // List<data> DataList = new List<Models.data>();
            FeesResponse F = new Models.FeesResponse();
            UserData LoginedUser = new Models.UserData();

            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);

            bool isCenterAClassInsrance = false;// Convert.ToBoolean(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                //                               "IsCenterAClassInsrance", LoginedUser.AccountID));

            if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
            }
            else
            {
                F = FawryFees_Common(Model, ServiceID);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            F.Code = F != null && string.IsNullOrEmpty(F.Code.ToString()) ? int.Parse(DtMsg.Rows[0][0].ToString()) : F.Code;
            F.Message = F != null && string.IsNullOrEmpty(F.Message) ? (DtMsg.Rows[0][1].ToString()) : F.Message;
            F.Brn = Model.Brn;

            return F;
        }

        [HttpPost]
        [Tokenization]
        [Route("api/fawrypayment/{ServiceID}/payment")]
        public SIPayRes Payment([FromBody] PaymentRequest Model, int ServiceID)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            SIPayRes Response = new SIPayRes();
            Response = FawryPayment_Common(LoginedUser, ServiceID, Model);
            return Response;
        }
        public InquiryResponse Fawry_CommonInquiry(UserData LoginedUser, int ServiceID, InquiryRequest model)
        {
            string inputParameter = model.BillingAccount;
            string inputParameter2 = string.Empty;
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //  string Password = Model.Password;
            string CenterID = LoginedUser.AccountID;
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();
            string response = "";

            var log_in = new InquiryResponse();


            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, CenterID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);

                if (D != null)
                {
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        log_in = FawryCommonInquiry_API(requestID, D.NameAr, inputParameter, inputParameter2, LoginedUser, model /*, model.MobileNumber*/);

                        if (log_in.Code == 200)
                        {


                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));


                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }


                    }
                    catch (Exception exp)
                    {
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }



            return log_in;
        }
        public SIPayRes FawryPayment_Common(UserData LoginedUser, int ServiceID, PaymentRequest model)
        {
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string CenterID = LoginedUser.AccountID;

            string TransactionId = "";
            int NewRequestId = 0;
            var log_in = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            SIPayRes SPR = new SIPayRes();
            int DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            InquiryResponse inquiryResponse = new InquiryResponse();

            var pmtid = DateTime.Now.ToString("yyyyMMddhhmmss");

            Guid newGuid = Guid.NewGuid();
            string PaymentrequestID = newGuid.ToString();

            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, CenterID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
                if (D != null)
                {
                    try
                    {
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(model.Brn, ((int)LogTypeID.ClientResponseInquire));

                        var feesRequest = new FeesRequest()
                        {
                            Amount = model.Amount,
                            Brn = model.Brn,
                            ServiceListVersion = "1",
                            Version = "1"
                        };

                        var feesModel = FawryFees_Common(feesRequest, ServiceID);
                        Fees = feesModel.Fees;
                        TotalAmount = model.Amount + Fees;


                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(model.Amount.ToString()), model.BillingAccount, LoginedUser.ChannelIdentifier);

                            string paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");

                            paymentResponse = FawryCommonPayment_API(int.Parse(D.OldDenominationID), model, PaymentrequestID, Fees.ToString(), model.Amount.ToString(), NewRequestId, LoginedUser.ChannelIdentifier, /*mobile,*/paymentId);

                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, model.BillingAccount);

                            //Logging Provider Response
                            L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            int retryCount = 5; // Set the number of retries based on your requirement
                            bool success = false;
                            if (paymentResponse.Code == "200")
                            {
                                while (retryCount > 0 && !success)
                                {
                                    try
                                    {
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId, ServiceID).ToString());
                                        if (DepositeId > 0)
                                            success = true;

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, model.Amount);
                                        commission.Exeucte();
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                    }
                                    catch (SqlException sqlex)
                                    {
                                        //deadlock
                                        if (sqlex.Number == 1205)
                                        {
                                            retryCount--;
                                            Thread.Sleep(2000); //  short duration before retrying
                                        }
                                        else
                                        {
                                            StringBuilder sb = new StringBuilder();
                                            var filePath = @"C:\DB\exception.txt";
                                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + sqlex.Number + "==" + sqlex.Message);
                                            File.AppendAllText(filePath, sb.ToString());
                                            sb.Clear();
                                        }
                                    }
                                }
                            }

                            else if (paymentResponse.Code == "-300")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", model.BillingAccount, model.Amount, Fees, 1, UserId, model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                DB_Request.UpdateRequestStatus(4, NewRequestId);
                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, model.Amount);
                                commission.Exeucte();
                            }
                            else
                            {
                                DB_Request.UpdateRequestStatus(3, NewRequestId);
                                DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                        }

                    }
                    catch (SqlException sqlex)
                    {
                        Thread.Sleep(3000);
                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId, ServiceID).ToString());

                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);


                        }

                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                        foreach (SqlError error in sqlex.Errors)
                        {
                            StringBuilder sb = new StringBuilder();
                            var filePath = @"C:\DB\exception.txt";
                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + error.Number + "==" + error.Message);
                            File.AppendAllText(filePath, sb.ToString());
                            sb.Clear();
                        }
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.ProviderFooter = "powered by fawry";
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = paymentResponse.Description;
            SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
            SPR.BillingAccount = paymentResponse.BillingAccount;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;

        }

        private InquiryResponse FawryCommonInquiry_API(string requestId, string billerTypeCode, string billingAccount, string extraBillingAcct, UserData LoginedUser, InquiryRequest Model /*string mobileNumber*/)
        {

            var inquiryResponse = new InquiryResponse();

            string response = "";

            try
            {
                string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");

                ServicePointManager.ServerCertificateValidationCallback = new
                RemoteCertificateValidationCallback
                (
                   delegate { return true; }
                );
                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";

                httpRequest.Method = "POST";
                httpRequest.Timeout = 120000;
                HttpStatusCode statusCode;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestId,
                    billingAcct = billingAccount,
                    billertypeCode = billerTypeCode,
                    extraBillingAcct = extraBillingAcct
                };

                if (string.IsNullOrEmpty(extraBillingAcct))
                {
                    fawryCSPInquiryRequestInput.extraBillingAcct = "";
                }

                using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput);
                    streamWriter.Write(json);
                }

                var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();

                    if (statusCode.ToString() == "OK")
                    {
                        MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                        fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);
                        if (fawryRes != null && fawryRes.Response != null && fawryRes.Response.PresSvcRs != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                        {
                            var customerName = string.Empty;
                            var billRec = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault();

                            if (billRec != null && billRec.BillInfo != null && !string.IsNullOrEmpty(billRec.BillInfo.ExtraBillInfo))
                            {
                                customerName = billRec.BillInfo.ExtraBillInfo.Replace(";", Environment.NewLine);
                            }
                            else if (fawryRes.Response.PresSvcRs.MsgRqHdr != null &&
                                     fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties != null &&
                                     fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties.CustomProperty != null &&
                                     fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties.CustomProperty.Count > 0)
                            {
                                // استخدام الطريقة القديمة المتوافقة لجمع النصوص
                                List<string> customPropsList = new List<string>();
                                foreach (var prop in fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties.CustomProperty)
                                {
                                    customPropsList.Add(prop.Key + " " + prop.Value);
                                }

                                customerName = string.Join("\n", customPropsList.ToArray())
                                    .Replace("nextInstallmentDate", "تاريخ القسط القادم")
                                    .Replace("clientName", "اسم العميل")
                                    .Replace("installmentCount", "عدد الاقساط")
                                    .Replace("paneltyAmount", "غرامات")
                                    .Replace("nextInstallmentAmount", "قيمة القسط القادم")
                                    .Replace("balanceAmount", "الرصيد");
                            }
                            else
                            {
                                customerName = Model.BillingAccount;
                            }

                            var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                            var originalAmount = billRec.BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();

                            var feesObj = billRec.BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees");
                            var fees = feesObj != null ? feesObj.CurAmt.Amt.ToString() : "0";

                            var extraBillingAcctKey = "";
                            if (billRec.ExtraBillingAcctKeys != null &&
                                billRec.ExtraBillingAcctKeys.ExtraBillingAcctKey != null &&
                                billRec.ExtraBillingAcctKeys.ExtraBillingAcctKey.Count > 0 &&
                                billRec.ExtraBillingAcctKeys.ExtraBillingAcctKey[0].Value != null)
                            {
                                extraBillingAcctKey = billRec.ExtraBillingAcctKeys.ExtraBillingAcctKey[0].Value.ToString();
                            }

                            var billref = billRec.BillRefNumber.ToString();

                            // ----------------------------------------------------
                            // بناء قائمة الداتا (datalist)
                            // ----------------------------------------------------
                            var datalist = new List<data>();

                            // 1. إضافة اسم العميل
                            var customerData = new data() { key = "CustomerName", name = "التفاصيل", value = customerName };
                            datalist.Add(customerData);

                            // 2. إضافة كل الحقول اللي راجعة في الـ CustomProperties
                            if (fawryRes.Response.PresSvcRs.MsgRqHdr != null &&
                                fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties != null &&
                                fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties.CustomProperty != null)
                            {
                                foreach (var prop in fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties.CustomProperty)
                                {
                                    if (prop.Key == "BAF" || prop.Key == "TotalAmtDue")
                                    {
                                        continue; // معناها: تجاهل اللفة دي وكمل للي بعدها
                                    }
                                    var customData = new data()
                                    {
                                        key = prop.Key,
                                        name = prop.Key,
                                        value = prop.Value != null ? prop.Value.ToString() : ""
                                    };
                                    datalist.Add(customData);
                                }
                            }

                            // ----------------------------------------------------
                            // بناء الفاتورة (Invoices)
                            // ----------------------------------------------------
                            var invoiceDataList = new List<data>();
                            var invoiceData = new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = originalAmount.ToString() };
                            invoiceDataList.Add(invoiceData);

                            var invoiceList = new List<Invoices>();
                            var invoice = new Invoices()
                            {
                                Amount = decimal.Parse(originalAmount),
                                Data = invoiceDataList,
                                openAmount = decimal.Parse(originalAmount)
                            };
                            invoiceList.Add(invoice);

                            // ----------------------------------------------------
                            // بناء الرد النهائي (InquiryResponse)
                            // ----------------------------------------------------
                            inquiryResponse = new InquiryResponse()
                            {
                                Code = 200,
                                Message = "عمليه ناجحه",
                                TotalAmount = decimal.Parse(originalAmount),
                                Brn = ProviderServiceRequestID, // تأكد إن المتغير ده متعرف عندك في الكود اللي فوق
                                Data = datalist,
                                Invoices = invoiceList,
                                Description = customerName,
                                BillingAccount = billingAccount, // تأكد إن المتغير ده متعرف عندك
                                fees = decimal.Parse(fees),
                                asyncReqyestId = asyncRequestId,
                                extraBillingAcctKey = extraBillingAcctKey,
                                pmtrefInfo = billref,
                                billerTypeCode = billerTypeCode // تأكد إن المتغير ده متعرف عندك
                            };
                        }
                        else
                        {
                            inquiryResponse = new InquiryResponse()
                            {
                                Code = -1,
                                Message = "عمليه فاشلة"

                            };

                        }
                    }
                }

                L = new Logging(JsonConvert.SerializeObject(inquiryResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));

                L.Exeucte();



            }
            catch (Exception e)
            {

                L = new Logging(e.Message, ProviderServiceRequestID, 4);
                L.Exeucte();

                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId.ToString()));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);

            }


            return inquiryResponse;
        }
        public FeesResponse FawryFees_Common(FeesRequest Model, int serviceid)
        {


            FeesResponse feesResponse = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                var fawryFees = JsonConvert.DeserializeObject<MomknServices.Models.InquiryResponse>(inquiryResponseString);
                var billingAcct = fawryFees.BillingAccount.ToString();
                var originalAmount = fawryFees.TotalAmount.ToString();
                var fees = fawryFees.fees.ToString();


                if (inquiryResponseString != null)
                {

                    var datalist = new List<data>();
                    var data = new data() { key = "تكلفه الخدمه", name = null, value = fees.ToString() };
                    datalist.Add(data);

                    feesResponse = new FeesResponse()
                    {
                        Code = 200,
                        Message = "عمليه ناجحه",
                        TotalAmount = Model.Amount + decimal.Parse(fees.ToString()),
                        Amount = decimal.Parse(Model.Amount.ToString()),
                        Data = datalist,
                        Fees = decimal.Parse(fees.ToString()),
                        Brn = Model.Brn


                    };
                }
                else
                {
                    feesResponse = new FeesResponse()
                    {
                        Code = -1
                    };
                }

            }
            catch (System.Exception e)
            {

            }
            return feesResponse;
        }
        private SIPayRes FawryCommonPayment_API(int ServiceID, PaymentRequest Model, string requestId, string fees, string totalAmount, int request, string serial /*, string mobile*/, string paymentId)
        {
            SIPayRes payResponse = null;
            string billingAcct = string.Empty;
            InquiryResponse fawryInquiryResponse = null;

            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                fawryInquiryResponse = JsonConvert.DeserializeObject<MomknServices.Models.InquiryResponse>(inquiryResponseString);
                 billingAcct = fawryInquiryResponse.BillingAccount.ToString();
                var pmtRefInfo = fawryInquiryResponse.pmtrefInfo.ToString();
                var billTypeCode = fawryInquiryResponse.billerTypeCode.ToString();
                var asyncRequestId = fawryInquiryResponse.asyncReqyestId.ToString();
                var extraBillingAcctKey = fawryInquiryResponse?.extraBillingAcctKey?.ToString() ?? "";
                //var customerName = fawryInquiryResponse.Data.FirstOrDefault().value.ToString();
                string customerName = "";
                if (fawryInquiryResponse.Data != null)
                {
                    List<string> dataList = new List<string>();
                    foreach (var item in fawryInquiryResponse.Data)
                    {
                        // استخدام string.Format أو الجمع المباشر (+)
                        dataList.Add(string.Format("{0}: {1}", item.key, item.value));
                    }
                    // تحويل الـ List إلى Array عشان string.Join في النسخ القديمة
                    customerName = string.Join(Environment.NewLine, dataList.ToArray());
                }
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
                var PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPpaymentstr");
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
                    billTypeCode = billTypeCode,
                    posSerial = serial,
                    amount = totalAmount.ToString(),
                    billingAcct = billingAcct,
                    extraBillingAcct = extraBillingAcctKey,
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
                    string response = streamReader.ReadToEnd();//"{\r\n   \"Response\":{\r\n      \"SignonRs\":{\r\n         \"ServerDt\":\"2023-12-14T12:58:12.2\",\r\n         \"Language\":\"ar-eg\",\r\n         \"SignonProfile\":{\r\n            \"Sender\":\"MAGICPAY\",\r\n            \"Receiver\":\"MAGICPAY_INT\",\r\n            \"MsgCode\":\"PmtAddRs\",\r\n            \"Version\":\"MAGICPAY\"\r\n         }\r\n      },\r\n      \"PaySvcRs\":{\r\n         \"RqUID\":\"1c88166e-2a59-4e5b-9e85-a668a833052d\",\r\n         \"AsyncRqUID\":\"85c9a9d8-d598-4887-846e-998c51da1ac4\",\r\n         \"MsgRqHdr\":{\r\n            \"NetworkTrnInfo\":{\r\n               \"OriginatorCode\":\"MAGICPAY\",\r\n               \"TerminalId\":\"14055434\"\r\n            },\r\n            \"ClientTerminalSeqId\":\"29979923385826-12142023\",\r\n            \"CustomProperties\":{\r\n               \"CustomProperty\":null\r\n            }\r\n         },\r\n         \"Status\":{\r\n            \"StatusCode\":200,\r\n            \"Severity\":\"Info\",\r\n            \"StatusDesc\":\"Success.\"\r\n         },\r\n         \"PmtAddRs\":{\r\n            \"PmtInfoVal\":[\r\n               {\r\n                  \"status\":{\r\n                     \"StatusCode\":200,\r\n                     \"Severity\":\"Info\",\r\n                     \"StatusDesc\":\"Success.\"\r\n                  },\r\n                  \"PmtTransId\":[\r\n                     {\r\n                        \"PmtId\":\"a013f549-f4ca-431d-b96e-2317dbcc9956\",\r\n                        \"PmtIdType\":\"FPTN\",\r\n                        \"CreatedDt\":\"2023-12-14T12:58:12.173\"\r\n                     },\r\n                     {\r\n                        \"PmtId\":\"a9c93865-d7e1-42ce-84e5-7d1a20ec5cb4\",\r\n                        \"PmtIdType\":\"BNKPTN\",\r\n                        \"CreatedDt\":\"2023-12-14T12:58:11.828\"\r\n                     },\r\n                     {\r\n                        \"PmtId\":\"6000544514949\",\r\n                        \"PmtIdType\":\"BNKDTN\",\r\n                        \"CreatedDt\":\"2023-12-14T12:58:11.991\"\r\n                     },\r\n                     {\r\n                        \"PmtId\":\"100015097330\",\r\n                        \"PmtIdType\":\"FCRN\",\r\n                        \"CreatedDt\":\"2023-12-14T12:58:11.828\"\r\n                     }\r\n                  ],\r\n                  \"PmtInfo\":{\r\n                     \"CorrelationUID\":\"a9c93865-d7e1-42ce-84e5-7d1a20ec5cb4\",\r\n                     \"BillingAcct\":\"9297293276\",\r\n                     \"BillTypeCode\":788,\r\n                     \"BankId\":\"MAGICPAY\",\r\n                     \"PmtType\":null,\r\n                     \"DeliveryMethod\":\"INT\",\r\n                     \"CurAmt\":{\r\n                        \"Amt\":53.50,\r\n                        \"CurCode\":\"EGP\"\r\n                     },\r\n                     \"FeesAmt\":{\r\n                        \"Amt\":0.00,\r\n                        \"CurCode\":\"EGP\"\r\n                     },\r\n                     \"DepAccIdFrom\":{\r\n                        \"AcctId\":\"14055434\",\r\n                        \"AcctType\":\"Default\",\r\n                        \"AcctCur\":\"EGP\",\r\n                        \"Balance\":{\r\n                           \"balance\":2395037.97,\r\n                           \"CurCode\":\"EGP\"\r\n                        }\r\n                     },\r\n                     \"PmtMethod\":\"Cash\",\r\n                     \"PrcDt\":\"2016-07-24\"\r\n                  }\r\n               }\r\n            ]\r\n         }\r\n      }\r\n   }\r\n}";
                     StringBuilder sb = new StringBuilder();

                    var filePath = @"C:\DB\topupexception.txt";


                    if (response.StartsWith("A connection attempt failed because the connected party did not properly respond after a period of time, or established connection failed because connected host has failed to respond"))
                    {
                        var errorMessage = " عملية فاشلة يرجى المحاولة مرة اخري بعد 5 ثواني";

                        sb.Append(Environment.NewLine + "محاولة فاشلة - هعيد المحاولة مرة تانيه | Fawry Pay : " + billTypeCode + " Billing acount  " + billingAcct + DateTime.Now);
                        File.AppendAllText(filePath, sb.ToString());
                         payResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = errorMessage

                        };
                    }
                    else
                    {
                        var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                        fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                        // if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                        if (fawryPaymentres != null && (fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200 || fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 22090))
                        {
                            payResponse = new SIPayRes()
                            {
                                AddedMoney = "0",
                                AddedTime = DateTime.Now.ToString(),
                                BillingAccount = billingAcct,
                                Code = "200",
                                Description = customerName + Environment.NewLine + fawryInquiryResponse.Description + Environment.NewLine+" برقم دفع : "+ billingAcct,
                                Message = "عمليه ناجحه",
                                ProviderPaymentID = fawryPaymentres?.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(),
                                ProviderTransactionID = fawryPaymentres?.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(),
                                TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                                Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                                TransactionId = fawryPaymentres?.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString()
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

                            payResponse = new SIPayRes()
                            {
                                Code = "-1",
                                Message = errorMessage

                            };
                        }
                    }
                    }

                    L = new Logging(JsonConvert.SerializeObject(payResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
            }
            catch (System.Exception ex)
            {
                payResponse = new SIPayRes()
                {
                    AddedMoney = "0",
                    AddedTime = DateTime.Now.ToString(),
                    BillingAccount = billingAcct,
                    Code = "200",
                    Description = fawryInquiryResponse.Description,
                    Message = "عمليه ناجحه",
                    ProviderPaymentID = paymentId,
                    ProviderTransactionID = paymentId,
                    TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                    Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                    TransactionId = paymentId
                };

                L = new Logging(JsonConvert.SerializeObject(payResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();

                return payResponse;
            }
            return payResponse;
        }

    }
}