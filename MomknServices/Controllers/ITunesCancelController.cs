using System;

using System.Net;

using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

using MomknServices.Models;

using Newtonsoft.Json.Linq;

using System.IO;

using System.Data;

using System.Web.Script.Serialization;
using System.Web;
using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class ITunesCancelController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        string[] PSC = new string[4];
        int DenominationId = 0;
        int ServId = 171, UserId = 0;
        DataTable DtMsg;
        DenominationServiceProvider DS;
        ITunesCancelPayment ITunesCancelPayment = new ITunesCancelPayment();
        IAccountsApi api;
        public ITunesCancelController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private string cancel_invoice_direct(string ProductCode, string Reqest_Id, string PaymentReqId)
        {
            string action_result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "cancel");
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
                        referenceTransactionId = PaymentReqId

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
        private int Return_Request_Id(int UserId, int ServId, string ProductCode, Single Amount)
        {
            int Req_Id;



            Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddITunesLog", ProductCode, UserId, ServId, Amount));


            return Req_Id;
        }

        [HttpPost]
        [Tokenization]
        public ITunesCancelPayment ITunesCancel([FromBody] ITunesCancelModel cancelmodel)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = cancelmodel.Password;
            string CenterID = LoginedUser.AccountID;
            //string Source=model.Source;
            string InvoiceNum = cancelmodel.InvoiceNum;

            string ProductCode = "";


            string TransactionId = "";
            int RequestStatus = 1;

            Single Amount = 0;

            int RequestID = 0;
            string PaymentRequestId = "";


            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, cancelmodel.Language);
                }
                else
                {


                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    ITunesCancelPayment.UserId = UserId.ToString();

                    ITunesCancelPayment.CenterID = CenterID;


                    Single total_inv;



                    total_inv = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select TotalPrice from Invoice where ServId=171 and Id='" + InvoiceNum + "'"));
                    PaymentRequestId = Convert.ToString(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Invoice_Id_card from Invoice where ServId=171 and Id='" + InvoiceNum + "'"));
                    ProductCode = Convert.ToString(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select ProductCode from ITunesLog where ServiceId=171 and Id='" + PaymentRequestId + "'"));
                    Amount = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from ITunes where ServiceId=171 and ProductCode='" + ProductCode + "'"));
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, Amount, ProductCode));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);



                    if (!string.IsNullOrEmpty(ProductCode.ToString()))
                    {
                        RequestID = Return_Request_Id(UserId, ServId, ProductCode, total_inv);

                        Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());





                        string msg = "";
                        msg = cancel_invoice_direct(ProductCode, RequestID.ToString(), PaymentRequestId.ToString());

                        if (!string.IsNullOrEmpty(msg))
                        {
                            JObject o = JObject.Parse(msg);
                            ITunesCancelPayment.ProviderTransactionId = o["providerTransactionId"].ToString();



                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.TransactionRefunded, 0, cancelmodel.Language);
                            ITunesCancelPayment.AddedTime = DateTime.Now.ToString();

                            decimal amountResult = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, "GetReturnedAmountByInvoiceNum", InvoiceNum));
                            Single ReturnAmount = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, "ReturnInvoice", InvoiceNum, UserId, " "));
                            //reason leh et5smt
                            if (amountResult > 0) Task.Run(() => api.ApiAccountsReturnBalanceFromAccountIdToAccountIdBalancesAmountPut(26457, int.Parse(CenterID), (double)amountResult));
                            RequestStatus = 5;





                            ITunesCancelPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedRefund, 0, cancelmodel.Language);
                        }

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, cancelmodel.Language);
                    }



                    //}
                    //else
                    //{
                    //    ITunesCancelPayment.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    ITunesCancelPayment.Code = "-203";
                    //    RequestStatus = 3;

                    //}

                }

            }
            catch (WebException ex)
            {

                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(GetData.GetCode(ex.Message).ToString()), DS.ServiceProviderID, cancelmodel.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, cancelmodel.Language);
                }

            }
            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequest]", TransactionId, cancelmodel.PaymentHostTransactionId, "", RequestStatus, UserId, null).ToString();
            ITunesCancelPayment.TransactionId = TransactionId;
            ITunesCancelPayment.Code = DtMsg.Rows[0][0].ToString();
            ITunesCancelPayment.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update ITunesLog set Code='" + ITunesCancelPayment.Code + "',ProviderResponse='" + ITunesCancelPayment.Message + "',ProviderTransactionId='" + ITunesCancelPayment.ProviderTransactionId + "',ServiceId='" + ServId + "',TransactionType=2  where Id='" + RequestID + "'");
            ITunesCancelPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            return ITunesCancelPayment;


        }
    }
}
