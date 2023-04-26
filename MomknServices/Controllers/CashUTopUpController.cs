using System;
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
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MomknServices.Controllers

{
    public class CashUTopUpController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        string[] PSC = new string[4];
        DataTable DtMsg;
        int ServId = 183, UserId = 0;
        decimal Amount_ = 0, Currency = 0;
        int DepositeId = 0, RequestID = 0, NewRequestId = 0;
        string TransactionId = "";
        int DenominationId = 0, RequestStatus = 1;
        DenominationServiceProvider DS;
        string user_id = "0", count_trans = "0", HolderName = "", AccountId = "";
        decimal Amount;
        IAccountsApi api;
        public CashUTopUpController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }


        CashUTopUpAccountInfo AccountInquiry = new CashUTopUpAccountInfo();
        CashUTopUpPayment Payment = new CashUTopUpPayment();

        private int Return_Request_Id(int UserId, string AccountId, int TransType, Single Amount, int ServId, int RequestId = 0)
        {
            int Req_Id = 0;

            if (TransType == 19)
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddCashUTopUpLog", AccountId, UserId, Amount, ServId, TransType, 0).ToString());
            }
            else if (TransType == 1)
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddCashUTopUpLog", AccountId, UserId, Amount, ServId, TransType, RequestId).ToString());
            }

            return Req_Id;
        }

        private string send_invoice_direct(string Reqest_Id, string Amount, string AccountId)
        {
            string action_result = "";


            //Integeration.Instance.DenominationID = DenominationId;
            Integeration.Instance.GetPSC(PSC, DenominationId);
            //PSC[0] = "";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "getAccountInfo");
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.Timeout = int.Parse(PSC[1]);

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {

                string json = new JavaScriptSerializer().Serialize(new
                {
                    transactionId = Reqest_Id,
                    accountId = AccountId,
                    amount = Amount,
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

        private string send_payment_direct(string Reqest_Id, string Amount, string AccountId)
        {
            string action_result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "topupAccount");
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {

                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        transactionId = Reqest_Id,
                        accountId = AccountId,
                        amount = Amount,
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
                        action_result = result + statusCode.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                action_result = ex.Message;
            }









            return action_result;

        }

        [ActionName("GetAccountInfo")]
        [HttpPost]
        [Tokenization]
        public CashUTopUpAccountInfo CashUTopUp([FromBody] CashUTopUpInqModel model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string Amount = model.Amount;
            string AccountId = model.AccountId;
            decimal added_money = 0;


            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();


            string msg = "";


            Single Amount_ = 0;
            Single Currency = 0;

            int RequestID = 0;

            string user_id = "0";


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
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    DB_Fee.GetFees(DenominationId, decimal.Parse(Amount), int.Parse(CenterID), out added_money);
                    if (DenominationId != 0)
                    {
                        AccountInquiry.UserId = UserId.ToString();
                        user_id = UserId.ToString();
                        AccountInquiry.CenterID = CenterID;

                        Single total_inv;
                        Amount_ = 0;
                        Currency = 0;



                        Currency = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from Currency where CurrencyName='USD'"));
                        Amount_ = Convert.ToSingle(Amount) * Currency;


                        RequestID = Return_Request_Id(int.Parse(user_id), AccountId, 19, Convert.ToSingle(Amount), ServId);

                        total_inv = Amount_ + Single.Parse(added_money.ToString());



                        msg = send_invoice_direct(RequestID.ToString(), Amount, AccountId);

                        if (!string.IsNullOrEmpty(msg))
                        {
                            try
                            {
                                JObject o = JObject.Parse(msg);

                                AccountInquiry.AddedMoney = added_money.ToString();
                                AccountInquiry.HolderName = o["holderName"].ToString();
                                AccountInquiry.AmountUSD = Amount.ToString();
                                AccountInquiry.AmountEGP = Amount_.ToString();
                                AccountInquiry.TotalAmount = total_inv.ToString();
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                AccountInquiry.AddedTime = DateTime.Now.ToString();
                                AccountInquiry.RequestIdInquiry = RequestID.ToString();
                            }
                            catch (Exception e)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            }

                        }

                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                        }


                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                    //}
                    //else
                    //{
                    //    AccountInquiry.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    AccountInquiry.Code = "-202";

                    //}


                }

            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        if (httpResponse.StatusCode.ToString() != "BadRequest")
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

                msg += ":" + ex.Message;
            }
            AccountInquiry.Code = DtMsg.Rows[0][0].ToString();
            AccountInquiry.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashULog set Code='" + AccountInquiry.Code + "',Message='" + AccountInquiry.Message + "',TotalPrice='" + Convert.ToSingle(AccountInquiry.TotalAmount) + "',ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
            return AccountInquiry;


        }




        [ActionName("Payment")]
        [HttpPost]
        [Tokenization]
        public CashUTopUpPayment CashUTopUp([FromBody] CashUTopUpModel model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string RequestId = model.RequestId;
            decimal added_money = 0;


            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();


            string msg = "";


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
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        try
                        {


                            Payment.UserId = UserId.ToString();
                            user_id = UserId.ToString();
                            Payment.CenterID = CenterID;

                            count_trans = (DB.ExecuteScalar(ConnectionString2, "[CountCashUTopUpTransaction]", RequestId, 1).ToString());
                            if (count_trans == "0")
                            {
                                DataSet ProviderResponse = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select Value,AccountId,ProviderResponse from CashULog where Id='" + Int32.Parse(RequestId) + "'");
                                if (ProviderResponse.Tables[0].Rows.Count > 0)
                                {
                                    JObject o = JObject.Parse(ProviderResponse.Tables[0].Rows[0]["ProviderResponse"].ToString());
                                    HolderName = o["holderName"].ToString();
                                    Amount = Convert.ToDecimal(ProviderResponse.Tables[0].Rows[0]["Value"].ToString());
                                    AccountId = ProviderResponse.Tables[0].Rows[0]["AccountId"].ToString();
                                }

                                decimal total_inv;
                                Amount_ = 0;
                                Currency = 0;



                                Currency = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from Currency where CurrencyName='USD'"));



                                Amount_ = Amount * Currency;

                                DB_Fee.GetFees(DenominationId, (decimal)Amount_, int.Parse(CenterID), out added_money);
                                RequestID = Return_Request_Id(int.Parse(user_id), AccountId, 1, Convert.ToSingle(Amount), ServId, Convert.ToInt32(RequestId));

                                total_inv = Amount_ + added_money;

                                decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                                if (total_inv <= cBalance)
                                {
                                    NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount_), AccountId, LoginedUser.ChannelIdentifier);


                                    //hold api

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));


                                    msg = send_payment_direct(RequestID.ToString(), Amount.ToString(), AccountId);
                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashULog set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
                                    if (Validates.CheckJSON(msg))
                                    {
                                        try
                                        {
                                            JObject o = JObject.Parse(msg);

                                            Payment.AddedMoney = added_money.ToString();
                                            Payment.HolderName = HolderName;
                                            Payment.AmountUSD = Amount.ToString();
                                            Payment.AmountEGP = Amount_.ToString();
                                            Payment.TotalAmount = total_inv.ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            Payment.AddedTime = DateTime.Now.ToString();

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashUTopUp_send_V1", RequestID, Payment.AmountEGP, user_id, "USD", Payment.HolderName, added_money));

                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            Payment.InvoiceNum = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount_.ToString()) +
                                                            added_money), Convert.ToDecimal(Amount_), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Payment.InvoiceNum), "", false, NewRequestId).ToString();

                                            //confirm api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount_));
                                            commission.Exeucte();

                                        }
                                        catch (Exception e)
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                            RequestStatus = 3;
                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));


                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        }

                                    }

                                    else
                                    {
                                        if (msg.Contains("timed out"))
                                        {
                                            Payment.AddedMoney = added_money.ToString();
                                            Payment.HolderName = HolderName;
                                            Payment.AmountUSD = Amount.ToString();
                                            Payment.AmountEGP = Amount_.ToString();
                                            Payment.TotalAmount = total_inv.ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                            Payment.AddedTime = DateTime.Now.ToString();

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashUTopUp_send", RequestID, Payment.AmountEGP, user_id, "USD", Payment.HolderName));

                                            RequestStatus = 4;


                                            Payment.InvoiceNum = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount_.ToString()) +
                                                            added_money), Convert.ToDecimal(Amount_), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Payment.InvoiceNum), "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount_));
                                            commission.Exeucte();

                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));


                                        }
                                    }


                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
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
                    //}

                    //else
                    //{
                    //    Payment.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    Payment.Code = "-202";
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

                    //}


                }

            }
            catch (WebException ex)
            {
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));


                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

                msg += ":" + ex.Message;
            }
            Payment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            Payment.Message = DtMsg.Rows[0][1].ToString();
            Payment.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashULog set Code='" + Payment.Code + "',Message='" + Payment.Message + "',TotalPrice='" + Convert.ToSingle(Payment.TotalAmount) + "',ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            Payment.TransactionId = TransactionId;
            return Payment;


        }

    }
}
