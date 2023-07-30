using MomknEncryption;
using MomknServices.Classes;
using MomknServices.Classes.DAO;
using MomknServices.Classes.ProviderSMS;
using MomknServices.ClientAPIs;
using MomknServices.Constants;
using MomknServices.DBLayer;
using MomknServices.IntegerationLayer;
using MomknServices.Models;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;


namespace MomknServices.Controllers
{
    class SwitchData
    {
        public string key { get; set; }
        public string value { get; set; }
        public string name { get; set; }
    }

    class SwitchInvoice
    {
        public SwitchInvoice()
        {
            data = new List<SwitchData>();
        }
        public int sequence { get; set; }
        public decimal amount { get; set; }
        public List<SwitchData> data { get; set; }
    }

    class SwitchInquiryRequest
    {
        public SwitchInquiryRequest()
        {
            data = new List<SwitchData>();
        }
        public string billingAcctNumber { get; set; }
        public List<SwitchData> data { get; set; }
    }


    class SwitchInquiryResponse
    {
        public SwitchInquiryResponse()
        {
            invoices = new List<SwitchInvoice>();
            data = new List<data>();
        }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string responseDate { get; set; }
        public decimal totalAmount { get; set; }
        public List<data> data { get; set; }
        public List<SwitchInvoice> invoices { get; set; }
    }


    class SwitchPaymentRequest
    {
        public SwitchPaymentRequest()
        {
            invoices = new List<SwitchInvoice>();
            data = new List<SwitchData>();
        }
        public string uuid { get; set; }
        public decimal amount { get; set; }
        public List<SwitchData> data { get; set; }
        public List<SwitchInvoice> invoices { get; set; }
    }

    class SwitchPaymentResponse
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string responseDate { get; set; }
        public string transactionId { get; set; }
        public int? invoiceId { get; set; }
        public string serviceName { get; set; }
    }

    public class UniversityCashOutRequest
    {
        public int Brn { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string Mobile { get; set; }
        public string Language { get; set; } = "ar";
        public string HostTransactionId { get; set; } = "0";
        public string OTP { get; set; }
    }

    public class UniversityCashoutSeedModel
    {
        [Required]
        [Range(1, 1000000000000)]
        public int AccountId { get; set; }
        [Required]
        [Range(typeof(decimal), "1", "79228162514264337593543950335")]
        public decimal Amount { get; set; }
    }
    public class UniversityCashoutSeedListModel
    {
        public string Language { get; set; } = "ar";
        public List<UniversityCashoutSeedModel> Accounts { get; set; }
    }
    public class UniversityCashSeedDTO
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public int TrasnactionId { get; set; }
        public int RequestId { get; set; }
    }



    class SwitchInvoiceV1
    {
        public SwitchInvoiceV1()
        {
            extraData = new List<SwitchData>();
        }
        public int id { get; set; }
        public decimal amount { get; set; }
        public decimal openAmount { get; set; }
        public List<SwitchData> extraData { get; set; }
    }
    class SwitchInquiryRequestV1
    {
        public SwitchInquiryRequestV1()
        {
            extraData = new List<SwitchData>();
        }
        public string billingAccount { get; set; }
        public string requestId { get; set; }
        public string clientDate { get; set; }
        public List<SwitchData> extraData { get; set; }
    }
    class SwitchInquiryResponseV1
    {
        public SwitchInquiryResponseV1()
        {
            invoices = new List<SwitchInvoiceV1>();
            extraData = new List<data>();
        }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string responseDate { get; set; }
        public decimal totalAmount { get; set; }
        public List<data> extraData { get; set; }
        public List<SwitchInvoiceV1> invoices { get; set; }
    }
    class SwitchPaymentRequestV1
    {
        public SwitchPaymentRequestV1()
        {
            invoices = new List<SwitchInvoiceV1>();
            extraData = new List<SwitchData>();
        }
        public string billingAccount { get; set; }
        public string requestId { get; set; }

        public decimal amount { get; set; }
        public List<SwitchData> extraData { get; set; }
        public string clientDate { get; set; }

        public List<SwitchInvoiceV1> invoices { get; set; }

    }
    class SwitchPaymentResponseV1
    {

        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string serverDate { get; set; }
        public string responseDate { get; set; }
        public string requestId { get; set; }
        public string providerTransactionId { get; set; }
        public decimal totalAmount { get; set; }
        public List<SwitchData> extraData { get; set; }
    }
    public class UnivercitySeedResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public List<int?> InvalidData { get; set; }
    }
    public class servicesController : ApiController
    {
        DataTable DtMsg;
        DataSet ds = new DataSet();
        string URL, Response;
        int UserId = 0, ProviderServiceRequestID = 0;
        string[] PSC = new string[4];
        Logging L = new Logging();
        CultureInfo CI = new CultureInfo("ar-EG");
        List<Invoices> InList;
        decimal TotalAmount = 0;

        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        private ProviderResponse WE_CheckTransaction(string RequestID, string PaymentRequestID, int ProviderServiceRequestID, int ServiceConfigerationID)
        {
            ProviderResponse PR = new ProviderResponse();
            DataTable dt = new DataTable();
            DataRow[] dr;
            dt = Integeration.Instance.GetPSCByID(PSC, ServiceConfigerationID);




            CheckStausTopUp CST = new CheckStausTopUp();
            CST.paymentTransactionId = PaymentRequestID;
            CST.transactionId = RequestID;
            dr = dt.Select("Name= 'userName'");
            CST.providerDetails.userName = dr[0][1].ToString();
            dr = dt.Select("Name= 'pass'");
            CST.providerDetails.pass = dr[0][1].ToString();
            dr = dt.Select("Name= 'shortCode'");
            CST.providerDetails.shortCode = dr[0][1].ToString();


            //Logging Provider Request
            L = new Logging(JsonConvert.SerializeObject(CST) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
            L.Exeucte();



            PR = IL_Middleware.ConnectSwitch(CST, PSC, "", "Basic ");

            //Logging Provider Response
            L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
            L.Exeucte();





            return PR;
        }
        IAccountsApi api;
        public servicesController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        //[HttpGet]
        //[Tokenization]
        //[Route("api/services/categories/{CategoryID}")]
        //public ChartResponseV1 categories(int CategoryID, string ServiceListVersion)
        //{

        //    ChartV1 root;
        //    UserData LoginedUser = new Models.UserData();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    ChartResponseV1 C = new Models.ChartResponseV1();
        //    SystemConfiguration SC = DB_SystemConfiguration.GetSystemConfiguration(1);
        //    var userLanguages = HttpContext.Current.Request.UserLanguages;
        //    if (userLanguages != null)
        //        CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;


        //    if (string.IsNullOrEmpty(CategoryID.ToString()) || string.IsNullOrEmpty(ServiceListVersion))
        //    {
        //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, CI.Name);
        //    }
        //    else
        //    {

        //        if (SC.Value != ServiceListVersion.ToString())
        //        {
        //            ds = DB_ServiceCategory.GetServiceCategoryByServiceIndexV1(CategoryID, int.Parse(LoginedUser.AccountID), CI.Name);
        //            if (ds.Tables.Count > 0)
        //            {
        //                if (ds.Tables[0].Rows.Count > 0)
        //                {
        //                    //ds.Tables[0].Rows[0][2] = 0;
        //                    root = ChartV1.MakeTree(ds.Tables[0]);
        //                    C.ServiceList = root;
        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
        //                }
        //                else
        //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
        //            }
        //            else
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
        //        }
        //        else
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceListUpToDate, 0, CI.Name);
        //    }


        //    C.Code = int.Parse(DtMsg.Rows[0][0].ToString());
        //    C.Message = DtMsg.Rows[0][1].ToString();
        //    C.ServiceListVersion = SC.Value;

        //    return C;
        //}


        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/inquiry")]
        public InquiryResponse Inquiry([FromBody] InquiryRequest Model, int ServiceID)
        {
            var billerIds = new List<int>();
            billerIds.Add(55554);
            billerIds.Add(644);

            var billerIdsWithDate = new List<int>();
            billerIdsWithDate.Add(645);
            billerIdsWithDate.Add(784);
            billerIdsWithDate.Add(786);
            billerIdsWithDate.Add(787);
            billerIdsWithDate.Add(788);
            billerIdsWithDate.Add(789);
            billerIdsWithDate.Add(790);

            var billerIdsNID = new List<int>();
            billerIdsNID.Add(791);      //77836   تأمين شامل - رسم اعتراض
            billerIdsNID.Add(792);      //77834   تأمين شامل - نظم بديله
            billerIdsNID.Add(793);      //77839 تأمين شامل - مبلغ صرف بالخطا
            billerIdsNID.Add(794);      //77837 تأمين شامل - رسم تقدير عجز
            billerIdsNID.Add(795);      //77838 تأمين شامل - سداد مدد مشتراه
            billerIdsNID.Add(796);      //77775 طابعة رقم تأميني
            billerIdsNID.Add(797);      //77833 تأمين شامل - اجازات
            billerIdsNID.Add(798);      //77835 تأمين شامل - رسم شهاده
            billerIdsNID.Add(799);      //spare
            billerIdsNID.Add(800);      //spare

            var billerIdsNID_IC = new List<int>();
            billerIdsNID_IC.Add(801);   //77831       تامين صحى افراد مؤمن عليه
            billerIdsNID_IC.Add(802);   //77829       تامين صحى سيارات
            billerIdsNID_IC.Add(803);   //77832 تأمين صحي افراد غير مؤمن
            billerIdsNID_IC.Add(804);   //77828 تأمين صحى معاشات
            billerIdsNID_IC.Add(805);   //77830 تامين صحى منشات
            billerIdsNID_IC.Add(806);   //
            billerIdsNID_IC.Add(807);   //

            if (billerIdsWithDate.Contains(ServiceID))
            {
                int[] services = { 784, 788, 787, 645 };
                string format = string.Empty;
                if (services.Contains(ServiceID))
                    format = "yyyyMM";
                else
                    format = "yyyyMMdd";

                string dateFrom = Convert.ToDateTime(Model.DateFrom).ToString(format);
                string dateTo = Convert.ToDateTime(Model.DateTo).ToString(format);
                Model.BillingAccount = Model.BillingAccount + "-" + dateFrom + "-" + dateTo;
            }
            else if (billerIdsNID.Contains(ServiceID))
            {
                Model.BillingAccount = Model.NationalId;
            }
            else if (billerIdsNID_IC.Contains(ServiceID))
            {
                Model.BillingAccount = Model.NationalId + "-" + Model.BillingAccount;
            }
            else if (ServiceID == 651)
            {
                Model.BillingAccount = "4-" + Model.BillingAccount;
            }
            else if (ServiceID == 909)
            {
                Model.BillingAccount = "1-" + Model.BillingAccount;
            }
            InquiryResponse I = new InquiryResponse();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;

            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            bool isCenterAClassInsrance = false;// Convert.ToBoolean(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
            //"IsCenterAClassInsrance", LoginedUser.AccountID));

            //ServiceDenomination S = BD_ServiceDenomination.GetServiceDenomination(ServiceID, CI.Name);
            //Type myTypeObj = Type.GetType(S.PathClass);
            //object objProvider = Activator.CreateInstance(myTypeObj);

            if (ServiceID == 576)
                return I = TamkeenLoanInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 578)
                return I = TalabatRestaurantInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 579)
                return I = WEMobileInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 666)
                return I = UniversityInquiryV1(LoginedUser, ServiceID, Model);
            else if (ServiceID == 915 || ServiceID == 916 || ServiceID == 918 || D.ServiceID == 115)
                return I = Efinance_CommonInquiry(LoginedUser, Model, ServiceID);
            else if (ServiceID == 593 || ServiceID == 919 || ServiceID == 915 || ServiceID == 916 || ServiceID == 918 || D.ServiceID == 120 || D.ServiceID == 87 || ServiceID == 596 || ServiceID == 597 || ServiceID == 598 || ServiceID == 599)
                return I = ZahaInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 638)
                return I = WEMobileInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 364 || ServiceID == 365)
                return I = OrangeInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 317)
                return I = WeLandLineInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 667)
                return I = OrangeHybridInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 911 || ServiceID == 912)
                return I = MasaryInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 777 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 || ServiceID == 906 || ServiceID == 907 || ServiceID == 908
                || ServiceID == 910 || ServiceID == 966 || ServiceID == 967)
                return I = ABAInquiry(LoginedUser, ServiceID, Model);
            else if (isCenterAClassInsrance && (ServiceID == 786 || ServiceID == 644))
                return I = CustomInsuranceInquiryMomkn(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 646 || ServiceID == 909)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                return I = CustomInsuranceInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 762 || ServiceID == 774 || ServiceID == 767)
                return I = CustomInstallmentsInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 681)
                return I = SocialInsuranceInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 711 || ServiceID == 712 || ServiceID == 713)
                return I = PetroTradeInquiry(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 96)
                return I = NewMansouraInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 450 || ServiceID == 651)
                return I = CustomOnLineInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 614 || ServiceID == 640 || ServiceID == 641 || ServiceID == 642 || ServiceID == 643 || ServiceID == 646 ||
                   ServiceID == 753 ||
                   D.ServiceID == 12 || D.ServiceID == 13 || D.ServiceID == 14 || D.ServiceID == 15 || D.ServiceID == 26 ||
                   D.ServiceID == 17 || D.ServiceID == 18 || D.ServiceID == 63 || D.ServiceID == 73 || D.ServiceID == 87 ||
                   D.ServiceID == 89)
                return I = OnLineInquiry(LoginedUser, ServiceID, Model);
            if (billerIdsNID.Contains(ServiceID) || billerIdsNID_IC.Contains(ServiceID) || billerIdsWithDate.Contains(ServiceID))
            {
                I.MaxAmount = I.TotalAmount;
            }
            if (ServiceID == 777 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 || ServiceID == 906 || ServiceID == 907 || ServiceID == 908
                || ServiceID == 910 || ServiceID == 966 || ServiceID == 967)
            {
                I.MaxAmount = 30000M;
            }
            return I;

            //Client c1 = new Client((IProvider)objProvider);
            //I = c1.Valid(new DTOs.InquiryRequestDTO
            //{
            //    BillingAccount = Model.BillingAccount,
            //    Data = Model.Data,
            //    ServiceListVersion = Model.ServiceListVersion,
            //    Version = Model.Version,
            //    Language = CI.Name
            //});
            //if (I.Code != 200)
            //    return I;
            //return c1.Inquiry(new DTOs.InquiryRequestDTO
            //{
            //    BillingAccount = Model.BillingAccount,
            //    Data = Model.Data,
            //    ServiceListVersion = Model.ServiceListVersion,
            //    Version = Model.Version,
            //    Language = CI.Name
            //}, LoginedUser, ServiceID);
        }


        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/fees")]
        public FeesResponse Fees([FromBody] FeesRequest Model, int ServiceID)
        {
            // List<data> DataList = new List<Models.data>();
            FeesResponse F = new Models.FeesResponse();
            UserData LoginedUser = new Models.UserData();


            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);

            bool isCenterAClassInsrance = false;// Convert.ToBoolean(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                //                               "IsCenterAClassInsrance", LoginedUser.AccountID));

            //if (ServiceID == 651)
            //{
            //    JObject o = JObject.Parse(DB_Log.GetLog(Model.Brn, ((int)LogTypeID.MyResponseInquire)));
            //    var totalAmount = o["TotalAmount"];
            //    //SwitchInquiryResponseV1 SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());
            //    Model.Amount = decimal.Parse(totalAmount.ToString());
            //}

            if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
            }
            if (isCenterAClassInsrance && (ServiceID == 786 || ServiceID == 644))
            {
                F = InquireFeesById(Model, ServiceID);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            //if (ServiceID == 784 || ServiceID == 786 || ServiceID == 644)
            else if ((D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 646 || ServiceID == 909) && ServiceID != 558 && ServiceID != 557)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
            {
                //F = GetFees(Model, ServiceID);
                F = EfinanaceFees_IN(Model, D.ServiceID, int.Parse(LoginedUser.UserId));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            else if (ServiceID == 915 || D.ServiceID == 115)
            {
                F = EfinanaceFees_Common(Model, D.ServiceID, int.Parse(LoginedUser.UserId));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            else if (ServiceID == 777 || ServiceID == 966 || ServiceID == 967)
            {
                var addedMoney = GetServiceCharge(int.Parse(D.NameAr), double.Parse(Model.Amount.ToString()));
                F = new FeesResponse()
                {
                    Amount = Model.Amount - addedMoney,
                    Brn = Model.Brn,
                    Code = 200,
                    Fees = addedMoney,
                    Message = "عملية ناجحة",
                    TotalAmount = Model.Amount
                };

            }
            else if (ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 || ServiceID == 906 || ServiceID == 907 || ServiceID == 908 || ServiceID == 910)
            {
                var addedMoney = GetServiceCharge(int.Parse(D.NameAr), double.Parse(Model.Amount.ToString()));
                F = new FeesResponse()
                {
                    Amount = Model.Amount - addedMoney,
                    Brn = Model.Brn,
                    Code = 200,
                    Fees = addedMoney,
                    Message = "عملية ناجحة",
                    TotalAmount = Model.Amount
                };

            }
            else if (ServiceID == 911 || ServiceID == 912)
            {
                var addedMoney = MasaryGetServiceCharge(int.Parse(D.NameAr), double.Parse(Model.Amount.ToString()));

                var data = new data();
                data.key = "Fees";
                data.value = addedMoney.ToString("0.000");
                F = new FeesResponse()
                {
                    Amount = Model.Amount,
                    Brn = Model.Brn,
                    Code = 200,
                    Fees = addedMoney,
                    Message = "عملية ناجحة",
                    TotalAmount = Model.Amount + addedMoney
                };
                F.Data.Add(data);
            }
            else
            {
                //Decimal Fees = 0;
                //List<Fee> FeesList = new List<Fee>();
                //data Kv;
                //FeesList = DB_Fee.GetFees(ServiceID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);

                //F.Amount = Math.Round(Model.Amount, 3);
                //F.Fees = Math.Round(Fees, 3);
                //F.TotalAmount = Model.Amount + F.Fees;

                //if (FeesList.Count > 0)
                //{
                //    foreach (var item in FeesList)
                //    {
                //        if (item.Fees != 0)
                //        {
                //            Kv = new data();
                //            Kv.key = item.FeesTypeName;
                //            Kv.value = item.Fees.ToString("0.000");
                //            F.Data.Add(Kv);
                //        }
                //    }
                //}
                F = InquireFeesById(Model, ServiceID);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }

            F.Code = F != null && string.IsNullOrEmpty(F.Code.ToString()) ? int.Parse(DtMsg.Rows[0][0].ToString()) : F.Code;
            F.Message = F != null && string.IsNullOrEmpty(F.Message) ? (DtMsg.Rows[0][1].ToString()) : F.Message;
            F.Brn = Model.Brn;

            return F;
        }

        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/balancetransferfees")]
        public FeesResponse BalanceTransferFees([FromBody] FeesBalanceRequest Model, int ServiceID)
        {
            // List<data> DataList = new List<Models.data>();
            FeesResponse F = new Models.FeesResponse();
            UserData LoginedUser = new Models.UserData();

            int AccTypeBalanceTransConfigID = 0, InTreeFlag = 0, IsEligible = 0;

            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;


            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DataSet AccountTo = DB_Center.GetCenter(Model.AccountIDTo);

                if (AccountTo.Tables.Count > 0)
                {
                    if (AccountTo.Tables[0].Rows.Count > 0)
                    {
                        data Kv = new data();
                        Kv.key = "AccountNameTo";
                        Kv.value = AccountTo.Tables[0].Rows[0][2].ToString();
                        F.Data.Add(Kv);


                        F.Amount = Model.Amount;
                        DataSet CenterDataDS = DB_Center.GetCenter(int.Parse(LoginedUser.AccountID));
                        //Check Transfer Type
                        if (CenterDataDS.Tables.Count > 0)
                        {
                            if (CenterDataDS.Tables[0].Rows.Count > 0)
                            {
                                bool TransferTree = bool.Parse(CenterDataDS.Tables[0].Rows[0][1].ToString());
                                if (TransferTree)
                                {
                                    DB_AccTypeBalanceTransConfig.IsEligibleToTransfer(int.Parse(LoginedUser.AccountID), Model.AccountIDTo, out AccTypeBalanceTransConfigID, out InTreeFlag, out IsEligible);
                                    if (IsEligible == 1)
                                    {
                                        DataSet FessDs = DB_Fee.GetAccountTransferFees(AccTypeBalanceTransConfigID, InTreeFlag, Model.Amount);
                                        if (FessDs.Tables.Count > 0)
                                        {
                                            if (FessDs.Tables[0].Rows.Count > 0)
                                            {
                                                F.Fees = decimal.Parse(FessDs.Tables[0].Rows[0][2].ToString());
                                            }
                                        }
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NotTransferToThisAccount, 0, Model.Language);
                                    }
                                }
                                else
                                {
                                    F.Fees = DB_Fee.GetTransferBalanceFees(int.Parse(LoginedUser.AccountID), Model.AccountIDTo, Model.Amount);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                                }
                            }
                        }
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Model.Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Model.Language);
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);



            F.TotalAmount = Model.Amount + F.Fees;




            F.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            F.Message = (DtMsg.Rows[0][1].ToString());
            F.Brn = Model.Brn;

            return F;
        }

        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/payment")]
        public SIPayRes Payment([FromBody] PaymentRequest Model, int ServiceID)
        {

            if (ServiceID == 651)
            {
                Model.BillingAccount = "4-" + Model.BillingAccount;
            }
            else if (ServiceID == 909)
            {
                Model.BillingAccount = "1-" + Model.BillingAccount;
            }
            SIPayRes Response = new SIPayRes();

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            bool isCenterAClassInsrance = false;// Convert.ToBoolean(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                //                              "IsCenterAClassInsrance", LoginedUser.AccountID));

            if (ServiceID == 557 || ServiceID == 558)
                Response = SocialInsurance(LoginedUser, ServiceID, Model);
            else if (ServiceID == 578)
                Response = TalabatRestaurantPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 579)
                Response = UniversityPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 666)
                Response = UniversityPaymentV1(LoginedUser, ServiceID, Model, CI.Name);
            else if (ServiceID == 593 || ServiceID == 596 || ServiceID == 597 || ServiceID == 598 || ServiceID == 599)
                Response = ZahaPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 638)
                return Response = WEMobilePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 317)
                return Response = WeLandLinePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 364 || ServiceID == 365)
                return Response = OrangePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 667)
                return Response = OrangeHybridPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 681)
                return Response = SocialInsurancePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 911 || ServiceID == 912)
                return Response = MasaryPaymentResponse(LoginedUser, ServiceID, Model);
            else if (ServiceID == 777 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 || ServiceID == 906 || ServiceID == 907 || ServiceID == 908
                || ServiceID == 910 || ServiceID == 966 || ServiceID == 967)
                return Response = BeePaymentResponse(LoginedUser, ServiceID, Model);
            else if (ServiceID == 762 || ServiceID == 774 || ServiceID == 767)
                return Response = CustomInstallmentsPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 915)
                return Response = EfinanceCommonPayment(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 115)
                return Response = CairoChamberPayment(LoginedUser, ServiceID, Model);
            else if (isCenterAClassInsrance && (ServiceID == 786 || ServiceID == 644))
                return Response = CustomInsurancePaymentMomkn(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 646 || ServiceID == 909 || ServiceID == 915)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                return Response = CustomInsurancePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 712 || ServiceID == 713)
                return Response = PetroTradePayment(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 96)
                return Response = NewMansouraPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 450 || ServiceID == 651)
                return Response = CustomOnLinePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 614 || ServiceID == 640 || ServiceID == 641 || ServiceID == 642 || ServiceID == 643 || ServiceID == 646 || ServiceID == 753 ||
                    D.ServiceID == 12 || D.ServiceID == 13 || D.ServiceID == 14 || D.ServiceID == 15 || D.ServiceID == 26 ||
                    D.ServiceID == 17 || D.ServiceID == 18 || D.ServiceID == 63 || D.ServiceID == 73 || D.ServiceID == 87)
                Response = OnLinePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 665)
                return Response = AddReading(LoginedUser, ServiceID, Model);
            else if (ServiceID == 711)
                return Response = PetroTradeAddReading(LoginedUser, ServiceID, Model);
            else
                Response = TamkeenLoanPayment(LoginedUser, ServiceID, Model);

            #region Social
            //string TransactionId = "";
            //int NewRequestId = 0, DepositeId=0;
            //decimal TotalAmount = 0, Fees = 0, cBalance;
            //DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 209, LoginedUser.AccountID);

            //if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            //{
            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            //}
            //else
            //{

            //    Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            //    if (D != null)
            //    {
            //        try
            //        {
            //            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
            //            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
            //            TotalAmount = Model.Amount + Fees;

            //            if (!Validates.CheckSSN(Model.BillingAccount))
            //            {
            //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidNationalID, 0, Model.Language);

            //            }
            //            else if (Model.Amount == 0)
            //            {
            //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);


            //            }
            //            else if (Model.Amount % 10 != 0)
            //            {
            //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Model.Language);
            //                DtMsg.Rows[0][1] = "يجب ان تكون القيمة كحد ادني 10 جنيه ومضاعفاتها";
            //            }

            //            else if (TotalAmount > cBalance)
            //            {
            //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Model.Language);
            //            }
            //            else
            //            {
            //                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
            //                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SocialInsurance_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID,  209, TotalAmount, Fees).ToString());
            //                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
            //                DB_Request.UpdateRequestStatus(2, NewRequestId);
            //                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
            //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);

            //            }
            //        }
            //        catch (SqlException sqlex)
            //        {
            //            if (sqlex.Message.Contains(""))
            //            {
            //                if (sqlex.Message.Contains("Cannot insert duplicate key"))

            //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
            //                else
            //                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


            //            }
            //            DB_Request.UpdateRequestStatus(3, NewRequestId);
            //        }
            //    }
            //    else
            //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            //}
            //Response.AddedMoney = Fees.ToString();
            //Response.BalanceNow= DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            //Response.Invoice_num = DepositeId.ToString();
            //Response.TotalWithAddedMoney = TotalAmount.ToString();
            //Response.Total_Amount = Model.Amount.ToString();
            //Response.TransactionId = TransactionId;
            //Response.Message = DtMsg.Rows[0][1].ToString();
            //Response.Code = DtMsg.Rows[0][0].ToString();
            #endregion
            return Response;
        }



        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/transactions/initiate")]
        public VodafoneCashResponse Initiate(int ServiceID, [FromBody] VodafoneCashRequest model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            var VCR = new VodafoneCashResponse();

            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;

            if (ServiceID == 400 || ServiceID == 507)
            {
                VCR = VodafoneCashInitiate(new VodafoneCashRequest
                {
                    Amount = model.Amount,
                    Mobile = model.Mobile,
                    Language = model.Language
                }, LoginedUser.AccountID, ServiceID, LoginedUser.UserId);
            }
            else if (ServiceID == 639)
            {
                VCR = UniversityCashOutInitiate(new UniversityCashOutRequest
                {
                    Amount = model.Amount,
                    Mobile = model.Mobile,
                    Language = model.Language
                }, LoginedUser.AccountID, ServiceID, LoginedUser.UserId);
            }
            else
            {
                VCR.Message = "الخدمه غير صحيحه";
                VCR.Code = -1;
            }

            L = new Logging(JsonConvert.SerializeObject(VCR), ProviderServiceRequestID, 2);
            L.Exeucte();
            return VCR;
        }

        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/transactions/confirm")]
        public VodafoneCashConfirmResponse Confirm(int ServiceID, [FromBody] VodafoneCashRequest model)
        {
            VodafoneCashConfirmResponse VCCR = new VodafoneCashConfirmResponse();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            if (ServiceID == 400 || ServiceID == 507)
            {
                VCCR = VodafoneCashConfirm(new VodafoneCashRequest
                {
                    Amount = model.Amount,
                    Brn = model.Brn,
                    Mobile = model.Mobile,
                    Language = model.Language,
                    HostTransactionId = model.HostTransactionId
                }, LoginedUser.AccountID, ServiceID, LoginedUser.UserId, LoginedUser.ChannelIdentifier);
            }
            else if (ServiceID == 639)
            {
                VCCR = UniversityCashOutConfirm(new UniversityCashOutRequest
                {
                    Brn = model.Brn,
                    Mobile = model.Mobile,
                    Language = model.Language,
                    OTP = model.Data.Where(s => s.key == "OTP").Select(s => s.value).FirstOrDefault() ?? ""
                }, LoginedUser.AccountID, ServiceID, LoginedUser.UserId, LoginedUser.ChannelIdentifier);
            }
            else
            {
                VCCR.Message = "الخدمه غير صحيحه";
                VCCR.Code = -1;
            }
            return VCCR;
        }

        [HttpGet]
        [Tokenization]
        [Route("api/services/{ServiceID}/Denomination")]
        public DenominationResponse Denomination(int ServiceID)
        {

            UserData LoginedUser = new Models.UserData();

            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;


            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            DenominationResponse DR = new DenominationResponse();

            try
            {

                List<Denomination> DL = DB_Denomination.GetDenominationsDetailsByServiceID(ServiceID);
                if (DL.Count > 0)
                {
                    DR.DenominationList = DL;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
                }


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
            }
            DR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            DR.Message = DtMsg.Rows[0][1].ToString();

            return DR;



        }

        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/balances/seed")]
        public UnivercitySeedResponse Seed(int ServiceID, [FromBody] UniversityCashoutSeedListModel model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            var userId = LoginedUser.UserId;
            var accountId = LoginedUser.AccountID;

            //check if logged in account id equals allowed ledger ids
            var allowedAccounts = ConfigurationManager.AppSettings["AllowedLedgerAccounts"] ?? "92349";
            var listofAccounts = allowedAccounts.Split(',');
            if (!listofAccounts.Contains(accountId.ToString()))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NotAllowedToTransfer, 0, model.Language);
                return new UnivercitySeedResponse
                {
                    Message = DtMsg.Rows[0][1].ToString(),
                    Code = int.Parse(DtMsg.Rows[0][0].ToString())
                };
            }

            //check for duplicated accounts
            if (model.Accounts.GroupBy(a => a.AccountId).Any(a => a.Count() > 1))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DuplicatedSeedingAccounts, 0, model.Language);
                return new UnivercitySeedResponse
                {
                    Message = DtMsg.Rows[0][1].ToString(),
                    Code = int.Parse(DtMsg.Rows[0][0].ToString())
                };
            }

            var generalTransferAccount = int.Parse(accountId);//LedgerAccounts.BaniSuifStuffBooksExpensesAccountId;
            var transactions = new List<UniversityCashSeedDTO>();
            if (ServiceID == 639 && model.Accounts.Count > 0)
            {
                try
                {
                    var sumAmount = model.Accounts.Sum(s => s.Amount);
                    //var invalidBalances = api.ApiAccountsCheckbalancesSeedPost(model.Accounts.Select(s => new MomknServices.Models.SwaggerModels.SeedBalancesModel(
                    //        accountId: s.AccountId,
                    //        amount: 100,
                    //        trasnsactionId: 0,
                    //        requestId: 0
                    //    )).ToList());

                    //DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                    //                      , LoginedUser.AccountID, UserId, "", 0, "Seed" + "Api", "", string.Join(", ", invalidBalances), 0);

                    //if (invalidBalances != null && invalidBalances.Count > 0)
                    //{
                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                    //    return new UnivercitySeedResponse
                    //    {
                    //        Message = DtMsg.Rows[0][1].ToString(),
                    //        Code = 401,
                    //        InvalidData = invalidBalances.ToList()
                    //    };
                    //}

                    var sofResponse = api.ApiAccountsAccountIdBalancesBalanceTypeIdGet(generalTransferAccount, 1);
                    if (sofResponse != null && sofResponse.Code == 200)
                    {
                        if ((decimal)sofResponse.TotalAvailableBalance > sumAmount)
                        {

                            model.Accounts.ForEach(data =>
                            {
                                int NewRequestId = DB_Request.AddRequest("0", generalTransferAccount, ServiceID, (float)data.Amount, data.AccountId.ToString(), "");
                                var TransactionId = DB_Transaction.AddTransactions(generalTransferAccount, data.Amount, data.Amount, 0, data.AccountId, ServiceID.ToString(), 0, "", false, NewRequestId).ToString();
                                transactions.Add(new UniversityCashSeedDTO
                                {
                                    AccountId = data.AccountId,
                                    Amount = data.Amount,
                                    RequestId = NewRequestId,
                                    TrasnactionId = int.Parse(TransactionId)
                                });
                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, int.Parse(userId));
                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, $"Update Centers set Balance = Balance - {data.Amount} Where Id = {generalTransferAccount}");
                            });

                            Task.Run(() => api.ApiAccountsAccountIdBalancesSeedPost(generalTransferAccount, transactions.Select(s => new Models.SwaggerModels.SeedBalancesModel
                             (
                                 accountId: s.AccountId,
                                 amount: (double)s.Amount,
                                 requestId: s.RequestId,
                                 trasnsactionId: s.TrasnactionId
                             )).ToList()));

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidBillingAccount, 0, model.Language);
                    }
                }
                catch (Exception ex)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

            }

            return new UnivercitySeedResponse
            {
                Message = DtMsg.Rows[0][1].ToString(),
                Code = int.Parse(DtMsg.Rows[0][0].ToString())
            };
        }


        private SIPayRes SocialInsurance(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes Response = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 209, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (false)
                {
                    try
                    {
                        DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        //DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                        var feesModel = GetServicesFees(ServiceID, Model.Amount.ToString());
                        Fees = decimal.Parse(feesModel.Fees);
                        TotalAmount = Model.Amount + Fees;

                        if (!Validates.CheckSSN(Model.BillingAccount))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidNationalID, 0, Model.Language);

                        }
                        else if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);


                        }
                        else if (Model.Amount % 10 != 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Model.Language);
                            DtMsg.Rows[0][1] = "يجب ان تكون القيمة كحد ادني 10 جنيه ومضاعفاتها";
                        }
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Model.Language);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                        }

                        else if (TotalAmount > cBalance)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Model.Language);
                        }
                        else
                        {
                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                            //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));

                            paymentResponse = send_invoice(Model, ServiceID.ToString());
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SocialInsurance_sendMagic", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID, 209, TotalAmount, decimal.Parse(paymentResponse.AddedMoney), paymentResponse.TransactionId).ToString());
                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                            Response.ProviderTransactionID = DS.ProviderCode;
                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                            commission.Exeucte();
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            Response.AddedMoney = paymentResponse.AddedMoney;
            Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            Response.Invoice_num = DepositeId.ToString();
            Response.TotalWithAddedMoney = (decimal.Parse(paymentResponse.AddedMoney) + TotalAmount).ToString();
            Response.Total_Amount = Model.Amount.ToString();
            Response.TransactionId = TransactionId;
            Response.Message = DtMsg.Rows[0][1].ToString();
            Response.Code = DtMsg.Rows[0][0].ToString();
            return Response;
        }
        private InquiryResponse TamkeenLoanInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();

            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 211, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();

                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Logging Provider Request
                        string Password = PSC[3];
                        PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        L = new Logging(JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();
                        PSC[3] = Password;

                        //Connect Switch
                        //PSC[0] = "http://164.160.104.66:7001/Tamkeen/loan/";
                        URL = PSC[0] + "?requestID=" + ProviderServiceRequestID + "&billingAccount=" + Model.BillingAccount + "&userName=" + PSC[2] + "&password=" + PSC[3];
                        Response = IL_Middleware.Connect(PSC, URL);
                        //Response = "{\"transactionId\":\"225457878465\",\"productOffer\": [{\"name\": \"Addon Offer Name\",\"chargeAmount\": 56500,\"chargeAmountWithTaxes\":59800},{\"name\": \"Addon Offer Name 2\",\"chargeAmount\":6900 ,\"chargeAmountWithTaxes\":7800}]}";

                        //Logging Provider Response
                        L = new Logging(Response, ProviderServiceRequestID, 4);
                        L.Exeucte();
                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (Validates.CheckJSON(Response))
                        {
                            JObject o = JObject.Parse(Response);
                            if (o["code"].ToString() == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                                InList = new List<Models.Invoices>();
                                Invoices Is = new Models.Invoices();
                                Is.Sequence = 1;
                                Is.Amount = decimal.Parse(o["openAmount"].ToString());
                                InList.Add(Is);
                                TotalAmount += Is.Amount;

                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;

                                IR.Data.Add(data.SetData("AccountNumber", o["AccountNumber"].ToString()));
                                IR.Data.Add(data.SetData("BranchNumber", o["BranchNumber"].ToString()));
                                IR.Data.Add(data.SetData("Balance", o["Balance"].ToString()));
                                IR.Data.Add(data.SetData("DueDate", o["DueDate"].ToString()));
                                IR.Data.Add(data.SetData("totalAmount", o["totalAmount"].ToString()));
                                IR.Data.Add(data.SetData("openAmount", o["openAmount"].ToString()));
                                IR.Data.Add(data.SetData("totalPaidAmount", o["totalPaidAmount"].ToString()));
                                IR.Data.Add(data.SetData("penaltyDue", o["penaltyDue"].ToString()));
                                IR.Data.Add(data.SetData("totalPaidAmount", o["totalPaidAmount"].ToString()));
                                IR.Data.Add(data.SetData("penaltyPaid", o["penaltyPaid"].ToString()));
                                IR.Data.Add(data.SetData("loanNumber", o["loanNumber"].ToString()));
                                IR.Data.Add(data.SetData("CustomerName", o["customerName"].ToString()));
                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes TamkeenLoanPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", BranchNumber = "", DueDate = "", AccountNumber = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 211, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {





                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                        }

                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            BranchNumber = o["BranchNumber"].ToString();
                            DueDate = o["DueDate"].ToString();
                            AccountNumber = o["AccountNumber"].ToString();
                            //Model.Amount = decimal.Parse(o["totalAmount"].ToString());
                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (Model.Amount > decimal.Parse(o["Balance"].ToString()))
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, decimal.Parse(o["Balance"].ToString()), D.Interval);
                            }
                            else if (TotalAmount <= cBalance)
                            {


                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                //Logging Client Request
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                Integeration.Instance.GetPSC(PSC, D.ID);
                                //PSC[0] = "http://164.160.104.66:7001/Tamkeen/loan";

                                PaymentLoan PL = new PaymentLoan();
                                PL.accountNumber = o["AccountNumber"].ToString();
                                PL.amount = Model.Amount;
                                PL.billingAccount = Model.BillingAccount;
                                PL.userName = PSC[2];
                                PL.password = PSC[3];
                                PL.requestID = NewRequestId.ToString();

                                //Logging Provider Request
                                L = new Logging(JsonConvert.SerializeObject(PL) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                L.Exeucte();


                                Response = IL_Middleware.Connect(PL, PSC, "", "Basic ");

                                //Logging Provider Response
                                L = new Logging(Response, ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (Validates.CheckJSON(Response))
                                {
                                    o = JObject.Parse(Response);
                                    if (o["code"].ToString() == "200")
                                    {
                                        SPR.ProviderTransactionID = o["providerTransactionID"].ToString();
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "TamkeenLoan_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID, 211, TotalAmount, Fees, AccountNumber, o["providerTransactionID"].ToString(), Response, BranchNumber, DueDate).ToString());
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {

                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (Response.ToLower().Contains("timed out"))
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "TamkeenLoan_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID, 211, TotalAmount, Fees, AccountNumber, "", Response, BranchNumber, DueDate).ToString());
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    //Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), _DenominationID, Convert.ToDecimal(Amount));
                                    //commission.Exeucte();
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        private InquiryResponse TalabatRestaurantInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();

            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 212, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();


                        DataSet RestaurantDataSet = DB.ExecuteDataset(ConnectionString2, "GetRestaurant", Model.BillingAccount, CI.Name);

                        if (RestaurantDataSet.Tables.Count > 0)
                        {
                            if (RestaurantDataSet.Tables[0].Rows.Count > 0)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                //Logging Provider Response
                                L = new Logging("success", ProviderServiceRequestID, 4);
                                L.Exeucte();

                                IR.Data.Add(data.SetData("RestaurantCode", Model.BillingAccount));
                                IR.Data.Add(data.SetData("RestaurantName", RestaurantDataSet.Tables[0].Rows[0]["RestaurantName"].ToString()));
                                IR.Brn = ProviderServiceRequestID;
                            }
                            else
                            {
                                //Logging Provider Response
                                L = new Logging("NotFound", ProviderServiceRequestID, 4);
                                L.Exeucte();

                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
                            }
                        }
                        else
                        {

                            //Logging Provider Response
                            L = new Logging("NotFound", ProviderServiceRequestID, 4);
                            L.Exeucte();

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);

                        }




                    }
                    catch (Exception exp)
                    {
                        //Logging Provider Response
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }

        private SIPayRes TalabatRestaurantPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes Response = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 212, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    try
                    {
                        DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                        TotalAmount = Model.Amount + Fees;


                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);


                        }


                        else if (TotalAmount > cBalance)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Model.Language);
                        }
                        else
                        {


                            if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);
                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Talabat_send", Model.Brn, Model.Amount, UserId, LoginedUser.AccountID, ServiceID, Fees, Model.BillingAccount).ToString());
                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                DB_Request.UpdateRequestStatus(2, NewRequestId);
                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                                Response.ProviderTransactionID = DepositeId.ToString();
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                commission.Exeucte();
                            }
                        }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            Response.AddedMoney = Fees.ToString();
            Response.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            Response.Invoice_num = DepositeId.ToString();
            Response.TotalWithAddedMoney = TotalAmount.ToString();
            Response.Total_Amount = Model.Amount.ToString();
            Response.TransactionId = TransactionId;
            Response.Message = DtMsg.Rows[0][1].ToString();
            Response.Code = DtMsg.Rows[0][0].ToString();
            return Response;
        }

        private InquiryResponse UniversityInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            string BillingAccountType = "";
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            SwitchInquiryResponse SIRS = new SwitchInquiryResponse();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else
                {



                    try
                    {
                        if (Model.Data != null)
                        {
                            foreach (var item in Model.Data)
                            {
                                if (item.key == "BillingAccountType")
                                {
                                    BillingAccountType = item.value;
                                    break;
                                }

                            }
                        }

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Logging Provider Request
                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                        PSC[3] = IL_Middleware.GetToken(ServiceID);


                        SwitchInquiryRequest SIR = new SwitchInquiryRequest();
                        SIR.billingAcctNumber = Model.BillingAccount;
                        SIR.data.Add(new SwitchData() { key = "billingAcctTypeId", value = BillingAccountType });
                        // SIR.data.Add(new SwitchData() { key = BillingAccountType, value = "billingAcctTypeId" });

                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://164.160.104.136:8087/momknswitch/api/v1.0/";
                        Response = IL_Middleware.Connect(SIR, PSC, "services/" + 2 + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(Response, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (Validates.CheckJSON(Response))
                        {
                            JObject o = JObject.Parse(Response);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponse>(Response);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                int Count = DB_Request.CheckDuplicateRequest(579, 4, Model.BillingAccount, SIRS.totalAmount);

                                if (Count == 0)
                                {


                                    InList = new List<Models.Invoices>();

                                    foreach (var item in SIRS.invoices)
                                    {
                                        List<SwitchData> SD = new List<SwitchData>();
                                        SD = item.data;
                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.sequence;
                                        Is.Amount = item.amount;
                                        foreach (var data in SD)
                                        {
                                            Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }

                                        InList.Add(Is);
                                    }


                                    TotalAmount = SIRS.totalAmount;
                                    IR.Data = SIRS.data;
                                    IR.Brn = ProviderServiceRequestID;
                                    IR.Invoices = InList;
                                    IR.TotalAmount = TotalAmount;

                                }
                                else
                                {
                                    //Update ProviderServiceRequestStatus
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoBillsFound, 0, CI.Name);
                                    //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                }

                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes UniversityPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {


                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                        }

                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            SwitchInquiryResponse SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponse>(ProviderResponse);
                            Model.Amount = SIRS.totalAmount;
                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    Integeration.Instance.GetPSC(PSC, D.ID);
                                    //PSC[0] = "http://164.160.104.136:8087/momknswitch/api/v1.0/";

                                    SwitchPaymentRequest SPRT = new SwitchPaymentRequest();
                                    SPRT.amount = Model.Amount;
                                    SPRT.uuid = NewRequestId.ToString();
                                    SPRT.invoices = SIRS.invoices;
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //SPRT.data = new List<SwitchData>() { new SwitchData() { key = "sequence", value = item.sequence.ToString() } };
                                        SPRT.data.Add(new SwitchData() { key = "sequence", value = item.sequence.ToString() });
                                    }

                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);

                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";
                                    if (PR.Code == 200)
                                    {
                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponse SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponse>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {
                                            string EducationYear = SIRS.invoices[0].data.Where(f => f.key == "year_descr_ar").Select(x => x.value).FirstOrDefault();
                                            string FacultyName = SIRS.invoices[0].data.Where(f => f.key == "fac_name").Select(x => x.value).FirstOrDefault();
                                            string StudentName = SIRS.data.Where(f => f.key == "stud_name").Select(x => x.value).FirstOrDefault();
                                            string SSN = SIRS.data.Where(f => f.key == "NATIONAL_NUMBER").Select(x => x.value).FirstOrDefault();
                                            string StudentCode = SIRS.data.Where(f => f.key == "STUD_CODE").Select(x => x.value).FirstOrDefault();
                                            string Section = SIRS.invoices[0].data.Where(f => f.key == "as_node_des").Select(x => x.value).FirstOrDefault();
                                            string StudyNature = SIRS.invoices[0].data.Where(f => f.key == "ED_CODE_STUDY_NATURE_DESC").Select(x => x.value).FirstOrDefault();

                                            SPR.ProviderTransactionID = NewRequestId.ToString();
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "University_send_v1", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, EducationYear, FacultyName, StudentName, SSN, StudentCode, Section, StudyNature, NewRequestId).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {
                                        string EducationYear = SIRS.invoices[0].data.Where(f => f.key == "year_descr_ar").Select(x => x.value).FirstOrDefault();
                                        string FacultyName = SIRS.invoices[0].data.Where(f => f.key == "fac_name").Select(x => x.value).FirstOrDefault();
                                        string StudentName = SIRS.data.Where(f => f.key == "stud_name").Select(x => x.value).FirstOrDefault();
                                        string SSN = SIRS.data.Where(f => f.key == "NATIONAL_NUMBER").Select(x => x.value).FirstOrDefault();
                                        string StudentCode = SIRS.data.Where(f => f.key == "STUD_CODE").Select(x => x.value).FirstOrDefault();
                                        string Section = SIRS.invoices[0].data.Where(f => f.key == "as_node_des").Select(x => x.value).FirstOrDefault();
                                        string StudyNature = SIRS.invoices[0].data.Where(f => f.key == "ED_CODE_STUDY_NATURE_DESC").Select(x => x.value).FirstOrDefault();

                                        SPR.ProviderTransactionID = NewRequestId.ToString();
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "University_send_v1", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, EducationYear, FacultyName, StudentName, SSN, StudentCode, Section, StudyNature, NewRequestId).ToString());
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_PendingRequest.AddPendingRequest(NewRequestId, int.Parse(TransactionId), Model.BillingAccount, DepositeId, 3, ServiceID, Model.Amount, Model.Brn, null, JsonConvert.SerializeObject(SPRT));

                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }


        private InquiryResponse OnLineInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else
                {



                    try
                    {
                        //if (Model.Data != null)
                        //{
                        //    foreach (var item in Model.Data)
                        //    {
                        //        if (item.key == "BillingAccountType")
                        //        {
                        //            BillingAccountType = item.value;
                        //            break;
                        //        }

                        //    }
                        //}


                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);


                        //Logging Provider Request
                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                        PSC[3] = IL_Middleware.GetToken(ServiceID);


                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        if (ServiceID == 579 || ServiceID == 641 || ServiceID == 642 || ServiceID == 643)
                            SIR.extraData.Add(new SwitchData() { key = "billingAcctTypeId", value = Model.Data.Where(f => f.key == "BillingAccountType").Select(x => x.value).FirstOrDefault() });
                        //For TAQA
                        else if (ServiceID == 450)
                        {
                            SIR.extraData.Add(new SwitchData() { key = "currentReading", value = Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault() });
                            SIR.extraData.Add(new SwitchData() { key = "terminalId", value = LoginedUser.ChannelIdentifier });
                        }
                        //For SmartMeter
                        else if (ServiceID == 640)
                        {
                            SIR.extraData.Add(new SwitchData() { key = "terminalId", value = LoginedUser.ChannelIdentifier });
                        }
                        else if (D.ServiceID == 89)
                        {
                            //For Nat Gaz
                            if (!string.IsNullOrEmpty(Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault()))
                                SIR.extraData.Add(new SwitchData() { key = "currentReading", value = Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault() });
                            if (!string.IsNullOrEmpty(Model.Data.Where(f => f.key == "MeterNo").Select(x => x.value).FirstOrDefault()))
                                SIR.extraData.Add(new SwitchData() { key = "meterNo", value = Model.Data.Where(f => f.key == "MeterNo").Select(x => x.value).FirstOrDefault() });
                            if (!string.IsNullOrEmpty(Model.Data.Where(f => f.key == "Amount").Select(x => x.value).FirstOrDefault()))
                                SIR.extraData.Add(new SwitchData() { key = "amount", value = Model.Data.Where(f => f.key == "Amount").Select(x => x.value).FirstOrDefault() });
                        }
                        else if (D.ServiceID == 87)
                        {
                            //For Syndicate Cinematic
                            SIR.extraData.Add(new SwitchData() { key = "serviceId", value = DS.ProviderCode });

                        }


                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                                InList = new List<Models.Invoices>();

                                if (SIRS.invoices != null)
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //List<SwitchData> SD = new List<SwitchData>();

                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.id;
                                        Is.Amount = item.openAmount;
                                        if (CI.Name == "en")
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString() });
                                        else
                                            Is.Data.Add(new data() { key = "القيمة الاصلية", value = item.amount.ToString() });
                                        if (item.extraData != null)
                                        {

                                            foreach (var data in item.extraData)
                                            {
                                                if (CI.Name != "en")
                                                {
                                                    if (data.key == "invoiceDate")
                                                        data.key = "تاريخ اقدم فاتورة مسددة";
                                                }
                                                Is.Data.Add(new data() { key = data.key, value = data.value });

                                            }
                                        }
                                        InList.Add(Is);
                                    }


                                TotalAmount = SIRS.totalAmount;

                                //Convert To PascalCase 
                                if (SIRS.extraData != null)
                                    foreach (var item in SIRS.extraData)
                                    {
                                        if (CI.Name == "en")
                                            item.key = item.key.Replace(item.key[0].ToString(), item.key[0].ToString().ToUpper());
                                        else
                                        {

                                            if (item.key == "customerName")
                                                item.key = "اسم العميل";
                                            else if (item.key == "mobileNumber")
                                                item.key = "الموبايل";
                                            else if (item.key == "billerServiceName")
                                                item.key = "اسم الخدمة";
                                            else if (item.key == "tripDescription")
                                                item.key = "وصف الرحلة";
                                            else if (item.key == "nationalId")
                                                item.key = "الرقم القومي";
                                            else if (item.key == "billingAccount" && D.ServiceID == 19)
                                                item.key = "كود المشترك";
                                            else if (item.key == "billingAccount" && ServiceID == 450)
                                                item.key = "رقم السداد الإلكتروني";
                                            else if (item.key == "billingAccount" && D.ServiceID == 89)
                                                item.key = "الرقم المرجعي";
                                            else if (item.key == "billingAccount" && D.ServiceID == 87)
                                                item.key = "رقم العضوية";
                                            else if (item.key == "totalCount")
                                                item.key = "عدد الفواتير المسددة";
                                            else if (item.key == "invoiceDate")
                                                item.key = "تاريخ اقدم فاتورة مسددة";
                                            else if (item.key == "toDate")
                                                item.key = "تاريخ اجدد فاتورة مسددة";
                                        }

                                    }


                                if (SIRS.extraData != null)
                                    IR.Data = SIRS.extraData;
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;

                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.StatusCode, DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private InquiryResponse CustomOnLineInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
                }
                else
                {
                    try
                    {
                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        IR = Taqa_NatGas_Inquiry_Result(ServiceID, Model);

                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                        L.Exeucte();

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (IR.Code == 200)
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatusMagic(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId), IR.Brn);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            //DtMsg = DB_MessageMapping.GetMessage(PR.StatusCode, DS.ServiceProviderID, CI.Name);
                        }
                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            //IR.Brn = ProviderServiceRequestID;
            IR.Code = !string.IsNullOrEmpty(IR.Code.ToString()) ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, ((int)LogTypeID.MyResponseInquire));
            L.Exeucte();

            return IR;
        }
        private SIPayRes OnLinePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Sequence = "", CustomerName = "", Details = "", MobileNumber = "", ProviderResponse = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            List<int> SequenceBill = new List<int>();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {


                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }

                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }
                        //For SmartMeter & CashCollection
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (D.Inquirable)
                        {
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());
                            //For Syndicate Cinematic & Nat Gas
                            if (D.ServiceID == 87 || D.ServiceID == 62)
                            {
                                if (Model.Amount != SIRS.totalAmount)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.AmountNotMatched, 0, CI.Name);
                                    flag = false;
                                }
                            }
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        if (flag)
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            if (D.Inquirable)
                            {


                                //if(ServiceID!=641 && ServiceID!=642)
                                //Model.Amount = SIRS.totalAmount;
                                //For GoBus
                                if (ServiceID == 646)
                                    Details = SIRS.extraData.Where(f => f.key == "tripDescription").Select(x => x.value).FirstOrDefault();
                                else if (D.ServiceID == 84)
                                    MobileNumber = SIRS.extraData.Where(f => f.key == "mobileNumber").Select(x => x.value).FirstOrDefault();
                                else if (D.ServiceID != 39 && D.ServiceID != 40)
                                    CustomerName = SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();
                                Sequence = Model.Data.Where(f => f.key == "Sequence").Select(x => x.value).FirstOrDefault();
                                if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                                {
                                    Model.Amount = 0;
                                    SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();
                                    for (int i = 0; i < SequenceBill.Count; i++)
                                    {
                                        Model.Amount += SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();
                                        //Model.Amount +=decimal.Parse( SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.amount).FirstOrDefault());
                                    }
                                }

                                //For Rc-Cola-Cassbana
                                if (DS.OldServiceId == 221)
                                {
                                    Details = "1669^" + D.Name;
                                    Details += "|1677^" + SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();
                                    Details += "|1671^" + MobileNumber;
                                }
                                else if (DS.OldServiceId == 223)
                                {
                                    Details = "1670^" + Details;
                                }
                                //For Nat Gas
                                else if (DS.OldServiceId == 225)
                                {
                                    Details = "1673^" + SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();
                                    Details += "|1674^" + SIRS.extraData.Where(f => f.key == "toDate").Select(x => x.value).FirstOrDefault();
                                    Details += "|1675^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("invoiceDate")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                    Details += "|1676^" + SIRS.extraData.Where(f => f.key == "totalCount").Select(x => x.value).FirstOrDefault();
                                }
                            }
                            else
                            {
                                CustomerName = Model.Data.Where(f => f.key == "CustomerName").Select(x => x.value).FirstOrDefault();
                            }




                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    Integeration.Instance.GetPSC(PSC, D.ID);


                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                                    //if (SIRS.invoices!=null)
                                    //foreach (var item in SIRS.invoices)
                                    //{
                                    //    //SPRT.data = new List<SwitchData>() { new SwitchData() { key = "sequence", value = item.sequence.ToString() } };
                                    //    Sequence = item.id + ",";
                                    //}

                                    //To Check Sequence if not null
                                    if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 1)
                                        SPRT.extraData.Add(new SwitchData() { key = "sequence", value = Sequence });

                                    //To add billingAcctTypeId
                                    if (ServiceID == 579 || ServiceID == 641 || ServiceID == 642 || ServiceID == 643)
                                        SPRT.extraData.Add(new SwitchData() { key = "billingAcctTypeId", value = Model.Data.Where(f => f.key == "BillingAccountType").Select(x => x.value).FirstOrDefault() });

                                    if (SIRS.extraData != null)
                                        foreach (var item in SIRS.extraData)
                                        {
                                            SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                            if (Model.Data.Where(f => f.key == "MobileNumber").Select(x => x.value).FirstOrDefault() != null)
                                                SPRT.extraData.Add(new SwitchData() { key = "phoneNumber", value = Model.Data.Where(f => f.key == "MobileNumber").Select(x => x.value).FirstOrDefault() });
                                            // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }
                                    if (D.ServiceID == 87)
                                    {
                                        SPRT.extraData.Add(new SwitchData() { key = "serviceId", value = DS.ProviderCode });
                                        //For Syndicate Cinematic
                                        //DS.ProviderCode = "42";
                                    }
                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);


                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";
                                    if (PR.Code == 200)
                                    {

                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {
                                            if (!string.IsNullOrEmpty(SPRS.providerTransactionId))
                                            {
                                                if (DS.OldServiceId == 219)
                                                    Details += "|1667^" + SPRS.providerTransactionId;
                                                else if (DS.OldServiceId == 220)
                                                    Details += "|1668^" + SPRS.providerTransactionId;
                                            }
                                            if (DS.OldServiceId == 224)
                                                Details += "|1672^" + D.Name;

                                            SPR.ProviderTransactionID = SPRS.providerTransactionId;
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {
                                        //For
                                        if (DS.OldServiceId == 224)
                                            Details += "|1672^" + D.Name;
                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, "", D.Name, Details));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        //For NAT Gas
                                        //if (ServiceID == 651)
                                        //    DB_PendingRequest.AddPendingRequest(NewRequestId, int.Parse(TransactionId), Model.BillingAccount, DepositeId, 3, ServiceID);
                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }


        private SIPayRes CustomOnLinePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", CustomerName = "", Details = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            //ProviderResponse PR = new ProviderResponse();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);
                }
                else
                {
                    try
                    {
                        var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.MyResponseInquire));
                        InquiryResponse inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(inquiryResponseString);
                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }

                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }
                        //For SmartMeter & CashCollection
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (flag)
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            var feesModel = DB_Fee.GetFees(ServiceID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = inquiryResponse.TotalAmount + Fees;

                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    //Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                    Model.Brn = inquiryResponse.Brn;
                                    Model.localDate = DateTime.Now;
                                    SPR = send_invoice(Model, ServiceID.ToString());

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";
                                    if (SPR.Code == "200")
                                    {
                                        SPR.ProviderTransactionID = SPR.TransactionId;
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details, SPR.TransactionId).ToString());
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }

                                    else if (SPR.Code == "-200")
                                    {
                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, "", D.Name, Details, SPR.TransactionId));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPR.Code), DS.ServiceProviderID, CI.Name);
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            //SPR.TotalWithAddedMoney = TotalAmount.ToString();
            //SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(SPR.Message) ? SPR.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(SPR.Code) ? SPR.Code : DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }


        private InquiryResponse ZahaInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {

            InquiryResponse IR = new InquiryResponse();
            StringBuilder sb = new StringBuilder();
            var filePath = @"C:\DB\Bein-bee.txt";
            sb.Append(Environment.NewLine + " Anonymous>>> " + ServiceID + " User>>> " + LoginedUser.AccountID + " Billing Account " + Model.BillingAccount + " " + Model.NationalId);
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 215, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {




                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));



                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();

                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Logging Provider Request



                        InquiryZaha IZ = new InquiryZaha();
                        IZ.billingAccount = Model.BillingAccount;
                        IZ.data.Add(new SwitchData() { key = "SyndicateId", value = DS.ProviderCode });
                        IZ.password = PSC[3];
                        IZ.userName = PSC[2];
                        IZ.requestID = ProviderServiceRequestID;

                        string Password = PSC[3];
                        PSC[3] = string.Empty;// Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(IZ) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();
                        PSC[3] = string.Empty;//Password;


                        //Connect Switch
                        //PSC[0] = "http://164.160.104.137:8087/momknswitch/api/v1.0/";
                        Response = string.Empty;// IL_Middleware.Connect(IZ, PSC, "inquiry", "");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(Response, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (false)
                        {
                            JObject o = JObject.Parse(Response);

                            if (o["code"].ToString() == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                InList = new List<Models.Invoices>();
                                Invoices Is = new Models.Invoices();
                                Is.Sequence = 1;
                                Is.Amount = decimal.Parse(o["totalAmount"].ToString());
                                InList.Add(Is);


                                IR.Data.Add(data.SetData("registrationNumber", o["registrationNumber"].ToString()));
                                IR.Data.Add(data.SetData("name", o["name"].ToString()));
                                IR.Data.Add(data.SetData("medicalNumber", o["medicalNumber"].ToString()));
                                IR.Data.Add(data.SetData("spouses", o["spouses"].ToString()));
                                IR.Data.Add(data.SetData("parents", o["parents"].ToString()));
                                IR.Data.Add(data.SetData("children", o["children"].ToString()));
                                if ((o["mobileNumber"] != null))
                                    IR.Data.Add(data.SetData("mobileNumber", o["mobileNumber"].ToString()));
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = decimal.Parse(o["totalAmount"].ToString());

                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));

                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
                        }





                    }
                    catch (Exception exp)
                    {
                        //Logging Provider Response
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }

        private SIPayRes ZahaPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Details = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 215, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {





                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);

                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            Model.Amount = decimal.Parse(o["totalAmount"].ToString());

                            //Model.Amount = decimal.Parse(o["totalAmount"].ToString());
                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {


                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                //Logging Client Request
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);


                                api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));


                                Integeration.Instance.GetPSC(PSC, D.ID);
                                //PSC[0] = "http://164.160.104.66:7001/Elgameya/api";

                                PaymentZaha PZ = new PaymentZaha();
                                PZ.amount = Model.Amount;
                                PZ.billingAccount = Model.BillingAccount;
                                PZ.data.Add(new SwitchData() { key = "SyndicateId", value = DS.ProviderCode });
                                PZ.data.Add(new SwitchData() { key = "brn", value = o["brn"].ToString() });
                                PZ.userName = PSC[2];
                                PZ.password = PSC[3];
                                PZ.requestID = NewRequestId;

                                string Password = PSC[3];
                                PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                //Logging Provider Request
                                L = new Logging(JsonConvert.SerializeObject(PZ) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                L.Exeucte();

                                PSC[3] = Password;

                                Response = IL_Middleware.Connect(PZ, PSC, "payment", "Basic ");

                                try
                                {
                                    Details += "|1681^" + o["name"].ToString();
                                    Details += "|1682^" + o["medicalNumber"].ToString();
                                    Details += "|1683^" + o["spouses"].ToString();
                                    Details += "|1684^" + o["children"].ToString();
                                    Details += "|1685^" + o["parents"].ToString();
                                    if ((o["mobileNumber"] != null))
                                        Details += "|1686^" + o["mobileNumber"].ToString();
                                    Details += "|1687^" + Model.BillingAccount;
                                }
                                catch
                                { }

                                //Logging Provider Response
                                L = new Logging(Response, ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (Validates.CheckJSON(Response))
                                {
                                    o = JObject.Parse(Response);
                                    if (o["code"].ToString() == "200")
                                    {
                                        SPR.ProviderTransactionID = o["providerTransactionID"].ToString();
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Zaha_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.Name, 215, TotalAmount, Fees, o["providerTransactionID"].ToString(), Response, Details).ToString());
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {

                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["code"].ToString()), DS.ServiceProviderID, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (Response.ToLower().Contains("timed out"))
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Zaha_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.Name, 215, TotalAmount, Fees, "", Response, Details).ToString());
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }

        private VodafoneCashResponse VodafoneCashInitiate(VodafoneCashRequest model, string accountId, int serviceId, string userId)
        {
            string AccountMSISDN = "";
            var VCR = new VodafoneCashResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 200, accountId);
            Denomination D = DB_Denomination.GetDenominationsDetails(serviceId);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]) || D.Status == 0)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);

            }
            else if ((model.Amount < D.MinValue || model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);

            }
            else
            {
                int ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.Mobile, null, serviceId, int.Parse(userId));
                if (!string.IsNullOrEmpty(model.Mobile) && Validates.CheckMobileNumber(model.Mobile) && model.Amount != 0)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(serviceId);



                    VCR.Brn = ProviderServiceRequestID;
                    //Logging Client Request
                    L = new Logging(JsonConvert.SerializeObject(model) + "-DenominationID:" + serviceId, ProviderServiceRequestID, 1);
                    L.Exeucte();

                    //Connect Switch
                    string[] PSC = new string[4];
                    Integeration.Instance.GetPSC(PSC, serviceId);
                    VodafoneCashLogin VCL = new VodafoneCashLogin();
                    VCL.password = PSC[3];
                    VCL.username = PSC[2];
                    string Response = IL_Middleware.Connect(VCL, PSC, "login", "Basic ");
                    //string Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\",\"data\": {\"username\": \"backend\", \"token\":\"eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJiYWNrZW5kIiwicm9sZXMiOlsiVVNFUiIsIkNBU0hJTiIsIkNBU0hPVVQiXSwiaWF0IjoxNjE0NzM1MTgzLCJleHAiOjE2MTQ3MzU1NDN9.QqjYVMN7c5YEs5mvBmPdfVP2_X4sJVMx5-1UHoOwFUk\"},\"responseDate\": \"03/03/2021 03:33:03\", \"details\": null}";
                    if (Validates.CheckJSON(Response))
                    {
                        JObject o = JObject.Parse(Response);
                        if (o["responseCode"].ToString() == "200")
                        {
                            string data = o["data"].ToString();
                            JObject oToken = JObject.Parse(data);
                            string token = oToken["token"].ToString();
                            VodafoneCashIn VCI = new VodafoneCashIn();
                            VCI.amount = model.Amount;
                            VCI.mobile = model.Mobile;
                            VCI.requestId = ProviderServiceRequestID;
                            AccountMSISDN = DB_CashServiceAccountInfo.GetCashServiceAccountInfo(int.Parse(accountId), 1);
                            if (!string.IsNullOrEmpty(AccountMSISDN))
                            {
                                VCI.agentmsisdn = AccountMSISDN;
                                VCI.pin = DB_SystemConfiguration.GetSystemConfiguration(2).Value;
                            }
                            else
                            {
                                VCI.agentmsisdn = DB_SystemConfiguration.GetSystemConfiguration(4).Value;
                                VCI.pin = DB_SystemConfiguration.GetSystemConfiguration(3).Value;
                            }
                            //Logging Provider Request
                            PSC[3] = PSC[3].PadLeft(PSC[3].Length * 2, '*').Substring(0, PSC[3].Length);
                            L = new Logging(JsonConvert.SerializeObject(VCI) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                            L.Exeucte();

                            PSC[3] = token;
                            //PSC[3] = "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJiYWNrZW5kIiwicm9sZXMiOlsiQURNSU4iLCJVU0VSIiwiQ0FTSElOIiwiQ0FTSE9VVCJdLCJpYXQiOjE2MjMxMDYyODQsImV4cCI6MTYyMzEwNjY0NH0.IfzMY-xy9vIn4LonA2PDwmct6Ly7-j5jyq7pLwzWXhM";
                            if (serviceId == 400)
                            {
                                //PSC[0] = "http://164.160.104.66:8087/momknswitch/api/v1.0/";
                                Response = IL_Middleware.Connect(VCI, PSC, "services/" + serviceId + "/cashin", "Bearer ");
                                //Response = "{\"statusCode\": 200, \"statusMessage\": \"Cash in initiated successfully\", \"providerTransactionId\": \"082051486444\"}";
                            }
                            else
                            {
                                //PSC[0]= "http://localhost:8581/vodafone/";
                                Response = IL_Middleware.Connect(VCI, PSC, "services/" + serviceId + "/cashout", "Bearer ");
                                //Response = "{\"statusCode\": \"200\",\"statusMessage\": \"Cash out initiated successfully\",\"providerTransactionId\": \"082051486444\"}";
                            }
                            //Logging Provider Response
                            L = new Logging(Response, ProviderServiceRequestID, 4);
                            L.Exeucte();

                            if (Validates.CheckJSON(Response))
                            {
                                o = JObject.Parse(Response);
                                if (o["statusCode"].ToString() == "200")
                                {
                                    //Add ProviderServiceResponse
                                    int ProviderServiceReponseID = DB_ProviderServiceResponse.AddProviderServiceReponse(ProviderServiceRequestID, model.Amount);
                                    DB_InquiryBill.AddInquiryBill(ProviderServiceReponseID, 1, model.Amount);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(userId));
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["statusCode"].ToString()), DS.ServiceProviderID, model.Language);
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                                }
                            }
                            else
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                            }
                        }
                        else
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                    }
                    else
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                    }
                }
                else if (!Validates.CheckMobileNumber(model.Mobile))
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, model.Language);
                }
                else if (model.Amount == 0)
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                }
                else
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, model.Language);
                }
            }
            return new VodafoneCashResponse
            {
                Brn = VCR.Brn,
                Message = DtMsg.Rows[0][1].ToString(),
                Code = int.Parse(DtMsg.Rows[0][0].ToString())
            };
        }
        private VodafoneCashConfirmResponse VodafoneCashConfirm(VodafoneCashRequest model, string accountId, int serviceId, string userId, string channelIdentifier)
        {
            string AccountMSISDN = "", TransactionId = "0";
            var VCCR = new VodafoneCashConfirmResponse();

            decimal added_money = 0, total_inv = 0;
            int RequestStatus = 0, ProviderServiceRequestID = 0;
            bool flag = true;
            string[] PSC = new string[4];
            ProviderResponse PR = new ProviderResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 200, accountId);
            Denomination D = DB_Denomination.GetDenominationsDetails(serviceId);
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]) || D.Status == 0)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }

            else
            {
                Integeration.Instance.GetPSC(PSC, serviceId);
                VodafoneCashLogin VCL = new VodafoneCashLogin();
                VCL.password = PSC[3];
                VCL.username = PSC[2];

                //DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                //D = DB_Denomination.GetDenominationsDetails(serviceId);
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(serviceId);
                VCCR.ServiceName = D.Name;



                if (model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, model.Brn, 2, serviceId, int.Parse(userId)) > 0)
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                else
                {
                    model.Mobile = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(model.Brn, int.Parse(userId), serviceId);
                    if (!string.IsNullOrEmpty(model.Mobile))
                    {

                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.Mobile, model.Brn, serviceId, int.Parse(userId));

                        List<InquiryBill> IBList = DB_InquiryBill.GetInquiryBillSequence(model.Brn);
                        foreach (var item in IBList)
                        {
                            model.Amount = item.Amount;
                            break;
                        }

                        DB_Fee.GetFees(D.ID, model.Amount, int.Parse(accountId), out added_money);

                        total_inv = model.Amount + added_money;
                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(accountId)).ToString());
                        if (total_inv > cBalance && serviceId == 400)
                            flag = false;
                        else if (serviceId != 400)
                            flag = true;
                        //if ((model.Amount < D.MinValue || model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                        //    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                        //    flag = false;
                        //}
                        if (flag)
                        {
                            //Logging Client Request
                            L = new Logging(JsonConvert.SerializeObject(model) + "-DenominationID:" + serviceId, ProviderServiceRequestID, 1);
                            L.Exeucte();

                            //Connect Switch
                            string Response = IL_Middleware.Connect(VCL, PSC, "login", "Basic ");
                            //string Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\",\"data\": {\"username\": \"backend\", \"token\":\"eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJiYWNrZW5kIiwicm9sZXMiOlsiVVNFUiIsIkNBU0hJTiIsIkNBU0hPVVQiXSwiaWF0IjoxNjE0NzM1MTgzLCJleHAiOjE2MTQ3MzU1NDN9.QqjYVMN7c5YEs5mvBmPdfVP2_X4sJVMx5-1UHoOwFUk\"},\"responseDate\": \"03/03/2021 03:33:03\", \"details\": null}";

                            if (Validates.CheckJSON(Response))
                            {
                                JObject o = JObject.Parse(Response);
                                if (o["responseCode"].ToString() == "200")
                                {
                                    string data = o["data"].ToString();
                                    JObject oToken = JObject.Parse(data);
                                    string token = oToken["token"].ToString();



                                    if (flag)
                                    {

                                        //Add New Request
                                        int NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(accountId), serviceId, float.Parse(model.Amount.ToString()), model.Mobile, channelIdentifier);

                                        api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(accountId), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));

                                        VodafoneCashIn VCI = new VodafoneCashIn();
                                        VCI.amount = model.Amount;
                                        VCI.mobile = model.Mobile;
                                        VCI.requestId = model.Brn;
                                        AccountMSISDN = DB_CashServiceAccountInfo.GetCashServiceAccountInfo(int.Parse(accountId), 1);
                                        if (!string.IsNullOrEmpty(AccountMSISDN))
                                        {
                                            VCI.agentmsisdn = AccountMSISDN;
                                            VCI.pin = DB_SystemConfiguration.GetSystemConfiguration(2).Value;
                                        }
                                        else
                                        {
                                            VCI.agentmsisdn = DB_SystemConfiguration.GetSystemConfiguration(4).Value;
                                            VCI.pin = DB_SystemConfiguration.GetSystemConfiguration(3).Value;
                                        }

                                        //Logging Provider Request
                                        PSC[3] = PSC[3].PadLeft(PSC[3].Length * 2, '*').Substring(0, PSC[3].Length);
                                        L = new Logging(JsonConvert.SerializeObject(VCI) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                        L.Exeucte();
                                        PSC[3] = token;

                                        if (serviceId == 400)
                                        {
                                            //PSC[0] = "http://MOMKN-APP.mkn.com:8582/";
                                            PR = IL_Middleware.ConnectSwitch(VCI, PSC, "services/" + serviceId + "/cashinConfirm", "Bearer ");
                                            //Response = "{\"statusCode\": \"200\", \"statusMessage\": \"Cash in confirmed successfully\", \"providerTransactionId\": \"082051486444\"}";
                                        }
                                        else
                                        {
                                            //PSC[0] = "http://localhost:8581/vodafone/";
                                            PR = IL_Middleware.ConnectSwitch(VCI, PSC, "services/" + serviceId + "/cashoutInquiry", "Bearer ");
                                            //Response = "{\"statusCode\": \"200\", \"statusMessage\": \"Cash Out confirmed successfully\", \"providerTransactionId\": \"082051486444\"}";
                                        }

                                        //Logging Provider Response
                                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                        L.Exeucte();

                                        if (PR.Code == 200)
                                        {
                                            o = JObject.Parse(PR.Message);
                                            if (o["statusCode"].ToString() == "200")
                                            {
                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(userId));
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                VCCR.TransactionId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "VodafoneCash_send", NewRequestId, model.Mobile, model.Amount, added_money, userId, PR.Message, o["providerTransactionId"].ToString(), serviceId).ToString());
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(accountId), total_inv, model.Amount, added_money, 0, serviceId.ToString(), VCCR.TransactionId, "", false, NewRequestId).ToString();
                                                VCCR.ProviderTransactionId = o["providerTransactionId"].ToString();
                                                RequestStatus = 2;
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(accountId), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(accountId), D.ID, model.Amount);
                                                commission.Exeucte();

                                                //DB_RequestProviderDetails.AddRequestProviderDetail(NewRequestId, VCCR.ProviderTransactionId);
                                            }

                                            else
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(o["statusCode"].ToString()), DS.ServiceProviderID, model.Language);
                                                try
                                                {
                                                    VCCR.ProviderTransactionId = o["providerTransactionId"].ToString();
                                                    //DB_RequestProviderDetails.AddRequestProviderDetail(NewRequestId, VCCR.ProviderTransactionId);
                                                }
                                                catch
                                                { }
                                                RequestStatus = 3;
                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(accountId), NewRequestId));
                                            }
                                        }
                                        else if (PR.Code == -200)
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(userId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                                            VCCR.TransactionId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "VodafoneCash_send", NewRequestId, model.Mobile, model.Amount, added_money, userId, Response, "", serviceId).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(accountId), total_inv, model.Amount, added_money, 0, serviceId.ToString(), VCCR.TransactionId, "", false, NewRequestId).ToString();
                                            VCCR.ProviderTransactionId = "";
                                            RequestStatus = 4;
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(accountId), D.ID, model.Amount);
                                            commission.Exeucte();
                                        }
                                        else
                                        {
                                            RequestStatus = 3;
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(accountId), NewRequestId));
                                        }
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, int.Parse(userId), ProviderServiceRequestID);

                                    }
                                    else
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                                }
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                            }
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                        }
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                    }
                }
            }

            VCCR.AddedMoney = added_money.ToString();
            VCCR.AddedTime = DateTime.Now.ToString();
            VCCR.Message = DtMsg.Rows[0][1].ToString();
            VCCR.Amount = model.Amount.ToString();
            VCCR.Total_Amount = total_inv.ToString();
            VCCR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(VCCR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }
            return VCCR;
        }
        private VodafoneCashResponse UniversityCashOutInitiate(UniversityCashOutRequest model, string accountId, int serviceId, string userId)
        {
            string message = "";
            decimal fees = 0;
            int fromAccountId = 0;
            string centerName = "";
            var VCR = new VodafoneCashResponse();
            if (model.Amount == 0)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                return new VodafoneCashResponse
                {
                    Brn = VCR.Brn,
                    Message = DtMsg.Rows[0][1].ToString(),
                    Code = int.Parse(DtMsg.Rows[0][0].ToString())
                };
            }

            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 218, accountId);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
                message = DtMsg.Rows[0][1].ToString();
            }
            else
            {
                //int ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.Mobile, null, serviceId, int.Parse(userId));
                if (!string.IsNullOrEmpty(model.Mobile) && Validates.CheckMobileNumber(model.Mobile))
                {
                    L = new Logging(JsonConvert.SerializeObject(model) + "-DenominationID:" + serviceId, ProviderServiceRequestID, 1);
                    L.Exeucte();

                    //Connect SOF
                    var accountData = DB_Center.GetAccountByMobile(model.Mobile).FirstOrDefault();
                    fromAccountId = accountData.Key;
                    centerName = accountData.Value;
                    if (accountData.Value == null)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidBillingAccount, 0, model.Language);
                        return new VodafoneCashResponse
                        {
                            Brn = VCR.Brn,
                            Message = DtMsg.Rows[0][1].ToString(),
                            Code = int.Parse(DtMsg.Rows[0][0].ToString())
                        };
                    }

                    var sofResponse = api.ApiAccountsAccountIdBalancesBalanceTypeIdGet(fromAccountId, 3);

                    if (sofResponse != null && sofResponse.Code == 200)
                    {
                        DB_Fee.GetFees(serviceId, model.Amount, fromAccountId, out fees);
                        if ((model.Amount + fees) <= (decimal)sofResponse.TotalAvailableBalance && (decimal)sofResponse.TotalAvailableBalance > 0)
                        {
                            // send otp
                            string otp = GetData.GenerateRandomNumeric(6);
                            VCR.Brn = DB_CashoutRequests.AddCashoutRequest(0, fromAccountId, int.Parse(accountId), int.Parse(userId), model.Amount, fees, serviceId, otp, 0, CashoutStatus.Initiated, model.Mobile);
                            var sendMessage = $"لتاكيد سحب {model.Amount} ج.م من حسابك برجاء ادخال كلمة السر {otp} ,رسوم الخدمة {fees} ج.م اجمالى ما سيتم خصمه {model.Amount + fees} ج.م رصيدك الحالى {sofResponse.TotalAvailableBalance} ج.م";
                            ProviderSMS.Send(sendMessage, model.Mobile);

                            L = new Logging(JsonConvert.SerializeObject(sofResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                            message = $"برجاء التأكد من العميل علي خصم مبلغ {model.Amount + fees} ج.م و طلب كود التفعيل";
                        }
                        else
                        {
                            //var sendMessage = $"رصيدك الحالي لا يسمح لاكمال العمليه, رصيدك الحالي {sofResponse.TotalAvailableBalance} ج.م";
                            //ProviderSMS.Send(sendMessage, model.Mobile);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                            message = "رصيد العميل لا يسمح";
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        message = DtMsg.Rows[0][1].ToString();
                    }
                }
                else if (!Validates.CheckMobileNumber(model.Mobile))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, model.Language);
                    message = DtMsg.Rows[0][1].ToString();
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, model.Language);
                    message = DtMsg.Rows[0][1].ToString();
                }
            }
            return new VodafoneCashResponse
            {
                Brn = VCR.Brn,
                Message = message,
                Code = int.Parse(DtMsg.Rows[0][0].ToString()),
                Data = new List<data>
                {
                    new data
                    {
                        key = "CenterName",
                        value = centerName
                    }
                }
            };
        }
        private VodafoneCashConfirmResponse UniversityCashOutConfirm(UniversityCashOutRequest model, string accountId, int serviceId, string userId, string channelIdentifier)
        {
            var VCCR = new VodafoneCashConfirmResponse();
            string TransactionId = "0";
            decimal added_money = 0;
            int RequestStatus = 0;
            decimal total_inv = 0;
            int invoiceId = 0;
            var ledgerAccountFees = LedgerAccounts.BaniSuifUniversityFeesAccountId;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 218, accountId);
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(serviceId);
                VCCR.ServiceName = D.Name;

                if (model.Brn == 0 || string.IsNullOrEmpty(model.OTP))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                    VCCR.Message = DtMsg.Rows[0][1].ToString();
                }
                else
                {
                    var requests = DB_CashoutRequests.GetCashoutRequestByID(model.Brn);
                    var request = requests.FirstOrDefault();
                    //Logging Client Request
                    L = new Logging(JsonConvert.SerializeObject(model) + "-DenominationID:" + serviceId, ProviderServiceRequestID, 1);
                    L.Exeucte();

                    if (request != null && request.Status == CashoutStatus.Initiated)
                    {
                        total_inv = request.Amount + request.Fees;
                        added_money = request.Fees;
                        model.Amount = request.Amount;
                        //check OTP
                        var cashoutOTPExpirationTime = int.Parse(ConfigurationManager.AppSettings["CashoutOTPExpirationTime"] ?? "15");
                        if (model.OTP == request.OTP && DateTime.Now.Subtract(request.CreationDate).TotalMinutes <= cashoutOTPExpirationTime)
                        {
                            //Add New Request
                            int NewRequestId = DB_Request.AddRequest("0", int.Parse(accountId), serviceId, (float)request.Amount, request.AccountIDFrom.ToString(), channelIdentifier);
                            try
                            {

                                invoiceId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CashOut_send", accountId, request.AccountIDFrom, request.Amount, request.Fees, D.OldDenominationID));
                                TransactionId = DB_Transaction.AddTransactions(request.AccountIDFrom, request.Amount, request.Amount, 0, int.Parse(accountId), serviceId.ToString(), invoiceId, "", false, NewRequestId).ToString();
                                if (request.Fees > 0)
                                {
                                    var TransactionIdForFees = DB_Transaction.AddTransactions(request.AccountIDFrom, request.Fees, request.Fees, 0, ledgerAccountFees, serviceId.ToString(), invoiceId, "", false, NewRequestId).ToString();
                                    Task.Run(() => api.ApiAccountsManageBalancePost(new Models.SwaggerModels.ManageBalanceDTO
                                    (
                                        amount: (double)request.Fees,
                                        balanceTypeId: 3,
                                        fromAccountId: request.AccountIDFrom,
                                        toAccountId: ledgerAccountFees,
                                        requestId: NewRequestId,
                                        transactionId: int.Parse(TransactionIdForFees)
                                    )));
                                }

                                RequestStatus = 2;
                                Task.Run(() => api.ApiAccountsManageBalancePost(new Models.SwaggerModels.ManageBalanceDTO
                                (
                                    amount: (double)request.Amount,
                                    balanceTypeId: 3,
                                    fromAccountId: request.AccountIDFrom,
                                    toAccountId: int.Parse(accountId),
                                    requestId: NewRequestId,
                                    transactionId: int.Parse(TransactionId)
                                )));



                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(accountId), D.ID, model.Amount);
                                commission.Exeucte();

                                //var sofResponse = api.ApiAccountsAccountIdBalancesBalanceTypeIdGet(request.AccountIDFrom, 3);
                                //if (sofResponse != null)
                                //{
                                //    ProviderSMS.Send($"تم خصم مبلغ {total_inv} ج.م , رصيدك الحالي {sofResponse.TotalAvailableBalance} ج.م", model.Mobile);
                                //}
                                //else
                                //{
                                //    ProviderSMS.Send($"تم خصم مبلغ {total_inv} ج.م", model.Mobile);
                                //}
                                DB_CashoutRequests.AddCashoutRequest(model.Brn, 0, 0, 0, 0, 0, 0, "", int.Parse(TransactionId), CashoutStatus.Confirmed, "");
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                VCCR.Message = DtMsg.Rows[0][1].ToString();
                            }
                            catch (Exception ex)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                VCCR.Message = DtMsg.Rows[0][1].ToString();
                                RequestStatus = 3;
                                //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(userId));
                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(accountId), NewRequestId));
                                DB_CashoutRequests.AddCashoutRequest(model.Brn, 0, 0, 0, 0, 0, 0, "", 0, CashoutStatus.Cancelled, "");
                            }
                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, int.Parse(userId), ProviderServiceRequestID);
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            VCCR.Message = "كود التفعيل غير صحيح من فضلك اعد المحاوله";
                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedRequest, 0, model.Language);
                        VCCR.Message = DtMsg.Rows[0][1].ToString();
                    }




                }

            }

            VCCR.AddedMoney = added_money.ToString();
            VCCR.AddedTime = DateTime.Now.ToString();
            VCCR.TransactionId = invoiceId;
            //VCCR.Message = DtMsg.Rows[0][1].ToString();
            VCCR.Amount = model.Amount.ToString();
            VCCR.Total_Amount = total_inv.ToString();
            VCCR.Code = int.Parse(DtMsg.Rows[0][0].ToString());

            return VCCR;
        }



        private InquiryResponse OrangeInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else
                {



                    try
                    {



                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Logging Provider Request
                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                        PSC[3] = IL_Middleware.GetToken(ServiceID);


                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");




                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                                InList = new List<Models.Invoices>();

                                if (SIRS.invoices != null)
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //List<SwitchData> SD = new List<SwitchData>();

                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.id;
                                        Is.Amount = item.openAmount;
                                        if (CI.Name == "en")
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString() });
                                        else
                                            Is.Data.Add(new data() { key = "القيمة الاصلية", value = item.amount.ToString() });
                                        if (item.extraData != null)
                                        {

                                            foreach (var data in item.extraData)
                                            {
                                                if (CI.Name != "en")
                                                {
                                                    if (data.key == "invoiceDate")
                                                        data.key = "تاريخ اقدم فاتورة مسددة";
                                                }
                                                Is.Data.Add(new data() { key = data.key, value = data.value });

                                            }
                                        }
                                        InList.Add(Is);
                                    }


                                TotalAmount = SIRS.totalAmount;

                                //Convert To PascalCase 
                                if (SIRS.extraData != null)
                                    foreach (var item in SIRS.extraData)
                                    {

                                        item.key = item.key.Replace(item.key[0].ToString(), item.key[0].ToString().ToUpper());
                                    }
                                if (SIRS.extraData != null)
                                    IR.Data = SIRS.extraData;
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;

                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes OrangePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Sequence = "", CustomerName = "", ProviderResponse = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            List<int> SequenceBill = new List<int>();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {


                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }

                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }
                        //For SmartMeter & CashCollection
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (D.Inquirable)
                        {
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());

                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        if (flag)
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            if (D.Inquirable)
                            {

                                Sequence = Model.Data.Where(f => f.key == "Sequence").Select(x => x.value).FirstOrDefault();
                                if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                                {
                                    Model.Amount = 0;
                                    SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();
                                    for (int i = 0; i < SequenceBill.Count; i++)
                                    {
                                        Model.Amount += SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();
                                        //Model.Amount +=decimal.Parse( SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.amount).FirstOrDefault());
                                    }
                                }


                            }
                            else
                            {
                                CustomerName = Model.Data.Where(f => f.key == "CustomerName").Select(x => x.value).FirstOrDefault();
                            }




                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    Integeration.Instance.GetPSC(PSC, D.ID);
                                    //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";

                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");



                                    //To Check Sequence if not null
                                    if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 1)
                                        SPRT.extraData.Add(new SwitchData() { key = "sequence", value = Sequence });


                                    if (SIRS.extraData != null)
                                        foreach (var item in SIRS.extraData)
                                        {
                                            SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                            // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);


                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";
                                    if (PR.Code == 200)
                                    {

                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {


                                            SPR.ProviderTransactionID = SPRS.providerTransactionId;
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            //DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_send_V1", "", Model.BillingAccount, DateTime.Now.ToString(), Model.Amount, Fees, 1, LoginedUser.UserId, ""));
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                            //DB_RequestProviderDetails.AddRequestProviderDetail(NewRequestId, SPR.ProviderTransactionID);
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {

                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Mobinil_egypt_send_V1", "", Model.BillingAccount, DateTime.Now.ToString(), Model.Amount, Fees, 1, LoginedUser.UserId, ""));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }

        private InquiryResponse CustomInstallmentsInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            //ProviderResponse PR = new ProviderResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            int count = 1;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();
                        if (string.IsNullOrEmpty(Model.BillingAccount))
                        {
                            Model.BillingAccount = Model.NationalId;
                        }
                        IR = Taqa_NatGas_Inquiry_Result(ServiceID, Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 

                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                        IR.BillingAccount = Model.BillingAccount;
                        L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                        L.Exeucte();

                        if (IR.Code == 200)
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch (Exception exp)
                    {
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();
            IR.Description = IR.Data?.FirstOrDefault(x => x.key == "CustomerName")?.value + IR.Data?.FirstOrDefault(x => x.key == "NationalNumber")?.value;
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private InquiryResponse CustomInsuranceInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            //ProviderResponse PR = new ProviderResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            Model.Data.Add(new data() { key = "fromDate", value = DateTime.Now.ToString("yyyyMM") });
            Model.Data.Add(new data() { key = "toDate", value = DateTime.Now.AddYears(1).ToString("yyyyMM") });
            int count = 1;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null && ServiceID != 778)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {




                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));



                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();

                        //Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Logging Provider Request



                        //InquiryWEMobile IWM = new InquiryWEMobile();
                        //IWM.msisdn = Model.BillingAccount;
                        //IWM.transactionId = ProviderServiceRequestID.ToString();

                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        //Logging Provider Request
                        //L = new Logging(JsonConvert.SerializeObject(IWM) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        //L.Exeucte();
                        //PSC[3] = Password;


                        //Connect Switch
                        //PSC[0] = "http://164.160.104.137:8087/momknswitch/api/v1.0/";
                        //PR = IL_Middleware.ConnectSwitch(IWM, PSC, "inquiry", "");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";

                        //IR = Taqa_NatGas_Inquiry_Result(ServiceID, Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 
                        string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount.Split('-')[0];

                        string serviceType = string.Empty;

                        if (ServiceID == 775)
                        {
                            serviceType = "RFY";
                            if (!Model.BillingAccount.Contains("-"))
                                Model.BillingAccount = "0128" + GetData.GenerateRandomNumeric(7).ToString() + "-" + Model.BillingAccount;
                            else if (Model.BillingAccount.Contains("-") && !Model.BillingAccount.StartsWith("01"))
                                Model.BillingAccount = Model.BillingAccount.Split('-')[1] + "-" + Model.BillingAccount.Split('-')[0];
                        }
                        else if (ServiceID == 778)
                            serviceType = "PRM";
                        else
                            serviceType = "Pen";

                        if (ServiceID == 651)
                            IR = InsuranceInquiry_IN(55561, Model, efinancerequestId, "NGS");// Taqa_NatGas_Inquiry_Result(ServiceID, Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 
                        else
                            IR = InsuranceInquiry_IN(int.Parse(D.OldDenominationID), Model, efinancerequestId, serviceType);// Taqa_NatGas_Inquiry_Result(ServiceID, Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 



                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                        L.Exeucte();

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (IR.Code == 200)
                        {
                            //InquiryWEMobileResponse IWMR = new JavaScriptSerializer().Deserialize<InquiryWEMobileResponse>(PR.Message);


                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);


                            //InList = new List<Models.Invoices>();

                            //foreach (var item in IWMR.invoiceAmounts)
                            //{
                            //    List<SwitchData> SD = new List<SwitchData>();
                            //    //SD = item.dueDate;
                            //    Invoices Is = new Models.Invoices();
                            //    Is.Sequence = count;
                            //    Is.Amount = decimal.Parse(item.invoiceAmount) / 100;

                            //    //foreach (var data in IWMR.invoiceAmounts)
                            //    //{
                            //    //TempSwitchData = data;
                            //    Is.Data.Add(new data() { key = "dueDate", value = item.dueDate });
                            //    //}


                            //    InList.Add(Is);

                            //    count++;
                            //}








                            //IR.Brn = ProviderServiceRequestID;
                            //IR.Invoices = InList;
                            //IR.TotalAmount = decimal.Parse(IWMR.totalInvoiceAmount) / 100;

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));


                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            //DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }





                    }
                    catch (Exception exp)
                    {
                        //Logging Provider Response
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }

        private InquiryResponse CustomInsuranceInquiryMomkn(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            if (ServiceID == 644)
            {
                Model.Data.Add(new data() { key = "fromDate", value = DateTime.Now.ToString("yyyyMM") });
                Model.Data.Add(new data() { key = "toDate", value = DateTime.Now.AddYears(1).ToString("yyyyMM") });
            }
            else
            {
                Model.Data.Add(new data() { key = "fromDate", value = Convert.ToDateTime(Model.DateFrom).ToString("yyyyMMdd") });
                Model.Data.Add(new data() { key = "toDate", value = Convert.ToDateTime(Model.DateTo).ToString("yyyyMMdd") });
            }
            int count = 1;
            Model.BillingAccount = Model.BillingAccount.Split('-')[0];
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();

                        IR = Taqa_NatGas_Inquiry_Result(ServiceID, Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 
                        IR.Description = IR.Data.FirstOrDefault().value;
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));

                        L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                        L.Exeucte();
                        if (IR.Code == 200)
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch (Exception exp)
                    {
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }
            }
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();
            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes CustomInsurancePaymentMomkn(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            InquiryResponse inquiryResponse = new InquiryResponse();
            string customerName = string.Empty;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                            customerName = inquiryResponse.Data.Where(x => x.key == "CustomerName").FirstOrDefault().value;
                            if (ServiceID == 786)
                            {
                                customerName = customerName.Replace("رقم الشاسيه :", "رقم الشاسيه : \n");
                                customerName = customerName.Replace("\t", "").RemoveExtraSpaces();
                                customerName = customerName.Replace("\\", "\n").Replace("/", "\n");
                                customerName = customerName.Replace("اسم المالك :", "\n");
                            }
                            else if (ServiceID == 644)
                            {
                                customerName = string.Concat(customerName, Environment.NewLine, "رقم المنشأة: ", Model.BillingAccount);
                            }
                            else if (ServiceID == 796)
                            {
                                customerName = Environment.NewLine + "نسخة للعميل" + Environment.NewLine + customerName;
                            }

                            var feesRequest = new FeesRequest()
                            {
                                Amount = Model.Amount,
                                Brn = Model.Brn,
                                ServiceListVersion = "1",
                                Version = "1"
                            };
                            var feesModel = GetFees(feesRequest, ServiceID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;

                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                paymentResponse = send_invoice(Model, ServiceID.ToString());//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                                //Logging Provider Response
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
                                        Thread.Sleep(7000);
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                        if (ds.Tables.Count > 0)
                                        {
                                            if (ds.Tables[0].Rows.Count > 0)
                                            {
                                                if (true)
                                                {
                                                    if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                        }

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendInsuranceMagic",
                                                                                            (ServiceID.ToString()), Model.BillingAccount, string.Empty,
                                                                                             "", "", paymentResponse.Total_Amount, paymentResponse.AddedMoney, 1,
                                                                                             LoginedUser.UserId, "200", paymentResponse.Message, paymentResponse.TransactionId, string.Empty, "", int.Parse(paymentResponse.TransactionId), customerName));

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                        commission.Exeucte();
                                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }
                                else if (paymentResponse.Code == "-300")
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = customerName;
            SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
            SPR.BillingAccount = paymentResponse.BillingAccount;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }
            return SPR;
        }

        private InquiryResponse WEMobileInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {

            InquiryResponse IR = new InquiryResponse();
            //ProviderResponse PR = new ProviderResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            int count = 1;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {




                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));



                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();

                        //Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Logging Provider Request



                        //InquiryWEMobile IWM = new InquiryWEMobile();
                        //IWM.msisdn = Model.BillingAccount;
                        //IWM.transactionId = ProviderServiceRequestID.ToString();

                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        //Logging Provider Request
                        //L = new Logging(JsonConvert.SerializeObject(IWM) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        //L.Exeucte();
                        //PSC[3] = Password;


                        //Connect Switch
                        //PSC[0] = "http://164.160.104.137:8087/momknswitch/api/v1.0/";
                        //PR = IL_Middleware.ConnectSwitch(IWM, PSC, "inquiry", "");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";
                        IR = WE_Inquiry_Result(ServiceID, Model);

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                        L.Exeucte();

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (IR.Code == 200)
                        {
                            //InquiryWEMobileResponse IWMR = new JavaScriptSerializer().Deserialize<InquiryWEMobileResponse>(PR.Message);


                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);


                            //InList = new List<Models.Invoices>();

                            //foreach (var item in IWMR.invoiceAmounts)
                            //{
                            //    List<SwitchData> SD = new List<SwitchData>();
                            //    //SD = item.dueDate;
                            //    Invoices Is = new Models.Invoices();
                            //    Is.Sequence = count;
                            //    Is.Amount = decimal.Parse(item.invoiceAmount) / 100;

                            //    //foreach (var data in IWMR.invoiceAmounts)
                            //    //{
                            //    //TempSwitchData = data;
                            //    Is.Data.Add(new data() { key = "dueDate", value = item.dueDate });
                            //    //}


                            //    InList.Add(Is);

                            //    count++;
                            //}








                            //IR.Brn = ProviderServiceRequestID;
                            //IR.Invoices = InList;
                            //IR.TotalAmount = decimal.Parse(IWMR.totalInvoiceAmount) / 100;

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));


                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            //DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", o["message"].ToString());
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }





                    }
                    catch (Exception exp)
                    {
                        //Logging Provider Response
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }

        private InquiryResponse ABAInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            if (ServiceID == 966 || ServiceID == 967)
            {
                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\Bein-bee.txt";
                sb.Append(Environment.NewLine + " Anonymous>>> " + ServiceID + " User>>> " + LoginedUser.AccountID + " Billing Account " + Model.BillingAccount + " " + Model.NationalId);
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();
            }
            string inputParameter = string.Empty;
            string inputParameter2 = string.Empty;
            inputParameter = Model.BillingAccount;
            if (Model.BillingAccount.StartsWith("-"))
            {
                Model.BillingAccount = Model.BillingAccount.Remove(0, 1);
            }
            if (ServiceID == 901)
            {
                if (!Model.BillingAccount.Contains("-"))
                {
                    inputParameter2 = "012" + GetData.GenerateRandomNumeric(7);
                    inputParameter = Model.BillingAccount;
                }
                else
                {
                    inputParameter2 = Model.BillingAccount.Split('-')[0];
                    inputParameter = Model.BillingAccount.Split('-')[1];
                }
            }
            else if (ServiceID >= 902 && ServiceID <= 907)//contact
            {
                Model.BillingAccount = Model.NationalId;
                inputParameter = Model.BillingAccount;
            }
            InquiryResponse IR = new InquiryResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            int count = 1;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {
                //
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                if (D != null && ServiceID != 908)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();
                        IR = BeeInquiry(ProviderServiceRequestID, inputParameter, inputParameter2, D.NameAr);

                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                        //Logging Provider Response
                        IR.BillingAccount = Model.BillingAccount;
                        L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                        L.Exeucte();

                        if (IR.Code == 200)
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch (Exception exp)
                    {
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();
            IR.Description = "\n" + "تنبيه هام" + "\n" + "يرجي العلم انه لا يوجد تجزئة لهذه الخدمة " + "\n" + IR.Description;
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private InquiryResponse MasaryInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            string inputParameter = Model.BillingAccount;
            string inputParameter2 = "0128" + GetData.GenerateRandomNumeric(7);

            InquiryResponse IR = new InquiryResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            int count = 1;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {
                //
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();
                        IR = MasarySwitchInquiry(ProviderServiceRequestID, inputParameter, inputParameter2, D.NameAr);

                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                        //Logging Provider Response
                        IR.BillingAccount = Model.BillingAccount;
                        L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                        L.Exeucte();

                        if (IR.Code == 200)
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch (Exception exp)
                    {
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();
            IR.Description = "\n" + "تنبيه هام" + "\n" + "يرجي العلم انه لا يوجد تجزئة لهذه الخدمة " + "\n" + IR.Description;
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }

        private SIPayRes WEMobilePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            //ProviderResponse PR = new ProviderResponse();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {


                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            //JObject o = JObject.Parse(ProviderResponse);
                            //InquiryWEMobileResponse IWMR = new JavaScriptSerializer().Deserialize<InquiryWEMobileResponse>(o["Message"].ToString());
                            //Model.Amount = decimal.Parse(IWMR.totalInvoiceAmount) / 100;

                            //Model.Amount = decimal.Parse(o["totalAmount"].ToString());
                            //DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            var feesModel = GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = decimal.Parse(feesModel.Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {


                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                //Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                                //Model.BillingAccount = "01555901676";


                                //Logging Client Request
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);


                                //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));


                                paymentResponse = send_invoice(Model, ServiceID.ToString());
                                //Integeration.Instance.GetPSC(PSC, D.ID);
                                //PSC[0] = "http://164.160.104.66:7001/Elgameya/api";

                                //PaymentWEMobile PWM = new PaymentWEMobile();
                                //PWM.invoiceAmount = (Model.Amount * 100).ToString();
                                //PWM.msisdn = Model.BillingAccount;
                                //PWM.transactionId = ServiceID + "-" + NewRequestId.ToString();

                                //string Password = PSC[3];
                                //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                //Logging Provider Request
                                //L = new Logging(JsonConvert.SerializeObject(PWM) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                //L.Exeucte();

                                //PSC[3] = Password;

                                //Insert CallBack
                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);



                                //PR = IL_Middleware.ConnectSwitch(PWM, PSC, "payment", "Basic ");

                                //Logging Provider Response
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    //o = JObject.Parse(PR.Message);
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
                                        Thread.Sleep(7000);
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                        if (ds.Tables.Count > 0)
                                        {
                                            if (ds.Tables[0].Rows.Count > 0)
                                            {
                                                if (true)
                                                {
                                                    if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                        }

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_sendMagic]", Model.BillingAccount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId));
                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                        commission.Exeucte();
                                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);

                                                    //Integeration.Instance.GetPSC(PSC, D.ID);
                                                    //PSC[0] = "http://10.90.3.158:7001/WEService/rest/services/queryTransaction";

                                                    //CheckStaus CS = new CheckStaus();
                                                    //CS.paymentTransactionId = D.ID + "-" + NewRequestId;
                                                    //CS.transactionId = "ChkTrxn" + D.ID + "-" + NewRequestId;

                                                    //Password = PSC[3];
                                                    //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                                    ////Logging Provider Request
                                                    //L = new Logging(JsonConvert.SerializeObject(CS) + ":" + JsonConvert.SerializeObject(PSC), CheckStatusProviderServiceRequestID, 3);
                                                    //L.Exeucte();

                                                    //PSC[3] = Password;

                                                    //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, +D.ID + "-" + NewRequestId, CheckStatusProviderServiceRequestID, 62);

                                                    //Logging Provider Response
                                                    //L = new Logging(JsonConvert.SerializeObject(PR), CheckStatusProviderServiceRequestID, 4);
                                                    //L.Exeucte();
                                                    //responseString = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);



                                                    //if (PR.Code == 200)
                                                    //{
                                                    //    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                                    //    JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                    //    if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                    //    {

                                                    //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                                    //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, CheckTrxnO["providerPaymentId"].ToString(), PR.Message, ServiceID + "-" + NewRequestId));
                                                    //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                                    //        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                                    //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 2, UserId);
                                                    //        //log_in.brn = CheckTrxnO["providerPaymentId"].ToString();
                                                    //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                    //        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                    //        commission.Exeucte();
                                                    //    }
                                                    //    else
                                                    //    {
                                                    //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);

                                                    //        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 3, UserId);
                                                    //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    //    }

                                                    //}
                                                    //else if (PR.Code == -300 || PR.StatusCode == 720)
                                                    //{
                                                    //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, PR.Message, ServiceID + "-" + NewRequestId));
                                                    //    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                    //    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                    //    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                    //    commission.Exeucte();
                                                    //}

                                                    //else
                                                    //{
                                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
                                                    //    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    //}
                                                }
                                            }
                                            else
                                            {
                                                //Check Status
                                                CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);

                                                //Integeration.Instance.GetPSC(PSC, D.ID);
                                                //PSC[0] = "http://10.90.3.158:7001/WEService/rest/services/queryTransaction";

                                                //CheckStaus CS = new CheckStaus();
                                                //CS.paymentTransactionId = D.ID + "-" + NewRequestId;
                                                //CS.transactionId = "ChkTrxn" + D.ID + "-" + NewRequestId;

                                                //Password = PSC[3];
                                                //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                                ////Logging Provider Request
                                                //L = new Logging(JsonConvert.SerializeObject(CS) + ":" + JsonConvert.SerializeObject(PSC), CheckStatusProviderServiceRequestID, 3);
                                                //L.Exeucte();

                                                //PSC[3] = Password;

                                                //PR = IL_Middleware.ConnectSwitch(CS, PSC, "", "Basic ",  CI.Name);

                                                ////Logging Provider Response
                                                //L = new Logging(JsonConvert.SerializeObject(PR), CheckStatusProviderServiceRequestID, 4);
                                                //L.Exeucte();
                                                //responseString = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);

                                                //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, +D.ID + "-" + NewRequestId, CheckStatusProviderServiceRequestID, 62);

                                                //if (PR.Code == 200)
                                                //{
                                                //    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                                //    JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                //    if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                //    {

                                                //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                                //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, CheckTrxnO["providerPaymentId"].ToString(), PR.Message, ServiceID + "-" + NewRequestId));
                                                //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                                //        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                                //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 2, UserId);
                                                //        //log_in.brn = CheckTrxnO["providerPaymentId"].ToString();
                                                //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                //        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                //        commission.Exeucte();
                                                //    }
                                                //    else
                                                //    {
                                                //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);

                                                //        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 3, UserId);
                                                //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                //    }

                                                //}
                                                //else if (PR.Code == -300 || PR.StatusCode == 720)
                                                //{
                                                //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, PR.Message, ServiceID + "-" + NewRequestId));
                                                //    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                //    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                //    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                //    commission.Exeucte();
                                                //}

                                                //else
                                                //{
                                                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
                                                //    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                //}
                                            }
                                        }
                                        else
                                        {
                                            //Check Status
                                            //CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);

                                            //Integeration.Instance.GetPSC(PSC, D.ID);
                                            //PSC[0] = "http://10.90.3.158:7001/WEService/rest/services/queryTransaction";

                                            //CheckStaus CS = new CheckStaus();
                                            //CS.paymentTransactionId = D.ID + "-" + NewRequestId;
                                            //CS.transactionId = "ChkTrxn" + D.ID + "-" + NewRequestId;

                                            //Password = PSC[3];
                                            //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                            ////Logging Provider Request
                                            //L = new Logging(JsonConvert.SerializeObject(CS) + ":" + JsonConvert.SerializeObject(PSC), CheckStatusProviderServiceRequestID, 3);
                                            //L.Exeucte();

                                            //PSC[3] = Password;

                                            //PR = IL_Middleware.ConnectSwitch(CS, PSC, "", "Basic ",  CI.Name);

                                            ////Logging Provider Response
                                            //L = new Logging(JsonConvert.SerializeObject(PR), CheckStatusProviderServiceRequestID, 4);
                                            //L.Exeucte();
                                            //responseString = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);
                                            //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, +D.ID + "-" + NewRequestId, CheckStatusProviderServiceRequestID, 62);


                                            //if (PR.Code == 200)
                                            //{
                                            //    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                            //    JObject CheckTrxnO = JObject.Parse(PR.Message);
                                            //    if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                            //    {

                                            //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                            //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, CheckTrxnO["providerPaymentId"].ToString(), PR.Message, ServiceID + "-" + NewRequestId));
                                            //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                            //        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                            //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 2, UserId);
                                            //        //log_in.brn = CheckTrxnO["providerPaymentId"].ToString();
                                            //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            //        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            //        commission.Exeucte();
                                            //    }
                                            //    else
                                            //    {
                                            //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);

                                            //        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 3, UserId);
                                            //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            //    }

                                            //}
                                            //else if (PR.Code == -300 || PR.StatusCode == 720)
                                            //{
                                            //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, PR.Message, ServiceID + "-" + NewRequestId));
                                            //    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            //    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                            //    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            //    commission.Exeucte();
                                            //}

                                            //else
                                            //{
                                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
                                            //    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            //}
                                        }

                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (paymentResponse.Code == "-300")
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }

        private SIPayRes BeePaymentResponse(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            string invoiceDetails = string.Empty;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }

                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            var inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                            if (string.IsNullOrEmpty(Model.BillingAccount))
                                Model.BillingAccount = inquiryResponse.BillingAccount;

                            var feesModel = GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = inquiryResponse.fees;
                            var amount = inquiryResponse.Invoices[0].Amount;
                            TotalAmount = amount + Fees;

                            if (ServiceID == 910 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904 || ServiceID == 905 || ServiceID == 906 || ServiceID == 907)
                            {
                                Fees = GetServiceCharge(int.Parse(D.NameAr), double.Parse(Model.Amount.ToString()));
                                amount = Model.Amount;
                                TotalAmount = amount + Fees;
                                inquiryResponse.fees = Fees;
                            }
                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                int valid_time = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                                                "valid_time_gap", Model.BillingAccount));

                                if (valid_time == 0)
                                {
                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                    string inputParameter2 = string.Empty;
                                    if (inquiryResponse.BillingAccount.Contains("-"))
                                        inputParameter2 = inquiryResponse.BillingAccount.Split('-')[0].ToString();

                                    paymentResponse = BeePayment(NewRequestId.ToString(), inquiryResponse.StringBrn, Model.BillingAccount, amount.ToString(), inquiryResponse.fees.ToString(), int.Parse(D.NameAr), inputParameter2);
                                    //Insert CallBack
                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                                    L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                    L.Exeucte();

                                    if (paymentResponse.Code == "200")
                                    {
                                        if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                        {
                                            Thread.Sleep(7000);
                                            SPR.Description = inquiryResponse.Description;
                                            SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                            DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                            DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                            if (ds.Tables.Count > 0)
                                            {
                                                if (ds.Tables[0].Rows.Count > 0)
                                                {
                                                    if (true)
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                                DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                            }
                                                            else
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                                DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                            }
                                                            invoiceDetails = ServiceID == 910 ? paymentResponse.Description : inquiryResponse.Description;
                                                            var procFees = inquiryResponse.fees;

                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ABA_SendMagic]", Model.BillingAccount, amount, procFees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId));
                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                            commission.Exeucte();
                                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //Check Status
                                                        CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);
                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (paymentResponse.Code == "-300")
                                    {
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, "ar");
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    SPR.Invoice_num = "-1";
                                    SPR.BalanceNow = cBalance.ToString();
                                    SPR.AddedTime = DateTime.Now.ToString();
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = ServiceID == 910 ? invoiceDetails : SPR.Description;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        private SIPayRes MasaryPaymentResponse(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 244, LoginedUser.AccountID);
            string invoiceDetails = string.Empty;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }

                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            var inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                            if (string.IsNullOrEmpty(Model.BillingAccount))
                                Model.BillingAccount = inquiryResponse.BillingAccount;

                            Fees = MasaryGetServiceCharge(int.Parse(D.NameAr), double.Parse(Model.Amount.ToString()));
                            inquiryResponse.fees = inquiryResponse.fees == 0 ? Fees : inquiryResponse.fees;
                            var amount = inquiryResponse.Invoices[0].Amount;
                            TotalAmount = amount + Fees;

                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                string inputParameter2 = "0128" + GetData.GenerateRandomNumeric(7);
                                if (inquiryResponse.BillingAccount.Contains("-"))
                                    inputParameter2 = inquiryResponse.BillingAccount.Split('-')[0].ToString();

                                paymentResponse = MasarySwitchPayment(NewRequestId.ToString(), inquiryResponse.StringBrn, Model.BillingAccount, amount.ToString(), inquiryResponse.fees.ToString(), int.Parse(D.NameAr), inputParameter2);
                                //Insert CallBack
                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
                                        Thread.Sleep(7000);
                                        SPR.Description = inquiryResponse.Description;
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                        if (ds.Tables.Count > 0)
                                        {
                                            if (ds.Tables[0].Rows.Count > 0)
                                            {
                                                if (true)
                                                {
                                                    if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                        }
                                                        invoiceDetails = ServiceID == 910 ? paymentResponse.Description : inquiryResponse.Description;
                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ABA_SendMagic]", Model.BillingAccount, amount, inquiryResponse.fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId));
                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                        commission.Exeucte();
                                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);
                                                }
                                            }
                                            else
                                            {
                                                //Check Status
                                                CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (paymentResponse.Code == "-300")
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = paymentResponse.TransactionId;
            SPR.ProviderTransactionID = paymentResponse.TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = ServiceID == 910 ? invoiceDetails : SPR.Description;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        private SIPayRes CustomInstallmentsPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            //ProviderResponse PR = new ProviderResponse();
            string TransactionId = "";
            string customerName = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            InquiryResponse inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                            var feesResponse = InquireFeesById(new FeesRequest()
                            {
                                Amount = Model.Amount,
                                Brn = inquiryResponse.Brn,
                                Data = new List<data>(),
                                ServiceListVersion = "1",
                                Version = "1",
                                Language = "ar"
                            }, ServiceID);


                            StringBuilder sb = new StringBuilder();
                            foreach (var item in inquiryResponse.Data)
                            {
                                sb.Append(Environment.NewLine + item.name + Environment.NewLine + item.value);
                            }
                            foreach (var item in inquiryResponse.Invoices.FirstOrDefault().Data)
                            {
                                sb.Append(Environment.NewLine + item.name + ":   " + item.value + Environment.NewLine);
                            }
                            customerName = sb.ToString();

                            Fees = feesResponse.Fees;
                            var amount = inquiryResponse.Invoices[0].Amount;
                            TotalAmount = amount + Fees;

                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();
                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                if (string.IsNullOrEmpty(Model.BillingAccount))
                                {
                                    Model.BillingAccount = inquiryResponse.BillingAccount;
                                }
                                var data = new data() { key = "Sequence", value = inquiryResponse.Invoices[0].Sequence.ToString() };
                                Model.Data.Add(data);
                                paymentResponse = send_invoice(Model, ServiceID.ToString());//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 
                                customerName = customerName + " رقم مرجعي :" + paymentResponse.ProviderTransactionID;

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    //o = JObject.Parse(PR.Message);
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
                                        Thread.Sleep(7000);
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                        if (ds.Tables.Count > 0)
                                        {
                                            if (ds.Tables[0].Rows.Count > 0)
                                            {
                                                if (true)
                                                {
                                                    if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                        }

                                                        if (ServiceID == 644)
                                                        {
                                                            ServiceID = 784;
                                                        }

                                                        int serviceId = 0;
                                                        if (D.ID == 767)
                                                            serviceId = 233;
                                                        else if (D.ID == 774)
                                                            serviceId = 234;
                                                        else if (D.ID == 762)
                                                            serviceId = 232;

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[Installments_SendMagic]", Model.BillingAccount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 1, UserId, serviceId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, customerName));

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                        commission.Exeucte();
                                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    }
                                                }
                                                else
                                                {
                                                    CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);
                                                }
                                            }
                                            else
                                            {
                                                CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (paymentResponse.Code == "-300")
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = customerName;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        private SIPayRes EfinanceCommonPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            //ProviderResponse PR = new ProviderResponse();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            InquiryResponse inquiryResponse = new InquiryResponse();
            string customerName = string.Empty;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {


                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }

                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                            customerName = inquiryResponse.Data.Where(x => x.key == "CustomerName").FirstOrDefault().value;

                            var feesRequest = new FeesRequest()
                            {
                                Amount = Model.Amount,
                                Brn = Model.Brn,
                                ServiceListVersion = "1",
                                Version = "1"
                            };

                            var feesModel = EfinanaceFees_Common(feesRequest, ServiceID, UserId);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {


                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);


                                //Logging Client Request
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                string requestId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount;

                                paymentResponse = EfinanceCommonPayment_API(int.Parse(D.OldDenominationID), Model, requestId, Fees.ToString(), NewRequestId);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);



                                //PR = IL_Middleware.ConnectSwitch(PWM, PSC, "payment", "Basic ");

                                //Logging Provider Response
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    //o = JObject.Parse(PR.Message);
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                        if (ds.Tables.Count > 0)
                                        {
                                            if (ds.Tables[0].Rows.Count > 0)
                                            {
                                                if (true)
                                                {
                                                    if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                        }

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId).ToString());

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                        commission.Exeucte();
                                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    }
                                                }
                                            }
                                        }

                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (paymentResponse.Code == "-300")
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = customerName;
            SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
            SPR.BillingAccount = paymentResponse.BillingAccount;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        private SIPayRes CustomInsurancePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            //ProviderResponse PR = new ProviderResponse();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            InquiryResponse inquiryResponse = new InquiryResponse();
            string customerName = string.Empty;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {


                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                            customerName = inquiryResponse.Data.Where(x => x.key == "CustomerName").FirstOrDefault().value;
                            if (ServiceID == 786)
                            {
                                customerName = customerName.Replace("رقم الشاسيه :", "رقم الشاسيه : \n");
                                customerName = customerName.Replace("\t", "").RemoveExtraSpaces();
                                customerName = customerName.Replace("\\", "\n").Replace("/", "\n");
                                customerName = customerName.Replace("اسم المالك :", "\n");
                            }
                            else if (ServiceID == 644)
                            {
                                customerName = string.Concat(customerName, Environment.NewLine, "رقم المنشأة: ", Model.BillingAccount);
                            }
                            else if (ServiceID == 796)
                            {
                                customerName = Environment.NewLine + "نسخة للعميل" + Environment.NewLine + customerName;
                            }
                            else if (ServiceID == 909)
                            {
                                customerName = !string.IsNullOrEmpty(customerName) ? customerName.Replace("|", "\n") : string.Empty;
                            }
                            //JObject o = JObject.Parse(ProviderResponse);
                            //InquiryWEMobileResponse IWMR = new JavaScriptSerializer().Deserialize<InquiryWEMobileResponse>(o["Message"].ToString());
                            //Model.Amount = decimal.Parse(IWMR.totalInvoiceAmount) / 100;

                            //Model.Amount = decimal.Parse(o["totalAmount"].ToString());
                            //DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            var feesRequest = new FeesRequest()
                            {
                                Amount = Model.Amount,
                                Brn = Model.Brn,
                                ServiceListVersion = "1",
                                Version = "1"
                            };
                            //var feesModel = GetFees(feesRequest, ServiceID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            var feesModel = EfinanaceFees_IN(feesRequest, ServiceID, UserId);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {


                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);


                                //Logging Client Request
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);


                                //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));

                                string requestId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount;

                                if (ServiceID == 775)
                                {
                                    if (!Model.BillingAccount.Contains("-"))
                                        Model.BillingAccount = "0128" + GetData.GenerateRandomNumeric(7).ToString() + "-" + Model.BillingAccount;
                                    else
                                        Model.BillingAccount = Model.BillingAccount.Split('-')[1] + "-" + Model.BillingAccount.Split('-')[0];
                                }

                                if (ServiceID == 651)
                                    paymentResponse = InsurancePayment_IN(55561, Model, requestId, Fees.ToString(), NewRequestId);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 
                                else
                                    paymentResponse = InsurancePayment_IN(int.Parse(D.OldDenominationID), Model, requestId, Fees.ToString(), NewRequestId);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);



                                //PR = IL_Middleware.ConnectSwitch(PWM, PSC, "payment", "Basic ");

                                //Logging Provider Response
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    //o = JObject.Parse(PR.Message);
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
                                        Thread.Sleep(7000);
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                        if (ds.Tables.Count > 0)
                                        {
                                            if (ds.Tables[0].Rows.Count > 0)
                                            {
                                                if (true)
                                                {
                                                    if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                        }

                                                        if (ServiceID == 651)
                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, string.Empty, paymentResponse.TransactionId).ToString());
                                                        else
                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendInsuranceMagic",
                                                                                            (ServiceID.ToString()), Model.BillingAccount, string.Empty,
                                                                                             "", "", paymentResponse.Total_Amount, paymentResponse.AddedMoney, 1,
                                                                                             LoginedUser.UserId, "200", paymentResponse.Message, paymentResponse.TransactionId, string.Empty, "", NewRequestId, customerName));

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                        commission.Exeucte();
                                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    }
                                                }
                                                else
                                                {
                                                    //Check Status
                                                    CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);

                                                    //Integeration.Instance.GetPSC(PSC, D.ID);
                                                    //PSC[0] = "http://10.90.3.158:7001/WEService/rest/services/queryTransaction";

                                                    //CheckStaus CS = new CheckStaus();
                                                    //CS.paymentTransactionId = D.ID + "-" + NewRequestId;
                                                    //CS.transactionId = "ChkTrxn" + D.ID + "-" + NewRequestId;

                                                    //Password = PSC[3];
                                                    //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                                    ////Logging Provider Request
                                                    //L = new Logging(JsonConvert.SerializeObject(CS) + ":" + JsonConvert.SerializeObject(PSC), CheckStatusProviderServiceRequestID, 3);
                                                    //L.Exeucte();

                                                    //PSC[3] = Password;

                                                    //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, +D.ID + "-" + NewRequestId, CheckStatusProviderServiceRequestID, 62);

                                                    //Logging Provider Response
                                                    //L = new Logging(JsonConvert.SerializeObject(PR), CheckStatusProviderServiceRequestID, 4);
                                                    //L.Exeucte();
                                                    //responseString = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);



                                                    //if (PR.Code == 200)
                                                    //{
                                                    //    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                                    //    JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                    //    if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                    //    {

                                                    //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                                    //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, CheckTrxnO["providerPaymentId"].ToString(), PR.Message, ServiceID + "-" + NewRequestId));
                                                    //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                                    //        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                                    //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 2, UserId);
                                                    //        //log_in.brn = CheckTrxnO["providerPaymentId"].ToString();
                                                    //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                    //        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                    //        commission.Exeucte();
                                                    //    }
                                                    //    else
                                                    //    {
                                                    //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);

                                                    //        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 3, UserId);
                                                    //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    //    }

                                                    //}
                                                    //else if (PR.Code == -300 || PR.StatusCode == 720)
                                                    //{
                                                    //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, PR.Message, ServiceID + "-" + NewRequestId));
                                                    //    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                    //    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                    //    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                    //    commission.Exeucte();
                                                    //}

                                                    //else
                                                    //{
                                                    //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
                                                    //    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    //}
                                                }
                                            }
                                            else
                                            {
                                                //Check Status
                                                CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);

                                                //Integeration.Instance.GetPSC(PSC, D.ID);
                                                //PSC[0] = "http://10.90.3.158:7001/WEService/rest/services/queryTransaction";

                                                //CheckStaus CS = new CheckStaus();
                                                //CS.paymentTransactionId = D.ID + "-" + NewRequestId;
                                                //CS.transactionId = "ChkTrxn" + D.ID + "-" + NewRequestId;

                                                //Password = PSC[3];
                                                //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                                ////Logging Provider Request
                                                //L = new Logging(JsonConvert.SerializeObject(CS) + ":" + JsonConvert.SerializeObject(PSC), CheckStatusProviderServiceRequestID, 3);
                                                //L.Exeucte();

                                                //PSC[3] = Password;

                                                //PR = IL_Middleware.ConnectSwitch(CS, PSC, "", "Basic ",  CI.Name);

                                                ////Logging Provider Response
                                                //L = new Logging(JsonConvert.SerializeObject(PR), CheckStatusProviderServiceRequestID, 4);
                                                //L.Exeucte();
                                                //responseString = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);

                                                //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, +D.ID + "-" + NewRequestId, CheckStatusProviderServiceRequestID, 62);

                                                //if (PR.Code == 200)
                                                //{
                                                //    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                                //    JObject CheckTrxnO = JObject.Parse(PR.Message);
                                                //    if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                                //    {

                                                //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                                //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, CheckTrxnO["providerPaymentId"].ToString(), PR.Message, ServiceID + "-" + NewRequestId));
                                                //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                                //        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                                //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 2, UserId);
                                                //        //log_in.brn = CheckTrxnO["providerPaymentId"].ToString();
                                                //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                //        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                //        commission.Exeucte();
                                                //    }
                                                //    else
                                                //    {
                                                //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);

                                                //        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 3, UserId);
                                                //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                //    }

                                                //}
                                                //else if (PR.Code == -300 || PR.StatusCode == 720)
                                                //{
                                                //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, PR.Message, ServiceID + "-" + NewRequestId));
                                                //    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                //    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                //    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                //    commission.Exeucte();
                                                //}

                                                //else
                                                //{
                                                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
                                                //    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                //}
                                            }
                                        }
                                        else
                                        {
                                            //Check Status
                                            //CheckStatusProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(6, 1, Model.BillingAccount, ProviderServiceRequestID, D.ID, UserId);

                                            //Integeration.Instance.GetPSC(PSC, D.ID);
                                            //PSC[0] = "http://10.90.3.158:7001/WEService/rest/services/queryTransaction";

                                            //CheckStaus CS = new CheckStaus();
                                            //CS.paymentTransactionId = D.ID + "-" + NewRequestId;
                                            //CS.transactionId = "ChkTrxn" + D.ID + "-" + NewRequestId;

                                            //Password = PSC[3];
                                            //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                            ////Logging Provider Request
                                            //L = new Logging(JsonConvert.SerializeObject(CS) + ":" + JsonConvert.SerializeObject(PSC), CheckStatusProviderServiceRequestID, 3);
                                            //L.Exeucte();

                                            //PSC[3] = Password;

                                            //PR = IL_Middleware.ConnectSwitch(CS, PSC, "", "Basic ",  CI.Name);

                                            ////Logging Provider Response
                                            //L = new Logging(JsonConvert.SerializeObject(PR), CheckStatusProviderServiceRequestID, 4);
                                            //L.Exeucte();
                                            //responseString = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, NewRequestId.ToString(), Tele_code + Tele_number, ProviderServiceRequestID);
                                            //PR = WE_CheckTransaction("ChkTrxn" + D.ID + "-" + NewRequestId, +D.ID + "-" + NewRequestId, CheckStatusProviderServiceRequestID, 62);


                                            //if (PR.Code == 200)
                                            //{
                                            //    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                            //    JObject CheckTrxnO = JObject.Parse(PR.Message);
                                            //    if (CheckTrxnO["transactionStatus"].ToString().ToLower() != "declined")
                                            //    {

                                            //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                                            //        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, CheckTrxnO["providerPaymentId"].ToString(), PR.Message, ServiceID + "-" + NewRequestId));
                                            //        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                            //        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                            //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 2, UserId);
                                            //        //log_in.brn = CheckTrxnO["providerPaymentId"].ToString();
                                            //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            //        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            //        commission.Exeucte();
                                            //    }
                                            //    else
                                            //    {
                                            //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);

                                            //        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            //        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(CheckStatusProviderServiceRequestID, 3, UserId);
                                            //        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            //    }

                                            //}
                                            //else if (PR.Code == -300 || PR.StatusCode == 720)
                                            //{
                                            //    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, PR.Message, ServiceID + "-" + NewRequestId));
                                            //    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            //    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                            //    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            //    commission.Exeucte();
                                            //}

                                            //else
                                            //{
                                            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, CI.Name);
                                            //    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            //    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            //}
                                        }

                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (paymentResponse.Code == "-300")
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = customerName;
            SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
            SPR.BillingAccount = paymentResponse.BillingAccount;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        private SIPayRes AddReading(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            decimal TotalAmount = 0, Fees = 0, cBalance = 0;
            string TransactionId = "", Details = "", ProviderResponse = "", CustomerName = "";
            int NewRequestId = 0, DepositeId = 0;
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else
                {



                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);

                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);

                        }
                        else
                        {
                            var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                            InquiryResponse inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(inquiryResponseString);
                            //JObject o = JObject.Parse(ProviderResponse);
                            //SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());
                            CustomerName = inquiryResponse.Data.Where(x => x.key == "اسم العميل").FirstOrDefault().value;//. SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();


                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            //DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            var feesModel = GetServicesFees(ServiceID, inquiryResponse.TotalAmount.ToString());
                            Fees = decimal.Parse(feesModel.Fees);
                            TotalAmount = Model.Amount + Fees;

                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    //Add ProviderServiceRequest
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(7, 1, Model.BillingAccount, Model.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    //Logging Client Request
                                    L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                                    L.Exeucte();





                                    Integeration.Instance.GetPSC(PSC, ServiceID);
                                    //Logging Provider Request
                                    //string Password = PSC[3];
                                    //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                    PSC[3] = IL_Middleware.GetToken(ServiceID);


                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                                    //For Nat Gaz
                                    if (!string.IsNullOrEmpty(Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault()))
                                        SPRT.extraData.Add(new SwitchData() { key = "currentReading", value = Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault() });
                                    if (!string.IsNullOrEmpty(Model.Data.Where(f => f.key == "MeterNo").Select(x => x.value).FirstOrDefault()))
                                        SPRT.extraData.Add(new SwitchData() { key = "meterNo", value = Model.Data.Where(f => f.key == "MeterNo").Select(x => x.value).FirstOrDefault() });
                                    //if (!string.IsNullOrEmpty(Model.Data.Where(f => f.Key == "Amount").Select(x => x.Value).FirstOrDefault()))
                                    //    SIR.extraData.Add(new SwitchData() { key = "amount", value = Model.Data.Where(f => f.Key == "Amount").Select(x => x.Value).FirstOrDefault() });

                                    //For Add Reading Nat Gas
                                    if (ServiceID == 665)
                                    {

                                        Details += "|1678^" + Model.BillingAccount;
                                        Details += "|1679^" + Model.Data.Where(f => f.key == "MeterNo").Select(x => x.value).FirstOrDefault();
                                        Details += "|1680^" + Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault();
                                    }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();


                                    //Connect Switch
                                    //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + DS.ProviderCode + "/payment", "Bearer ");
                                    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();

                                    //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                                    if (PR.Code == 200)
                                    {
                                        //JObject o = JObject.Parse(PR.Message);
                                        SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                                        if (SIRS.responseCode == "200")
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);


                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            //Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            //commission.Exeucte();
                                            SPR.Total_Amount = TotalAmount.ToString();


                                        }
                                        else
                                        {

                                            //Update ProviderServiceRequestStatus
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        }
                                    }
                                    else if (PR.Code == -200)
                                    {
                                        //For
                                        if (DS.OldServiceId == 224)
                                            Details += "|1672^" + D.Name;
                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, "", D.Name, Details));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        //Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        //commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                                }
                            }

                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Model.Language);
                            }
                        }
                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();
            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return SPR;
        }

        private SIPayRes PetroTradeAddReading(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            decimal TotalAmount = 0, Fees = 0, cBalance = 0;
            string TransactionId = "", Details = "", ProviderResponse = "", CustomerName = "";
            int NewRequestId = 0, DepositeId = 0;
            if (D != null)
            {
                //DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", D.OldDenominationID, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else
                {



                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);

                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);

                        }
                        else
                        {
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());
                            CustomerName = SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();


                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            //DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID),  out Fees);

                            Fees = decimal.Parse(0.5 + "");
                            TotalAmount = Model.Amount + Fees;

                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    //Add ProviderServiceRequest
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(7, 1, Model.BillingAccount, Model.Brn, ServiceID, int.Parse(LoginedUser.UserId));

                                    Details = "1533^" + CustomerName;
                                    Details += "|1761^" + SIRS.extraData.Where(f => f.key == "counterNumber").Select(x => x.value).FirstOrDefault();



                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    //Logging Client Request
                                    L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                                    L.Exeucte();





                                    Integeration.Instance.GetPSC(PSC, ServiceID);

                                    //Remove
                                    PSC[0] = "http://10.90.3.108:8087/momknswitch/api/v1.0/";
                                    PSC[1] = "40000";
                                    PSC[2] = "BackendP@ssw0rd";
                                    PSC[3] = "backend";
                                    //Logging Provider Request
                                    //string Password = PSC[3];
                                    //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);

                                    PSC[3] = IL_Middleware.GetToken(ServiceID);


                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                                    //For Nat Gaz
                                    if (!string.IsNullOrEmpty(Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault()))
                                        SPRT.extraData.Add(new SwitchData() { key = "currentReading", value = Model.Data.Where(f => f.key == "CurrentReading").Select(x => x.value).FirstOrDefault() });

                                    //For Add Reading Nat Gas
                                    if (ServiceID == 711)
                                    {

                                        //Details += "|1678^" + Model.BillingAccount;
                                        //Details += "|1679^" + Model.Data.Where(f => f.Key == "MeterNo").Select(x => x.Value).FirstOrDefault();
                                        //Details += "|1680^" + Model.Data.Where(f => f.Key == "CurrentReading").Select(x => x.Value).FirstOrDefault();
                                    }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();


                                    //Connect Switch
                                    //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + D.ID + "/payment", "Bearer ");
                                    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();

                                    //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                                    if (PR.Code == 200)
                                    {
                                        //JObject o = JObject.Parse(PR.Message);
                                        SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                                        if (SIRS.responseCode == "200")
                                        {
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);


                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                            SPR.Total_Amount = TotalAmount.ToString();


                                        }
                                        else
                                        {
                                            // DS.ServiceProviderID
                                            //Update ProviderServiceRequestStatus
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), 29, CI.Name);
                                            DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }
                                    else if (PR.Code == -200)
                                    {
                                        //For

                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID, TotalAmount, Fees, CustomerName, "", D.Name, Details));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        // DS.ServiceProviderID
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, 29, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                                }
                            }

                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Model.Language);
                            }
                        }
                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();
            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return SPR;
        }
        private InquiryResponse UniversityInquiryV1(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            //List<SwitchData> TempSwitchData = new List<SwitchData>();
            string BillingAccountType = "";
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            ProviderResponse PR = new ProviderResponse();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else
                {



                    try
                    {
                        if (Model.Data != null)
                        {
                            foreach (var item in Model.Data)
                            {
                                if (item.key == "BillingAccountType")
                                {
                                    BillingAccountType = item.value;
                                    break;
                                }

                            }
                        }

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);

                        PSC[3] = IL_Middleware.GetToken(ServiceID);

                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        SIR.extraData.Add(new SwitchData() { key = "billingAcctTypeId", value = BillingAccountType });
                        // SIR.data.Add(new SwitchData() { key = BillingAccountType, value = "billingAcctTypeId" });

                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();



                        //Connect Switch
                        //PSC[0] = "http://10.10.11.16:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();


                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(Response);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            //if (SIRS.responseCode == "200")
                            //{
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                            InList = new List<Models.Invoices>();

                            foreach (var item in SIRS.invoices)
                            {
                                List<SwitchData> SD = new List<SwitchData>();

                                SD = item.extraData;

                                //if (SD.Count != 0)
                                //    TempSwitchData = SD;

                                Invoices Is = new Models.Invoices();
                                Is.Sequence = item.id;
                                Is.Amount = item.amount;
                                if (item.extraData != null)
                                {

                                    foreach (var data in item.extraData)
                                    {
                                        //if (CI.Name != "en")
                                        //{
                                        //    if (data.key == "fac_name")
                                        //        data.key = "اسم الكلية";
                                        //    else if (data.key == "phase_node")
                                        //        data.key = "الفرقة الدراسية ";
                                        //    else if (data.key == "sem_desc")
                                        //        data.key = "الفصل الدراسي";
                                        //    else if (data.key == "year_descr_ar")
                                        //        data.key = "العام الاكاديمى";
                                        //    else if (data.key == "ED_CODE_STUDY_NATURE_DESC")
                                        //        data.key = "طبيعة الدراسة";
                                        //    else if (data.key == "as_node_des")
                                        //        data.key = "اسم الشعبة";
                                        //}
                                        Is.Data.Add(new data() { key = data.key, value = data.value });

                                    }
                                }

                                InList.Add(Is);
                            }


                            TotalAmount = SIRS.totalAmount;
                            IR.Data = SIRS.extraData;
                            IR.Brn = ProviderServiceRequestID;
                            IR.Invoices = InList;
                            IR.TotalAmount = TotalAmount;




                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                            //DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes UniversityPaymentV1(UserData LoginedUser, int ServiceID, PaymentRequest Model, string Language)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Details = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {


                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                        }

                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SwitchInquiryResponseV1 SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());


                            string EducationYear = SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("year_descr_ar")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                            string FacultyName = SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("fac_name")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                            string StudentName = SIRS.extraData.Where(f => f.key == "stud_name").Select(x => x.value).FirstOrDefault();
                            string SSN = SIRS.extraData.Where(f => f.key == "NATIONAL_NUMBER").Select(x => x.value).FirstOrDefault();
                            string StudentCode = SIRS.extraData.Where(f => f.key == "STUD_CODE").Select(x => x.value).FirstOrDefault();
                            string Section = SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("as_node_des")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                            string StudyNature = SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("ED_CODE_STUDY_NATURE_DESC")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));

                            if (ServiceID == 579)
                            {
                                Details = "1652^" + StudentName;
                                Details += "|1653^" + SSN;
                                Details += "|1654^" + StudentCode;
                                Details += "|1655^" + FacultyName;
                                Details += "|1656^" + EducationYear;
                                Details += "|1657^" + Section;
                                Details += "|1658^" + StudyNature;


                            }
                            else if (ServiceID == 666)
                            {
                                Details = "1688^" + StudentName;
                                Details += "|1689^" + SSN;
                                Details += "|1690^" + StudentCode;
                                Details += "|1691^" + FacultyName;
                                Details += "|1692^" + EducationYear;
                                Details += "|1693^" + Section;
                                Details += "|1694^" + StudyNature;


                            }
                            Model.Amount = SIRS.totalAmount;
                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {
                                try
                                {

                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    Details += "|1695^" + NewRequestId;



                                    Integeration.Instance.GetPSC(PSC, D.ID);
                                    //PSC[0] = "http://10.10.10.111:8087/momknswitch/api/v1.0/";

                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //SPRT.data = new List<SwitchData>() { new SwitchData() { key = "sequence", value = item.sequence.ToString() } };
                                        SPRT.extraData.Add(new SwitchData() { key = "sequence", value = item.id.ToString() });
                                    }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);
                                    //PSC[3] = "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJiYWNrZW5kIiwicm9sZXMiOlsiSU5WT0lDRVMiLCJPUkFOR0VDT05UUk9MRSIsIlJPTEVfU0VBUkNISU5WT0lDRVMiLCJVU0VSIiwiQ0FTSElOIiwiQ0FTSE9VVCIsIlNFQVJDSFZPVUNIRVJPUkRFUlMiLCJBRERWT1VDSEVST1JERVJTIl0sImlhdCI6MTYzOTA2NDMzOSwiZXhwIjoxNjM5MTY0MzM5fQ.cpJm744UOIjoJGZuplD5Cm5EQJeRpnxChRvIS3qMJRk";

                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/"+2+"/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();





                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";
                                    if (PR.Code == 200)
                                    {
                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {

                                            SPR.ProviderTransactionID = NewRequestId.ToString();
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "University_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, Details).ToString());
                                            TransactionId = DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {


                                        SPR.ProviderTransactionID = NewRequestId.ToString();
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "University_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, Details).ToString());
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                                    }
                                }
                                catch (Exception exp)
                                {

                                    //Logging Provider Response
                                    L = new Logging(exp.StackTrace, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }

        private InquiryResponse OrangeHybridInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else if (!Validates.CheckMobileNumber(Model.BillingAccount))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, CI.Name);
                }
                else
                {



                    try
                    {


                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        PSC[3] = IL_Middleware.GetToken(ServiceID);


                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");



                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //if (PR.Code == 401)
                        //{
                        //    Integeration.Instance.GetPSC(PSC, ServiceID);
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        //    PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ", "en");
                        //    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //    //Logging Provider Response
                        //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        //    L.Exeucte();
                        //}

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                                InList = new List<Models.Invoices>();

                                if (SIRS.invoices != null)
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //List<SwitchData> SD = new List<SwitchData>();

                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.id;
                                        Is.Amount = item.openAmount;
                                        if (CI.Name == "en")
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString() });
                                        else
                                            Is.Data.Add(new data() { key = "القيمة الاصلية", value = item.amount.ToString() });
                                        if (item.extraData != null)
                                        {

                                            foreach (var data in item.extraData)
                                            {

                                                Is.Data.Add(new data() { key = data.key, value = data.value });

                                            }
                                        }
                                        InList.Add(Is);
                                    }


                                TotalAmount = SIRS.totalAmount;

                                //Convert To PascalCase 
                                if (SIRS.extraData != null)
                                    foreach (var item in SIRS.extraData)
                                    {

                                        item.key = item.key.Replace(item.key[0].ToString(), item.key[0].ToString().ToUpper());


                                    }
                                if (SIRS.extraData != null)
                                    IR.Data = SIRS.extraData;
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;

                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes OrangeHybridPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Sequence = "", CustomerName = "", Details = "", ProviderResponse = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            List<int> SequenceBill = new List<int>();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {

                        Sequence = Model.Data.Where(f => f.key == "Sequence").Select(x => x.value).FirstOrDefault();
                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }
                        else if (String.IsNullOrEmpty(Sequence) || Sequence.Length == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, CI.Name);
                            flag = false;
                        }
                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }
                        //For SmartMeter & CashCollection
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (D.Inquirable)
                        {
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());

                            if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                            {

                                SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();

                                if (SIRS.invoices.Where(f => f.id == SequenceBill[0]).Select(x => x.id).FirstOrDefault() != 0)
                                    Model.Amount = SIRS.invoices.Where(f => f.id == SequenceBill[0]).Select(x => x.openAmount).FirstOrDefault();
                                else
                                {
                                    flag = false;
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                                }
                                // Model.Amount = Is.(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();

                            }

                            if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                            {
                                Model.Amount = 0;
                                SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();
                                for (int i = 0; i < SequenceBill.Count; i++)
                                {
                                    Model.Amount += SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();
                                    //Model.Amount +=decimal.Parse( SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.amount).FirstOrDefault());
                                }
                            }
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        if (flag)
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());




                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    Integeration.Instance.GetPSC(PSC, D.ID);

                                    //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";

                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                                    //if (SIRS.invoices!=null)
                                    //foreach (var item in SIRS.invoices)
                                    //{
                                    //    //SPRT.data = new List<SwitchData>() { new SwitchData() { key = "sequence", value = item.sequence.ToString() } };
                                    //    Sequence = item.id + ",";
                                    //}

                                    //To Check Sequence if not null
                                    if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 1)
                                        SPRT.extraData.Add(new SwitchData() { key = "sequence", value = Sequence });


                                    if (SIRS.extraData != null)
                                        foreach (var item in SIRS.extraData)
                                        {
                                            SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                            // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();

                                    PSC[3] = IL_Middleware.GetToken(ServiceID);
                                    //Token = DB_SwitchToken.GetSwitchToken();
                                    //if (!string.IsNullOrEmpty(Token))
                                    //    PSC[3] = Token;
                                    //else
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);

                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";


                                    //if (PR.Code == 401)
                                    //{
                                    //    Integeration.Instance.GetPSC(PSC, ServiceID);
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                                    //    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ", CI.Name);

                                    //    //Logging Provider Response
                                    //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    //    L.Exeucte();
                                    //}


                                    if (PR.Code == 200)
                                    {

                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {
                                            if (!string.IsNullOrEmpty(SPRS.providerTransactionId))
                                            {

                                                Details = "|1696^" + SPRS.providerTransactionId;
                                                //DB_RequestProviderDetails.AddRequestProviderDetail(NewRequestId, SPRS.providerTransactionId);
                                            }


                                            SPR.ProviderTransactionID = SPRS.providerTransactionId;
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            //Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            //commission.Exeucte();
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {

                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, "", D.Name, Details));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        //Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        //commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }

        private InquiryResponse WeLandLineInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else if (DB_PendingRequest.GetPendingRequestStatus(Model.BillingAccount, ServiceID, 1) > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PreviousRequestUnderProcess, 0, CI.Name);


                }
                else if (!Validates.CheckLandLineNumber(Model.BillingAccount))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, CI.Name);


                }
                else
                {



                    try
                    {


                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Remove
                        //PSC[0] = "http://10.90.3.108:8087/momknswitch/api/v1.0/";
                        //PSC[1] = "40000";
                        //PSC[2] = "BackendP@ssw0rd";
                        //PSC[3] = "backend";

                        //Logging Provider Request
                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        //Token = DB_SwitchToken.GetSwitchToken();
                        //if (!string.IsNullOrEmpty(Token))
                        //    PSC[3] = Token;
                        //else
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        PSC[3] = IL_Middleware.GetToken(ServiceID);

                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");



                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //if (PR.Code == 401)
                        //{
                        //    Integeration.Instance.GetPSC(PSC, ServiceID);
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        //    PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ", "en");
                        //    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //    //Logging Provider Response
                        //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        //    L.Exeucte();
                        //}

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                                InList = new List<Models.Invoices>();

                                if (SIRS.invoices != null)
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //List<SwitchData> SD = new List<SwitchData>();

                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.id;
                                        Is.Amount = item.openAmount;

                                        if (CI.Name == "en")
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "OriginalAmount" });
                                        else
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "القيمة الاصلية" });
                                        if (item.extraData != null)
                                        {
                                            foreach (var data in item.extraData)
                                            {
                                                data.key = data.key.Replace(data.key[0].ToString(), data.key[0].ToString().ToUpper());
                                                if (CI.Name != "en")
                                                {
                                                    if (data.key == "BillDate")
                                                        data.name = "تاريخ الفاتورة";
                                                }

                                                Is.Data.Add(new data() { key = data.key, value = data.value, name = data.name });

                                            }
                                        }
                                        InList.Add(Is);
                                    }


                                TotalAmount = SIRS.totalAmount;

                                //Convert To PascalCase 
                                if (SIRS.extraData != null)
                                    foreach (var item in SIRS.extraData)
                                    {

                                        item.key = item.key.Replace(item.key[0].ToString(), item.key[0].ToString().ToUpper());
                                        if (CI.Name != "en")
                                        {
                                            if (item.key == "AccountNumber")
                                                item.name = "رقم الحساب";
                                            else if (item.key == "CustomerName")
                                                item.name = "اسم العميل";
                                        }


                                    }
                                if (SIRS.extraData != null)
                                    IR.Data = SIRS.extraData;
                                //Add TeleNu.
                                //IR.Data.Add(new data() { Key = "", Value = Model.BillingAccount, Name = "" });
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;

                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes WeLandLinePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Sequence = "", CustomerName = "", Details = "", ProviderResponse = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            List<int> SequenceBill = new List<int>();
            SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {

                        Sequence = Model.Data.Where(f => f.key == "Sequence").Select(x => x.value).FirstOrDefault();
                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }
                        else if (String.IsNullOrEmpty(Sequence) || Sequence.Length == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, CI.Name);
                            flag = false;
                        }
                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }
                        //For SmartMeter & CashCollection
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (D.Inquirable)
                        {
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());




                            if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                            {

                                SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();

                                if (SIRS.invoices.Where(f => f.id == SequenceBill[0]).Select(x => x.id).FirstOrDefault() != 0)
                                {
                                    Model.Amount = SIRS.invoices.Where(f => f.id == SequenceBill[0]).Select(x => x.openAmount).FirstOrDefault();
                                    SPRT.invoices.Add(SIRS.invoices.Where(f => f.id == SequenceBill[0]).FirstOrDefault());
                                }
                                else
                                {
                                    flag = false;
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                                }
                                // Model.Amount = Is.(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();

                            }

                            //if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                            //{
                            //    Model.Amount = 0;
                            //    SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();
                            //    for (int i = 0; i < SequenceBill.Count; i++)
                            //    {
                            //        Model.Amount += SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();
                            //        //Model.Amount +=decimal.Parse( SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.amount).FirstOrDefault());
                            //    }
                            //}
                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        if (flag)
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());




                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);


                                    if (!String.IsNullOrEmpty(SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault()))
                                        Details = "1^" + CustomerName + "|";
                                    Details += "1728^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("billDate")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d)); ;
                                    Details += "|1729^" + SIRS.extraData.Where(f => f.key == "accountNumber").Select(x => x.value).FirstOrDefault();
                                    Details += "|1730^" + D.ID + "-" + NewRequestId;
                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    Integeration.Instance.GetPSC(PSC, D.ID);

                                    //Remove
                                    //PSC[0] = "http://10.90.3.108:8087/momknswitch/api/v1.0/";
                                    //PSC[1] = "40000";
                                    //PSC[2] = "BackendP@ssw0rd";
                                    //PSC[3] = "backend";

                                    PSC[3] = IL_Middleware.GetToken(ServiceID);

                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = ServiceID + "-" + NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");



                                    //To Check Sequence if not null
                                    if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 1)
                                        SPRT.extraData.Add(new SwitchData() { key = "sequence", value = Sequence });


                                    if (SIRS.extraData != null)
                                        foreach (var item in SIRS.extraData)
                                        {
                                            SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                            // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();


                                    //Token = DB_SwitchToken.GetSwitchToken();
                                    //if (!string.IsNullOrEmpty(Token))
                                    //    PSC[3] = Token;
                                    //else
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);

                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";


                                    //if (PR.Code == 401)
                                    //{
                                    //    Integeration.Instance.GetPSC(PSC, ServiceID);
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                                    //    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ", CI.Name);

                                    //    //Logging Provider Response
                                    //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    //    L.Exeucte();
                                    //}


                                    if (PR.Code == 200)
                                    {

                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200" || SPRS.responseCode == "201")
                                        {
                                            try
                                            {



                                                SPR.ProviderTransactionID = D.ID.ToString() + '-' + NewRequestId;
                                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                                if (SPRS.responseCode == "201")
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.SucessButHaveUnpaidBills, 0, CI.Name);
                                                else
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                commission.Exeucte();
                                            }
                                            catch (Exception exp)
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                //Logging Provider Response
                                                L = new Logging(exp.Message, ProviderServiceRequestID, 2);
                                                L.Exeucte();
                                            }
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {
                                        try
                                        {
                                            SPR.ProviderTransactionID = D.ID.ToString() + '-' + NewRequestId;
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_PendingRequest.AddPendingRequest(NewRequestId, int.Parse(TransactionId), Model.BillingAccount, DepositeId, 3, ServiceID, Model.Amount, Model.Brn, Sequence, JsonConvert.SerializeObject(SPRT));
                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                        }
                                        catch (Exception exp)
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                            //Logging Provider Response
                                            L = new Logging(exp.Message, ProviderServiceRequestID, 2);
                                            L.Exeucte();
                                        }
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }


        private InquiryResponse SocialInsuranceInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {

            InquiryResponse IR = new InquiryResponse();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else if (string.IsNullOrEmpty(Model.BillingAccount))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, CI.Name);

                }
                else if (!Validates.CheckInteger(Model.BillingAccount))
                {
                    DtMsg = DB_MessageMapping.GetMessage(327, DS.ServiceProviderID, CI.Name);

                }
                else if (Model.BillingAccount.Length > 9)
                {
                    DtMsg = DB_MessageMapping.GetMessage(326, DS.ServiceProviderID, CI.Name);

                }
                else if (DB_PendingRequest.GetPendingRequestStatus(Model.BillingAccount, ServiceID, 1) > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PreviousRequestUnderProcess, 0, CI.Name);

                }
                else
                {



                    try
                    {


                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        //Logging Provider Request
                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        //Token = DB_SwitchToken.GetSwitchToken();
                        //if (!string.IsNullOrEmpty(Token))
                        //    PSC[3] = Token;
                        //else
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        PSC[3] = IL_Middleware.GetToken(ServiceID);

                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");



                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //if (PR.Code == 401)
                        //{
                        //    Integeration.Instance.GetPSC(PSC, ServiceID);
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        //    PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ", "en");
                        //    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //    //Logging Provider Response
                        //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        //    L.Exeucte();
                        //}

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                                InList = new List<Models.Invoices>();

                                if (SIRS.invoices != null)
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //List<SwitchData> SD = new List<SwitchData>();

                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.id;
                                        Is.Amount = item.openAmount;
                                        if (CI.Name == "en")
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "OriginalAmount" });
                                        else
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "القيمة الاصلية" });
                                        if (item.extraData != null)
                                        {

                                            foreach (var data in item.extraData)
                                            {
                                                data.key = data.key.Replace(data.key[0].ToString(), data.key[0].ToString().ToUpper());
                                                if (CI.Name != "en")
                                                {
                                                    if (data.key == "CurrencyType")
                                                        data.name = "كود العملة";
                                                }
                                                else
                                                {
                                                    if (data.key == "CurrencyType")
                                                        data.name = "CurrencyType";
                                                }
                                                Is.Data.Add(new data() { key = data.key, value = data.value });

                                            }
                                        }
                                        InList.Add(Is);
                                    }


                                TotalAmount = SIRS.totalAmount;

                                //Convert To PascalCase 
                                if (SIRS.extraData != null)
                                    foreach (var item in SIRS.extraData)
                                    {
                                        item.key = item.key[0].ToString().ToUpper() + item.key.Substring(1);
                                        if (CI.Name != "en")
                                        {
                                            if (item.key == "CustomerName")
                                                item.name = "اسم العميل";
                                            else if (item.key == "BillingAccount")
                                                item.name = "الرقم التأميني";
                                        }
                                        else
                                        {
                                            if (item.key == "CustomerName")
                                                item.name = "Citizen Name";
                                            else if (item.key == "BillingAccount")
                                                item.name = "Insurance Number";
                                        }
                                    }
                                if (SIRS.extraData != null)
                                    IR.Data = SIRS.extraData;
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;

                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes SocialInsurancePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", CustomerName = "", Details = "", ProviderResponse = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();

            List<int> SequenceBill = new List<int>();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }

                else
                {
                    try
                    {


                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }
                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }

                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (D.Inquirable)
                        {
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());
                            CustomerName = SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();

                            if (Model.Amount > SIRS.totalAmount)
                            {
                                //DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.AmountNotMatched, 0, CI.Name);
                                DtMsg = DB_MessageMapping.GetMessage(402, DS.ServiceProviderID, CI.Name);
                                flag = false;
                            }

                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        if (flag)
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());




                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    Details = "1721^" + D.Name;
                                    Details += "|1731^" + CustomerName;
                                    Details += "|1732^" + NewRequestId;
                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    Integeration.Instance.GetPSC(PSC, D.ID);
                                    //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);

                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                                    //if (SIRS.invoices!=null)
                                    //foreach (var item in SIRS.invoices)
                                    //{
                                    //    //SPRT.data = new List<SwitchData>() { new SwitchData() { key = "sequence", value = item.sequence.ToString() } };
                                    //    Sequence = item.id + ",";
                                    //}




                                    if (SIRS.extraData != null)
                                        foreach (var item in SIRS.extraData)
                                        {
                                            SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                            // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();


                                    //Token = DB_SwitchToken.GetSwitchToken();
                                    //if (!string.IsNullOrEmpty(Token))
                                    //    PSC[3] = Token;
                                    //else
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);

                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";


                                    //if (PR.Code == 401)
                                    //{
                                    //    Integeration.Instance.GetPSC(PSC, ServiceID);
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                                    //    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ", CI.Name);

                                    //    //Logging Provider Response
                                    //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    //    L.Exeucte();
                                    //}


                                    if (PR.Code == 200)
                                    {

                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {



                                            SPR.ProviderTransactionID = NewRequestId.ToString();
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {


                                        SPR.ProviderTransactionID = NewRequestId.ToString();
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_PendingRequest.AddPendingRequest(NewRequestId, int.Parse(TransactionId), Model.BillingAccount, DepositeId, 3, ServiceID, Model.Amount, Model.Brn, null, JsonConvert.SerializeObject(SPRT));

                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }


        private InquiryResponse PetroTradeInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", D.OldDenominationID, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }
                else if (DB_PendingRequest.GetPendingRequestStatus(Model.BillingAccount, ServiceID, 1) > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PreviousRequestUnderProcess, 0, CI.Name);


                }
                else
                {



                    try
                    {


                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();




                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        //PSC[0] = "http://10.90.3.108:8087/momknswitch/api/v1.0/";
                        //PSC[1] = "40000";
                        //PSC[2] = "BackendP@ssw0rd";
                        //PSC[3] = "backend";


                        PSC[3] = IL_Middleware.GetToken(ServiceID);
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


                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


                        if (!string.IsNullOrEmpty(Model.Data.Where(f => f.key == "Amount").Select(x => x.value).FirstOrDefault()))
                            SIR.extraData.Add(new SwitchData() { key = "amount", value = Model.Data.Where(f => f.key == "Amount").Select(x => x.value).FirstOrDefault() });




                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //if (PR.Code == 401)
                        //{
                        //    Integeration.Instance.GetPSC(PSC, ServiceID);
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        //    PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ", "en");
                        //    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //    //Logging Provider Response
                        //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        //    L.Exeucte();
                        //}

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);




                                InList = new List<Models.Invoices>();

                                if (SIRS.invoices != null)
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //List<SwitchData> SD = new List<SwitchData>();

                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.id;
                                        Is.Amount = item.openAmount;
                                        if (CI.Name == "en")
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "Amount" });
                                        else
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "القيمة الاصلية" });
                                        if (item.extraData != null)
                                        {

                                            foreach (var data in item.extraData)
                                            {
                                                data.key = data.key[0].ToString().ToUpper() + data.key.Substring(1);
                                                //data.key = data.key.Replace(data.key[0].ToString(), data.key[0].ToString().ToUpper());
                                                if (CI.Name != "en")
                                                {
                                                    if (data.key == "BillDateFrom")
                                                        data.name = "تاريخ من";
                                                    else if (data.key == "BillDateTo")
                                                        data.name = "تاريخ الي";

                                                    else if (data.key == "PreviousReading")
                                                        data.name = "القراءة السابقة";
                                                    else if (data.key == "CurrentReading")
                                                        data.name = "القراءة الحالية";

                                                }
                                                else
                                                {
                                                    data.name = data.key.ToString();
                                                }
                                                Is.Data.Add(new data() { key = data.key, value = data.value, name = data.name });

                                            }
                                        }
                                        InList.Add(Is);
                                    }


                                TotalAmount = SIRS.totalAmount;

                                //Convert To PascalCase 
                                if (SIRS.extraData != null)
                                    foreach (var item in SIRS.extraData)
                                    {
                                        item.key = item.key[0].ToString().ToUpper() + item.key.Substring(1);
                                        if (CI.Name != "en")
                                        {

                                            if (item.key == "CustomerName")
                                                item.name = "اسم العميل";
                                            else if (item.key == "BillingAccount")
                                                item.name = "كود الدفع الألكتروني";
                                            else if (item.key == "TotalCount")
                                                item.name = "إجمالي الفواتير المتاحة";
                                            else if (item.key == "CounterNumber")
                                                item.name = "رقم العداد";
                                            else if (item.key == "CustomerAddress")
                                                item.name = "العنوان";
                                            else if (item.key == "AreaCode")
                                                item.name = "المنطقة";
                                        }
                                        else
                                            item.name = item.key;

                                    }
                                if (SIRS.extraData != null)
                                    IR.Data = SIRS.extraData;
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;

                            }
                            else
                            {
                                //DS.ServiceProviderID
                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //DS.ServiceProviderID
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }


        private SIPayRes PetroTradePayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Sequence = "", CustomerName = "", Details = "", ProviderResponse = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            List<int> SequenceBill = new List<int>();
            if (D != null)
            {
                //Remove
                //DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", D.OldDenominationID, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {


                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }

                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }
                        //For SmartMeter & CashCollection
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (D.Inquirable)
                        {
                            Sequence = Model.Data.Where(f => f.key == "Sequence").Select(x => x.value).FirstOrDefault();
                            SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());
                            //For Syndicate Cinematic & Nat Gas
                            if (SIRS.invoices.Count == SequenceBill.Count)
                            {
                                foreach (var Seq in SIRS.invoices)
                                {
                                    if (!SequenceBill.Contains(Seq.id))
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.AmountNotMatched, 0, CI.Name);
                                        flag = false;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.AmountNotMatched, 0, CI.Name);
                                flag = false;
                            }
                        }



                        if (flag)
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            if (D.Inquirable)
                            {


                                //if(ServiceID!=641 && ServiceID!=642)
                                //Model.Amount = SIRS.totalAmount;
                                //For GoBus


                                if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                                {
                                    Model.Amount = 0;

                                    for (int i = 0; i < SequenceBill.Count; i++)
                                    {

                                        Model.Amount += SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();
                                        //Model.Amount +=decimal.Parse( SIRS.invoices.Where(f => f.id == SequenceBill[i]).Select(x => x.amount).FirstOrDefault());
                                    }
                                }

                                CustomerName = SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();


                            }
                            else
                            {
                                CustomerName = Model.Data.Where(f => f.key == "CustomerName").Select(x => x.value).FirstOrDefault();
                            }




                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            //if (Model.Amount >= 1 && Model.Amount <= 50)
                            //    Fees = decimal.Parse(2.5 + "");
                            //else if (Model.Amount >= decimal.Parse(50.001 + "") && Model.Amount <= 100)
                            //    Fees = decimal.Parse(4.75 + "");
                            //else
                            //    Fees = decimal.Parse(7 + "");

                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);

                                    Details = "1533^" + CustomerName;
                                    //Details += "|1761^" + SIRS.extraData.Where(f => f.key == "").Select(x => x.value).FirstOrDefault();
                                    Details += "|1761^" + SIRS.extraData.Where(f => f.key == "counterNumber").Select(x => x.value).FirstOrDefault();
                                    Details += "|1762^" + SIRS.extraData.Where(f => f.key == "customerAddress").Select(x => x.value).FirstOrDefault();
                                    Details += "|1763^" + SIRS.extraData.Where(f => f.key == "areaCode").Select(x => x.value).FirstOrDefault();
                                    Details += "|1764^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("billDateFrom")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                    Details += "|1765^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("billDateTo")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                    Details += "|1766^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("previousReading")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                    Details += "|1767^" + SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("currentReading")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                    Details += "|1777^" + SIRS.extraData.Where(f => f.key == "totalCount").Select(x => x.value).FirstOrDefault();


                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    Integeration.Instance.GetPSC(PSC, D.ID);

                                    //Remove
                                    //PSC[0] = "http://10.90.3.108:8087/momknswitch/api/v1.0/";
                                    //PSC[1] = "40000";
                                    //PSC[2] = "BackendP@ssw0rd";
                                    //PSC[3] = "backend";
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);

                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);
                                    //if (SIRS.invoices!=null)
                                    //foreach (var item in SIRS.invoices)
                                    //{
                                    //    //SPRT.data = new List<SwitchData>() { new SwitchData() { key = "sequence", value = item.sequence.ToString() } };
                                    //    Sequence = item.id + ",";
                                    //}

                                    //To Check Sequence if not null
                                    if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 1)
                                        SPRT.extraData.Add(new SwitchData() { key = "sequence", value = Sequence });



                                    if (SIRS.extraData != null)
                                        foreach (var item in SIRS.extraData)
                                        {
                                            SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                            // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();


                                    //Token = DB_SwitchToken.GetSwitchToken();
                                    //if (!string.IsNullOrEmpty(Token))
                                    //    PSC[3] = Token;
                                    //else
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);

                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";


                                    //if (PR.Code == 401)
                                    //{
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                                    //    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ", CI.Name);

                                    //    //Logging Provider Response
                                    //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    //    L.Exeucte();
                                    //}


                                    if (PR.Code == 200)
                                    {

                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {


                                            SPR.ProviderTransactionID = SPRS.providerTransactionId;
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                        }
                                        else
                                        {
                                            // DS.ServiceProviderID
                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), 29, CI.Name);
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {

                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, D.OldDenominationID, TotalAmount, Fees, CustomerName, Details));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                        DB_PendingRequest.AddPendingRequest(NewRequestId, int.Parse(TransactionId), Model.BillingAccount, DepositeId, 3, ServiceID, Model.Amount, Model.Brn, Sequence, JsonConvert.SerializeObject(SPRT));
                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        //DS.ServiceProviderID
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, 29, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }


        private InquiryResponse NewMansouraInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            string BillingAccountType = "";
            InquiryResponse IR = new InquiryResponse();
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);


                }

                else
                {



                    try
                    {
                        if (Model.Data != null)
                        {
                            foreach (var item in Model.Data)
                            {
                                if (item.key == "BillingAccountType")
                                {
                                    BillingAccountType = item.value;
                                    break;
                                }

                            }
                        }

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Client Request
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                        L.Exeucte();





                        Integeration.Instance.GetPSC(PSC, ServiceID);
                        PSC[3] = IL_Middleware.GetToken(ServiceID);
                        //Logging Provider Request
                        //string Password = PSC[3];
                        //PSC[3] = Password.PadLeft(Password.Length * 2, '*').Substring(0, Password.Length);
                        //Token = DB_SwitchToken.GetSwitchToken();
                        //if (!string.IsNullOrEmpty(Token))
                        //    PSC[3] = Token;
                        //else
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);


                        SwitchInquiryRequestV1 SIR = new SwitchInquiryRequestV1();
                        SIR.billingAccount = Model.BillingAccount;
                        SIR.requestId = ProviderServiceRequestID.ToString();
                        SIR.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        SIR.extraData.Add(new SwitchData() { key = "billingAcctTypeId", value = BillingAccountType });


                        //Logging Provider Request
                        L = new Logging(JsonConvert.SerializeObject(SIR) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                        L.Exeucte();


                        //Connect Switch
                        //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                        PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ");
                        //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        L.Exeucte();

                        //if (PR.Code == 401)
                        //{
                        //    Integeration.Instance.GetPSC(PSC, ServiceID);
                        //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);
                        //    PR = IL_Middleware.ConnectSwitch(SIR, PSC, "services/" + ServiceID + "/inquiry", "Bearer ", "en");
                        //    //Response = "{ \"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"07/10/2021 21:12:05\", \"totalAmount\": 300.0, \"invoices\": [ {\"sequence\": 16, \"amount\": 15.0, \"data\": [  {  \"key\": \"sequence\",  \"value\": \"1\" },{  \"key\": \"year_descr_ar\",  \"value\": \"2009\" },{  \"key\": \"fac_name\",  \"value\": \"Computer\" },{  \"key\": \"stud_name\",  \"value\": \"Tony\" },{  \"key\": \"NATIONAL_NUMBER\",  \"value\": \"2551030214456\" },{  \"key\": \"STUD_CODE\",  \"value\": \"123\" },{  \"key\": \"phase_node\",  \"value\": \"1\" },{  \"key\": \"sem_desc\",  \"value\": \"2\" },{  \"key\": \"ED_CODE_STUDY_NATURE_DESC\",  \"value\": \"3\" }  ] } ]}";


                        //    //Logging Provider Response
                        //    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                        //    L.Exeucte();
                        //}

                        //{{"code": 200,  "message": "Successful Inquiry.",  "requestID": "490820",  "AccountNumber": "002-00000461",  "BranchNumber": "Ø§Ù„Ø£Ù‚ØµØ±",  "Balance": "EGP21,470.00",  "DueDate": "03/04/2022",  "totalAmount": 2117.0,  "totalPaidAmount": "EGP0.00",  "penaltyDue": "EGP0.00",  "penaltyPaid": "EGP0.00"}}
                        if (PR.Code == 200)
                        {
                            //JObject o = JObject.Parse(PR.Message);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(PR.Message);
                            if (SIRS.responseCode == "200")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);



                                InList = new List<Models.Invoices>();

                                if (SIRS.invoices != null)
                                    foreach (var item in SIRS.invoices)
                                    {
                                        //List<SwitchData> SD = new List<SwitchData>();

                                        Invoices Is = new Models.Invoices();
                                        Is.Sequence = item.id;
                                        Is.Amount = item.amount;
                                        Is.openAmount = item.openAmount;
                                        if (CI.Name != "en")
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "القيمة الاصلية" });
                                        else
                                            Is.Data.Add(new data() { key = "OriginalAmount", value = item.amount.ToString(), name = "Amount" });
                                        if (item.extraData != null)
                                        {

                                            foreach (var data in item.extraData)
                                            {
                                                data.key = data.key[0].ToString().ToUpper() + data.key.Substring(1);
                                                //data.key = data.key.Replace(data.key[0].ToString(), data.key[0].ToString().ToUpper());
                                                if (CI.Name != "en")
                                                {
                                                    if (data.key == "FacultyName")
                                                        data.name = "الكلية";
                                                    else if (data.key == "ProgramName")
                                                        data.name = "القسم";
                                                }
                                                else
                                                {
                                                    if (data.key == "ProgramName")
                                                        data.name = "Department Name";
                                                }
                                                Is.Data.Add(new data() { key = data.key, value = data.value, name = data.name });

                                            }
                                        }
                                        InList.Add(Is);
                                    }


                                TotalAmount = SIRS.totalAmount;

                                //Convert To PascalCase 
                                if (SIRS.extraData != null)
                                    foreach (var item in SIRS.extraData)
                                    {

                                        item.key = item.key[0].ToString().ToUpper() + item.key.Substring(1);

                                        if (CI.Name != "en")
                                        {
                                            if (item.key == "CustomerName")
                                                item.name = "اسم الطالب";
                                            else if (item.key == "ServiceName")
                                                item.name = "اسم الخدمة";
                                            else if (item.key == "NationalId")
                                                item.name = "الرقم القومي";
                                        }
                                        else
                                        {
                                            if (item.key == "CustomerName")
                                                item.name = "Student Name";
                                            else if (item.key == "ServiceName")
                                                item.name = "Service Name";
                                            else if (item.key == "NationalId")
                                                item.name = "National Id";
                                        }

                                    }
                                if (SIRS.extraData != null)
                                    IR.Data = SIRS.extraData;
                                IR.Brn = ProviderServiceRequestID;
                                IR.Invoices = InList;
                                IR.TotalAmount = TotalAmount;


                            }
                            else
                            {

                                //Update ProviderServiceRequestStatus
                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(SIRS.responseCode), DS.ServiceProviderID, CI.Name);
                                DtMsg.Rows[0][1] = DtMsg.Rows[0][1].ToString().Replace("MSG", PR.Message);
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            }
                        }
                        else
                        {
                            //Update ProviderServiceRequestStatus
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                            //DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(Response), DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                        }

                    }
                    catch
                    {
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            //Logging Client Response
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();

            return IR;
        }
        private SIPayRes NewMansouraPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            string TransactionId = "", Sequence = "", CustomerName = "", Details = "", ProviderResponse = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            bool flag = true;
            Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            ProviderResponse PR = new ProviderResponse();
            SwitchInquiryResponseV1 SIRS = new SwitchInquiryResponseV1();
            List<int> SequenceBill = new List<int>();
            if (D != null)
            {
                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);


                }
                else
                {
                    try
                    {

                        Sequence = Model.Data.Where(f => f.key == "Sequence").Select(x => x.value).FirstOrDefault();
                        if (Model.Amount == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            flag = false;
                        }
                        else if (ServiceID == 714 && (String.IsNullOrEmpty(Sequence) || Sequence.Length == 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, CI.Name);
                            flag = false;
                        }
                        else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                            flag = false;
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                            flag = false;
                        }
                        //For SmartMeter & CashCollection
                        else if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                            flag = false;
                        }
                        if (D.Inquirable)
                        {
                            ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            JObject o = JObject.Parse(ProviderResponse);
                            SIRS = new JavaScriptSerializer().Deserialize<SwitchInquiryResponseV1>(o["Message"].ToString());

                            //if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 0)
                            //{

                            //    SequenceBill = Sequence.Split(',').Select(s => int.Parse(s)).ToList();

                            //    if (SIRS.invoices.Where(f => f.id == SequenceBill[0]).Select(x => x.id).FirstOrDefault() != 0)
                            //        Model.Amount = SIRS.invoices.Where(f => f.id == SequenceBill[0]).Select(x => x.openAmount).FirstOrDefault();
                            //    else
                            //    {
                            //        flag = false;
                            //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Model.Language);
                            //    }
                            //    // Model.Amount = Is.(f => f.id == SequenceBill[i]).Select(x => x.openAmount).FirstOrDefault();

                            //}


                        }
                        //else if (DB_ProviderServiceRequest.GetCountProviderServiceRequest(2, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    //Check Fees
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}


                        if (flag)
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());




                            DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                            TotalAmount = Model.Amount + Fees;


                            if (TotalAmount <= cBalance)
                            {

                                try
                                {
                                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                    Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);



                                    //Logging Client Request
                                    L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                    L.Exeucte();

                                    NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)TotalAmount));



                                    CustomerName = SIRS.extraData.Where(f => f.key == "customerName").Select(x => x.value).FirstOrDefault();
                                    string SSN = SIRS.extraData.Where(f => f.key == "nationalId").Select(x => x.value).FirstOrDefault();

                                    Details = "1733^" + CustomerName;
                                    Details += "|1734^" + D.Name;

                                    if (D.ID == 714)
                                    {
                                        string Section = SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("programName")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                        string FacultyName = SIRS.invoices.Select(f => f.extraData.Where(d => d.key.Contains("facultyName")).Select(v => v.value).FirstOrDefault()).ToList().First(d => !string.IsNullOrEmpty(d));
                                        Details += "|1735^" + FacultyName;
                                        Details += "|1736^" + Section;

                                    }

                                    Integeration.Instance.GetPSC(PSC, D.ID);
                                    //PSC[0] = "http://10.90.3.158:8087/momknswitch/api/v1.0/";
                                    PSC[3] = IL_Middleware.GetToken(ServiceID);

                                    SwitchPaymentRequestV1 SPRT = new SwitchPaymentRequestV1();
                                    SPRT.amount = Model.Amount;
                                    SPRT.requestId = NewRequestId.ToString();
                                    SPRT.billingAccount = Model.BillingAccount;
                                    SPRT.clientDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    //To add billingAcctTypeId
                                    if (ServiceID != 714)
                                        SPRT.extraData.Add(new SwitchData() { key = "billingAcctTypeId", value = Model.Data.Where(f => f.key == "BillingAccountType").Select(x => x.value).FirstOrDefault() });

                                    //if (SIRS.invoices!=null)
                                    //foreach (var item in SIRS.invoices)
                                    //{
                                    //    //SPRT.data = new List<SwitchData>() { new SwitchData() { key = "sequence", value = item.sequence.ToString() } };
                                    //    Sequence = item.id + ",";
                                    //}

                                    //To Check Sequence if not null
                                    if (!String.IsNullOrEmpty(Sequence) && Sequence.Length > 1)
                                        SPRT.extraData.Add(new SwitchData() { key = "sequence", value = Sequence });


                                    if (SIRS.extraData != null)
                                        foreach (var item in SIRS.extraData)
                                        {
                                            SPRT.extraData.Add(new SwitchData() { key = item.key, value = item.value });
                                            // Is.Data.Add(new data() { key = data.key, value = data.value });
                                        }


                                    //Logging Provider Request
                                    L = new Logging(JsonConvert.SerializeObject(SPRT) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                                    L.Exeucte();


                                    //Token = DB_SwitchToken.GetSwitchToken();
                                    //if (!string.IsNullOrEmpty(Token))
                                    //    PSC[3] = Token;
                                    //else
                                    //    PSC[3] = IL_Middleware.GetSwitchToken(PSC);

                                    //Response = IL_Middleware.Connect(SPRT, PSC, "services/" + 2 + "/payment", "Bearer ");
                                    PR = IL_Middleware.ConnectSwitch(SPRT, PSC, "services/" + ServiceID + "/payment", "Bearer ");

                                    //Logging Provider Response
                                    L = new Logging(JsonConvert.SerializeObject(PR), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    //Response = "{\"responseCode\": 200, \"responseMessage\": \"SUCCESS\", \"responseDate\": \"05/10/2021 10:42:38\",\"transactionId\":\"54\", \"invoiceId\": 1,\"serviceName\": \"charge10\"}";




                                    if (PR.Code == 200)
                                    {

                                        //o = JObject.Parse(Response);
                                        SwitchPaymentResponseV1 SPRS = new JavaScriptSerializer().Deserialize<SwitchPaymentResponseV1>(PR.Message);
                                        if (SPRS.responseCode == "200")
                                        {
                                            //if (!string.IsNullOrEmpty(SPRS.providerTransactionId))
                                            //{

                                            //    Details = "|1696^" + SPRS.providerTransactionId;
                                            //}


                                            SPR.ProviderTransactionID = SPRS.providerTransactionId;
                                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, Details).ToString());
                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                            commission.Exeucte();
                                        }
                                        else
                                        {

                                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                                            DtMsg = DB_MessageMapping.GetMessage(int.Parse(SPRS.responseCode), DS.ServiceProviderID, CI.Name);
                                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }
                                    }

                                    else if (PR.Code == -200)
                                    {

                                        SPR.ProviderTransactionID = "";
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_send", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, CustomerName, "", D.Name, Details));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();

                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);

                                        if (ServiceID == 651)
                                            DB_PendingRequest.AddPendingRequest(NewRequestId, int.Parse(TransactionId), Model.BillingAccount, DepositeId, 3, ServiceID, Model.Amount, Model.Brn, Sequence, JsonConvert.SerializeObject(SPRT));
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage(PR.Code, DS.ServiceProviderID, CI.Name);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                                    L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
            }
            else
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);

            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = DtMsg.Rows[0][1].ToString();
            SPR.Code = DtMsg.Rows[0][0].ToString();

            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        private SIPayRes send_invoice(PaymentRequest paymentRequest, string serviceId)
        {
            SIPayRes paymentResponse = new SIPayRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8100/api/Momken/WEBillPayment?serviceId={0}", serviceId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                if (serviceId == "786")
                {
                    var dataObj = new data()
                    {
                        key = "Sequence",
                        value = "1"
                    };
                    paymentRequest.Data.Add(dataObj);
                }
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(paymentRequest);
                    L = new Logging("serviceId: Request Payment >>" + " " + serviceId + " " + json_new, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging("serviceId: Response Payment >> " + serviceId + " " + response, ProviderServiceRequestID, ((int)LogTypeID.MyRequestPayment));
                    L.Exeucte();
                    paymentResponse = new JavaScriptSerializer().Deserialize<SIPayRes>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return paymentResponse;
        }
        private InquiryResponse Taqa_NatGas_Inquiry_Result(int ServiceID, InquiryRequest Model)
        {
            InquiryResponse inquiryResponse = new InquiryResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/WEBillInquiry?serviceID={0}", ServiceID);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(Model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging("serviceId: Inquiry Response >> " + " " + ServiceID.ToString() + " " + response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                    inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(response);
                    foreach (var item in inquiryResponse.Data)
                    {
                        item.name = item.value;
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
        }
        private InquiryResponse WE_Inquiry_Result(int ServiceID, InquiryRequest Model)
        {
            InquiryResponse inquiryResponse = new InquiryResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/WEBillInquiry?serviceID={0}", ServiceID);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(Model);
                    L = new Logging(JsonConvert.SerializeObject(json_new) + ":" + JsonConvert.SerializeObject(PSC), ProviderServiceRequestID, 3);
                    L.Exeucte();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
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
            catch (System.Exception ex)
            {
                GetServicesFees(servId, amount);
            }
            return feesModel;
        }
        private FeesResponse InquireFeesById(FeesRequest Model, int ServiceID)
        {
            FeesResponse feesModel = new FeesResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/MomkenEfinance/Fees?serviceId={0}", ServiceID);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(Model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    feesModel = new JavaScriptSerializer().Deserialize<FeesResponse>(response);
                }
            }
            catch (System.Exception ex)
            {
                feesModel = InquireFeesById(Model, ServiceID);
            }
            return feesModel;
        }
        private FeesResponse GetFees(FeesRequest Model, int ServiceID)
        {
            FeesResponse feesModel = new FeesResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Momken/Fees?serviceId={0}", ServiceID.ToString());
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = new JavaScriptSerializer().Serialize(Model);
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"{\n    \"Code\": 200,\n    \"عمليه ناجحه \": \"Message \",\n    \"Data\": [\n      {\n        \"تكلفه الخدمه\": \"Key \",\n        \"Value\": \"10\",\n        \"Name\": null\n      }\n    ],\n    \"Amount\": 23.0,\n    \"Fees\": 10.0,\n    \"TotalAmount\": 1333,\n    \"Brn\": 94088\n  }";// 
                    L = new Logging(JsonConvert.SerializeObject(response) + ":" + "GetFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();
                    feesModel = new JavaScriptSerializer().Deserialize<FeesResponse>(response);
                }
            }
            catch (System.Exception ex)
            {
                feesModel = InquireFeesById(Model, ServiceID);
            }
            return feesModel;
        }

        private FeesResponse EfinanaceFees_IN(FeesRequest Model, int serviceId, int userId)
        {
            FeesResponse feesResponse = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(inquiryResponseString);


                var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
                var billingAcct = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct.ToString();
                var sequence = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.FirstOrDefault().Sequence;
                var originalAmount = Model.Amount;

                //Add ProviderServiceRequest
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAcct, null, serviceId, userId);
                string requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + billingAcct.Split('-')[0];

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8903/Fees/{0}/{1}/{2}/{3}", requestId, epayBillRec, sequence, originalAmount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging(JsonConvert.SerializeObject(response) + ":" + "EfinanaceFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    Models.EfinanceFees.EFBPS fees = null;
                    var serializer = new XmlSerializer(typeof(MomknServices.Models.EfinanceFees.EFBPS));

                    using (TextReader reader = new StringReader(response))
                    {
                        fees = (Models.EfinanceFees.EFBPS)serializer.Deserialize(reader);
                    }

                    if (fees != null && fees.BankSvcRs.Status != null && fees.BankSvcRs.Status.StatusCode == 0)
                    {
                        var feesAmt = fees.BankSvcRs.FeeInqRs.FeesAmt.Amt;

                        var datalist = new List<data>();
                        var data = new data() { key = "تكلفه الخدمه", name = null, value = feesAmt.ToString() };
                        datalist.Add(data);

                        feesResponse = new FeesResponse()
                        {
                            Code = 200,
                            Message = "عمليه ناجحه",
                            TotalAmount = decimal.Parse(originalAmount.ToString()) + decimal.Parse(feesAmt.ToString()),
                            Amount = decimal.Parse(originalAmount.ToString()),
                            Data = datalist,
                            Fees = decimal.Parse(feesAmt.ToString()),
                            Brn = Model.Brn
                        };
                    }
                    foreach (var item in feesResponse.Data)
                    {
                        item.name = item.value;
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return feesResponse;
        }
        private InquiryResponse InsuranceInquiry_IN(int ServiceID, InquiryRequest Model, string requestId, string serviceType)
        {
            InquiryResponse inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8903/Enquiry/{0}/{1}/{2}/{3}", ServiceID, serviceType, Model.BillingAccount, requestId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    Models.Efinance.EFBPS insurance = null;
                    var serializer = new XmlSerializer(typeof(Models.Efinance.EFBPS));

                    using (TextReader reader = new StringReader(response))
                    {
                        insurance = (Models.Efinance.EFBPS)serializer.Deserialize(reader);
                    }

                    L = new Logging(JsonConvert.SerializeObject(insurance), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
                    {
                        var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        var CurAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;
                        //custom for Misr Life Insurance
                        if (ServiceID == 15151)
                        {
                            var shortDesc = CurAmt.FirstOrDefault().ShortDesc.FirstOrDefault().Text;
                            shortDesc = shortDesc.Replace("Policy Number", "رقم الوثيقة")
                                                .Replace("Due Date", "عن تاريخ")
                                                .Replace("Premium Amount", "قيمة القسط")
                                                .Replace(":", ": ")
                                                .Replace("Notification Fees", "انذار");
                            customerName = string.Concat(customerName, Environment.NewLine, shortDesc);
                        }
                        var sequence = CurAmt.FirstOrDefault().Sequence;
                        var originalAmount = CurAmt.FirstOrDefault().OriginalAmt;

                        var datalist = new List<data>();
                        var data = new data() { key = "CustomerName", name = "التفاصيل", value = customerName };
                        datalist.Add(data);

                        var invoiceDataList = new List<data>();
                        var invoiceData = new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = originalAmount.ToString() };
                        invoiceDataList.Add(invoiceData);

                        var invoiceList = new List<Invoices>();
                        var invoice = new Invoices()
                        {
                            Amount = decimal.Parse(originalAmount.ToString()),
                            Data = invoiceDataList,
                            openAmount = decimal.Parse(originalAmount.ToString()),
                            Sequence = sequence
                        };
                        invoiceList.Add(invoice);
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = 200,
                            Message = "عمليه ناجحه",
                            TotalAmount = decimal.Parse(CurAmt.FirstOrDefault().OriginalAmt.ToString()),
                            Brn = ProviderServiceRequestID,
                            Data = datalist,
                            Invoices = invoiceList,
                            Description = customerName
                        };

                        foreach (var item in inquiryResponse.Data)
                        {
                            item.name = item.value;
                        }
                    }
                    else if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 2099 && insurance.BankSvcRs.Status.ShortDesc.Contains("Invalid Billing Account"))
                    {
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = -1,
                            Message = "رقم المدفوعة غير صحيح",
                            TotalAmount = 0,
                            Brn = ProviderServiceRequestID,
                            Data = null,
                            Invoices = null,
                            Description = "رقم المدفوعة غير صحيح"
                        };
                    }
                    else if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 2099 && insurance.BankSvcRs.Status.ShortDesc.Contains("Bill not available for payment"))
                    {
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = -1,
                            Message = "لا توجد فواتير مستحقة للدفع",
                            TotalAmount = 0,
                            Brn = ProviderServiceRequestID,
                            Data = null,
                            Invoices = null,
                            Description = "لا توجد فواتير مستحقة للدفع"
                        };
                    }
                    else
                    {
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = -1,
                            Message = "خطا عام",
                            TotalAmount = 0,
                            Brn = ProviderServiceRequestID,
                            Data = null,
                            Invoices = null,
                            Description = "خطا عام"
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return inquiryResponse;
        }
        private SIPayRes CairoChamberPayment_API(int ServiceID, PaymentRequest Model, string requestId, string fees, int request, string mobile)
        {
            SIPayRes payResponse = null;
            MomkenService.Models.ChamberPayment.EFBPS efRes = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(inquiryResponseString);

                var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
                var billingAcct = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct.ToString();
                var sequence = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.FirstOrDefault().Sequence;
                var originalAmount = Model.Amount;
                var pmtRefInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
                var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Efinance/PostPaidPaymentCairoChamber?RequestID=" + requestId + "&EPayBillRecID=" + epayBillRec + "&PmtID=" + requestId + "&BillNumber=" + billNumber + "&PmtRefInfo=" + pmtRefInfo + "&PayAmt=" + originalAmount + "&FeesAmt=" + fees + "&BillingAcct=" + billingAcct + "&BillerID=" + "12223" + "&Sequence=" + sequence + "&Mobile=" + mobile);

                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\sohola-cairochamb.txt";
                sb.Append(Environment.NewLine + " Request Payment>>> " + BaseAddress);
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                httpWebRequest.ContentLength = 0;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"{\"SignonRq\":{\"ClientDt\":\"2023-07-26T20:49:10.425\",\"LanguagePref\":\"ar-eg\",\"SignonProfile\":{\"Sender\":\"EPAY\",\"Receiver\":\"0057\",\"MsgCode\":\"RPADVRS\"}},\"BankSvcRs\":{\"Status\":{\"StatusCode\":\"0\",\"ShortDesc\":\"Payment Advice Accepted\"},\"RqUID\":\"19717165\",\"PmtAdviceRs\":{\"PmtRecAdviceStatus\":{\"PmtTransId\":{\"PmtId\":\"19717165704721-07262023-\",\"PmtIdType\":\"EPTN\"},\"SettlDt\":\"2023-07-26T20:49:10.425\"}}}}";// 

                    sb = new StringBuilder();
                    sb.Append(Environment.NewLine + " Response Payment>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    efRes = new JavaScriptSerializer().Deserialize<MomkenService.Models.ChamberPayment.EFBPS>(response);

                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();

                    if (efRes != null && efRes.BankSvcRs.Status != null && efRes.BankSvcRs.Status.StatusCode == "0")
                    {
                        var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        payResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = billingAcct,
                            Code = "200",
                            Description = customerName,
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            ProviderTransactionID = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                            Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                            TransactionId = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString()
                        };
                    }
                    else
                    {
                        payResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = "عمليه فاشلة"

                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return payResponse;
        }
        private SIPayRes EfinanceCommonPayment_API(int ServiceID, PaymentRequest Model, string requestId, string fees, int request)
        {
            SIPayRes payResponse = null;
            Models.EfinancePay.EFBPS efRes = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(inquiryResponseString);


                var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
                var billingAcct = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct.ToString();
                var sequence = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.FirstOrDefault().Sequence;
                var originalAmount = Model.Amount;
                var pmtRefInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
                var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;
                //var billerid = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillerId;

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Efinance/PostPaidPayment?RequestID=" + request + "&EPayBillRecID=" + epayBillRec + "&Sequence=" + sequence + "&PmtID=" + requestId + "&BillNumber=" + billNumber + "&PmtRefInfo=" + pmtRefInfo + "&PayAmt=" + originalAmount + "&FeesAmt=" + fees + "&BillingAcct=" + billingAcct + "&BillerID=" + "50091", "&Sequence=" + sequence);

                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\sohola-cairochamb.txt";
                sb.Append(Environment.NewLine + " Request Payment>>> " + BaseAddress);
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                httpWebRequest.ContentLength = 0;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"{\"SignonRq\":{\"ClientDt\":\"2023-07-26T20:49:10.425\",\"LanguagePref\":\"ar-eg\",\"SignonProfile\":{\"Sender\":\"EPAY\",\"Receiver\":\"0057\",\"MsgCode\":\"RPADVRS\"}},\"BankSvcRs\":{\"Status\":{\"StatusCode\":\"0\",\"ShortDesc\":\"Payment Advice Accepted\"},\"RqUID\":\"19717165\",\"PmtAdviceRs\":{\"PmtRecAdviceStatus\":{\"PmtTransId\":{\"PmtId\":\"19717165704721-07262023-\",\"PmtIdType\":\"EPTN\"},\"SettlDt\":\"2023-07-26T20:49:10.425\"}}}}";// 

                    sb = new StringBuilder();
                    sb.Append(Environment.NewLine + " Response Payment>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();

                    efRes = new JavaScriptSerializer().Deserialize<Models.EfinancePay.EFBPS>(response);

                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();

                    if (efRes != null && efRes.BankSvcRs.Status != null && efRes.BankSvcRs.Status.StatusCode == 0)
                    {
                        var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        payResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = billingAcct,
                            Code = "200",
                            Description = customerName,
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            ProviderTransactionID = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                            Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                            TransactionId = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString()
                        };
                    }
                    else
                    {
                        payResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = "عمليه فاشلة"

                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return payResponse;
        }

        private SIPayRes InsurancePayment_IN(int ServiceID, PaymentRequest Model, string requestId, string fees, int request)
        {
            SIPayRes payResponse = null;
            Models.EfinancePay.EFBPS efRes = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(inquiryResponseString);


                var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
                var billingAcct = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.AccountId.BillingAcct.ToString();
                var sequence = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.FirstOrDefault().Sequence;
                var originalAmount = Model.Amount;
                var pmtRefInfo = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillRefInfo;
                var billNumber = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.BillNumber;

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8903/Payment/{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}", requestId, epayBillRec, sequence, request, pmtRefInfo, billingAcct, billNumber, Model.Amount, fees, ServiceID);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"<EFBPS> <SignonRq> <ClientDt>2022-11-16T15:49:24</ClientDt> <LanguagePref>ar-eg</LanguagePref> <SignonProfile> <Sender>EPAY</Sender> <Receiver>55554</Receiver> <MsgCode>RPADVRS</MsgCode> </SignonProfile> </SignonRq> <BankSvcRs> <Status> <StatusCode>0</StatusCode> <ShortDesc>Payment Advice Accepted</ShortDesc> </Status> <RqUID>2gbzu0-20024415-3292123311405059</RqUID> <PmtAdviceRs> <PmtRecAdviceStatus> <PmtTransId> <PmtId>202299002528871093</PmtId> <PmtIdType>EPTN</PmtIdType> </PmtTransId> <SettlDt>2022-11-17T00:00:00</SettlDt> </PmtRecAdviceStatus> </PmtAdviceRs> </BankSvcRs> </EFBPS>";// 
                    var serializer = new XmlSerializer(typeof(Models.EfinancePay.EFBPS));

                    using (TextReader reader = new StringReader(response))
                    {
                        efRes = (Models.EfinancePay.EFBPS)serializer.Deserialize(reader);
                    }

                    L = new Logging(JsonConvert.SerializeObject(efRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();

                    if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
                    {
                        var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        payResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = billingAcct,
                            Code = "200",
                            Description = customerName,
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            ProviderTransactionID = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString(),
                            TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                            Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                            TransactionId = efRes.BankSvcRs.PmtAdviceRs.PmtRecAdviceStatus.PmtTransId.PmtId.ToString()
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {
            }
            return payResponse;
        }
        private InquiryResponse BeeInquiry(int request_id, string Tele_number, string parameterInput2, string serviceId)
        {
            string responseString = "", baseAddress = "";
            InquiryResponse inquiryResponse = null;
            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = int.Parse(serviceId);// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = Tele_number.ToString();
                topupRequest.parameterInput2 = parameterInput2;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);
                }
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    var response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                    var datalist = new List<data>();
                    var data = new data() { key = "CustomerName", name = "التفاصيل", value = response.InfoText };
                    datalist.Add(data);

                    var invoiceDataList = new List<data>();
                    var invoiceData = new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = response.amount.ToString() };
                    invoiceDataList.Add(invoiceData);

                    var invoiceList = new List<Invoices>();
                    var invoice = new Invoices()
                    {
                        Amount = response.amount,
                        Data = invoiceDataList,
                        openAmount = response.amount,
                        Sequence = 1
                    };
                    invoiceList.Add(invoice);
                    inquiryResponse = new InquiryResponse()
                    {
                        Code = 200,
                        Message = "عمليه ناجحه",
                        TotalAmount = response.amount + response.chargeAmount,
                        fees = response.chargeAmount,
                        Brn = ProviderServiceRequestID,
                        Data = datalist,
                        Invoices = invoiceList,
                        StringBrn = response.inquiry_transaction_id,
                        Description = response.InfoText
                    };

                    return inquiryResponse;
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return inquiryResponse;
        }

        private SIPayRes BeePayment(string request_id, string brn, string PhoneNumber, string InvoiceTotal, string serviceCharge, int serviceID, string inputParameter2)
        {
            string baseAddress;
            SIPayRes payRes = new SIPayRes();

            int serviceId = serviceID;//306488

            string amount = InvoiceTotal;
            string responseSerivce = "";


            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/TransactionPaymentRequest"; //PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = request_id.ToString();
                directTopupPayment.inquiry_transaction_id = brn;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = PhoneNumber;
                directTopupPayment.parameterInput2 = inputParameter2;
                directTopupPayment.serviceId = serviceId;
                directTopupPayment.ServiceVersion = 184;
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
                    //responseSerivce = "{\n \"success\": true,\n \"language\": \"en\",\n \"action\": \"TransactionPayment\",\n \"version\": 2,\n \"data\": {\n \"transaction_id\": \"310313827391\",\n \"status\": \"SUCCESS\",\n \"status_text\": \"ناجح\",\n \"date_time\": \"13/04/2022 13:11:52\",\n \"details_list\": [\n []\n ]\n }\n}";//streamReader.ReadToEnd();
                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status == "SUCCESS" || response.data?.status == "IN_PROGRESS"
                        || response.data?.status == "NEW" || response.data?.status_text?.ToLower() == "success"))////o["success"].ToString() == "true"
                    {
                        payRes = new SIPayRes()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "200",
                            Description = response.data?.details_list?.Count > 0 ? string.Join(",",
                                                                        response.data.details_list.FirstOrDefault()
                                                                        .Select(x => new
                                                                        {
                                                                            desc = x.key.Replace("customer_name", "اسم العميل")
                                                                                        .Replace("due_date", "عن تاريخ")
                                                                                        .Replace("total_outstanding", "اجمالي المتبقي")
                                                                                        .Replace("remain_install", "الاقساط المتبقية")
                                                                                        .Replace("next_monthly_install", "قسط الشهر القادم")
                                                                                        .Replace("next_due_date", "تاريخ الاستحقاق القادم")
                                                                                        .Replace("original_due_amount", "المبلغ المتبقي") + ": " + x.value + Environment.NewLine
                                                                        })
                                                                        .Select(x => x.desc)) : "عملية ناجحة",
                            Message = "عملية ناجحة",
                            ProviderTransactionID = response.data?.transaction_id,
                            TotalWithAddedMoney = amount + serviceCharge,
                            Total_Amount = amount + serviceCharge,
                            TransactionId = response.data?.transaction_id
                        };
                    }
                    else
                    {
                        payRes = new SIPayRes()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "-1",
                            Description = "عملية فاشلة",
                            Message = "عملية فاشلة",
                        };
                    }
                }

            }
            catch (System.Exception ex)
            {
                responseSerivce = ex.Message;
                payRes = new SIPayRes()
                {
                    AddedMoney = serviceCharge,
                    BillingAccount = PhoneNumber,
                    Code = "-1",
                    Description = "عملية فاشلة",
                    Message = "عملية فاشلة",
                };
            }
            return payRes;
        }
        public static decimal GetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/TransactionPaymentRequest/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
                topupRequest.quantity = 0;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    result = decimal.Parse(response);
                }
            }
            catch (System.Exception ex)
            {
                return 0;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }

        //************************************************************************

        private InquiryResponse MasarySwitchInquiry(int request_id, string Tele_number, string parameterInput2, string serviceId)
        {
            string responseString = "", baseAddress = "";
            InquiryResponse inquiryResponse = null;
            try
            {
                baseAddress = @"http://localhost:8100/api/Masary/TransactionRequest";// PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 120000;

                TopupRequest topupRequest = new TopupRequest();
                topupRequest.lang = "ar";
                topupRequest.amount = 0;        //inquiry
                topupRequest.serviceId = int.Parse(serviceId);// newServiceID;
                topupRequest.externalId = request_id.ToString();
                topupRequest.parameterInput = Tele_number.ToString();
                topupRequest.parameterInput2 = parameterInput2;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);
                }
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    var response = new JavaScriptSerializer().Deserialize<TopUpResponse>(responseString);

                    string amount = "";
                    string infoText = response.InfoText;
                    string pattern = @"القيمة المستحقة للفاتورة (\d+(\.\d+)?)";
                    Match match = Regex.Match(infoText, pattern);
                    amount = match.Groups[1].Value;
                    var amountValue = decimal.Parse(amount);

                    var datalist = new List<data>();
                    var data = new data() { key = "CustomerName", name = "التفاصيل", value = response.InfoText };
                    datalist.Add(data);

                    var invoiceDataList = new List<data>();
                    var invoiceData = new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = amount };
                    invoiceDataList.Add(invoiceData);

                    var invoiceList = new List<Invoices>();
                    var invoice = new Invoices()
                    {
                        Amount = amountValue,
                        Data = invoiceDataList,
                        openAmount = amountValue,
                        Sequence = 1
                    };
                    invoiceList.Add(invoice);
                    inquiryResponse = new InquiryResponse()
                    {
                        Code = 200,
                        Message = "عمليه ناجحه",
                        TotalAmount = amountValue + response.chargeAmount,
                        fees = response.chargeAmount,
                        Brn = ProviderServiceRequestID,
                        Data = datalist,
                        Invoices = invoiceList,
                        StringBrn = response.inquiry_transaction_id,
                        Description = response.InfoText
                    };

                    return inquiryResponse;
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return inquiryResponse;
        }

        private SIPayRes MasarySwitchPayment(string request_id, string brn, string PhoneNumber, string InvoiceTotal, string serviceCharge, int serviceID, string inputParameter2)
        {
            string baseAddress;
            SIPayRes payRes = new SIPayRes();

            int serviceId = serviceID;//306488

            string amount = InvoiceTotal;
            string responseSerivce = "";


            try
            {
                baseAddress = @"http://localhost:8100/api/Masary/TransactionPaymentRequest"; //PSC[0];
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;

                DirectTopupPayment directTopupPayment = new DirectTopupPayment();
                directTopupPayment.amount = decimal.Parse(amount);
                directTopupPayment.externalId = request_id.ToString();
                directTopupPayment.inquiry_transaction_id = brn;
                directTopupPayment.lang = "ar";
                directTopupPayment.parameterInput = PhoneNumber;
                directTopupPayment.parameterInput2 = inputParameter2;
                directTopupPayment.serviceId = serviceId;
                directTopupPayment.ServiceVersion = 533;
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
                    //responseSerivce = "{\n  \"success\": true,\n  \"language\": \"ar\",\n  \"action\": \"TransactionPayment\",\n  \"version\": 2,\n  \"error_code\": 0,\n  \"error_text\": null,\n  \"data\": {\n    \"transaction_id\": \"414720197577\",\n    \"status\": \"SUCCESS\",\n    \"status_text\": \"ناجح\",\n    \"date_time\": \"27/05/2023 23:40:26\",\n    \"details_list\": [\n      [\n        {\n          \"key\": \"client_id\",\n          \"value\": \"29502011211041\"\n        },\n        {\n          \"key\": \"client_name\",\n          \"value\": \"ايه يحي يحي محمد الشحات\"\n        },\n        {\n          \"key\": \"client_phone\",\n          \"value\": \"1286049692\"\n        },\n        {\n          \"key\": \"installment_number\",\n          \"value\": \"30180013663009028\"\n        },\n        {\n          \"key\": \"installment_amount\",\n          \"value\": \"777.25\"\n        },\n        {\n          \"key\": \"due_date\",\n          \"value\": \"6/7/2023 12:00:00 AM\"\n        },\n        {\n          \"key\": \"remaining_amount_of_loan\",\n          \"value\": \"17876.75\"\n        },\n        {\n          \"key\": \"remaining_no_installments\",\n          \"value\": \"23.0\"\n        },\n        {\n          \"key\": \"other_fees\",\n          \"value\": \"0.0\"\n        }\n      ]\n    ]\n  }\n}";//streamReader.ReadToEnd();
                    DirectPaymnentResponse response = new JavaScriptSerializer().Deserialize<DirectPaymnentResponse>(responseSerivce);
                    if (response.success && (response.data?.status_text == "ناجح" || response.data?.status == "SUCCESS" || response.data?.status == "IN_PROGRESS"
                        || response.data?.status == "NEW" || response.data?.status_text?.ToLower() == "success"))////o["success"].ToString() == "true"
                    {
                        payRes = new SIPayRes()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "200",
                            Description = response.data?.details_list?.Count > 0 ? string.Join(",",
                                                                        response.data.details_list.FirstOrDefault()
                                                                        .Select(x => new
                                                                        {
                                                                            desc = x.key.Replace("customer_name", "اسم العميل")
                                                                                        .Replace("due_date", "عن تاريخ")
                                                                                        .Replace("total_outstanding", "اجمالي المتبقي")
                                                                                        .Replace("remain_install", "الاقساط المتبقية")
                                                                                        .Replace("next_monthly_install", "قسط الشهر القادم")
                                                                                        .Replace("next_due_date", "تاريخ الاستحقاق القادم")
                                                                                        .Replace("original_due_amount", "المبلغ المتبقي") + ": " + x.value + Environment.NewLine
                                                                        })
                                                                        .Select(x => x.desc)) : "عملية ناجحة",
                            Message = "عملية ناجحة",
                            ProviderTransactionID = response.data?.transaction_id,
                            TotalWithAddedMoney = amount + serviceCharge,
                            Total_Amount = amount + serviceCharge,
                            TransactionId = response.data?.transaction_id
                        };
                    }
                    else
                    {
                        payRes = new SIPayRes()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = PhoneNumber,
                            Code = "-1",
                            Description = "عملية فاشلة",
                            Message = "عملية فاشلة",
                        };
                    }
                }
            }
            catch (System.Exception ex)
            {
                responseSerivce = ex.Message;
                payRes = new SIPayRes()
                {
                    AddedMoney = serviceCharge,
                    BillingAccount = PhoneNumber,
                    Code = "-1",
                    Description = "عملية فاشلة",
                    Message = "عملية فاشلة",
                };
            }
            return payRes;
        }
        public static decimal MasaryGetServiceCharge(int serviceId, double amount)
        {
            string baseAddress = "";
            decimal result = 0;
            try
            {
                baseAddress = @"http://localhost:8100/api/Masary/GetServiceCharge";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 40000;

                GenerateCardTestInputDTO topupRequest = new GenerateCardTestInputDTO();
                topupRequest.lang = "ar";
                topupRequest.amount = amount;        //inquiry
                topupRequest.service_id = serviceId;// newServiceID;
                topupRequest.quantity = 0;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    result = decimal.Parse(response);
                }
            }
            catch (System.Exception ex)
            {
                return 0;
            }
            // action_result = "{\"transactionId\": \"123456\",\"vouchers\": [{\"pin\": \"3637269011199244\",\"serial\": \"008776967246\"},{\"pin\": \"0063037313485256\",\"serial\": \"008776967247\"}]}";
            return result;
        }

        //**//**//**//
        /// <summary>
        /// Sohola, masryPay, Cairo chamber
        /// </summary>
        /// <param name="model"></param>
        /// <param name="ServiceID"></param>
        /// <returns></returns>
        private InquiryResponse Efinance_CommonInquiry(UserData LoginedUser, InquiryRequest model, int ServiceID)
        {

            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            // string Password = Model.Password;
            string CenterID = LoginedUser.AccountID;
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);


            // ServiceID = 241; // change george 
            string response = "";

            var log_in = new InquiryResponse();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, CenterID); // ACCOUNTID

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        L = new Logging(JsonConvert.SerializeObject(UserId) + "-DenominationID:" + ServiceID + "-BillingAccount:" + model.BillingAccount, ProviderServiceRequestID, 1);
                        L.Exeucte();

                        string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss");

                        if (ServiceID == 915) // sohola service id db and android
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "50091", "pen", model.NationalId, LoginedUser, model);
                        }
                        else if (ServiceID == 254) // masr pay 
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "13334", "pen", model.BillingAccount, LoginedUser, model);
                        }

                        else if (D.ServiceID == 115) //cairo chamber 
                        {
                            string billingaccount = "";
                            string mobile = model.BillingAccount.Split('-')[0];
                            string billAcc = model.BillingAccount.Split('-')[1];

                            billingaccount = "1-" + D.NameAr + "-" + billAcc; // commerical number

                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "12223", "pen", billingaccount, LoginedUser, model);
                            log_in.BillingAccount = log_in.BillingAccount + "-" + mobile;       //add mobile for payment
                        }

                        //Logging Provider Response
                        L = new Logging(JsonConvert.SerializeObject(log_in), log_in.Brn, 4);
                        L.Exeucte();

                        if (log_in.Code == 200)
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch (Exception exp)
                    {
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();

                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }
            }
            return log_in;
        }
        private InquiryResponse EfinanceCommonInquiry_API(string requestId, string billerId, string serviceType, string billingAccount, UserData LoginedUser, InquiryRequest Model)
        {
            var inquiryResponse = new InquiryResponse();
            string response = "";
            try
            {
                string URLAddress = string.Format("http://localhost:8100/api/Efinance/PostEnquireBills?BillingAcct=" + billingAccount + "&ServiceType=" + serviceType + "&BillerID=" + billerId + "&RequestID=" + requestId);

                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\sohola-cairochamb.txt";
                sb.Append(Environment.NewLine + " Request Inquiry>>> " + URLAddress);
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();

                ServicePointManager.ServerCertificateValidationCallback = new
                RemoteCertificateValidationCallback
                (
                   delegate { return true; }
                );
                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";

                httpRequest.Method = "POST";
                httpRequest.Timeout = 120000;
                httpRequest.ContentLength = 0;

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();

                    sb = new StringBuilder();
                    sb.Append(Environment.NewLine + " Response Inquiry>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    if (statusCode.ToString() == "OK")
                    {
                        MomkenService.Models.TamweelyResponse.Root souholaRes = null;

                        souholaRes = new JavaScriptSerializer().Deserialize<MomkenService.Models.TamweelyResponse.Root>(response);

                        if (souholaRes != null && souholaRes.bankSvcRs.status.statusCode == "0")
                        {

                            var customerName = souholaRes.bankSvcRs.billInqRs.billRec.msg[0].text;
                            var sequence = souholaRes.bankSvcRs.billInqRs.billRec.billInfo.curAmt.FirstOrDefault().sequence;
                            var originalAmount = souholaRes.bankSvcRs.billInqRs.billRec.billInfo.curAmt.FirstOrDefault().originalAmt;
                            var epaybillrec = souholaRes.bankSvcRs.billInqRs.billRec.ePayBillRecID;

                            var datalist = new List<data>();
                            var data = new data() { key = "CustomerName", name = "التفاصيل", value = customerName };
                            datalist.Add(data);

                            var invoiceDataList = new List<data>();
                            var invoiceData = new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = originalAmount.ToString() };
                            invoiceDataList.Add(invoiceData);

                            var invoiceList = new List<Invoices>();
                            var invoice = new Invoices()
                            {
                                Amount = decimal.Parse(originalAmount.ToString()),
                                Data = invoiceDataList,
                                openAmount = decimal.Parse(originalAmount.ToString()),
                                Sequence = Convert.ToInt32(sequence)
                            };
                            invoiceList.Add(invoice);
                            inquiryResponse = new InquiryResponse()
                            {
                                Code = 200,
                                Message = "عمليه ناجحه",
                                TotalAmount = decimal.Parse(souholaRes.bankSvcRs.billInqRs.billRec.billInfo.curAmt.FirstOrDefault().originalAmt.ToString()),
                                Brn = ProviderServiceRequestID,
                                Data = datalist,
                                Invoices = invoiceList,
                                Description = customerName,
                                BillingAccount = billingAccount
                                //,epaybillrec = epaybillrec
                            };
                        }
                        else
                        {
                            inquiryResponse = new InquiryResponse()
                            {
                                Code = -1,
                                Message = "عمليه فاشلة"

                            };
                        }
                    }
                }
            }
            catch (Exception e)
            {

                L = new Logging(e.Message, ProviderServiceRequestID, 4);
                L.Exeucte();

                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId.ToString()));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);

            }

            return inquiryResponse; //inquiryResponse;
        }
        private FeesResponse EfinanaceFees_Common(FeesRequest Model, int serviceid, int userid)
        {
            FeesResponse feesResponse = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));

                MomkenService.Models.TamweelyResponse.Root inquiryResponse = JsonConvert.DeserializeObject<MomkenService.Models.TamweelyResponse.Root>(inquiryResponseString);

                var epayBillRec = inquiryResponse.bankSvcRs.billInqRs.billRec.ePayBillRecID;
                var billingAcct = inquiryResponse.bankSvcRs.billInqRs.billRec.billInfo.accountId.billingAcct.ToString();
                var sequence = inquiryResponse.bankSvcRs.billInqRs.billRec.billInfo.curAmt.FirstOrDefault().sequence;
                var enteredamount = Model.Amount;


                //Add ProviderServiceRequest
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAcct, null, serviceid, userid);
                string requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyymmss");

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/Efinance/Fees?RequestID=" + requestId + "&EPayBillRecID=" + epayBillRec + "&Sequence=" + sequence + "&Amt=" + enteredamount);

                ServicePointManager.ServerCertificateValidationCallback = new
               RemoteCertificateValidationCallback
               (
                  delegate { return true; }
               );

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                httpWebRequest.ContentLength = 0;


                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    L = new Logging(response + ":" + "EfinanaceFees", ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    Models.MomknServices.Models.EfinancePrepaidCardFees.EFBPSResponse fees = null;
                    var serializer = new XmlSerializer(typeof(MomknServices.Models.EfinanceFees.EFBPS));


                    fees = new JavaScriptSerializer().Deserialize<Models.MomknServices.Models.EfinancePrepaidCardFees.EFBPSResponse>(response);


                    if (fees != null && fees.BankSvcRs.Status != null && fees.BankSvcRs.Status.StatusCode == "0")
                    {
                        var feesAmt = fees.BankSvcRs.FeeInqRs.FeesAmt.Amt;

                        var datalist = new List<data>();
                        var data = new data() { key = "تكلفه الخدمه", name = null, value = feesAmt.ToString() };
                        datalist.Add(data);

                        feesResponse = new FeesResponse()
                        {
                            Code = 200,
                            Message = "عمليه ناجحه",
                            TotalAmount = decimal.Parse(enteredamount.ToString()) + decimal.Parse(feesAmt.ToString()),
                            Amount = decimal.Parse(enteredamount.ToString()),
                            Data = datalist,
                            Fees = decimal.Parse(feesAmt.ToString()),
                            Brn = Model.Brn


                        };
                    }

                    else
                    {
                        feesResponse = new FeesResponse()
                        {
                            Code = -1
                        };
                    }

                }
            }

            catch (System.Exception ex)
            {
            }
            return feesResponse;



        }
        private SIPayRes CairoChamberPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            InquiryResponse inquiryResponse = new InquiryResponse();
            string customerName = string.Empty;
            //252 cairo chamber
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 252, LoginedUser.AccountID);

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Model.Language);
            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                            inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                            string mobile = inquiryResponse.BillingAccount.Split('-')[3];
                            customerName = inquiryResponse.Data.Where(x => x.key == "CustomerName").FirstOrDefault().value;

                            var feesRequest = new FeesRequest()
                            {
                                Amount = Model.Amount,
                                Brn = Model.Brn,
                                ServiceListVersion = "1",
                                Version = "1"
                            };
                            var feesModel = EfinanaceFees_Common(feesRequest, ServiceID, UserId);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;
                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                                //Logging Client Request
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                string requestId = DateTime.Now.ToString("yyyyMMddhhmmss");

                                paymentResponse = CairoChamberPayment_API(int.Parse(D.OldDenominationID), Model, requestId, Fees.ToString(), NewRequestId, mobile);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);
                                //Logging Provider Response
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    //o = JObject.Parse(PR.Message);
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                        if (ds.Tables.Count > 0)
                                        {
                                            if (ds.Tables[0].Rows.Count > 0)
                                            {
                                                if (true)
                                                {
                                                    if (ds.Tables[0].Rows[0][0].ToString() == "2" || ds.Tables[0].Rows[0][0].ToString() == "4")
                                                    {
                                                        if (ds.Tables[0].Rows[0][0].ToString() == "4")
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(4, NewRequestId);
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                                        }

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId).ToString());

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                                        commission.Exeucte();
                                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(ds.Tables[0].Rows[0][1].ToString()), DS.ServiceProviderID, CI.Name);
                                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                                    }
                                                }
                                            }
                                        }

                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                    }
                                }

                                else if (paymentResponse.Code == "-300")
                                {
                                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", Model.BillingAccount, Model.Amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    DB_Request.UpdateRequestStatus(4, NewRequestId);
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                }
                                else
                                {
                                    DB_Request.UpdateRequestStatus(3, NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                                    //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = Model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = customerName;
            SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
            SPR.BillingAccount = paymentResponse.BillingAccount;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }

            return SPR;
        }
        //**//**//**//
    }
}
////****