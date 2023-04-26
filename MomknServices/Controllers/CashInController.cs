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

namespace MomknServices.Controllers
{
    public class CashInController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        Denomination D;
        DenominationServiceProvider DS;
        int DenominationId = 0, UserId = 0;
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
            decimal Fees = 0;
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
                //else if (!BillReference.Equals("20753"))
                //{

                // DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);

                //}
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerId);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));

                    if (DenominationId != 0)
                    {
                        Request = new JavaScriptSerializer().Serialize(model);
                        RequestID = Return_Request_Id(UserId, CenterID, BillReference, BillerId, 19, null, Request);








                        CashInIntegration C = new CashInIntegration();
                        C.BillerId = BillerId;
                        C.BillReference = BillReference;
                        C.denominationId = DenominationId;

                        bool isProduction = bool.Parse(ConfigurationManager.AppSettings["IsProduction"] ?? "False");
                        if (isProduction)
                        {
                            msg = C.Inquiry();
                        }
                        else
                        {
                            msg = "{\"ref\":\"20753\",\"code\":\"0004\",\"data\":{\"client_name\":\"Elham patient\",\"bill_reference\":\"20753\",\"biller_id\":\"392\",\"order_name\":\"6480\",\"transaction_id\":\"20753\",\"allow_partial_payment\":false,\"cashin_amount\":\"10.0\",\"allow_open\":false,\"biller_name\":null}}";
                        }








                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (Validates.CheckJSON(msg))
                            {
                                JObject o = JObject.Parse(msg);

                                if (o["code"].ToString() == "0004")
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                    DataModelRes data = new JavaScriptSerializer().Deserialize<DataModelRes>(o["data"].ToString());
                                    Amount = data.cashin_amount;
                                    Response.AccountName = data.client_name;
                                    Response.AllowPartial = data.allow_partial_payment.ToLower();
                                    Response.Total_Amount = data.cashin_amount;
                                    Response.AllowOpen = data.allow_open.ToLower();
                                    Response.Ref_Info = data.bill_reference;
                                    Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                                    //Nour : Implement Fess from Dynamic way
                                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Response.Total_Amount)).ToString();
                                    DB_Fee.GetFees(DenominationId, decimal.Parse(Response.Total_Amount), int.Parse(CenterID), out Fees);
                                    Response.AddedMoney = Fees.ToString();
                                    Response.TotalWithAddedMoney = decimal.Parse(data.cashin_amount) + Fees.ToString() + "";
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                                    //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                }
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
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);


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
            decimal added_money = 0;
            //Change

            int NewRequestId = 0, RequestStatus = 1, RequestID = 0;
            string TransactionId = "", msg = "", count_trans = "0", BillReference = "", BillerId = "0", ProviderResponse = "", BillRefNumber = "";

            D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerId);
            //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Amount)).ToString();
            DB_Fee.GetFees(D.ID, decimal.Parse(Amount), int.Parse(CenterID), out added_money);
            //Response.AddedMoney = added_money;
            //Response.TotalWithAddedMoney = decimal.Parse(Amount) + Fees.ToString() + "";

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

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{


                    count_trans = (DB.ExecuteScalar(ConnectionString2, "CashInTransaction", InqRequestID, 1).ToString());
                    if (count_trans == "0")
                    {
                        myDataSet = DB.ExecuteDataset(ConnectionString2, "get_CashIn_log", InqRequestID, CenterID);
                        BillReference = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillReference"]);

                        BillerId = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillerId"]);
                        ProviderResponse = Convert.ToString(myDataSet.Tables[0].Rows[0]["ProviderResponse"]);


                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                        DenominationId = D.ID;
                        //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));

                        if (DenominationId != 0)
                        {
                            try
                            {



                                if (!string.IsNullOrEmpty(ProviderResponse))
                                {
                                    JObject o = JObject.Parse(ProviderResponse);
                                    BillRefNumber = o["ref"].ToString();
                                    data = new JavaScriptSerializer().Deserialize<DataModelRes>(o["data"].ToString());
                                    Response.AccountName = data.client_name;
                                }

                                Request = new JavaScriptSerializer().Serialize(model);
                                RequestID = Return_Request_Id(UserId, CenterID, BillReference, BillerId, 1, InqRequestID, Request);

                                if (float.Parse(Amount) < 1)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);

                                }
                                else if (data.allow_partial_payment.ToLower() == "false" && float.Parse(Amount) != float.Parse(data.cashin_amount))
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.AmountNotMatched, 0, model.Language);
                                }

                                else
                                {
                                    cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                                    total_inv = decimal.Parse(Amount) + added_money;
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount), BillReference, LoginedUser.ChannelIdentifier);



                                        //hold api

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));


                                        CashInIntegration C = new CashInIntegration();
                                        C.BillerId = BillerId;
                                        C.BillReference = BillReference;
                                        C.Ref = BillRefNumber;
                                        C.Rrn = RequestID.ToString();
                                        C.Amount = Amount;
                                        C.denominationId = DenominationId;
                                        bool isProduction = bool.Parse(ConfigurationManager.AppSettings["IsProduction"] ?? "False");
                                        if (isProduction)
                                        {
                                            msg = C.Payment();
                                        }
                                        else
                                        {
                                            msg = "{\"bill_reference\":\"20753\",\"payment_ref_number\":\"392_8c5c20b31627549a9caea49a25abb59c\",\"code\":\"0001\",\"message\":\"Success bill paid successfully\"}";
                                        }




                                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

                                        if (!string.IsNullOrEmpty(msg))
                                        {
                                            if (Validates.CheckJSON(msg))
                                            {
                                                JObject o = JObject.Parse(msg);
                                                if (o["code"].ToString() == "0001")
                                                {

                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);



                                                    Response.AddedMoney = added_money.ToString();
                                                    Response.TotalWithAddedMoney = total_inv.ToString();
                                                    Response.AddedTime = DateTime.Now.ToString();
                                                    Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                    Response.Total_Amount = Amount;

                                                    Response.Ref_Info = o["payment_ref_number"].ToString();
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                    Response.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashIn_send_V1", RequestID, Amount, UserId, Response.Ref_Info, BillerId, Response.AccountName, added_money)).ToString();
                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                    added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();

                                                    //confirm api

                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                    commission.Exeucte();
                                                }
                                                else
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                                                    //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                    //refund api

                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                                }
                                            }
                                            else if (msg == "The operation has timed out")
                                            {
                                                msg = C.RrnInquiry();
                                                if (!string.IsNullOrEmpty(msg))
                                                {
                                                    if (Validates.CheckJSON(msg))
                                                    {
                                                        RequestStatus = 4;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        Response.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashIn_send", RequestID, Amount, UserId, Response.Ref_Info, BillerId, Response.AccountName)).ToString();
                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                        added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();

                                                        JObject o = JObject.Parse(msg);
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                                                        //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());

                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                        commission.Exeucte();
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
                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                                    //refund api

                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                                }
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
    }
}
