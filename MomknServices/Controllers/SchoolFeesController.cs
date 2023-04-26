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
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class SchoolFeesController : ApiController
    {
        DataTable DtMsg;
        Denomination D;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        string[] PSC = new string[4];
        int ServId = 177, DenominationId = 0, UserId = 0;
        DenominationServiceProvider DS;
        SchoolFeesInquiryModel SchoolModel = new SchoolFeesInquiryModel();
        SchoolFeesRespPaymentModel SchoolPaymentModel = new SchoolFeesRespPaymentModel();
        IAccountsApi api;
        public SchoolFeesController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        private string setmessage(string message)
        {
            string return_message = "";

            if (message.Contains("200"))
            {
                return_message = "نجح الاستعلام " + " : " + message;
            }

            else if (message.Contains("720"))
            {
                return_message = "حركة في انتظار التنفيذ " + " : " + message;
            }

            else if (message.Contains("401"))
            {
                return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            }



            else if (message.Contains("700"))
            {
                return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " + " : " + message;
            }

            else if (message.Contains("400"))
            {
                return_message = "هناك بيانات غير صحيحة في الطلب " + " : " + message;
            }

            else if (message.Contains("701"))
            {
                return_message = "بياناتك غير صحيحة " + " : " + message;
            }

            else if (message.Contains("730"))
            {
                return_message = "قيمة مدفوعه غير صحيحة" + " : " + message;
            }

            else if (message.Contains("735"))
            {
                return_message = "الكارت غير موجود" + " : " + message;
            }

            else if (message.Contains("736"))
            {
                return_message = "الكارت قيد الانتظار" + " : " + message;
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
                return_message = "الحركه غير موجوده " + " : " + message;
            }
            else if (message.Contains("725"))
            {
                return_message = "خطأ,  حاول مره اخرى" + " : " + message;
            }
            else if (message.Contains("709"))
            {
                return_message = "موفر الخدمة لديه الكثير من الطلبات جرب لاحق" + " : " + message;

            }

            else if (message.Contains("710"))
            {
                return_message = "غير مسموح الأن بعمل الحركة جرب في وقت لاحق" + " : " + message;
            }

            else if (message.Contains("712"))
            {
                return_message = "لا يمكن الغاء الفاتوره" + " : " + message;
            }
            else if (message.Contains("715"))
            {
                return_message = "الفاتوره تم الغاءها بالفعل" + " : " + message;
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

        private int Return_Request_Id(int UserId, string AccountNum, int TransationType, Single Amount = 0, string BillTypeCode = "")
        {
            int Req_Id = 0;
            if (Amount == 0)
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddSchoolFeesLog", AccountNum, UserId, TransationType, 0, ""));
            }
            else
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddSchoolFeesLog", AccountNum, UserId, TransationType, Amount, BillTypeCode));
            }

            return Req_Id;
        }

        private string send_invoice_direct(int StudentId, int FeesType)
        {
            //Integeration.Instance.DenominationID = DenominationId;
            Integeration.Instance.GetPSC(PSC, DenominationId);
            string action_result = "";
            WebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "AdminFees");
            if (FeesType == 1)
            {
                httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "AdminFees");
            }
            else if (FeesType == 2)
            {
                httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "NonEducationFees");
            }
            else if (FeesType == 3)
            {
                httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "EducationFees");
            }

            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.Timeout = int.Parse(PSC[1]);

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {

                string json = new JavaScriptSerializer().Serialize(new
                {
                    studentId = StudentId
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

        private string send_Payment_direct(int StudentId, string BillTypeCopde, string Amount)
        {
            string action_result = "";
            //Integeration.Instance.DenominationID = DenominationId;
            Integeration.Instance.GetPSC(PSC, DenominationId);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "SaveReceipts");
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.Timeout = int.Parse(PSC[1]);

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {

                string json = new JavaScriptSerializer().Serialize(new
                {
                    studentId = StudentId,
                    billTypeCode = BillTypeCopde,
                    totalPaidAmount = Amount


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
        private TransactionInformation get_account_info(string request_id_inquiry)
        {
            TransactionInformation transaction_info = new TransactionInformation();
            try
            {


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select SchoolName,StudentName,CompanyName,FeesType from SchoolFeesLog where TransactionType=19 and Id='" + int.Parse(request_id_inquiry) + "'");

                transaction_info.SchoolName = myDataSet.Tables[0].Rows[0]["SchoolName"].ToString();
                transaction_info.StudentName = myDataSet.Tables[0].Rows[0]["StudentName"].ToString();
                transaction_info.CompanyName = myDataSet.Tables[0].Rows[0]["CompanyName"].ToString();
                transaction_info.FeesType = myDataSet.Tables[0].Rows[0]["FeesType"].ToString();


            }
            catch (System.Exception)
            {

            }

            return transaction_info;
        }



        [ActionName("Inquiry")]
        [HttpPost]
        [Tokenization]
        public SchoolFeesInquiryModel SchoolFeesInquiry([FromBody] SchoolFeesModel model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string StudentId = model.StudentId;
            string FeesType = model.FeesType;

            string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

            int RequestID = 0;



            string EductionalFees = "";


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

                        RequestID = Return_Request_Id(UserId, StudentId, 19);


                        string msg = "";

                        msg = send_invoice_direct(int.Parse(StudentId), int.Parse(FeesType));

                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update SchoolFeesLog set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
                        JObject o = JObject.Parse(msg);
                        if (FeesType == "1")
                        {
                            if (!string.IsNullOrEmpty(msg) || o["AdminFeesResult"].ToString() == null)
                            {

                                EductionalFees = o["AdminFeesResult"].ToString();
                                if (!string.IsNullOrEmpty(EductionalFees))
                                {
                                    JObject oo = JObject.Parse(EductionalFees);
                                    SchoolModel.Fees = new JavaScriptSerializer().Deserialize<List<Fees>>(oo["Fees"].ToString());
                                    SchoolModel.AddedTime = DateTime.Now.ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    SchoolModel.InquiryId = RequestID.ToString();
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                                }

                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                            }
                        }
                        else if (FeesType == "2")
                        {
                            if (!string.IsNullOrEmpty(msg) || o["NonEducationFeesResult"].ToString() == null)
                            {

                                EductionalFees = o["NonEducationFeesResult"].ToString();
                                if (!string.IsNullOrEmpty(EductionalFees))
                                {
                                    JObject oo = JObject.Parse(EductionalFees);
                                    SchoolModel.Fees = new JavaScriptSerializer().Deserialize<List<Fees>>(oo["Fees"].ToString());
                                    SchoolModel.AddedTime = DateTime.Now.ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    SchoolModel.InquiryId = RequestID.ToString();
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                            }
                        }
                        else if (FeesType == "3")
                        {
                            if (!string.IsNullOrEmpty(msg) || o["EducationFeesResult"].ToString() == null)
                            {

                                EductionalFees = o["EducationFeesResult"].ToString();
                                if (!string.IsNullOrEmpty(EductionalFees))
                                {
                                    JObject oo = JObject.Parse(EductionalFees);
                                    SchoolModel.Fees = new JavaScriptSerializer().Deserialize<List<Fees>>(oo["Fees"].ToString());
                                    SchoolModel.AddedTime = DateTime.Now.ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    SchoolModel.InquiryId = RequestID.ToString();
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                                }


                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                            }
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                    //}



                    //else
                    //{
                    //    SchoolModel.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    SchoolModel.Code = "-203";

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
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

            }
            SchoolModel.Code = DtMsg.Rows[0][0].ToString();
            SchoolModel.Message = DtMsg.Rows[0][1].ToString();
            if (SchoolModel.Fees == null)
            {
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update SchoolFeesLog set Code='" + SchoolModel.Code + "',Message='" + SchoolModel.Message + "' where Id='" + RequestID + "'");
            }
            else
            {
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update SchoolFeesLog set Code='" + SchoolModel.Code + "',Message='" + SchoolModel.Message + "',BillTypeCode='" + SchoolModel.Fees[0].BillTypeCode + "',Amount='" + Convert.ToSingle(SchoolModel.Fees[0].TotalAmount) + "',CompanyName='" + SchoolModel.Fees[0].CompanyName + "',FeesType='" + SchoolModel.Fees[0].FeesType + "',SchoolName='" + SchoolModel.Fees[0].SchoolName + "',StudentName='" + SchoolModel.Fees[0].StudentName + "' where Id='" + RequestID + "'");
            }
            return SchoolModel;
        }

        [ActionName("Payment")]
        [HttpPost]
        [Tokenization]
        public SchoolFeesRespPaymentModel SchoolFeesPayment([FromBody] SchoolFeesReqPaymentModel Model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = Model.Password;
            string CenterID = LoginedUser.AccountID;
            string StudentId = Model.StudentId;
            string BillTypeCode = Model.BillTypeCode;
            string Amount = Model.TotalPaymentAmount;
            string ReqIdInquiry = Model.inquiryId;

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;



            decimal added_money;//DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

            DB_Fee.GetFees(DenominationId, decimal.Parse(Amount), int.Parse(CenterID), out added_money);
            int RequestID = 0;


            string SaveRecieptResult = "";


            try
            {
                TransactionInformation Account_info = new TransactionInformation();
                Account_info = get_account_info(ReqIdInquiry);

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);
                    RequestStatus = 3;
                }
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                    DenominationId = D.ID;
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    if (DenominationId != 0)
                    {
                        try
                        {


                            //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();



                            RequestID = Return_Request_Id(UserId, StudentId, 1, Single.Parse(Amount), BillTypeCode);

                            if (float.Parse(Amount) < 1)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            }
                            else
                            {
                                decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                                decimal total_inv;
                                total_inv = decimal.Parse(Amount) + added_money;
                                if (total_inv <= cBalance)
                                {
                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount), StudentId, LoginedUser.ChannelIdentifier);


                                    //hold api

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));

                                    string msg = "";
                                    if (Account_info.StudentName != null)
                                    {
                                        msg = send_Payment_direct(int.Parse(StudentId), BillTypeCode, Amount);

                                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update SchoolFeesLog set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
                                        JObject o = JObject.Parse(msg);
                                        if (!string.IsNullOrEmpty(msg) || o["SaveReceiptsResult"].ToString() == null)
                                        {


                                            SaveRecieptResult = o["SaveReceiptsResult"].ToString();
                                            if (!string.IsNullOrEmpty(SaveRecieptResult))
                                            {
                                                SchoolPaymentModel.Details = Account_info;
                                                SchoolPaymentModel.AddedMoney = added_money.ToString();
                                                SchoolPaymentModel.TotalAmount = total_inv.ToString();
                                                SchoolPaymentModel.AddedTime = DateTime.Now.ToString();
                                                SchoolPaymentModel.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SchoolFees_send_V1", RequestID, Single.Parse(Amount), UserId, StudentId, Account_info.StudentName, Account_info.CompanyName, Account_info.FeesType, Account_info.SchoolName, added_money)).ToString();
                                                SchoolPaymentModel.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                SchoolPaymentModel.CenterID = CenterID;
                                                SchoolPaymentModel.UserId = UserId.ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                     added_money), Convert.ToDecimal(Amount), added_money, 0, DenominationId.ToString(), Convert.ToInt32(SchoolPaymentModel.InvoiceNum), "", false, NewRequestId).ToString();
                                                //confirm api

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(Amount));
                                                commission.Exeucte();
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                //refund api

                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

                                            }

                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Model.Language);
                                    }


                                }


                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Model.Language);
                                }
                            }
                        }
                        catch (SqlException sqlex)
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                    }
                    else
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

                    }
                    //}

                    //else
                    //{
                    //    SchoolPaymentModel.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    SchoolPaymentModel.Code = "-203";
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                    //}
                }
            }

            catch (WebException ex)
            {

                RequestStatus = 4;
                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                             added_money), Convert.ToDecimal(Amount), added_money, 0, DenominationId.ToString(), Convert.ToInt32(SchoolPaymentModel.InvoiceNum), "", false, NewRequestId).ToString();
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //confirm api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, decimal.Parse(Amount));
                commission.Exeucte();
                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, Model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                }


            }
            SchoolPaymentModel.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            SchoolPaymentModel.Message = DtMsg.Rows[0][1].ToString();
            SchoolPaymentModel.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update SchoolFeesLog set Code='" + SchoolPaymentModel.Code + "',Message='" + SchoolPaymentModel.Message + "'where Id='" + RequestID + "'");
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            SchoolPaymentModel.TransactionId = TransactionId;
            return SchoolPaymentModel;

        }

    }
}
