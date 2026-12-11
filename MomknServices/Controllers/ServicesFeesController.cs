
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using MomknServices.Classes;
using System.Web;
using System;
using System.Data;
using MomknServices.DBLayer;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;

namespace MomknServices.Controllers
{
    public class ServicesFeesController : ApiController
    {
        Denomination D;
        DenominationServiceProvider DS;
        DataTable DtMsg;
        int UserId = 0, ProviderServiceRequestID = 0;
        Logging L = new Logging();
        [HttpGet]
        [Tokenization]
        public FeesModel GetServicesFees(/*string UserName, string Password, string CenId,*/string ServId, string Amount, string Language = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
            int DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
            D = DB_Denomination.GetDenominationsDetailsPartner(int.Parse(ServId), 0, "0");
            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);

            FeesModel Fees = new FeesModel();
            try
            {


                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{
                if (ServId == "7")
                    DenominationId = 364;

                //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(Amount)).ToString();
                decimal added_money = 0;
                //if (ServId == "198")
                //{
                //    added_money = GetBeeServiceCharge("0", 4842, double.Parse(Amount));

                //    //DB_Fee.GetFees(DenominationId, Convert.ToDecimal(Amount), int.Parse(LoginedUser.AccountID), out added_money);
                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                //    Fees.Amount = Amount;
                //    Fees.Fees = added_money.ToString();
                //    Fees.TotalAmount = ((decimal.Parse(Amount)) + (added_money)).ToString();
                //    Fees.CenterID = LoginedUser.AccountID;
                //    Fees.Message = DtMsg.Rows[0][1].ToString();
                //    Fees.Code = DtMsg.Rows[0][0].ToString();
                //}
                //else

                if (ServId == "176")
                {
                    Fees = new FeesModel()
                    {
                        Amount = Amount,
                        Fees = "30",
                        Code = "200",
                        Message = "عمليه ناجحه",
                        CenterID = LoginedUser.AccountID,
                        TotalAmount = (decimal.Parse(Amount) + 30).ToString()
                    };
                }
                else if (DenominationId == 364)
                {
                    decimal amount = decimal.Parse(Amount);
                    decimal addedMoney = 0;
                    if (amount >= 1 && amount <= 100)
                        addedMoney = 4.5m;
                    else if (amount > 100 && amount <= 125)
                        addedMoney = 5.5m;
                    else if (amount > 125 && amount <= 150)
                        addedMoney = 6;
                    else if (amount > 150 && amount <= 175)
                        addedMoney = 6.5m;
                    else if (amount > 175 && amount <= 200)
                        addedMoney = 7;
                    else if (amount > 200 && amount <= 250)
                        addedMoney = 8;
                    else if (amount > 250 && amount <= 350)
                        addedMoney = 9;
                    else if (amount > 350 && amount <= 500)
                        addedMoney = 12;
                    else if (amount > 500 && amount <= 1000)
                        addedMoney = 14;
                    else if (amount > 1000 && amount <= 5000)
                        addedMoney = 17;
                    else if (amount > 5000)
                        addedMoney = 20;
                    else
                        addedMoney = 4.5m;

                    Fees = new FeesModel()
                    {
                        Amount = Amount,
                        Fees = addedMoney.ToString(),
                        Code = "200",
                        Message = "عمليه ناجحه",
                        CenterID = LoginedUser.AccountID,
                        TotalAmount = (decimal.Parse(Amount) + addedMoney).ToString()
                    };
                }
                else if (DenominationId == 62)
                {
                    if (D.Partner == 7)
                    {
                        int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID2", DS.DenominationID, 0).ToString());
                        decimal addedMoney = GetServiceCharge("0", newServiceID, double.Parse(Amount));
                        Fees = new FeesModel()
                        {
                            Amount = Amount,
                            Fees = addedMoney.ToString(),
                            Code = "200",
                            Message = "عمليه ناجحه",
                            CenterID = LoginedUser.AccountID,
                            TotalAmount = (decimal.Parse(Amount) + addedMoney).ToString()
                        };
                    }
                    else if (D.Partner == 15)
                    {
                        decimal addedMoney = decimal.Parse(GetServiceCharge(630, Amount.ToString()));
                        Fees = new FeesModel()
                        {
                            Amount = Amount,
                            Fees = addedMoney.ToString(),
                            Code = "200",
                            Message = "عمليه ناجحه",
                            CenterID = LoginedUser.AccountID,
                            TotalAmount = (decimal.Parse(Amount) + addedMoney).ToString()
                        };
                    }
                    else if (D.Partner == 4)
                    {
                        decimal addedMoney = GetServiceFeesKhdamaty(Convert.ToDecimal(Amount), 2);
                        Fees = new FeesModel()
                        {
                            Amount = Amount,
                            Fees = addedMoney.ToString(),
                            Code = "200",
                            Message = "عمليه ناجحه",
                            CenterID = LoginedUser.AccountID,
                            TotalAmount = (decimal.Parse(Amount) + addedMoney).ToString()
                        };
                    }
                    else
                    {
                        Fees = GetBillServicesFees(int.Parse(ServId), Amount);
                    }
                }
                else if (DenominationId == 66)
                {
                    if (D.Partner == 7)
                    {
                        int newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceID2", DS.DenominationID, 0).ToString());
                        decimal addedMoney = GetServiceCharge("0", newServiceID, double.Parse(Amount));
                        Fees = new FeesModel()
                        {
                            Amount = Amount,
                            Fees = addedMoney.ToString(),
                            Code = "200",
                            Message = "عمليه ناجحه",
                            CenterID = LoginedUser.AccountID,
                            TotalAmount = (decimal.Parse(Amount) + addedMoney).ToString()
                        };
                    }
                    else if (D.Partner == 15)
                    {
                        decimal addedMoney = 0;
                        if (decimal.Parse(Amount) >= 1M && decimal.Parse(Amount) <= 199M)
                            addedMoney = 7;
                        else if (decimal.Parse(Amount) >= 199.01M && decimal.Parse(Amount) <= 350M)
                            addedMoney = 9;
                        else if (decimal.Parse(Amount) >= 350.01M && decimal.Parse(Amount) <= 499M)
                            addedMoney = 12;
                        else if (decimal.Parse(Amount) >= 499.01M && decimal.Parse(Amount) <= 100000M)
                            addedMoney = 17;
                        Fees = new FeesModel()
                        {
                            Amount = Amount,
                            Fees = addedMoney.ToString(),
                            Code = "200",
                            Message = "عمليه ناجحه",
                            CenterID = LoginedUser.AccountID,
                            TotalAmount = (decimal.Parse(Amount) + addedMoney).ToString()
                        };
                    }
                    else
                    {
                        Fees = GetBillServicesFees(int.Parse(ServId), Amount);
                    }
                }
                else
                    Fees = GetBillServicesFees(int.Parse(ServId), Amount);
                //DB_Fee.GetFees(DenominationId, Convert.ToDecimal(Amount), int.Parse(LoginedUser.AccountID), out added_money);
                //DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                //Fees.Amount = Amount;
                //Fees.Fees = added_money.ToString();
                //Fees.TotalAmount = ((decimal.Parse(Amount)) + (added_money)).ToString();
                //Fees.CenterID = LoginedUser.AccountID;

                //}


                // else
                // {

                //     Fees.Code = "-1";
                //     Fees.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                // }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            Fees.Message = string.IsNullOrEmpty(Fees.Message) ? Fees.Message : Fees.Message;//DtMsg.Rows[0][1].ToString();
            Fees.Code = string.IsNullOrEmpty(Fees.Code) ? Fees.Code : Fees.Code;// DtMsg.Rows[0][0].ToString();
            //Fees.Message = DtMsg.Rows[0][1].ToString();
            //Fees.Code = DtMsg.Rows[0][0].ToString();
            return Fees;

        }

        private FeesModel GetBillServicesFees(int servId, string amount)
        {
            FeesModel feesModel = new FeesModel();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/GetServicesFees?servId={0}&amount={1}", servId, amount);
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
                    feesModel = new JavaScriptSerializer().Deserialize<FeesModel>(response);
                }
            }

            catch (System.Exception ex)
            {
            }

            return feesModel;
        }
        [HttpGet]
        [Tokenization]
        public FeesModel GetDonationServicesFees(string Amount, string Provider, string billerId = null, string serviceType = null)
        {
            FeesModel feesModel = new FeesModel();
            try
            {
                string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

                int serviceId = int.Parse(DB.ExecuteScalar(ConnectionString2, "SelectServIdByProviderName", Provider).ToString());
                if (serviceId == 240)
                {
                    if (billerId == "158656" || billerId == "158657" || billerId == "158658" || billerId == "158659" || billerId == "158660")
                    {
                        feesModel = new FeesModel()
                        {
                            Amount = Amount,
                            Code = "200",
                            Fees = "1.14",
                            Message = "عملية ناجحة",
                            TotalAmount = (decimal.Parse(Amount) + decimal.Parse("1.14")).ToString()
                        };
                    }
                }
                else if (serviceId == 145)
                {

                    feesModel = new FeesModel()
                    {
                        Amount = Amount,
                        Code = "200",
                        Fees = "1.14",
                        Message = "عملية ناجحة",
                        TotalAmount = (decimal.Parse(Amount) + decimal.Parse("1.14")).ToString()
                    };

                }
                else if (serviceId == 233)
                {
                    feesModel = new FeesModel()
                    {
                        Amount = Amount,
                        Code = "200",
                        Fees = "4.5",
                        Message = "عملية ناجحة",
                        TotalAmount = (decimal.Parse(Amount) + decimal.Parse("4.5")).ToString()
                    };
                }
                else if (!string.IsNullOrEmpty(serviceType) && !string.IsNullOrEmpty(billerId))
                {
                    string mobile = "0189875689";
                    string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") + "-" + mobile;

                    var fees = InsuranceInquiry_IN(int.Parse(billerId), "01287856895", efinancerequestId, serviceType, Amount);

                    feesModel = new FeesModel()
                    {
                        Amount = Amount,
                        Code = "200",
                        Fees = fees.AddedMoney,
                        Message = "عملية ناجحة",
                        TotalAmount = (decimal.Parse(Amount) + decimal.Parse(fees.AddedMoney)).ToString()
                    };
                }
                else
                {
                    feesModel = GetEfinanceFees(serviceId, double.Parse(Amount));
                }
            }

            catch (System.Exception ex)
            {
            }

            return feesModel;
        }
        public string GetServiceCharge(int servid, string amount)
        {
            string fees = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Damen/GetServiceCharge?servid={0}&amount={1}", servid, amount);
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
                    fees = new JavaScriptSerializer().Deserialize<string>(response);
                }
            }
            // Create the object to be sent in the POST body
            catch (Exception ex)
            {
                // Handle error (optional)
                throw new Exception("Request failed with status: " + ex.ToString());
            }
            return fees;
        }

        public static decimal GetServiceCharge(string externalId, int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
                topupRequest.external_id = externalId;
                topupRequest.quantity = 0;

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
                    string response = streamReader.ReadToEnd();

                    result = decimal.Parse(response);
                }
            }
            catch (System.Exception ex)
            {
                return 0;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }
        private decimal GetServiceFeesKhdamaty(decimal amount, int ServID)
        {

            string responseString = "";
            CalculatefeesRequest _CalculatefeesRequest = new CalculatefeesRequest();

            _CalculatefeesRequest.ServiceId = ServID;
            _CalculatefeesRequest.Amount = amount;

            string baseAddress = @"http://45.240.88.121:8900/api/Khadamaty/CalculateFees";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 180000;

            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(_CalculatefeesRequest).ToString();

                streamWriter.Write(json);
            }

            HttpStatusCode statusCode;
            var httpResponse = (HttpWebResponse)http.GetResponse();
            statusCode = httpResponse.StatusCode;

            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                responseString = streamReader.ReadToEnd();
                CalculateFeesResponseMessage _calculateFeesResponseMessage = new CalculateFeesResponseMessage();
                _calculateFeesResponseMessage = new JavaScriptSerializer().Deserialize<CalculateFeesResponseMessage>(responseString);
                //Logging Client Request

                return _calculateFeesResponseMessage.Fees;
            }

        }
        public FeesModel GetEfinanceFees(int serviceId, double amount)
        {
            FeesModel feesModel = new FeesModel();
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/GetServicesFees?servId={0}&amount={1}", serviceId, amount);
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
                feesModel = new JavaScriptSerializer().Deserialize<FeesModel>(response);
            }
            return feesModel;
        }
        public static decimal GetBeeServiceCharge(string externalId, int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
                topupRequest.external_id = externalId;
                topupRequest.quantity = 0;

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
                    string response = streamReader.ReadToEnd();

                    result = decimal.Parse(response);
                }
            }
            catch (System.Exception ex)
            {
                return 0;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }


        private FeesResponse EfinanaceFees_IN(int serviceId, int userId, string ePayBillRecID, string billingAcct, List<PayAmt> payAmt, int brn)
        {
            FeesResponse feesResponse = null;
            try
            {
                //Add ProviderServiceRequest
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAcct, null, serviceId, userId);
                string requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss") + "-" + billingAcct.Split('-')[0];
                decimal totalAmount = payAmt.Sum(x => decimal.Parse(x.Amt));

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8903/SequenceFees/{0}/{1}", requestId, ePayBillRecID);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(payAmt);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging(JsonConvert.SerializeObject(response) + ":" + "EfinanaceFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    Models.EfinanceFees.EFBPS fees = null;
                    var serializer = new XmlSerializer(typeof(MomknServices.Models.EfinanceFees.EFBPS));

                    using (TextReader reader = new StringReader(response))
                    {
                        fees = (Models.EfinanceFees.EFBPS)serializer.Deserialize(reader);
                    }

                    if (fees != null && fees.BankSvcRs.Status != null && fees.BankSvcRs.Status.StatusCode == 0)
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
        private universityEfinance InsuranceInquiry_IN(int ServiceID, string billingAccount, string requestId, string serviceType, string amount)
        {
            universityEfinance inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8903/Enquiry/{0}/{1}/{2}/{3}", ServiceID, serviceType, billingAccount, requestId);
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
                    Models.Efinance.EFBPS insurance = null;
                    var serializer = new XmlSerializer(typeof(Models.Efinance.EFBPS));

                    using (TextReader reader = new StringReader(response))
                    {
                        insurance = (Models.Efinance.EFBPS)serializer.Deserialize(reader);
                    }

                    L = new Logging(JsonConvert.SerializeObject(insurance), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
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
                            PayAmt payAmt = new PayAmt() { Amt = amount, CurCode = "818", Sequence = item.Sequence.ToString() };
                            payAmtList.Add(payAmt);

                            invoiceData = new paymentAmounts()
                            {
                                amount = amount,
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
    }
}
