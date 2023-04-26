using System;
using System.Linq;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class CashUCancelController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        string[] PSC = new string[4];
        DataTable  DtMsg;


        int ServId = 173, UserId = 0;

        string TransactionId = "";
        int DenominationId = 0, RequestStatus = 1;

        CashUCancel CashUCancelPayment = new CashUCancel();
        IAccountsApi api;
        public CashUCancelController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private string cancel_invoice_direct(string RequestId, string Serial)
        {
            string action_result = "";

            try
            {

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "refundCoupon");
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {


                        transactionId = RequestId,
                        serial = Serial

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
        private int Return_Request_Id(int UserId, int DenominationId, int Quantity, int ServId)
        {
            int Req_Id;



            Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddCashULog", DenominationId, UserId, Quantity, ServId));


            return Req_Id;
        }
       
        [HttpPost]
        [Tokenization]
        public CashUCancel CashUCancel([FromBody] CashUCancelModel cancelmodel)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = cancelmodel.Password;
            string CenterID = LoginedUser.AccountID;
            //string Source=model.Source;
            string InvoiceNum = cancelmodel.InvoiceNum;





            DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0));




            int RequestID = 0;
            string Serial = "";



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
                    CashUCancelPayment.UserId = UserId.ToString();

                    CashUCancelPayment.CenterID = CenterID;

                    Single total_inv;



                    total_inv = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select TotalPrice from Invoice where Id='" + InvoiceNum + "'"));
                    Serial = Convert.ToString(DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select Value from InvoiceDetails where SFId=1518 and InvId='" + InvoiceNum + "'"));





                    if (!string.IsNullOrEmpty(Serial.ToString()))
                    {
                        RequestID = Return_Request_Id(UserId, 0, 1, ServId);

                        Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());





                        string msg = "";
                        msg = cancel_invoice_direct(RequestID.ToString(), Serial);

                        if (!string.IsNullOrEmpty(msg))
                        {
                            JObject o = JObject.Parse(msg);



                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, cancelmodel.Language);
                            CashUCancelPayment.AddedTime = DateTime.Now.ToString();



                            Single ReturnAmount = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, "ReturnInvoice", InvoiceNum, UserId, " "));

                            //call return api
                            //api.ApiAccountsReturnBalanceFromAccountIdToAccountIdBalancesAmountPut(26457, int.Parse(CenterID), (double)ReturnAmount);

                            decimal amountResult = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, "GetReturnedAmountByInvoiceNum", InvoiceNum));
                            if (amountResult > 0) Task.Run(() => api.ApiAccountsReturnBalanceFromAccountIdToAccountIdBalancesAmountPut(26457, int.Parse(CenterID), (double)amountResult));

                            //reason leh et5smt
                            RequestStatus = 5;




                          
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, cancelmodel.Language);
                            RequestStatus = 5;


                        }

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, cancelmodel.Language);

                    }



                    //}
                    //else
                    //{
                    //    CashUCancelPayment.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    CashUCancelPayment.Code = "-203";
                    //    RequestStatus = 3;

                    //}

                }
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashULog set Code='" + CashUCancelPayment.Code + "',Message='" + CashUCancelPayment.Message + "',ServId='" + ServId + "',TransactionType=2  where Id='" + RequestID + "'");


            }
            catch (WebException e)
            {
                RequestStatus = 3;
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, cancelmodel.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, cancelmodel.Language);
                }

              

            }
            DB_Request.UpdateRequest(TransactionId, Convert.ToInt32(cancelmodel.PaymentHostTransactionId), "", RequestStatus, UserId);
            CashUCancelPayment.TransactionId = TransactionId;
            CashUCancelPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            CashUCancelPayment.Message = DtMsg.Rows[0][1].ToString();
            CashUCancelPayment.Code = (DtMsg.Rows[0][0].ToString());
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update CashULog set Code='" + CashUCancelPayment.Code + "',Message='" + CashUCancelPayment.Message + "',ServId='" + ServId + "',TransactionType=2  where Id='" + RequestID + "'");

            return CashUCancelPayment;


        }
    }
}
