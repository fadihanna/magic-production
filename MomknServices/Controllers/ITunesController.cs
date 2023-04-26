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

    public class ITunesController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        string[] PSC = new string[4];
        int ServId = 171, DenominationId = 0, UserId = 0;
        DataTable DtMsg;
        ITunesPayment ITunesPay = new ITunesPayment();
        ITunesCancelPayment ITunesCancel = new ITunesCancelPayment();
        DenominationServiceProvider DS;
        IAccountsApi api;
        public ITunesController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private int Return_Request_Id(int UserId, int ServId, string ProductCode, Single Amount)
        {
            int Req_Id;



            Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddITunesLog", ProductCode, UserId, ServId, Amount));


            return Req_Id;
        }

        private string send_invoice_direct(string ProductCode, string Reqest_Id)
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
                        transactionId = Reqest_Id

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

            }

            return action_result;

        }






        //fadl api l htrg3 l bakat
        [HttpGet]
        [Tokenization]
        public PackageList ITunes(/*string UserName, string Password, string CenId*/string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            PackageList PlList = new PackageList();


            try
            {
                int cenId;
                int.TryParse(LoginedUser.AccountID, out cenId);



                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, CommandType.StoredProcedure, "GetITunesPackages");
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
                    PlList.Code = "200";
                    PlList.Message = "تمت العملية بنجاح";
                }
                else
                {
                    PlList.Code = "-1";
                    PlList.Message = "لا توجد باقات متوفره";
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

                PlList.Message = ex.Message;

            }

            return PlList;

        }


        [HttpPost]
        [Tokenization]
        public ITunesPayment ITunes([FromBody] ITunesModel model)
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string ProductCode = model.productCode;

            int NewRequestId = 0;
            string TransactionId = "";


            int RequestStatus = 1;






            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;




            decimal Amount = 0;
            decimal Currency = 0;

            int DepositeId = 0;
            int RequestID = 0;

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


                    ITunesPay.UserId = UserId.ToString();

                    ITunesPay.CenterID = CenterID;


                    decimal total_inv;
                    Amount = 0;
                    Currency = 0;

                    Amount = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from ITunes where ProductCode='" + ProductCode + "'")); //at2kd enha mfto7a
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, Amount, model.productCode));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    DB_Fee.GetFees(DenominationId, Amount, int.Parse(CenterID), out added_money);
                    if (DenominationId != 0)
                    {
                        try
                        {



                            Currency = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from Currency where CurrencyName='UAE'"));
                            Amount = Amount * Currency;

                            RequestID = Return_Request_Id(UserId, ServId, ProductCode, (float)Amount);




                            total_inv = Amount + added_money;


                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                            if (total_inv <= cBalance)
                            {
                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, (float)Amount, "", LoginedUser.ChannelIdentifier);



                                //hold api

                                api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));


                                string msg = "";
                                msg = send_invoice_direct(ProductCode, RequestID.ToString());

                                if (!string.IsNullOrEmpty(msg))
                                {
                                    JObject o = JObject.Parse(msg);
                                    ITunesPay.Serial = o["serial"].ToString();
                                    ITunesPay.Pin = o["pin"].ToString();
                                    ITunesPay.AmountEGP = Amount.ToString();
                                    ITunesPay.AmountUAE = o["amount"].ToString();
                                    ITunesPay.ReceiptLines = o["receiptLines"].ToString();
                                    ITunesPay.AddedMoney = added_money.ToString();
                                    ITunesPay.TotalAmount = (decimal.Parse(Amount.ToString()) + decimal.Parse(added_money.ToString())).ToString();
                                    ITunesPay.ValidTo = o["validTo"].ToString();
                                    ITunesPay.ProviderTransactionId = o["providerTransactionId"].ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    ITunesPay.AddedTime = DateTime.Now.ToString();


                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ITunes_send_V1", RequestID, ITunesPay.Pin, ITunesPay.Serial, ITunesPay.AmountEGP, UserId, ProductCode, "UAE", ITunesPay.AmountUAE, ITunesPay.ValidTo, added_money));


                                    ITunesPay.InvoiceNum = DepositeId.ToString();
                                    ITunesPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                    RequestStatus = 2;
                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                         added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(ITunesPay.InvoiceNum), "", false, NewRequestId).ToString();
                                    //confirm api

                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));

                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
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
                    //    ITunesPay.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    ITunesPay.Code = "-203";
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

                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(GetData.GetCode(ex.Message).ToString()), DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }


            }

            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            ITunesPay.TransactionId = TransactionId;
            ITunesPay.Message = DtMsg.Rows[0][1].ToString();
            ITunesPay.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update ITunesLog set Code='" + ITunesPay.Code + "',ProviderResponse='" + ITunesPay.Message + "',Pin='" + ITunesPay.Pin + "',ProviderTransactionId='" + ITunesPay.ProviderTransactionId + "',RecieptLines='" + ITunesPay.ReceiptLines + "',Serial='" + ITunesPay.Serial + "',ValidTo='" + ITunesPay.ValidTo + "',ServiceId='" + ServId + "',TransactionType=1  where Id='" + RequestID + "'");
            ITunesPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

            return ITunesPay;


        }


    }
}
