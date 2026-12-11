using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Xml.Serialization;
using System.Text;

namespace MomknServices.Controllers
{
    public class EfinanceServicesController : ApiController
    {

        Denomination D;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 191, request_id = 0;
        int NewRequestId = 0;
        string TransactionId = "";
        int DenominationId = 0, RequestStatus = 1;
        string[] PSC = new string[4];
        DataTable DtMsg;
        IAccountsApi api;
        int ProviderServiceRequestID = 0, UserId = 0;
        Logging L = new Logging();
        public EfinanceServicesController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private int get_request_id(string account_number, int serv_id, int userid, int ServId, int transactions_types_id, int? RequestIdInquiry)
        {




            request_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                          account_number, userid,
                                                                       Convert.ToString(serv_id), transactions_types_id, RequestIdInquiry, ServId));


            return request_id;
        }

        private FeesResponse EfinanaceFees_IN(int serviceId, int userId, string ePayBillRecID, string billingAcct, List<PayAmt> payAmt, int brn)
        {
            FeesResponse feesResponse = null;
            try
            {
                //Add ProviderServiceRequest
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAcct, null, serviceId, userId);
                string requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") /*+ "-" + billingAcct.Split('-')[0]*/;
                decimal totalAmount = payAmt.Sum(x => decimal.Parse(x.Amt));

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //string BaseAddress = string.Format("http://localhost:8200/api/Efinance/SequenceFees");
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Efinance/SequenceFees");

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        EPayBillRecID = ePayBillRecID,
                        RequestID = requestId,
                        payAmts = payAmt
                    };

                    //string json_new = new JavaScriptSerializer().Serialize(payAmt);
                    //    streamWriter.Write(json_new);
                    streamWriter.Write(JsonConvert.SerializeObject(json));

                }


                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\LogUniv.txt";
                    sb.Append(Environment.NewLine + " Request Inquire >> " + BaseAddress);
                    sb.Append(Environment.NewLine + " Response Inquire >> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    L = new Logging(JsonConvert.SerializeObject(response) + ":" + "EfinanaceFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    /* Models.EfinanceFees.EFBPS fees = null;
                     var serializer = new XmlSerializer(typeof(MomknServices.Models.EfinanceFees.EFBPS));

                     using (TextReader reader = new StringReader(response))
                     {
                         fees = (Models.EfinanceFees.EFBPS)serializer.Deserialize(reader);
                     }*/
                    Models.MomknServices.Models.EfinancePrepaidCardFees.EFBPSResponse fees = new JavaScriptSerializer().Deserialize<Models.MomknServices.Models.EfinancePrepaidCardFees.EFBPSResponse>(response);


                    if (fees != null && fees.BankSvcRs.Status != null && fees.BankSvcRs.Status.StatusCode == "0")
                    {
                        var feesAmt = fees.BankSvcRs.FeeInqRs.FeesAmt.Amt;

                        var datalist = new List<data>();
                        var data = new data() { key = "تكلفه الخدمه", name = null, value = feesAmt.ToString() };
                        datalist.Add(data);

                        feesResponse = new FeesResponse()
                        {
                            Code = 200,
                            Message = "عمليه ناجحه",
                            TotalAmount = totalAmount + decimal.Parse(feesAmt.ToString()),
                            Amount = totalAmount,
                            Data = datalist,
                            Fees = decimal.Parse(feesAmt.ToString()),
                            Brn = brn
                        };
                    }
                    foreach (var item in feesResponse.Data)
                    {
                        item.name = item.value;
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return feesResponse;
        }
        //private SubscriptionChannelsEfinance EfinanceInquiry_IN(int ServiceID, string billingAccount, string requestId, string serviceType)
        //{
        //    SubscriptionChannelsEfinance inquiryResponse = null;
        //    try
        //    {
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //        string BaseAddress = string.Format("http://localhost:8903/Enquiry/{0}/{1}/{2}/{3}", ServiceID, serviceType, billingAccount, requestId);
        //        var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

        //        httpWebRequest.ContentType = "application/json";
        //        httpWebRequest.Method = "GET";
        //        httpWebRequest.Timeout = 120000;

        //        HttpStatusCode statusCode;

        //        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //        statusCode = httpResponse.StatusCode;
        //        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //        {
        //            string response = streamReader.ReadToEnd();
        //            Models.Efinance.EFBPS insurance = null;
        //            var serializer = new XmlSerializer(typeof(Models.Efinance.EFBPS));

        //            using (TextReader reader = new StringReader(response))
        //            {
        //                insurance = (Models.Efinance.EFBPS)serializer.Deserialize(reader);
        //            }

        //            L = new Logging(JsonConvert.SerializeObject(insurance), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
        //            L.Exeucte();

        //            if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
        //            {
        //                var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
        //                var educationYear = insurance.BankSvcRs.BillInqRs.BillRec.DisplayLabel.Where(x => x.LanguagePref == "ar-eg").FirstOrDefault().Text;
        //                var accountNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct;
        //                var curAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
        //                var curAmount = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
        //                var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;
        //                var refInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
        //                var minAmt = curAmt.FirstOrDefault().RangeInfo.MinAmt;
        //                var program = curAmt.FirstOrDefault().ShortDesc.FirstOrDefault().Text;
        //                var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;

        //                var invoiceDataList = new List<paymentAmounts>();
        //                var payAmtList = new List<PayAmt>();
        //                var invoiceData = new paymentAmounts();
        //                foreach (var item in curAmt)
        //                {
        //                    PayAmt payAmt = new PayAmt() { Amt = item.OriginalAmt, CurCode = "818", Sequence = item.Sequence.ToString() };
        //                    payAmtList.Add(payAmt);

        //                    invoiceData = new paymentAmounts()
        //                    {
        //                        amount = item.OriginalAmt,
        //                        currentCode = item.CurCode.ToString(),
        //                        minAmount = item.RangeInfo.ToString(),
        //                        paymentMode = item.PymtMode,
        //                        sequence = item.Sequence.ToString(),
        //                        shortDescAR = item.ShortDesc.Where(x => x.LanguagePref == "ar-eg").FirstOrDefault().Text,
        //                        shortDescEN = item.ShortDesc.Where(x => x.LanguagePref == "en-gb").FirstOrDefault().Text
        //                    };
        //                    invoiceDataList.Add(invoiceData);
        //                }
        //                inquiryResponse = new SubscriptionChannelsEfinance()
        //                {
        //                    AccountName = customerName,
        //                    Account_number = accountNumber.ToString(),
        //                    AddedMoney = "0",
        //                    AddedTime = DateTime.Now.ToString(),
        //                    Total_Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
        //                    billingAccount = accountNumber.ToString(),
        //                    Bill_Number = billNumber.ToString(),
        //                    Default_Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
        //                    EFinance_Fees = "0",
        //                    EPay_Bill_Record_ID = epayBillRec,
        //                    Ref_Info = refInfo.ToString(),
        //                    Request_id_inquiry = ProviderServiceRequestID.ToString(),
        //                    totalWithAddedMoney = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
        //                    CovergeEndDate = "",
        //                    minAmount = minAmt,
        //                    ProgramName = program,
        //                    Code = "200",
        //                    Message = "عمليه ناجحه",
        //                    Invoices = invoiceDataList
        //                };
        //                var feesRequestModel = new FeesRequest()
        //                {
        //                    Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)),
        //                    Brn = ProviderServiceRequestID,
        //                    ServiceListVersion = "1",
        //                    Version = "1"
        //                };

        //                var fees = EfinanaceFees_IN(ServiceID, UserId, epayBillRec, billingAccount, payAmtList, ProviderServiceRequestID);
        //                inquiryResponse.EFinance_Fees = fees.Fees.ToString();
        //                inquiryResponse.AddedMoney = fees.Fees.ToString();
        //                inquiryResponse.totalWithAddedMoney = (fees.Fees + invoiceDataList.Sum(x => decimal.Parse(x.amount))).ToString();
        //                inquiryResponse.Total_Amount = (fees.Fees + invoiceDataList.Sum(x => decimal.Parse(x.amount))).ToString();

        //                L = new Logging(JsonConvert.SerializeObject(inquiryResponse), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
        //                L.Exeucte();
        //            }
        //            else
        //            {
        //                inquiryResponse = new SubscriptionChannelsEfinance()
        //                {
        //                    Code = "-1",
        //                    Message = "خطا عام",
        //                    Total_Amount = "0",
        //                    Request_id_inquiry = ProviderServiceRequestID.ToString(),
        //                    Invoices = null
        //                };
        //            }
        //        }
        //    }

        //    catch (System.Exception ex)
        //    {
        //    }
        //    return inquiryResponse;
        //}
        private SubscriptionChannelsEfinance InsuranceInquiry_IN(int ServiceID, string billingAccount, string requestId, string serviceType, int tryCount = 0)
        {
            SubscriptionChannelsEfinance inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Efinance/PostEnquireBills");

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        BillingAcct = billingAccount,
                        ServiceType = serviceType,
                        BillerID = ServiceID.ToString(),
                        RequestID = requestId
                    };
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(response);


                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
                    {
                        var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        var educationYear = insurance.BankSvcRs.BillInqRs.BillRec.DisplayLabel.Where(x => x.LanguagePref == "ar-eg").FirstOrDefault().Text;
                        var accountNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct;
                        var curAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                        var curAmount = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                        var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;
                        var refInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
                        var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
                        var minAmt = curAmt.FirstOrDefault().RangeInfo.MinAmt;
                        var program = curAmt.FirstOrDefault().ShortDesc.FirstOrDefault().Text;

                        var invoiceDataList = new List<paymentAmounts>();
                        var payAmtList = new List<PayAmt>();
                        var invoiceData = new paymentAmounts();
                        foreach (var item in curAmt)
                        {
                            PayAmt payAmt = new PayAmt() { Amt = item.AmtDue, CurCode = "818", Sequence = item.Sequence.ToString() };
                            payAmtList.Add(payAmt);

                            invoiceData = new paymentAmounts()
                            {
                                amount = item.AmtDue,
                                currentCode = item.CurCode.ToString(),
                                minAmount = item.RangeInfo.ToString(),
                                paymentMode = item.PymtMode,
                                sequence = item.Sequence.ToString(),
                                shortDescAR = item.ShortDesc.Where(x => x.LanguagePref == "ar-eg").FirstOrDefault().Text,
                                shortDescEN = item.ShortDesc.Where(x => x.LanguagePref == "en-gb").FirstOrDefault().Text
                            };
                            invoiceDataList.Add(invoiceData);
                        }
                        inquiryResponse = new SubscriptionChannelsEfinance()
                        {
                            AccountName = customerName,
                            Account_number = accountNumber.ToString(),
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            Total_Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            billingAccount = accountNumber.ToString(),
                            Bill_Number = billNumber.ToString(),
                            Default_Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            EFinance_Fees = "0",
                            EPay_Bill_Record_ID = epayBillRec,
                            Ref_Info = refInfo.ToString(),
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            totalWithAddedMoney = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            CovergeEndDate = "",
                            minAmount = minAmt,
                            ProgramName = program,
                            Code = "200",
                            Message = "عمليه ناجحه",
                            Invoices = invoiceDataList
                        };
                        var feesRequestModel = new FeesRequest()
                        {
                            Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)),
                            Brn = ProviderServiceRequestID,
                            ServiceListVersion = "1",
                            Version = "1"
                        };

                        var fees = EfinanaceFees_IN(ServiceID, UserId, epayBillRec, billingAccount, payAmtList, ProviderServiceRequestID);
                        inquiryResponse.EFinance_Fees = fees.Fees.ToString();
                        inquiryResponse.AddedMoney = fees.Fees.ToString();
                        inquiryResponse.totalWithAddedMoney = (fees.Fees + invoiceDataList.Sum(x => decimal.Parse(x.amount))).ToString();
                        inquiryResponse.Total_Amount = (fees.Fees + invoiceDataList.Sum(x => decimal.Parse(x.amount))).ToString();

                        L = new Logging(JsonConvert.SerializeObject(inquiryResponse), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                        L.Exeucte();
                    }
                    else if (tryCount == 0 && ServiceID == 99926 && !string.IsNullOrEmpty(response) && response.Contains("No matched customer found"))
                    {
                        string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") + "1" + "-" + billingAccount;
                        inquiryResponse = InsuranceInquiry_IN(11221, billingAccount, efinancerequestId, serviceType, 1);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(response) && (response.Contains("No bill found for the mentioned customer") || response.Contains("تم بالفعل سداد المصاريف على هذه الخدم")))
                        {

                            inquiryResponse = new SubscriptionChannelsEfinance()
                            {
                                Code = "-1",
                                Message = "لا توجد فواتير مستحقة على العميل",
                                Total_Amount = "0",
                                Request_id_inquiry = ProviderServiceRequestID.ToString(),
                                Invoices = null
                            };
                        }
                        else if (response.Contains("لم يتم العثور على بيانات بهذا الكود أو الرقم"))
                        {
                            inquiryResponse = new SubscriptionChannelsEfinance()
                            {
                                Code = "-1",
                                Message = "لم يتم العثور على بيانات بهذا الكود أو الرقم القومي",
                                Total_Amount = "0",
                                Request_id_inquiry = ProviderServiceRequestID.ToString(),
                                Invoices = null
                            };
                        }
                        else
                        {
                            inquiryResponse = new SubscriptionChannelsEfinance()
                            {
                                Code = "-1",
                                Message = "خطا عام",
                                Total_Amount = "0",
                                Request_id_inquiry = ProviderServiceRequestID.ToString(),
                                Invoices = null
                            };
                        }
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
        }

        private SubscriptionChannelsEfinancePayment EfinancePayment_IN(int ServiceID, int brn, string requestId, int request)
        {
            SubscriptionChannelsEfinancePayment efinanceResponse = null;
            Models.EfinancePay.EFBPS efRes = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(brn, ((int)LogTypeID.ClientResponseInquire));
                var myResponseString = DB_Log.GetLog(brn, ((int)LogTypeID.MyResponseInquire));
                var insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(inquiryResponseString);
                var myResponse = JsonConvert.DeserializeObject<universityEfinance>(myResponseString);

                var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                var educationYear = insurance.BankSvcRs.BillInqRs.BillRec.DisplayLabel.Where(x => x.LanguagePref == "ar-eg").FirstOrDefault().Text;
                var accountNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct;
                var curAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                var curAmount = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;
                var refInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
                refInfo = !string.IsNullOrEmpty(refInfo) ? refInfo : "0";
                var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
                var billingAcct = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct;

                var invoiceDataList = new List<paymentAmounts>();
                var payAmtList = new List<PayAmt>();
                var invoiceData = new paymentAmounts();
                foreach (var item in curAmt)
                {
                    PayAmt payAmt = new PayAmt() { Amt = item.AmtDue, CurCode = "818", Sequence = item.Sequence.ToString() };
                    payAmtList.Add(payAmt);
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Efinance/SequencePayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                var json = new
                {
                    RequestID = requestId,
                    EPayBillRecID = epayBillRec,
                    PmtID = request.ToString(),
                    PmtRefInfo = refInfo,
                    BillingAcct = billingAcct,
                    BillNumber = billNumber,
                    FeesAmt = myResponse.AddedMoney,
                    BillerID = ServiceID.ToString(),
                    payAmts = payAmtList
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(json);
                    streamWriter.Write(json_new);
                }
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"<EFBPS> <SignonRq> <ClientDt>2022-11-16T15:49:24</ClientDt> <LanguagePref>ar-eg</LanguagePref> <SignonProfile> <Sender>EPAY</Sender> <Receiver>55554</Receiver> <MsgCode>RPADVRS</MsgCode> </SignonProfile> </SignonRq> <BankSvcRs> <Status> <StatusCode>0</StatusCode> <ShortDesc>Payment Advice Accepted</ShortDesc> </Status> <RqUID>2gbzu0-20024415-3292123311405059</RqUID> <PmtAdviceRs> <PmtRecAdviceStatus> <PmtTransId> <PmtId>202299002528871093</PmtId> <PmtIdType>EPTN</PmtIdType> </PmtTransId> <SettlDt>2022-11-17T00:00:00</SettlDt> </PmtRecAdviceStatus> </PmtAdviceRs> </BankSvcRs> </EFBPS>";// 

                    efRes = JsonConvert.DeserializeObject<Models.EfinancePay.EFBPS>(response);

                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();

                    if (efRes != null && efRes.BankSvcRs.Status != null && efRes.BankSvcRs.Status.StatusCode == 0)
                    {
                        efinanceResponse = new SubscriptionChannelsEfinancePayment()
                        {
                            AccountName = myResponse.AccountName,
                            Account_number = billingAcct,
                            AddedMoney = myResponse.AddedMoney,
                            AddedTime = DateTime.Now.ToString(),
                            Bill_Number = billNumber,
                            EPay_Bill_Record_ID = epayBillRec,
                            BillingAccount = myResponse.billingAccount,
                            TotalWithAddedMoney = myResponse.totalWithAddedMoney,
                            Request_id_payment = ProviderServiceRequestID.ToString(),
                            Code = "200",
                            Message = "عمليه ناجحه",
                            TransactionId = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            Total_Amount = myResponse.Total_Amount
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return efinanceResponse;
        }

        [HttpPost]
        [Tokenization]
        public SubscriptionChannelsEfinance Inquiry([FromBody] Efinance_SubscriptionChannels_model model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);


            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            string billingAccount = model.BillingAccount;
            string BillerID = model.ServiceID;
            string BillType = model.BillType;
            string result = "";


            //Updateمدفوعات الزمالة
            if (BillerID == "77749")
            {
                BillerID = "77753";
                model.ServiceID = "77753";
            }


            SubscriptionChannelsEfinance log_in = new SubscriptionChannelsEfinance();
            customerInfoSubscriptionChannels customerInfo_list = new customerInfoSubscriptionChannels();


            try
            {


                int CenterId = Int32.Parse(CenterID);


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterId);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))

                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.billingAccount = billingAccount;

                }
                else
                {





                    //added_money = DB.ExecuteSca lar(ConnectionString2, "Getaddedmoney", ServId).ToString();

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    request_id = get_request_id(billingAccount, int.Parse(BillerID), int.Parse(LoginedUser.UserId), ServId, 19, null);
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAccount, null, DS.ID, int.Parse(LoginedUser.UserId));
                        string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") + "-" + billingAccount.Split('-')[0];
                        log_in = InsuranceInquiry_IN(int.Parse(DS.ProviderCode), billingAccount, efinancerequestId, "MOE");
                        ////Integeration.Instance.DenominationID = DenominationId;
                        //Integeration.Instance.GetPSC(PSC, DenominationId);
                        //var baseAddress = PSC[0] + "inquireBills";
                        ////PSC[0] = "http://164.160.104.66:7001/EfinanceServices/rest/services/";

                        //var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        //http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                        //http.ContentType = "application/json";
                        //http.Method = "POST";
                        //http.Timeout = int.Parse(PSC[1]);

                        //using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        //{
                        //    string json = new JavaScriptSerializer().Serialize(new
                        //    {

                        //        billingAcccount = billingAccount.ToString(),
                        //        transactionId = request_id.ToString(),
                        //        billerId = BillerID.ToString(),
                        //        billNumber = billingAccount.ToString()

                        //    });

                        //    streamWriter.Write(json);
                        //}

                        //HttpStatusCode statusCode;


                        //var httpResponse = (HttpWebResponse)http.GetResponse();

                        //statusCode = httpResponse.StatusCode;
                        //using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        //{
                        //    result = streamReader.ReadToEnd();

                        //    if (statusCode.ToString() == "OK")
                        //    {


                        //        JObject o = JObject.Parse(result);


                        //        List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());
                        //        List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());
                        //        DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                        //        object sumObject, sumObject_cnt, minAmountObject;

                        //        sumObject = paymentAmounts.Sum(item => double.Parse(item.amount));
                        //        sumObject_cnt = paymentAmounts.Count;
                        //        minAmountObject = myObjectDT.Compute("Sum(minAmount)", "");

                        //        if (!String.IsNullOrEmpty(o["customerInfo"].ToString()))
                        //            customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfoSubscriptionChannels>(o["customerInfo"].ToString());

                        //        decimal efinance_amount = 0;
                        //        foreach (var item in feesAmounts)
                        //        {
                        //            efinance_amount = decimal.Parse(item.amount);
                        //            log_in.EFinance_Fees = (efinance_amount).ToString();
                        //        }


                        //        //Get Momken fees
                        //        //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(sumObject.ToString())).ToString();
                        //        decimal added_money = 0;
                        //        DB_Fee.GetFees(DenominationId, decimal.Parse(sumObject.ToString()), int.Parse(CenterID), out added_money);

                        //log_in.AddedMoney = (added_money + decimal.Parse(efinance_amount.ToString())).ToString();
                        //log_in.minAmount = minAmountObject.ToString();
                        //log_in.Account_number = billingAccount;

                        //log_in.Default_Amount = (sumObject.ToString());
                        //Effinice payment + Effinice fees
                        //log_in.Total_Amount = decimal.Parse(sumObject.ToString()) + decimal.Parse(efinance_amount.ToString()) + "";

                        log_in.UserId = LoginedUser.UserId;
                        log_in.CenterID = CenterID.ToString();
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                        //log_in.Bill_Number = o["billNumber"].ToString();
                        //log_in.billingAccount = o["billingAccount"].ToString();
                        log_in.Request_id_inquiry = request_id.ToString() + "|" + log_in.Request_id_inquiry;
                        //log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + decimal.Parse(log_in.AddedMoney)).ToString();
                        log_in.AddedTime = DateTime.Now.ToString();
                        //log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                        //log_in.Ref_Info = o["paymentRefInfo"].ToString();

                        //log_in.AccountName = customerInfo_list.custmerName;
                        //log_in.Invoices = paymentAmounts.ToList();

                        if (String.IsNullOrEmpty(customerInfo_list.custmerName))
                        {
                            //            log_in.AccountName = "";

                            //if (!String.IsNullOrEmpty(customerInfo_list.address))
                            //    log_in.ProgramName = customerInfo_list.address;
                            string accountName = log_in.AccountName;
                            decimal? totalWithAddedMoney = log_in.totalWithAddedMoney != null ? decimal.Parse(log_in.totalWithAddedMoney) : 0;
                            string totalAmount = log_in.Total_Amount;
                            string eFinance_Fees = log_in.EFinance_Fees;
                            decimal minAmount = log_in.minAmount != null ? decimal.Parse(log_in.minAmount) : 0;
                            string ePay_Bill_Record_ID = log_in.EPay_Bill_Record_ID;
                            string bill_Number = log_in.Bill_Number;

                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            log_in.billingAccount = billingAccount;
                        }
                    }
                    //}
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

                result = e.Message;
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
                log_in.billingAccount = billingAccount;
                log_in.Request_id_inquiry = request_id.ToString();
                log_in.UserId = LoginedUser.UserId;
                log_in.CenterID = CenterID.ToString();
            }

            log_in.Code = string.IsNullOrEmpty(log_in.Code) ? DtMsg.Rows[0][0].ToString() : log_in.Code;
            log_in.Message = string.IsNullOrEmpty(log_in.Message) ? DtMsg.Rows[0][1].ToString() : log_in.Message;
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + new JavaScriptSerializer().Serialize(log_in) + "' where Id='" + request_id + "'");
            return log_in;

        }

        [HttpPost]
        [Tokenization]
        public SubscriptionChannelsEfinance Fees([FromBody] Efinance_model_Partial_Amount model)
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            bool flag = true;
            int request_id = 0;
            //Account_info = get_account_info(request_id_inquiry);
            string paymentAmounts_ = "";
            //List<paymentAmounts> paymentAmounts_all = new List<paymentAmounts>();
            List<paymentAmounts> paymentAmounts = new List<paymentAmounts>();
            SubscriptionChannelsEfinance log_in = new SubscriptionChannelsEfinance();
            try
            {
                var result = "";

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, int.Parse(LoginedUser.AccountID));
                Boolean ServActive = Convert.ToBoolean(DB.ExecuteScalar(ConnectionString2, "GetEfinanceServicesStatues", ServId, model.service_id));
                if ((!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"])) || (!ServActive))

                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.Account_number = model.account_number;
                }
                else
                {



                    string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

                    //if (Validates.Authenticate(Usernm, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, model.service_id));
                    D = DB_Denomination.GetDenominationsDetails(DenominationId);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {


                        request_id = get_request_id(model.billingAccount, int.Parse(model.service_id), int.Parse(LoginedUser.UserId), ServId, 22, null);


                        DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(model.request_id_inquiry));


                        paymentAmounts_ = myDataSet_electricity.Tables[0].Rows[0]["paymentAmounts"].ToString();

                        paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_.ToString());


                        //Char delimiter = ',';
                        //String[] sequences_value = model.sequences.Split(delimiter);


                        foreach (var p in paymentAmounts)
                        {

                            if (decimal.Parse(p.minAmount) <= decimal.Parse(model.amount) && decimal.Parse(p.amount) >= decimal.Parse(model.amount))
                                p.amount = model.amount;
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), decimal.Parse(p.minAmount), decimal.Parse(p.amount), D.Interval);
                                flag = false;
                            }
                            break;
                        }
                        if (flag)
                        {
                            //Integeration.Instance.DenominationID = DenominationId;
                            Integeration.Instance.GetPSC(PSC, DenominationId);
                            // PSC[0] = "http://localhost:7001/EfinanceServicesTest/rest/services/";
                            var baseAddress = PSC[0] + "calculateFees";

                            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                            http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                            http.ContentType = "application/json";
                            http.Method = "POST";
                            http.Timeout = int.Parse(PSC[1]);

                            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                            {
                                string json = new JavaScriptSerializer().Serialize(new
                                {

                                    billingAccount = model.account_number,
                                    transactionId = request_id,
                                    billerId = model.service_id,
                                    billRecId = model.billRecId,
                                    paymentAmounts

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
                                    paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());
                                    DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                                    object sumObject;
                                    object sumObject_cnt;
                                    sumObject = myObjectDT.Compute("Sum(amount)", "");
                                    sumObject_cnt = myObjectDT.Compute("Count(amount)", "");
                                    log_in.Total_Amount = sumObject.ToString();
                                    decimal efinance_amount = 0;

                                    added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(sumObject.ToString())).ToString();

                                    foreach (var item in feesAmounts)
                                    {
                                        efinance_amount = decimal.Parse(item.amount);
                                        log_in.AddedMoney = (decimal.Parse(added_money.ToString()) + efinance_amount).ToString();
                                    }



                                    log_in.Total_Amount = (decimal.Parse(sumObject.ToString()) + decimal.Parse(added_money) + efinance_amount).ToString();

                                    log_in.UserId = (LoginedUser.UserId);
                                    log_in.CenterID = LoginedUser.AccountID.ToString();

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                    log_in.Account_number = model.account_number;
                                    log_in.Request_id_inquiry = request_id.ToString();
                                    log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + decimal.Parse(added_money) + efinance_amount).ToString();
                                    log_in.AddedTime = DateTime.Now.ToString();
                                    log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();


                                    log_in.AccountName = model.AccountName;
                                    log_in.billingAccount = model.billingAccount;

                                    log_in.Bill_Number = model.Bill_Number_val;
                                    log_in.Default_Amount = sumObject.ToString();
                                    log_in.EFinance_Fees = efinance_amount.ToString();
                                    log_in.Ref_Info = model.paymentRefInfo;
                                    log_in.Request_id_inquiry = request_id.ToString();
                                    log_in.Invoices = paymentAmounts.ToList();

                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount='" + decimal.Parse(log_in.totalWithAddedMoney) + "',Code='" + DtMsg.Rows[0][0].ToString() + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + model.account_number + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + result + "' where Id='" + request_id + "'");
                                    //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + log_in.Code + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "' where Id='" + request_id + "'");
                                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                                    foreach (paymentAmounts obj in paymentAmounts)
                                    {

                                        obj.shortDescAR = obj.shortDescAR.Replace("المبلغ المستحق عن ", string.Empty);


                                    }

                                    log_in.Invoices = paymentAmounts.ToList();


                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                    log_in.Account_number = model.account_number;

                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Provider_Response='" + result.ToString() + "' where Id='" + request_id + "'");



                                }

                            }
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
                    //}

                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة  !";
                    //    log_in.Code = "-203";
                    //    log_in.Account_number = account_number;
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
                log_in.Account_number = model.account_number;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Provider_Response='" + log_in.Message + "' where Id='" + request_id + "'");


            }
            log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            return log_in;

        }
        [HttpPost]
        [Tokenization]
        public SubscriptionChannelsEfinancePayment Payment([FromBody] Efinance_SubscriptionChannels_paymentlast model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);



            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;


            string ePay_Bill_Record_ID = model.EPay_Bill_Record_ID;
            string Bill_Number_val = model.Bill_Number_val;


            string BillerID = model.ServiceID;

            string ourRequestID = model.Request_id_inquiry.Split('|')[0];
            model.Request_id_inquiry = model.Request_id_inquiry.Split('|')[1];
            string request_id_inquiry = model.Request_id_inquiry;
            string paymentRefInfo = model.paymentRefInfo;
            string billingAccount = model.BillingAccount;


            //Updateمدفوعات الزمالة
            if (BillerID == "77749")
            {
                BillerID = "77753";
                model.ServiceID = "77753";
            }


            SubscriptionChannelsEfinancePayment log_in = new SubscriptionChannelsEfinancePayment();
            customerInfoSubscriptionChannels customerInfo_list = new customerInfoSubscriptionChannels();


            string AccountName = "", msg = "", paymentAmounts_ = "", Provider_Response = "", address = "";
            decimal AddedMoney = 0;
            decimal TotalAmount = 0;
            int DepositeId = 0;

            SubscriptionChannelsPaymentsMessageInfoDetails cls = new SubscriptionChannelsPaymentsMessageInfoDetails();

            try
            {
                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{

                D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerID);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));

                if (DenominationId != 0)
                {
                    try
                    {


                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(ourRequestID));
                        //TotalAmount = Convert.ToDecimal(myDataSet.Tables[0].Rows[0]["amount"]);
                        //AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                        //paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                        Provider_Response = Convert.ToString(myDataSet.Tables[0].Rows[0]["Provider_Response"]);
                        var providerInquiryResponse = new JavaScriptSerializer().Deserialize<SubscriptionChannelsEfinance>(Provider_Response);
                        //JObject o = JObject.Parse(Provider_Response);
                        //if (o["paymentRefInfo"] != null)
                        //    paymentRefInfo = o["paymentRefInfo"].ToString();
                        //if (o["customerInfo"] != null && !String.IsNullOrEmpty(o["customerInfo"].ToString()))
                        //    customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfoSubscriptionChannels>(o["customerInfo"].ToString());


                        //List<paymentAmounts> routes_list = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_);
                        //DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(paymentAmounts_);
                        //object sumObject;
                        //object sumObject_cnt;
                        //sumObject = routes_list.Sum(item => double.Parse(item.amount));
                        //sumObject_cnt = routes_list.Count;

                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                        //if (TotalAmount <float.Parse(D.MinValue.ToString()) ||TotalAmount> float.Parse(D.MaxValue.ToString()))
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                        //    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                        //}

                        //else
                        //{
                        TotalAmount = providerInquiryResponse != null && !string.IsNullOrEmpty(providerInquiryResponse.Total_Amount) ? decimal.Parse(providerInquiryResponse.Total_Amount) : TotalAmount;
                        if (TotalAmount <= cBalance)
                        {
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                          ServId, billingAccount));

                            if (DepositeId == 0)
                            {
                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, float.Parse(providerInquiryResponse.Total_Amount), billingAccount, LoginedUser.ChannelIdentifier);


                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAccount, null, DS.ID, int.Parse(LoginedUser.UserId));
                                string efinancerequestId = NewRequestId + "-" + DateTime.Now.ToString("MMddyyyymmss");
                                log_in = EfinancePayment_IN(int.Parse(DS.ProviderCode), int.Parse(request_id_inquiry), efinancerequestId, NewRequestId);

                                log_in.UserId = LoginedUser.UserId;
                                log_in.CenterID = CenterID;

                                //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));

                                //cls = checkEligibility_valid(int.Parse(request_id_inquiry), billingAccount, int.Parse(BillerID), int.Parse(LoginedUser.UserId), Bill_Number_val, ePay_Bill_Record_ID, paymentRefInfo, model.DateFrom, model.DateTo);

                                if (true)
                                {
                                    if (log_in.Code == "200")
                                    {

                                        try
                                        {

                                            //msg = cls.MessageDetails;

                                            //AddedMoney = TotalAmount - decimal.Parse(sumObject.ToString());




                                            //if (!String.IsNullOrEmpty(customerInfo_list.address))
                                            //{
                                            //    address = customerInfo_list.address.Replace('-', ';');

                                            //}


                                            var addedM = !string.IsNullOrEmpty(log_in.AddedMoney) && log_in.AddedMoney != "0" ? log_in.AddedMoney : providerInquiryResponse.AddedMoney;
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendDetailsMagic",
                                                                                (BillerID), billingAccount, AccountName,
                                                                                 "", "", log_in.Total_Amount, "0", 1,
                                                                                 LoginedUser.UserId, "200", msg, log_in.TransactionId, address, "", providerInquiryResponse.AccountName, int.Parse(ourRequestID)));

                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            //log_in.Account_number = billingAccount;
                                            //log_in.AccountName = AccountName.ToString();


                                            //log_in.Bill_Number = Bill_Number_val;
                                            //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                            //log_in.BillingAccount = billingAccount;


                                            ////Total Payment without Fees
                                            //log_in.Total_Amount = sumObject.ToString();
                                            ////Total Payment with Fees
                                            //log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount.ToString())).ToString();
                                            ////Total Fees
                                            //log_in.AddedMoney = AddedMoney.ToString();

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            log_in.AddedTime = DateTime.Now.ToString();
                                            log_in.CenterID = CenterID;




                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                  ServId, LoginedUser.UserId));



                                            //Electricity_log_Payment_Momken
                                            //log_in.Request_id_payment = cls.request_id.ToString();
                                            //Electricity_log_Payment_Effinince
                                            //log_in.ProviderPaymentID = cls.providerPaymentId;
                                            //Electricity_Invoice
                                            log_in.Invoice_num = DepositeId.ToString();

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString())
                                                            , Convert.ToDecimal(log_in.Total_Amount), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(log_in.Total_Amount));
                                            commission.Exeucte();
                                        }

                                        catch (System.Exception ex)
                                        {
                                            RequestStatus = 3;
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()), Convert.ToDecimal(log_in.Total_Amount), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val +
                                                ":service_id:" + BillerID + ":request_id_inquiry:" + request_id_inquiry + ":billingAccount:" + billingAccount + " :result:" + string.Empty + ": amount:" + TotalAmount +
                                                " response: " + ex.Message;
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                            //tt = "9";

                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, request_id);



                                            log_in.Account_number = billingAccount;
                                            log_in.AccountName = AccountName.ToString();


                                            //log_in.Bill_Number = Bill_Number_val;

                                            //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                            // log_in.BillingAccount = billingAccount;

                                            //Total Payment without Fees
                                            //log_in.Total_Amount = sumObject.ToString();
                                            //Total Payment with Fees
                                            //log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount.ToString())).ToString();
                                            //Total Fees
                                            //log_in.AddedMoney = (decimal.Parse(TotalAmount.ToString()) - decimal.Parse(sumObject.ToString())).ToString();

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                            log_in.AddedTime = DateTime.Now.ToString();
                                            log_in.CenterID = CenterID;
                                            //log_in.Request_id_payment = cls.request_id.ToString();

                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                            //log_in.ProviderPaymentID = cls.providerPaymentId;


                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                               ServId, LoginedUser.UserId));

                                            log_in.Invoice_num = DepositeId.ToString();


                                        }

                                    }
                                    else
                                    {

                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", new JavaScriptSerializer().Serialize(log_in), request_id);

                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(log_in.Code), DS.ServiceProviderID, model.Language);
                                        //log_in.BillingAccount = billingAccount;
                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                    }
                                }
                                else
                                {
                                    //if (cls.MessageDetails.Contains("timed out"))
                                    //{

                                    //    msg = cls.MessageDetails;

                                    //    AddedMoney = TotalAmount - decimal.Parse(sumObject.ToString());

                                    //    if (!String.IsNullOrEmpty(customerInfo_list.address))
                                    //    {
                                    //        address = customerInfo_list.address.Replace('-', ';');

                                    //    }

                                    //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_send",
                                    //                                    (BillerID), billingAccount, AccountName,
                                    //                                     "", "", TotalAmount, AddedMoney, 1,
                                    //                                     LoginedUser.UserId, "200", msg, "", address, "", int.Parse("0")));

                                    //    RequestStatus = 4;


                                    //    log_in.Account_number = billingAccount;
                                    //    log_in.AccountName = AccountName.ToString();


                                    //    log_in.Bill_Number = Bill_Number_val;
                                    //    log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                    //    log_in.BillingAccount = billingAccount;


                                    //    //Total Payment without Fees
                                    //    log_in.Total_Amount = sumObject.ToString();
                                    //    //Total Payment with Fees
                                    //    log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount.ToString())).ToString();
                                    //    //Total Fees
                                    //    log_in.AddedMoney = AddedMoney.ToString();

                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                    //    log_in.AddedTime = DateTime.Now.ToString();
                                    //    log_in.CenterID = CenterID;



                                    //    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                    //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                    //                                          ServId, LoginedUser.UserId));



                                    //    //Electricity_log_Payment_Momken
                                    //    log_in.Request_id_payment = cls.request_id.ToString();
                                    //    //Electricity_log_Payment_Effinince
                                    //    log_in.ProviderPaymentID = cls.providerPaymentId;
                                    //    //Electricity_Invoice
                                    //    log_in.Invoice_num = DepositeId.ToString();

                                    //    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()), Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                    //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);



                                    //    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                    //    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(sumObject.ToString()));
                                    //    commission.Exeucte();
                                    //}
                                    //else
                                    //{
                                    //    //int code = GetData.GetCode(msg);
                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                    //    log_in.BillingAccount = billingAccount;
                                    //    RequestStatus = 3;
                                    //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                    //}

                                }


                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                log_in.BillingAccount = billingAccount;
                            }

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                            log_in.BillingAccount = billingAccount;


                        }
                        //}
                    }

                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);


                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                }
                //}

                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    log_in.BillingAccount = billingAccount;
                //    RequestStatus = 3;
                //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                //}


            }
            catch (WebException e)
            {
                RequestStatus = 3;
                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage(cls.StateCode, DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":service_id:" + BillerID + ":request_id_inquiry:" + request_id_inquiry + ":billingAccount:" + billingAccount + ": amount:" + TotalAmount;


                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", e.Message, request_id);


            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? DtMsg.Rows[0][0].ToString() : log_in.Code;
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, int.Parse(LoginedUser.UserId));
            log_in.TransactionId = TransactionId;
            return log_in;

        }
        private SubscriptionChannelsPaymentsMessageInfoDetails checkEligibility_valid(int request_id_inquiry, string billingAccount, int BillerID, int userid, string Bill_Number, string ePay_Bill_Record_ID, string PaymentRefInfo, string DateFrom, string DateTo)
        {


            SubscriptionChannelsPaymentsMessageInfoDetails cls = new SubscriptionChannelsPaymentsMessageInfoDetails();
            string feesAmounts_ = "", paymentAmounts_ = "", amount_ = "", AccountName = "";


            var result = "";
            //Add payment Log
            get_request_id(billingAccount, BillerID, userid, ServId, 1, request_id_inquiry);



            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", request_id_inquiry);


                feesAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["feesAmounts"]);
                paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                amount_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);


                if (!string.IsNullOrEmpty(amount_) && Single.Parse(amount_) > 0)
                {
                    //Integeration.Instance.DenominationID = DenominationId;
                    Integeration.Instance.GetPSC(PSC, DenominationId);
                    //PSC[0] = "http://164.160.104.66:7001/EfinanceServices/rest/services/";
                    var baseAddress = PSC[0] + "paymentBills";

                    var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                    http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = int.Parse(PSC[1]);


                    List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(Convert.ToString(feesAmounts_));
                    List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(Convert.ToString(paymentAmounts_));

                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {



                        string json_new = "";
                        bool isProduction = bool.Parse(ConfigurationManager.AppSettings["IsProduction"] ?? "False");
                        if (isProduction)
                        {
                            json_new = new JavaScriptSerializer().Serialize(new
                            {

                                billingAccount = billingAccount,
                                transactionId = request_id,
                                billNumber = Bill_Number,
                                billRecId = ePay_Bill_Record_ID,
                                billerId = BillerID,
                                paymentRefInfo = PaymentRefInfo,
                                feesAmounts,
                                paymentAmounts,
                                dateFrom = DateFrom,
                                dateTo = DateTo
                            });
                        }
                        else
                        {
                            json_new = new JavaScriptSerializer().Serialize(new
                            {
                                billingAccount = billingAccount,
                                transactionId = request_id,
                                billNumber = Bill_Number,
                                billRecId = ePay_Bill_Record_ID,
                                billerId = BillerID,
                                paymentRefInfo = PaymentRefInfo,
                                feesAmounts,
                                paymentAmounts
                            });
                        }

                        streamWriter.Write(json_new);
                    }

                    HttpStatusCode statusCode;



                    var httpResponse = (HttpWebResponse)http.GetResponse();
                    statusCode = httpResponse.StatusCode;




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


                            cls.Amount = Convert.ToString(amount_);

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ProviderTransactionId='" + cls.providerPaymentId.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + result + "',transactions_types_id=1 where Id='" + request_id + "'");






                        }
                        else
                        {
                            cls.StateCode = GetData.GetCode(result);
                            cls.MessageDetails = result;
                            cls.StateMessage = result;
                            cls.request_id = request_id.ToString();
                            cls.Amount = Convert.ToString(amount_);
                            cls.providerPaymentId = "";




                        }






                    }
                }
                else
                {
                    cls.StateCode = -2;
                    cls.MessageDetails = "القيمة فارغة";
                    cls.StateMessage = "القيمة فارغة";
                    cls.request_id = request_id.ToString();

                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',transactions_types_id=1 where Id='" + request_id + "'");


                }




            }
            catch (System.Exception ex)
            {

                cls.StateCode = -3;
                cls.MessageDetails = ex.Message;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + ex.Message + "',transactions_types_id=1 where Id='" + request_id + "'");


            }

            return cls;

        }


        public SubscriptionChannelsEfinance EfinanceServicesInquiry(Efinance_SubscriptionChannels_model model)
        {
            SubscriptionChannelsEfinance feesModel = new SubscriptionChannelsEfinance();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenEfinance/Inquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"{\n  \"Test\": \"4\",\n  \"Bill_Number\": \"1811241517165261-2\",\n  \"EPay_Bill_Record_ID\": \"06d53293-bc8a-4bda-8437-a54582092aa9\",\n  \"Account_number\": \"41278494954\",\n  \"AccountName\": \"HUSSEIN HUSSEINY AMIN MOHAMED\",\n  \"billingAccount\": \"41278494954\",\n  \"EFinance_Fees\": \"0\",\n  \"Request_id_inquiry\": \"225895552\",\n  \"Ref_Info\": \"6\",\n  \"Default_Amount\": \"103\",\n  \"Code\": \"200\",\n  \"Message\": \"Success\",\n  \"CovergeEndDate\": \"12/06/2019\",\n  \"ProgramName\": \"ART BASIC BOUQUET 2011\",\n  \"RemainingLateDuesAfterPay\": \"0\",\n  \"Total_Amount\": \"103\",\n  \"UserId\": \"22307\",\n  \"CenterID\": \"24\",\n  \"totalWithAddedMoney\": \"103\",\n  \"AddedTime\": \"11/24/2018 3:16:21 PM\",\n  \"BalanceNow\": \"14.60\",\n   \"minAmount\":\"103\",\n  \"AddedMoney\": \"0\",\n  \"Invoices\": [\n    {\n      \"amount\": \"103\",\n      \"currentCode\": \"818\",\n      \"minAmount\": \"103\",\n      \"paymentMode\": \"RANGE\",\n      \"sequence\": \"1\",\n      \"shortDescAR\": \"دفع مصاريف الجامعات\",\n      \"shortDescEN\": \"ART Subscription 6 Months\"\n    }\n  ]\n}\n";// 
                    feesModel = new JavaScriptSerializer().Deserialize<SubscriptionChannelsEfinance>(response);
                }
            }
            catch (System.Exception ex)
            {
            }
            return feesModel;
        }
        public SubscriptionChannelsEfinancePayment EfinanceServicesPayment(Efinance_SubscriptionChannels_paymentlast model)
        {
            SubscriptionChannelsEfinancePayment feesModel = new SubscriptionChannelsEfinancePayment();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenEfinance/Payment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"{\n  \"Test\": \"10\",\n  \"Account_number\": \"19121800000035\",\n  \"AccountName\": \"0\",\n  \"Bill_Number\": \"19121800000035\",\n  \"EPay_Bill_Record_ID\": \"025d684d-c557-4d0f-b4eb-99ae0d5e7eec\",\n  \"BillingAccount\": \"19121800000035\",\n  \"ProviderPaymentID\": \"201999044445265462\",\n  \"Code\": \"200\",\n  \"تم السداد بنجاح\": \"Message \",\n  \"TotalWithAddedMoney\": \"25\",\n  \"Total_Amount\": \"25\",\n  \"AddedMoney\": \"0\",\n  \"Request_id_payment\": \"229571595\",\n  \"Invoice_num\": \"7660814\",\n  \"UserId\": \"22307\",\n  \"CenterID\": \"6\",\n  \"AddedTime\": \"12/29/2019 5:03:49 PM\",\n  \"BalanceNow\": \"120.37\"\n}\n";// 
                    feesModel = new JavaScriptSerializer().Deserialize<SubscriptionChannelsEfinancePayment>(response);
                }
            }
            catch (System.Exception ex)
            {
            }
            return feesModel;
        }

    }
}
