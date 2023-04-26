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
    public class SpotifyController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DenominationServiceProvider DS;
        int ServId = 201, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        Sony_Microsoft_Res SpotifyPay = new Sony_Microsoft_Res();
        DataTable DtMsg;
        IAccountsApi api;
        public SpotifyController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private int Return_Request_Id(int UserId, int ServId, string ProductCode, Single Amount)
        {
            int Req_Id;



            Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddSony_MicrosoftLog", ProductCode, UserId, ServId, Amount));


            return Req_Id;
        }

        private string send_invoice_direct(string ProductCode, string Reqest_Id, int Amount)
        {
            string action_result = "";

            try
            {

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "http://164.160.104.66:7001/EPay/rest/epayService/";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "printPin");
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {


                        productCode = ProductCode,
                        transactionId = Reqest_Id,
                        amount = Amount,
                        productType = "Spotify"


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
            catch (System.Exception ex)
            {
                action_result = ex.Message;
            }

            return action_result;

        }



        [ActionName("GetPackages")]
        [HttpGet]
        [Tokenization]
        public PackageList Spotify(/*string UserName, string Password, string CenId*/string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            PackageList PlList = new PackageList();


            try
            {




                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetSony_MicrosoftPackages", ServId);
                if (myDataSet.Tables.Count > 0)
                {
                    for (int i = 0; i < myDataSet.Tables[0].Rows.Count; i++)
                    {
                        Package p = new Package();
                        p.Package_Name = Convert.ToString(myDataSet.Tables[0].Rows[i]["PackageName"]);
                        p.ProductCode = Convert.ToString(myDataSet.Tables[0].Rows[i]["ProductCode"]);
                        p.EGPPrice = Convert.ToString(myDataSet.Tables[0].Rows[i]["EGPValue"]);

                        PlList.Packages.Add(p);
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
                //    PlList.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}

            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            PlList.Code = DtMsg.Rows[0][0].ToString();
            PlList.Message = DtMsg.Rows[0][1].ToString();
            return PlList;

        }



        [ActionName("Payment")]
        [HttpPost]
        [Tokenization]
        public Sony_Microsoft_Res Spotify([FromBody] Sony_Microsoft_Model model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string ProductCode = model.productCode;



            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;

            decimal CenterAmount = 0;
            int ProviderAmount = 0;
            decimal AmountEGP = 0;


            int DepositeId = 0;
            int RequestID = 0;
            string msg = "";
            decimal total_inv;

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
                    SpotifyPay.UserId = UserId.ToString();

                    SpotifyPay.CenterID = CenterID;






                    DataSet Amounts = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select CenterAmount from Sony_Microsoft where ProductCode='" + ProductCode + "'and Active=1 and ServiceId='" + ServId + "'");
                    if (Amounts.Tables[0].Rows.Count > 0)
                    {

                        CenterAmount = Convert.ToDecimal(Amounts.Tables[0].Rows[0]["CenterAmount"]);

                        DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, decimal.Parse(CenterAmount.ToString()), ProductCode));
                        DB_Fee.GetFees(DenominationId, decimal.Parse(CenterAmount.ToString()), int.Parse(CenterID), out added_money);
                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                        if (DenominationId != 0)
                        {
                            try
                            {


                                //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

                                AmountEGP = CenterAmount;

                                RequestID = Return_Request_Id(UserId, ServId, ProductCode, (float)AmountEGP);




                                total_inv = AmountEGP + added_money;


                                decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                                if (total_inv <= cBalance)
                                {


                                    NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, (float)AmountEGP, "", LoginedUser.ChannelIdentifier);


                                    //hold api

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));


                                    msg = send_invoice_direct(ProductCode, RequestID.ToString(), ProviderAmount);


                                    if (!string.IsNullOrEmpty(msg))
                                    {
                                        try
                                        {
                                            JObject o = JObject.Parse(msg);
                                            SpotifyPay.Serial = o["serial"].ToString();
                                            SpotifyPay.Pin = o["pin"].ToString();
                                            SpotifyPay.AmountEGP = AmountEGP.ToString();
                                            SpotifyPay.ReceiptLines = o["receiptLines"].ToString();
                                            SpotifyPay.AddedMoney = added_money.ToString();
                                            SpotifyPay.TotalAmount = (decimal.Parse(AmountEGP.ToString()) + decimal.Parse(added_money.ToString())).ToString();
                                            SpotifyPay.ValidTo = o["validTo"].ToString();
                                            SpotifyPay.ProviderTransactionId = o["providerTransactionId"].ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            SpotifyPay.AddedTime = DateTime.Now.ToString();


                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Sony_Microsoft_send_V1", RequestID, SpotifyPay.Pin, SpotifyPay.Serial, SpotifyPay.AmountEGP, UserId, ProductCode, ServId, CenterAmount, "EGP", SpotifyPay.ValidTo, added_money));

                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            SpotifyPay.InvoiceNum = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(AmountEGP.ToString()) +
                                                            Convert.ToDecimal(added_money)), Convert.ToDecimal(AmountEGP), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(SpotifyPay.InvoiceNum), "", false, NewRequestId).ToString();
                                            //confirm api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                            SpotifyPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(AmountEGP.ToString()));
                                            commission.Exeucte();
                                        }
                                        catch (Exception ex)
                                        {
                                            SpotifyPay.Code = GetData.GetCode(msg).ToString();
                                            SpotifyPay.Message = GetData.SetMessage(SpotifyPay.Code, ServId);
                                            RequestStatus = 4;
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(AmountEGP.ToString()) +
                                                             Convert.ToDecimal(added_money)), Convert.ToDecimal(AmountEGP), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(SpotifyPay.InvoiceNum), "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //confirm api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(AmountEGP.ToString()));
                                            commission.Exeucte();
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                        RequestStatus = 3;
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
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                    }

                    //}
                    //else
                    //{
                    //    SpotifyPay.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    SpotifyPay.Code = "-205";
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

                    //}

                }
                //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Sony_Microsoft_Log set Code='" + SonyPay.Code + "',ProviderResponse='" + msg + "',Pin='" + SonyPay.Pin + "',Serial='" +  SonyPay.Serial+"',Message='"+SonyPay.Message+"'  where Id='" + RequestID + "'");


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
            SpotifyPay.Message = DtMsg.Rows[0][1].ToString();
            SpotifyPay.Code = DtMsg.Rows[0][0].ToString();
            RequestID = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[Microsoft_Sony_Update]", msg, SpotifyPay.Code, SpotifyPay.Pin, SpotifyPay.Serial, SpotifyPay.Message, RequestID));
            SpotifyPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);

            SpotifyPay.TransactionId = TransactionId;
            return SpotifyPay;

        }

    }
}
