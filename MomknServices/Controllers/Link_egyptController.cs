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
    public class Link_egyptController : ApiController
    {
        Logging L = new Logging();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 22, DenominationId = 0, UserId = 0, ProviderServiceRequestID = 0;
        DataTable DtMsg;
        Linkdsl log_in = new Linkdsl();
        string[] PSC = new string[4];
        string js_file = "", Password;//
        Denomination D;
        DenominationServiceProvider DS;
        IAccountsApi api;
        bool isTimeout = false;
        public Link_egyptController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        [HttpGet]
        [Tokenization]
        public Linkdsl Link_egypt(/*String UserName, string Password, string CenterID,*/ string Tele_code, string Tele_number, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            ServId = 22;

            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    log_in.Phone = Tele_code + "" + Tele_number;

                }
                //else if (!(Tele_code + Tele_number).Equals("0237350375"))
                //{
                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                //}
                else
                {

                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                    //D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    //DenominationId = D.ID;
                    if (DenominationId != 0)
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;

                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Tele_code + Tele_number, null, DenominationId, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging("BillingAccount : " + Tele_code + Tele_number + "-DenominationID:" + DenominationId, ProviderServiceRequestID, 1);
                        L.Exeucte();

                        log_in = OrangeInquiry(Tele_code, Tele_number, ProviderServiceRequestID.ToString());
                        //js_file = Inquiry(Tele_code, Tele_number);

                        //js_file = "{\"ServiceId\":22,\"BillerStatus\":null,\"Amount\":285.00,\"BillRefNumber\":null,\"AsyncRqUID\":null,\"ExtraBillInfo\":null,\"Fees\":2.00,\"BillInfo\":[{\"Item\":\"BillStatus\",\"value\":\"BillUnpaid\"}],\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
                        //if (Validates.CheckJSON(js_file))
                        //{
                        //    JObject o = JObject.Parse(js_file);

                        if (log_in.Code == "200")
                        {
                            //log_in.Customer_Code = "";
                            //log_in.Customer_name = "";
                            //log_in.Amount = o["totalAmount"].ToString();


                            //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(log_in.Amount)).ToString();
                            //log_in.AddedMoney = added_money.ToString();
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                            //log_in.Mobile = Tele_code + Tele_number;
                            //log_in.Phone = Tele_code + Tele_number;

                            //log_in.Tele_code = Tele_code;
                            //log_in.Tele_number = Tele_number;
                            //log_in.Total_Amount = (decimal.Parse(log_in.Amount) + decimal.Parse(added_money)).ToString();
                            //log_in.totalWithAddedMoney = (decimal.Parse(log_in.Amount) + decimal.Parse(added_money)).ToString();
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                        }
                        else
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(log_in.Code), DS.ServiceProviderID, Language);
                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", log_in.Message);
                            //log_in.Phone = Tele_code + "" + Tele_number;
                        }
                        //}
                        //else
                        //{
                        //    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                        //    log_in.Phone = Tele_code + "" + Tele_number;
                        //}

                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                        //log_in.Phone = Tele_code + "" + Tele_number;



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
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();
            return log_in;

        }


        [HttpGet]
        [Tokenization]

        public Linkdsl Link_egypt(/*String UserName, string Password, string CenterID,*/ string Tele_code, string Tele_number, string total_amount, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(total_amount)).ToString();
            decimal added_money = 0;

            decimal Amount = 0;
            int DepositeId = 0;


            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1, ProviderServiceRequestID = 0;

            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                //DB_Fee.GetFees(DenominationId, decimal.Parse(total_amount), int.Parse(LoginedUser.AccountID), out added_money);
                // var feesModel = GetServicesFees(ServId, total_amount);
                added_money = 2.5M;// decimal.Parse(feesModel.Fees);
                if (DenominationId != 0)
                {
                    try
                    {
                        log_in.UserId = UserId.ToString();
                        log_in.CenterID = LoginedUser.AccountID;

                        decimal total_inv;
                        Amount = decimal.Parse(total_amount);
                        total_inv = Amount + added_money;

                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

                        if (Amount <= 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);

                            log_in.Phone = Tele_code + Tele_number;


                        }
                        else if (!Validates.CheckInteger(Tele_code + Tele_number))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                            log_in.Phone = Tele_code + Tele_number;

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

                                    ////Logging Client Request
                                    //L = new Logging("BillingAccount : " + Tele_code + Tele_number + "-DenominationID:" + DenominationId, ProviderServiceRequestID, 1);
                                    //L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, (float)Amount, Tele_code + Tele_number, LoginedUser.ChannelIdentifier);


                                    //hold api

                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));

                                    //Logging Provider Request
                                    //L = new Logging("NewRequestId : " + NewRequestId.ToString() + "-BillingAccount : " + Tele_code + Tele_number + "-Amount : " + Amount, ProviderServiceRequestID, 3);
                                    //L.Exeucte();

                                    //js_file = Payment(NewRequestId.ToString(), Tele_code, Tele_number, Amount.ToString());
                                    OrangePayment(Tele_code, Tele_number, NewRequestId.ToString(), total_amount);
                                    //Logging Provider Response
                                    //L = new Logging(js_file, ProviderServiceRequestID, 4);
                                    //L.Exeucte();

                                    if (!isTimeout)
                                    {
                                        //JObject o = JObject.Parse(js_file);
                                        if (log_in.Code == "200")
                                        {
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Linkdsl_egypt_sendMagic",
                                                                         Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                         added_money
                                                                         , 1,
                                                                        UserId, "", "", log_in.TransactionId));
                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                            log_in.Invoice_num = DepositeId.ToString();
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                          added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            //confirm api

                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(Amount));
                                            commission.Exeucte();
                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));

                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(log_in.Code), DS.ServiceProviderID, Language);
                                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", log_in.Message);
                                            //log_in.Phone = Tele_code + "" + Tele_number;
                                        }

                                        //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertInvoiceNotPaid", "LinkDSL", Tele_code + "" + Tele_number, Amount, added_money, total_inv, log_in.UserId, log_in.CenterID, ServId, DepositeId, log_in.Message).ToString();
                                    }
                                    //if (js_file.ToLower().Contains("timed out"))
                                    else
                                    {
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Linkdsl_egypt_sendMagic",
                                                                        Tele_code, Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                        added_money
                                                                        , 1,
                                                                       UserId, "", "", NewRequestId + "-" + Tele_code + Tele_number));
                                        RequestStatus = 4;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                                        log_in.Invoice_num = DepositeId.ToString();
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                     added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, DenominationId.ToString(), Convert.ToInt32(log_in.Invoice_num), "", false, NewRequestId).ToString();

                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        //confirm api

                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(Amount.ToString()));
                                        commission.Exeucte();
                                    }
                                    //else
                                    //{
                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                    //    RequestStatus = 3;
                                    //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    //    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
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
                        //log_in.Customer_Code = "";
                        //log_in.Customer_name = "";
                        //log_in.Amount = Amount.ToString();
                        //log_in.AddedMoney = added_money.ToString();
                        //log_in.Total_Amount = (Amount + added_money).ToString();
                        //log_in.Mobile = Tele_code + Tele_number;
                        //log_in.Phone = Tele_code + "" + Tele_number;
                        //log_in.Tele_code = Tele_code;
                        //log_in.Tele_number = Tele_number;
                        //log_in.totalWithAddedMoney = (Amount + added_money).ToString();
                        log_in.AddedTime = DateTime.Now.ToString();
                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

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
                log_in.Amount = Amount.ToString();
                log_in.AddedMoney = added_money.ToString();
                log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                log_in.Phone = Tele_code + "" + Tele_number;
                log_in.AddedTime = DateTime.Now.ToString();

                log_in.Tele_code = Tele_code;
                log_in.Tele_number = Tele_number;
                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                log_in.AddedTime = DateTime.Now.ToString();
                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                //refund api

                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertInvoiceNotPaid", "OrangeDSL", Tele_code + "" + Tele_number, Amount, added_money, log_in.Total_Amount, log_in.UserId, log_in.CenterID, ServId, DepositeId, DtMsg.Rows[0][1].ToString()).ToString();

                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
            , LoginedUser.AccountID, log_in.UserId, Tele_code + Tele_number, log_in.totalWithAddedMoney, "OrangeDSL Api", DtMsg.Rows[0][1].ToString(), ex.Message.ToString(), log_in.Request_id.ToString()));
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            log_in.Message = !string.IsNullOrEmpty(log_in.Message) ? log_in.Message : DtMsg.Rows[0][1].ToString();
            log_in.Code = !string.IsNullOrEmpty(log_in.Code) ? log_in.Code : DtMsg.Rows[0][0].ToString();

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


                msg = ex.Message;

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
                var url = PSC[0] + "?requestID=MOMKN" + ProviderServiceRequestID + "&telephoneCode=" + PhoneCode + "&phone=" + PhoneNumber + "&userName=" + PSC[2] + "&password=" + PSC[3];

                //Logging Provider Request
                Password = PSC[3];
                L = new Logging(PSC[0] + "?requestID=" + ProviderServiceRequestID + "&telephoneCode=" + PhoneCode + "&phone=" + PhoneNumber + "&userName=" + PSC[2] + "&password=" + Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length), ProviderServiceRequestID, 3);
                L.Exeucte();

                var content = client.DownloadString(url);
                js_file = content.ToString();
            }

            catch (WebException ex)
            {


                js_file = ex.Message;

            }

            //Logging Provider Response
            L = new Logging(js_file, ProviderServiceRequestID, 4);
            L.Exeucte();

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
                        requestID = "MOMKN" + RequestID,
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

        private Linkdsl send_invoice(string tele_code, string tele_number, string totalAmount)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/LinkBillPayment?Tele_code={0}&Tele_number={1}&totalAmount={2}", tele_code, tele_number, totalAmount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                //Logging Client Request
                L = new Logging("BillingAccount : " + tele_code + tele_number + "-DenominationID:" + DenominationId, ProviderServiceRequestID, ((int)LogTypeID.MyRequestPayment));
                L.Exeucte();

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();
                    log_in = new JavaScriptSerializer().Deserialize<Linkdsl>(response);
                }
            }

            catch (TimeoutException e)
            {
                isTimeout = true;
            }
            return log_in;
        }
        private Linkdsl Link_Inquiry_Result(string Tele_code, string Tele_number)
        {
            Linkdsl link = new Linkdsl();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/LinkBillInquiry?Tele_code={0}&Tele_number={1}", Tele_code, Tele_number);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    link = new JavaScriptSerializer().Deserialize<Linkdsl>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return link;
        }
        private FeesModel GetServicesFees(int servId, string amount)
        {
            FeesModel feesModel = new FeesModel();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/GetServicesFees?servId={0}&amount={1}", servId, amount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    feesModel = new JavaScriptSerializer().Deserialize<FeesModel>(response);
                }
            }
            catch
            {
                GetServicesFees(servId, amount);
            }
            return feesModel;
        }
        private Linkdsl OrangeInquiry(string Tele_code, string Tele_number, string requestId)
        {

            string action_result = "";
            int insertdId = 0;
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                string baseAddress = @"http://localhost:8100/api/Orange/OrangeADSLInquiry";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    var json = new JavaScriptSerializer().Serialize(new
                    {
                        externalTrxId = requestId,
                        landlineNumber = Tele_code + Tele_number
                    });
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var addedMoney = 2.5M;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    var orangeRes = new JavaScriptSerializer().Deserialize<OrangeInquiryADSLOutputDTO>(result);
                    orangeRes.totalDueAmount = (decimal.Parse(orangeRes.totalDueAmount) / 100).ToString();
                    log_in = new Linkdsl()
                    {
                        AddedMoney = "2.5",
                        Tele_number = Tele_number,
                        AddedTime = DateTime.Now.ToString(),
                        Amount = orangeRes.totalDueAmount,
                        Code = "200",
                        Customer_name = orangeRes.dslUsername,
                        Customer_Code = orangeRes.ucId,
                        Message = "success",
                        totalWithAddedMoney = (addedMoney + decimal.Parse(orangeRes.totalDueAmount)).ToString(),
                        Total_Amount = (addedMoney + decimal.Parse(orangeRes.totalDueAmount)).ToString(),
                        TransactionId = orangeRes.pgId,
                        Phone = orangeRes.fullLandline
                    };
                }
            }
            catch (Exception e)
            {
                action_result = e.Message + " " + DateTime.Now.ToString();
            }

            //Logging Provider Response
            L = new Logging(action_result, ProviderServiceRequestID, 4);
            L.Exeucte();
            return log_in;
        }

        private Linkdsl OrangePayment(string Tele_code, string Tele_number, string requestId, string totalAmount)
        {

            string action_result = "";
            int insertdId = 0;
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                string baseAddress = @"http://localhost:8100/api/Orange/OrangeADSLPayment";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;
                requestId = "1234" + requestId;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    var json = new JavaScriptSerializer().Serialize(new
                    {
                        externalTrxId = requestId,
                        landlineNumber = Tele_code + Tele_number,
                        adslInquiryPgId = "",
                        requestedAmount = Math.Round(decimal.Parse(totalAmount) * 100, 0).ToString()
                    });
                    streamWriter.Write(json);
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\orangeadsl.txt";
                    sb.Append(Environment.NewLine + "  UserId >> " + UserId + "  Request >> " + json);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                }

                HttpStatusCode statusCode;

                var addedMoney = 2.5M;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();

                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\orangeadsl.txt";
                    sb.Append(Environment.NewLine + "  Response >> " + result);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    var orangeRes = new JavaScriptSerializer().Deserialize<OrangePaymentADSLOutputDTO>(result);
                    log_in = new Linkdsl()
                    {
                        AddedMoney = "2.5",
                        Tele_number = Tele_number,
                        AddedTime = DateTime.Now.ToString(),
                        Amount = totalAmount,
                        Code = "200",
                        Customer_name = orangeRes.dslUsername,
                        Customer_Code = orangeRes.ucId,
                        Message = "عملية ناجحة",
                        totalWithAddedMoney = (addedMoney + decimal.Parse(totalAmount)).ToString(),
                        Total_Amount = (addedMoney + decimal.Parse(totalAmount)).ToString(),
                        TransactionId = orangeRes.pgId,
                        Mobile = Tele_code + Tele_number,
                        Phone = Tele_code + Tele_number
                    };
                }
            }
            catch (Exception e)
            {
                action_result = e.Message + " " + DateTime.Now.ToString();
            }

            //Logging Provider Response
            L = new Logging(action_result, ProviderServiceRequestID, 4);
            L.Exeucte();
            return log_in;
        }

    }
}
