using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using System.Text;
using System.IO;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class Link_ResellerController : ApiController
    {
        Logging L = new Logging();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 49, DenominationId = 0, UserId = 0;
        DataTable DtMsg;
        Linkdsl log_in = new Linkdsl();
        DenominationServiceProvider DS;
        string[] PSC = new string[4];
        string js_file = "";
        Denomination D;
        IAccountsApi api;
        public Link_ResellerController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        [HttpGet]
        [Tokenization]
        public Linkdsl Link_Reseller(/*String UserName, string Password, string CenterID, */string Tele_code, string Tele_number, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            ServId = 49;
            log_in.ServId = ServId.ToString();
            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Phone = Tele_code + "" + Tele_number;

                }
                else if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                }
                //else if (!(Tele_code + Tele_number).Equals("0237350375"))
                //{
                //    log_in.Message = "من فضلك ادخل رقم صحيح !";
                //    log_in.Code = "-3";



                //}
                else
                {

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                    //D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);

                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                    if (DenominationId != 0)
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;

                        //string js_file = "{\"ServiceId\":22,\"BillerStatus\":null,\"Amount\":285.00,\"BillRefNumber\":null,\"AsyncRqUID\":null,\"ExtraBillInfo\":null,\"Fees\":2.00,\"BillInfo\":[{\"Item\":\"BillStatus\",\"value\":\"BillUnpaid\"}],\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
                        //string js_file = Link_egypt_Inq(Tele_code, Tele_number);

                        js_file = Inquiry(Tele_code, Tele_number);

                        if (Validates.CheckJSON(js_file))
                        {
                            JObject o = JObject.Parse(js_file);
                            if (o["code"].ToString() == "200")
                            {
                                if (decimal.Parse(o["totalAmount"].ToString()) > 0)
                                {
                                    log_in.Customer_Code = "";
                                    log_in.Customer_name = o["customerName"].ToString();
                                    log_in.Amount = o["totalAmount"].ToString();

                                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(log_in.Amount)).ToString();
                                    decimal added_money = 0;
                                    DB_Fee.GetFees(DenominationId, decimal.Parse(log_in.Amount), int.Parse(LoginedUser.AccountID), out added_money);


                                    log_in.AddedMoney = added_money.ToString();
                                    log_in.Total_Amount = (decimal.Parse(log_in.Amount) + added_money).ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                    log_in.Mobile = Tele_code + Tele_number;
                                    log_in.Phone = Tele_code + Tele_number;

                                    log_in.Tele_code = Tele_code;
                                    log_in.Tele_number = Tele_number;
                                    log_in.totalWithAddedMoney = (decimal.Parse(log_in.Amount) + added_money).ToString();
                                }
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoBillsFound, 0, Language);

                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, Language);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                log_in.Phone = Tele_code + "" + Tele_number;
                            }

                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                            log_in.Phone = Tele_code + "" + Tele_number;
                        }

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        log_in.Phone = Tele_code + "" + Tele_number;
                    }
                    //}
                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-203";
                    //    log_in.Phone = Tele_code + "" + Tele_number;
                    //}




                }

            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                log_in.Phone = Tele_code + "" + Tele_number;
            }
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            return log_in;
        }


        [HttpGet]
        [Tokenization]
        public Linkdsl Link_Reseller(/*String UserName, string Password, string CenterID,*/ string Tele_code, string Tele_number, string total_amount, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            int DepositeId = 0;

            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;

            int NewRequestId = 0, ProviderServiceRequestID = 0, RequestStatus = 1;
            string TransactionId = "";


            decimal Amount = 0;



            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                DB_Fee.GetFees(DenominationId, decimal.Parse(total_amount), int.Parse(LoginedUser.AccountID), out added_money);
                if (DenominationId != 0)
                {
                    try
                    {



                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;



                        Amount = decimal.Parse(total_amount);
                        decimal total_inv;
                        Amount = decimal.Parse(total_amount);
                        total_inv = Amount + decimal.Parse(added_money.ToString());

                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

                        if (Amount <= 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                            log_in.Phone = Tele_code + Tele_number;
                        }
                        else if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                        }
                        else
                        {
                            if (total_inv <= cBalance)
                            {

                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                           ServId, Tele_code + Tele_number));

                                if (DepositeId == 0)
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Tele_code + Tele_number, null, DenominationId, int.Parse(LoginedUser.UserId));

                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Tele_code + Tele_number + "-DenominationID:" + DenominationId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, (float)Amount, Tele_code + Tele_number, LoginedUser.ChannelIdentifier);;

                                    //hold api

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));


                                    //Logging Provider Request
                                    L = new Logging("NewRequestId : " + NewRequestId.ToString() + "-BillingAccount : " + Tele_code + Tele_number + "-Amount : " + Amount, ProviderServiceRequestID, 3);
                                    L.Exeucte();

                                    js_file = Payment(NewRequestId.ToString(), Tele_code, Tele_number, Amount.ToString());

                                    //Logging Provider Response
                                    L = new Logging(js_file, ProviderServiceRequestID, 4);
                                    L.Exeucte();

                                    if (Validates.CheckJSON(js_file))
                                    {
                                        JObject o = JObject.Parse(js_file);
                                        if (o["code"].ToString() == "200")
                                        {
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Linkdsl_reseller_egypt_send",
                                                                     Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                     added_money
                                                                     , 1,
                                                                   UserId, "", ""));

                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                            log_in.Invoice_num = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                    added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            //confirm api
            

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
                                            commission.Exeucte();
                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                            //refund api
                                            
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, Language);
                                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                            log_in.Phone = Tele_code + "" + Tele_number;
                                        }
                                    }
                                    //if (js_file.ToLower().Contains("timed out"))
                                    else
                                    {
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Linkdsl_reseller_egypt_send",
                                                                   Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                  added_money
                                                                   , 1,
                                                                 UserId, "", ""));


                                        RequestStatus = 4;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                        log_in.Invoice_num = DepositeId.ToString();
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();
                                        
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));

                                        //confirm api

                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
                                        commission.Exeucte();
                                    }
                                    //else
                                    //{
                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                    //    RequestStatus = 3;
                                    //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    //    //refund api

                                    //    api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId);

                                    //}

                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    log_in.Phone = Tele_code + "" + Tele_number;
                                }


                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                log_in.Phone = Tele_code + "" + Tele_number;

                            }
                        }

                        log_in.Customer_Code = "";
                        log_in.Customer_name = "";
                        log_in.Amount = Amount.ToString();
                        log_in.AddedMoney = added_money.ToString();
                        log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                        log_in.Mobile = Tele_code + Tele_number;
                        log_in.Phone = Tele_code + "" + Tele_number;

                        log_in.Tele_code = Tele_code;
                        log_in.Tele_number = Tele_number;
                        log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                        log_in.AddedTime = DateTime.Now.ToString();


                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                        log_in.AddedMoney = added_money.ToString();


                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                        log_in.Phone = Tele_code + "" + Tele_number;


                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                    log_in.Phone = Tele_code + "" + Tele_number;
                }
                //}
                //else
                //{
                //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                //    log_in.Code = "-203";
                //    log_in.Phone = Tele_code + "" + Tele_number;
                //    RequestStatus = 3;
                //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                //}


            }
            catch (System.Exception ex)
            {
                log_in.AddedMoney = added_money.ToString();
                log_in.Customer_Code = "";
                log_in.Amount = total_amount.ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Total_Amount = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                log_in.Phone = Tele_code + "" + Tele_number;
                log_in.AddedTime = DateTime.Now.ToString();

                log_in.Tele_code = Tele_code;
                log_in.Tele_number = Tele_number;
                log_in.totalWithAddedMoney = (decimal.Parse(total_amount.ToString()) + added_money).ToString();
                log_in.AddedTime = DateTime.Now.ToString();

                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertInvoiceNotPaid", "OrangeReseller", Tele_code + "" + Tele_number, total_amount, added_money, (decimal.Parse(total_amount) + added_money).ToString(), log_in.UserId, log_in.CenterID, ServId, DepositeId, ex.Message).ToString();
                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
            , LoginedUser.AccountID, log_in.UserId, Tele_code + Tele_number, total_amount, "OrangeRESELLER Api", DtMsg.Rows[0][1].ToString(), ex.Message.ToString(), "0"));

                RequestStatus = 3;


                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, Convert.ToInt32(LoginedUser.UserId));
            log_in.TransactionId = TransactionId;
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(log_in), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return log_in;

        }

        private string Link_egypt_Inq(string Tele_code, string Tele_number)
        {



            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

            int RequestID = 0;

            string msg = "";

            try
            {



                List<InqFields> InqFields = new List<InqFields>();
                InqFields Fields_ = new InqFields();
                Fields_.SFId = 1795;
                Fields_.Label = "";
                Fields_.Value = Tele_code + Tele_number;
                InqFields.Add(Fields_);

                //Fields_ = new InqFields();
                //Fields_.SFId = 92;
                //Fields_.Label = "رقم تليفون الخدمة";
                //Fields_.Value = Tele_number;
                //InqFields.Add(Fields_);




                khadamatyIntegration k = new khadamatyIntegration();
                k.inqFields = InqFields;
                k.senderTrans = RequestID.ToString();
                k.serviceId = 368;
                k.denominationId = DenominationId;
                msg = k.Inquiry();






            }
            catch (WebException ex)
            {




            }




            return msg;




        }

        private string Inquiry(string PhoneCode, string PhoneNumber)
        {

            try
            {

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var client = new WebClientEx();
                client.Timeout = int.Parse(PSC[1]);
                client.Encoding = Encoding.UTF8;
                //http://localhost:7001/OrangeDSL/bill/?requestID=123546&=02&phone=27470776&userName=1131160783poc&password=momkn123456
                var url = PSC[0] + "?requestID=1001" + "&telephoneCode=" + PhoneCode + "&phone=" + PhoneNumber + "&userName=" + PSC[2] + "&password=" + PSC[3];
                var content = client.DownloadString(url);
                js_file = content.ToString();
            }

            catch (WebException ex)
            {


                js_file = ex.Message;

            }

            return js_file;
        }

        private string Payment(string RequestID, string PhoneCode, string PhoneNumber, string TotalAmount)
        {
            string responseString = "", baseAddress = "";
            try
            {

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                baseAddress = PSC[0];

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);


                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        requestID = RequestID,
                        telephoneCode = PhoneCode,
                        phone = PhoneNumber,
                        amount = TotalAmount,
                        userName = PSC[2],
                        password = PSC[3]
                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();

                }
            }

            catch (Exception exp)
            {
                responseString = exp.Message;
            }
            return responseString;
        }

    }
}
