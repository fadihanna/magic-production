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
    public class SonyController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int ServId = 192, DenominationId = 0, UserId = 0;
        string[] PSC = new string[4];
        Sony_Microsoft_Res SonyPay = new Sony_Microsoft_Res();
        DataTable DtMsg;
        DenominationServiceProvider DS;
        IAccountsApi api;
        public SonyController()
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
                        productType = "Sony"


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

        private string setmessage(string message)
        {
            string return_message = "";

            if (message.Contains("200"))
            {
                return_message = "نجح الدفع " + " : " + message;
            }

            else if (message.Contains("720"))
            {
                return_message = "حركة في انتظار التنفيذ " + " : " + message;
            }

            else if (message.Contains("401"))
            {
                return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            }

            else if (message.Contains("710"))
            {
                return_message = " خطأ عام " + " : " + message;
            }

            else if (message.Contains("701"))
            {
                return_message = "هناك بيانات غير صحيحة في الطلب " + " : " + message;
            }

            else if (message.Contains("700"))
            {
                return_message = "خطأ عام " + " : " + message;
            }

            else if (message.Contains("400"))
            {
                return_message = "هناك بيانات غير موجوده فى الطلب" + " : " + message;
            }

            else if (message.Contains("712"))
            {
                return_message = "لا يجوز الغاء الكارت" + " : " + message;
            }

            else if (message.Contains("715"))
            {
                return_message = "الكارت تم الغاءه من قبل" + " : " + message;
            }

            else if (message.Contains("730"))
            {
                return_message = "قيمه غير صحيحه" + " : " + message;
            }

            else if (message.Contains("735"))
            {
                return_message = "الكارت غير موجود" + " : " + message;
            }

            else if (message.Contains("736"))
            {
                return_message = "الكارت فى مرحله الطلب " + " : " + message;
            }

            else if (message.Contains("737"))
            {
                return_message = "الكارت منتهى" + " : " + message;
            }

            else if (message.Contains("738"))
            {
                return_message = "الكارت مستخدم من قبل" + " : " + message;
            }
            else if (message.Contains("716"))
            {
                return_message = "العمليه غير موجوده" + " : " + message;
            }

            else if (message.Contains("725"))
            {
                return_message = "خطأ , حاول مره اخرى" + " : " + message;
            }

            else if (message.Contains("800"))
            {
                return_message = "خطأ " + " : " + message;
            }

            else
            {
                return_message = "هذا الرقم لايمكن تنفيذ الاستعلام عنه الأن جرب لاحقا" + " : " + message;
            }



            return return_message;
        }

        [ActionName("GetPackages")]
        [HttpGet]
        [Tokenization]
        public PackageList Sony(/*string UserName, string Password, string CenId*/ string Language = "ar")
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
        public Sony_Microsoft_Res Sony([FromBody] Sony_Microsoft_Model model)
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
            decimal total_inv;


            decimal CenterAmount = 0;
            int ProviderAmount = 0;
            decimal AmountEGP = 0;
            decimal Currency = 0;


            int DepositeId = 0;
            int RequestID = 0;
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

                    SonyPay.UserId = UserId.ToString();

                    SonyPay.CenterID = CenterID;






                    DataSet Amounts = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select Value,CenterAmount from Sony_Microsoft where ProductCode='" + ProductCode + "'and Active=1 and ServiceId='" + ServId + "'");
                    if (Amounts.Tables[0].Rows.Count > 0)
                    {
                        ProviderAmount = Convert.ToInt32(Amounts.Tables[0].Rows[0]["Value"]);

                        CenterAmount = Convert.ToDecimal(Amounts.Tables[0].Rows[0]["CenterAmount"]);
                        DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, CenterAmount, ProductCode));
                        DB_Fee.GetFees(DenominationId, Convert.ToDecimal(Amounts.Tables[0].Rows[0]["CenterAmount"]), int.Parse(CenterID), out added_money);
                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                        if (DenominationId != 0)
                        {
                            try
                            {


                                //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                                Currency = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from Currency where CurrencyName='USD'"));


                                AmountEGP = CenterAmount * Currency;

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
                                            SonyPay.Serial = o["serial"].ToString();
                                            SonyPay.Pin = o["pin"].ToString();
                                            SonyPay.AmountEGP = AmountEGP.ToString();
                                            SonyPay.ReceiptLines = o["receiptLines"].ToString();
                                            SonyPay.AddedMoney = added_money.ToString();
                                            SonyPay.TotalAmount = (decimal.Parse(AmountEGP.ToString()) + decimal.Parse(added_money.ToString())).ToString();
                                            SonyPay.ValidTo = o["validTo"].ToString();
                                            SonyPay.ProviderTransactionId = o["providerTransactionId"].ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                            SonyPay.AddedTime = DateTime.Now.ToString();


                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Sony_Microsoft_send_V1", RequestID, SonyPay.Pin, SonyPay.Serial, SonyPay.AmountEGP, UserId, ProductCode, ServId, CenterAmount, "USD", SonyPay.ValidTo, added_money));
                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            SonyPay.InvoiceNum = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(AmountEGP.ToString()) +
                                                           Convert.ToDecimal(added_money)), Convert.ToDecimal(AmountEGP), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(SonyPay.InvoiceNum), "", false, NewRequestId).ToString();
                                            SonyPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                            //confirm api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(AmountEGP.ToString()));
                                            commission.Exeucte();
                                        }
                                        catch (Exception ex)
                                        {
                                            RequestStatus = 3;
                                            //TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(AmountEGP.ToString()) +
                                            //                Convert.ToDecimal(added_money)), Convert.ToDecimal(AmountEGP), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(SonyPay.InvoiceNum), "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            //refund api

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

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
                    //    SonyPay.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    SonyPay.Code = "-205";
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
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);

            SonyPay.TransactionId = TransactionId;
            SonyPay.Message = DtMsg.Rows[0][1].ToString();
            SonyPay.Code = DtMsg.Rows[0][0].ToString();
            SonyPay.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            RequestID = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[Microsoft_Sony_Update]", msg, SonyPay.Code, SonyPay.Pin, SonyPay.Serial, SonyPay.Message, RequestID));

            return SonyPay;

        }

    }
}
