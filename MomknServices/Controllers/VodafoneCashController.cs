using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Text;
using System.Drawing;
using System.IO;
using System.Data;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Specialized;
using System.Web.Script.Serialization;
using System.Reflection;

using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.ClientAPIs;
using System.Configuration;

namespace MomknServices.Controllers
{
    public class VodafoneCashController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int DenominationId = 0, UserId = 0;
        string Request;
        DataTable DtMsg;
        int ServId = 200;

        CashInRes Response = new CashInRes();
        Service S = new Service();
        //PetrotradeModel PetrotradePayment = new PetrotradeModel();
        IAccountsApi api;
        public VodafoneCashController()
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
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string BillReference = model.BillReference;
            string BillerId = model.BillerId;


            S.ID = ServId.ToString();
            S.Name = "CashIn";
            Response.Serv = S;

            int RequestID = 0;
            string user_id = "0", Amount = "";



            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    Response.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";

                    Response.Code = "-203";



                }
                //else if (!BillReference.Equals("20753"))
                //{

                //    Response.Message = " الرقم غير صحيح !";
                //    Response.Code = "-201";

                //}
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));

                    if (DenominationId != 0)
                    {
                        Request = new JavaScriptSerializer().Serialize(model);
                        RequestID = Return_Request_Id(int.Parse(user_id), CenterID, BillReference, BillerId, 19, null, Request);
                        //RequestID = 1;


                        string msg = "";




                        CashInIntegration C = new CashInIntegration();
                        C.BillerId = BillerId;
                        C.BillReference = BillReference;
                        C.denominationId = DenominationId;
                        msg = C.Inquiry();


                        //msg = "{\"ref\":\"20753\",\"code\":\"0004\",\"data\":{\"client_name\":\"Elham patient\",\"bill_reference\":\"20753\",\"biller_id\":\"392\",\"order_name\":\"6480\",\"transaction_id\":\"20753\",\"allow_partial_payment\":false,\"cashin_amount\":\"10.0\",\"allow_open\":false,\"biller_name\":null}}";



                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (Validates.CheckJSON(msg))
                            {
                                JObject o = JObject.Parse(msg);

                                if (o["code"].ToString() == "0004")
                                {
                                    //String[] strlist = o["ExtraBillInfo"].ToString().Split(';');
                                    Response.Code = "200";
                                    Response.Message = "تم الاستعلام بنجاح";
                                    DataModelRes data = new JavaScriptSerializer().Deserialize<DataModelRes>(o["data"].ToString());
                                    Amount = data.cashin_amount;
                                    Response.AccountName = data.client_name;
                                    Response.AllowPartial = data.allow_partial_payment.ToLower();
                                    Response.Total_Amount = data.cashin_amount;
                                    Response.AllowOpen = data.allow_open.ToLower();
                                    Response.Ref_Info = data.bill_reference;
                                    Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                    decimal added_money = 0;
                                    //DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Response.Total_Amount)).ToString();

                                    DB_Fee.GetFees(DenominationId, decimal.Parse(Response.Total_Amount), int.Parse(LoginedUser.AccountID), out added_money);
                                    Response.AddedMoney = added_money.ToString();
                                    Response.TotalWithAddedMoney = decimal.Parse(data.cashin_amount) + added_money + "";

                                }
                                else
                                {

                                    Response.Code = o["code"].ToString();
                                    Response.Message = GetData.SetMessage(Response.Code, ServId);

                                }
                            }
                            else
                            {
                                Response.Code = GetData.GetCode(msg).ToString();
                                Response.Message = GetData.SetMessage(Response.Code, ServId);

                            }

                        }
                        else
                        {
                            Response.Message = msg;
                            Response.Code = "-201";

                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
                        Response.Message = DtMsg.Rows[0][1].ToString();
                        Response.Code = DtMsg.Rows[0][0].ToString();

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


                        Response.Code = GetData.GetCode(ex.Message).ToString();
                        Response.Message = ex.Message;
                    }
                }
                else
                {
                    Response.Message = ex.Message;

                    Response.Code = "-203";
                }


            }
            Response.RequestId = RequestID.ToString();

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
            //Change

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;




            //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Amount)).ToString();
            decimal added_money;
            DB_Fee.GetFees(ServId, decimal.Parse(Amount), int.Parse(CenterID), out added_money);

            string count_trans = "0";
            int RequestID = 0;

            string BillReference = "", BillerId = "", ProviderResponse = "", BillRefNumber = "";
            decimal total_inv = 0, cBalance = 0;
            DataModelRes data = new DataModelRes();
            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    Response.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";

                    Response.Code = "-203";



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
                        //Amount = Convert.ToString(myDataSet.Tables[0].Rows[0]["Amount"]);
                        BillerId = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillerId"]);
                        ProviderResponse = Convert.ToString(myDataSet.Tables[0].Rows[0]["ProviderResponse"]);
                        DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));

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
                                    Response.Message = " لايسمح بقيمة زيرو للسداد !";
                                    Response.Code = "-201";


                                }
                                else if (data.allow_partial_payment.ToLower() == "false" && float.Parse(Amount) != float.Parse(data.cashin_amount))
                                {

                                    Response.Message = " لايسمح بقيمة اقل من المطلوبة !";
                                    Response.Code = "-201";

                                }

                                else
                                {
                                    cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                                    total_inv = decimal.Parse(Amount) + added_money;
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount), BillReference, LoginedUser.ChannelIdentifier);


                                        //hold api

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel
                                                                             (
                                                                                 amount: double.Parse(total_inv.ToString())
                                                                             ));

                                        string msg = "";


                                        CashInIntegration C = new CashInIntegration();
                                        C.BillerId = BillerId;
                                        C.BillReference = BillReference;
                                        C.Ref = BillRefNumber;
                                        C.Rrn = RequestID.ToString();
                                        C.Amount = Amount;
                                        C.denominationId = DenominationId;
                                        msg = C.Payment();
                                        //msg = "{\"bill_reference\":\"20753\",\"payment_ref_number\":\"392_8c5c20b31627549a9caea49a25abb59c\",\"code\":\"0001\",\"message\":\"Success bill paid successfully\"}";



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
                                                    //PetrotradePayment.AccountName = ExtraBillInfo;
                                                    Response.Ref_Info = o["payment_ref_number"].ToString();
                                                    Response.Code = "200";
                                                    Response.Message = "تم السداد بنجاح";
                                                    Response.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashIn_send", RequestID, Amount, UserId, Response.Ref_Info, BillerId, Response.AccountName)).ToString();
                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                    added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();
                                                    //confirm api

                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, total_inv);
                                                    commission.Exeucte();
                                                }
                                                else
                                                {
                                                    Response.Code = o["code"].ToString();
                                                    Response.Message = GetData.SetMessage(Response.Code, ServId);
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

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                        added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();
                                                        //confirm api

                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, total_inv);
                                                        commission.Exeucte();

                                                        JObject o = JObject.Parse(msg);
                                                        if (o["code"].ToString() == "0005")
                                                        {
                                                            Response.Code = "200";
                                                            Response.Message = GetData.SetMessage(o["code"].ToString(), ServId);
                                                        }
                                                        else
                                                        {
                                                            Response.Code = "200";
                                                            Response.Message = GetData.SetMessage(o["code"].ToString(), ServId);
                                                        }

                                                    }
                                                    else
                                                    {
                                                        RequestStatus = 3;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        //refund api

                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                                        Response.Code = GetData.GetCode(msg).ToString();
                                                        Response.Message = GetData.SetMessage(Response.Code, ServId);
                                                    }

                                                }
                                                else
                                                {
                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    //refund api

                                                    api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId);

                                                    Response.Message = msg;
                                                    Response.Code = "-204";
                                                }
                                            }

                                            else
                                            {
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                //refund api

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                                Response.Code = GetData.GetCode(msg).ToString();
                                                Response.Message = GetData.SetMessage(Response.Code, ServId);
                                            }

                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                            Response.Message = msg;
                                            Response.Code = "-201";

                                        }
                                    }
                                    else
                                    {


                                        Response.Message = "رصيدك لايسمح بالسداد  !";
                                        Response.Code = "-202";
                                    }
                                }
                            }
                            catch (SqlException sqlex)
                            {
                                if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, "ar");
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, "ar");
                                Response.Message = DtMsg.Rows[0][1].ToString();
                                Response.Code = DtMsg.Rows[0][0].ToString();


                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "ar");
                            Response.Message = DtMsg.Rows[0][1].ToString();
                            Response.Code = DtMsg.Rows[0][0].ToString();

                        }
                    }
                    else
                    {

                        Response.Message = "لا يجوز تكرار عملية سداد الفاتورة";
                        Response.Code = "-203";
                    }
                    //}
                    //else
                    //{
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                    //    Response.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    Response.Code = "-203";

                    //}
                }
            }
            catch (WebException ex)
            {

                RequestStatus = 4;
                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                               added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(Response.Invoice_num), "", false, NewRequestId).ToString();
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //confirm api

                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, total_inv);
                commission.Exeucte();
                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {


                        Response.Code = GetData.GetCode(ex.Message).ToString();
                        Response.Message = ex.Message;
                    }
                }
                else
                {
                    Response.Message = ex.Message;

                    Response.Code = "-203";
                }


            }

            if (Response.Code == "200")
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set Code='" + Response.Code + "',Message='" + Response.Message + "',Amount='" + Amount + "',InvId='" + Response.Invoice_num + "' where Id='" + RequestID + "'");
            else
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashIn_log set Code='" + Response.Code + "',Message='" + Response.Message + "' where Id='" + RequestID + "'");
            S.ID = ServId.ToString();
            S.Name = "CashOn";

            Response.Serv = S;
            //Response.Serv.ID = "196";
            //Response.Serv.Name = "CashOn";

            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);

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

            string BillerId = "";

            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    Response.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";

                    Response.Code = "-203";



                }
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{


                    myDataSet = DB.ExecuteDataset(ConnectionString2, "get_CashIn_log", PayRequestID, CenterID);

                    BillerId = Convert.ToString(myDataSet.Tables[0].Rows[0]["BillerId"]);

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerId));

                    if (DenominationId != 0)
                    {



                        string msg = "";




                        CashInIntegration C = new CashInIntegration();
                        C.Rrn = PayRequestID;


                        msg = C.RrnInquiry();



                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (Validates.CheckJSON(msg))
                            {
                                JObject o = JObject.Parse(msg);
                                if (o["code"].ToString() == "0005")
                                {
                                    Response.Code = "200";
                                    Response.Message = GetData.SetMessage(o["code"].ToString(), ServId);
                                }
                                else
                                {
                                    Response.Code = "200";
                                    Response.Message = GetData.SetMessage(o["code"].ToString(), ServId);
                                }

                            }
                            else
                            {
                                Response.Code = GetData.GetCode(msg).ToString();
                                Response.Message = GetData.SetMessage(Response.Code, ServId);
                            }

                        }
                        else
                        {
                            Response.Message = msg;
                            Response.Code = "-204";
                        }

                    }
                    else
                    {
                        Response.Message = "الخدمه غير متاحه الاآن";
                        Response.Code = "-1";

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


                        Response.Code = GetData.GetCode(ex.Message).ToString();
                        Response.Message = ex.Message;
                    }
                }
                else
                {
                    Response.Message = ex.Message;

                    Response.Code = "-203";
                }


            }

            S.ID = ServId.ToString();
            S.Name = "CashOn";

            Response.Serv = S;
            return Response;


        }
    }
}
