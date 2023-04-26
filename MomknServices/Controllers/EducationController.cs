using System;
using System.Collections.Generic;
using System.Linq;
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
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace MomknServices.Controllers
{
    public class EducationController : ApiController
    {
        int ServId = 181, DenominationId = 0, UserId = 0, request_id = 0, NewRequestId = 0;
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        Denomination D;
        DenominationServiceProvider DS;
        EducationInquiryRes EducationInquiry = new EducationInquiryRes();
        EducationrPaymentRes EducationPayment = new EducationrPaymentRes();
        EducationServicesRes EducationServices = new EducationServicesRes();
        DataTable DtMsg;
        IAccountsApi api;
        public EducationController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        string[] PSC = new string[4];
        customerInfoSubscriptionChannels customerInfo_list = new customerInfoSubscriptionChannels();

        private int Return_Request_Id(int UserId, int ServId, string SSN, int TransationType, int KhServId, int KhSFId, Single Amount = 0, int ReqId = 0)
        {
            int Req_Id = 0;
            if (Amount == 0 && ReqId == 0)
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddEducationServicesLog", SSN, UserId, TransationType, KhServId, KhSFId, 0, 0));
            }
            else
            {
                Req_Id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "AddEducationServicesLog", SSN, UserId, TransationType, KhServId, KhSFId, Amount, ReqId));
            }

            return Req_Id;
        }

        private string send_invoice_direct(string SSN, int SFID, int ServId)
        {
            string action_result = "";
            khadamatyIntegration EducationServicesIntegration = new khadamatyIntegration();
            InqFields SSNField = new InqFields();

            List<InqFields> InqFields = new List<InqFields>();

            SSNField.SFId = SFID;
            SSNField.Value = SSN;
            InqFields.Add(SSNField);

            EducationServicesIntegration.serviceId = ServId;
            EducationServicesIntegration.inqFields = InqFields;
            EducationServicesIntegration.denominationId = DenominationId;
            action_result = EducationServicesIntegration.Inquiry();



            return action_result;

        }

        private string send_Payment_direct(string RequestId, string SSN, decimal Amount, string BillRefNumber, decimal Fees, string AsyncRqUID, string ExtraBillInfo, int ServId, int SFId)
        {

            string action_result = "";
            khadamatyIntegration EducationServicesIntegration = new khadamatyIntegration();
            InqFields SSNField = new InqFields();

            List<InqFields> Fields = new List<InqFields>();


            SSNField.SFId = SFId;
            SSNField.Value = SSN;
            Fields.Add(SSNField);

            EducationServicesIntegration.senderTrans = RequestId;
            EducationServicesIntegration.serviceCount = 1;
            EducationServicesIntegration.fee = Fees;
            EducationServicesIntegration.asyncRqUID = AsyncRqUID;
            EducationServicesIntegration.billRefNumber = BillRefNumber;
            EducationServicesIntegration.serviceId = ServId;
            EducationServicesIntegration.inqFields = Fields;
            EducationServicesIntegration.amount = Amount;
            EducationServicesIntegration.extraBillInfo = ExtraBillInfo;
            EducationServicesIntegration.denominationId = DenominationId;
            action_result = EducationServicesIntegration.Payment();

            return action_result;

        }


        private int get_request_id(string account_number, int serv_id, int userid, int ServId, int transactions_types_id, int? RequestIdInquiry)
        {




            request_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                          account_number, userid,
                                                                       Convert.ToString(serv_id), transactions_types_id, RequestIdInquiry, ServId));


            return request_id;
        }


        [HttpPost]
        [Tokenization]
        public EducationServicesRes ServicesList([FromBody] EducationServicesReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

            PackageList PlList = new PackageList();


            try
            {




                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from Education_Services where Active=1");
                if (myDataSet.Tables.Count > 0)
                {
                    for (int i = 0; i < myDataSet.Tables[0].Rows.Count; i++)
                    {
                        EducationService p = new EducationService();
                        p.ServiceName = Convert.ToString(myDataSet.Tables[0].Rows[i]["ServiceName"]);
                        p.ServiceId = Convert.ToString(myDataSet.Tables[0].Rows[i]["KhadamatyServiceId"]);



                        EducationServices.ServiceList.Add(p);
                    }
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                }
                //}
                //else
                //{

                //    EducationServices.Code = "-1";
                //    EducationServices.Message = "يجب تسجيل الدخول لاول مرة من فضلك بشكل سليم";

                //}

            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                EducationServices.Message = ex.Message;

            }
            EducationServices.Code = DtMsg.Rows[0][0].ToString();
            EducationServices.Message = DtMsg.Rows[0][1].ToString();
            return EducationServices;

        }

        //[HttpPost]
        //[Tokenization]
        //public EducationInquiryRes Inquiry([FromBody] EducationInquiryReq model)
        //{
        //    UserData LoginedUser = new Models.UserData();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    UserId = Convert.ToInt32(LoginedUser.UserId);
        //    string UserName = LoginedUser.UserName;
        //    //string Password = model.Password;
        //    string CenterID = LoginedUser.AccountID;
        //    string ServiceId = model.ServiceId;
        //    string SSN = model.SSN;

        //    string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

        //    int RequestID = 0;

        //    int KhServiceId = 0, KhSFID = 0;

        //    try
        //    {

        //        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

        //        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
        //        }
        //        //if (!SSN.Equals("30204092301671"))
        //        //{
        //        //  DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);

        //        //}
        //        else
        //        {

        //            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
        //            //{

        //            D = DB_Denomination.GetDenominationsDetails(ServId, 0, ServiceId.ToString());
        //            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
        //            DenominationId = D.ID;
        //            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, ServiceId.ToString()));

        //            if (DenominationId != 0)
        //            {

        //                DataSet DataSet = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from Education_Services where Active=1 and KhadamatyServiceId='" + int.Parse(ServiceId) + "'");
        //                if (DataSet.Tables[0].Rows.Count > 0)
        //                {
        //                    KhSFID = Convert.ToInt32(DataSet.Tables[0].Rows[0]["KhadamatyServiceFieldID"]);
        //                    KhServiceId = Convert.ToInt32(DataSet.Tables[0].Rows[0]["KhadamatyServiceId"]);
        //                    RequestID = Return_Request_Id(UserId, ServId, SSN, 19, KhServiceId, KhSFID);


        //                    string msg = "";
        //                    msg = send_invoice_direct(SSN, KhSFID, KhServiceId);
        //                    //msg = "{\"ServiceId\":389,\"BillerStatus\":\"BillUnpaid\",\"Amount\":170.00,\"BillRefNumber\":\"10dbf11d-2a56-4d9e-bcf5-6f90d66fa540\",\"AsyncRqUID\":\"37146543-6172-4288-be2d-d61ca4c37de8\",\"ExtraBillInfo\":\"اسم الطالب :محمود رجب محمود عبدالستار ; اسم المدرسة :هدى محجوب التجاريه المشتركة; المرحلة :فنى  3 سنوات ; العام الاكاديمى :2019-2020\",\"Fees\":3.00,\"BillInfo\":[],\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";

        //                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update EducationServices_Log set ProviderResponse='" + msg + "'where Id='" + RequestID + "'");
        //                    if (!string.IsNullOrEmpty(msg))
        //                    {
        //                        JObject o = JObject.Parse(msg);
        //                        if (o["StatusCode"].ToString() == "1")
        //                        {

        //                            EducationInquiry.Amount = o["Amount"].ToString();
        //                            EducationInquiry.BillerStatus = o["BillerStatus"].ToString();  
        //                            EducationInquiry.BillInfo = o["ExtraBillInfo"].ToString();
        //                            EducationInquiry.AddedMoney = o["Fees"].ToString();
        //                            EducationInquiry.InquiryId = RequestID.ToString();
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
        //                            EducationInquiry.TotalAmount = (decimal.Parse(o["Amount"].ToString()) + decimal.Parse(o["Fees"].ToString())).ToString();



        //                        }
        //                        else
        //                        {

        //                            //if (o["StatusCode"].ToString() == "2003")
        //                            //{
        //                            //    DtMsg.Rows[0][1] = o["BillerStatus"].ToString();
        //                            //    DtMsg.Rows[0][0] = "-201";

        //                            //}
        //                            //else
        //                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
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
        //            //    }



        //            //    else
        //            //    {
        //            //        EducationInquiry.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
        //            //        EducationInquiry.Code = "-203";

        //            //    }
        //        }
        //    }
        //    catch (WebException ex)
        //    {


        //        if (ex.Response != null)
        //        {
        //            using (WebResponse response = ex.Response)
        //            {

        //                HttpWebResponse httpResponse = (HttpWebResponse)response;

        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
        //            }
        //        }
        //        else
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
        //        }



        //    }


        //    EducationInquiry.Message = DtMsg.Rows[0][1].ToString();
        //    EducationInquiry.Code = DtMsg.Rows[0][0].ToString();
        //    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [EducationServices_Log] set Code='" + EducationInquiry.Code + "',Message='" + EducationInquiry.Message + "',Amount='" + Convert.ToSingle(EducationInquiry.Amount) + "' where Id='" + RequestID + "'");

        //    return EducationInquiry;

        //}

        //[HttpPost]
        //[Tokenization]
        //public EducationrPaymentRes Payment([FromBody] EducationPaymentReq model)
        //{
        //    UserData LoginedUser = new Models.UserData();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    UserId = Convert.ToInt32(LoginedUser.UserId);
        //    string UserName = LoginedUser.UserName;
        //    //string Password = model.Password;
        //    string CenterID = LoginedUser.AccountID;
        //    string SSN = model.SSN;
        //    string RequestId = model.RequestId;


        //    int NewRequestId = 0;
        //    string TransactionId = "";

        //    int RequestStatus = 1;





        //    int PaymentRequestID = 0;
        //    string ProviderResponse = "", BillRefNumber = "", AsyncRqUID = "", Fees = "", Amount = "", ExtraBillInfo = "", PaymentBillInfo = "", FCRN = "";

        //    int ServiceId, SFId = 0;
        //    string count_trans = "0";

        //    try
        //    {

        //        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

        //        if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
        //        }
        //        else
        //        {

        //            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
        //            //{


        //            count_trans = (DB.ExecuteScalar(ConnectionString2, CommandType.Text, "select count(*) from EducationServices_Log where  Code=200 and TransactionType=1 and RequestIdInquiry='" + RequestId + "'").ToString());
        //            if (count_trans == "0")
        //            {

        //                myDataSet = DB.ExecuteDataset(ConnectionString2, "get_EducationServices_log", RequestId, CenterID);
        //                ServiceId = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["KhServId"]);
        //                SFId = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["KhSFId"]);
        //                ProviderResponse = Convert.ToString(myDataSet.Tables[0].Rows[0]["ProviderResponse"]);
        //                D = DB_Denomination.GetDenominationsDetails(ServId, 0, ServiceId.ToString());
        //                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
        //                DenominationId = D.ID;
        //                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, ServiceId.ToString()));

        //                if (DenominationId != 0)
        //                {
        //                    try
        //                    {


        //                        //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
        //                        if (!string.IsNullOrEmpty(ProviderResponse))
        //                        {
        //                            JObject oo = JObject.Parse(ProviderResponse);
        //                            BillRefNumber = oo["BillRefNumber"].ToString();
        //                            AsyncRqUID = oo["AsyncRqUID"].ToString();
        //                            Fees = oo["Fees"].ToString();
        //                            Amount = oo["Amount"].ToString();
        //                            ExtraBillInfo = oo["ExtraBillInfo"].ToString();

        //                            PaymentRequestID = Return_Request_Id(UserId, ServId, SSN, 1, ServiceId, SFId, Single.Parse(Amount), Int32.Parse(RequestId));

        //                            if (decimal.Parse(Amount) < 1)
        //                            {
        //                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
        //                            }
        //                            else
        //                            {
        //                                Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
        //                                Single total_inv;
        //                                total_inv = Single.Parse(Amount) + Single.Parse(Fees);
        //                                if (total_inv <= cBalance)
        //                                {
        //                                    NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(Amount), SSN, LoginedUser.ChannelIdentifier);
        //                                    string msg = "";
        //                                    msg = send_Payment_direct(PaymentRequestID.ToString() + "e", SSN, decimal.Parse(Amount), BillRefNumber, decimal.Parse(Fees), AsyncRqUID, ExtraBillInfo, ServiceId, SFId);
        //                                    //msg = "{\"ServiceId\":389,\"KHDTransId\":27487672,\"SenderTransId\":null,\"Consumer\":null,\"PaymentStatus\":\"Success.\",\"Amount\":173.0,\"NetAmount\":173.0,\"Fields\":[{\"SFId\":1910,\"Label\":null,\"Value\":\"30204092301671\"},{\"SFId\":1913,\"Label\":\"Status\",\"Value\":\"200:Success.\"},{\"SFId\":1912,\"Label\":\"FPTN\",\"Value\":\"263c7d5b-99c4-4736-928a-231fe7f1a97f\"},{\"SFId\":1911,\"Label\":\"FCRN\",\"Value\":\"4112498046\"},{\"SFId\":1914,\"Label\":\"ExtraBillInfo\",\"Value\":\"اسم الطالب :محمود رجب محمود عبدالستار ; اسم المدرسة :هدى محجوب التجاريه المشتركة; المرحلة :فنى  3 سنوات ; العام الاكاديمى :2019-2020\"}],\"Fees\":0.0,\"ServiceCount\":0,\"Status\":{\"StatusCode\":0,\"Description\":null},\"Reciept\":{\"InvoiceId\":27487672,\"ServiceId\":389,\"PmtType\":null,\"ServiceName\":\"مصروفات دراسية\",\"ProviderId\":177,\"ProviderName\":\"وزارة التربية و التعليم\",\"AgentCode\":8364,\"AgentName\":null,\"Totalprice\":173.0,\"Fees\":0.00,\"AddedTime\":\"2020-04-15T22:22:31.043\",\"ServiceCount\":1,\"Status\":3,\"Header\":null,\"InvoiceDescription\":null,\"Footer\":\"<span dir=\\\"ltr\\\">Powered By Fawry</span>\",\"Fields\":[{\"SFId\":1910,\"FieldName\":\"رقم القومي\",\"Value\":\"30204092301671\",\"Rank\":0,\"FieldType\":14},{\"SFId\":1911,\"FieldName\":\"FCRN\",\"Value\":\"4112498046\",\"Rank\":0,\"FieldType\":1},{\"SFId\":1914,\"FieldName\":\"ExtraBillInfo\",\"Value\":\"اسم الطالب :محمود رجب محمود عبدالستار ; اسم المدرسة :هدى محجوب التجاريه المشتركة; المرحلة :فنى  3 سنوات ; العام الاكاديمى :2019-2020\",\"Rank\":0,\"FieldType\":1}]},\"StatusCode\":1,\"StatusDescription\":\"عملية ناجحة\"}";
        //                                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update EducationServices_Log set ProviderResponse='" + msg + "'where Id='" + PaymentRequestID + "'");
        //                                    if (Validates.CheckJSON(msg))
        //                                    {
        //                                        JObject o = JObject.Parse(msg);
        //                                        if (o["StatusCode"].ToString() == "1")
        //                                        {
        //                                            List<InqFields> Fieldlst = new JavaScriptSerializer().Deserialize<List<InqFields>>(o["Fields"].ToString());


        //                                            foreach (var item in Fieldlst)
        //                                            {
        //                                                if (item.SFId == 1914 || item.SFId == 3124 || item.SFId == 3143 || item.SFId == 3148)
        //                                                {
        //                                                    PaymentBillInfo = item.Value;

        //                                                }
        //                                                if (item.SFId == 3121 || item.SFId == 1911 || item.SFId == 3145 || item.SFId == 3140)
        //                                                {
        //                                                    FCRN = item.Value;

        //                                                }
        //                                            }

        //                                            RequestStatus = 2;
        //                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                            EducationPayment.PaymentCode = SSN;
        //                                            EducationPayment.FCRN = FCRN;
        //                                            EducationPayment.CustomerData = PaymentBillInfo;
        //                                            EducationPayment.AddedMoney = Fees;
        //                                            EducationPayment.TotalAmount = total_inv.ToString();
        //                                            EducationPayment.Amount = Amount.ToString();
        //                                            EducationPayment.AddedTime = DateTime.Now.ToString(); EducationPayment.CenterID = CenterID;
        //                                            EducationPayment.UserId = UserId.ToString();
        //                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
        //                                            EducationPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[EducationServices_send]", PaymentRequestID, Amount, UserId, SSN, Fees, ServiceId, PaymentBillInfo, FCRN)).ToString();
        //                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
        //                                                               decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(EducationPayment.InvoiceNum), "", false, NewRequestId).ToString();


        //                                        }
        //                                        else
        //                                        {

        //                                            //if (o["StatusCode"].ToString() == "2003")
        //                                            //{
        //                                            //    DtMsg.Rows[0][1] = o["PaymentStatus"].ToString();
        //                                            //    DtMsg.Rows[0][0] = "-201";
        //                                            //}

        //                                            //else

        //                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["StatusCode"].ToString()), DS.ServiceProviderID, model.Language);
        //                                            RequestStatus = 3;
        //                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        if (msg.Contains("timed out"))
        //                                        {
        //                                            RequestStatus = 2;

        //                                            EducationPayment.PaymentCode = SSN;
        //                                            EducationPayment.FCRN = FCRN;
        //                                            EducationPayment.CustomerData = PaymentBillInfo;
        //                                            EducationPayment.AddedMoney = Fees;
        //                                            EducationPayment.TotalAmount = total_inv.ToString();
        //                                            EducationPayment.Amount = Amount.ToString();
        //                                            EducationPayment.AddedTime = DateTime.Now.ToString(); EducationPayment.CenterID = CenterID;
        //                                            EducationPayment.UserId = UserId.ToString();
        //                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
        //                                            EducationPayment.InvoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[EducationServices_send]", PaymentRequestID, Amount, UserId, SSN, Fees, ServiceId, PaymentBillInfo, FCRN)).ToString();
        //                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), (decimal.Parse(Amount.ToString()) +
        //                                                               decimal.Parse(Fees)), Convert.ToDecimal(Amount), Convert.ToDecimal(Fees), 0, DenominationId.ToString(), Convert.ToInt32(EducationPayment.InvoiceNum), "", false, NewRequestId).ToString();
        //                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                            EducationPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

        //                                        }
        //                                        else
        //                                        {
        //                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
        //                                            EducationPayment.Code = "-8";
        //                                            RequestStatus = 3;
        //                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
        //                                        }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);

        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);

        //                        }
        //                    }
        //                    catch (SqlException sqlex)
        //                    {
        //                        RequestStatus = 3;
        //                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
        //                        else
        //                        {
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
        //                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update EducationServices_Log set ProviderResponse='" + sqlex.Message + "'where Id='" + PaymentRequestID + "'");
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

        //                }
        //            }
        //            else
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
        //                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
        //            }
        //            //}



        //            //else
        //            //{
        //            //    EducationPayment.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
        //            //    EducationPayment.Code = "-204";
        //            //    RequestStatus = 3;
        //            //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();

        //            //}
        //        }
        //    }
        //    catch (WebException ex)
        //    {
        //        RequestStatus = 3;

        //        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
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
        //    EducationPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
        //    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
        //    EducationPayment.Message = DtMsg.Rows[0][1].ToString();
        //    EducationPayment.Code = DtMsg.Rows[0][0].ToString();
        //    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update [EducationServices_Log] set Code='" + EducationPayment.Code + "',Message='" + EducationPayment.Message + "',Amount='" + Convert.ToSingle(EducationPayment.Amount) + "',InvId='" + EducationPayment.InvoiceNum + "' where Id='" + PaymentRequestID + "'");
        //    EducationPayment.TransactionId = TransactionId;
        //    return EducationPayment;

        //}

        [HttpPost]
        [Tokenization]
        public EducationInquiryRes Inquiry([FromBody] EducationInquiryReq model)
        {
            ServId = 191;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string ServiceId = model.ServiceId;
            string SSN = model.SSN;
            string result = "";
            string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            //SubscriptionChannelsEfinance log_in = new SubscriptionChannelsEfinance();
          


            try
            {


                int CenterId = Int32.Parse(CenterID);


                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterId);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))

                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    //log_in.billingAccount = SSN;

                }
                else
                {




                    //added_money = DB.ExecuteSca lar(ConnectionString2, "Getaddedmoney", ServId).ToString();

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{


                    request_id = get_request_id(SSN, 77742, int.Parse(LoginedUser.UserId), ServId, 19, null);
                    DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, 77742));
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(DenominationId);
                    if (DenominationId != 0)
                    {

                        //Integeration.Instance.DenominationID = DenominationId;
                        Integeration.Instance.GetPSC(PSC, DenominationId);
                        var baseAddress = PSC[0] + "inquireBills";


                        var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                        http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                        http.ContentType = "application/json";
                        http.Method = "POST";
                        http.Timeout = int.Parse(PSC[1]);


                        using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                        {
                            string json = new JavaScriptSerializer().Serialize(new
                            {

                                billingAcccount =SSN,
                                transactionId = request_id.ToString(),
                                billerId = 77742


                            });

                            streamWriter.Write(json);
                        }

                        HttpStatusCode statusCode;


                        var httpResponse = (HttpWebResponse)http.GetResponse();

                        statusCode = httpResponse.StatusCode;
                        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            result = streamReader.ReadToEnd();
                         
                            if (statusCode.ToString() == "OK")
                            {


                                JObject o = JObject.Parse(result);


                                List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(o["feesAmounts"].ToString());
                                List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(o["paymentAmounts"].ToString());
                                DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(o["paymentAmounts"].ToString());
                                object sumObject, sumObject_cnt, minAmountObject;

                                sumObject = paymentAmounts.Sum(item => double.Parse(item.amount));
                                sumObject_cnt = paymentAmounts.Count;
                                minAmountObject = myObjectDT.Compute("Sum(minAmount)", "");

                                if (!String.IsNullOrEmpty(o["customerInfo"].ToString()))
                                    customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfoSubscriptionChannels>(o["customerInfo"].ToString());

                                decimal efinance_amount = 0;
                                foreach (var item in feesAmounts)
                                {
                                    efinance_amount = decimal.Parse(item.amount);
                                    EducationInquiry.AddedMoney = (efinance_amount).ToString();
                                }


                                //Get Momken fees
                                added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, CenterID, float.Parse(sumObject.ToString())).ToString();


                                EducationInquiry.BillerStatus = "UnPaid";
                                EducationInquiry.AddedMoney = (decimal.Parse(added_money) + decimal.Parse(efinance_amount.ToString())).ToString();
                                //log_in.minAmount = minAmountObject.ToString();
                                //log_in.Account_number = SSN;

                                EducationInquiry.Amount = (sumObject.ToString());
                                //Effinice payment + Effinice fees
                                EducationInquiry.TotalAmount = decimal.Parse(sumObject.ToString()) + decimal.Parse(efinance_amount.ToString()) + "";

                                //log_in.UserId = LoginedUser.UserId;
                                //log_in.CenterID = CenterID.ToString();
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                //log_in.Bill_Number = o["billNumber"].ToString();
                                //log_in.billingAccount = o["billingAccount"].ToString();
                                EducationInquiry.InquiryId = request_id.ToString();
                                //log_in.totalWithAddedMoney = (decimal.Parse(sumObject.ToString()) + decimal.Parse(log_in.AddedMoney)).ToString();
                                //log_in.AddedTime = DateTime.Now.ToString();
                                //log_in.EPay_Bill_Record_ID = o["billRecId"].ToString();
                                //log_in.Ref_Info = o["paymentRefInfo"].ToString();

                                //log_in.AccountName = customerInfo_list.custmerName;
                                //log_in.Invoices = paymentAmounts.ToList();

                                
                                if (!String.IsNullOrEmpty(customerInfo_list.custmerName))
                                    EducationInquiry.BillInfo = customerInfo_list.custmerName.Replace('-', ';');
                                else if (!String.IsNullOrEmpty(customerInfo_list.address))
                                    EducationInquiry.BillInfo = customerInfo_list.address.Replace('-', ';');
                                else
                                    EducationInquiry.BillInfo = "";

                                string AccountName = "";
                                if (String.IsNullOrEmpty(customerInfo_list.custmerName))
                                    AccountName = "";
                                else
                                    AccountName = customerInfo_list.custmerName;

                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(EducationInquiry.TotalAmount) + "',Code='" + DtMsg.Rows[0][0].ToString() + "',paymentAmounts='" + o["paymentAmounts"].ToString() + "',feesAmounts='" + o["feesAmounts"].ToString() + "',minAmount='" + minAmountObject.ToString() + "',billRecId='" + o["billRecId"].ToString() + "',account_number='" + SSN + "',billNumber='" + o["billNumber"].ToString() + "',Provider_Response='" + result + "' where Id='" + request_id + "'");
                                //log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();




                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                //log_in.billingAccount = SSN;


                            }


                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        //log_in.billingAccount = SSN;
                    }

                    //}

                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-203";
                    //    log_in.billingAccount = billingAccount;
                    //}

                }


            }
            catch (WebException e)
            {

                if (e.Response != null)
                {
                    result = e.Message;
                    using (WebResponse response = e.Response)
                    {
                        

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        if (!string.IsNullOrEmpty(httpResponse.StatusCode.ToString()))
                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(httpResponse.StatusCode.ToString()), DS.ServiceProviderID, model.Language);
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }

                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }
                //log_in.billingAccount = SSN;
                EducationInquiry.InquiryId = request_id.ToString();
                //log_in.UserId = LoginedUser.UserId;
                //log_in.CenterID = CenterID.ToString();

            }

            EducationInquiry.Code = DtMsg.Rows[0][0].ToString();
            EducationInquiry.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set Code='" + EducationInquiry.Code + "',Provider_Response='" + result + "' where Id='" + request_id + "'");
           




            return EducationInquiry;

        }

        [HttpPost]
        [Tokenization]
        public EducationrPaymentRes Payment([FromBody] EducationPaymentReq model)
        {
            ServId = 191;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string SSN = model.SSN;
            string RequestId = model.RequestId;

            //SubscriptionChannelsEfinancePayment log_in = new SubscriptionChannelsEfinancePayment();



          

            string AccountName = "",  msg = "", paymentAmounts_ = "", ePay_Bill_Record_ID="", Bill_Number_val="", paymentRefInfo="", Provider_Response="", TransactionId = "",address="", BillerID = "77742"; 

            decimal TotalAmount = 0;
            decimal AddedMoney = 0;
            int DepositeId = 0,  RequestStatus = 1;




            SubscriptionChannelsPaymentsMessageInfoDetails cls = new SubscriptionChannelsPaymentsMessageInfoDetails();

            try
            {


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{


                D = DB_Denomination.GetDenominationsDetails(ServId, 0, BillerID);
                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                DenominationId = D.ID;
                //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, BillerID));

                if (DenominationId != 0)
                {
                    try
                    {

                        DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(model.RequestId));
                        TotalAmount = Convert.ToDecimal(myDataSet.Tables[0].Rows[0]["amount"]);
                        AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                        paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                        ePay_Bill_Record_ID= Convert.ToString(myDataSet.Tables[0].Rows[0]["billRecId"]);
                        Bill_Number_val= Convert.ToString(myDataSet.Tables[0].Rows[0]["billNumber"]);
                        Provider_Response = Convert.ToString(myDataSet.Tables[0].Rows[0]["Provider_Response"]);
                        JObject o = JObject.Parse(Provider_Response);
                        paymentRefInfo = o["paymentRefInfo"].ToString();
                        if (!String.IsNullOrEmpty(o["customerInfo"].ToString()))
                            customerInfo_list = new JavaScriptSerializer().Deserialize<customerInfoSubscriptionChannels>(o["customerInfo"].ToString());

                        List<paymentAmounts> routes_list = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(paymentAmounts_);
                        DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(paymentAmounts_);
                        object sumObject;
                        object sumObject_cnt;
                        sumObject = routes_list.Sum(item => double.Parse(item.amount));
                        sumObject_cnt = routes_list.Count;


                        EducationPayment.UserId = LoginedUser.UserId;
                        EducationPayment.CenterID = CenterID;


                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());

                        //if (TotalAmount <float.Parse(D.MinValue.ToString()) ||TotalAmount> float.Parse(D.MaxValue.ToString()))
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                        //    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                        //}

                        //else
                        //{
                        if (TotalAmount <= cBalance)
                        {
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                          ServId, model.SSN));

                            if (DepositeId == 0)
                            {
                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), DenominationId, Convert.ToSingle(sumObject.ToString()), model.SSN, LoginedUser.ChannelIdentifier);

                                cls = checkEligibility_valid(int.Parse(model.RequestId), SSN, 77742, int.Parse(LoginedUser.UserId), Bill_Number_val, ePay_Bill_Record_ID, paymentRefInfo, "","");
                                api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));

                                if (Validates.CheckJSON(cls.MessageDetails))
                                {
                                    if (cls.StateCode == 200)
                                    {

                                        try
                                        {

                                            msg = cls.MessageDetails;

                                            AddedMoney = TotalAmount - decimal.Parse(sumObject.ToString());


                                            if (!String.IsNullOrEmpty(customerInfo_list.custmerName))
                                            {
                                                AccountName = customerInfo_list.custmerName.Replace('-', ';');
                                                EducationPayment.CustomerData = AccountName;
                                            }

                                            if (!String.IsNullOrEmpty(customerInfo_list.address))
                                            {
                                                address = customerInfo_list.address.Replace('-', ';');
                                                EducationPayment.CustomerData = address;
                                            }


                                            if (String.IsNullOrEmpty(EducationPayment.CustomerData))
                                                EducationPayment.CustomerData = "";


                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_send",
                                                                            BillerID, model.SSN, AccountName,
                                                                             "", "", TotalAmount, AddedMoney, 1,
                                                                             LoginedUser.UserId, "200", msg, cls.providerPaymentId,address, "", int.Parse(cls.request_id)));

                                            RequestStatus = 2;
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);



                                            EducationPayment.PaymentCode = model.SSN;
                                            //log_in.AccountName = AccountName.ToString();


                                            //log_in.Bill_Number = Bill_Number_val;
                                            //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                            //log_in.BillingAccount = billingAccount;

                                          
                                            

                                            //Total Payment without Fees
                                            EducationPayment.Amount = sumObject.ToString();
                                            //Total Payment with Fees
                                            EducationPayment.TotalAmount = (decimal.Parse(TotalAmount.ToString())).ToString();
                                            //Total Fees
                                            EducationPayment.AddedMoney = AddedMoney.ToString();

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                            EducationPayment.AddedTime = DateTime.Now.ToString();
                                            EducationPayment.CenterID = CenterID;




                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                                  ServId, LoginedUser.UserId));



                                            //Electricity_log_Payment_Momken
                                            EducationPayment.PaymentCode = cls.request_id.ToString();
                                            //Electricity_log_Payment_Effinince
                                            EducationPayment.FCRN = cls.providerPaymentId;
                                            //Electricity_Invoice
                                            EducationPayment.InvoiceNum = DepositeId.ToString();

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString())
                                                            , Convert.ToDecimal(sumObject.ToString()), AddedMoney, 0, DenominationId.ToString(), Convert.ToInt32(EducationPayment.InvoiceNum), "", false, NewRequestId).ToString();

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, decimal.Parse(sumObject.ToString()));
                                            commission.Exeucte();
                                        }

                                        catch (System.Exception ex)
                                        {
                                            RequestStatus = 3;
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()), Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(EducationPayment.InvoiceNum), "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                            string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":service_id:" + 77742 + ":request_id_inquiry:" + model.RequestId + ":billingAccount:" + model.SSN + " :result:" + cls.StateMessage + ": amount:" + TotalAmount + " response: " + ex.Message;

                                            //tt = "9";

                                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", request_message, request_id);



                                            //log_in.Account_number = billingAccount;
                                            //log_in.AccountName = AccountName.ToString();


                                            //log_in.Bill_Number = Bill_Number_val;

                                            //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                            //log_in.BillingAccount = billingAccount;

                                            //Total Payment without Fees
                                            EducationPayment.Amount= sumObject.ToString();
                                            //Total Payment with Fees
                                            EducationPayment.TotalAmount = (decimal.Parse(TotalAmount.ToString())).ToString();
                                            //Total Fees
                                            EducationPayment.AddedMoney = (decimal.Parse(TotalAmount.ToString()) - decimal.Parse(sumObject.ToString())).ToString();

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                            EducationPayment.AddedTime = DateTime.Now.ToString();
                                            EducationPayment.CenterID = CenterID;
                                            //log_in.Request_id_payment = cls.request_id.ToString();

                                            EducationPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();


                                            EducationPayment.FCRN = cls.providerPaymentId;


                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                               ServId, LoginedUser.UserId));

                                            EducationPayment.InvoiceNum = DepositeId.ToString();

                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }

                                    }
                                    else
                                    {


                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails, request_id);

                                        DtMsg = DB_MessageMapping.GetMessage(cls.StateCode, DS.ServiceProviderID, model.Language);
                                        EducationPayment.PaymentCode = SSN;
                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    }
                                }
                                else
                                {
                                    if (cls.MessageDetails.Contains("timed out"))
                                    {

                                        msg = cls.MessageDetails;

                                        AddedMoney = TotalAmount - decimal.Parse(sumObject.ToString());

                                        if (!String.IsNullOrEmpty(customerInfo_list.custmerName))
                                        {
                                            AccountName = customerInfo_list.custmerName.Replace('-', ';');
                                            EducationPayment.CustomerData = AccountName;
                                        }

                                        if (!String.IsNullOrEmpty(customerInfo_list.address))
                                        {
                                            address = customerInfo_list.address.Replace('-', ';');
                                            EducationPayment.CustomerData = address;
                                        }


                                        if (String.IsNullOrEmpty(EducationPayment.CustomerData))
                                            EducationPayment.CustomerData = "";



                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_send",
                                                                        BillerID, model.SSN, AccountName,
                                                                         "", "", TotalAmount, AddedMoney, 1,
                                                                         LoginedUser.UserId, "200", msg, "", address, "", int.Parse("0")));

                                        RequestStatus = 4;


                                       EducationPayment.PaymentCode = SSN;
                                        //log_in.AccountName = AccountName.ToString();


                                        //log_in.Bill_Number = Bill_Number_val;
                                        //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                        EducationPayment.PaymentCode = SSN;


                                        if (String.IsNullOrEmpty(customerInfo_list.address))
                                            EducationPayment.CustomerData = "";
                                        else
                                            EducationPayment.CustomerData = customerInfo_list.address.Replace('-', ';');


                                        //Total Payment without Fees
                                        EducationPayment.Amount = sumObject.ToString();
                                        //Total Payment with Fees
                                        EducationPayment.TotalAmount = (decimal.Parse(TotalAmount.ToString())).ToString();
                                        //Total Fees
                                        EducationPayment.AddedMoney = AddedMoney.ToString();

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                        EducationPayment.AddedTime = DateTime.Now.ToString();
                                        EducationPayment.CenterID = CenterID;



                                        EducationPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                        //DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                        //                                      ServId, LoginedUser.UserId));



                                        //Electricity_log_Payment_Momken
                                        //log_in.Request_id_payment = cls.request_id.ToString();
                                        //Electricity_log_Payment_Effinince
                                        EducationPayment.FCRN = cls.providerPaymentId;
                                        //Electricity_Invoice
                                        EducationPayment.InvoiceNum = DepositeId.ToString();

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(CenterID), decimal.Parse(TotalAmount.ToString()), Convert.ToDecimal(sumObject.ToString()), Convert.ToDecimal(AddedMoney), 0, DenominationId.ToString(), Convert.ToInt32(EducationPayment.InvoiceNum), "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Convert.ToDecimal(sumObject.ToString()));
                                        commission.Exeucte();


                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                        EducationPayment.PaymentCode = SSN;
                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }

                                }


                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                EducationPayment.PaymentCode = SSN;
                            }

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                            EducationPayment.PaymentCode = SSN;
                        }
                        //}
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
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                }
                //}

                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    log_in.BillingAccount = billingAccount;
                //    RequestStatus = 3;
                //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                //}


            }
            catch (WebException e)
            {
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        DtMsg = DB_MessageMapping.GetMessage(cls.StateCode, DS.ServiceProviderID, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

                string request_message = "UserName:" + UserName + ":CenterID:" + CenterID + ":ePay_Bill_Record_ID:" + ePay_Bill_Record_ID + ":Bill_Number_val:" + Bill_Number_val + ":service_id:" + BillerID + ":request_id_inquiry:" + model.RequestId + ":billingAccount:" + model.SSN + ": amount:" + TotalAmount;


                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", e.Message, request_id);
                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

            }
            EducationPayment.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            EducationPayment.Message = DtMsg.Rows[0][1].ToString();
            EducationPayment.Code = DtMsg.Rows[0][0].ToString();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, int.Parse(LoginedUser.UserId));
            EducationPayment.TransactionId = TransactionId;

            return EducationPayment;

        }


        private SubscriptionChannelsPaymentsMessageInfoDetails checkEligibility_valid(int request_id_inquiry, string billingAccount, int BillerID, int userid, string Bill_Number, string ePay_Bill_Record_ID, string PaymentRefInfo, string DateFrom, string DateTo)
        {


            SubscriptionChannelsPaymentsMessageInfoDetails cls = new SubscriptionChannelsPaymentsMessageInfoDetails();
            string feesAmounts_ = "", paymentAmounts_ = "", amount_ = "", AccountName = "";


            var result = "";
            //Add payment Log
            get_request_id(billingAccount, BillerID, userid, ServId, 1, request_id_inquiry);


            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", request_id_inquiry);


                feesAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["feesAmounts"]);
                paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                amount_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);


                if (!string.IsNullOrEmpty(amount_) && Single.Parse(amount_) > 0)
                {
                    //Integeration.Instance.DenominationID = DenominationId;
                    Integeration.Instance.GetPSC(PSC, DenominationId);

                    var baseAddress = PSC[0] + "paymentBills";


                    var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                    http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = int.Parse(PSC[1]);


                    List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(Convert.ToString(feesAmounts_));
                    List<paymentAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentAmounts>>(Convert.ToString(paymentAmounts_));


                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {



                        string json_new = new JavaScriptSerializer().Serialize(new
                        {

                            billingAccount = billingAccount,
                            transactionId = request_id,
                            billNumber = Bill_Number,
                            billRecId = ePay_Bill_Record_ID,
                            billerId = BillerID,
                            paymentRefInfo = PaymentRefInfo,
                            feesAmounts,
                            paymentAmounts,
                            dateFrom = DateFrom,
                            dateTo = DateTo
                        });


                        streamWriter.Write(json_new);
                    }

                    HttpStatusCode statusCode;



                    var httpResponse = (HttpWebResponse)http.GetResponse();
                    statusCode = httpResponse.StatusCode;




                    statusCode = httpResponse.StatusCode;
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();

                        if (Convert.ToString(statusCode) == "OK")
                        {


                            JObject o = JObject.Parse(result);

                            cls.StateCode = 200;
                            cls.MessageDetails = result;
                            cls.StateMessage = "sucsseed";
                            cls.request_id = request_id.ToString();
                            cls.providerPaymentId = o["providerPaymentId"].ToString();


                            cls.Amount = Convert.ToString(amount_);

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ProviderTransactionId='" + cls.providerPaymentId.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + result + "',transactions_types_id=1 where Id='" + request_id + "'");






                        }
                        else
                        {
                            cls.StateCode = GetData.GetCode(result);
                            cls.MessageDetails = result;
                            cls.StateMessage = result;
                            cls.request_id = request_id.ToString();
                            cls.Amount = Convert.ToString(amount_);
                            cls.providerPaymentId = "";




                        }






                    }
                }
                else
                {
                    cls.StateCode = -2;
                    cls.MessageDetails = "القيمة فارغة";
                    cls.StateMessage = "القيمة فارغة";
                    cls.request_id = request_id.ToString();

                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',transactions_types_id=1 where Id='" + request_id + "'");


                }




            }
            catch (System.Exception ex)
            {
                cls.request_id = request_id.ToString();
                cls.StateCode = -3;
                cls.MessageDetails = ex.Message;
                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ServicesId='" + ServId + "',billRecId='" + ePay_Bill_Record_ID + "',billNumber='" + Bill_Number + "',Provider_Response='" + ex.Message + "',transactions_types_id=1 where Id='" + request_id + "'");

            }

            return cls;

        }



    }
}
