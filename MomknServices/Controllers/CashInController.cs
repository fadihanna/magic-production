using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using System.IO;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO;
using MomknServices.Models.FawryDTO.Calcel;
using System.Net.Security;
using System.Linq;
using System.Reflection;
using System.Globalization;
using Newtonsoft.Json;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;
using FawryInquiryResponse = MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root;
using MomknServices.IntegerationLayer;
using MomknServices.Constants;

namespace MomknServices.Controllers
{
    public class CashInController : ApiController
    {
        string billerTypeCode = "8965";
        Logging L = new Logging();
        CultureInfo CI = new CultureInfo("ar-EG");
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        Denomination D;
        DenominationServiceProvider DS;
        int DenominationId = 0, UserId = 0, ProviderServiceRequestID = 0;
        string Request;
        DataTable DtMsg;
        int ServId = 196;

        CashInRes Response = new CashInRes();
        Service S = new Service();
        IAccountsApi api;
        public CashInController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        private int Return_Request_Id(int UserId, string CenterId, string BillReference, string BillerId, int transactions_types_id, int? RequestIdInquiry, string Request)
        {
            int Req_Id = 0;

            Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCashIn_log", UserId, CenterId, DateTime.Now, BillReference, BillerId, transactions_types_id, ServId, RequestIdInquiry, Request));


            return Req_Id;
        }


        [HttpPost]
        [Tokenization]
        public CashInRes Inquiry([FromBody] CashInInqReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string BillReference = model.BillReference;
            string BillerId = model.BillerId;
            string msg = "";
            S.ID = ServId.ToString();
            S.Name = "CashIn";
            Response.Serv = S;

            int RequestID = 0;
            string Amount = "";



            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerId);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    if (DenominationId != 0)
                    {
                        Request = new JavaScriptSerializer().Serialize(model);
                        RequestID = Return_Request_Id(UserId, CenterID, BillReference, BillerId, 19, null, Request);
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillReference, null, ServId, int.Parse(LoginedUser.UserId));

                        InquiryResponse inquiryResponse = FawryInquiry(model, LoginedUser, RequestID.ToString());
                        string json = new JavaScriptSerializer().Serialize(inquiryResponse);

                        if (inquiryResponse.Code == 200)
                        {

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                            Amount = inquiryResponse.TotalAmount.ToString();
                            Response.AccountName = inquiryResponse.Description;
                            Response.AllowPartial = "true";
                            Response.Total_Amount = Amount;
                            Response.AllowOpen = "true";
                            Response.Ref_Info = inquiryResponse.pmtrefInfo;
                            Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                            //DB_Fee.GetFees(DenominationId, decimal.Parse(Response.Total_Amount), int.Parse(CenterID), out Fees);
                            var customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.Talabat, inquiryResponse.TotalAmount);

                            Response.AddedMoney = customFees.ToString();
                            Response.TotalWithAddedMoney = (inquiryResponse.TotalAmount + customFees).ToString();
                            Response.Code = "200";
                            Response.ServId = ServId.ToString();
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                }
            }
            catch (WebException e)
            {


                if (e.Message != "The operation has timed out" && e.Message != "The underlying connection was closed: An unexpected error occurred on a send.")
                {

                    using (WebResponse response = e.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                        using (var streamReader = new StreamReader(response.GetResponseStream()))
                            msg = streamReader.ReadToEnd();

                        if (Validates.CheckJSON(msg))
                        {
                            JObject o = JObject.Parse(msg);
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                        }
                    }

                }


            }
            Response.RequestId = RequestID.ToString();
            Response.Message = DtMsg.Rows[0][1].ToString();
            Response.Code = DtMsg.Rows[0][0].ToString();
            if (Response.Code == "200")
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set Code='" + Response.Code + "',Message='" + Response.Message + "',Amount='" + Amount + "' where Id='" + RequestID + "'");
            else
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set Code='" + Response.Code + "',Message='" + Response.Message + "' where Id='" + RequestID + "'");
            return Response;

        }


        [HttpPost]
        [Tokenization]
        public CashInRes Payment([FromBody] CashInPayReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            int InqRequestID = int.Parse(model.RequestId);
            string Amount = model.Amount;
            var customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.Talabat, decimal.Parse(model.Amount));

            decimal added_money = customFees;
            //Change
            int ServiceID = 242; // change george/////////////////////////////////////////////////////

            Guid newGuid = Guid.NewGuid();
            string PaymentrequestID = newGuid.ToString();
            int NewRequestId = 0, RequestStatus = 1, RequestID = 0;
            string TransactionId = "", msg = "", count_trans = "0", BillReference = "", BillerId = "0", ProviderResponse = "", BillRefNumber = "";

            D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerId);
            //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Amount)).ToString();
            //DB_Fee.GetFees(D.ID, decimal.Parse(Amount), int.Parse(CenterID), out added_money);
            decimal total_inv = 0, cBalance = 0;
            DataModelRes data = new DataModelRes();
            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                    count_trans = (DB.ExecuteScalar(ConnectionString2, "CashInTransaction", InqRequestID, 1).ToString());
                    if (count_trans == "0")
                    {
                        myDataSet = DB.ExecuteDataset(ConnectionString2, "get_CashIn_log", InqRequestID, CenterID);
                        BillReference = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillReference"]);

                        BillerId = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillerId"]);
                        ProviderResponse = Convert.ToString(myDataSet.Tables[0].Rows[0]["ProviderResponse"]);


                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                        DenominationId = D.ID;
                        if (DenominationId != 0)
                        {
                            FawryInquiryResponse inquiryResponse = null;
                            try
                            {
                                string originalAmount = "0";
                                if (!string.IsNullOrEmpty(ProviderResponse))
                                {
                                    inquiryResponse = new JavaScriptSerializer().Deserialize<FawryInquiryResponse>(ProviderResponse);
                                    BillRefNumber = inquiryResponse.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();
                                    var customerName = inquiryResponse.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                                    Response.AccountName = customerName;
                                    originalAmount = inquiryResponse.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();

                                }

                                Request = new JavaScriptSerializer().Serialize(model);
                                RequestID = Return_Request_Id(UserId, CenterID, BillReference, BillerId, 1, InqRequestID, Request);

                                if (float.Parse(Amount) < 1)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);

                                }
                                //else if (float.Parse(Amount) != float.Parse(originalAmount))
                                //{
                                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.AmountNotMatched, 0, model.Language);
                                //}

                                else
                                {
                                    cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                                    total_inv = decimal.Parse(Amount) + added_money;
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount), BillReference, LoginedUser.ChannelIdentifier);

                                        string paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + DateTime.Now.ToString("MMddyyyy");

                                        SIPayRes sIPayRes = FawryPayment(inquiryResponse, PaymentrequestID, added_money.ToString(), Amount, LoginedUser.ChannelIdentifier, paymentId);

                                        if (sIPayRes.Code == "200")
                                        {

                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            Response.AddedMoney = added_money.ToString();
                                            Response.TotalWithAddedMoney = total_inv.ToString();
                                            Response.AddedTime = DateTime.Now.ToString();
                                            Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                            Response.Total_Amount = Amount;

                                            Response.Ref_Info = sIPayRes.BillingAccount;
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            Response.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashIn_send_V1Magic", RequestID, Amount, UserId, Response.Ref_Info, BillerId, Response.AccountName, added_money, sIPayRes.TransactionId)).ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), total_inv
                                                , Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();

                                            //confirm api

                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                            commission.Exeucte();
                                            //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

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

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                    }

                }
            }
            catch (WebException e)
            {

                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                //refund api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                if (e.Message != "The operation has timed out" && e.Message != "The underlying connection was closed: An unexpected error occurred on a send.")
                {

                    using (WebResponse response = e.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                        using (var streamReader = new StreamReader(response.GetResponseStream()))
                            msg = streamReader.ReadToEnd();

                        if (Validates.CheckJSON(msg))
                        {
                            JObject o = JObject.Parse(msg);
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                            // DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                        }
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }

                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

            }

            cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
            S.ID = ServId.ToString();
            S.Name = "CashIn";
            Response.Serv = S;
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            Response.Message = DtMsg.Rows[0][1].ToString();
            Response.Code = DtMsg.Rows[0][0].ToString();
            if (Response.Code == "200")
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set Code='" + Response.Code + "',Message='" + Response.Message + "',Amount='" + Amount + "',InvId='" + Response.Invoice_num + "' where Id='" + RequestID + "'");
            else
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set Code='" + Response.Code + "',Message='" + Response.Message + "' where Id='" + RequestID + "'");
            Response.TransactionId = TransactionId;
            return Response;

        }

        [HttpPost]
        [Tokenization]
        public CashInRes RrnInquiry([FromBody] CashInPayReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PayRequestID = (model.RequestId);

            string BillerId = "", msg = "";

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


                    myDataSet = DB.ExecuteDataset(ConnectionString2, "get_CashIn_log", PayRequestID, CenterID);
                    BillerId = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillerId"]);

                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerId);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));

                    if (DenominationId != 0)
                    {

                        CashInIntegration C = new CashInIntegration();
                        C.Rrn = PayRequestID;
                        msg = C.RrnInquiry();

                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (Validates.CheckJSON(msg))
                            {
                                JObject o = JObject.Parse(msg);
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                                //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            }

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                        }

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    }

                    //}



                    //else
                    //{
                    //    Response.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    Response.Code = "-203";

                    //}
                }
            }
            catch (WebException e)
            {


                if (e.Message != "The operation has timed out" && e.Message != "The underlying connection was closed: An unexpected error occurred on a send.")
                {

                    using (WebResponse response = e.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                        using (var streamReader = new StreamReader(response.GetResponseStream()))
                            msg = streamReader.ReadToEnd();

                        if (Validates.CheckJSON(msg))
                        {
                            JObject o = JObject.Parse(msg);
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                            //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                        }
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }

                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

            }

            S.ID = ServId.ToString();
            S.Name = "CashOn";
            Response.Serv = S;
            Response.Message = DtMsg.Rows[0][1].ToString();
            Response.Code = DtMsg.Rows[0][0].ToString();
            return Response;


        }

        private InquiryResponse FawryInquiry(CashInInqReq model, UserData LoginedUser, string logRequestID)
        {
            string response = "";
            var inquiryResponse = new InquiryResponse();

            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();
            string extraBillingAcct = "";
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            string result = "";
            try
            {
                string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");

                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";

                httpRequest.Method = "POST";
                httpRequest.Timeout = 120000;
                HttpStatusCode statusCode;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {

                    requestId = requestID,
                    billingAcct = model.BillReference,
                    billertypeCode = billerTypeCode,
                    extraBillingAcct = extraBillingAcct
                    //  pmtType = "POST"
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

                        if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                        {
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set ProviderResponse='" + response + "'where Id='" + logRequestID + "'");
                            var customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.ToString();
                            var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                            var originalAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                            var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                            var extraBillingAcctKey = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey[0]?.Value?.ToString() ?? "";
                            var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();

                            var datalist = new List<data>();
                            var data = new data() { key = "CustomerName", name = "التفاصيل", value = customerName };
                            datalist.Add(data);

                            var invoiceDataList = new List<data>();
                            var invoiceData = new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = originalAmount.ToString() };
                            invoiceDataList.Add(invoiceData);

                            var invoiceList = new List<Invoices>();
                            var invoice = new Invoices()
                            {
                                Amount = decimal.Parse(originalAmount.ToString()),
                                Data = invoiceDataList,
                                openAmount = decimal.Parse(originalAmount.ToString()),
                            };
                            invoiceList.Add(invoice);
                            inquiryResponse = new InquiryResponse()
                            {
                                Code = 200,
                                Message = "عمليه ناجحه",
                                TotalAmount = decimal.Parse(originalAmount),
                                Brn = ProviderServiceRequestID,
                                Data = datalist,
                                Invoices = invoiceList,
                                Description = customerName,
                                BillingAccount = model.BillReference,
                                fees = decimal.Parse(fees),
                                asyncReqyestId = asyncRequestId,
                                extraBillingAcctKey = extraBillingAcct,
                                pmtrefInfo = billref,
                                billerTypeCode = billerTypeCode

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
        private SIPayRes FawryPayment(FawryInquiryResponse fawryInquiryResponse, string requestId, string fees, string totalAmount, string serial /*, string mobile*/, string paymentId)
        {
            SIPayRes payResponse = null;
            string billingAcct = string.Empty;
            string extraBillInfo = string.Empty;
            try
            {

                billingAcct = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillingAcct.ToString();
                extraBillInfo = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo;
                var asyncRequestId = fawryInquiryResponse.Response.PresSvcRs.AsyncRqUID.ToString();
                var originalAmount = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                var extraBillingAcctKey = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey[0]?.Value?.ToString() ?? "";
                var pmtRefInfo = fawryInquiryResponse.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();

                // mobile = fawryInquiryResponse.MobileNumber.ToString();

                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
                var PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPPayment");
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
                    billTypeCode = billerTypeCode,
                    posSerial = serial,
                    amount = totalAmount.ToString(),
                    //notifyMobile = mobile,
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
                    string response = streamReader.ReadToEnd();

                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {


                        payResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = billingAcct,
                            Code = "200",
                            Description = extraBillInfo,
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(),
                            ProviderTransactionID = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString(),
                            TotalWithAddedMoney = (totalAmount).ToString(),
                            Total_Amount = (totalAmount).ToString(),
                            TransactionId =fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString()
                        };
                    }
                    else
                    {
                        payResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = "عمليه فاشلة"

                        };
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
                    Description = extraBillInfo,
                    Message = "عمليه ناجحه",
                    ProviderPaymentID = paymentId,
                    ProviderTransactionID = paymentId,
                    TotalWithAddedMoney = (totalAmount).ToString(),
                    Total_Amount = (totalAmount).ToString(),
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
