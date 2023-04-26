using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using MomknServices.Classes;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.IntegerationLayer;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace MomknServices.Controllers
{
    public class BtechController : ApiController
    {
        Denomination D;
        DenominationServiceProvider DS;
        int ServId = 180, DenominationId = 0, UserId = 0;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataTable DtMsg;
        BtechInquiryRes BtechInquiry = new BtechInquiryRes();
        BtechPaymentRes BtechPayment = new BtechPaymentRes();
        IAccountsApi api;
        public BtechController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        class InquiryBTech
        {
            public string userId = "momkn";
            public string password = "hZ3BGBayXUCXsTnr";

            public string paymentCode { get; set; }
            public string transactionId { get; set; }
            public string billsCount { get; set; }

        }
        class PaymentBTech : InquiryBTech
        {
            public string billRefNumber { get; set; }
            public decimal amount { get; set; }
            public string fees { get; set; }
            public string asyncRqUID { get; set; }
            public string extraBillInfo { get; set; }

        }
        string[] PSC = new string[4];

        private int Return_Request_Id(int UserId, int ServId, string AccountNum, int TransationType, Single Amount = 0, int ReqId = 0, int BillsCount = 0)
        {
            int Req_Id = 0;
            if (Amount == 0 && ReqId == 0)
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddBTechLog", AccountNum, UserId, TransationType, BillsCount, 0, 0));
            }
            else
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddBTechLog", AccountNum, UserId, TransationType, BillsCount, Amount, ReqId));
            }

            return Req_Id;
        }

        private string send_invoice_direct(string PaymentCode, int RequestID, int BillsCount = 0)
        {
            string action_result = "";

            InquiryBTech IB = new InquiryBTech();
            Integeration.Instance.GetPSC(PSC, DenominationId);

            DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationId);
            DataRow[] dr = dt.Select("Name= 'userId'");
            IB.userId = (dr[0][1].ToString());
            dr = dt.Select("Name= 'password'");
            IB.password = (dr[0][1].ToString());
            //PSC[0] = "http://164.160.104.66:7001/btech/rest/service/";

            //khadamatyIntegration BTechIntegration = new khadamatyIntegration();
            //InqFields BTechPaymentCode = new InqFields();
            //InqFields BTechBillsCount = new InqFields();
            //List<InqFields> InqFields = new List<InqFields>();
            //if (BillsCount == 0)
            //{
            //    BTechIntegration.denominationId = DenominationId;
            //    BTechPaymentCode.SFId = 1448;
            //    BTechPaymentCode.Value = PaymentCode;
            //    InqFields.Add(BTechPaymentCode);

            //    BTechIntegration.serviceId = 308;
            //    BTechIntegration.inqFields = InqFields;

            //    action_result = BTechIntegration.Inquiry();

            //}
            //else
            //{

            //    BTechPaymentCode.SFId = 1453;
            //    BTechPaymentCode.Value = PaymentCode;
            //    BTechBillsCount.SFId = 1454;
            //    BTechBillsCount.Value = BillsCount.ToString();
            //    BTechIntegration.denominationId = DenominationId;
            //    InqFields.Add(BTechPaymentCode);
            //    InqFields.Add(BTechBillsCount);

            //    BTechIntegration.serviceId = 309;
            //    BTechIntegration.inqFields = InqFields;

            //    action_result = BTechIntegration.Inquiry();

            //}

            IB.transactionId = RequestID.ToString();
            IB.billsCount = BillsCount.ToString();
            IB.paymentCode = PaymentCode;


            //Connect Switch
            //PSC[2] = "momknKhadamatyServiceAdmin";
            //PSC[3] = "momknKhadamatyServiceAdminPass";
            action_result = IL_Middleware.Connect(IB, PSC, "inquiry", "Basic ");

            return action_result;

        }

        private string send_Payment_direct(string RequestId, string PaymentCode, decimal Amount, string BillRefNumber, decimal Fees, string AsyncRqUID, string ExtraBillInfo, int BillsCount = 0)
        {

            string action_result = "";
            PaymentBTech PB = new PaymentBTech();
            DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationId);
            DataRow[] dr = dt.Select("Name= 'userId'");
            PB.userId = (dr[0][1].ToString());
            dr = dt.Select("Name= 'password'");
            PB.password = (dr[0][1].ToString());
            PB.paymentCode = PaymentCode;
            PB.transactionId = RequestId.ToString();
            PB.amount = Amount;
            PB.billRefNumber = BillRefNumber;
            PB.billsCount = BillsCount.ToString();
            PB.asyncRqUID = AsyncRqUID;
            PB.extraBillInfo = ExtraBillInfo;
            PB.fees = Fees.ToString();

            //Connect Switch
            //PSC[2] = "momknKhadamatyServiceAdmin";
            //PSC[3] = "momknKhadamatyServiceAdminPass";
            action_result = IL_Middleware.Connect(PB, PSC, "payment", "Basic ");

            return action_result;

        }





        [HttpPost]
        [Tokenization]
        public BtechInquiryRes OneByOneInquiry([FromBody] BTechOneInquiryReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PaymentCode = model.PaymentCode;

            int RequestID = 0;
            string BillRefNumber = "";
            string AsyncRqUID = "";


            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);

                }

                else
                {

                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

                    if (DenominationId != 0)
                    {
                        RequestID = Return_Request_Id(UserId, ServId, PaymentCode, 19);
                        string msg = "";
                        //msg = send_invoice_direct(PaymentCode, RequestID);
                        BtechInquiry = OneInquiry(model);
                        DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", RequestID, msg);
                        if (BtechInquiry.Code != "200")
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
                }
            }
            catch (WebException ex)
            {

                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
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

            BtechInquiry.Code = !string.IsNullOrEmpty(BtechInquiry.Code) ? BtechInquiry.Code : DtMsg.Rows[0][0].ToString();
            BtechInquiry.Message = !string.IsNullOrEmpty(BtechInquiry.Message) ? BtechInquiry.Message : DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechInquiry.Code + "',Message='" + BtechInquiry.Message + "',Amount='" + Convert.ToSingle(BtechInquiry.Amount) + "' where Id='" + RequestID + "'");
            return BtechInquiry;
        }

        [HttpPost]
        [Tokenization]
        public BtechPaymentRes OneByOnePayment([FromBody] BTechOnePaymentReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PaymentCode = model.PaymentCode;
            string RequestId = model.RequestId;


            string count_trans = "0";
            int PaymentRequestID = 0;
            string ProviderResponse = "", BillRefNumber = "", AsyncRqUID = "", Fees = "", Amount = "", ExtraBillInfo = "", PaymentBillInfo = "";

            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;

            D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
            DenominationId = D.ID;
            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

            if (DenominationId != 0)
            {
                try
                {

                    try
                    {

                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                        }

                        else
                        {

                            count_trans = (DB.ExecuteScalar(ConnectionString2, "CountBtechTransaction", RequestId, 1).ToString());
                            if (count_trans == "0")
                            {
                                ProviderResponse = DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select ProviderResponse from Btech_Log where Id='" + Int32.Parse(RequestId) + "'and PaymentCode='" + PaymentCode + "'and CenterId='" + CenterID + "'").ToString();
                                if (!string.IsNullOrEmpty(ProviderResponse))
                                {
                                    JObject o = JObject.Parse(ProviderResponse);
                                    BillRefNumber = o["billRefNumber"].ToString();
                                    AsyncRqUID = o["asyncRqUID"].ToString();
                                    Fees = o["fees"].ToString();
                                    Amount = o["amount"].ToString();
                                    ExtraBillInfo = o["extraBillInfo"].ToString();
                                }
                                PaymentRequestID = Return_Request_Id(UserId, ServId, PaymentCode, 1, Single.Parse(Amount), Int32.Parse(RequestId));

                                if (decimal.Parse(Amount) < 1)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MaxValue, D.MaxValue, D.Interval);
                                }
                                else
                                {
                                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                                    decimal total_inv;
                                    total_inv = decimal.Parse(Amount) + decimal.Parse(Fees);
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Single.Parse(Amount), PaymentCode, LoginedUser.ChannelIdentifier);

                                        string msg = "";
                                        //msg = send_Payment_direct(PaymentRequestID.ToString() + "b", PaymentCode, decimal.Parse(Amount), BillRefNumber, decimal.Parse(Fees), AsyncRqUID, ExtraBillInfo);
                                        //msg = " {\"ServiceId\":308,\"KHDTransId\":30110961,\"SenderTransId\":null,\"Consumer\":null,\"PaymentStatus\":\"Success.\",\"Amount\":736.0,\"NetAmount\":736.0,\"Fields\":[{\"SFId\":1448,\"Label\":null,\"Value\":\"3739790\"},{\"SFId\":1451,\"Label\":\"Status\",\"Value\":\"200:Success.\"},{\"SFId\":1450,\"Label\":\"FPTN\",\"Value\":\"b47abb16-dfd6-499b-b29c-889e0575b37f\"},{\"SFId\":1449,\"Label\":\"FCRN\",\"Value\":\"4582817171\"},{\"SFId\":1452,\"Label\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\"}],\"Fees\":0.0,\"ServiceCount\":0,\"Balance\":9769.396,\"Reciept\":{\"InvoiceId\":30110961,\"ServiceId\":308,\"PmtType\":null,\"ServiceName\":\"دفع فاتورة\",\"ProviderId\":136,\"ProviderName\":\"بي تك                                             \",\"Categoryid\":0,\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":736.0,\"Fees\":0.00,\"AddedTime\":\"2020-09-10T12:45:03.233\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"عند البطئ فى الشبكات قد يستغرق تنفيذ العملية 24 ساعة\",\"TotalAmount\":736.00,\"Date\":\"2020/9/10\",\"Time\":\"12:45\",\"Fields\":[{\"SFId\":1448,\"FieldName\":\"رقم الفاتورة\",\"Value\":\"3739790\",\"Rank\":0,\"FieldType\":3},{\"SFId\":1449,\"FieldName\":\"FCRN\",\"Value\":\"4582817171\",\"Rank\":0,\"FieldType\":1},{\"SFId\":1452,\"FieldName\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\",\"Rank\":0,\"FieldType\":1}]},\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
                                        BtechPayment = OnePayment(model);
                                        DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", PaymentRequestID, msg);
                                        if (BtechPayment.Code == "200")
                                        {
                                            //JObject o = JObject.Parse(msg);
                                            if (true)
                                            {
                                                //PaymentBillInfo = ExtraBillInfo;
                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                //BtechPayment.CustomerDataList = GetData.GetListOfCustomerData(PaymentBillInfo);
                                                //BtechPayment.PaymentCode = PaymentCode;
                                                //BtechPayment.CustomerData = PaymentBillInfo;
                                                //BtechPayment.AddedMoney = Fees;
                                                //BtechPayment.TotalAmount = total_inv.ToString();
                                                //BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = UserId.ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);

                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_send]", PaymentRequestID, Amount, UserId, PaymentCode, Fees, BtechPayment.CustomerData)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                 decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId);

                                                BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                            }
                                            else
                                            {

                                                DtMsg = DB_MessageMapping.GetMessage(-1, DS.ServiceProviderID, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                            }
                                        }
                                        else
                                        {
                                            if (msg.Contains("timed out"))
                                            {
                                                RequestStatus = 4;


                                                BtechPayment.PaymentCode = PaymentCode;

                                                BtechPayment.AddedMoney = Fees;
                                                BtechPayment.TotalAmount = total_inv.ToString();
                                                BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = UserId.ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);

                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_send]", PaymentRequestID, Amount, UserId, PaymentCode, Fees, BtechPayment.CustomerData)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                 decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId);
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveAccount, 0, model.Language);

                                                RequestStatus = 3;
                                                api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId);

                                            }
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);

                                    }
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            }
                        }
                    }
                    catch (WebException ex)
                    {

                        RequestStatus = 3;
                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                     decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId).ToString();
                        if (ex.Response != null)
                        {
                            using (WebResponse response = ex.Response)
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                        }


                    }

                }
                catch (SqlException sqlex)
                {
                    RequestStatus = 3;
                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                    if (sqlex.Message.Contains("Cannot insert duplicate key"))
                    {
                        DataTable DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);

                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                }
            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

            }
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            BtechPayment.TransactionId = TransactionId;
            BtechPayment.Message = DtMsg.Rows[0][1].ToString();
            BtechPayment.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechPayment.Code + "',Message='" + BtechPayment.Message + "',InvId='" + BtechPayment.InvoiceNum + "' where Id='" + PaymentRequestID + "'");
            BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(CenterID)).ToString();
            return BtechPayment;

        }



        [HttpPost]
        [Tokenization]
        public BtechInquiryRes BTechInquiry([FromBody] BTechInquiryReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PaymentCode = model.PaymentCode;
            string BillsCount = model.BillsCount;


            //string added_money;
            //DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

            //DB_Fee.GetFees(DenominationId, decimal.Parse(model.Amount), int.Parse(CenterID), out added_money);

            int RequestID = 0;
            string BillRefNumber = "";
            string AsyncRqUID = "";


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
                    D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    DenominationId = D.ID;
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

                    if (DenominationId != 0)
                    {



                        RequestID = Return_Request_Id(UserId, ServId, PaymentCode, 19, 0, 0, int.Parse(BillsCount));


                        string msg = "";
                        msg = send_invoice_direct(PaymentCode, RequestID, int.Parse(BillsCount));
                        //msg = "{\"ServiceId\":308,\"BillerStatus\":\"BillUnpaid\",\"Amount\":729.00,\"BillRefNumber\":\"ac2b1e73-97eb-4d84-a6fe-343ce58f6808\",\"AsyncRqUID\":\"6ec09e8b-5cb1-40dd-8189-10bf78e84d31\",\"ExtraBillInfo\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699,00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\",\"Fees\":7.00,\"BillInfo\":[],\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";


                        DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", RequestID, msg);
                        //DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Btech_Log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (Validates.CheckJSON(msg))
                            {
                                JObject o = JObject.Parse(msg);
                                if (true)
                                {

                                    BtechInquiry.Amount = o["amount"].ToString();
                                    BtechInquiry.BillerStatus = "BillUnpaid";
                                    BtechInquiry.BillInfo = o["extraBillInfo"].ToString();
                                    BtechInquiry.AddedMoney = o["fees"].ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    BtechInquiry.InquiryId = RequestID.ToString();
                                    BillRefNumber = o["billRefNumber"].ToString();
                                    AsyncRqUID = o["asyncRqUID"].ToString();
                                    BtechInquiry.TotalAmount = (decimal.Parse(o["amount"].ToString()) + decimal.Parse(o["fees"].ToString())).ToString();

                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);

                                }
                            }
                            else
                                // DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(msg), DS.ServiceProviderID, model.Language);
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                }
            }
            catch (WebException ex)
            {


                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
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

            BtechInquiry.Message = DtMsg.Rows[0][1].ToString();
            BtechInquiry.Code = DtMsg.Rows[0][0].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechInquiry.Code + "',Message='" + BtechInquiry.Message + "',Amount='" + Convert.ToSingle(BtechInquiry.Amount) + "' where Id='" + RequestID + "'");

            return BtechInquiry;

        }


        [HttpPost]
        [Tokenization]
        public BtechPaymentRes BTechPayment([FromBody] BTechPaymentReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string PaymentCode = model.PaymentCode;
            string BillsCount = model.BillsCount;
            string RequestId = model.RequestId;



            string count_trans = "0";
            int PaymentRequestID = 0;
            string ProviderResponse = "", BillRefNumber = "", AsyncRqUID = "", Fees = "", Amount = "", ExtraBillInfo = "", PaymentBillInfo = "";


            int NewRequestId = 0;
            string TransactionId = "";

            int RequestStatus = 1;



            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                    count_trans = (DB.ExecuteScalar(ConnectionString2, "CountBtechTransaction", RequestId, 1).ToString());
                    if (count_trans == "0")
                    {

                        ProviderResponse = DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select ProviderResponse from Btech_Log where Id='" + Int32.Parse(RequestId) + "' and PaymentCode='" + PaymentCode + "' and CenterId='" + CenterID + "' and BillsCount='" + BillsCount + "'").ToString();
                        if (!string.IsNullOrEmpty(ProviderResponse))
                        {
                            JObject o = JObject.Parse(ProviderResponse);
                            BillRefNumber = o["billRefNumber"].ToString();
                            AsyncRqUID = o["asyncRqUID"].ToString();
                            Fees = o["fees"].ToString();
                            Amount = o["amount"].ToString();
                            ExtraBillInfo = o["extraBillInfo"].ToString();
                            D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
                            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                            DenominationId = D.ID;
                            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

                        }
                        if (DenominationId != 0)
                        {
                            try
                            {

                                PaymentRequestID = Return_Request_Id(Convert.ToInt32(LoginedUser.UserId), ServId, PaymentCode, 1, Single.Parse(Amount), Int32.Parse(RequestId), int.Parse(BillsCount));

                                if (decimal.Parse(Amount) < 1)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                }
                                else
                                {
                                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                                    decimal total_inv;
                                    total_inv = decimal.Parse(Amount) + decimal.Parse(Fees);
                                    if (total_inv <= cBalance)
                                    {
                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Single.Parse(Amount), PaymentCode, LoginedUser.ChannelIdentifier);
                                        string msg = "";

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));

                                        msg = send_Payment_direct(PaymentRequestID.ToString() + "b", PaymentCode, decimal.Parse(Amount), BillRefNumber, decimal.Parse(Fees), AsyncRqUID, ExtraBillInfo, int.Parse(BillsCount));
                                        //msg = " {\"ServiceId\":308,\"KHDTransId\":30110961,\"SenderTransId\":null,\"Consumer\":null,\"PaymentStatus\":\"Success.\",\"Amount\":736.0,\"NetAmount\":736.0,\"Fields\":[{\"SFId\":1448,\"Label\":null,\"Value\":\"3739790\"},{\"SFId\":1451,\"Label\":\"Status\",\"Value\":\"200:Success.\"},{\"SFId\":1450,\"Label\":\"FPTN\",\"Value\":\"b47abb16-dfd6-499b-b29c-889e0575b37f\"},{\"SFId\":1449,\"Label\":\"FCRN\",\"Value\":\"4582817171\"},{\"SFId\":1452,\"Label\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\"}],\"Fees\":0.0,\"ServiceCount\":0,\"Balance\":9769.396,\"Reciept\":{\"InvoiceId\":30110961,\"ServiceId\":308,\"PmtType\":null,\"ServiceName\":\"دفع فاتورة\",\"ProviderId\":136,\"ProviderName\":\"بي تك                                             \",\"Categoryid\":0,\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":736.0,\"Fees\":0.00,\"AddedTime\":\"2020-09-10T12:45:03.233\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"عند البطئ فى الشبكات قد يستغرق تنفيذ العملية 24 ساعة\",\"TotalAmount\":736.00,\"Date\":\"2020/9/10\",\"Time\":\"12:45\",\"Fields\":[{\"SFId\":1448,\"FieldName\":\"رقم الفاتورة\",\"Value\":\"3739790\",\"Rank\":0,\"FieldType\":3},{\"SFId\":1449,\"FieldName\":\"FCRN\",\"Value\":\"4582817171\",\"Rank\":0,\"FieldType\":1},{\"SFId\":1452,\"FieldName\":\"ExtraBillInfo\",\"Value\":\"اسم العميل:مارينا تيموثاوس فايق عدلى ;قيمة القسط: 699.00ج  تاريخ الإستحقاق: 2020/8/28;قيمة الغرامه: 30ج عدد الأقساط المتبقيه: 8;كود الطلب:6544-461508\",\"Rank\":0,\"FieldType\":1}]},\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
                                        DB.ExecuteNonQuery(ConnectionString2, "[UpdateBtech_log]", PaymentRequestID, msg);
                                        if (Validates.CheckJSON(msg))
                                        {
                                            JObject o = JObject.Parse(msg);
                                            if (true)
                                            {
                                                PaymentBillInfo = ExtraBillInfo;
                                                RequestStatus = 2;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                BtechPayment.PaymentCode = PaymentCode;
                                                BtechPayment.CustomerData = PaymentBillInfo;
                                                BtechPayment.CustomerDataList = GetData.GetListOfCustomerData(PaymentBillInfo);
                                                BtechPayment.AddedMoney = Fees;
                                                BtechPayment.TotalAmount = total_inv.ToString();
                                                BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = LoginedUser.UserId.ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_send]", PaymentRequestID, Amount, LoginedUser.UserId, PaymentCode, Fees, BtechPayment.CustomerData)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                Convert.ToDecimal(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId).ToString();

                                                BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();
                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ProviderError, DS.ServiceProviderID, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                            }
                                        }
                                        else
                                        {
                                            if (msg.Contains("timed out"))
                                            {
                                                RequestStatus = 4;


                                                BtechPayment.PaymentCode = PaymentCode;

                                                BtechPayment.AddedMoney = Fees;
                                                BtechPayment.TotalAmount = total_inv.ToString();
                                                BtechPayment.Amount = Amount.ToString();
                                                BtechPayment.AddedTime = DateTime.Now.ToString();
                                                BtechPayment.CenterID = CenterID;
                                                BtechPayment.UserId = UserId.ToString();
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                                BtechPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[BTech_send]", PaymentRequestID, Amount, UserId, PaymentCode, Fees, BtechPayment.CustomerData)).ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
                                                                Convert.ToDecimal(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(BtechPayment.InvoiceNum), "", false, NewRequestId).ToString();
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Convert.ToDecimal(Amount));
                                                commission.Exeucte();

                                            }
                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                                    }
                                }
                            }
                            catch (SqlException sqlex)
                            {
                                RequestStatus = 3;
                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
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
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                    }
                }
            }
            catch (WebException ex)
            {

                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
                if (ex.Response != null)
                {
                    using (WebResponse response = ex.Response)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

            }

            BtechPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(CenterID)).ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            BtechPayment.Message = DtMsg.Rows[0][1].ToString();
            BtechPayment.Code = DtMsg.Rows[0][0].ToString();
            BtechPayment.TransactionId = TransactionId;
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [Btech_Log] set Code='" + BtechPayment.Code + "',Message='" + BtechPayment.Message + "',InvId='" + BtechPayment.InvoiceNum + "' where Id='" + PaymentRequestID + "'");
            return BtechPayment;

        }

        private BtechInquiryRes OneInquiry(BTechOneInquiryReq model)
        {
            BtechInquiryRes inquiryRes = new BtechInquiryRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8600/api/Momken/BTechOneByOneInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    inquiryRes = new JavaScriptSerializer().Deserialize<BtechInquiryRes>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryRes;
        }

        private BtechPaymentRes OnePayment(BTechOnePaymentReq model)
        {
            BtechPaymentRes paymentRes = new BtechPaymentRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8600/api/Momken/BTechOneByOneInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    paymentRes = new JavaScriptSerializer().Deserialize<BtechPaymentRes>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return paymentRes;
        }

    }
}
