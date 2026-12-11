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
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using System.Text;
using System.Xml;
using MomknServices.IntegerationLayer;
using MomknServices.Constants;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;

namespace MomknServices.Controllers
{
    public class University_EfinanceController : ApiController
    {
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 142, UserId = 0;
        int ProviderServiceRequestID = 0;
        Logging L = new Logging();
        string[] PSC = new string[4];

        universityEfinance log_in = new universityEfinance();




        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                            account_number, userid,
                                                                         Convert.ToString(serv_id), 19, DBNull.Value, ServId));

            return req_id;
        }


        private BeeInquiryResponse BeeElectricityInquiry(int serviceID, string accountNumber)
        {
            BeeInquiryResponse topUpResponse = new BeeInquiryResponse();
            try
            {
                //in momkn 99007 is the service id 
                int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetEFinanceNewBeeServiceID", serviceID).ToString());

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenEducation/BeeUniversityInquiry?serviceID={0}&billingAccount={1}", newServiceID, accountNumber);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    topUpResponse = new JavaScriptSerializer().Deserialize<BeeInquiryResponse>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return topUpResponse;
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
        private universityEfinance FawryInquiry_IN(int ServiceID, string billingAccount, string requestId, string serviceType)
        {
            universityEfinance inquiryResponse = null;
            string extraBillingAcct = "";

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestId,
                    billingAcct = billingAccount.ToString(),
                    billertypeCode = Convert.ToString(ServiceID),
                    extraBillingAcct = extraBillingAcct
                };
                HttpStatusCode statusCode;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput);
                    streamWriter.Write(json_new);
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\azhar.txt";
                    sb.Append(Environment.NewLine + " Request Inquire >> " + new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput));
                    sb.Append(Environment.NewLine + " Response Inquire >> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                    fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);

                    L = new Logging(JsonConvert.SerializeObject(fawryRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                    string statusDesc = string.Empty;
                    if (statusCode.ToString() == "OK")
                    {
                        statusDesc = fawryRes.Response.PresSvcRs?.Status?.StatusDesc;
                    }
                    if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                    {
                        var customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                        var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                        var curAmt = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                        var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                        var refInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();
                        var billerTypeCode = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillTypeCode.ToString();
                        statusDesc = fawryRes.Response.PresSvcRs?.Status?.StatusDesc;

                        var invoiceDataList = new List<paymentAmounts>();
                        var payAmtList = new List<PayAmt>();
                        var invoiceData = new paymentAmounts();

                        invoiceData = new paymentAmounts()
                        {
                            sequence = "1",
                            amount = curAmt,
                            minAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.PaymentRange[0].Lower.Amt.ToString(),
                            shortDescAR = customerName,
                            shortDescEN = customerName
                        };
                        invoiceDataList.Add(invoiceData);

                        inquiryResponse = new universityEfinance()
                        {
                            AccountName = customerName,
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            billingAccount = billingAccount.ToString(),
                            Bills_Count = "1",// curAmt.Count.ToString(),
                            collageName = invoiceDataList.FirstOrDefault().shortDescAR,
                            Default_Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            //educationYear = educationYear,
                            EFinance_Fees = fees,
                            Ref_Info = refInfo != null ? refInfo.ToString() : "0",
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Request_id_payment = ProviderServiceRequestID.ToString(),
                            totalWithAddedMoney = "",
                            Code = "200",
                            Message = "عمليه ناجحه",
                            Invoices = invoiceDataList,
                            EPay_Bill_Record_ID = asyncRequestId.ToString(),
                            Bill_Number = billerTypeCode.ToString()

                        };
                        var feesRequestModel = new FeesRequest()
                        {
                            Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)),
                            Brn = ProviderServiceRequestID,
                            ServiceListVersion = "1",
                            Version = "1"
                        };

                        L = new Logging(JsonConvert.SerializeObject(inquiryResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                        L.Exeucte();


                        var fawryFees = FawryFees_IN(ServiceID, UserId, billingAccount, payAmtList, ProviderServiceRequestID);
                        inquiryResponse.EFinance_Fees = fees.ToString();
                        inquiryResponse.AddedMoney = fees.ToString();
                        inquiryResponse.totalWithAddedMoney = Convert.ToString(fawryFees.TotalAmount);
                        inquiryResponse.Total_Amount = Convert.ToString(fawryFees.TotalAmount);

                        L = new Logging(JsonConvert.SerializeObject(inquiryResponse), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
                        L.Exeucte();
                    }
                    else if (!string.IsNullOrEmpty(statusDesc) && statusDesc.Contains("Bill account is not available at biller repository"))
                    {
                        inquiryResponse = new universityEfinance()
                        {
                            Code = "-1",
                            Message = "لا يوجد طالب بهذا الرقم",
                            Total_Amount = "0",
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Invoices = null
                        };
                    }
                    else if (!string.IsNullOrEmpty(statusDesc) && statusDesc.Contains("Bill not available for payment"))
                    {
                        inquiryResponse = new universityEfinance()
                        {
                            Code = "-1",
                            Message = "لا توجد فواتير مستحقة للدفع",
                            Total_Amount = "0",
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Invoices = null
                        };
                    }
                    else
                    {
                        inquiryResponse = new universityEfinance()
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

            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
        }

        private FeesResponse FawryFees_IN(int serviceId, int userId, string billingAcct, List<PayAmt> payAmt, int brn)
        {
            FeesResponse feesResponse = null;
            try
            {
                //Add ProviderServiceRequest
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAcct, null, serviceId, userId);
                string ProviderResponse = DB_Log.GetLog(brn, 3);

                var electricityCardFawry = JsonConvert.DeserializeObject<universityEfinance>(ProviderResponse);
                var fees = electricityCardFawry.EFinance_Fees;

                if (fees != null)
                {
                    var datalist = new List<data>();
                    var data = new data() { key = "تكلفه الخدمه", name = null, value = fees.ToString() };
                    datalist.Add(data);

                    feesResponse = new FeesResponse()
                    {
                        Code = 200,
                        Message = "عمليه ناجحه",
                        TotalAmount = decimal.Parse(electricityCardFawry.Default_Amount) + decimal.Parse(fees.ToString()),
                        Amount = decimal.Parse(electricityCardFawry.Default_Amount),
                        Data = datalist,
                        Fees = decimal.Parse(fees.ToString()),
                        Brn = brn
                    };
                }
                foreach (var item in feesResponse.Data)
                {
                    item.name = item.value;
                }

                L = new Logging(JsonConvert.SerializeObject(feesResponse) + ":" + "FawryFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                L.Exeucte();
            }

            catch (System.Exception ex)
            {
            }
            return feesResponse;
        }

        [HttpGet]
        [Tokenization]

        public universityEfinance University_Efinance(/*String UserName, string Password, string CenterID,*/ string account_number, string service_id, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            int MinSequence = 0;
            int request_id = 0;
            try
            {
                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\azhar.txt";
                sb.Append(Environment.NewLine + " Request Inquire >> " + account_number + " ServiceId>> " + service_id);
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();
                var result = "";


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Account_number = account_number;

                }
                else
                {

                    decimal added_money = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString());

                    D = DB_Denomination.GetDenominationsDetailsCustom(ServId, 0, service_id);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    if (D.ID != 0)
                    {
                        request_id = get_request_id(account_number, int.Parse(service_id), UserId);
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, account_number, null, D.ID, int.Parse(LoginedUser.UserId));

                        if (service_id == "645" || service_id == "632")
                        {
                            Guid newGuid = Guid.NewGuid();
                            string requestID = newGuid.ToString();
                            log_in = FawryInquiry_IN(int.Parse(D.OldDenominationID), account_number, requestID, D.NameAr);
                        }
                        else
                        {
                            string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") /*+ "-" + account_number.Split('-')[0]*/;
                            log_in = InsuranceInquiry_IN(int.Parse(D.OldDenominationID), account_number, efinancerequestId, D.NameAr);
                            // var beeInqResponse = BeeElectricityInquiry(int.Parse(service_id), account_number);
                        }
                        if (log_in.Code == "200")
                        {
                            decimal customFees = 5m;
                            if (service_id == "645")
                                customFees = decimal.Parse(log_in.Amount) * 0.0228m;
                            else if (service_id == "99927" || service_id == "99926" || service_id == "11221" || service_id == "11365" || service_id == "11366") // efinance api fees
                            {
                                customFees = decimal.Parse(log_in.AddedMoney);
                            }
                            else if (service_id == "11523")
                            {
                                customFees = decimal.Parse(log_in.Amount) * 0.0228M;
                            }
                             
                            else // efinance
                            {
                                if (decimal.Parse(log_in.Amount) > 10000M)
                                {
                                    customFees = decimal.Parse(log_in.Amount) * 0.01M;

                                    if (customFees > 110M )
                                    {
                                        customFees = 110M;
                                    }
                                }
                                else
                                {
                                    customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.University, decimal.Parse(log_in.Amount));
                                    //customFees = decimal.Parse(log_in.AddedMoney);
                                }
                            }
                            log_in.AddedMoney = customFees.ToString();
                            var totalAmount = decimal.Parse(log_in.Amount) + customFees;
                            log_in.Total_Amount = log_in.totalWithAddedMoney = totalAmount.ToString();

                            log_in.UserId = UserId.ToString();
                            log_in.CenterID = LoginedUser.AccountID.ToString();

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                            log_in.AddedTime = DateTime.Now.ToString();
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + decimal.Parse(log_in.Total_Amount) + "',Code='" + log_in.Code + "',paymentAmounts='" + log_in.Amount + "',feesAmounts='" + log_in.AddedMoney + "',Provider_Response='" + result + "' where Id='" + request_id + "'");
                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                            log_in.Account_number = account_number;

                            string query = "update Electricity_log set Code = " + log_in.Code + ",Provider_Response='" + result.ToString() + "',ServicesId='" + ServId + "'where Id='" + request_id + "'";
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, query);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        log_in.Account_number = account_number;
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

                        if (httpResponse.StatusCode.ToString() == "InternalServerError")
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, Language);

                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                }


                log_in.Account_number = account_number;

            }

            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + log_in.Code + "',Message='" + log_in.Message + "' where Id='" + request_id + "'");

            return log_in;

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
        private universityEfinance InsuranceInquiry_IN(int ServiceID, string billingAccount, string requestId, string serviceType, int tryCount = 0)
        {
            universityEfinance inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //string BaseAddress = "http://localhost:8200/api/Efinance/PostEnquireBills";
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
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\LogUniv.txt";
                    sb.Append(Environment.NewLine + " Request Inquire >> " + BaseAddress);
                    sb.Append(Environment.NewLine + " Response Inquire >> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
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
                        inquiryResponse = new universityEfinance()
                        {
                            AccountName = customerName,
                            Account_number = accountNumber.ToString(),
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            billingAccount = accountNumber.ToString(),
                            Bills_Count = curAmount.Count.ToString(),
                            Bill_Number = billNumber.ToString(),
                            Bill_Number_val = billNumber.ToString(),
                            collageName = invoiceDataList.FirstOrDefault().shortDescAR,
                            Default_Amount = invoiceDataList.Sum(x => decimal.Parse(x.amount)).ToString(),
                            educationYear = educationYear,
                            EFinance_Fees = "0",
                            EPay_Bill_Record_ID = epayBillRec,
                            Ref_Info = refInfo != null ? refInfo.ToString() : "0",
                            Request_id_inquiry = ProviderServiceRequestID.ToString(),
                            Request_id_payment = ProviderServiceRequestID.ToString(),
                            totalWithAddedMoney = "",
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
                        if (!string.IsNullOrEmpty(response) && response.Contains("No bill found for the mentioned customer"))
                        {

                            inquiryResponse = new universityEfinance()
                            {
                                Code = "-1",
                                Message = "لا توجد فواتير مستحقة على العميل",
                                Total_Amount = "0",
                                Request_id_inquiry = ProviderServiceRequestID.ToString(),
                                Invoices = null
                            };
                        }
                        else
                        {
                            inquiryResponse = new universityEfinance()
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
    }
}
