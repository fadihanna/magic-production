using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using MomknServices.Models.ValUInquiryDTO;
using MomknServices.Models.ValUPaymentDTO;
using System.Text;

namespace MomknServices.Controllers
{
    public class ValUController : ApiController
    {
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int ServId = 176, UserId = 0, DenominationId = 0;
        string[] PSC = new string[4];
        ValUInquiryModel ValUIniquiry = new ValUInquiryModel();
        ValUPayModel ValUPay = new ValUPayModel();
        IAccountsApi api;
        public ValUController()
        {

            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private int Return_Request_Id(int UserId, int ServId, string AccountNum, int TransationType, Single Amount = 0)
        {
            int Req_Id = 0;
            if (Amount == 0)
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddValULog", AccountNum, UserId, ServId, TransationType, 0));
            }
            else
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddValULog", AccountNum, UserId, ServId, TransationType, Amount));
            }

            return Req_Id;
        }

        private string Check_Variable(string MobileNumber, string SSN, string PassportNumber, string CustomerId)
        {
            string M, S, P, C;

            if (!string.IsNullOrEmpty(MobileNumber))
            {
                M = "M#:" + " " + MobileNumber;
            }
            else
            {
                M = " ";
            }
            if (!string.IsNullOrEmpty(SSN))
            {
                S = "SSN:" + " " + SSN;
            }
            else
            {
                S = " ";
            }
            if (!string.IsNullOrEmpty(PassportNumber))
            {
                P = "P#:" + " " + PassportNumber;
            }
            else
            {
                P = " ";
            }
            if (!string.IsNullOrEmpty(CustomerId))
            {
                C = "C#:" + " " + CustomerId;
            }
            else
            {
                C = " ";
            }
            return M + "-" + S + "-" + P + "-" + C;
        }

        private string send_invoice_direct(string Reqest_Id, string MobileNumber, string SSN, string PassportNumber, string CustomerId)
        {
            string action_result = "";
            //Integeration.Instance.DenominationID = DenominationId;
            Integeration.Instance.GetPSC(PSC, DenominationId);
            //PSC[0] = "http://164.160.104.66:7001/ValU/rest/service/";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "inquiry");
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.Timeout = int.Parse(PSC[1]);

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {

                string json = new JavaScriptSerializer().Serialize(new
                {
                    transactionId = Reqest_Id,
                    mobileNumber = MobileNumber,
                    passportNnumber = PassportNumber,
                    customerCode = CustomerId,
                    nationalId = SSN
                });

                streamWriter.Write(json);
            }


            HttpStatusCode statusCode;


            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            statusCode = httpResponse.StatusCode;
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                var result = streamReader.ReadToEnd();

                if (statusCode.ToString() == "OK")
                {

                    action_result = result;
                }
                else
                {
                    action_result = "";
                }
            }









            return action_result;

        }

        private string send_Payment_direct(string Reqest_Id, string MobileNumber, string SSN, string PassportNumber, string CustomerId, decimal Amount)
        {
            string action_result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/ValU/rest/service/";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "payment");
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {

                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        transactionId = Reqest_Id,
                        mobileNumber = MobileNumber,
                        passportNnumber = PassportNumber,
                        customerCode = CustomerId,
                        nationalId = SSN,
                        amount = Amount
                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();

                    if (statusCode.ToString() == "OK")
                    {

                        action_result = result;
                    }
                    else
                    {
                        action_result = result + statusCode.ToString(); ;
                    }
                }
            }
            catch (Exception ex)
            {
                action_result = ex.Message;
            }









            return action_result;

        }


        [HttpGet]
        [Tokenization]
        public ValUInquiryModel ValU(/*string UserName, string Password, string CenterID,*/ string MobileNumber = "", string SSN = "", string PassportNumber = "", string CustomerId = "", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            decimal added_money = 0;

            int RequestID = 0;


            string P = "";
            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                }
                else
                {

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                    //DB_Fee.GetFees(DenominationId, 1, int.Parse(LoginedUser.AccountID), out added_money);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        string Acc_Num = Check_Variable(MobileNumber, SSN, PassportNumber, CustomerId);
                        RequestID = Return_Request_Id(UserId, ServId, Acc_Num, 19);


                        string msg = "";
                        ValUIniquiry = ValUInquiryDirect(MobileNumber, SSN, PassportNumber, CustomerId); //send_invoice_direct(RequestID.ToString(), MobileNumber, SSN, PassportNumber, CustomerId);

                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update ValU_Log set ProviderResponse='" + new JavaScriptSerializer().Serialize(ValUIniquiry) + "'where Id='" + RequestID + "'");

                        if (ValUIniquiry.Code == "200")
                        {


                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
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

                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                }


            }
            ValUIniquiry.Code = !string.IsNullOrEmpty(ValUIniquiry.Code) ? ValUIniquiry.Code : DtMsg.Rows[0][0].ToString();
            ValUIniquiry.Message = !string.IsNullOrEmpty(ValUIniquiry.Message) ? ValUIniquiry.Message : DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update ValU_Log set Code='" + ValUIniquiry.Code + "',Message='" + ValUIniquiry.Message + "',Purchaces='" + P + "',Value='" + Convert.ToSingle(ValUIniquiry.TotalPayableAmount) + "' where Id='" + RequestID + "'");

            return ValUIniquiry;

        }


        [HttpGet]
        [Tokenization]
        public ValUPayModel ValU(/*string UserName, string Password, string CenterID,*/ string Amount, string MobileNumber = "", string SSN = "", string PassportNumber = "", string CustomerId = "", string HostTransactionId = "0", string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;
            int RequestID = 0;
            string msg = "";
            int NewRequestId = 0;
            string TransactionId = "";
            int RequestStatus = 1;
            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                }
                else
                {
                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    // DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                    DB_Fee.GetFees(DenominationId, decimal.Parse(Amount), int.Parse(LoginedUser.AccountID), out added_money);

                    if (DenominationId != 0)
                    {
                        try
                        {
                            string Acc_Num = Check_Variable(MobileNumber, SSN, PassportNumber, CustomerId);
                            RequestID = Return_Request_Id(UserId, ServId, Acc_Num, 1, Single.Parse(Amount));

                            if (float.Parse(Amount) < 1)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            }
                            else
                            {
                                decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());
                                decimal total_inv;
                                total_inv = decimal.Parse(Amount) + added_money;
                                if (total_inv <= cBalance)
                                {

                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, Convert.ToSingle(Amount), MobileNumber + SSN + PassportNumber + CustomerId, LoginedUser.ChannelIdentifier);

                                    ValUPay = ValUPaymentDirect(Amount, MobileNumber, NewRequestId.ToString());

                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update ValU_Log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

                                    if (ValUPay.Code == "200")
                                    {
                                        ValUPay.AddedMoney = added_money.ToString();
                                        ValUPay.TotalAmount = total_inv.ToString();
                                        ValUPay.AddedTime = DateTime.Now.ToString();
                                        ValUPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                        ValUPay.CenterID = LoginedUser.AccountID;
                                        ValUPay.UserId = UserId.ToString();
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        added_money = 20;
                                        ValUPay.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ValU_send_V1Magic", RequestID, Single.Parse(Amount), UserId, MobileNumber, PassportNumber, SSN, CustomerId, added_money, ValUPay.TransactionId)).ToString();
                                        RequestStatus = 2;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(ValUPay.InvoiceNum), "", false, NewRequestId).ToString();
                                        //confirm api
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(Amount.ToString()));
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        if (msg.Contains("timed out"))
                                        {
                                            ValUPay.AddedMoney = added_money.ToString();
                                            ValUPay.TotalAmount = total_inv.ToString();
                                            ValUPay.AddedTime = DateTime.Now.ToString();
                                            ValUPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                            ValUPay.CenterID = LoginedUser.AccountID;
                                            ValUPay.UserId = UserId.ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                            ValUPay.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ValU_send_V1", RequestID, Single.Parse(Amount), UserId, MobileNumber, PassportNumber, SSN, CustomerId, added_money)).ToString();
                                            RequestStatus = 2;

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                             added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(ValUPay.InvoiceNum), "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //confirm api

                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(Amount.ToString()));
                                            commission.Exeucte();

                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //refund api
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));


                                        }
                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                }
                            }
                        }
                        catch (SqlException sqlex)
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);

                            }
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                    }
                }
            }
            catch (WebException ex)
            {
                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));


                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, Language);

                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                }


            }
            ValUPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            ValUPay.Message = DtMsg.Rows[0][1].ToString();
            ValUPay.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update ValU_Log set Code='" + ValUPay.Code + "',ProviderResponse='" + msg + "',Message='" + ValUPay.Message + "',Value='" + Convert.ToSingle(Amount) + "' where Id='" + RequestID + "'");
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            ValUPay.TransactionId = TransactionId;
            return ValUPay;

        }


        private ValUInquiryModel ValUInquiry(string MobileNumber = "", string SSN = "", string PassportNumber = "", string CustomerId = "")
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/ValUInquiry?mobileNumber={0}&sSN={1}&passportNumber={2}&customerId={3}", MobileNumber, SSN, PassportNumber, CustomerId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();///"{\n \"Account_number\":\"1211120060100348\",\n \"AccountName\":\"NotAvailable\",\n \"collageName\":\"كلية التربية أسوان\",\n \"educationYear\":\"الفرقة الثالثة\",\n \"Bill_Number\":\"142096-33\",\n \"Bills_Count\":\"1\",\n \"EPay_Bill_Record_ID\":\"43f4fba8-60fe4475-84d8-fba9fff94951\",\n \"Bill_Number_val\":\"142096-33\",\n \"Default_Amount\":\"91.75\",\n \"EFinance_Fees\":\"123.45\",\n \"Request_id_inquiry\":\"225334635\",\n \"Ref_Info\":\"\",\n \"Code\":\"200\",\n \"Message\":\"Success\",\n \"Amount\":\"91.75\",\n \"AddedMoney\":\"123.45\",\n \"Total_Amount\":\"215.20\",\n \"Request_id_payment\": null,\n \"Invoice_num\": null,\n \"UserId\":\"190\",\n \"CenterID\":\"100\",\n \"totalWithAddedMoney\":\"215.20\",\n \"AddedTime\":\"8/19/2017 6:03:06\",\n \"BalanceNow\":\"2418.13\",\n \"billingAccount\":\"12111200601003\",\n \"Invoices\": [\n    {\n     \"amount\":\"91.75\",\n     \"currentCode\":\"818\",\n     \"minAmount\":\"91.75\",\n     \"paymentMode\":\"RANGE\",\n     \"sequence\":\"1\",\n     \"shortDescAR\":\" دراسية مصروفات\",\n     \"shortDescEN\":\"College fees\"\n    }\n  ]\n}\n";// 
                    ValUIniquiry = new JavaScriptSerializer().Deserialize<ValUInquiryModel>(response);
                }
            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return ValUIniquiry;
        }

        private ValUPayModel ValUPayment(string Amount, string MobileNumber = "", string SSN = "", string PassportNumber = "", string CustomerId = "")
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/ValUPayment?amount={0}&mobileNumber={1}&sSN={2}&passportNumber={3}&customerId={4}", Amount, MobileNumber, SSN, PassportNumber, CustomerId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    string response = streamReader.ReadToEnd();///"{\n \"Account_number\":\"1211120060100348\",\n \"AccountName\":\"NotAvailable\",\n \"collageName\":\"كلية التربية أسوان\",\n \"educationYear\":\"الفرقة الثالثة\",\n \"Bill_Number\":\"142096-33\",\n \"Bills_Count\":\"1\",\n \"EPay_Bill_Record_ID\":\"43f4fba8-60fe4475-84d8-fba9fff94951\",\n \"Bill_Number_val\":\"142096-33\",\n \"Default_Amount\":\"91.75\",\n \"EFinance_Fees\":\"123.45\",\n \"Request_id_inquiry\":\"225334635\",\n \"Ref_Info\":\"\",\n \"Code\":\"200\",\n \"Message\":\"Success\",\n \"Amount\":\"91.75\",\n \"AddedMoney\":\"123.45\",\n \"Total_Amount\":\"215.20\",\n \"Request_id_payment\": null,\n \"Invoice_num\": null,\n \"UserId\":\"190\",\n \"CenterID\":\"100\",\n \"totalWithAddedMoney\":\"215.20\",\n \"AddedTime\":\"8/19/2017 6:03:06\",\n \"BalanceNow\":\"2418.13\",\n \"billingAccount\":\"12111200601003\",\n \"Invoices\": [\n    {\n     \"amount\":\"91.75\",\n     \"currentCode\":\"818\",\n     \"minAmount\":\"91.75\",\n     \"paymentMode\":\"RANGE\",\n     \"sequence\":\"1\",\n     \"shortDescAR\":\" دراسية مصروفات\",\n     \"shortDescEN\":\"College fees\"\n    }\n  ]\n}\n";// 
                    ValUPay = new JavaScriptSerializer().Deserialize<ValUPayModel>(response);
                    Logging L = new Logging();
                    L = new Logging(response, 2091995, 6);
                    L.Exeucte();
                }
            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return ValUPay;
        }
        private ValUInquiryModel ValUInquiryDirect(string MobileNumber, string SSN = "", string PassportNumber = "", string CustomerId = "")
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/ValU/Inquiry?MobileNumber={0}", MobileNumber);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();///"{\n \"Account_number\":\"1211120060100348\",\n \"AccountName\":\"NotAvailable\",\n \"collageName\":\"كلية التربية أسوان\",\n \"educationYear\":\"الفرقة الثالثة\",\n \"Bill_Number\":\"142096-33\",\n \"Bills_Count\":\"1\",\n \"EPay_Bill_Record_ID\":\"43f4fba8-60fe4475-84d8-fba9fff94951\",\n \"Bill_Number_val\":\"142096-33\",\n \"Default_Amount\":\"91.75\",\n \"EFinance_Fees\":\"123.45\",\n \"Request_id_inquiry\":\"225334635\",\n \"Ref_Info\":\"\",\n \"Code\":\"200\",\n \"Message\":\"Success\",\n \"Amount\":\"91.75\",\n \"AddedMoney\":\"123.45\",\n \"Total_Amount\":\"215.20\",\n \"Request_id_payment\": null,\n \"Invoice_num\": null,\n \"UserId\":\"190\",\n \"CenterID\":\"100\",\n \"totalWithAddedMoney\":\"215.20\",\n \"AddedTime\":\"8/19/2017 6:03:06\",\n \"BalanceNow\":\"2418.13\",\n \"billingAccount\":\"12111200601003\",\n \"Invoices\": [\n    {\n     \"amount\":\"91.75\",\n     \"currentCode\":\"818\",\n     \"minAmount\":\"91.75\",\n     \"paymentMode\":\"RANGE\",\n     \"sequence\":\"1\",\n     \"shortDescAR\":\" دراسية مصروفات\",\n     \"shortDescEN\":\"College fees\"\n    }\n  ]\n}\n";// 

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\Valu.txt";
                    sb.Append(Environment.NewLine + " Request Inquiry>>> " + BaseAddress);
                    sb.Append(Environment.NewLine + " Response Inquiry>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    PaymentInquiryResponse model = new JavaScriptSerializer().Deserialize<PaymentInquiryResponse>(response);
                    List<purchase> purchases = new List<purchase>();
                    foreach (var purchase in model.RESPONSEBODY.PURCHASEDETAILS.PURCHASE)
                    {
                        purchase _purchase = new purchase();
                        _purchase.PurchaseCode = purchase.PURCHASECODE;
                        _purchase.PurchaseId = purchase.Id.ToString();
                        _purchase.PaymentDueDate = purchase.PAYMENTDUEDATE;
                        _purchase.AmountPayable = purchase.AMOUNTPAYABLE.ToString();
                        purchases.Add(_purchase);
                    }
                    ValUIniquiry.Code = model.RESPONSEHEADER != null && model.RESPONSEHEADER.RESPONSECODE == 1 ? "200" : "-1";
                    ValUIniquiry.Message = ValUIniquiry.Code == "200" ? "عميل " + model.RESPONSEBODY.MOBILENUMBER + "بقيمة مستحقة " + model.RESPONSEBODY.TOTALPAYABLEAMOUNT : model.RESPONSEBODY.MESSAGE.ToString();
                    ValUIniquiry.purchases = purchases;
                    ValUIniquiry.TotalPayableAmount = model.RESPONSEBODY.TOTALPAYABLEAMOUNT.ToString();
                }
            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return ValUIniquiry;
        }

        private ValUPayModel ValUPaymentDirect(string Amount, string MobileNumber, string SSN)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //string MobileNumber, string RequestID, string Amount
                string BaseAddress = string.Format("http://localhost:8100/api/ValU/Payment?MobileNumber={0}&RequestID={1}&Amount={2}", MobileNumber, SSN, Amount);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    string response = streamReader.ReadToEnd();///"{\n \"Account_number\":\"1211120060100348\",\n \"AccountName\":\"NotAvailable\",\n \"collageName\":\"كلية التربية أسوان\",\n \"educationYear\":\"الفرقة الثالثة\",\n \"Bill_Number\":\"142096-33\",\n \"Bills_Count\":\"1\",\n \"EPay_Bill_Record_ID\":\"43f4fba8-60fe4475-84d8-fba9fff94951\",\n \"Bill_Number_val\":\"142096-33\",\n \"Default_Amount\":\"91.75\",\n \"EFinance_Fees\":\"123.45\",\n \"Request_id_inquiry\":\"225334635\",\n \"Ref_Info\":\"\",\n \"Code\":\"200\",\n \"Message\":\"Success\",\n \"Amount\":\"91.75\",\n \"AddedMoney\":\"123.45\",\n \"Total_Amount\":\"215.20\",\n \"Request_id_payment\": null,\n \"Invoice_num\": null,\n \"UserId\":\"190\",\n \"CenterID\":\"100\",\n \"totalWithAddedMoney\":\"215.20\",\n \"AddedTime\":\"8/19/2017 6:03:06\",\n \"BalanceNow\":\"2418.13\",\n \"billingAccount\":\"12111200601003\",\n \"Invoices\": [\n    {\n     \"amount\":\"91.75\",\n     \"currentCode\":\"818\",\n     \"minAmount\":\"91.75\",\n     \"paymentMode\":\"RANGE\",\n     \"sequence\":\"1\",\n     \"shortDescAR\":\" دراسية مصروفات\",\n     \"shortDescEN\":\"College fees\"\n    }\n  ]\n}\n";// 

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\Valu.txt";
                    sb.Append(Environment.NewLine + " Request Payment>>> " + BaseAddress);
                    sb.Append(Environment.NewLine + " Response Payment>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    PayDueResponse model = new JavaScriptSerializer().Deserialize<PayDueResponse>(response);

                    ValUPay.AddedTime = DateTime.Now.ToString();
                    ValUPay.Code = model.RESPONSEHEADER != null && model.RESPONSEHEADER.RESPONSECODE == 1 ? "200" : "-1";
                    ValUPay.TransactionId = model.RESPONSEBODY.TRANSACTIONREFNUMBER;
                    ValUPay.Message = ValUIniquiry.Code == "200" ? "عملية ناجحة" : model.RESPONSEBODY.MESSAGE.ToString();
                }
            }

            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
            }
            return ValUPay;
        }

    }
}
