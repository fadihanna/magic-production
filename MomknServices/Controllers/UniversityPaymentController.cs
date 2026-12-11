using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Newtonsoft.Json;
using System.Text;
using MomknServices.IntegerationLayer;
using MomknServices.Constants;

namespace MomknServices.Controllers
{
    public class UniversityPaymentController : ApiController
    {
        Denomination D;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 142, DenominationId = 0, UserId = 0, request_id = 0;
        string[] PSC = new string[4];
        universityEfinance log_in = new universityEfinance();
        int ProviderServiceRequestID = 0;
        DataTable DtMsg;
        Logging L = new Logging();
        string ExceptionError = "";
        bool IsSuccess = false;

        public UniversityPaymentController()
        {
        }
        private universityEfinance FawryPaymentAPI(int ServiceID, int brn, string requestId, int request, string serial)
        {
            universityEfinance universityEfinance = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(brn, ((int)LogTypeID.ClientResponseInquire));
                var myResponseString = DB_Log.GetLog(brn, ((int)LogTypeID.MyResponseInquire));
                var myResponse = JsonConvert.DeserializeObject<universityEfinance>(myResponseString);

                var invoiceDataList = new List<paymentAmounts>();
                var payAmtList = new List<PayAmt>();
                var invoiceData = new paymentAmounts();
                /*  foreach (var item in curAmt)
                  {
                      PayAmt payAmt = new PayAmt() { Amt = item.AmtDue, CurCode = "818", Sequence = item.Sequence.ToString() };
                      payAmtList.Add(payAmt);
                  }*/

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);

                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = requestId,
                    billerRefInfo = myResponse.Ref_Info,
                    asyncRequestId = myResponse.EPay_Bill_Record_ID,
                    billTypeCode = ServiceID.ToString(),
                    posSerial = serial,
                    amount = myResponse.Amount.ToString(),
                    billingAcct = myResponse.billingAccount,
                    extraBillingAcct = "",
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
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\azhar.txt";
                    sb.Append(Environment.NewLine + " Request Payment >> " + new JavaScriptSerializer().Serialize(fawryPaymentInputDTO));
                    sb.Append(Environment.NewLine + " Response Payment >> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    L = new Logging(JsonConvert.SerializeObject(fawryPaymentres), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {
                        IsSuccess = true;

                        universityEfinance = new universityEfinance()
                        {
                            AccountName = myResponse.AccountName + "رقم الطالب المرجعي" + myResponse.billingAccount,
                            Account_number = myResponse.billingAccount,
                            AddedMoney = myResponse.AddedMoney,
                            AddedTime = DateTime.Now.ToString(),
                            Amount = myResponse.Amount,
                            billingAccount = myResponse.billingAccount,
                            Bills_Count = myResponse.Bills_Count,
                            collageName = myResponse.collageName,
                            Default_Amount = myResponse.Default_Amount,
                            educationYear = myResponse.educationYear,
                            EFinance_Fees = myResponse.EFinance_Fees,
                            Ref_Info = myResponse.Ref_Info,
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Request_id_payment = ProviderServiceRequestID.ToString(),
                            totalWithAddedMoney = myResponse.totalWithAddedMoney,
                            Code = "200",
                            Message = "عمليه ناجحه",
                            Invoices = myResponse.Invoices,
                            TransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),
                            Total_Amount = myResponse.Total_Amount
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return universityEfinance;
        }

        private universityEfinance InsurancePayment_IN(int ServiceID, int brn, string requestId, int request)
        {
            universityEfinance universityEfinance = null;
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
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Efinance/SequencePayment"); // changed from 8100 to 8900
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

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\LogUniv2.txt";
                    sb.Append(Environment.NewLine + " Request payment >> " + BaseAddress);
                    sb.Append(Environment.NewLine + " Response payment >> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    efRes = JsonConvert.DeserializeObject<Models.EfinancePay.EFBPS>(response);

                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();

                    if (efRes != null && efRes.BankSvcRs.Status != null && efRes.BankSvcRs.Status.StatusCode == 0)
                    {
                        IsSuccess = true;
                        universityEfinance = new universityEfinance()
                        {
                            AccountName = myResponse.AccountName,
                            Account_number = billingAcct,
                            AddedMoney = myResponse.AddedMoney,
                            AddedTime = DateTime.Now.ToString(),
                            Amount = myResponse.Amount,
                            billingAccount = billingAcct,
                            Bills_Count = myResponse.Bills_Count,
                            Bill_Number = billNumber,
                            Bill_Number_val = billNumber,
                            collageName = myResponse.collageName,
                            Default_Amount = myResponse.Default_Amount,
                            educationYear = educationYear,
                            EFinance_Fees = myResponse.EFinance_Fees,
                            EPay_Bill_Record_ID = epayBillRec,
                            Ref_Info = refInfo,
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Request_id_payment = ProviderServiceRequestID.ToString(),
                            totalWithAddedMoney = myResponse.totalWithAddedMoney,
                            Code = "200",
                            Message = "عمليه ناجحه",
                            Invoices = myResponse.Invoices,
                            TransactionId = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            Total_Amount = myResponse.Total_Amount
                        };
                    }
                    else if (efRes != null && efRes.BankSvcRs.Status != null && efRes.BankSvcRs.Status.StatusCode == 9037 && efRes.BankSvcRs.Status.ShortDesc.Contains("Bill already Paid or being"))
                    {

                        IsSuccess = false;
                        universityEfinance = new universityEfinance()
                        {
                            AccountName = myResponse.AccountName,
                            Account_number = billingAcct,
                            AddedMoney = myResponse.AddedMoney,
                            AddedTime = DateTime.Now.ToString(),
                            Amount = myResponse.Amount,
                            billingAccount = billingAcct,
                            Bills_Count = myResponse.Bills_Count,
                            Bill_Number = billNumber,
                            Bill_Number_val = billNumber,
                            collageName = myResponse.collageName,
                            Default_Amount = myResponse.Default_Amount,
                            educationYear = educationYear,
                            EFinance_Fees = myResponse.EFinance_Fees,
                            EPay_Bill_Record_ID = epayBillRec,
                            Ref_Info = refInfo,
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Request_id_payment = ProviderServiceRequestID.ToString(),
                            totalWithAddedMoney = myResponse.totalWithAddedMoney,
                            Code = "-1",
                            Message = "هذه الفاتورة تم او جاري دفعها ",
                            Invoices = myResponse.Invoices,
                            TransactionId = "",
                            Total_Amount = myResponse.Total_Amount
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return universityEfinance;
        }
        [HttpPost]
        [Tokenization]
        public universityEfinance UniversityPayment([FromBody] Efinance_payment model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string account_number = model.account_number;
            string AccountName = model.AccountName;
            string Address = model.Address;
            string Due_Date = model.Due_Date;
            string Bills_Count = model.Bills_Count;
            string ePay_Bill_Record_ID = model.ePay_Bill_Record_ID;
            string Bill_Number_val = model.Bill_Number_val;
            string Default_Amount = model.Default_Amount;
            string EFinance_Fees = model.EFinance_Fees;
            string service_id = model.service_id;
            string request_id_inquiry = model.request_id_inquiry.Split('|')[1];
            string requestId = model.request_id_inquiry.Split('|')[0];
            string paymentRefInfo = model.paymentRefInfo;
            string billingAccount = model.billingAccount;
            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;

            decimal added_money = 0;

            decimal Amount = 0;
            int DepositeId = 0;

            request_id = 0;

            MessageInfo cls = new MessageInfo();

            try
            {
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, service_id);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;

                if (DenominationId != 0)
                {
                    try
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = CenterID;


                        DataSet myDataSet_electricity = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(requestId));
                        var originalAmount = decimal.Parse(myDataSet_electricity.Tables[0].Rows[0]["paymentAmounts"].ToString());
                        var originalFees = decimal.Parse(myDataSet_electricity.Tables[0].Rows[0]["feesAmounts"].ToString());

                        decimal customFees = 5m;
                        if (service_id == "645")
                            customFees = originalAmount * 0.0228m;
                        else
                            customFees = originalFees;

                        Amount = originalAmount + customFees;

                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                        if (Amount < 1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            log_in.Account_number = account_number;
                            log_in.Request_id_payment = request_id.ToString();
                        }

                        else
                        {
                            if (Amount <= cBalance)
                            {
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                               140, account_number));

                                if (DepositeId == 0)
                                {
                                    NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, (float)Amount, billingAccount, LoginedUser.ChannelIdentifier);

                                    model.request_id_inquiry = request_id_inquiry;
                                    InquiryRequest inquiryRequest = new InquiryRequest()
                                    {
                                        BillingAccount = model.billingAccount,
                                        ServiceListVersion = "1",
                                        Version = "1"
                                    };

                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, account_number, null, D.ID, int.Parse(LoginedUser.UserId));

                                    if (service_id == "645" || service_id == "632")
                                    {
                                        Guid newGuid = Guid.NewGuid();
                                        string requestID = newGuid.ToString();
                                        account_number = billingAccount;
                                        AccountName = AccountName + " رقم الطالب المرجعي " + account_number;
                                        log_in = FawryPaymentAPI(int.Parse(D.OldDenominationID), int.Parse(request_id_inquiry), requestID, NewRequestId, LoginedUser.ChannelIdentifier);
                                    }
                                    else
                                    {
                                        string efinancerequestId = NewRequestId + "-" + DateTime.Now.ToString("MMddyyyymmss")/* + "-" + account_number.Split('-')[0]*/;
                                        log_in = InsurancePayment_IN(int.Parse(D.OldDenominationID), int.Parse(request_id_inquiry), efinancerequestId, NewRequestId);
                                    }
                                    //var beePayReponse = Beesend_invoice(model, int.Parse(service_id), account_number, requestId);
                                    added_money = 0;


                                    if (log_in.Code == "200")
                                    {
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "university_egypt_sendMagic",
                                                                         service_id, account_number, AccountName,
                                                                         Address, Due_Date, Amount, added_money, 1,
                                                                         UserId, log_in.Message, log_in.Message, null, request_id.ToString(), log_in.TransactionId));
                                        log_in.AddedMoney = customFees.ToString();
                                        log_in.Total_Amount = originalAmount.ToString();
                                        log_in.totalWithAddedMoney = Amount.ToString();

                                        RequestStatus = 2;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                        log_in.AddedTime = DateTime.Now.ToString();
                                        log_in.CenterID = CenterID;

                                        log_in.Invoice_num = DepositeId.ToString();
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) + added_money), decimal.Parse(Amount.ToString()), added_money, 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), " ", false, NewRequestId);
                                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", log_in.Message, request_id.ToString());


                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                                        log_in.Account_number = account_number;
                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    log_in.Account_number = account_number;
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                log_in.Account_number = account_number;
                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (IsSuccess)
                        {
                            victorysms.getMessage("el7a2 mosiba", "A", "01285875862");
                         //   victorysms.getMessage("el7a2 mosiba", "A", "01229411164");
                            victorysms.getMessage("el7a2 mosiba", "A", "01221578887");
                        }
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);


                        ExceptionError = sqlex.Message;
                        log_in.Account_number = account_number;

                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    log_in.Account_number = account_number;

                }
            }
            catch (WebException e)
            {
                if (IsSuccess)
                {
                    victorysms.getMessage("el7a2 mosiba", "A", "01285875862");
                 //   victorysms.getMessage("el7a2 mosiba", "A", "01229411164");
                    victorysms.getMessage("el7a2 mosiba", "A", "01221578887");
                }
                ExceptionError = e.Message;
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


                log_in.Account_number = account_number;
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Message='" + log_in.Message + "',Request='" + ExceptionError + "' where Id='" + request_id + "'");
            IsSuccess = false;
            log_in.TransactionId = TransactionId;
            return log_in;
        }

        private TransactionPaymentRequestOutputDTO Beesend_invoice(Efinance_payment efinance_Payment, int serviceId, string accountNumber, string requestId)
        {
            TransactionPaymentRequestOutputDTO paymentResponse = new TransactionPaymentRequestOutputDTO();
            try
            {
                //in momkn 99007 is the service id int , string , string 
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", serviceId).ToString());

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/MomkenEducation/BeeUniversityPayment?serviceID={0}&accountNumber={1}&requestId={2}", newServiceID, accountNumber, requestId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(efinance_Payment);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    paymentResponse = new JavaScriptSerializer().Deserialize<TransactionPaymentRequestOutputDTO>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return paymentResponse;
        }

        private InquiryResponse Taqa_NatGas_Inquiry_Result(int ServiceID, InquiryRequest Model)
        {
            InquiryResponse inquiryResponse = new InquiryResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/WEBillInquiry?serviceID={0}", ServiceID);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(Model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(response);
                    foreach (var item in inquiryResponse.Data)
                    {
                        item.name = item.value;
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
        }
        private universityEfinance University_EfinanceInquiry(string account_number, string service_id, string Language = "ar")
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenEducation/Inquiry?account_number={0}&service_id={1}", account_number, service_id);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();///"{\n \"Account_number\":\"1211120060100348\",\n \"AccountName\":\"NotAvailable\",\n \"collageName\":\"كلية التربية أسوان\",\n \"educationYear\":\"الفرقة الثالثة\",\n \"Bill_Number\":\"142096-33\",\n \"Bills_Count\":\"1\",\n \"EPay_Bill_Record_ID\":\"43f4fba8-60fe4475-84d8-fba9fff94951\",\n \"Bill_Number_val\":\"142096-33\",\n \"Default_Amount\":\"91.75\",\n \"EFinance_Fees\":\"123.45\",\n \"Request_id_inquiry\":\"225334635\",\n \"Ref_Info\":\"\",\n \"Code\":\"200\",\n \"Message\":\"Success\",\n \"Amount\":\"91.75\",\n \"AddedMoney\":\"123.45\",\n \"Total_Amount\":\"215.20\",\n \"Request_id_payment\": null,\n \"Invoice_num\": null,\n \"UserId\":\"190\",\n \"CenterID\":\"100\",\n \"totalWithAddedMoney\":\"215.20\",\n \"AddedTime\":\"8/19/2017 6:03:06\",\n \"BalanceNow\":\"2418.13\",\n \"billingAccount\":\"12111200601003\",\n \"Invoices\": [\n    {\n     \"amount\":\"91.75\",\n     \"currentCode\":\"818\",\n     \"minAmount\":\"91.75\",\n     \"paymentMode\":\"RANGE\",\n     \"sequence\":\"1\",\n     \"shortDescAR\":\" دراسية مصروفات\",\n     \"shortDescEN\":\"College fees\"\n    }\n  ]\n}\n";// 
                    log_in = new JavaScriptSerializer().Deserialize<universityEfinance>(response);
                }
            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return log_in;
        }

        private universityEfinance send_invoice(Efinance_payment efinance_Payment, int serviceId)
        {
            SIPayRes paymentResponse = new SIPayRes();
            universityEfinance _universityEfinance = null;
            PaymentRequest paymentRequest = new PaymentRequest()
            {
                BillingAccount = efinance_Payment.billingAccount,
                Brn = int.Parse(efinance_Payment.request_id_inquiry),
                Amount = decimal.Parse(efinance_Payment.Amount_val),
                Version = "1",
                ServiceListVersion = "1",
                localDate = DateTime.Now,

            };
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Momken/WEBillPayment?serviceId={0}", serviceId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(paymentRequest);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"{\n  \"TransactionId\": \"1547963\",\n  \"Code\": \"200\",\n  \"عملية ناجحة\": \"Message \",\n  \"count\": \"\",\n  \"AddedTime\": \"12/05/2022 00:00:25 PM\",\n  \"BalanceNow\": \"668900.75\",\n  \"TotalWithAddedMoney\": \"\",\n  \"Total_Amount\": \"465.0\",\n  \"AddedMoney\": \"\",\n  \"ProviderTransactionID\": \"\",\n  \"Data\": [\n    [\n      {\n        \"Key\": \"customerName\",\n        \"Value\": \"كلية االقتصاد و العلوم السياسية\",\n        \"اسم الكلية\": \"Name \"\n      },\n      {\n        \"key\": \"customerNumber\",\n        \"value\": \"14120140100376\",\n        \"رقم الطالب\": \"Name \"\n      },\n      {\n        \"Key\": \"providerTransactionID\",\n        \"Value\": \"\",\n        \"Name \": \"الرقم المرجعي \"\n      },\n      {\n        \"Key\": \"amount\",\n        \"Value\": \"465.0\",\n        \"Name\": \"المبلغ\"\n      },\n      {\n        \"Key\": \"transactionID\",\n        \"Value\": \"3460545530\",\n        \"Name\": \"رقم العمليه\"\n      }\n    ]\n  ],\n  \"receipts\": [\n\n    {\n      \"title\": {\n        \"serviceName\": \"مصاريف جامعات\"\n      },\n      \"header\": {\n        \"data\": [\n\n          {\n            \"key\": \"date\",\n            \"value\": \"19:14:29 31/05/2021\",\n            \"name\": \"التاريخ\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"1\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n\n          {\n            \"key\": \"accountID\",\n            \"value\": \"6\",\n            \"name\": \"رقم الحساب\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"1\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n\n          {\n            \"key\": \"providerTransactionID\",\n            \"value\": \"\",\n            \"name\": \"الرقم المرجعي\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"1\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n\n          {\n            \"key\": \"serviceCode\",\n            \"value\": \"XXX\",\n            \"name\": \"كود الخدمه\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"1\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n\n          {\n            \"key\": \"transactionId\",\n            \"value\": \"3460545530\",\n            \"name\": \"رقم العمليه\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"1\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n\n          {\n            \"key\": \"paidAmount\",\n            \"value\": \"465.0\",\n            \"name\": \"المبلغ المدفوع\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"1\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n\n          }\n\n        ]\n      },\n      \"body\": {\n        \"data\": [\n\n          {\n            \"key\": \"providerFees\",\n            \"value\": \"5.70\",\n            \"name\": \"كلفه مزود الخدمه\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"2\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n\n          {\n            \"Key\": \"customerName\",\n            \"Value\": \"كلية األقتصاد و العلوم السياسية\",\n            \"Name\": \"اسم الكلية\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"2\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n\n          {\n            \"Key\": \"customerNumber\",\n            \"Value\": \"14120140100376\",\n            \"Name\": \"رقم الطالب\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": \"2\",\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          },\n          {\n            \"key\": \"paidAmount\",\n            \"value\": \"465.0\",\n            \"name\": \"المبلغ المدفوع\",\n            \"type\": \"0,1,2,3\",\n            \"alignment\": 1,\n            \"bold\": \"false\",\n            \"fontSize\": \"0,1,2\"\n          }\n        ]\n      }\n    }\n  ],\n  \"disclaimer\": \"\",\n  \"footer\": \"16379 ممكن عمالء خدمة\\r\\nwww.momkn.com.eg\"\n}";// 
                    paymentResponse = new JavaScriptSerializer().Deserialize<SIPayRes>(response);
                }
                log_in = new universityEfinance()
                {
                    TransactionId = paymentResponse.TransactionId,
                    Code = paymentResponse.Code,
                    AddedTime = paymentResponse.AddedTime,
                    Total_Amount = paymentResponse.Total_Amount
                };
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
        private universityEfinance send_invoice(Efinance_payment model)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/MomkenEducation/Payment");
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
                    string response = streamReader.ReadToEnd();//"{\n    \"TransactionId\": \"789456\",\n    \"Account_number\": \"29905011802755\",\n    \"AccountName\": \"السيد الحصاوى\",\n    \"collageName\": \"جامعة اسكندرية\",\n    \"educationYear\": \"2021\",\n    \"Bill_Number\": \"123456\",\n    \"Bills_Count\": \"1\",\n    \"EPay_Bill_Record_ID\": null,\n    \"Bill_Number_val\": null,\n    \"Default_Amount\": \"10\",\n    \"EFinance_Fees\": \"2\",\n    \"Request_id_inquiry\": \"11111\",\n    \"Ref_Info\": null,\n    \"Code\": \"200\",\n    \"Message\": \"عملية ناجحة\",\n    \"Amount\": \"10\",\n    \"AddedMoney\": \"2\",\n    \"Total_Amount\": \"12\",\n    \"Request_id_payment\": \"123456\",\n    \"Invoice_num\": \"55555\",\n    \"UserId\": \"10\",\n    \"CenterID\": \"15\",\n    \"totalWithAddedMoney\": \"12\",\n    \"AddedTime\": \"2022-08-08\",\n    \"BalanceNow\": \"122\",\n    \"billingAccount\": \"15\",\n    \"Invoices\": null\n  }";//
                    log_in = new JavaScriptSerializer().Deserialize<universityEfinance>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return log_in;
        }
    }
}
