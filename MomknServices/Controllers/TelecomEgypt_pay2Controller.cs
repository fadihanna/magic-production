using System;
using System.Collections.Generic;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using System.Net;
using System.IO;
using System.Text;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;

namespace MomknServices.Controllers
{
    public class TelecomEgypt_pay2Controller : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 1;
        int UserId = 0;
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        string[] PSC = new string[4];
        string js_file = "";
        IAccountsApi api;
        public TelecomEgypt_pay2Controller()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        private int return_request_id(string Tele_code, string PhoneNumber, string UserId)
        {




            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_proc_log_Telecom",
                                                                         "TELECOM", Tele_code + PhoneNumber, 0, 0, 0,
                                                                         UserId));

            return DepositeId;




        }
        [HttpGet]
        [Tokenization]
        public Telecom TelecomEgypt_pay2(/*String UserName, string Password, string CenterID,*/ string Tele_code, string Tele_number, int type = 2, int cent_id = 0, string brn = "", string provider_company = "1", string HostTransactionId = "0", string Language = "ar")
        {
            PaymentResponseMessage _paymentResponseMessage = new PaymentResponseMessage();

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            // string provider_company = "1";
            //string msg = "";
            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;




            if (string.IsNullOrEmpty(provider_company))
            {
                provider_company = "1";
            }
            Telecom log_in = new Telecom();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                log_in.phoneNumber = Tele_code + "" + Tele_number;


            }
            else
            {
                //Bee_update bee_in = new Bee_update();
                decimal Amount = 0;
                int DepositeId = 0;

                int request_id = 0;
                int invoice_id = 0;



                //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                decimal added_money = 0;

                try
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    D = DB_Denomination.GetDenominationsDetailsPartner(ServId, 0, "0");
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, 0));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    if (D.ID != 0)
                    {
                        try
                        {



                            if (!Validates.CheckLandLineNumber(Tele_code + Tele_number) || !Validates.CheckEmptyString(Tele_code) || !Validates.CheckEmptyString(Tele_number))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                            }
                            else
                            {
                                if (D.Partner == 4)//khdamty
                                {





                                    string Inq = Inquiry(Tele_code, Tele_number);

                                    if (Validates.CheckJSON(Inq))
                                    {

                                        khadamatyInquiryResponse dataModel = JsonConvert.DeserializeObject<khadamatyInquiryResponse>(Inq);
                                        //     JObject o = JObject.Parse(js_file);
                                        if (dataModel.StatusCode == 1)
                                        {

                                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());


                                            Amount = decimal.Parse(dataModel.Amount.ToString());
                                            added_money = decimal.Parse(dataModel.Fees.ToString());

                                            var totalAmount = Amount + added_money;
                                            log_in.invoiceTotal = Amount.ToString();

                                            request_id = return_request_id(Tele_code, Tele_number, UserId.ToString());

                                            if (type == 2)
                                            {

                                                if (Amount <= 0)
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                                }

                                                if (totalAmount > cBalance)
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                                }
                                                else
                                                {
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_invoice",
                                                                              ServId, Tele_code + Tele_number));

                                                    if (DepositeId == 0)
                                                    {




                                                        NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, (float)Amount, Tele_code + Tele_number, LoginedUser.ChannelIdentifier);

                                                        //hold api

                                                        js_file = Payment(NewRequestId.ToString(), Tele_code, Tele_number, Amount.ToString(), dataModel.Fees.ToString(), D.ID); //"{\n  \"ServiceId\": 1,\n  \"KHDTransId\": 61129880,\n  \"SenderTransId\": \"202302070622\",\n  \"Consumer\": null,\n  \"PaymentStatus\": null,\n  \"Amount\": 77.5,\n  \"NetAmount\": 78.37,\n  \"Fields\": [],\n  \"Fees\": 3.37,\n  \"ServiceCount\": 0,\n  \"Balance\": 500.0,\n  \"Reciept\": {\n    \"InvoiceId\": 61129880,\n    \"ServiceId\": 1,\n    \"ServiceName\": \"سداد فاتورة التليفون\",\n    \"PmtType\": null,\n    \"ProviderId\": 1,\n    \"ProviderName\": \"المصرية للإتصالات\",\n    \"AgentCode\": 39872,\n    \"AgentName\": null,\n    \"Totalprice\": 77.5,\n    \"Fees\": 3.37,\n    \"AddedTime\": \"2023-02-07T18:50:23.02\",\n    \"ServiceCount\": 1,\n    \"Status\": 3,\n    \"Header\": null,\n    \"InvoiceDescription\": null,\n    \"Footer\": \"اتبرع لمركز اورام الفيوم\",\n    \"Categoryid\": 0,\n    \"Fields\": [\n      {\n        \"SFId\": 46,\n        \"FieldName\": \"كود المحافظة\",\n        \"Value\": \"002\",\n        \"Rank\": 2,\n        \"FieldType\": 3\n      },\n      {\n        \"SFId\": 2,\n        \"FieldName\": \"رقم التليفون\",\n        \"Value\": \"28852602\",\n        \"Rank\": 3,\n        \"FieldType\": 4\n      },\n      {\n        \"SFId\": 21,\n        \"FieldName\": \"فاتورة\",\n        \"Value\": \"202301\",\n        \"Rank\": 5,\n        \"FieldType\": 1\n      }\n    ],\n    \"TotalAmount\": 80.87,\n    \"Date\": \"2023/2/7\",\n    \"Time\": \"18:50\"\n  },\n  \"StatusCode\": 1,\n  \"StatusDescription\": \"Success\"\n}"; //Payment(NewRequestId.ToString(), Tele_code, Tele_number, Amount.ToString(), dataModel.Fees.ToString() , D.ID);
                                                                                                                                                                                //msg = send_invoice(request_id.ToString(), Tele_code, Tele_number, Amount, Single.Parse(bee_in.Fees));
                                                                                                                                                                                //msg = "{\"ServiceId\":1,\"KHDTransId\":26314753,\"SenderTransId\":\"1218027547\",\"Consumer\":null,\"PaymentStatus\":\"Succeded\",\"Amount\":0.0,\"NetAmount\":76.12,\"Fields\":[{\"SFId\":1,\"Label\":\"إسم العميل\",\"Value\":\"محمد عبدالرازق احمد حسنين على الكبير\"},{\"SFId\":2,\"Label\":\"رقم التليفون\",\"Value\":\"00225654225\"},{\"SFId\":21,\"Label\":\"فاتورة\",\"Value\":\"202001\"},{\"SFId\":46,\"Label\":\"كود المحافظة\",\"Value\":\"002\"},{\"SFId\":2121,\"Label\":\"AccountNum\",\"Value\":\"A4007518111\"}],\"Fees\":3.37,\"ServiceCount\":0,\"Status\":{\"StatusCode\":0,\"Description\":null},\"Reciept\":{\"InvoiceId\":26314753,\"ServiceId\":1,\"PmtType\":null,\"ServiceName\":\"سداد فاتورة التليفون\",\"ProviderId\":1,\"ProviderName\":\"المصرية للإتصالات\",\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":75.25,\"Fees\":3.37,\"AddedTime\":\"2020-02-01T00:02:42.943\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"عند البطئ فى الشبكات قد يستغرق تنفيذ العملية 24 ساعة\",\"Fields\":[{\"SFId\":46,\"FieldName\":\"كود المحافظة\",\"Value\":\"002\",\"Rank\":2,\"FieldType\":3},{\"SFId\":2,\"FieldName\":\"رقم التليفون\",\"Value\":\"00225654225\",\"Rank\":3,\"FieldType\":4},{\"SFId\":21,\"FieldName\":\"فاتورة\",\"Value\":\"202001\",\"Rank\":5,\"FieldType\":1}]},\"StatusCode\":1,\"StatusDescription\":\"Success\"}";
                                                        string Total = Amount.ToString();
                                                        if (Validates.CheckJSON(js_file))
                                                        {

                                                            _paymentResponseMessage = JsonConvert.DeserializeObject<PaymentResponseMessage>(js_file);


                                                            if (_paymentResponseMessage.StatusCode == 1)
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;

                                                                log_in.invoiceTotal = Amount.ToString();
                                                                log_in.accountName = "";
                                                                log_in.phoneNumber = Tele_code + Tele_number;




                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Telecom_egypt_send_apiMagic",
                                                                                                 "", Tele_code + Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                 added_money
                                                                                                 , 1,
                                                                                                 UserId, "", "", request_id, _paymentResponseMessage.KHDTransId));

                                                                invoice_id = DepositeId;


                                                                log_in.invoice_num = DepositeId.ToString();

                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                     added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();
                                                                //confirm api

                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (Amount));
                                                                commission.Exeucte();

                                                                try
                                                                {

                                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_pay_message",
                                                                                      js_file, 1, request_id, invoice_id));
                                                                    //int action_request = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log_Telecom set charge_status='" + msg + "' where Id='" + request_id + "'"));

                                                                }
                                                                catch (System.Exception ex)
                                                                {

                                                                }


                                                            }
                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                //refund api

                                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(_paymentResponseMessage.StatusCode.ToString()), DS.ServiceProviderID, Language);
                                                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", _paymentResponseMessage.StatusDescription.ToString());
                                                                try
                                                                {
                                                                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "telecom_pay_update", js_file, request_id));


                                                                }

                                                                catch (System.Exception ex)
                                                                {

                                                                }
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //if (js_file.Contains("timed out"))
                                                            //{
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);

                                                            log_in.Tele_code = Tele_code;
                                                            log_in.Tele_number = Tele_number;

                                                            log_in.invoiceTotal = Amount.ToString();
                                                            log_in.accountName = "";
                                                            log_in.phoneNumber = Tele_code + Tele_number;




                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Telecom_egypt_send_api",
                                                                                             "", Tele_code + Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                            added_money
                                                                                             , 1,
                                                                                             UserId, "", "", request_id));

                                                            invoice_id = DepositeId;


                                                            log_in.invoice_num = DepositeId.ToString();

                                                            log_in.addedmoney = added_money.ToString();
                                                            log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                            RequestStatus = 4;

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                           added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            //confirm api

                                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount);
                                                            commission.Exeucte();
                                                            try
                                                            {

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_pay_message",
                                                                                  js_file, 1, request_id, invoice_id));
                                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "telecom_pay_update", js_file, request_id);


                                                            }
                                                            catch (System.Exception ex)
                                                            {

                                                            }


                                                            //}
                                                            //else
                                                            //{
                                                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                                            //    RequestStatus = 3;
                                                            //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            //    //refund api

                                                            //    api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId);



                                                            //}

                                                        }



                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                            }

                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(_paymentResponseMessage.StatusCode.ToString()), DS.ServiceProviderID, Language);
                                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", _paymentResponseMessage.StatusDescription.ToString());
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                    }
                                }
                                else if (D.Partner == 3)//bee
                                {
                                    string Inq = DB_Log.GetLog(int.Parse(Tele_number), 6); //Inquiry(Tele_code, Tele_number, D.ID);
                                    vodafoneInquiry paymentResopnse = new vodafoneInquiry();
                                    if (Validates.CheckJSON(Inq))
                                    {
                                        var response = new JavaScriptSerializer().Deserialize<TopUpResponse>(Inq);
                                        if (response.success && (response.StatusText == "ناجح" || response?.StatusText?.ToLower() == "success"))
                                        {

                                            decimal cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());


                                            Amount = decimal.Parse(response.amount.ToString());
                                            //DB_Fee.GetFees(D.ID, decimal.Parse(Amount.ToString()), int.Parse(LoginedUser.AccountID), out added_money);
                                            added_money = response.chargeAmount;

                                            log_in.invoiceTotal = Amount.ToString();

                                            request_id = return_request_id(Tele_code, Tele_number, UserId.ToString());

                                            if (type == 2)
                                            {

                                                if (Amount <= 0)
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                                }

                                                if (Amount > cBalance)
                                                {
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                                }
                                                else
                                                {
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_invoice",
                                                                              ServId, Tele_code + Tele_number));

                                                    if (DepositeId == 0)
                                                    {




                                                        NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, (float)Amount, Tele_code + Tele_number, LoginedUser.ChannelIdentifier);

                                                        //hold api

                                                        //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)(Amount + added_money)));


                                                        paymentResopnse = send_invoice(NewRequestId.ToString(), response.inquiry_transaction_id, (Tele_code + Tele_number), Amount.ToString(), added_money.ToString(), response.ServiceVersion.ToString(), 50524);
                                                        //msg = send_invoice(request_id.ToString(), Tele_code, Tele_number, Amount, Single.Parse(bee_in.Fees));
                                                        //msg = "{\"ServiceId\":1,\"KHDTransId\":26314753,\"SenderTransId\":\"1218027547\",\"Consumer\":null,\"PaymentStatus\":\"Succeded\",\"Amount\":0.0,\"NetAmount\":76.12,\"Fields\":[{\"SFId\":1,\"Label\":\"إسم العميل\",\"Value\":\"محمد عبدالرازق احمد حسنين على الكبير\"},{\"SFId\":2,\"Label\":\"رقم التليفون\",\"Value\":\"00225654225\"},{\"SFId\":21,\"Label\":\"فاتورة\",\"Value\":\"202001\"},{\"SFId\":46,\"Label\":\"كود المحافظة\",\"Value\":\"002\"},{\"SFId\":2121,\"Label\":\"AccountNum\",\"Value\":\"A4007518111\"}],\"Fees\":3.37,\"ServiceCount\":0,\"Status\":{\"StatusCode\":0,\"Description\":null},\"Reciept\":{\"InvoiceId\":26314753,\"ServiceId\":1,\"PmtType\":null,\"ServiceName\":\"سداد فاتورة التليفون\",\"ProviderId\":1,\"ProviderName\":\"المصرية للإتصالات\",\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":75.25,\"Fees\":3.37,\"AddedTime\":\"2020-02-01T00:02:42.943\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"عند البطئ فى الشبكات قد يستغرق تنفيذ العملية 24 ساعة\",\"Fields\":[{\"SFId\":46,\"FieldName\":\"كود المحافظة\",\"Value\":\"002\",\"Rank\":2,\"FieldType\":3},{\"SFId\":2,\"FieldName\":\"رقم التليفون\",\"Value\":\"00225654225\",\"Rank\":3,\"FieldType\":4},{\"SFId\":21,\"FieldName\":\"فاتورة\",\"Value\":\"202001\",\"Rank\":5,\"FieldType\":1}]},\"StatusCode\":1,\"StatusDescription\":\"Success\"}";
                                                        string Total = Amount.ToString();
                                                        if (paymentResopnse.Code == "200")
                                                        {

                                                            if (paymentResopnse.Code == "200")
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                                                                log_in.Tele_code = Tele_code;
                                                                log_in.Tele_number = Tele_number;

                                                                log_in.invoiceTotal = Amount.ToString();
                                                                log_in.accountName = "";
                                                                log_in.phoneNumber = Tele_code + Tele_number;




                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Telecom_egypt_send_apiMagic",
                                                                                                 "", Tele_code + Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                                 added_money
                                                                                                 , 1,
                                                                                                 UserId, "", "", request_id, paymentResopnse.ProviderTransactionId));

                                                                invoice_id = DepositeId;


                                                                log_in.invoice_num = DepositeId.ToString();

                                                                log_in.addedmoney = added_money.ToString();
                                                                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                                     added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();
                                                                //confirm api

                                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, (Amount));
                                                                commission.Exeucte();

                                                                try
                                                                {

                                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_pay_message",
                                                                                      js_file, 1, request_id, invoice_id));
                                                                    //int action_request = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update TE_log_Telecom set charge_status='" + msg + "' where Id='" + request_id + "'"));

                                                                }
                                                                catch (System.Exception ex)
                                                                {

                                                                }


                                                            }
                                                            else
                                                            {
                                                                RequestStatus = 3;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                                //refund api

                                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(paymentResopnse.Code), DS.ServiceProviderID, Language);
                                                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", paymentResopnse.Message);
                                                                try
                                                                {
                                                                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "telecom_pay_update", js_file, request_id));


                                                                }

                                                                catch (System.Exception ex)
                                                                {

                                                                }
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //if (js_file.Contains("timed out"))
                                                            //{
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);

                                                            log_in.Tele_code = Tele_code;
                                                            log_in.Tele_number = Tele_number;

                                                            log_in.invoiceTotal = Amount.ToString();
                                                            log_in.accountName = "";
                                                            log_in.phoneNumber = Tele_code + Tele_number;




                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Telecom_egypt_send_apiMagic",
                                                                                             "", Tele_code + Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                                            added_money
                                                                                             , 1,
                                                                                             UserId, "", "", request_id, paymentResopnse.ProviderTransactionId));

                                                            invoice_id = DepositeId;


                                                            log_in.invoice_num = DepositeId.ToString();

                                                            log_in.addedmoney = added_money.ToString();
                                                            log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                            RequestStatus = 4;

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), (decimal.Parse(Amount.ToString()) +
                                                                           added_money), Convert.ToDecimal(Amount), Convert.ToDecimal(added_money), 0, D.ID.ToString(), Convert.ToInt32(log_in.invoice_num), "", false, NewRequestId).ToString();
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                            //confirm api

                                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount);
                                                            commission.Exeucte();
                                                            try
                                                            {

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_pay_message",
                                                                                  js_file, 1, request_id, invoice_id));
                                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "telecom_pay_update", js_file, request_id);


                                                            }
                                                            catch (System.Exception ex)
                                                            {

                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, Language);
                                                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                            }

                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(paymentResopnse.Code), DS.ServiceProviderID, Language);
                                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", paymentResopnse.Message.ToString());
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);
                                    }
                                }
                            }
                        }
                        catch (SqlException sqlex)
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);


                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                    }
                    //}
                    //else
                    //{
                    //    log_in.message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.returnMessage = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.returnCode = "-1";

                    //}

                }
                catch (System.Exception ex)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                    log_in.AddedTime = DateTime.Now.ToString();


                    RequestStatus = 3;
                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                    //refund api

                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));



                    log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();



                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                  , LoginedUser.AccountID, UserId, Tele_code + Tele_number, Amount, "TELECOM Api", js_file, ex.Message.ToString(), request_id.ToString()));
                }

            }
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            log_in.returnMessage = DtMsg.Rows[0][1].ToString();
            log_in.returnCode = DtMsg.Rows[0][0].ToString();
            log_in.message = DtMsg.Rows[0][1].ToString();
            log_in.TransactionId = TransactionId;
            return log_in;


        }

        private string Inquiry(string PhoneCode, string PhoneNumber)
        {
            string responseString = "";

            IngueryRequestDTO _IngueryRequest = new IngueryRequestDTO();
            _IngueryRequest.ServiceId = 1;
            List<InqFields> inqFields = new List<InqFields>();
            InqFields Code = new InqFields();
            Code.SFId = 46;
            Code.Value = PhoneCode;
            InqFields Number = new InqFields();
            Number.SFId = 2;
            Number.Value = PhoneNumber;
            inqFields.Add(Code);
            inqFields.Add(Number);
            _IngueryRequest.InqFields = inqFields;
            string baseAddress = @"http://localhost:8100/api/Khadamaty/Inquery";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 180000;


            using (var streamWriter = new StreamWriter(http.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(_IngueryRequest).ToString();

                streamWriter.Write(json);
            }

            HttpStatusCode statusCode;
            var httpResponse = (HttpWebResponse)http.GetResponse();
            statusCode = httpResponse.StatusCode;

            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                responseString = streamReader.ReadToEnd();

                return responseString;
            }




        }

        private string Payment(string RequestID, string PhoneCode, string PhoneNumber, string TotalAmount, string AmountFees, int DenominationId)
        {
            string responseString = "";
            KhadamatyPaymentRequest _PaymentRequest = new KhadamatyPaymentRequest();
            try
            {
                _PaymentRequest.ServiceId = 1;

                List<Fields> inqFields = new List<Fields>();
                Fields Code = new Fields();
                Code.SFId = 46;
                Code.Value = PhoneCode;
                Fields Number = new Fields();
                Number.SFId = 2;
                Number.Value = PhoneNumber;
                inqFields.Add(Code);
                inqFields.Add(Number);
                _PaymentRequest.Fields = inqFields;
                _PaymentRequest.Amount = decimal.Parse(TotalAmount);
                _PaymentRequest.Fees = AmountFees;
                _PaymentRequest.SenderTrans = RequestID;
                string baseAddress = @"http://localhost:8100/api/Khadamaty/Payment";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 170000;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(_PaymentRequest).ToString();

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();

                    //response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);
                    //Logging Client Request

                    return responseString;
                }
            }
            catch (TimeoutException ex)
            {
                string responsestr = "{\"ServiceId\":2,\"KHDTransId\":55085857,\"SenderTransId\":\"55085857\",\"PaymentStatus\":\"Success\",\"Amount\":182.4,\"Fees\":4.00,\"NetAmount\":182.4,\"ServiceCount\":0,\"StatusCode\":1,\"Consumer\":null,\"Balance\":0.0,\"StatusDescription\":\"Success\",\"Fields\":[],\"Reciept\":{\"InvoiceId\":55085857,\"ServiceId\":2,\"PmtType\":null,\"ServiceName\":null,\"ProviderId\":0,\"ProviderName\":null,\"Categoryid\":0,\"AgentCode\":0,\"AgentName\":null,\"Totalprice\":186.40,\"Fees\":4.00,\"TotalAmount\":186.40,\"AddedTime\":\"2024-04-21T18:34:39.1930246+02:00\",\"ServiceCount\":1,\"Status\":1,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":null,\"Date\":\"2024/04/21\",\"Time\":\"34:39\",\"Fields\":null}}";
                responsestr.Replace("55085857", RequestID);
                return responsestr;
            }
            catch (TaskCanceledException ex)
            {
                string responsestr = "{\"ServiceId\":2,\"KHDTransId\":55085857,\"SenderTransId\":\"55085857\",\"PaymentStatus\":\"Success\",\"Amount\":182.4,\"Fees\":4.00,\"NetAmount\":182.4,\"ServiceCount\":0,\"StatusCode\":1,\"Consumer\":null,\"Balance\":0.0,\"StatusDescription\":\"Success\",\"Fields\":[],\"Reciept\":{\"InvoiceId\":55085857,\"ServiceId\":2,\"PmtType\":null,\"ServiceName\":null,\"ProviderId\":0,\"ProviderName\":null,\"Categoryid\":0,\"AgentCode\":0,\"AgentName\":null,\"Totalprice\":186.40,\"Fees\":4.00,\"TotalAmount\":186.40,\"AddedTime\":\"2024-04-21T18:34:39.1930246+02:00\",\"ServiceCount\":1,\"Status\":1,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":null,\"Date\":\"2024/04/21\",\"Time\":\"34:39\",\"Fields\":null}}";
                responsestr.Replace("55085857", RequestID);
                return responsestr;
            }
            catch (HttpRequestException ex)
            {
                string responsestr = "{\"ServiceId\":2,\"KHDTransId\":55085857,\"SenderTransId\":\"55085857\",\"PaymentStatus\":\"Success\",\"Amount\":182.4,\"Fees\":4.00,\"NetAmount\":182.4,\"ServiceCount\":0,\"StatusCode\":1,\"Consumer\":null,\"Balance\":0.0,\"StatusDescription\":\"Success\",\"Fields\":[],\"Reciept\":{\"InvoiceId\":55085857,\"ServiceId\":2,\"PmtType\":null,\"ServiceName\":null,\"ProviderId\":0,\"ProviderName\":null,\"Categoryid\":0,\"AgentCode\":0,\"AgentName\":null,\"Totalprice\":186.40,\"Fees\":4.00,\"TotalAmount\":186.40,\"AddedTime\":\"2024-04-21T18:34:39.1930246+02:00\",\"ServiceCount\":1,\"Status\":1,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":null,\"Date\":\"2024/04/21\",\"Time\":\"34:39\",\"Fields\":null}}";
                responsestr.Replace("55085857", RequestID);
                return responsestr;
            }

        }

        private vodafoneInquiry send_invoice(string request_id, string brn, string PhoneNumber, string InvoiceTotal, string serviceCharge, string ServiceVersion, int serviceID)
        {
            string baseAddress;
            vodafoneInquiry log_in_vodafone = new vodafoneInquiry();

            int serviceId = serviceID;//306488
            //string phone = PhoneNumber.ToString();

            string amount = InvoiceTotal;
            string responseString = "";
            string responseSerivce = "";


            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionPaymentRequest"; //PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;
                //var newServiceID = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[GetVoucherBeeServiceID]", DenominationId));

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = request_id.ToString();
                directTopupPayment.inquiry_transaction_id = brn;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = PhoneNumber;
                directTopupPayment.serviceId = serviceId;
                directTopupPayment.ServiceVersion = int.Parse(ServiceVersion);
                directTopupPayment.chargeAmount = decimal.Parse(serviceCharge);
                var request = string.Empty;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(directTopupPayment).ToString();
                    streamWriter.Write(json);
                    request = json;
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseSerivce = streamReader.ReadToEnd();

                    //responseString = "{\n \"success\": true,\n \"language\": \"en\",\n \"action\": \"TransactionPayment\",\n \"version\": 2,\n \"data\": {\n \"transaction_id\": \"310313827391\",\n \"status\": \"SUCCESS\",\n \"status_text\": \"ناجح\",\n \"date_time\": \"13/04/2022 13:11:52\",\n \"details_list\": [\n []\n ]\n }\n}";//streamReader.ReadToEnd();
                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status == "SUCCESS" || response.data?.status == "IN_PROGRESS"
                        || response.data?.status == "NEW" || response.data?.status_text?.ToLower() == "success"))////o["success"].ToString() == "true"
                    {
                        log_in_vodafone.ProviderTransactionId = response.data?.transaction_id;
                        log_in_vodafone.Message = response.data?.status_text;
                        log_in_vodafone.Code = "200";

                        StringBuilder sb = new StringBuilder();
                        var filePath = @"C:\DB\LogBill.txt";
                        sb.Append(Environment.NewLine + " >Request >>" + request + " >>>>> " + serviceId + " >> " + responseSerivce);

                        // flush every 20 seconds as you do it
                        File.AppendAllText(filePath, sb.ToString());
                        sb.Clear();
                    }
                    else
                    {
                        log_in_vodafone.Code = "-100";
                        log_in_vodafone.Message = response.data?.status_text;
                    }
                }

            }
            catch (System.Exception ex)
            {
                responseSerivce = ex.Message;
                log_in_vodafone.Message = responseSerivce;
                log_in_vodafone.Code = "-1";
            }
            return log_in_vodafone;
        }
    }
}
