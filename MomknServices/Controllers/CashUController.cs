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
using System.Globalization;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class CashUController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int ServId = 173, DenominationId = 0, UserId = 0;

        string[] PSC = new string[4];
        DataTable DtMsg;
        CashU CashUPay = new CashU();
        IAccountsApi api;
        public CashUController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private int Return_Request_Id(int UserId, int DenominationId, int Quantity, int ServId)
        {
            int Req_Id;



            Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddCashULog", DenominationId, UserId, Quantity, ServId));


            return Req_Id;
        }

        private string send_invoice_direct(string Reqest_Id, string CenterId, int DenominationID)
        {
            string action_result = "";
            try
            {

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "generateCoupon");
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {

                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        transactionId = Reqest_Id,
                        centerId = CenterId,
                        denominationId = DenominationID,
                        quantity = 1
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

            }
            catch (Exception ex)
            {
                action_result = ex.Message;
            }

            return action_result;

        }



        [HttpGet]
        [Tokenization]
        public CashUPackageList CashU(string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            CashUPackageList PlList = new CashUPackageList();


            try
            {
                int cenId;
                int.TryParse(LoginedUser.AccountID, out cenId);




                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, CommandType.StoredProcedure, "GetCashUPackages");
                if (myDataSet.Tables.Count > 0)
                {
                    for (int i = 0; i < myDataSet.Tables[0].Rows.Count; i++)
                    {
                        CashUPackage P = new CashUPackage();
                        P.DenominationId = Convert.ToString(myDataSet.Tables[0].Rows[i]["DenominationId"]);
                        P.DenominationValue = Convert.ToString(myDataSet.Tables[0].Rows[i]["DenominationValue"]);



                        PlList.CashUPackage.Add(P);
                    }
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }
                //}
                //else
                //{

                //    PlList.Code = "-1";
                //    PlList.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";

                //}

            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

            }
            PlList.Message = DtMsg.Rows[0][1].ToString();
            PlList.Code = (DtMsg.Rows[0][0].ToString());

            return PlList;

        }


        [HttpGet]
        [Tokenization]
        public CashUAmount CashU(string DenominationId, string Language = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            CashUAmount AmountC = new CashUAmount();




            try
            {
                int cenId;
                int.TryParse(LoginedUser.AccountID, out cenId);

                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{

                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{


                Single Amount = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCashUPrice", DenominationId, 1).ToString());

                if (Amount > 0)
                {
                    AmountC.EGPPrice = Amount.ToString();
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);
                }
                //}else{
                //    AmountC.Message = "خطأ! يجب ان تكون الكميه رقم صحيح اكبر من الصفر";
                //    AmountC.Code = "-204";
                //}
                //}
                //else
                //{

                //    AmountC.Code = "-1";
                //    AmountC.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";

                //}

            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

            }
            AmountC.Code = DtMsg.Rows[0][0].ToString();
            AmountC.Message = DtMsg.Rows[0][1].ToString();
            return AmountC;

        }



        [HttpPost]
        [Tokenization]
        public CashU CashU([FromBody] CashUModel model)
        {
            decimal added_money = 0;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string DenominationID = model.DenominationID;

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;


            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            //DB_Fee.GetFees(ServId, decimal.Parse(Response.Total_Amount), int.Parse(CenterID), out added_money);




            decimal Amount = 0;
            Single Currency = 0;

            int DepositeId = 0;
            int RequestID = 0;

            string user_id = "0";
            string x = "";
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


                    CashUPay.UserId = UserId.ToString();
                    user_id = UserId.ToString();
                    CashUPay.CenterID = CenterID;


                    decimal total_inv;
                    Amount = 0;
                    Currency = 0;


                    Amount = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select DenominationValue from CashU where Active=1 and DenominationId='" + DenominationID + "'"));

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, Amount, model.DenominationID));

                    if (DenominationId != 0)
                    {
                        try
                        {



                            Currency = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from Currency where CurrencyName='USD'"));
                            Amount = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCashUPrice", DenominationID, 1).ToString());

                            DB_Fee.GetFees(DenominationId, decimal.Parse(Amount.ToString()), int.Parse(CenterID), out added_money);




                            RequestID = Return_Request_Id(int.Parse(user_id), Convert.ToInt32(DenominationID), 1, ServId);

                            total_inv = Amount + added_money;



                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                            if (total_inv <= cBalance)
                            {


                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, (float)Amount, "", LoginedUser.ChannelIdentifier);


                                

                                //hold api

                                api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));

                                string msg = "";
                                //string msg = "{\"coupons\":[{\"cardNumber\":\"147851174628010016\",\"creationDate\":\"2019-04-17\",\"denominationValue\":10.0,\"expirationDate\":\"2020-04-16\",\"serial\":\"18610191\"}],\"fees\":0.0,\"providerOrderId\":37099,\"totalPrice\":199.18,\"transactionId\":\"1014\"}";
                                msg = send_invoice_direct(RequestID.ToString(), CenterID, Convert.ToInt32(DenominationID));

                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashULog set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

                                if (!string.IsNullOrEmpty(msg))
                                {
                                    if (Validates.CheckJSON(msg))
                                    {
                                        JObject o = JObject.Parse(msg);


                                        CashUPay.Coupons = new JavaScriptSerializer().Deserialize<List<CashUCoupon>>(o["coupons"].ToString());

                                        CashUPay.ProviderOrderId = o["providerOrderId"].ToString();
                                        CashUPay.AddedMoney = added_money.ToString();

                                        CashUPay.AmountEGP = Amount.ToString();
                                        CashUPay.TotalAmount = total_inv.ToString();

                                        CashUPay.Fees = o["fees"].ToString();

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                        CashUPay.AddedTime = DateTime.Now.ToString();


                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashU_send_V1", RequestID, Amount, user_id, "USD", CashUPay.Coupons[0].CardNumber, CashUPay.Coupons[0].Serial, Convert.ToDateTime(CashUPay.Coupons[0].CreationDate, CultureInfo.InvariantCulture.DateTimeFormat), Convert.ToDateTime(CashUPay.Coupons[0].ExpirationDate, CultureInfo.InvariantCulture.DateTimeFormat), Convert.ToInt32(DenominationID), added_money));

                                        CashUPay.InvoiceNum = DepositeId.ToString();

                                        x = "{" + "\"cardNumber\":\"" + CashUPay.Coupons[0].CardNumber + "\"," + "\"creationDate\":\"" + Convert.ToDateTime(CashUPay.Coupons[0].CreationDate, CultureInfo.InvariantCulture.DateTimeFormat) + "\"," + "\"denominationValue\":" + CashUPay.Coupons[0].DenominationValue + "," + "\"expirationDate\":\"" + Convert.ToDateTime(CashUPay.Coupons[0].ExpirationDate, CultureInfo.InvariantCulture.DateTimeFormat) + "\"," + "\"serial\":\"" + CashUPay.Coupons[0].Serial + "\"}";


                                        RequestStatus = 2;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (Amount +
                                                             added_money), Amount, added_money, 0, DenominationId.ToString(), Convert.ToInt32(CashUPay.InvoiceNum), "", false, NewRequestId).ToString();

                                        //confirm api

                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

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
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);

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

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
                    //}
                    //else
                    //{
                    //    CashUPay.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    CashUPay.Code = "-203";
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

                    //}


                }


            }
            catch (WebException e)
            {
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

            }
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            CashUPay.TransactionId = TransactionId;
            CashUPay.Message = DtMsg.Rows[0][1].ToString();
            CashUPay.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashULog set Code='" + CashUPay.Code + "',Message='" + CashUPay.Message + "',Fees='" + Convert.ToSingle(CashUPay.Fees) + "',Coupons='" + x + "',ProviderOrderId='" + CashUPay.ProviderOrderId + "',TotalPrice='" + Convert.ToSingle(CashUPay.TotalAmount) + "',TransactionType=1  where Id='" + RequestID + "'");
            CashUPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            return CashUPay;

        }


    }

}



      
    

