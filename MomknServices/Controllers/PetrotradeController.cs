using System;
using System.Collections.Generic;
using System.Net;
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
using MomknServices.IntegerationLayer;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using MomknServices.Classes.DAO;
using System.Diagnostics;
using System.IO;

namespace MomknServices.Controllers
{
    public class PetrotradeController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataTable DtMsg;
        DenominationServiceProvider DS;
        int ServId = 179, DenominationId = 0, UserId = 0;
        Denomination D;
        PetrotradeInquiryModel PetrotradeIniquiry = new PetrotradeInquiryModel();
        PetrotradeModel PetrotradePayment = new PetrotradeModel();

        Logging L = new Logging();
        string Token = "";
        ProviderResponse PR = new ProviderResponse();

        IAccountsApi api;
        public PetrotradeController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        class InquiryPetrotrade
        {
            public string userId = "momkn";
            public string password = "hZ3BGBayXUCXsTnr";
            public string transactionId { get; set; }
            public string mobileNo { get; set; }

            public string registerNo { get; set; }


        }
        class PaymentPetrotrade : InquiryPetrotrade
        {
            public string billRefNumber { get; set; }
            public decimal amount { get; set; }

            public string fees { get; set; }
            public string asyncRqUID { get; set; }
            public string extraBillInfo { get; set; }

        }
        string[] PSC = new string[4];

        private int Return_Request_Id(int UserId, string CenterId, string RegNo, string MobNo, int transactions_types_id, int? RequestIdInquiry)
        {
            int Req_Id = 0;

            Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertPetrotrade_log", UserId, CenterId, DateTime.Now, RegNo, transactions_types_id, ServId, MobNo, RequestIdInquiry));


            return Req_Id;
        }


        //[HttpPost]
        //[Tokenization]
        //public PetrotradeInquiryModel PetrotradeInq([FromBody] PetrotradeInq model)
        //{
        //    UserData LoginedUser = new Models.UserData();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    UserId = Convert.ToInt32(LoginedUser.UserId);
        //    string UserName = LoginedUser.UserName;
        //    //string Password = model.Password;
        //    string CenterID = LoginedUser.AccountID;
        //    string RegisterNo = model.RegisterNo;
        //    string MobileNo = model.MobileNo;



        //    int RequestID = 0;

        //    string Amount = "";

        //    try
        //    {

        //        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

        //        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
        //        }

        //        //if (!RegisterNo.Equals("0104161604051800") && !MobileNo.Equals("01228870718"))
        //        //{
        //        //    PetrotradeIniquiry.Message = "الرقم غير صحيح";

        //        //    PetrotradeIniquiry.Code = "-203";



        //        //}
        //        else
        //        {

        //            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
        //            //{

        //            DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
        //            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
        //            if (DenominationId != 0)
        //            {

        //                RequestID = Return_Request_Id(UserId, CenterID, RegisterNo, MobileNo, 19, null);


        //                string msg = "";


        //                InquiryPetrotrade IP = new InquiryPetrotrade();
        //                Integeration.Instance.GetPSC(PSC, DenominationId);

        //                DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationId);
        //                DataRow[] dr = dt.Select("Name= 'userId'");
        //                IP.userId = (dr[0][1].ToString());
        //                dr = dt.Select("Name= 'password'");
        //                IP.password = (dr[0][1].ToString());

        //                IP.transactionId = RequestID.ToString();
        //                IP.mobileNo = MobileNo;
        //                IP.registerNo = RegisterNo;

        //                //PSC[0] = "http://164.160.104.66:7001/petrotrade/rest/service/";
        //                //Connect Switch
        //                msg = IL_Middleware.Connect(IP, PSC, "inquiry", "Basic ");

        //                //List<InqFields> InqFields = new List<InqFields>();
        //                //InqFields Fields_ = new InqFields();
        //                //Fields_.SFId = 1897;
        //                //Fields_.Label = "الرقم التعريفي للعميل";
        //                //Fields_.Value = RegisterNo;
        //                //InqFields.Add(Fields_);

        //                //Fields_ = new InqFields();
        //                //Fields_.SFId = 1898;
        //                //Fields_.Label = "رقم المحمول";
        //                //Fields_.Value = MobileNo;
        //                //InqFields.Add(Fields_);


        //                //khadamatyIntegration k = new khadamatyIntegration();
        //                //k.inqFields = InqFields;
        //                //k.senderTrans = RequestID.ToString();
        //                //k.serviceId = 387;
        //                //k.denominationId = DenominationId;
        //                //msg = k.Inquiry();


        //                //msg = "  {\"ServiceId\":387,\"BillerStatus\":\"BillUnpaid\",\"Amount\":253.00,\"BillRefNumber\":\"57859a28-fd7f-428d-813e-d25ecf1a3272\",\"AsyncRqUID\":\"4ac7d16f-1590-43a5-865f-44e37978646a\",\"ExtraBillInfo\":\"اسم العميل : حنان إبراهيم مبروك;اجمالى الفواتير من شهر : 06-2019الى شهر : 10-2019;عدد الفواتير : 5\",\"Fees\":5.00,\"BillInfo\":[],\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
        //                //msg = "{\"ServiceId\":387,\"BillerStatus\":null,\"Amount\":24.0,\"BillRefNumber\":null,\"AsyncRqUID\":\"b38b3124-bba2-48c2-bb07-f3b6f781f671\",\"ExtraBillInfo\":null,\"Fees\":1.70,\"BillInfo\":[{\"Item\":\"إسم العميل\",\"value\":\"أيمن محمد ثابت\"},{\"Item\":\"تاريخ البدايه\",\"value\":\"202101\"},{\"Item\":\"تاريخ النهايه\",\"value\":\"202102\"},{\"Item\":\"الفواتير المستحقة\",\"value\":2}],\"StatusCode\":1,\"StatusDescription\":\"Success\"}";

        //                //msg = Inquiry(RequestID.ToString(),RegisterNo, MobileNo);


        //                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Petrotrade_log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

        //                if (!string.IsNullOrEmpty(msg))
        //                {
        //                    if (Validates.CheckJSON(msg))
        //                    {
        //                        JObject o = JObject.Parse(msg);

        //                        if (true)
        //                        {
        //                            //String[] strlist = o["ExtraBillInfo"].ToString().Split(';');
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
        //                            List<Data> BillInfo = new JavaScriptSerializer().Deserialize<List<Data>>(o["billInfo"].ToString());
        //                            PetrotradeIniquiry.BillerStatus = "UnPaid";
        //                            Amount = o["amount"].ToString();
        //                            PetrotradeIniquiry.Total_Amount = o["amount"].ToString();
        //                            PetrotradeIniquiry.Ref_Info = o["billRefNumber"].ToString();
        //                            PetrotradeIniquiry.EPay_Bill_Record_ID = o["asyncRqUID"].ToString();
        //                            PetrotradeIniquiry.ExtraBillInfo = o["extraBillInfo"].ToString();
        //                            PetrotradeIniquiry.Fees = o["fees"].ToString();
        //                            decimal added_money = 0;
        //                            //DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Amount)).ToString();
        //                            DB_Fee.GetFees(DenominationId, decimal.Parse(Amount), int.Parse(LoginedUser.AccountID), out added_money);
        //                            PetrotradeIniquiry.AddedMoney = added_money.ToString();
        //                            PetrotradeIniquiry.TotalWithAddedMoney = decimal.Parse(o["amount"].ToString()) + decimal.Parse(o["fees"].ToString()) + added_money + "";
        //                            PetrotradeIniquiry.BillInfo = BillInfo;
        //                        }
        //                        else
        //                        {

        //                            //if (o["StatusCode"].ToString() == "2003")
        //                            //    DtMsg.Rows[0][1] = o["BillerStatus"].ToString();
        //                            //else

        //                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
        //                        DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(msg), DS.ServiceProviderID, model.Language);
        //                    }
        //                }
        //                else
        //                {
        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

        //                }
        //            }

        //            else
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
        //            }
        //            //}

        //            //else
        //            //{
        //            //    PetrotradeIniquiry.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
        //            //    PetrotradeIniquiry.Code = "-203";

        //            //}
        //        }
        //    }
        //    catch (WebException ex)
        //    {


        //        if (ex.Response != null)
        //        {
        //            using (WebResponse response = ex.Response)
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
        //            }
        //        }
        //        else
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

        //        }


        //    }
        //    PetrotradeIniquiry.RequestId = RequestID.ToString();
        //    PetrotradeIniquiry.Message = DtMsg.Rows[0][1].ToString();
        //    PetrotradeIniquiry.Code = DtMsg.Rows[0][0].ToString();
        //    if (PetrotradeIniquiry.Code == "200")
        //        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Petrotrade_log set Code='" + PetrotradeIniquiry.Code + "',Message='" + PetrotradeIniquiry.Message + "',Amount='" + Amount + "' where Id='" + RequestID + "'");
        //    else
        //        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Petrotrade_log set Code='" + PetrotradeIniquiry.Code + "',Message='" + PetrotradeIniquiry.Message + "' where Id='" + RequestID + "'");
        //    return PetrotradeIniquiry;










        //}


        //[HttpPost]
        //[Tokenization]

        //public PetrotradeModel PetrotradePay([FromBody] PetrotradePay model)
        //{
        //    UserData LoginedUser = new Models.UserData();
        //    PaymentPetrotrade PP = new PaymentPetrotrade();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    UserId = Convert.ToInt32(LoginedUser.UserId);

        //    string UserName = LoginedUser.UserName;
        //    //string Password = model.Password;
        //    string CenterID = LoginedUser.AccountID;
        //    int InqRequestID = int.Parse(model.RequestId);


        //    string count_trans = "0";
        //    int RequestID = 0;
        //    List<Data> BillInfo = null;
        //    string MobileNo = "", RegisterNo = "", ProviderResponse = "", BillRefNumber = "", AsyncRqUID = "", ExtraBillInfo = "", FCRN = "";
        //    decimal Fees = 0, total_inv = 0, cBalance = 0;

        //    int NewRequestId = 0;
        //    string TransactionId = "";
        //    decimal Amount = 0;
        //    int RequestStatus = 1;




        //    try
        //    {

        //        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

        //        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
        //        }
        //        else
        //        {

        //            D = DB_Denomination.GetDenominationsDetails(ServId, 0, "0");
        //            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
        //            DenominationId = D.ID;
        //            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));

        //            if (DenominationId != 0)
        //            {
        //                try
        //                {


        //                    //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();


        //                    count_trans = (DB.ExecuteScalar(ConnectionString2, "CountPetrotradeTransaction", InqRequestID, 1).ToString());
        //                    if (count_trans == "0")
        //                    {
        //                        myDataSet = DB.ExecuteDataset(ConnectionString2, "get_Petrotrade_log", InqRequestID, CenterID);
        //                        RegisterNo = Convert.ToString(myDataSet.Tables[0].Rows[0]["RegisterNo"]);
        //                        Amount = Convert.ToDecimal(myDataSet.Tables[0].Rows[0]["Amount"]);
        //                        MobileNo = Convert.ToString(myDataSet.Tables[0].Rows[0]["Mobile"]);
        //                        ProviderResponse = Convert.ToString(myDataSet.Tables[0].Rows[0]["ProviderResponse"]);
        //                        if (!string.IsNullOrEmpty(ProviderResponse))
        //                        {
        //                            JObject o = JObject.Parse(ProviderResponse);
        //                            BillRefNumber = o["billRefNumber"].ToString();
        //                            AsyncRqUID = o["asyncRqUID"].ToString();
        //                            ExtraBillInfo = o["extraBillInfo"].ToString();
        //                            BillInfo = new JavaScriptSerializer().Deserialize<List<Data>>(o["billInfo"].ToString());
        //                            decimal added_money = 0;
        //                           //DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Amount)).ToString();
        //                            DB_Fee.GetFees(DenominationId, Amount, int.Parse(LoginedUser.AccountID), out added_money);
        //                            Fees = decimal.Parse(o["fees"].ToString()) + added_money;
        //                            PP.fees = o["fees"].ToString();
        //                        }

        //                        RequestID = Return_Request_Id(UserId, CenterID, RegisterNo, MobileNo, 1, InqRequestID);

        //                        if (Amount < 1)
        //                        {
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
        //                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
        //                            RequestStatus = 3;
        //                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

        //                        }
        //                        else
        //                        {
        //                            cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

        //                            total_inv = Amount + Fees;
        //                            if (total_inv <= cBalance)
        //                            {
        //                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount), RegisterNo, LoginedUser.ChannelIdentifier);
        //                                string msg = "";
        //                                api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));

        //                                Integeration.Instance.GetPSC(PSC, DenominationId);

        //                                DataTable dt = Integeration.Instance.GetPSC(PSC, DenominationId);
        //                                DataRow[] dr = dt.Select("Name= 'userId'");
        //                                PP.userId = (dr[0][1].ToString());
        //                                dr = dt.Select("Name= 'password'");
        //                                PP.password = (dr[0][1].ToString());

        //                                PP.transactionId = RequestID.ToString() + "p";
        //                                PP.mobileNo = MobileNo;
        //                                PP.registerNo = RegisterNo;
        //                                PP.amount =(Amount);
        //                                PP.asyncRqUID = AsyncRqUID;
        //                                PP.billRefNumber = BillRefNumber;
        //                                PP.extraBillInfo = ExtraBillInfo;
        //                                if (PP.billRefNumber == "")
        //                                    PP.billRefNumber = "null";

        //                                if (PP.extraBillInfo == "")
        //                                    PP.extraBillInfo = "null";

        //                                msg = IL_Middleware.Connect(PP, PSC, "payment", "Basic ");
        //                                //List<InqFields> InqFields = new List<InqFields>();
        //                                //InqFields Fields_ = new InqFields();
        //                                //Fields_.SFId = 1897;
        //                                //Fields_.Label = "الرقم التعريفي للعميل";
        //                                //Fields_.Value = RegisterNo;
        //                                //InqFields.Add(Fields_);

        //                                //Fields_ = new InqFields();
        //                                //Fields_.SFId = 1898;
        //                                //Fields_.Label = "رقم المحمول";
        //                                //Fields_.Value = MobileNo;
        //                                //InqFields.Add(Fields_);


        //                                //khadamatyIntegration k = new khadamatyIntegration();
        //                                //k.khadamatyIntegrationPay(decimal.Parse(Amount), Fees, null, BillRefNumber, AsyncRqUID, ExtraBillInfo, 387, InqFields, RequestID.ToString() + "p", 1, DenominationId);

        //                                //msg = k.Payment();
        //                                //msg = "  {\"ServiceId\":387,\"KHDTransId\":24987230,\"SenderTransId\":null,\"Consumer\":null,\"PaymentStatus\":\"Success.\",\"Amount\":258.0,\"NetAmount\":258.0,\"Fields\":[{\"SFId\":1897,\"Label\":null,\"Value\":\"0104161604051800\"},{\"SFId\":1898,\"Label\":null,\"Value\":\"01228870718\"},{\"SFId\":1901,\"Label\":\"Status\",\"Value\":\"200:Success.\"},{\"SFId\":1900,\"Label\":\"FPTN\",\"Value\":\"e694ab17-3fa9-40df-8ebe-bb4438703b33\"},{\"SFId\":1899,\"Label\":\"FCRN\",\"Value\":\"3598761423\"},{\"SFId\":1902,\"Label\":\"ExtraBillInfo\",\"Value\":\"اسم العميل : حنان إبراهيم مبروك;اجمالى الفواتير من شهر : 06-2019الى شهر : 10-2019;عدد الفواتير : 5\"}],\"Fees\":0.0,\"ServiceCount\":0,\"Status\":{\"StatusCode\":0,\"Description\":null},\"Reciept\":{\"InvoiceId\":24987230,\"ServiceId\":387,\"ServiceName\":\"دفع فاتورة بتروتريد\",\"ProviderId\":176,\"ProviderName\":\"بتروتريد\",\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":258.0,\"Fees\":0.00,\"AddedTime\":\"2019-10-28T16:34:17.647\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"اتبرع بزكاة مالك مع بيت الزكاة بالأزهر الشريف\",\"Fields\":[{\"SFId\":1897,\"FieldName\":\"الرقم التعريفي للعميل\",\"Value\":\"0104161604051800\",\"Rank\":0},{\"SFId\":1898,\"FieldName\":\"رقم المحمول\",\"Value\":\"01228870718\",\"Rank\":0},{\"SFId\":1899,\"FieldName\":\"FCRN\",\"Value\":\"3598761423\",\"Rank\":0},{\"SFId\":1902,\"FieldName\":\"ExtraBillInfo\",\"Value\":\"اسم العميل : حنان إبراهيم مبروك;اجمالى الفواتير من شهر : 06-2019الى شهر : 10-2019;عدد الفواتير : 5\",\"Rank\":0}]},\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";

        //                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Petrotrade_log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");

        //                                if (Validates.CheckJSON(msg))
        //                                {
        //                                    JObject o = JObject.Parse(msg);
        //                                    if (true)
        //                                    {

        //                                        //List<InqFields> Fieldlst = new JavaScriptSerializer().Deserialize<List<InqFields>>(o["Fields"].ToString());


        //                                        //foreach (var item in Fieldlst)
        //                                        //{
        //                                        //    if (item.SFId == 1899)
        //                                        //    {
        //                                        //        FCRN = item.Value;
        //                                        //        break;
        //                                        //    }
        //                                        //}
        //                                        FCRN = o["providerTransactionId"].ToString();
        //                                        PetrotradePayment.AddedMoney = Fees.ToString();
        //                                        PetrotradePayment.TotalWithAddedMoney = total_inv.ToString();
        //                                        PetrotradePayment.AddedTime = DateTime.Now.ToString();
        //                                        PetrotradePayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
        //                                        PetrotradePayment.Total_Amount = Amount.ToString();
        //                                        PetrotradePayment.AccountName = BillInfo[0].Value;
        //                                        PetrotradePayment.FCRN = FCRN;
        //                                        PetrotradePayment.BillInfo = BillInfo;
        //                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
        //                                        PetrotradePayment.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Petrotrade_send", RequestID, Amount, UserId, MobileNo, RegisterNo, BillInfo[0].Value.ToString(), FCRN, Fees)).ToString();
        //                                        RequestStatus = 2;
        //                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (Amount +
        //                                                             Fees), Amount, Fees, 0, DenominationId.ToString(), Convert.ToInt32(PetrotradePayment.Invoice_num), "", false, NewRequestId).ToString();
        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
        //                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Amount);
        //                                        commission.Exeucte();
        //                                    }
        //                                    else
        //                                    {
        //                                        //if (o["StatusCode"].ToString() == "2003")
        //                                        //{
        //                                        //    DtMsg.Rows[0][1] = o["BillerStatus"].ToString();
        //                                        //    DtMsg.Rows[0][0] = "-201";

        //                                        //    RequestStatus = 3;
        //                                        //    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        //}
        //                                        //else
        //                                        //{

        //                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);

        //                                        RequestStatus = 3;
        //                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        // }
        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));

        //                                        //RequestStatus = 3;
        //                                        //DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                    }

        //                                }
        //                                else
        //                                {
        //                                    if (msg.Contains("timed out"))
        //                                    {
        //                                        PetrotradePayment.AddedMoney = Fees.ToString();
        //                                        PetrotradePayment.TotalWithAddedMoney = total_inv.ToString();
        //                                        PetrotradePayment.AddedTime = DateTime.Now.ToString();
        //                                        PetrotradePayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
        //                                        PetrotradePayment.Total_Amount = Amount.ToString();
        //                                        PetrotradePayment.AccountName = ExtraBillInfo;
        //                                        PetrotradePayment.FCRN = FCRN;
        //                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
        //                                        PetrotradePayment.Invoice_num = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Petrotrade_send", RequestID, Amount, UserId, MobileNo, RegisterNo, ExtraBillInfo, FCRN, Fees)).ToString();
        //                                        RequestStatus = 4;

        //                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
        //                                                         Fees), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(PetrotradePayment.Invoice_num), "", false, NewRequestId).ToString();
        //                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(CenterID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
        //                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), DenominationId, Amount);
        //                                        commission.Exeucte();
        //                                    }
        //                                    else
        //                                    {
        //                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
        //                                        RequestStatus = 3;
        //                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
        //                                    }
        //                                }
        //                            }
        //                            else
        //                            {
        //                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);

        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
        //                        DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
        //                    }
        //                }
        //                catch (SqlException sqlex)
        //                {
        //                    if (sqlex.Message.Contains("Cannot insert duplicate key"))

        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
        //                    else
        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

        //                }
        //            }
        //            else
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

        //            }
        //            //}
        //            //else
        //            //{
        //            //    PetrotradePayment.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
        //            //    PetrotradePayment.Code = "-203";
        //            //    RequestStatus = 3;
        //            //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

        //            //}
        //        }
        //    }
        //    catch (WebException ex)
        //    {
        //        RequestStatus = 3;
        //        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
        //        if (ex.Response != null)
        //        {
        //            using (WebResponse response = ex.Response)
        //            {

        //                DtMsg = DB_MessageMapping.GetMessage(int.Parse(GetData.GetCode(ex.Message).ToString()), DS.ServiceProviderID, model.Language);

        //            }
        //        }
        //        else
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
        //        }


        //    }

        //    PetrotradePayment.Message = DtMsg.Rows[0][1].ToString();
        //    PetrotradePayment.Code = DtMsg.Rows[0][0].ToString();
        //    PetrotradePayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
        //    if (PetrotradePayment.Code == "200")
        //        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Petrotrade_log set Code='" + PetrotradePayment.Code + "',Message='" + PetrotradePayment.Message + "',Amount='" + Amount + "',InvId='" + PetrotradePayment.Invoice_num + "' where Id='" + RequestID + "'");
        //    else
        //        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Petrotrade_log set Code='" + PetrotradePayment.Code + "',Message='" + PetrotradePayment.Message + "' where Id='" + RequestID + "'");
        //    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
        //    PetrotradePayment.TransactionId = TransactionId;
        //    return PetrotradePayment;

        //}

        [HttpPost]
        [Tokenization]
        public PetrotradeInquiryModel PetrotradeInq([FromBody] PetrotradeInq model)
        {
            int ProviderServiceRequestID = 0;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string RegisterNo = model.RegisterNo;
            string MobileNo = model.MobileNo;
            //SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();




            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                //else if (DB_PendingRequest.GetPendingRequestStatus(RegisterNo, 712, 1) > 0)
                //{
                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PreviousRequestUnderProcess, 0, model.Language);


                //}

                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, "0"));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);

                    //Denomination D = DB_Denomination.GetDenominationsDetails(712);
                    //DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                    if (DenominationId != 0)
                    {

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.RegisterNo, null, DenominationId, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + DenominationId + "-BillingAccount:" + model.RegisterNo, ProviderServiceRequestID, 1);
                        L.Exeucte();




                        //Integeration.Instance.GetPSC(PSC, D.ID);

                        //Remove
                        //PSC[0] = "http://10.90.3.108:8087/momknswitch/api/v1.0/";
                        //PSC[1] = "40000";
                        //PSC[2] = "BackendP@ssw0rd";
                        //PSC[3] = "backend";

                        //PSC[3] = IL_Middleware.GetToken(D.ID);

                        //if (D.ServiceID == 86 || D.ServiceID == 87 || D.ServiceID == 84 || D.ServiceID == 85)
                        //    PSC[0] = "http://10.90.3.192:8087/momknswitch/api/v1.0/";
                        //Logging Provider Request
                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        //Token = DB_SwitchToken.GetSwitchToken();
                        //if (!string.IsNullOrEmpty(Token))
                        //    PSC[3] = Token;
                        //else
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);


                        //SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        //SIR.billingAccount = model.RegisterNo;
                        //SIR.requestId = ProviderServiceRequestID.ToString();
                        //SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        Petrotrade_Inquiry_Result(model, ProviderServiceRequestID);




                        ////Logging Provider Request
                        //L = new Logging(JsonConvert.SerializeObject(model) + ":" + "http://localhost:8300/api/MomkenGas/PetrotradeInquiry", ProviderServiceRequestID, 3);
                        //L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        //PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + D.ID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        //L = new Logging(JsonConvert.SerializeObject(PetrotradeIniquiry), ProviderServiceRequestID, LogTypeID);
                        //L.Exeucte();

                        //if (PR.Code == 401)
                        //{
                        //    Integeration.Instance.GetPSC(PSC, D.ID);
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        //    PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + D.ID + "/inquiry", "Bearer ", "en");
                        //    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //    //Logging Provider Response
                        //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        //    L.Exeucte();
                        //}
                        if (PetrotradeIniquiry.Code == "200")
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            //SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            //if (SIRS.responseCode == "200")
                            //{
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);


                            //String[] strlist = o["ExtraBillInfo"].ToString().Split(';');

                            //List<Data> BillInfo = new List<Data>();
                            //PetrotradeIniquiry.BillerStatus = "BillUnpaid";
                            //Amount = SIRS.totalAmount.ToString();
                            //PetrotradeIniquiry.Total_Amount = SIRS.totalAmount.ToString();

                            //DB_Fee.GetFees(D.ID, SIRS.totalAmount, int.Parse(LoginedUser.AccountID), out Fees);
                            //if (SIRS.totalAmount >= 1 && SIRS.totalAmount <= 50)
                            //    Fees =decimal.Parse( 2.5+"");
                            //else if (SIRS.totalAmount >=decimal.Parse( 50.001+"") && SIRS.totalAmount <= 100)
                            //    Fees = decimal.Parse(4.75+ "");
                            //else
                            //    Fees = decimal.Parse(7 + "");

                            //PetrotradeIniquiry.AddedMoney = Fees.ToString();
                            //PetrotradeIniquiry.TotalWithAddedMoney = SIRS.totalAmount + Fees + "";
                            //PetrotradeIniquiry.BillInfo = BillInfo;
                            //PetrotradeIniquiry.Fees = Fees.ToString();
                            //PetrotradeIniquiry.Ref_Info = "";

                            //if (SIRS.invoices != null)
                            //    foreach (var item in SIRS.invoices)
                            //    {
                            //        //List<SwitchData> SD = new List<SwitchData>();



                            //        if (model.Language == "en")
                            //            BillInfo.Add(new Data() { Item = "OriginalAmount", Value = item.amount.ToString() });
                            //        else
                            //            BillInfo.Add(new Data() { Item = "القيمة الاصلية", Value = item.amount.ToString() });
                            //        if (item.extraData != null)
                            //        {

                            //            foreach (var data in item.extraData)
                            //            {
                            //                data.key = data.key[0].ToString().ToUpper() + data.key.Substring(1);
                            //                //data.key = data.key.Replace(data.key[0].ToString(), data.key[0].ToString().ToUpper());
                            //                if (model.Language != "en")
                            //                {
                            //                    if (data.key == "BillDateFrom")
                            //                        data.name = "تاريخ من";
                            //                    else if (data.key == "BillDateTo")
                            //                        data.name = "تاريخ الي";

                            //                    else if (data.key == "PreviousReading")
                            //                        data.name = "القراءة السابقة";
                            //                    else if (data.key == "CurrentReading")
                            //                        data.name = "القراءة الحالية";

                            //                }
                            //                else
                            //                {
                            //                    data.name = data.key.ToString();
                            //                }
                            //                BillInfo.Add(new Data() { Item = data.name, Value = data.value });

                            //            }
                            //        }

                            //    }




                            //Convert To PascalCase 
                            //if (SIRS.extraData != null)
                            //    foreach (var item in SIRS.extraData)
                            //    {
                            //        item.key = item.key[0].ToString().ToUpper() + item.key.Substring(1);
                            //        if (model.Language != "en")
                            //        {

                            //            if (item.key == "CustomerName")
                            //                item.name = "اسم العميل";
                            //            else if (item.key == "BillingAccount")
                            //                item.name = "كود الدفع الألكتروني";
                            //            else if (item.key == "TotalCount")
                            //                item.name = "إجمالي الفواتير المتاحة";
                            //            else if (item.key == "CounterNumber")
                            //                item.name = "رقم العداد";
                            //            else if (item.key == "CustomerAddress")
                            //                item.name = "العنوان";
                            //            else if (item.key == "AreaCode")
                            //                item.name = "المنطقة";
                            //        }
                            //        BillInfo.Add(new Data() { Item = item.name, Value = item.value });
                            //    }
                            //if (SIRS.extraData != null)
                            //    IR.Data = SIRS.extraData;
                            //IR.Brn = ProviderServiceRequestID;
                            //IR.Invoices = InList;
                            //IR.TotalAmount = TotalAmount;

                            //}
                            //else
                            //{

                            //Update ProviderServiceRequestStatus
                            //DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, model.Language);
                            //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                            //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //}
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, model.Language);
                        }

                        //if (!string.IsNullOrEmpty(msg))
                        //{
                        //    JObject o = JObject.Parse(msg);

                        //    if (o["StatusCode"].ToString() == "1")
                        //    {
                        //        //String[] strlist = o["ExtraBillInfo"].ToString().Split(';');
                        //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                        //      List<Data> BillInfo = new JavaScriptSerializer().Deserialize<List<Data>>(o["BillInfo"].ToString());
                        //        PetrotradeIniquiry.BillerStatus = o["BillerStatus"].ToString();
                        //        Amount = o["Amount"].ToString();
                        //        PetrotradeIniquiry.Total_Amount = o["Amount"].ToString();
                        //        PetrotradeIniquiry.Ref_Info = o["BillRefNumber"].ToString();
                        //        PetrotradeIniquiry.EPay_Bill_Record_ID = o["AsyncRqUID"].ToString();
                        //        PetrotradeIniquiry.ExtraBillInfo = o["ExtraBillInfo"].ToString();
                        //        PetrotradeIniquiry.Fees = o["Fees"].ToString();
                        //        string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(Amount)).ToString();
                        //        PetrotradeIniquiry.AddedMoney = added_money;
                        //        PetrotradeIniquiry.TotalWithAddedMoney = decimal.Parse(o["Amount"].ToString()) + decimal.Parse(o["Fees"].ToString()) + decimal.Parse(added_money) + "";
                        //        PetrotradeIniquiry.BillInfo = BillInfo;
                        //    }
                        //    else
                        //    {

                        //        //if (o["StatusCode"].ToString() == "2003")
                        //        //    DtMsg.Rows[0][1] = o["BillerStatus"].ToString();
                        //        //else

                        //        DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);
                        //    }
                        //}
                        //else
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                        //}
                    }

                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                    //}

                    //else
                    //{
                    //    PetrotradeIniquiry.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    PetrotradeIniquiry.Code = "-203";

                    //}
                }
            }
            catch (WebException ex)
            {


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
            //PetrotradeIniquiry.RequestId = ProviderServiceRequestID.ToString();
            PetrotradeIniquiry.Message = !string.IsNullOrEmpty(PetrotradeIniquiry.Message) ? PetrotradeIniquiry.Message : DtMsg.Rows[0][1].ToString();
            PetrotradeIniquiry.Code = !string.IsNullOrEmpty(PetrotradeIniquiry.Code) ? PetrotradeIniquiry.Code : DtMsg.Rows[0][0].ToString();
            PetrotradeIniquiry.RequestId = ProviderServiceRequestID.ToString() + "|" + PetrotradeIniquiry.RequestId + "|" + RegisterNo + "|" + PetrotradeIniquiry.RequestId;
            return PetrotradeIniquiry;


        }

        [HttpPost]
        [Tokenization]

        public PetrotradeModel PetrotradePay([FromBody] PetrotradePay model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            //List<Data> BillInfo = new List<Data>();
            string ProviderResponse = "", BillingAccount = "", CustomerName = "", Details = "", TransactionId = "";
            int NewRequestId = 0, RequestStatus = 1, ProviderServiceRequestID = 0, DepositeId = 0;
            bool flag = true;

            decimal TotalAmount = 0, Fees = 0, cBalance;
            string ourRequestId = model.RequestId.Split('|')[0];
            string transactionId = model.RequestId.Split('|')[1];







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

                    if (D.ID != 0)
                    {
                        try
                        {
                            //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, int.Parse(ourRequestId), 2, D.ID, int.Parse(LoginedUser.UserId)) == 0)
                            //{
                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                            //    flag = false;
                            //}
                            //else if (int.Parse(ourRequestId) != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, int.Parse(ourRequestId), 2, D.ID, int.Parse(LoginedUser.UserId)) > 0)
                            //{
                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                            //    flag = false;
                            //}

                            //if (D.Inquirable)
                            //{

                            ProviderResponse = DB_Log.GetLog(int.Parse(ourRequestId), ((int)LogTypeID.ClientResponseInquire));
                            var petrotradeInquiry = new JavaScriptSerializer().Deserialize<PetrotradeInquiryModel>(ProviderResponse);
                            //    JObject o = JObject.Parse(ProviderResponse);
                            //    SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());
                            //    CustomerName = SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();
                            //}

                            if (flag)
                            {

                                cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());




                                //DB_Fee.GetFees(D.ID, SIRS.totalAmount, int.Parse(LoginedUser.AccountID),  out Fees);
                                //if (SIRS.totalAmount >= 1 && SIRS.totalAmount <= 50)
                                //    Fees = decimal.Parse(2.5 + "");
                                //else if (SIRS.totalAmount >= decimal.Parse(50.001 + "") && SIRS.totalAmount <= 100)
                                //    Fees = decimal.Parse(4.75 + "");
                                //else
                                //    Fees = decimal.Parse(7 + "");
                                TotalAmount = decimal.Parse(petrotradeInquiry.TotalWithAddedMoney);


                                if (TotalAmount <= cBalance)
                                {

                                    try
                                    {
                                        BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(int.Parse(ourRequestId), int.Parse(LoginedUser.UserId), D.ID);

                                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, BillingAccount, int.Parse(ourRequestId), D.ID, int.Parse(LoginedUser.UserId));


                                        //Details = "1533^" + CustomerName;
                                        //Details += "|1761^" + SIRS.extraData.Where(f => f.key == "counterNumber").Select(x => x.value).FirstOrDefault();
                                        //Details += "|1762^" + SIRS.extraData.Where(f => f.key == "customerAddress").Select(x => x.value).FirstOrDefault();
                                        //Details += "|1763^" + SIRS.extraData.Where(f => f.key == "areaCode").Select(x => x.value).FirstOrDefault();
                                        //Details += "|1764^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("billDateFrom")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                        //Details += "|1765^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("billDateTo")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                        //Details += "|1766^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("previousReading")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                        //Details += "|1767^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("currentReading")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                        //Details += "|1777^" + SIRS.extraData.Where(f => f.key == "totalCount").Select(x => x.value).FirstOrDefault();
                                        //Logging Client Request
                                        //L = new Logging("DenominationID:" + D.ID + "-TotalAmount:" + petrotradeInquiry.Total_Amount + "-HostTransactionId:" + model.HostTransactionId, ProviderServiceRequestID, 1);
                                        //L.Exeucte();

                                        NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(petrotradeInquiry.Total_Amount), BillingAccount, LoginedUser.ChannelIdentifier);

                                        //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));
                                        //if (SIRS.invoices != null)
                                        //    foreach (var item in SIRS.invoices)
                                        //    {
                                        //        //List<SwitchData> SD = new List<SwitchData>();



                                        //        if (model.Language == "en")
                                        //            BillInfo.Add(new Data() { Item = "OriginalAmount", Value = item.amount.ToString() });
                                        //        else
                                        //            BillInfo.Add(new Data() { Item = "القيمة الاصلية", Value = item.amount.ToString() });
                                        //        if (item.extraData != null)
                                        //        {

                                        //            foreach (var data in item.extraData)
                                        //            {
                                        //                data.key = data.key[0].ToString().ToUpper() + data.key.Substring(1);
                                        //                //data.key = data.key.Replace(data.key[0].ToString(), data.key[0].ToString().ToUpper());
                                        //                if (model.Language != "en")
                                        //                {
                                        //                    if (data.key == "BillDateFrom")
                                        //                        data.name = "تاريخ من";
                                        //                    else if (data.key == "BillDateTo")
                                        //                        data.name = "تاريخ الي";

                                        //                    else if (data.key == "PreviousReading")
                                        //                        data.name = "القراءة السابقة";
                                        //                    else if (data.key == "CurrentReading")
                                        //                        data.name = "القراءة الحالية";

                                        //                }
                                        //                else
                                        //                {
                                        //                    data.name = data.key.ToString();
                                        //                }
                                        //                BillInfo.Add(new Data() { Item = data.name, Value = data.value });

                                        //            }
                                        //        }

                                        //    }

                                        ////Convert To PascalCase 
                                        //if (SIRS.extraData != null)
                                        //    foreach (var item in SIRS.extraData)
                                        //    {
                                        //        item.key = item.key[0].ToString().ToUpper() + item.key.Substring(1);
                                        //        if (model.Language != "en")
                                        //        {

                                        //            if (item.key == "CustomerName")
                                        //                item.name = "اسم العميل";
                                        //            else if (item.key == "BillingAccount")
                                        //                item.name = "كود الدفع الألكتروني";
                                        //            else if (item.key == "TotalCount")
                                        //                item.name = "إجمالي الفواتير المتاحة";
                                        //            else if (item.key == "CounterNumber")
                                        //                item.name = "رقم العداد";
                                        //            else if (item.key == "CustomerAddress")
                                        //                item.name = "العنوان";
                                        //            else if (item.key == "AreaCode")
                                        //                item.name = "المنطقة";
                                        //        }
                                        //        if (!string.IsNullOrEmpty(item.name))
                                        //            BillInfo.Add(new Data() { Item = item.name, Value = item.value });
                                        //    }
                                        //PetrotradePayment.AccountName = CustomerName;


                                        //Integeration.Instance.GetPSC(PSC, D.ID);

                                        //Remove
                                        //PSC[0] = "http://10.90.3.108:8087/momknswitch/api/v1.0/";
                                        //PSC[1] = "40000";
                                        //PSC[2] = "BackendP@ssw0rd";
                                        //PSC[3] = "backend";


                                        //PSC[3] = IL_Middleware.GetToken(D.ID);

                                        //SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                        //SPRT.amount = SIRS.totalAmount;
                                        //SPRT.requestId = NewRequestId.ToString();
                                        //SPRT.billingAccount = BillingAccount;
                                        //SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");




                                        //if (SIRS.extraData != null)
                                        //    foreach (var item in SIRS.extraData)
                                        //    {
                                        //        SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                        //        // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        //    }
                                        model.RequestId = transactionId;
                                        var amount = decimal.Parse(petrotradeInquiry.Total_Amount) - decimal.Parse(petrotradeInquiry.AddedMoney);
                                        send_invoice(model, BillingAccount, petrotradeInquiry.Total_Amount, ProviderServiceRequestID);

                                        ////Logging Provider Request
                                        //L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                        //L.Exeucte();


                                        //Token = DB_SwitchToken.GetSwitchToken();
                                        //if (!string.IsNullOrEmpty(Token))
                                        //    PSC[3] = Token;
                                        //else
                                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);

                                        //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                        //PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + D.ID + "/payment", "Bearer ");

                                        //Logging Provider Response
                                        //L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                        //L.Exeucte();
                                        //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";


                                        //if (PR.Code == 401)
                                        //{
                                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                                        //    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + D.ID + "/payment", "Bearer ", model.Language);

                                        //    //Logging Provider Response
                                        //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                        //    L.Exeucte();
                                        //}


                                        if (PetrotradePayment.Code == "200")
                                        {

                                            //o = JObject.Parse(Response);
                                            //SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                            //if (SPRS.responseCode == "200")
                                            //{


                                            //    PetrotradePayment.BillInfo = BillInfo;
                                            //    PetrotradePayment.FCRN = NewRequestId.ToString();
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, PetrotradePayment.Total_Amount, UserId, BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details, PetrotradePayment.TransactionId).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(PetrotradePayment.TotalWithAddedMoney), decimal.Parse(PetrotradePayment.Total_Amount), decimal.Parse(PetrotradePayment.AddedMoney), 0, D.ID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, decimal.Parse(PetrotradePayment.Total_Amount));
                                            commission.Exeucte();
                                            RequestStatus = 2;
                                            //}
                                            //else
                                            //{
                                            //    RequestStatus = 3;
                                            //    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            //    DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, model.Language);
                                            //    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            //}
                                        }

                                        else if (PetrotradePayment.Code == "-200")
                                        {

                                            //PetrotradePayment.BillInfo = BillInfo;
                                            //PetrotradePayment.FCRN = NewRequestId.ToString();
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, decimal.Parse(PetrotradePayment.Total_Amount), UserId, BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, "", D.Name, Details, PetrotradePayment.TransactionId));
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, decimal.Parse(PetrotradePayment.Total_Amount), Fees, 0, D.ID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                            DB_PendingRequest.AddPendingRequest(NewRequestId, int.Parse(TransactionId), BillingAccount, DepositeId, 3, D.ID, decimal.Parse(PetrotradePayment.Total_Amount), int.Parse(transactionId), null, new JavaScriptSerializer().Serialize(model));
                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, decimal.Parse(PetrotradePayment.Total_Amount));
                                            commission.Exeucte();
                                            RequestStatus = 4;
                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, model.Language);
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }
                                    catch (Exception exp)
                                    {
                                        // Get stack trace for the exception with source file information
                                        var st = new StackTrace(exp, true);
                                        // Get the top stack frame
                                        var frame = st.GetFrame(0);
                                        // Get the line number from the stack frame
                                        var line = frame.GetFileLineNumber();
                                        //Logging Provider Response
                                        //L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                        //L.Exeucte();
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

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
                    //    PetrotradePayment.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    PetrotradePayment.Code = "-203";
                    //    RequestStatus = 3;
                    //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

                    //}
                }
            }
            catch (WebException ex)
            {
                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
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
            //PetrotradePayment.AddedMoney = Fees.ToString();
            //PetrotradePayment.TotalWithAddedMoney = TotalAmount.ToString();
            PetrotradePayment.AddedTime = DateTime.Now.ToString();
            //PetrotradePayment.Total_Amount = SIRS.totalAmount.ToString();
            //PetrotradePayment.AccountName = BillInfo[0].Value;

            //PetrotradePayment.BillInfo = BillInfo;
            PetrotradePayment.Invoice_num = DepositeId.ToString();

            PetrotradePayment.Message = !string.IsNullOrEmpty(PetrotradePayment.Message) ? PetrotradePayment.Message : DtMsg.Rows[0][1].ToString();
            PetrotradePayment.Code = !string.IsNullOrEmpty(PetrotradePayment.Code) ? PetrotradePayment.Code : DtMsg.Rows[0][0].ToString();
            PetrotradePayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            PetrotradePayment.TransactionId = TransactionId;
            return PetrotradePayment;
        }

        private PetrotradeModel send_invoice(PetrotradePay petrotradeModel, string billingAccount, string amount, int requestID)
        {
            try
            {
                PetrotradePaymentModel petrotradePaymentModel = new PetrotradePaymentModel();
                petrotradePaymentModel.TransactionId = petrotradeModel.RequestId;

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/MomkenGas/PetrotradePayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(petrotradePaymentModel);
                    L = new Logging(json_new, requestID, ((int)LogTypeID.MyRequestPayment));
                    L.Exeucte();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging(response, requestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();
                    PetrotradePayment = new JavaScriptSerializer().Deserialize<PetrotradeModel>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return PetrotradePayment;
        }
        private PetrotradeInquiryModel Petrotrade_Inquiry_Result(PetrotradeInq model, int requestId)
        {

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/MomkenGas/PetrotradeInquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(model);
                    L = new Logging(JsonConvert.SerializeObject(model) + ":" + "http://45.240.88.121:8900/api/MomkenGas/PetrotradeInquiry", requestId, ((int)LogTypeID.MyRequestInquire));
                    L.Exeucte();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging(response, requestId, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                    PetrotradeIniquiry = new JavaScriptSerializer().Deserialize<PetrotradeInquiryModel>(response);
                }
            }
            catch (System.Exception ex)
            {

            }
            return PetrotradeIniquiry;
        }
    }
}
