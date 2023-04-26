using System;
using System.Collections.Generic;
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
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class MLIController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DenominationServiceProvider DS;
        string Request;
        DataTable DtMsg;
        Denomination D;
        int ServId = 199, DenominationId = 0, UserId = 0;
        Service S = new Service();
        IAccountsApi api;
        public MLIController()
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
        public MLIRes Inquiry([FromBody] MLIInqReq model)
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string BillReference = model.BillReference;
            string BillerId = model.BillerId;
            string ReturnList = model.ReturnList;



            MLIRes Response = new MLIRes();
            S.ID = ServId.ToString();
            S.Name = "مصر لتأمينات الحياة";
            Response.Serv = S;

            int RequestID = 0;
            string Amount = "0", BillReference2, Return_list, msg = "";


            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                //else if (!BillReference.Equals("50083010"))
                //{
                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                //}
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {
                        Request = new JavaScriptSerializer().Serialize(model);
                        RequestID = Return_Request_Id(UserId, CenterID, BillReference, BillerId, 19, null, Request);






                        ExtraFields _extrafield = new ExtraFields();


                        MLIIntegration M = new MLIIntegration();
                        M.denominationId = DenominationId;
                        if (BillerId == "1")
                        {
                            BillReference2 = "P";
                            Return_list = ReturnList;
                            _extrafield.service_type = "policy";
                            S.Name = "معاش بكرا";
                        }
                        else if (BillerId == "2")
                        {
                            BillReference2 = "NP";
                            Return_list = ReturnList;
                            _extrafield.service_type = "npolicy";
                            S.Name = "وثائق تأمين";
                        }
                        else
                        {
                            BillReference2 = "";
                            _extrafield.service_type = "nb";
                            Return_list = ReturnList;
                            S.Name = "طلبات";
                        }


                        msg = M.Inquiry(BillReference, BillReference2, Return_list, _extrafield);
                        //msg = "[{\"ref\":12865990,\"code\":\"0001\",\"data\":{\"lastPaidDate\":\"01/09/2020\",\"annuityTerm\":\"99\",\"policyStartDate\":\"01/06/2020\",\"currency\":\"EGP\",\"mobile_no\":null,\"lastPaidAmount\":\"519.24\",\"policyOwnerName\":\"علي الصافى احمد الهلالى\",\"productID\":\"500\",\"fee\":0.0,\"maturityAge\":\"55\",\"paid_through\":\"momkn\",\"proposalReceivedDate\":\"21/06/2020\",\"policyStatus\":\"IF\",\"due_amount\":\"519.24\",\"customerNotificationFees\":\"0\",\"regionId\":\"53\",\"sumAssured\":\"62000\",\"premiumFrequency\":\"شهرى\",\"premiumDueDate\":\"01/10/2020\",\"uniqueNumber\":\"0005767001102020\",\"productName\":\"MISR Protection and Investment\",\"depositeAmtTillDate\":\"0\",\"clientID\":\"50083010\",\"policyEndDate\":\"01/06/2031\",\"agentNumber\":\"33217   \",\"lifeAssuredName\":\"علي الصافى احمد الهلالى\",\"policyNumber\":\"00057670\",\"depositeAmtCurrentYr\":\"\",\"totalAmtAllowedForYr\":\"\",\"premiumAmountDue\":\"519.24\"},\"id\":12865990}]";





                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (Validates.CheckJSON(msg))
                            {

                                if (ReturnList.ToLower() == "true")
                                {
                                    try
                                    {
                                        List<MLIModelRes> MLIModelRes = new JavaScriptSerializer().Deserialize<List<MLIModelRes>>(msg.ToString());


                                        if (MLIModelRes.Count > 0)
                                        {

                                            foreach (var item in MLIModelRes)
                                            {
                                                Policy p = new Policy();
                                                if (BillerId == "1")
                                                    p.Total_Amount = (60100 - decimal.Parse(item.data.depositeAmtTillDate)).ToString();
                                                else if (BillerId == "2")
                                                    p.Total_Amount = (decimal.Parse(item.data.due_amount)).ToString();
                                                else
                                                    p.Total_Amount = (decimal.Parse(item.data.premiumAmountDue)).ToString();

                                                //p.AddedMoney = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(p.Total_Amount)).ToString();
                                                decimal added_money = 0;
                                                DB_Fee.GetFees(DenominationId, decimal.Parse(p.Total_Amount), int.Parse(CenterID), out added_money);

                                                p.TotalWithAddedMoney = decimal.Parse(p.Total_Amount) + added_money + "";
                                                p.Reference = item.@ref;
                                                Response.Invoices.Add(p);
                                                Response.AccountName = item.data.policyOwnerName;
                                            }
                                            Response.BillReference = BillReference;
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                        }

                                        else
                                        {
                                            JObject o = JObject.Parse(msg);
                                            if (o["code"].ToString() == "0001")
                                            {
                                                DataMLIRes DataMLIRes = new JavaScriptSerializer().Deserialize<DataMLIRes>(o["data"].ToString());



                                                Policy p = new Policy();
                                                if (BillerId == "1")
                                                    p.Total_Amount = (60100 - decimal.Parse(DataMLIRes.depositeAmtTillDate)).ToString();
                                                else if (BillerId == "2")
                                                    p.Total_Amount = decimal.Parse(DataMLIRes.due_amount).ToString();
                                                else
                                                    p.Total_Amount = decimal.Parse(DataMLIRes.premiumAmountDue).ToString();

                                                //p.AddedMoney = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(p.Total_Amount)).ToString();
                                                decimal added_money = 0;
                                                DB_Fee.GetFees(DenominationId, decimal.Parse(p.Total_Amount), int.Parse(CenterID), out added_money);
                                                p.TotalWithAddedMoney = decimal.Parse(p.Total_Amount) + added_money + "";
                                                p.Reference = o["ref"].ToString();
                                                Response.Invoices.Add(p);
                                                Response.AccountName = DataMLIRes.policyOwnerName;
                                                Response.BillReference = BillReference;
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);

                                            }
                                        }
                                    }
                                    catch
                                    {

                                        JObject o = JObject.Parse(msg);
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ProviderError, 0, model.Language);
                                        DtMsg.Rows[0][1] = o["message"].ToString();

                                    }




                                }
                                else
                                {

                                    JObject o = JObject.Parse(msg);
                                    if (o["code"].ToString() == "0001")
                                    {
                                        DataMLIRes DataMLIRes = new JavaScriptSerializer().Deserialize<DataMLIRes>(o["data"].ToString());



                                        Policy p = new Policy();
                                        if (BillerId == "1")
                                            p.Total_Amount = (60100 - decimal.Parse(DataMLIRes.depositeAmtTillDate)).ToString();
                                        else if (BillerId == "2")
                                            p.Total_Amount = decimal.Parse(DataMLIRes.due_amount).ToString();
                                        else
                                            p.Total_Amount = decimal.Parse(DataMLIRes.premiumAmountDue).ToString();


                                        //p.AddedMoney = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(p.Total_Amount)).ToString();
                                        decimal added_money = 0;
                                        DB_Fee.GetFees(DenominationId, decimal.Parse(p.Total_Amount), int.Parse(CenterID), out added_money);
                                        p.TotalWithAddedMoney = decimal.Parse(p.Total_Amount) + added_money + "";
                                        p.Reference = o["ref"].ToString();
                                        Response.Invoices.Add(p);
                                        Response.BillReference = BillReference;
                                        Response.AccountName = DataMLIRes.policyOwnerName;
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);

                                    }
                                }




                                Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                            }
                            else
                            {

                                DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(msg), DS.ServiceProviderID, model.Language);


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
            catch (WebException ex)
            {


                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {


                        DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(ex.Message), DS.ServiceProviderID, model.Language);

                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }


            }
            Response.RequestId = RequestID.ToString();

            Response.Code = DtMsg.Rows[0][0].ToString();
            Response.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, "UpdateCashIn_log", RequestID, msg, Response.Code, Response.Message, Amount, null);


            return Response;










        }


        [HttpPost]
        [Tokenization]
        public MLIPayRes Payment([FromBody] MLIPayReq model)
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string InqRequestID = (model.RequestId);
            string Amount = model.Amount;
            string Reference = model.Reference;
            string Mobile = model.Mobile;
            //Change
            int NewRequestId = 0;
            string TransactionId = "";
            bool flag = true;
            int RequestStatus = 1;





            string count_trans = "0", msg = "", BillReference = "";
            int RequestID = 0;

            string BillerId = "", ProviderResponse = "";
            decimal added_money = 0;
            decimal total_inv = 0, cBalance = 0;

            MLIPayRes Response = new MLIPayRes();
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
                    myDataSet = DB.ExecuteDataset(ConnectionString2, "get_CashIn_log", InqRequestID, CenterID);
                    BillReference = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillReference"]);

                    BillerId = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillerId"]);
                    ProviderResponse = Convert.ToString(myDataSet.Tables[0].Rows[0]["ProviderResponse"]);

                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerId);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));
                    DenominationId = D.ID;
                    if (DenominationId != 0)
                    {
                        if (string.IsNullOrEmpty(RequestID.ToString()) || string.IsNullOrEmpty(Amount) || string.IsNullOrEmpty(Mobile))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                            flag = false;
                        }
                        else if (float.Parse(Amount) < 1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        else if (!Validates.CheckMobileNumber(Mobile))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, model.Language);
                            flag = false;
                        }
                        else if (BillerId == "1")
                        {
                            decimal MaxValue = 0;
                            if (float.Parse(Amount) < 50)
                            {
                                try
                                {
                                    List<MLIModelRes> MLIModelRes = new JavaScriptSerializer().Deserialize<List<MLIModelRes>>(ProviderResponse);
                                    if (MLIModelRes.Count > 0)
                                    {

                                        foreach (var item in MLIModelRes)
                                        {
                                            MaxValue = 60100 - decimal.Parse(item.data.depositeAmtTillDate);
                                        }
                                    }


                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, MaxValue, D.Interval);
                                    flag = false;
                                }
                                catch
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                    flag = false;
                                }
                            }
                        }
                        if (flag)
                        {

                            count_trans = (DB.ExecuteScalar(ConnectionString2, "CashInTransaction", InqRequestID, 1).ToString());
                            if (count_trans == "0")
                            {

                                try
                                {

                                    if (!string.IsNullOrEmpty(ProviderResponse))
                                    {

                                        try
                                        {
                                            List<MLIModelRes> MLIModelRes = new JavaScriptSerializer().Deserialize<List<MLIModelRes>>(ProviderResponse);
                                            if (MLIModelRes.Count > 0)
                                            {
                                                foreach (var item in MLIModelRes)
                                                {

                                                    Response.AccountName = item.data.policyOwnerName;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                JObject o = JObject.Parse(ProviderResponse);
                                                DataMLIRes DataMLIRes = new JavaScriptSerializer().Deserialize<DataMLIRes>(o["data"].ToString());
                                                Response.AccountName = DataMLIRes.policyOwnerName;
                                            }

                                        }
                                        catch
                                        {
                                            JObject o = JObject.Parse(ProviderResponse);
                                            DataMLIRes DataMLIRes = new JavaScriptSerializer().Deserialize<DataMLIRes>(o["data"].ToString());
                                            Response.AccountName = DataMLIRes.policyOwnerName;
                                        }


                                    }

                                    Request = new JavaScriptSerializer().Serialize(model);
                                    RequestID = Return_Request_Id(UserId, CenterID, Reference, BillerId, 1, int.Parse(InqRequestID), Request);



                                    cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                                    //added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Amount)).ToString();
                                    DB_Fee.GetFees(DenominationId, decimal.Parse(Response.Total_Amount), int.Parse(CenterID), out added_money);

                                    total_inv = decimal.Parse(Amount) + added_money;

                                    if (total_inv <= cBalance)
                                    {


                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount), BillReference, LoginedUser.ChannelIdentifier);


                                        //hold api

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));


                                        MLIIntegration M = new MLIIntegration();
                                        M.denominationId = DenominationId;
                                        msg = M.Payment(Reference, RequestID.ToString(), Amount, Mobile);
                                        //msg = "{\"message\": \"Bill is paid successfully\", \"code\": \"0000\"}";



                                        if (!string.IsNullOrEmpty(msg))
                                        {
                                            if (Validates.CheckJSON(msg))
                                            {
                                                JObject o = JObject.Parse(msg);
                                                if (o["code"].ToString() == "0001" || o["code"].ToString() == "0000")
                                                {



                                                    Response.AddedTime = DateTime.Now.ToString();
                                                    Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();



                                                    Response.AddedMoney = added_money.ToString();
                                                    Response.TotalWithAddedMoney = total_inv.ToString();
                                                    Response.Total_Amount = Amount;


                                                    Response.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "MLI_send", CenterID, RequestID, Amount, UserId, Reference, BillerId, Response.AccountName, ServId, total_inv, added_money)).ToString();
                                                    Response.BillReference = BillReference;
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                         added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();
                                                    //confirm api

                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, total_inv);
                                                    commission.Exeucte();
                                                }
                                                else
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, model.Language);
                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    //refund api

                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                                }
                                            }


                                            else
                                            {
                                                if (msg.Contains("timed out"))
                                                {
                                                    Response.AddedTime = DateTime.Now.ToString();
                                                    Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();



                                                    Response.AddedMoney = added_money.ToString();
                                                    Response.TotalWithAddedMoney = total_inv.ToString();
                                                    Response.Total_Amount = Amount;
                                                    //Response.Ref_Info = o["payment_ref_number"].ToString();

                                                    Response.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "MLI_send", CenterID, RequestID, Amount, UserId, Reference, BillerId, Response.AccountName, ServId, total_inv, added_money)).ToString();
                                                    Response.BillReference = BillReference;
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                                    RequestStatus = 4;

                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                   added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    //confirm api

                                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(Amount));
                                                    commission.Exeucte();

                                                }
                                                else
                                                {
                                                    RequestStatus = 3;
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    //refund api

                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                                }
                                            }

                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));


                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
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
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);

                            }

                        }
                        Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                        //}
                        //else
                        //{
                        //    RequestStatus = 3;
                        //    Response.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                        //    Response.Code = "-203";
                        //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

                        //}
                    }

                    else
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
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

                        DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(ex.Message), DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }


            }




            Response.Serv = S;
            Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            Response.Message = DtMsg.Rows[0][1].ToString();
            Response.Code = DtMsg.Rows[0][0].ToString();
            try
            {

                DB.ExecuteNonQuery(ConnectionString2, "UpdateCashIn_log", RequestID, msg, Response.Code, Response.Message, string.IsNullOrEmpty(Amount) ? null : Amount, string.IsNullOrEmpty(Response.Invoice_num) ? null : Response.Invoice_num);
            }
            catch (Exception exp)
            {
                DB.ExecuteNonQuery(ConnectionString2, "UpdateCashIn_log", RequestID, exp.Message, Response.Code, exp.Message, Amount, 0);
            }
            S.ID = ServId.ToString();
            S.Name = "مصر لتأمينات الحياة";
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            Response.TransactionId = TransactionId;
            return Response;

        }

    }
}
