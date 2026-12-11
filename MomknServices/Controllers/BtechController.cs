using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using MomknServices.Classes;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.IntegerationLayer;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using System.Linq;
using System.Net.Security;
using System.Globalization;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO;
using MomknServices.Models.FawryDTO.Calcel;
using FawryAPI.ElectricityCancellResDTO;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO;
using MomknServices.Client;
using System.Reflection;
using MomknServices.Classes.DAO;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;
using System.Text;

namespace MomknServices.Controllers
{
    public class BtechController : ApiController
    {
        Denomination D;
        Logging L = new Logging(); // added by george 
        DenominationServiceProvider DS;
        int ServId = 180, DenominationId = 0, UserId = 0;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataTable DtMsg;
        BtechInquiryRes BtechInquiry = new BtechInquiryRes();
        BtechPaymentRes BtechPayment = new BtechPaymentRes();
        IAccountsApi api;
        int ProviderServiceRequestID = 0; // added by george
        CultureInfo CI = new CultureInfo("ar-EG"); // added by george

        public BtechController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        class InquiryBTech
        {
            public string userId = "momkn";
            public string password = "hZ3BGBayXUCXsTnr";

            public string paymentCode { get; set; }
            public string transactionId { get; set; }
            public string billsCount { get; set; }

        }
        class PaymentBTech : InquiryBTech
        {
            public string billRefNumber { get; set; }
            public decimal amount { get; set; }
            public string fees { get; set; }
            public string asyncRqUID { get; set; }
            public string extraBillInfo { get; set; }

        }
        string[] PSC = new string[4];

        private int Return_Request_Id(int UserId, int ServId, string AccountNum, int TransationType, Single Amount = 0, int ReqId = 0, int BillsCount = 0)
        {
            int Req_Id = 0;
            if (Amount == 0 && ReqId == 0)
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddBTechLog", AccountNum, UserId, TransationType, BillsCount, 0, 0));
            }
            else
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddBTechLog", AccountNum, UserId, TransationType, BillsCount, Amount, ReqId));
            }

            return Req_Id;
        }

        private string send_invoice_direct(out string providerResponse, string requestID, string billerTypeCode, string PaymentCode, int RequestID, int BillsCount = 0)
        {
            string action_result = "";

            InquiryBTech IB = new InquiryBTech();
            Integeration.Instance.GetPSC(PSC, DenominationId);

            DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationId);
            DataRow[] dr = dt.Select("Name= 'userId'");
            IB.userId = (dr[0][1].ToString());
            dr = dt.Select("Name= 'password'");
            IB.password = (dr[0][1].ToString());
            //PSC[0] = "http://164.160.104.66:7001/btech/rest/service/";
            providerResponse = "";


            IB.transactionId = RequestID.ToString();
            IB.billsCount = BillsCount.ToString();
            IB.paymentCode = PaymentCode;



            string extraBillingAcct = BillsCount.ToString();

            BtechInquiryRes inquiryRes = new BtechInquiryRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestID,
                    billingAcct = PaymentCode.ToString(),
                    billertypeCode = billerTypeCode,
                    extraBillingAcct = extraBillingAcct
                };


                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\btech.txt";
                    sb.Append(Environment.NewLine + " Request Inquiry>>> " + new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput));
                    sb.Append(Environment.NewLine + " Response Inquiry>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    providerResponse = response;

                    if (statusCode.ToString() == "OK")
                    {
                        MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                        fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);

                        if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                        {

                            var customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                            var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                            var originalAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                            var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                            var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();

                            inquiryRes = new BtechInquiryRes()
                            {
                                Code = "200",
                                Message = "عمليه ناجحه",
                                Amount = originalAmount,
                                BillInfo = customerName,
                                AddedMoney = fees.ToString(),
                                TotalAmount = Convert.ToString(decimal.Parse(fees) + decimal.Parse(originalAmount))


                            };
                        }
                        else
                        {
                            inquiryRes = new BtechInquiryRes()
                            {
                                Code = "-1",
                                Message = "عمليه فاشلة"

                            };

                        }


                    }

                    L = new Logging(JsonConvert.SerializeObject(inquiryRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                }
            }

            catch (System.Exception ex)
            {
            }






            action_result = IL_Middleware.Connect(IB, PSC, "inquiry", "Basic ");
            return action_result;

        }

        private string send_Payment_direct(out string providerResponse, string RequestId, string PaymentCode, decimal Amount, string BillRefNumber, decimal Fees, string totalAmount, string serial, string paymentId, string billTypeCode, string requestID, string AsyncRqUID, string ExtraBillInfo, int BillsCount = 0)
        {

            string action_result = "";
            PaymentBTech PB = new PaymentBTech();
            DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationId);
            DataRow[] dr = dt.Select("Name= 'userId'");
            PB.userId = (dr[0][1].ToString());
            dr = dt.Select("Name= 'password'");
            PB.password = (dr[0][1].ToString());
            PB.paymentCode = PaymentCode;
            PB.transactionId = RequestId.ToString();
            PB.amount = Amount;
            PB.billRefNumber = BillRefNumber;
            PB.billsCount = BillsCount.ToString();
            PB.asyncRqUID = AsyncRqUID;
            PB.extraBillInfo = ExtraBillInfo;
            PB.fees = Fees.ToString();
            BtechPaymentRes paymentRes = null;

            //Connect Switch
            //PSC[2] = "momknKhadamatyServiceAdmin";
            //PSC[3] = "momknKhadamatyServiceAdminPass";

            providerResponse = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;


                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = requestID,
                    billerRefInfo = BillRefNumber,
                    asyncRequestId = AsyncRqUID,
                    billTypeCode = billTypeCode,
                    posSerial = serial,
                    amount = Amount.ToString(),
                    billingAcct = PaymentCode,
                    extraBillingAcct = BillsCount.ToString(),
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    providerResponse = response;

                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {

                        paymentRes = new BtechPaymentRes()
                        {
                            AddedMoney = Fees.ToString(),
                            AddedTime = DateTime.Now.ToString(),
                            PaymentCode = PaymentCode,
                            Code = "200",
                            CustomerData = ExtraBillInfo,
                            Message = "عمليه ناجحه",
                            TransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString() paymentId,
                            TotalAmount = totalAmount.ToString(),
                            Amount = Amount.ToString()

                        };
                    }


                }

                L = new Logging(JsonConvert.SerializeObject(paymentRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
            }

            catch (System.Exception ex)
            {
                paymentRes = new BtechPaymentRes()
                {
                    AddedMoney = Fees.ToString(),
                    AddedTime = DateTime.Now.ToString(),
                    PaymentCode = PaymentCode,
                    Code = "200",
                    CustomerData = ExtraBillInfo,
                    Message = "عمليه ناجحه",
                    TransactionId = paymentId,// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString() paymentId,
                    TotalAmount = totalAmount.ToString(),
                    Amount = Amount.ToString()

                };
                L = new Logging(JsonConvert.SerializeObject(paymentRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();

                action_result = IL_Middleware.Connect(PB, PSC, "payment", "Basic ");
                return action_result;
            }


            action_result = IL_Middleware.Connect(PB, PSC, "payment", "Basic ");
            return action_result;

        }


        [HttpPost]
        [Tokenization]
        public BtechInquiryRes OneByOneInquiry([FromBody] BTechOneInquiryReq model) // android
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;


            string PaymentCode = model.PaymentCode;

            int RequestID = 0;
            string BillRefNumber = "";
            string AsyncRqUID = "";

            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();

            string billertypecode = "768";

            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);

                }

                else
                {

                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

                    if (DenominationId != 0)
                    {
                        RequestID = Return_Request_Id(UserId, ServId, PaymentCode, 19);
                        string msg = "";
                        //msg = send_invoice_direct(PaymentCode, RequestID);
                        string providerResponse = "";
                        BtechInquiry = OneInquiry(model, requestID, billertypecode, out providerResponse); // api
                        BtechInquiry.InquiryId = RequestID.ToString();
                        DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", RequestID, providerResponse);
                        if (BtechInquiry.Code != "200")
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
                }
            }
            catch (WebException ex)
            {

                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }
            }

            BtechInquiry.Code = !string.IsNullOrEmpty(BtechInquiry.Code) ? BtechInquiry.Code : DtMsg.Rows[0][0].ToString();
            BtechInquiry.Message = !string.IsNullOrEmpty(BtechInquiry.Message) ? BtechInquiry.Message : DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechInquiry.Code + "',Message='" + BtechInquiry.Message + "',Amount='" + Convert.ToSingle(BtechInquiry.Amount) + "' where Id='" + RequestID + "'");
            return BtechInquiry;
        }


        private BtechInquiryRes OneInquiry(BTechOneInquiryReq model, string requestID, string billertypecode, out string providerResponse) // api
        {
            string extraBillingAcct = "";
            providerResponse = "";
            BtechInquiryRes inquiryRes = new BtechInquiryRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestID,
                    billingAcct = model.PaymentCode.ToString(),
                    billertypeCode = billertypecode,
                    extraBillingAcct = extraBillingAcct
                };


                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\btech.txt";
                    sb.Append(Environment.NewLine + " Request Inquiry>>> " + new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput));
                    sb.Append(Environment.NewLine + " Response Inquiry>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    providerResponse = response;

                    if (statusCode.ToString() == "OK")
                    {
                        MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                        fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);

                        if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                        {

                            var customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                            var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                            var originalAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                            var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                            var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();

                            inquiryRes = new BtechInquiryRes()
                            {
                                Code = "200",
                                Message = "عمليه ناجحه",
                                Amount = originalAmount,
                                BillInfo = customerName,
                                AddedMoney = fees.ToString(),
                                TotalAmount = Convert.ToString(decimal.Parse(fees) + decimal.Parse(originalAmount))
                            };
                        }
                        else
                        {
                            inquiryRes = new BtechInquiryRes()
                            {
                                Code = "-1",
                                Message = "عمليه فاشلة"

                            };

                        }


                    }

                    L = new Logging(JsonConvert.SerializeObject(inquiryRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryRes;

        }

        private BtechPaymentRes OnePayment(BTechOnePaymentReq model, string BillRefNumber, string AsyncRqUID, string Fees, string Amount, string serial, string paymentId, decimal totalAmount, string ExtraBillInfo, out string providerResponse, string extrabillingacctkey, string paymentRequestId) // api
        {
            string billTypeCode = "768";
            providerResponse = "";


            BtechPaymentRes paymentRes = new BtechPaymentRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;


                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = paymentRequestId,
                    billerRefInfo = BillRefNumber,
                    asyncRequestId = AsyncRqUID,
                    billTypeCode = billTypeCode,
                    posSerial = serial,
                    amount = Amount.ToString(),
                    billingAcct = model.PaymentCode,
                    extraBillingAcct = extrabillingacctkey,
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);

                    StringBuilder sb = new StringBuilder();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    //string response = "{\n  \"Response\": {\n    \"SignonRs\": {\n      \"ServerDt\": \"2023-09-05T18:49:56.236\",\n      \"Language\": \"ar-eg\",\n      \"SignonProfile\": {\n        \"Sender\": \"MAGICPAY\",\n        \"Receiver\": \"MAGICPAY_INT\",\n        \"MsgCode\": \"PmtAddRs\",\n        \"Version\": \"MAGICPAY\"\n      }\n    },\n    \"PaySvcRs\": {\n      \"RqUID\": \"9b2a2ccc-b121-4e25-8242-7886c6c9b36f\",\n      \"AsyncRqUID\": \"9edb8e1b-74af-4595-9f19-d674bf4983f1\",\n      \"MsgRqHdr\": {\n        \"NetworkTrnInfo\": {\n          \"OriginatorCode\": \"MAGICPAY\",\n          \"TerminalId\": \"14055434\"\n        },\n        \"ClientTerminalSeqId\": \"24160050154556-09052023\",\n        \"CustomProperties\": {\n          \"CustomProperty\": [\n            {\n              \"Key\": \"CustRefNum\",\n              \"Value\": \"100004593495\"\n            },\n            {\n              \"Key\": \"TrxDate\",\n              \"Value\": \"Tue Sep 05 18:49:54.882 EEST 2023\"\n            }\n          ]\n        }\n      },\n      \"Status\": {\n        \"StatusCode\": 200,\n        \"Severity\": \"Info\",\n        \"StatusDesc\": \"Success.\"\n      },\n      \"PmtAddRs\": {\n        \"PmtInfoVal\": [\n          {\n            \"status\": {\n              \"StatusCode\": 200,\n              \"Severity\": \"Info\",\n              \"StatusDesc\": \"Success.\"\n            },\n            \"PmtTransId\": [\n              {\n                \"PmtId\": \"8034de15-b3fa-4993-8b79-65c2d14a69ca\",\n                \"PmtIdType\": \"FPTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:56.196\"\n              },\n              {\n                \"PmtId\": \"5ade73ee-eff6-412d-a404-267c3b42b69b\",\n                \"PmtIdType\": \"BNKPTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:54.882\"\n              },\n              {\n                \"PmtId\": \"8967759741\",\n                \"PmtIdType\": \"BNKDTN\",\n                \"CreatedDt\": \"2023-09-05T18:49:55.166\"\n              },\n              {\n                \"PmtId\": \"100004593495\",\n                \"PmtIdType\": \"FCRN\",\n                \"CreatedDt\": \"2023-09-05T18:49:54.882\"\n              }\n            ],\n            \"PmtInfo\": {\n              \"CorrelationUID\": \"5ade73ee-eff6-412d-a404-267c3b42b69b\",\n              \"BillingAcct\": \"5167584\",\n              \"BillRefNumber\": \"89f1ff49-01d0-4b01-807a-ec1a9d11ec52\",\n              \"BillTypeCode\": 768,\n              \"BankId\": \"MAGICPAY\",\n              \"DeliveryMethod\": \"INT\",\n              \"CurAmt\": {\n                \"Amt\": 233.00,\n                \"CurCode\": \"EGP\"\n              },\n              \"FeesAmt\": {\n                \"Amt\": 9.50,\n                \"CurCode\": \"EGP\"\n              },\n              \"DepAccIdFrom\": {\n                \"AcctId\": \"14055434\",\n                \"AcctType\": \"Default\",\n                \"AcctCur\": \"EGP\",\n                \"Balance\": {\n                  \"Balance\": 50756.61,\n                  \"CurCode\": \"EGP\"\n                }\n              },\n              \"PmtMethod\": \"Cash\",\n              \"PrcDt\": \"2016-07-24\",\n              \"MerchantName\": \"MAGICPAY\"\n            }\n          }\n        ]\n      }\n    }\n  }\n}";// streamReader.ReadToEnd();

                    providerResponse = response;

                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {

                        paymentRes = new BtechPaymentRes()
                        {
                            AddedMoney = Fees,
                            AddedTime = DateTime.Now.ToString(),
                            PaymentCode = model.PaymentCode,
                            Code = "200",
                            CustomerData = ExtraBillInfo,
                            Message = "عمليه ناجحه",
                            TransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString() paymentId,
                            TotalAmount = totalAmount.ToString(),
                            Amount = Amount.ToString()

                        };
                    }


                }

                L = new Logging(JsonConvert.SerializeObject(paymentRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
            }

            catch (System.Exception ex)
            {
                paymentRes = new BtechPaymentRes()
                {
                    AddedMoney = Fees,
                    AddedTime = DateTime.Now.ToString(),
                    PaymentCode = model.PaymentCode,
                    Code = "200",
                    CustomerData = ExtraBillInfo,
                    Message = "عمليه ناجحه",
                    TransactionId = paymentId,// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString() paymentId,
                    TotalAmount = totalAmount.ToString(),
                    Amount = Amount.ToString()
                };
                L = new Logging(JsonConvert.SerializeObject(paymentRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
                return paymentRes;
            }
            return paymentRes;
        }




        [HttpPost]
        [Tokenization]
        public BtechPaymentRes OneByOnePayment([FromBody] BTechOnePaymentReq model) // android
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            StringBuilder sb = new StringBuilder();
            var filePath = @"C:\DB\btech.txt";
            sb.Append(Environment.NewLine + " Request >>> " + UserId);
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PaymentCode = model.PaymentCode;
            string RequestId = model.RequestId;

            Guid newGuid = Guid.NewGuid();
            string PaymentrequestID = newGuid.ToString();

            string count_trans = "0";
            int PaymentRequestID = 0;
            string ProviderResponse = "", BillRefNumber = "", AsyncRqUID = "", Fees = "", Amount = "", ExtraBillInfo = "", PaymentBillInfo = "", billTypeCode = "", extraBillingAcctKey = "";

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;

            D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
            DenominationId = D.ID;
            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

            if (DenominationId != 0)
            {
                try
                {

                    try
                    {

                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                        }

                        else
                        {

                            count_trans = (DB.ExecuteScalar(ConnectionString2, "CountBtechTransaction", RequestId, 1).ToString());
                            if (count_trans == "0")
                            {
                                ProviderResponse = DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select ProviderResponse from Btech_Log where Id='" + Int32.Parse(RequestId) + "'and PaymentCode='" + PaymentCode + "'and CenterId='" + CenterID + "'").ToString();
                                if (!string.IsNullOrEmpty(ProviderResponse))
                                {

                                    var fawryInquiryResponse = JsonConvert.DeserializeObject<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(ProviderResponse);
                                    model.PaymentCode = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillingAcct.ToString();
                                    BillRefNumber = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillRefNumber.ToString();
                                    billTypeCode = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillTypeCode.ToString();
                                    AsyncRqUID = fawryInquiryResponse.Response.PresSvcRs.AsyncRqUID.ToString();
                                    extraBillingAcctKey = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey[0]?.Value?.ToString() ?? "";
                                    ExtraBillInfo = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                    Amount = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                                    Fees = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[1].CurAmt.Amt.ToString();

                                }
                                PaymentRequestID = Return_Request_Id(UserId, ServId, PaymentCode, 1, Single.Parse(Amount), Int32.Parse(RequestId));

                                if (decimal.Parse(Amount) < 1)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MaxValue, D.MaxValue, D.Interval);
                                }
                                else
                                {
                                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                                    decimal total_inv;
                                    total_inv = decimal.Parse(Amount) + decimal.Parse(Fees);
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Single.Parse(Amount), PaymentCode, LoginedUser.ChannelIdentifier);

                                        string msg = "";
                                        //msg = send_Payment_direct(PaymentRequestID.ToString() + "b", PaymentCode, decimal.Parse(Amount), BillRefNumber, decimal.Parse(Fees), AsyncRqUID, ExtraBillInfo);
                                        //msg = " {\"ServiceId\":308,\"KHDTransId\":30110961,\"SenderTransId\":null,\"Consumer\":null,\"PaymentStatus\":\"Success.\",\"Amount\":736.0,\"NetAmount\":736.0,\"Fields\":[{\"SFId\":1448,\"Label\":null,\"Value\":\"3739790\"},{\"SFId\":1451,\"Label\":\"Status\",\"Value\":\"200:Success.\"},{\"SFId\":1450,\"Label\":\"FPTN\",\"Value\":\"b47abb16-dfd6-499b-b29c-889e0575b37f\"},{\"SFId\":1449,\"Label\":\"FCRN\",\"Value\":\"4582817171\"},{\"SFId\":1452,\"Label\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\"}],\"Fees\":0.0,\"ServiceCount\":0,\"Balance\":9769.396,\"Reciept\":{\"InvoiceId\":30110961,\"ServiceId\":308,\"PmtType\":null,\"ServiceName\":\"دفع فاتورة\",\"ProviderId\":136,\"ProviderName\":\"بي تك                                             \",\"Categoryid\":0,\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":736.0,\"Fees\":0.00,\"AddedTime\":\"2020-09-10T12:45:03.233\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"عند البطئ فى الشبكات قد يستغرق تنفيذ العملية 24 ساعة\",\"TotalAmount\":736.00,\"Date\":\"2020/9/10\",\"Time\":\"12:45\",\"Fields\":[{\"SFId\":1448,\"FieldName\":\"رقم الفاتورة\",\"Value\":\"3739790\",\"Rank\":0,\"FieldType\":3},{\"SFId\":1449,\"FieldName\":\"FCRN\",\"Value\":\"4582817171\",\"Rank\":0,\"FieldType\":1},{\"SFId\":1452,\"FieldName\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\",\"Rank\":0,\"FieldType\":1}]},\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
                                        string paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");
                                        string paymentResponse = "";
                                        BtechPayment = OnePayment(model, BillRefNumber, AsyncRqUID, Fees, Amount, LoginedUser.ChannelIdentifier, paymentId, total_inv, ExtraBillInfo, out paymentResponse, extraBillingAcctKey, PaymentrequestID);
                                         if (BtechPayment.Code == "200")
                                        {
                                            //JObject o = JObject.Parse(msg);
                                            if (true)
                                            {
                                                PaymentBillInfo = ExtraBillInfo;
                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                BtechPayment.CustomerDataList = GetData.GetListOfCustomerData(PaymentBillInfo);
                                                //BtechPayment.PaymentCode = PaymentCode;
                                                //BtechPayment.CustomerData = PaymentBillInfo;
                                                //BtechPayment.AddedMoney = Fees;
                                                //BtechPayment.TotalAmount = total_inv.ToString();
                                                //BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = UserId.ToString();
                                                BtechPayment.ProviderFooter = "powered by fawry";
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_sendMagic]", PaymentRequestID, Amount, UserId, PaymentCode, Fees, BtechPayment.CustomerData, BtechPayment.TransactionId)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                 decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId);

                                                BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                               // DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", RequestId, paymentResponse);

                                            }
                                            else
                                            {

                                                DtMsg = DB_MessageMapping.GetMessage(-1, DS.ServiceProviderID, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                            }
                                        }
                                        else
                                        {
                                            if (msg.Contains("timed out"))
                                            {
                                                RequestStatus = 4;


                                                BtechPayment.PaymentCode = PaymentCode;

                                                BtechPayment.AddedMoney = Fees;
                                                BtechPayment.TotalAmount = total_inv.ToString();
                                                BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = UserId.ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);

                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_sendMagic]", PaymentRequestID, Amount, UserId, PaymentCode, Fees, BtechPayment.CustomerData, BtechPayment.TransactionId)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                 decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId);
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveAccount, 0, model.Language);

                                                RequestStatus = 3;
                                                api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId);

                                            }
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);

                                    }
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            }
                        }
                    }
                    catch (WebException ex)
                    {

                        sb.Append(Environment.NewLine + " exception >>> " + ex.Message);
                        File.AppendAllText(filePath, sb.ToString());
                        sb.Clear();
                        RequestStatus = 3;
                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                     decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId).ToString();
                        if (ex.Response != null)
                        {
                            using (WebResponse response = ex.Response)
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                        }


                    }

                }
                catch (SqlException sqlex)
                {
                    sb.Append(Environment.NewLine + " exception >>> " + sqlex.Message);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    RequestStatus = 3;
                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                    if (sqlex.Message.Contains("Cannot insert duplicate key"))
                    {
                        DataTable DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);

                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                }
            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

            }
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            BtechPayment.TransactionId = TransactionId;
            BtechPayment.Message = DtMsg.Rows[0][1].ToString();
            BtechPayment.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechPayment.Code + "',Message='" + BtechPayment.Message + "',InvId='" + BtechPayment.InvoiceNum + "' where Id='" + PaymentRequestID + "'");
            BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(CenterID)).ToString();
            return BtechPayment;

        }



        [HttpPost]
        [Tokenization]
        public BtechInquiryRes BTechInquiry([FromBody] BTechInquiryReq model) // many installements
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PaymentCode = model.PaymentCode;
            string BillsCount = model.BillsCount;
            string providerResponse = "";


            //string added_money;
            //DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

            //DB_Fee.GetFees(DenominationId, decimal.Parse(model.Amount), int.Parse(CenterID), out added_money);

            int RequestID = 0;
            string BillRefNumber = "";
            string AsyncRqUID = "";

            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();

            string billertypecode = "769";


            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

                    if (DenominationId != 0)
                    {


                        RequestID = Return_Request_Id(UserId, ServId, PaymentCode, 19, 0, 0, int.Parse(BillsCount));


                        string msg = "";
                        msg = send_invoice_direct(out providerResponse, requestID, billertypecode, PaymentCode, RequestID, int.Parse(BillsCount));
                        //msg = "{\"ServiceId\":308,\"BillerStatus\":\"BillUnpaid\",\"Amount\":729.00,\"BillRefNumber\":\"ac2b1e73-97eb-4d84-a6fe-343ce58f6808\",\"AsyncRqUID\":\"6ec09e8b-5cb1-40dd-8189-10bf78e84d31\",\"ExtraBillInfo\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699,00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\",\"Fees\":7.00,\"BillInfo\":[],\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";


                        DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", RequestID, msg);
                        //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Btech_Log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (Validates.CheckJSON(msg))
                            {
                                JObject o = JObject.Parse(msg);
                                if (true)
                                {

                                    BtechInquiry.Amount = o["amount"].ToString();
                                    BtechInquiry.BillerStatus = "BillUnpaid";
                                    BtechInquiry.BillInfo = o["extraBillInfo"].ToString();
                                    BtechInquiry.AddedMoney = o["fees"].ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    BtechInquiry.InquiryId = RequestID.ToString();
                                    BillRefNumber = o["billRefNumber"].ToString();
                                    AsyncRqUID = o["asyncRqUID"].ToString();
                                    BtechInquiry.TotalAmount = (decimal.Parse(o["amount"].ToString()) + decimal.Parse(o["fees"].ToString())).ToString();

                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);

                                }
                            }
                            else
                                // DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(msg), DS.ServiceProviderID, model.Language);
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                }
            }
            catch (WebException ex)
            {


                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                }


            }

            BtechInquiry.Message = DtMsg.Rows[0][1].ToString();
            BtechInquiry.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechInquiry.Code + "',Message='" + BtechInquiry.Message + "',Amount='" + Convert.ToSingle(BtechInquiry.Amount) + "' where Id='" + RequestID + "'");

            return BtechInquiry;

        }


        [HttpPost]
        [Tokenization]
        public BtechPaymentRes BTechPayment([FromBody] BTechPaymentReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PaymentCode = model.PaymentCode;
            string BillsCount = model.BillsCount;
            string RequestId = model.RequestId;



            string count_trans = "0";
            int PaymentRequestID = 0;
            string ProviderResponse = "", BillRefNumber = "", AsyncRqUID = "", Fees = "", Amount = "", ExtraBillInfo = "", PaymentBillInfo = "", billTypeCode = "769", extraBillingAcctKey = model.BillsCount;


            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;


            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();

            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                    count_trans = (DB.ExecuteScalar(ConnectionString2, "CountBtechTransaction", RequestId, 1).ToString());
                    if (count_trans == "0")
                    {

                        ProviderResponse = DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select ProviderResponse from Btech_Log where Id='" + Int32.Parse(RequestId) + "' and PaymentCode='" + PaymentCode + "' and CenterId='" + CenterID + "' and BillsCount='" + BillsCount + "'").ToString();
                        if (!string.IsNullOrEmpty(ProviderResponse))
                        {

                            var fawryInquiryResponse = JsonConvert.DeserializeObject<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(ProviderResponse);
                            model.PaymentCode = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillingAcct.ToString();
                            BillRefNumber = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillRefNumber.ToString();
                            billTypeCode = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillTypeCode.ToString();
                            AsyncRqUID = fawryInquiryResponse.Response.PresSvcRs.AsyncRqUID.ToString();
                            extraBillingAcctKey = BillsCount.ToString();
                            ExtraBillInfo = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                            Amount = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                            Fees = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.BillSummAmt[1].CurAmt.Amt.ToString();


                            D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                            DenominationId = D.ID;
                            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

                        }
                        if (DenominationId != 0)
                        {
                            try
                            {

                                PaymentRequestID = Return_Request_Id(Convert.ToInt32(LoginedUser.UserId), ServId, PaymentCode, 1, Single.Parse(Amount), Int32.Parse(RequestId), int.Parse(BillsCount));

                                if (decimal.Parse(Amount) < 1)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                }
                                else
                                {
                                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                                    decimal total_inv;
                                    total_inv = decimal.Parse(Amount) + decimal.Parse(Fees);
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Single.Parse(Amount), PaymentCode, LoginedUser.ChannelIdentifier);
                                        string msg = "";

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));

                                        string paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");

                                        string providerResponse = "";
                                        msg = send_Payment_direct(out providerResponse, PaymentRequestID.ToString() + "b", PaymentCode, decimal.Parse(Amount), BillRefNumber, decimal.Parse(Fees), total_inv.ToString(), LoginedUser.ChannelIdentifier, paymentId, billTypeCode, requestID, AsyncRqUID, ExtraBillInfo, int.Parse(BillsCount));
                                        //msg = " {\"ServiceId\":308,\"KHDTransId\":30110961,\"SenderTransId\":null,\"Consumer\":null,\"PaymentStatus\":\"Success.\",\"Amount\":736.0,\"NetAmount\":736.0,\"Fields\":[{\"SFId\":1448,\"Label\":null,\"Value\":\"3739790\"},{\"SFId\":1451,\"Label\":\"Status\",\"Value\":\"200:Success.\"},{\"SFId\":1450,\"Label\":\"FPTN\",\"Value\":\"b47abb16-dfd6-499b-b29c-889e0575b37f\"},{\"SFId\":1449,\"Label\":\"FCRN\",\"Value\":\"4582817171\"},{\"SFId\":1452,\"Label\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\"}],\"Fees\":0.0,\"ServiceCount\":0,\"Balance\":9769.396,\"Reciept\":{\"InvoiceId\":30110961,\"ServiceId\":308,\"PmtType\":null,\"ServiceName\":\"دفع فاتورة\",\"ProviderId\":136,\"ProviderName\":\"بي تك                                             \",\"Categoryid\":0,\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":736.0,\"Fees\":0.00,\"AddedTime\":\"2020-09-10T12:45:03.233\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"عند البطئ فى الشبكات قد يستغرق تنفيذ العملية 24 ساعة\",\"TotalAmount\":736.00,\"Date\":\"2020/9/10\",\"Time\":\"12:45\",\"Fields\":[{\"SFId\":1448,\"FieldName\":\"رقم الفاتورة\",\"Value\":\"3739790\",\"Rank\":0,\"FieldType\":3},{\"SFId\":1449,\"FieldName\":\"FCRN\",\"Value\":\"4582817171\",\"Rank\":0,\"FieldType\":1},{\"SFId\":1452,\"FieldName\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\",\"Rank\":0,\"FieldType\":1}]},\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
                                        DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", PaymentRequestID, providerResponse);
                                        if (Validates.CheckJSON(msg))
                                        {
                                            JObject o = JObject.Parse(msg);
                                            if (true)
                                            {
                                                PaymentBillInfo = ExtraBillInfo;
                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                BtechPayment.PaymentCode = PaymentCode;
                                                BtechPayment.CustomerData = PaymentBillInfo;
                                                BtechPayment.CustomerDataList = GetData.GetListOfCustomerData(PaymentBillInfo);
                                                BtechPayment.AddedMoney = Fees;
                                                BtechPayment.TotalAmount = total_inv.ToString();
                                                BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = LoginedUser.UserId.ToString();
                                                BtechPayment.ProviderFooter = "powered by fawry";
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_sendMagic]", PaymentRequestID, Amount, LoginedUser.UserId, PaymentCode, Fees, BtechPayment.CustomerData, BtechPayment.TransactionId)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                Convert.ToDecimal(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId).ToString();

                                                BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ProviderError, DS.ServiceProviderID, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                            }
                                        }
                                        else
                                        {
                                            if (msg.Contains("timed out"))
                                            {
                                                RequestStatus = 4;


                                                BtechPayment.PaymentCode = PaymentCode;

                                                BtechPayment.AddedMoney = Fees;
                                                BtechPayment.TotalAmount = total_inv.ToString();
                                                BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = UserId.ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_sendMagic]", PaymentRequestID, Amount, UserId, PaymentCode, Fees, BtechPayment.CustomerData, BtechPayment.TransactionId)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                Convert.ToDecimal(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId).ToString();
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();

                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                    }
                                }
                            }
                            catch (SqlException sqlex)
                            {
                                RequestStatus = 3;
                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                    }
                }
            }
            catch (WebException ex)
            {

                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

            }

            BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(CenterID)).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            BtechPayment.Message = DtMsg.Rows[0][1].ToString();
            BtechPayment.Code = DtMsg.Rows[0][0].ToString();
            BtechPayment.TransactionId = TransactionId;
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechPayment.Code + "',Message='" + BtechPayment.Message + "',InvId='" + BtechPayment.InvoiceNum + "' where Id='" + PaymentRequestID + "'");
            return BtechPayment;
        }
    }
}
