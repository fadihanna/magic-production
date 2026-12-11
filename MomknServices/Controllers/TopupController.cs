using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;
using System.Data;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Linq;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;
using System.Text.RegularExpressions;
using System.Text;
using System.Collections.Generic;

namespace MomknServices.Controllers
{
    public class TopupController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        DataTable DtMsg;
        TopupValue echarge_log = new TopupValue();

        private string get_network_name(string message)
        {
            string msg = "";

            if (message == "1")
            {
                msg = "موبينيل";
            }

            if (message == "2")
            {
                msg = "فودافون";
            }

            if (message == "3")
            {
                msg = "إتصالات";
            }

            if (message == "4")
            {
                msg = "المصرية WE";
            }

            return msg;
        }

        public static decimal GetBeeCharge(string externalId, int serviceId, string amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 12000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = double.Parse(amount);        //inquiry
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
        public static TopupValue GetServiceCharge(int NetworkId, string amount)
        {
            string response = string.Empty;
            decimal charge = 0;
            TopupValue feesOutputDTO = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/GetFees?NetworkId={0}&Amount={1}", NetworkId, amount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();
                    feesOutputDTO = new JavaScriptSerializer().Deserialize<TopupValue>(response);
                }
            }
            catch (Exception ex) { }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return feesOutputDTO;
        }
        [HttpGet]
        [Tokenization]

        public TopupValue Topup(/*String UserName, string Password, string CenterID,*/ string value, string network_id, string mobile = "", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            Single amt = 0;
            decimal Fees = 0;
            Single OriginalAmount = 0;
            try
            {

                DataTable dt = DB_Denomination.GetDenominationsDetailsByServiceEntityIDMagic(GetData.GetNetworkName(int.Parse(network_id)), decimal.Parse(value));

                //for renew quote tagdid baqat by fadi Hanna
                if (network_id == "1" && value == "1" && !string.IsNullOrEmpty(mobile))
                {
                    echarge_log = GetRenewValue(mobile);
                    if (echarge_log != null && echarge_log.Code == "200")
                    {
                        echarge_log.Message = "لتجديد الباقة سيتم الشحن بمبلغ ";

                    }
                    else
                    {
                        echarge_log = new TopupValue()
                        {
                            Code = "-1",
                            Amount = string.Empty,
                            Message = "عفوا لا يمكن التجديد لهذا الرقم",
                            Value = string.Empty
                        };
                    }
                }
                else if (network_id == "1" && value == "2")//GO Pakeges frm Fawry
                {
                    echarge_log = GetRenewValue_Fawry(mobile);
                    if (echarge_log != null && echarge_log.Code == "200")
                    {
                        echarge_log.Message = echarge_log.Message + " " + "لتجديد الباقة سيتم الشحن بمبلغ ";
                    }
                    else
                    {
                        echarge_log = new TopupValue()
                        {
                            Code = "-1",
                            Amount = string.Empty,
                            Message = "عفوا لا يمكن التجديد لهذا الرقم",
                            Value = string.Empty
                        };
                    }
                }
                else if (network_id == "2" && value == "1")
                {
                    int serviceID = 305536;//vodafone flex topup renewal
                    //var topupValue = InquiryBee(1, mobile, serviceID, 1);
                    var topupValue = MasarySwitchInquiry(1, mobile, string.Empty, serviceID.ToString());
                    if (topupValue == null)
                    {
                        topupValue = GetRenewValue_FawryinquiryVodafonefelx(mobile);
                        if (topupValue.TotalAmount == 100)
                        {
                            echarge_log = new TopupValue()
                            {
                                Code = "200",
                                Amount = topupValue.TotalAmount.ToString(),
                                Message = "  المبلغ الكلي لتجديد الباقة " + Math.Round(topupValue.TotalAmount + (topupValue.TotalAmount * 0.4286m), 2).ToString() + "جنيه" + Environment.NewLine + "لتجديد الباقة سيتم الشحن بمبلغ ",
                                Value = (topupValue.TotalAmount * 0.4286m).ToString()
                            };
                        }
                        else
                        {
                            echarge_log = new TopupValue()
                            {
                                Code = "200",
                                Amount = topupValue.TotalAmount.ToString(),
                                Message = "  المبلغ الكلي لتجديد الباقة " + Math.Round(topupValue.TotalAmount + (topupValue.TotalAmount * 0.429m), 2).ToString() + "جنيه" + Environment.NewLine + "لتجديد الباقة سيتم الشحن بمبلغ ",
                                Value = (topupValue.TotalAmount * 0.429m).ToString()
                            };
                        }
                       
                    }
                    else
                    {
                        echarge_log = new TopupValue()
                        {
                            Code = "200",
                            Amount = topupValue.TotalAmount.ToString(),
                            Message = "  المبلغ الكلي لتجديد الباقة " + Math.Round(topupValue.TotalAmount + (topupValue.TotalAmount * 0.429m), 2).ToString() + "جنيه" + Environment.NewLine + "لتجديد الباقة سيتم الشحن بمبلغ ",
                            Value = (topupValue.TotalAmount * 0.429m).ToString()
                        };
                    }

                }

                else if (network_id == "3" && value == "1")
                {
                    int serviceID = 305265;//etisalat hekaya renewal
                    var topupValue = MasarySwitchInquiry(1, mobile, string.Empty, serviceID.ToString());

                    echarge_log = new TopupValue()
                    {
                        Code = "200",
                        Amount = topupValue.TotalAmount.ToString(),
                        Message = "  المبلغ الكلي لتجديد الباقة " + topupValue.TotalAmount.ToString() + "جنيه" + Environment.NewLine + "لتجديد الباقة سيتم الشحن بمبلغ ",
                        Value = topupValue.TotalAmount.ToString()
                    };
                }
                else
                {
                    int[] megaArray = { 118, 119, 120, 121, 122, 132, 133, 134, 181, 182, 183, 208, 209, 210, 215 , 271 };
                    int[] unitsArray = { 123, 124, 125, 126, 127, 135, 136, 137, 178, 179, 180, 211, 212, 213, 216 , 643 };
                    string serviceID = dt.Rows[0][2].ToString();
                    if (network_id == "1")
                    {
                        if (unitsArray.Contains(int.Parse(serviceID)) || megaArray.Contains(int.Parse(serviceID)))
                            Fees = 0;
                        else if (serviceID == "270" || serviceID == "271" || serviceID == "272")
                        {
                            Fees = 0.5M;
                        }
                        else
                            Fees = decimal.Parse(value) * .4286m;
                    }
                    else
                    {
                        string[] demaghTanya = { "452", "453", "454", "455", "456", "457" };
                        string[] megaX = { "469", "470", "471", "472", "473" };
                        string[] video = { "474", "475", "476", "477", "478" };
                        if (demaghTanya.Contains(serviceID))
                        {
                            int newServiceID = 0;
                            var oldDenominationID = dt.Rows[0][0].ToString();
                            if (network_id == "3" && !demaghTanya.Contains(serviceID) && oldDenominationID != "181")
                            {
                                newServiceID = 0;
                            }
                            else
                            {
                                newServiceID = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetNewBeeServiceIDFromDenominations", oldDenominationID).ToString());
                            }
                            Fees = GetBeeCharge("0", newServiceID, value);
                        }
                        else
                        {
                            string[] FAKKA = { "1661", "1662", "1663", "1664", "1665" };
                            string[] MEKSAT = { "1692", "1693", "1694", "1695", "1696", "1697", "1698", "1701", "1702", "1703", "1704", "1705", "1706", "1707","1708"
,"1709"
,"1710"
,"1711" };
                            var oldDenominationID = dt.Rows[0][0].ToString();
                            if (network_id == "4"  )
                            {
                                Fees = 0;
                            }
                           else if (serviceID == "6" || serviceID == "859" || serviceID == "542")
                            {
                                Fees = decimal.Parse(value) * .4286m;
                            }
                            else if (network_id == "3" && MEKSAT.Contains(oldDenominationID))
                            {
                                Fees = 0;
                            }
                            else if (network_id == "3" && int.Parse(oldDenominationID) >= 139)
                            {
                                var feeResponse = GetServiceCharge(int.Parse(network_id), value);
                                return feeResponse;
                            }
                            else if (network_id == "2" && FAKKA.Contains(oldDenominationID))
                            {
                                Fees = 0;
                            }
                            else
                            {
                                //
                                if ((serviceID == "508" || serviceID == "505" || serviceID == "506" || serviceID == "507") && network_id == "2")
                                {
                                    Fees = 0;
                                }
                                else
                                {
                                    var feeResponse = GetServiceCharge(int.Parse(network_id), value);
                                    Fees = decimal.Parse(feeResponse.Value);
                                }
                            }
                            //var feeResponse = GetServiceCharge(int.Parse(network_id), value);
                            //var oldDenominationID = dt.Rows[0][0].ToString();
                            //if (serviceID == "6")
                            //{
                            //    Fees = decimal.Parse(value) * .4286m;
                            //}
                            //else if (network_id == "3" && int.Parse(oldDenominationID) >= 139)
                            //{
                            //    return feeResponse;
                            //}
                            //else
                            //{
                            //    Fees = decimal.Parse(feeResponse.Value);
                            //}
                        }
                    }

                    //DB_Fee.GetFees(int.Parse(dt.Rows[0][0].ToString()), decimal.Parse(dt.Rows[0][1].ToString()), int.Parse(LoginedUser.AccountID), out Fees);
                    OriginalAmount = Single.Parse(dt.Rows[0][1].ToString());
                    amt = Single.Parse(dt.Rows[0][1].ToString()) + Single.Parse(Fees.ToString());
                    amt = Single.Parse(Math.Round(amt, 3).ToString());
                    if (serviceID == "643")
                    {
                        amt = float.Parse(value);
                    }
                    echarge_log.Amount = amt.ToString("0.000");
                    echarge_log.Value = Fees.ToString("0.000");
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                echarge_log.Amount = "0";

            }

            echarge_log.Message = !string.IsNullOrEmpty(echarge_log.Message) ? echarge_log.Message : DtMsg.Rows[0][1].ToString();
            echarge_log.Code = !string.IsNullOrEmpty(echarge_log.Code) ? echarge_log.Code : DtMsg.Rows[0][0].ToString();
            return echarge_log;
        }
        public TopupValue GetRenewValue(string mobile)
        {
            string response = string.Empty;
            decimal charge = 0;
            TopupValue topupValue = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Orange/ExternalSystemEnquiry?mobile={0}", mobile);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();
                    topupValue = new JavaScriptSerializer().Deserialize<TopupValue>(response);
                }
            }
            catch (Exception ex) { }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return topupValue;
        }
        private TopupValue GetRenewValue_Fawry(string mobile_no)
        {
            string extraBillingAcct = "";
            TopupValue inquiryRes = new TopupValue();
            try
            {
                Guid newGuid = Guid.NewGuid();
                string guidString = newGuid.ToString();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = guidString,
                    billingAcct = mobile_no,
                    billertypeCode = "12271",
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

                            inquiryRes = new TopupValue()
                            {
                                Code = "200",
                                Message = customerName.Replace(";", Environment.NewLine).Replace("Days", "يوم"),
                                Amount = originalAmount,
                                Value = Convert.ToString(decimal.Parse(fees) + decimal.Parse(originalAmount))
                            };
                        }
                        else
                        {
                            inquiryRes = new TopupValue()
                            {
                                Code = "-1",
                                Message = "عمليه فاشلة"

                            };

                        }


                    }
                }
            }

            catch (System.Exception ex)
            {
            }

            return inquiryRes;
        }
        private InquiryResponse MasarySwitchInquiry(int request_id, string Tele_number, string parameterInput2, string serviceId)
        {
            string responseString = "", baseAddress = "";
            InquiryResponse inquiryResponse = null;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = int.Parse(serviceId);// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = Tele_number.ToString();
                topupRequest.parameterInput2 = parameterInput2;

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
                    responseString = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\masary.txt";
                    sb.Append(Environment.NewLine + " Request Inquire >> " + new JavaScriptSerializer().Serialize(topupRequest));
                    sb.Append(Environment.NewLine + " Response Inquire >> " + responseString);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    var response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                    string amount = "";
                    string infoText = response.InfoText;
                    string pattern = @"القيمة المستحقة للفاتورة (\d+(\.\d+)?)";
                    Match match = Regex.Match(infoText, pattern);
                    amount = match.Groups[1].Value;
                    var amountValue = decimal.Parse(amount);

                    inquiryResponse = new InquiryResponse()
                    {
                        Code = 200,
                        Message = "عمليه ناجحه",
                        TotalAmount = amountValue,
                        fees = response.chargeAmount,
                        StringBrn = response.inquiry_transaction_id,
                        Description = response.InfoText
                    };

                    return inquiryResponse;
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return inquiryResponse;
        }

        private TopUpResponse InquiryBee(int request_id, string Tele_number, int denominationId, int number)
        {
            TopUpModel model = new TopUpModel();
            string responseString = "", baseAddress = "";
            TopUpResponse response = null;
            decimal added_money;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = denominationId;// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = Tele_number.ToString();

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
                    responseString = streamReader.ReadToEnd();
                    Logging L = new Logging();
                    L = new Logging(responseString, number, 5);
                    L.Exeucte();
                    response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                    return response;
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return response;
        }
        private InquiryResponse GetRenewValue_FawryinquiryVodafonefelx(string mobile_no)
        {
            string extraBillingAcct = "";
            InquiryResponse inquiryRes = new InquiryResponse();
            try
            {
                Guid newGuid = Guid.NewGuid();
                string guidString = newGuid.ToString();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = guidString,
                    billingAcct = mobile_no,
                    billertypeCode = "10200",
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

                    if (statusCode.ToString() == "OK")
                    {
                        MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                        fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);

                        if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                        {
                            var billRec = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault();

                            var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                            string originalAmount = "0";
                            if (billRec?.BillInfo?.BillSummAmt != null && billRec.BillInfo.BillSummAmt.Count > 0)
                            {
                                originalAmount = billRec.BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                            }
                            var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                            var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();
                            if (originalAmount == "214.29")
                            {
                                originalAmount = "150";
                            }
                            else if (originalAmount == "57.14")
                            {
                                originalAmount = "40";
                            }
                            else if (originalAmount == "371.43")
                            {
                                originalAmount = "260";

                            }
                            else if (originalAmount == "185.71")
                            {
                                originalAmount = "130";
                            }
                            else if (originalAmount == "128.57")
                            {
                                originalAmount = "90";
                            }
                            else if (originalAmount == "100")
                            {
                                originalAmount = "70";
                            }
                            else if (originalAmount == "85.71")
                            {
                                originalAmount = "60";
                            }

                            else if (originalAmount == "428.57")
                            {
                                originalAmount = "300";

                            }
                            else if (originalAmount == "64.29")
                            {
                                originalAmount = "45";

                            }
                            else if (originalAmount == "142.86")
                            {
                                originalAmount = "100";

                            }
                            originalAmount = RevertOriginalAmount(originalAmount);
                            inquiryRes = new InquiryResponse()
                            {
                                Code = 200,
                                Message = "عم" +
                                "ليه ناجحه" + mobile_no,
                                TotalAmount = decimal.Parse(originalAmount),

                            };
                        }
                        else
                        {
                            inquiryRes = new InquiryResponse()
                            {
                                Code = -1,
                                Message = "عمليه فاشلة"
                            };
                        }
                    }
                }
            }

            catch (System.Exception ex)
            {
            }

            return inquiryRes;
        }
        private InquiryResponse Inquiry_Momkn(int ServiceID, string mobile_no)
        {
            InquiryRequest inquiryRequest = new InquiryRequest()
            {
                BillingAccount = mobile_no,
                Data = new List<data>(),
                ServiceListVersion = "1",
                Version = "1"
            };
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
                    string json_new = new JavaScriptSerializer().Serialize(inquiryRequest);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    //L = new Logging("VodafoneFlex Inquiry Response >> " + " " + ServiceID.ToString() + " " + response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    //L.Exeucte();
                    inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(response);
                    foreach (var item in inquiryResponse.Data)
                    {
                        item.name = item.value;
                    }
                    var invoices = inquiryResponse.Invoices;
                    var selectedInvoice = invoices.Where(x => x.Data.Any(p => p.key == "Bundle")).FirstOrDefault();
                    var data = selectedInvoice.Data;
                    var amount = selectedInvoice.Amount;
                    var dataObjInq = new data()
                    {
                        key = "Sequence",
                        value = selectedInvoice.Sequence.ToString()
                    };
                    inquiryResponse.TotalAmount = decimal.Parse(amount.ToString());
                    inquiryResponse.Code = 200;
                    inquiryResponse.Message = "عمليه ناجحه" + mobile_no;
                }
            }

            catch (System.Exception ex)
            {
            }
           
            return inquiryResponse;
        }
        public string RevertOriginalAmount(string originalAmount)
        {
            decimal amount;
            if (decimal.TryParse(originalAmount, out amount))
            {
                decimal original = amount / 1.4286m;
                return original.ToString("F2");
            }
            return originalAmount;
        }
    }
}
