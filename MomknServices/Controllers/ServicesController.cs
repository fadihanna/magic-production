using MomknServices.Classes;
using MomknServices.Classes.Damen;
using MomknServices.Classes.DAO;
using MomknServices.ClientAPIs;
using MomknServices.Constants;
using MomknServices.DBLayer;
using MomknServices.IntegerationLayer;
using MomknServices.Models;
using MomknServices.Models.ABA;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;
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
using System.Net.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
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
        private static readonly Dictionary<int, int> serviceMapping = new Dictionary<int, int>
    {
        { 985, 1099 },{638, 627},
        { 986, 237 },
            { 910,1323},{ 997,1322},{ 907,1442},{ 905,1446},{ 903,1438},{ 906,1439},{ 911,1038},{ 994,2115},{987,1748 }
    };
        private static readonly Dictionary<int, string> serviceInqRequestNames = new Dictionary<int, string>
{
    { 986, "tanmya_inq" },
            {638,"bill_inq" },
    { 985, "BillInqRq" },
    { 910, "tamweely_inq" },
            { 997,"sanda_inq"},
            { 907,"contact_inq"}, { 905,"contact_inq" }, { 903,"contact_inq"} ,{ 906,"contact_inq"},{ 911,"handicrafts_inq"},{994,"customerIdentifier"},{ 987,"halan_inq"}
};
        private static readonly Dictionary<int, string> servicePayRequestNames = new Dictionary<int, string>
    {
        { 986, "tanmya_pay" },
           
        { 985, "PmtNotifyRq" },
         {910, "tamweely_pay" },  { 997,"sanda_pay"},{ 907,"contact_pay"},{ 905,"contact_pay"},{ 903,"contact_pay"},{ 906,"contact_pay"},{ 911,"handicrafts_pay"}, {638, "bill_pay"},{ 994,"customerIdentifier"},{ 987,"halan_pay"}
    };
        private static readonly Dictionary<int, string> serviceFiledsNames = new Dictionary<int, string>
    {
        { 986, "customerNationalId" },
        { 985, "NationalID" },
          
        {910, "NATIONALID" },{ 997,"NationalID" },{ 907,"billingAcct"},{ 905,"billingAcct"},{ 903,"billingAcct"},{ 906,"billingAcct"},{911,"national_id"}, {638,"customer_number"},{ 987,"customerIdentifier"} , { 994,"customerIdentifier"}
    };
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


        IAccountsApi api;
        public servicesController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/inquiry")]
        public InquiryResponse Inquiry([FromBody] InquiryRequest Model, int ServiceID)
        {
            System.IO.File.AppendAllText(System.Web.Hosting.HostingEnvironment.MapPath("~/InquiryLog.txt"), $"[{DateTime.Now}] REQ (Service {ServiceID}): {Newtonsoft.Json.JsonConvert.SerializeObject(Model)}{Environment.NewLine}");
            var billerIds = new List<int>();
            billerIds.Add(55554);
            billerIds.Add(644);

            var billerIdsWithDate = new List<int>();
            billerIdsWithDate.Add(645);
            // billerIdsWithDate.Add(784);
            //     billerIdsWithDate.Add(786);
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
                int[] services = { 788, 787, 645 };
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
            
            InquiryResponse I = new InquiryResponse();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            var userLanguages = HttpContext.Current.Request.UserLanguages;
            if (userLanguages != null)
                CI = userLanguages.Count() > 0 ? new CultureInfo(userLanguages[0]) : CultureInfo.InvariantCulture;

            // Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            Denomination D = DB_Denomination.GetDenominationsDetailsPartner(ServiceID);
              if (ServiceID == 909 && D.Partner==9)
            {
                Model.BillingAccount = "1-" + Model.BillingAccount;
            }
            bool isCenterAClassInsrance = false;// Convert.ToBoolean(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
            //"IsCenterAClassInsrance", LoginedUser.AccountID));

            if (ServiceID == 579)
                return I = WEMobileInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 513 || ServiceID == 514 /*|| ServiceID == 990*/ /*|| ServiceID == 646*/ || ServiceID == 504/*|| ServiceID == 915*/)
                return I = KhalesInquiry(LoginedUser, ServiceID, Model);
            else if ((ServiceID == 915 && D.Partner == 9) || ServiceID == 916 || ServiceID == 918 || (ServiceID == 909 && D.Partner == 9) || (ServiceID == 775 && D.Partner == 9)
                || D.ServiceID == 115 || ServiceID == 513 || ServiceID == 514 || ServiceID == 920 || ServiceID == 921 || (ServiceID == 1000 && D.Partner == 9) || ServiceID == 1443)
                return I = Efinance_CommonInquiry(LoginedUser, Model, ServiceID);
            else if (ServiceID == 593 /*|| ServiceID == 1347*/ || ServiceID == 919 /*|| ServiceID == 915*/ || ServiceID == 916 || ServiceID == 918 || D.ServiceID == 120 || D.ServiceID == 87 || ServiceID == 596 || ServiceID == 597 || ServiceID == 598 || ServiceID == 599)
                return I = ZahaInquiry(LoginedUser, ServiceID, Model);
            else if ((ServiceID == 450 || ServiceID == 651) && D.Partner == 2)
                return I = CustomOnLineInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 638 && D.Partner == 2)
                return I = WEMobileInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 777)
                return I = ABAInquiryResponse(LoginedUser, ServiceID, Model);
            else if ((ServiceID == 985 || ServiceID == 910 || ServiceID == 986 || ServiceID == 997 || ServiceID == 911 || ServiceID == 638 || ServiceID == 994 || ServiceID==987|| ServiceID==906) && D.Partner == 15)
                return I = DamenInquiryResponse(LoginedUser, ServiceID, Model);
            else if (D.Partner == 6 || ServiceID == 778 || ServiceID == 910 || ServiceID == 967 || ServiceID == 968 || ServiceID == 1306 || ServiceID == 1307 || ServiceID == 998 || ServiceID == 976 ||
                ServiceID == 986 || ServiceID == 987 || ServiceID == 988 ||
                ServiceID == 989 || ServiceID == 970 || ServiceID == 991 || (ServiceID == 994 && D.Partner == 6) ||
                ServiceID == 995 || ServiceID == 999 || (ServiceID == 909 && D.Partner==6) || (ServiceID == 969 && D.Partner ==6) || ServiceID == 1347 || ServiceID == 1545 || ServiceID == 646 || (ServiceID == 775 && D.Partner==6) || ServiceID == 1419 || (ServiceID == 915 && D.Partner == 6) || (ServiceID == 1345 && D.Partner == 6) || (ServiceID == 774 && D.Partner == 6) || (ServiceID == 997 && D.Partner == 6) || ServiceID == 1296 || ServiceID == 1293 || ServiceID == 1299 || ServiceID == 1291 || ServiceID == 1292 || ServiceID == 1298 || ServiceID == 1297 || (ServiceID == 912 && D.Partner == 6) || (ServiceID == 1000 && D.Partner == 6) || (ServiceID == 985 && D.Partner == 6) || ServiceID == 1295 || (ServiceID == 992 && D.Partner == 6)) // bank naser 1347 gobus
                return I = Fawry_CommonInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 966 || ServiceID == 385 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903
                || ServiceID == 911 || (ServiceID == 912 && D.Partner == 7) || ServiceID == 508 || ServiceID == 1344 || (ServiceID == 1345 && D.Partner == 7) || (ServiceID == 969 && D.Partner == 7) || (ServiceID == 906&& D.Partner ==7) || ServiceID == 907)//|| ServiceID == 969 
                return I = MasaryInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 969 || ServiceID == 970)
                return I = ABAInquiry(LoginedUser, ServiceID, Model);
            //else if (ServiceID == 786 )
            //return I = InsuranceInquiryMomkn(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 72)
            {
                if (D.Partner == 8)
                    return I = InsuranceInquiryMomkn(LoginedUser, ServiceID, Model);
                else if (D.Partner == 5)
                    return I = CustomInsuranceInquiry(LoginedUser, ServiceID, Model);
                else if (D.Partner == 6) // Fawry
                    return I = Fawry_CommonInquiry(LoginedUser, ServiceID, Model);
                else
                    return I = CustomInsuranceInquiryMomkn(LoginedUser, ServiceID, Model);
            }
            else if (isCenterAClassInsrance && ServiceID == 786)
                return I = CustomInsuranceInquiryMomkn(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 1565 || (ServiceID == 985 && D.Partner == 9)||(ServiceID == 909 && D.Partner == 9) || (ServiceID == 992 && D.Partner == 9) || (ServiceID == 1000 && D.Partner == 9) || (ServiceID == 911 && D.Partner == 9) /*|| ServiceID == 646*/)//|| ServiceID == 909)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                return I = CustomInsuranceInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 762 || (ServiceID == 912 && D.Partner == 2) || (ServiceID == 774 && D.Partner == 2) || ServiceID == 767 || (ServiceID == 997 && D.Partner == 2) || (ServiceID == 912 && D.Partner == 2) || ServiceID == 511)
                return I = CustomInstallmentsInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 450 || ServiceID == 651)
                return I = CustomOnLineInquiry(LoginedUser, ServiceID, Model);
            if (billerIdsNID.Contains(ServiceID) || billerIdsNID_IC.Contains(ServiceID) || billerIdsWithDate.Contains(ServiceID))
            {
                I.MaxAmount = I.TotalAmount;
            }
            if (ServiceID == 777 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 || ServiceID == 906 || ServiceID == 907 || ServiceID == 908
                || ServiceID == 910 || ServiceID == 966 || ServiceID == 967 || ServiceID == 968
                || ServiceID == 969 || ServiceID == 970 || ServiceID == 976 || ServiceID == 385)
            {
                I.MaxAmount = 30000M;
            }

            return I;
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

            if ((Model.Amount < D.MinValue || Model.Amount > D.MaxValue) && (D.MinValue != 0 && D.MaxValue != 0))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
            }
            if (isCenterAClassInsrance && ServiceID == 786)
            {
                F = InquireFeesById(Model, ServiceID);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            else if (ServiceID == 513 || ServiceID == 514 /*|| ServiceID==915*/  /*|| ServiceID == 990*/ /*|| ServiceID == 646*/)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
            {
                //F = GetFees(Model, ServiceID);
                F = KhalesFees_IN(Model, D.ServiceID, int.Parse(LoginedUser.UserId));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            //else if (ServiceID == 786)
            //{
            //    F = InquireFees(Model, ServiceID);
            //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            //}
            else if (D.ServiceID == 72)
            {
                if (D.Partner == 8)
                {
                    F = InquireFees(Model, ServiceID);
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                }
                else if (D.Partner == 5)
                {
                    F = EfinanaceFees_IN(Model, D.ServiceID, int.Parse(LoginedUser.UserId), D.ID);
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                }
                else if (D.Partner == 6) // Fawry
                {
                    if (Model.Amount > 1000 && ServiceID == 1605)
                    {
                        F = CustomFeesFor_Common(Model, int.Parse(LoginedUser.UserId));
                    }
                    else
                    {
                        F = FawryFees_Common(Model, ServiceID, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                    }
                }
                else
                {
                    F = InquireFeesById(Model, ServiceID);
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
                }
            }
            //if (ServiceID == 784 || ServiceID == 786 || ServiceID == 644)
            else if ((D.ServiceID == 72 || ServiceID == 651 || (ServiceID == 775 && D.Partner == 9)||(ServiceID == 909 && D.Partner == 9) || (ServiceID == 778 && D.Partner == 9) || ServiceID == 1565 || (ServiceID == 985 && D.Partner == 9) || (ServiceID == 992 && D.Partner == 9) || (ServiceID == 1000 && D.Partner == 9) || (ServiceID == 911 && D.Partner == 9) /*|| ServiceID==915 *//*|| ServiceID == 646*/) && ServiceID != 558 && ServiceID != 557)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
            {
                //F = GetFees(Model, ServiceID);
                F = EfinanaceFees_IN(Model, D.ServiceID, int.Parse(LoginedUser.UserId), D.ID);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            else if ((ServiceID == 915 && D.Partner == 9) || D.ServiceID == 115 || ServiceID == 513 || ServiceID == 514 || ServiceID == 920 || ServiceID == 921 || (ServiceID == 1000 && D.Partner == 9) || ServiceID == 1443 /*|| ServiceID == 646*/)
            {
                F = EfinanaceFees_IN(Model, D.ServiceID, int.Parse(LoginedUser.UserId), D.ID);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            else if (ServiceID == 504)
            {
                var customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.Railway, Model.Amount);
                F = new FeesResponse()
                {
                    Amount = Model.Amount,
                    Brn = Model.Brn,
                    Code = 200,
                    Fees = customFees,
                    Message = "عملية ناجحة",
                    TotalAmount = Model.Amount + customFees
                };
            }
            else if (/*ServiceID == 969 || *//*ServiceID == 970*/false)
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
            else if (ServiceID == 777)
            {
                var customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.ABA, Model.Amount);
                F = new FeesResponse()
                {
                    Amount = Model.Amount,
                    Brn = Model.Brn,
                    Code = 200,
                    Fees = customFees,
                    Message = "عملية ناجحة",
                    TotalAmount = Model.Amount + customFees
                };
            }
            else if ((ServiceID == 985 || ServiceID == 910 || ServiceID == 986 || ServiceID == 997 || ServiceID == 987 || ServiceID == 911 || ServiceID == 638 || ServiceID == 994||ServiceID ==906) && D.Partner == 15)
            {
                int DamenServID = serviceMapping.ContainsKey(ServiceID) ? serviceMapping[ServiceID] : 0;

                string DamenFees = DamenServiceCharge(DamenServID, Model.Amount.ToString()); var datalist = new List<data>();

                var data = new data() { key = "تكلفه الخدمه", name = null, value = DamenFees };
                datalist.Add(data);
                F = new FeesResponse()
                {
                    Code = 200,
                    Message = "عمليه ناجحه",
                    TotalAmount = Model.Amount + decimal.Parse(DamenFees.ToString()),
                    Amount = decimal.Parse(Model.Amount.ToString()),
                    Data = datalist,
                    Fees = decimal.Parse(DamenFees.ToString()),
                    Brn = Model.Brn
                };
            }
            else if (D.Partner == 6 || ServiceID == 967 || ServiceID == 778 || ServiceID == 968 || ServiceID == 1306 || ServiceID == 1307 || ServiceID == 998 || ServiceID == 976 ||
                ServiceID == 986 || ServiceID == 987 || ServiceID == 988 ||
                ServiceID == 989 || ServiceID == 970 || ServiceID == 991 || (ServiceID == 992 && D.Partner == 6) || (ServiceID == 994 && D.Partner == 6) ||
                ServiceID == 995 || ServiceID == 999 || (ServiceID == 909 && D.Partner ==6) || ServiceID == 910 || (ServiceID == 969 &&D.Partner ==6 ) || ServiceID == 1347 || ServiceID == 646 || (ServiceID == 775 && D.Partner == 6) || ServiceID == 1419 || (ServiceID == 915 && D.Partner == 6) || (ServiceID == 1345 && D.Partner == 6) || (ServiceID == 774 && D.Partner == 6) || (ServiceID == 997 && D.Partner == 6) || ServiceID == 1296 || ServiceID == 1293 || ServiceID == 1299 || ServiceID == 1291 || ServiceID == 1292 || ServiceID == 1298 || ServiceID == 1297 || (ServiceID == 912 && D.Partner == 6) || (ServiceID == 1000 && D.Partner == 6) || (ServiceID == 985 && D.Partner == 6)) // bank nasser , gobus,reefy
            {
                F = FawryFees_Common(Model, ServiceID, UserId);
            }
            else if (ServiceID == 385 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 ||( ServiceID == 906 &&D.Partner ==7) || ServiceID == 907 || ServiceID == 908
                || ServiceID == 911 || (ServiceID == 912 && D.Partner == 7) || ServiceID == 966 || ServiceID == 508 || ServiceID == 1344 || (ServiceID == 1345 && D.Partner == 7) || (ServiceID == 969 && D.Partner == 7))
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
            //else if (ServiceID == 909)
            //{
            //    Model.BillingAccount = "1-" + Model.BillingAccount;
            //}
            SIPayRes Response = new SIPayRes();

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            // Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
            Denomination D = DB_Denomination.GetDenominationsDetailsPartner(ServiceID);
            if (ServiceID == 909 &&D.Partner==9)
            {
                Model.BillingAccount = "1-" + Model.BillingAccount;
            }
            bool isCenterAClassInsrance = false;// Convert.ToBoolean(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                //                              "IsCenterAClassInsrance", LoginedUser.AccountID));
            int valid_time = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                            "ValidTimeGAPByCenterIDAndDenominationId2", Model.BillingAccount, LoginedUser.AccountID, ServiceID));

            if (valid_time == 0)
            {
                if (ServiceID == 638 && D.Partner == 2)
                    return Response = WEMobilePayment(LoginedUser, ServiceID, Model);
                else if (ServiceID == 513 || ServiceID == 514 /*|| ServiceID == 990*/ /*|| ServiceID == 646*/ || ServiceID == 504 /*|| ServiceID==915*/)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                    return Response = KhalesPayment(LoginedUser, ServiceID, Model);
                else if (ServiceID == 777)
                    return Response = ABAPaymentResponse(LoginedUser, ServiceID, Model);
                else if ((ServiceID == 985 || ServiceID == 910 
                   ||ServiceID ==906 || ServiceID == 986 || ServiceID == 997 || ServiceID == 911 || ServiceID == 638 || ServiceID == 994 || ServiceID == 987) && D.Partner == 15)
                    return Response = DamenPaymentResponse(LoginedUser, ServiceID, Model);
                else if (D.Partner == 6 || ServiceID == 967 || ServiceID == 778 || ServiceID == 968 || ServiceID == 1306 || ServiceID == 1307 || ServiceID == 998 || ServiceID == 976 || ServiceID == 1582 || ServiceID == 1583 || ServiceID == 1584 ||
                    ServiceID == 986 || ServiceID == 987 || ServiceID == 988 ||
                    ServiceID == 989 || ServiceID == 970 || ServiceID == 991 || (ServiceID == 992 && D.Partner == 6) || (ServiceID == 994 && D.Partner == 6) ||
                    ServiceID == 1595 || ServiceID == 1579 || ServiceID == 995 || ServiceID == 999 || (ServiceID == 909 && D.Partner ==6) || ServiceID == 910 ||( ServiceID == 969 && D.Partner ==6 )|| ServiceID == 1347 || ServiceID == 646 | (ServiceID == 775 && D.Partner == 6) || ServiceID == 1419 || (ServiceID == 915 && D.Partner == 6) || (ServiceID == 1345 && D.Partner == 6) || (ServiceID == 774 && D.Partner == 6) || (ServiceID == 997 && D.Partner == 6) || ServiceID == 1296 || ServiceID == 1293 || ServiceID == 1299 || ServiceID == 1291 || ServiceID == 1292 || ServiceID == 1298 || ServiceID == 1297 || (ServiceID == 912 && D.Partner == 6) || (ServiceID == 1000 && D.Partner == 6) || (ServiceID == 985 && D.Partner == 6)) // bank nasser gobus , reefy
                    return Response = FawryPayment_Common(LoginedUser, ServiceID, Model);
                else if (ServiceID == 901 || ServiceID == 385 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                    || ServiceID == 905 || (ServiceID == 906 && D.Partner == 7) || ServiceID == 907 || ServiceID == 908
                    || ServiceID == 911 || (ServiceID == 912 && D.Partner == 7) || ServiceID == 508 || ServiceID == 1344 || (ServiceID == 1345 && D.Partner == 7)|| (ServiceID == 969 && D.Partner == 7))
                    return Response = MasaryPaymentResponse(LoginedUser, ServiceID, Model);
                else if (ServiceID == 966 || ServiceID == 969 || ServiceID == 970)
                    return Response = BeePaymentResponse(LoginedUser, ServiceID, Model);
                else if (ServiceID == 762 || (ServiceID == 912 && D.Partner == 2) || (ServiceID == 774 && D.Partner == 2) || ServiceID == 767 || (ServiceID == 997 && D.Partner == 2) || (ServiceID == 912 && D.Partner == 2) || ServiceID == 511)
                    return Response = CustomInstallmentsPayment(LoginedUser, ServiceID, Model);
                else if ((ServiceID == 915 && D.Partner == 9) || ServiceID == 920 || ServiceID == 921 || (ServiceID == 1000 && D.Partner == 9) || (ServiceID == 775 && D.Partner == 9) || (ServiceID == 909 && D.Partner == 9) || ServiceID == 1443)
                    return Response = EfinanceCommonPayment(LoginedUser, ServiceID, Model);
                else if (D.ServiceID == 115)
                    return Response = CairoChamberPayment(LoginedUser, ServiceID, Model);
                else if (isCenterAClassInsrance && ServiceID == 786)
                    return Response = CustomInsurancePaymentMomkn(LoginedUser, ServiceID, Model);
                //else if (ServiceID == 786 )
                //return Response = InsurancePaymentMomkn(LoginedUser, ServiceID, Model);
                else if (D.ServiceID == 72)
                {
                    if (D.Partner == 8)
                        return Response = InsurancePaymentMomkn(LoginedUser, ServiceID, Model);
                    else if (D.Partner == 5)
                        return Response = CustomInsurancePayment(LoginedUser, ServiceID, Model);
                    else if (D.Partner == 6) // Fawry
                        return Response = FawryPayment_Common(LoginedUser, ServiceID, Model);
                    else
                        return Response = CustomInsurancePaymentMomkn(LoginedUser, ServiceID, Model);
                }
                else if (D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 646 || ServiceID == 915 || ServiceID == 1565 || (ServiceID == 985 && D.Partner == 9) || (ServiceID == 992 && D.Partner == 9) || (ServiceID == 1000 && D.Partner == 9) || (ServiceID == 911 && D.Partner == 9)||(ServiceID == 909 && D.Partner == 9))     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                    return Response = CustomInsurancePayment(LoginedUser, ServiceID, Model);
                else if (ServiceID == 450 || ServiceID == 651)
                    return Response = CustomOnLinePayment(LoginedUser, ServiceID, Model);
            }
            else
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, "ar");
                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, 2);
                Response.Invoice_num = "-1";
                Response.AddedTime = DateTime.Now.ToString();
                Response.Message = DtMsg.Rows[0][1].ToString();
                Response.Code = DtMsg.Rows[0][0].ToString();
            }
            return Response;
        }

        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/transactions/initiate")]
        public VodafoneCashResponse Initiate(int ServiceID, [FromBody] VodafoneCashRequest model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            var OrangeCash = new VodafoneCashResponse();

            if (ServiceID == 1305)
            {
                OrangeCash = OrangeCashInitiateInquiry(new OrangeCashRequest
                {
                    billingAccount = model.Mobile,
                    Amount = model.Amount
                }, LoginedUser, ServiceID);
            }
            else
            {
                OrangeCash.Message = "هذه الخدمة غير متاحة";
                OrangeCash.Code = -1;
            }
            return OrangeCash;
        }

        [HttpPost]
        [Tokenization]
        [Route("api/services/{ServiceID}/transactions/confirm")]
        public VodafoneCashConfirmResponse Confirm(int ServiceID, [FromBody] VodafoneCashRequest model)
        {
            var OCR = new VodafoneCashConfirmResponse();
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            if (ServiceID == 1305 || ServiceID == 1302) // 430 btc correlation so change denominationid in db 
            {
                OCR = OrangeCashConfirm(new VodafoneCashRequest
                {
                    Amount = model.Amount,
                    Brn = model.Brn,
                    Mobile = model.Mobile,
                }, LoginedUser, ServiceID);
            }
            else
            {
                OCR.Message = "الخدمه غير صحيحه";
                OCR.Code = -1;
            }
            return OCR;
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

        public InquiryResponse Fawry_CommonInquiry(UserData LoginedUser, int ServiceID, InquiryRequest model)
        {
            string inputParameter = string.Empty;
            string inputParameter2 = string.Empty;
            string inputParameter3 = string.Empty;
            string inputParameter4 = string.Empty; // insurance
            string inputParameter5 = string.Empty; // insurance
            var log_in = new InquiryResponse();

            List<int> ContactDenominationIdList = new List<int>() // denominationid
 {
     902,903,904,905,906,907
 };
            List<int> FawryServicesList = new List<int>() // denominationid
 {
     1345,774,997
 };

            if (ServiceID == 986 || ServiceID == 991 || ServiceID == 970)//Tanmya
            {
                model.BillingAccount = model.NationalId;
                inputParameter = model.BillingAccount;
            }
            else if (ServiceID == 1306 || ServiceID == 999)
            {
                inputParameter = model.NationalId;
                inputParameter2 = model.BillingAccount;
            }
            else if (ServiceID == 1307)
            {
                inputParameter = model.NationalId;
                inputParameter2 = model.BillingAccount.Split()[1];
                inputParameter3 = model.BillingAccount.Split()[0];
            }
            else if (ServiceID == 775)
            {
                inputParameter = model.BillingAccount;
                inputParameter = inputParameter.Split('-')[1];
                inputParameter2 = "";
            }
            // condition here for extrabillingacctkey  for insurances
            else if (ServiceID == 784) //تأمينات عمال النقل البرى 
            {
                string[] billingAcct = model.BillingAccount.Split('-');
                inputParameter = billingAcct[0];
                string[] dateFrom = model.DateFrom.Split('/');
                string[] dateTo = model.DateTo.Split('/');
                inputParameter2 = dateFrom[0];
                inputParameter3 = dateFrom[1];
                inputParameter4 = dateTo[0];
                inputParameter5 = dateTo[1];
            }
            else if (ServiceID == 786) // car insurance
            {
                string[] billingAcct = model.BillingAccount.Split('-');
                inputParameter = billingAcct[0];
                inputParameter2 = billingAcct[1];
                inputParameter3 = billingAcct[2];
            }
            else if (ServiceID == 796) // teba3at rakam ta2mini
            {
                inputParameter = model.BillingAccount;
            }
            else if (ServiceID == 645) // 3amlyat m2awlat
            {
                string[] billingAcct = model.BillingAccount.Split('-');
                inputParameter = billingAcct[0];
                string[] dateFrom = model.DateFrom.Split('/');
                string[] dateTo = model.DateTo.Split('/');
                inputParameter2 = dateFrom[0];
                inputParameter3 = dateFrom[1];
                inputParameter4 = dateTo[0];
                inputParameter5 = dateTo[1];
            }
            else if (ServiceID == 990) // mwa2lat bank
            {
                string[] billingAcct = model.BillingAccount.Split('/');
                inputParameter = billingAcct[1];
                inputParameter2 = billingAcct[0];
                inputParameter3 = billingAcct[2];
                inputParameter4 = billingAcct[3];
            }
            else if (ServiceID == 915 || ServiceID == 774 || ServiceID == 1583 || ServiceID == 1582) // sehola
                inputParameter = model.NationalId;

            else if (ServiceID == 1345 || ServiceID == 1584) // المؤسسة المصرية للتمويل
            {
                inputParameter = model.BillingAccount;
            }
            else if (ServiceID == 1000) // erada
            {
                inputParameter = model.NationalId;
                inputParameter2 = "0";

            }
            /*else if (ServiceID == 909) // Misr Life Insurance
            {
                string query = @"
                 SELECT TOP 1 *
                 FROM Balance nolock
                 WHERE tel = @BillingAccount
                   AND denominationid = 909
                   AND CAST(AddedTime AS DATE) = CAST(GETDATE() AS DATE);
                 ";

                object result = DB.ExecuteScalar(
                    System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                    CommandType.Text,
                    query,
                    new SqlParameter("@BillingAccount", model.BillingAccount)
                );

                if (result != null)
                {
                    // Transaction exists today
                    log_in.Code = -1;
                    log_in.Message = "لا يجوز دفع اكثر من عملية للرقم الواحد في اليوم";
                    return log_in;
                }
                inputParameter = model.BillingAccount;

            }*/
            else
            {
                inputParameter = model.BillingAccount;
                inputParameter2 = model.NationalId;
            }
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //  string Password = Model.Password;
            string CenterID = LoginedUser.AccountID;
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            Guid newGuid = Guid.NewGuid();
            string requestID = newGuid.ToString();
            string response = "";



            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, CenterID);

            if (ServiceID == 774) // lead
            {
                myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            }

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {

                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);

                if (D != null)
                {
                    try
                    {
                        if (ContactDenominationIdList.Contains(ServiceID) || FawryServicesList.Contains(ServiceID))
                        {
                            D.NameAr = D.OldDenominationID;
                        }
                        if (ServiceID == 912) // borsaeed
                            D.NameAr = "72897";
                        if (ServiceID == 1000) // erada
                            D.NameAr = "77514";
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        // log_in = FawryCommonInquiry_API(requestID, D.NameAr, inputParameter, inputParameter2, LoginedUser, model /*, model.MobileNumber*/);
                        log_in = FawryCommonInquiry_API(requestID, D.NameAr, inputParameter, inputParameter2, inputParameter3, inputParameter4, inputParameter5, LoginedUser, model /*, model.MobileNumber*/);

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
        public SIPayRes FawryPayment_Common(UserData LoginedUser, int ServiceID, PaymentRequest model)
        {
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string CenterID = LoginedUser.AccountID;

            string TransactionId = "";
            int NewRequestId = 0;
            var log_in = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            SIPayRes SPR = new SIPayRes();
            int DepositeId = 0;
            decimal TotalAmount = 0, Fees = 0, cBalance;
            InquiryResponse inquiryResponse = new InquiryResponse();

            var pmtid = DateTime.Now.ToString("yyyyMMddhhmmss");

            Guid newGuid = Guid.NewGuid();
            string PaymentrequestID = newGuid.ToString();

            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, CenterID);

            if (ServiceID == 774) // lead
            {
                myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 217, LoginedUser.AccountID);
            }

            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
                if (D != null)
                {
                    try
                    {
                        if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        }

                        else if (model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                        else
                        {

                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(model.Brn, ((int)LogTypeID.ClientResponseInquire));

                        var feesRequest = new FeesRequest()
                        {
                            Amount = model.Amount,
                            Brn = model.Brn,
                            ServiceListVersion = "1",
                            Version = "1"
                        };

                        var feesModel = FawryFees_Common(feesRequest, ServiceID, UserId);
                        Fees = feesModel.Fees;
                        TotalAmount = model.Amount + Fees;


                        /*if (ServiceID == 912)
                        {
                            if (model.Amount != inquiryResponse.Invoices.FirstOrDefault().Amount)
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), inquiryResponse.Invoices.FirstOrDefault().Amount, inquiryResponse.Invoices.FirstOrDefault().Amount, D.Interval);
                            }
                        }*/
                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                                if (string.IsNullOrEmpty(model.BillingAccount) && !string.IsNullOrEmpty(paymentResponse.BillingAccount))
                                {
                                    model.BillingAccount = paymentResponse.BillingAccount;
                                }
                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(model.Amount.ToString()), model.BillingAccount, LoginedUser.ChannelIdentifier);

                            string paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");

                            paymentResponse = FawryCommonPayment_API(int.Parse(D.OldDenominationID), model, PaymentrequestID, Fees.ToString(), model.Amount.ToString(), NewRequestId, LoginedUser.ChannelIdentifier, /*mobile,*/paymentId);
                            if (ServiceID == 986)
                                paymentResponse.Description = " رقم الحساب " + paymentResponse.BillingAccount + " " + paymentResponse.Description;
                            if (ServiceID == 796 || ServiceID == 798)
                            {
                                string[] parts = paymentResponse.Description.Split(new string[] { "Minimum " }, StringSplitOptions.None);
                                string firstPart = parts[0];
                                paymentResponse.Description = " رقم القومي  " + Environment.NewLine + paymentResponse.BillingAccount + Environment.NewLine + firstPart;
                            }
                                if (ServiceID == 774)
                                    paymentResponse.Description = " رقم الدفع " + model.BillingAccount + " " + paymentResponse.Description;

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, model.BillingAccount);
                   
                                //Logging Provider Response
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();
                              
                                int retryCount = 5; // Set the number of retries based on your requirement
                            bool success = false;
                            if (paymentResponse.Code == "200")
                            {
                                while (retryCount > 0 && !success)
                                {
                                    try
                                    {
                                        if (model.Amount > 1000 && ServiceID == 1605)
                                        {
                                            decimal percentageFee = model.Amount * 0.0089m;
                                            decimal newfees = Math.Min(percentageFee, 250);
                                            SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);
                                            TotalAmount = model.Amount + newfees;
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, model.BillingAccount, DS.OldServiceId, TotalAmount, newfees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId, ServiceID).ToString());
                                            if (DepositeId > 0)
                                                success = true;

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, model.Amount, newfees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, model.Amount);
                                            commission.Exeucte();
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                        }
                                        else
                                        {
                                            SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                            DB_Request.UpdateRequestStatus(2, NewRequestId);

                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId, ServiceID).ToString());
                                            if (DepositeId > 0)
                                                success = true;

                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, model.Amount);
                                            commission.Exeucte();
                                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                        }
                                    }
                                    catch (SqlException sqlex)
                                    {
                                        //deadlock
                                        if (sqlex.Number == 1205)
                                        {
                                            retryCount--;
                                            Thread.Sleep(2000); //  short duration before retrying
                                        }
                                        else
                                        {
                                            StringBuilder sb = new StringBuilder();
                                            var filePath = @"C:\DB\exception.txt";
                                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + sqlex.Number + "==" + sqlex.Message);
                                            File.AppendAllText(filePath, sb.ToString());
                                            sb.Clear();
                                        }
                                    }
                                }
                            }

                            else if (paymentResponse.Code == "-300")
                            {
                                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", model.BillingAccount, model.Amount, Fees, 1, UserId, model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, model.Amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                DB_Request.UpdateRequestStatus(4, NewRequestId);
                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, model.Amount);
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
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                        }
                         }
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = model.Amount.ToString();
            SPR.TransactionId = TransactionId;
            SPR.ProviderFooter = "powered by fawry";
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = paymentResponse.Description;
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

                        //else if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //    flag = false;
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, CI.Name);
                        //    flag = false;
                        //}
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

                            if (ServiceID == 450) // taqa gas bill
                            {
                                Fees += 1;
                            }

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
                                    //L = new Logging("Line : " + line + "-" + exp.StackTrace + "-" + exp.Message, ProviderServiceRequestID, 4);
                                    //L.Exeucte();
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

                }

            }
            IR.Code = int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = DtMsg.Rows[0][1].ToString();

            return IR;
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

                //if (model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, model.Brn, 2, serviceId, int.Parse(userId)) > 0)
                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                //else
                //{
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
                //}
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
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);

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
                        if (ServiceID == 912) // borsaeed momken
                            D.NameAr = D.OldDenominationID;
                        else if (ServiceID == 985) //
                            D.NameAr = "1974";

                            IR = Taqa_NatGas_Inquiry_Result(int.Parse(D.NameAr), Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 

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
                            List<data> datas = new List<data>();
                            datas.Add(new data() { key = "CustomerName", name = IR.Message, value = IR.Message });
                            IR.Data = datas;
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
        private InquiryResponse KhalesInquiry(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            InquiryResponse IR = new InquiryResponse();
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

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount.Split('-')[0];

                        IR = KhalesInquiry_IN(int.Parse(D.OldDenominationID), Model, efinancerequestId, "Pen");// Taqa_NatGas_Inquiry_Result(ServiceID, Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 
                        IR.DateFrom = Model.DateFrom;
                        IR.DateTo = Model.DateTo;
                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Provider Response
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

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        //string efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount.Split('-')[0];
                        string efinancerequestId = string.Empty;
                        if (ServiceID == 990) // m2awlat bank
                        {
                            efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + GetData.GenerateRandomNumeric(6);
                        }
                        else
                            efinancerequestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount.Split('-')[0];

                        string serviceType = string.Empty;

                        if (ServiceID == 775)
                        {
                            serviceType = "RFY";
                            if (!Model.BillingAccount.Contains("-"))
                                Model.BillingAccount = "0128" + GetData.GenerateRandomNumeric(7).ToString() + "-" + Model.BillingAccount;
                            else if (Model.BillingAccount.Contains("-") && !Model.BillingAccount.StartsWith("01"))
                                Model.BillingAccount = Model.BillingAccount.Split('-')[1] + "-" + Model.BillingAccount.Split('-')[0];
                        }
                        else if (ServiceID == 1565)
                            serviceType = "ECP";
                        else if (ServiceID == 778)
                            serviceType = "PRM";
                        else if (ServiceID == 1000)
                            serviceType = "ECP";
                        else if (ServiceID == 911)
                            serviceType = "NGS";
                        else if (ServiceID == 992)
                            serviceType = "ECP";
                        else
                            serviceType = "Pen";
                        if (D.ID == 1565)
                        {
                            Model.BillingAccount = Model.NationalId;
                        }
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
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);

                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                        }
                        else
                        {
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
        private SIPayRes InsurancePaymentMomkn(UserData LoginedUser, int ServiceID, PaymentRequest Model)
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                        inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                        customerName = inquiryResponse.Description;//.Data.Where(x => x.key == "CustomerName").FirstOrDefault().value;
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
                        var feesModel = InquireFees(feesRequest, ServiceID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                        Fees = feesModel.Fees;
                        TotalAmount = Model.Amount + Fees;

                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                            if (ServiceID == 786)
                            {
                                if (Model.Amount != inquiryResponse.Invoices.FirstOrDefault().Amount)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), inquiryResponse.Invoices.FirstOrDefault().Amount, inquiryResponse.Invoices.FirstOrDefault().Amount, D.Interval);
                                }
                            }
                            paymentResponse = InsurancePayment(Model, ServiceID.ToString());//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                            //Logging Provider Response
                            L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            int retryCount = 5; // Set the number of retries based on your requirement
                            bool success = false;
                            if (paymentResponse.Code == "200")
                            {
                                while (retryCount > 0 && !success)
                                {
                                    try
                                    {
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendInsuranceMagic",
                                                                            (ServiceID.ToString()), Model.BillingAccount, string.Empty,
                                                                             "", "", paymentResponse.Total_Amount, paymentResponse.AddedMoney, 1,
                                                                             LoginedUser.UserId, "200", paymentResponse.Message, paymentResponse.TransactionId, string.Empty, "", 1, customerName));
                                        if (DepositeId > 0)
                                            success = true;

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                    }
                                    catch (SqlException sqlex)
                                    {
                                        //deadlock
                                        if (sqlex.Number == 1205)
                                        {
                                            retryCount--;
                                            Thread.Sleep(2000); //  short duration before retrying
                                        }
                                        else
                                        {
                                            victorysms.getMessage("el7a2 mosiba", "A", "01285875862");
                                            //   victorysms.getMessage("el7a2 mosiba", "A", "01229411164");
                                            victorysms.getMessage("el7a2 mosiba", "A", "01221578887");
                                            StringBuilder sb = new StringBuilder();
                                            var filePath = @"C:\DB\exception.txt";
                                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + sqlex.Number + "==" + sqlex.Message);
                                            File.AppendAllText(filePath, sb.ToString());
                                            sb.Clear();
                                        }
                                    }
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
                        //}
                    }
                    catch (SqlException sqlex)
                    {
                        Thread.Sleep(3000);
                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendInsuranceMagic",
                                                            (ServiceID.ToString()), Model.BillingAccount, string.Empty,
                                                             "", "", paymentResponse.Total_Amount, paymentResponse.AddedMoney, 1,
                                                             LoginedUser.UserId, "200", paymentResponse.Message, paymentResponse.TransactionId, string.Empty, "", 1, customerName));

                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                        foreach (SqlError error in sqlex.Errors)
                        {
                            StringBuilder sb = new StringBuilder();
                            var filePath = @"C:\DB\exception.txt";
                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + error.Number + "==" + error.Message);
                            File.AppendAllText(filePath, sb.ToString());
                            sb.Clear();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains(""))
                        {
                            if (ex.Message.Contains("Cannot insert duplicate key"))
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                        }
                        victorysms.getMessage("el7a2 mosiba MomkenCo", "A", "01285875862");
                        //   victorysms.getMessage("el7a2 mosiba", "A", "01229411164");
                        victorysms.getMessage("el7a2 mosiba MomkenCo", "A", "01221578887");
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                        StringBuilder sb = new StringBuilder();
                        var filePath = @"C:\DB\exception.txt";
                        sb.Append(Environment.NewLine + "== Exception ex " + NewRequestId + "==" + ex.Message);
                        File.AppendAllText(filePath, sb.ToString());
                        sb.Clear();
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
            SPR.AddedTime = !string.IsNullOrEmpty(SPR.AddedTime) ? Convert.ToDateTime(SPR.AddedTime).ToString("dd/MM/yyyy hh:mm tt") : SPR.AddedTime;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }
            return SPR;
        }
        private InquiryResponse InsuranceInquiryMomkn(UserData LoginedUser, int ServiceID, InquiryRequest Model)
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

                        IR = InsuranceInquiry(ServiceID, Model);//new JavaScriptSerializer().Deserialize<InquiryResponse>("{\n    \"Code\": 200,\n    \"Message\": \"عمليه ناجحه\",\n    \"TotalAmount\": 13.0,\n    \"Brn\": 94894,\n    \"Data\": [\n      {\n        \"Key\": \"CustomerName\",\n        \"Value\": \"تم الاستعــــ :حالة الطلب / 11: منطقه تامينات السائق / 10: تب تامينات السائق\",\n        \"Name\": \"الاسم\"\n      },\n      {\n        \"Key\": \"FromDate\",\n        \"Value\": \"20220218\",\n        \"Name\": \"فترة السداد من\"\n\n      },\n      {\n        \"Key\": \"ToDate\",\n        \"Value\": \"20230218\",\n        \"Name\": \"فترة السدادالي\"\n      }\n    ],\n    \"Invoices\": [\n      {\n        \"Data\": [\n          {\n            \"Key\": \"OriginalAmount\",\n            \"Value\": \"13.0\",\n            \"القيمة الاصلية\": \"Name\"\n          }\n        ],\n        \"Amount\": 13.0,\n        \"openAmount\": 13.0,\n        \"Sequence\": 1\n      }\n    ]\n  }");// 
                        if (ServiceID == 786)
                        {
                            IR.Description = string.Join("|", IR.Data
                                    .Select(x => new { newstring = x.key + " " + x.value }).Select(x => x.newstring))
                                    .Replace("|", "\n")
                                    .Replace("CustomerName", "مالك السيارة")
                                    .Replace("FirmAreaCode", "كود المنطقة")
                                    .Replace("FirmOfficeCode", "رقم المكتب")
                                    .Replace("FunctionNum", "رقم الوظيفة")
                                    .Replace("CarChassis", "رقم الشاسيه")
                                    .Replace("BillingAccount", "رقم السيارة")
                                    .Replace("FromDate", "فترة السداد من")
                                    .Replace("ToDate", "فترة السداد إلى");
                        }
                        else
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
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

                            //L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                            //L.Exeucte();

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
                                    Thread.Sleep(3000);
                                    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                    DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                    Thread.Sleep(5000);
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
                        //}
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

                        IR = WE_Inquiry_Result(ServiceID, Model);

                        //Add ProviderServiceRequest
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));

                        //Logging Provider Response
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
            string inputParameter = string.Empty;
            string inputParameter2 = string.Empty;
            inputParameter = Model.BillingAccount;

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
            if (ServiceID == 968 || ServiceID == 970)
            {
                inputParameter = Model.BillingAccount;
                inputParameter2 = Model.NationalId;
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
                        IR.NationalId = Model.NationalId;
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
            string inputParameter = string.Empty;
            string inputParameter2 = string.Empty;
            inputParameter = Model.BillingAccount;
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
            else if (ServiceID == 508)
                inputParameter2 = string.Empty;
            else
                inputParameter2 = "0128" + GetData.GenerateRandomNumeric(7);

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
                        if (D.ID == 969)
                        {
                            D.NameAr = "210818";
                        }
                        IR = MasarySwitchInquiry(ProviderServiceRequestID, inputParameter, inputParameter2, D.NameAr);

                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                        //Logging Provider Response
                        IR.BillingAccount = Model.BillingAccount;
                        IR.NationalId = Model.NationalId;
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);

                        var feesModel = GetServicesFees(ServiceID, Model.Amount.ToString());
                        Fees = decimal.Parse(feesModel.Fees);
                        TotalAmount = Model.Amount + Fees;

                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            //Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccount(Model.Brn, int.Parse(LoginedUser.UserId), ServiceID);
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                            //Logging Client Request
                            //L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                            //L.Exeucte();

                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                            paymentResponse = send_invoice(Model, ServiceID.ToString());

                            //Insert CallBack
                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                            //Logging Provider Response
                            L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            if (paymentResponse.Code == "200")
                            {
                                //o = JObject.Parse(PR.Message);
                                if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                {
                                    Thread.Sleep(3000);
                                    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                    //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                    Thread.Sleep(5000);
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
                        // }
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
            SPR.ProviderFooter = "powered by Momken";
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                        var inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                        if (string.IsNullOrEmpty(Model.BillingAccount))
                            Model.BillingAccount = inquiryResponse.BillingAccount;

                        var feesModel = GetServicesFees(ServiceID, Model.Amount.ToString());
                        Fees = inquiryResponse.fees;
                        var amount = inquiryResponse.Invoices[0].Amount;
                        TotalAmount = amount + Fees;

                        if (ServiceID == 777 || ServiceID == 968 || ServiceID == 910 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904 || ServiceID == 905 || ServiceID == 906 || ServiceID == 907)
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

                            int valid_time = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                                            "valid_time_gap2", Model.BillingAccount));

                            if (valid_time == 0)
                            {
                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                string inputParameter2 = string.Empty;
                                if (inquiryResponse.BillingAccount.Contains("-"))
                                    inputParameter2 = inquiryResponse.BillingAccount.Split('-')[0].ToString();
                                else if (ServiceID == 968 || ServiceID == 970)
                                {
                                    inputParameter2 = inquiryResponse.NationalId;
                                }
                                paymentResponse = BeePayment(NewRequestId.ToString(), inquiryResponse.StringBrn, Model.BillingAccount, amount.ToString(), inquiryResponse.fees.ToString(), int.Parse(D.NameAr), inputParameter2);
                                //Insert CallBack
                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    SPR.Description = inquiryResponse.Description;
                                    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                    DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                    DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                    DB_Request.UpdateRequestStatus(2, NewRequestId);
                                    invoiceDetails = ServiceID == 910 ? paymentResponse.Description : inquiryResponse.Description;
                                    var procFees = inquiryResponse.fees;

                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ABA_SendMagic]", Model.BillingAccount, amount, procFees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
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
                        // }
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                        var inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                        if (string.IsNullOrEmpty(Model.BillingAccount))
                            Model.BillingAccount = inquiryResponse.BillingAccount;
                        if (D.ID == 969)
                        {
                            D.NameAr = "210818";
                        }
                        Fees = MasaryGetServiceCharge(int.Parse(D.NameAr), double.Parse(Model.Amount.ToString()));
                        inquiryResponse.fees = inquiryResponse.fees == 0 ? Fees : inquiryResponse.fees;
                        var amount = Model.Amount;
                        TotalAmount = amount + Fees;
                        inquiryResponse.fees = Fees;

                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                            string inputParameter2 = string.Empty;
                            if (inquiryResponse.BillingAccount.Contains("-"))
                                inputParameter2 = inquiryResponse.BillingAccount.Split('-')[0].ToString();
                            else if (ServiceID != 969)
                                inputParameter2 = "0128" + GetData.GenerateRandomNumeric(7);
                            if (D.ID == 969)
                            {
                                D.NameAr = "210818";
                            }
                            paymentResponse = MasarySwitchPayment(NewRequestId.ToString(), inquiryResponse.StringBrn, Model.BillingAccount, amount.ToString(), inquiryResponse.fees.ToString(), int.Parse(D.NameAr), inputParameter2);
                            //Insert CallBack
                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                            L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            int retryCount = 5; // Set the number of retries based on your requirement
                            bool success = false;
                            if (paymentResponse.Code == "200")
                            {
                                while (retryCount > 0 && !success)
                                {
                                    try
                                    {
                                        SPR.Description = inquiryResponse.Description;
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);
                                        invoiceDetails = ServiceID == 910 ? paymentResponse.Description : inquiryResponse.Description;
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ABA_SendMagic]", Model.BillingAccount, amount, inquiryResponse.fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId));
                                        if (DepositeId > 0)
                                            success = true;

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                    }
                                    catch (SqlException sqlex)
                                    {
                                        //deadlock
                                        if (sqlex.Number == 1205)
                                        {
                                            retryCount--;
                                            Thread.Sleep(2000); //  short duration before retrying
                                        }
                                        else
                                        {
                                            StringBuilder sb = new StringBuilder();
                                            var filePath = @"C:\DB\exception.txt";
                                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + sqlex.Number + "==" + sqlex.Message);
                                            File.AppendAllText(filePath, sb.ToString());
                                            sb.Clear();
                                        }
                                    }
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
                        //}
                    }
                    catch (SqlException sqlex)
                    {
                        Thread.Sleep(3000);
                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ABA_SendMagic]", Model.BillingAccount, Model.Amount, 5, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId));

                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);


                        }

                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                        foreach (SqlError error in sqlex.Errors)
                        {
                            StringBuilder sb = new StringBuilder();
                            var filePath = @"C:\DB\exception.txt";
                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + error.Number + "==" + error.Message);
                            File.AppendAllText(filePath, sb.ToString());
                            sb.Clear();
                        }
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
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);

                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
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
                        var amount = ServiceID == 997 ? Model.Amount : inquiryResponse.Invoices[0].Amount;
                        TotalAmount = amount + Fees;

                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            if (ServiceID == 912)
                            {
                                if (Model.Amount != inquiryResponse.Invoices.FirstOrDefault().Amount)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), inquiryResponse.Invoices.FirstOrDefault().Amount, inquiryResponse.Invoices.FirstOrDefault().Amount, D.Interval);
                                }
                            }
                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                            if (string.IsNullOrEmpty(Model.BillingAccount))
                            {
                                Model.BillingAccount = inquiryResponse.BillingAccount;
                            }
                            var data = new data() { key = "Sequence", value = inquiryResponse.Invoices[0].Sequence.ToString() };
                            Model.Data.Add(data);

                            if (ServiceID == 912) // borsaeed momken
                                D.NameAr = D.OldDenominationID;
                            else if (ServiceID == 985) //
                                D.NameAr = "1974";
                            paymentResponse = send_invoice(Model, D.NameAr);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 
                            customerName = customerName + " رقم مرجعي :" + paymentResponse.ProviderTransactionID;

                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                            L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            if (paymentResponse.Code == "200")
                            {
                                //o = JObject.Parse(PR.Message);
                                if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                {
                                    Thread.Sleep(3000);
                                    SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                    //DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                    DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                    Thread.Sleep(5000);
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
                                                    else if (D.ID == 912) // borsaeed
                                                        serviceId = 244;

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
                        //}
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
                if (D.ID != 0)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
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

                        var feesModel = EfinanaceFees_IN(feesRequest, ServiceID, UserId, D.ID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                        Fees = feesModel.Fees;
                        TotalAmount = Model.Amount + Fees;


                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                            string requestId = NewRequestId + DateTime.Now.ToString("MMddyyyy");

                            paymentResponse = InsurancePayment_IN(int.Parse(D.OldDenominationID), Model, requestId, Fees.ToString(), NewRequestId);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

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
                                    Thread.Sleep(5000);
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

                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId, ServiceID).ToString());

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
                        //  }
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
        private SIPayRes KhalesPayment(UserData LoginedUser, int ServiceID, PaymentRequest Model)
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                        inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                        customerName = inquiryResponse.Data.Where(x => x.key == "CustomerName").FirstOrDefault().value;
                        if (ServiceID == 990)
                            customerName = "كود السداد :" + Model.BillingAccount + "\n" + customerName;

                        //DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                        var feesRequest = new FeesRequest()
                        {
                            Amount = Model.Amount,
                            Brn = Model.Brn,
                            ServiceListVersion = "1",
                            Version = "1"
                        };
                        FeesResponse feesModel = null;
                        if (ServiceID == 990)
                        {
                            //var feesModel = GetFees(feesRequest, ServiceID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            feesModel = KhalesFees_IN(feesRequest, ServiceID, UserId);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;
                        }

                        else if (ServiceID == 504)
                        {
                            var customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.Railway, Model.Amount);
                            feesModel = new FeesResponse()
                            {
                                Amount = Model.Amount,
                                Brn = Model.Brn,
                                Code = 200,
                                Fees = customFees,
                                Message = "عملية ناجحة",
                                TotalAmount = Model.Amount
                            };
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;
                        }
                        else
                        {
                            //var feesModel = GetFees(feesRequest, ServiceID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            feesModel = EfinanaceFees_IN(feesRequest, ServiceID, UserId, D.ID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;
                        }
                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                            string requestId = NewRequestId + "-" + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");

                            paymentResponse = KhalesPayment_IN(int.Parse(D.OldDenominationID), Model, requestId, Fees.ToString(), NewRequestId, inquiryResponse.DateFrom, inquiryResponse.DateTo);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

                            DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);

                            //Logging Provider Response
                            L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            if (paymentResponse.Code == "200")
                            {
                                SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                DB_Request.UpdateRequestStatus(2, NewRequestId);

                                if (ServiceID == 651)
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, string.Empty, paymentResponse.TransactionId).ToString());
                                else
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendInsuranceMagic",
                                                                    (ServiceID.ToString()), Model.BillingAccount, string.Empty,
                                                                     "", "", paymentResponse.Total_Amount, paymentResponse.AddedMoney, 1,
                                                                     LoginedUser.UserId, "200", paymentResponse.Message, paymentResponse.TransactionId, string.Empty, "", NewRequestId, customerName));

                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                commission.Exeucte();
                                DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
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
                        //}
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                        inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                        customerName = inquiryResponse.Data.Where(x => x.key == "CustomerName").FirstOrDefault().value;
                        if (ServiceID == 990)
                            customerName = "كود السداد :" + Model.BillingAccount + "\n" + customerName;
                        else if (ServiceID == 786)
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
                        else if (ServiceID == 909)
                        {
                            customerName = !string.IsNullOrEmpty(customerName) ? customerName.Replace("|", "\n") : string.Empty;
                        }
                        else if (ServiceID == 1561 || ServiceID == 1562 || ServiceID == 1563 || ServiceID == 1564)
                        {
                            customerName = string.Concat(customerName, Environment.NewLine, "الرقم التأميني: ", Model.BillingAccount);
                        }
                        else if (ServiceID == 796 || ServiceID == 791 || ServiceID == 794 || ServiceID == 798)
                        {
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                            customerName = string.Concat(customerName, Environment.NewLine, "رقم القومي: ", Model.BillingAccount); ;

                        }
                        //DB_Fee.GetFees(D.ID, Model.Amount, int.Parse(LoginedUser.AccountID), out Fees);
                        var feesRequest = new FeesRequest()
                        {
                            Amount = Model.Amount,
                            Brn = Model.Brn,
                            ServiceListVersion = "1",
                            Version = "1"
                        };
                        //var feesModel = GetFees(feesRequest, ServiceID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                        var feesModel = EfinanaceFees_IN(feesRequest, ServiceID, UserId, D.ID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                        Fees = feesModel.Fees;
                        TotalAmount = Model.Amount + Fees;


                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                            // string requestId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount;

                            string requestId = string.Empty;
                            if (ServiceID == 990) // m2awlat bank
                                requestId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");
                           else if (ServiceID == 651) // m2awlat bank
                                requestId = NewRequestId + GetData.GenerateRandomNumeric(1) + "-" + DateTime.Now.ToString("MMddyyyy");
                            else requestId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + Model.BillingAccount;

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

                            //Logging Provider Response
                            L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();

                            int retryCount = 5; // Set the number of retries based on your requirement
                            bool success = false;

                            if (paymentResponse.Code == "200")
                            {
                                while (retryCount > 0 && !success)
                                {
                                    try
                                    {
                                        SPR.ProviderTransactionID = ServiceID + "-" + NewRequestId.ToString();
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);

                                        if (ServiceID == 651)
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, string.Empty, paymentResponse.TransactionId).ToString());
                                        else
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendInsuranceMagic",
                                                                            (ServiceID.ToString()), Model.BillingAccount, string.Empty,
                                                                             "", "", paymentResponse.Total_Amount, paymentResponse.AddedMoney, 1,
                                                                             LoginedUser.UserId, "200", paymentResponse.Message, paymentResponse.TransactionId, string.Empty, "", NewRequestId, customerName));
                                        if (DepositeId > 0)
                                            success = true;

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);

                                    }
                                    catch (SqlException sqlex)
                                    {
                                        //deadlock
                                        if (sqlex.Number == 1205)
                                        {
                                            retryCount--;
                                            Thread.Sleep(2000); //  short duration before retrying
                                        }
                                        else
                                        {
                                            StringBuilder sb = new StringBuilder();
                                            var filePath = @"C:\DB\exception.txt";
                                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + sqlex.Number + "==" + sqlex.Message);
                                            File.AppendAllText(filePath, sb.ToString());
                                            sb.Clear();
                                        }
                                    }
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
                        //  }
                    }
                    catch (SqlException sqlex)
                    {
                        Thread.Sleep(4000);
                        if (ServiceID == 651)
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "ServiceOnLine_sendMagic", LoginedUser.AccountID, Model.Amount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, string.Empty, paymentResponse.TransactionId).ToString());
                        else
                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinanceService_sendInsuranceMagic",
                                                            (ServiceID.ToString()), Model.BillingAccount, string.Empty,
                                                             "", "", paymentResponse.Total_Amount, paymentResponse.AddedMoney, 1,
                                                             LoginedUser.UserId, "200", paymentResponse.Message, paymentResponse.TransactionId, string.Empty, "", NewRequestId, customerName));

                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                        foreach (SqlError error in sqlex.Errors)
                        {
                            StringBuilder sb = new StringBuilder();
                            var filePath = @"C:\DB\exception.txt";
                            sb.Append(Environment.NewLine + "==SqlException sqlex " + NewRequestId + "==" + error.Number + "==" + error.Message);
                            File.AppendAllText(filePath, sb.ToString());
                            sb.Clear();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains(""))
                        {
                            if (ex.Message.Contains("Cannot insert duplicate key"))
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Model.Language);
                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                        StringBuilder sb = new StringBuilder();
                        var filePath = @"C:\DB\exception.txt";
                        sb.Append(Environment.NewLine + "== Exception ex " + NewRequestId + "==" + ex.Message);
                        File.AppendAllText(filePath, sb.ToString());
                        sb.Clear();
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
            SPR.ProviderFooter = "Powerd By E-Finance";
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Description = customerName;
            SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
            SPR.BillingAccount = paymentResponse.BillingAccount;
            SPR.AddedTime = !string.IsNullOrEmpty(SPR.AddedTime) ? Convert.ToDateTime(SPR.AddedTime).ToString("dd/MM/yyyy hh:mm tt") : SPR.AddedTime;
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
                string BaseAddress = "";
                if (serviceId == "1858")
                {
                    BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Momken/ServicesPayment?serviceId={0}", serviceId);
                }
                else
                {
                    BaseAddress = string.Format(@"http://45.240.88.121:8900/api/Momken/WEBillPayment?serviceId={0}", serviceId);
                }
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
                    //L = new Logging("serviceId: Request Payment >>" + " " + serviceId + " " + json_new, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    //L.Exeucte();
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
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/WEBillInquiry?serviceID={0}", ServiceID);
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
                    //L = new Logging("serviceId: Inquiry Response >> " + " " + ServiceID.ToString() + " " + response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    //L.Exeucte();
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
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/WEBillInquiry?serviceID={0}", ServiceID);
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
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/GetServicesFees?servId={0}&amount={1}", servId, amount);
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
                    feesModel = new JavaScriptSerializer().Deserialize<FeesModel>(response);
                }
            }
            catch (System.Exception ex)
            {
                //GetServicesFees(servId, amount);
            }
            return feesModel;
        }
        private FeesResponse InquireFeesById(FeesRequest Model, int ServiceID)
        {
            FeesResponse feesModel = new FeesResponse();
            try
            {
                /* if (ServiceID == 912 || ServiceID == 997) // sanda and tanmeyet portsaeed
                 {
                     Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                     ServiceID = int.Parse(D.NameAr);
                 }*/
                if (ServiceID == 997) // sanda 
                {
                    Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                    ServiceID = int.Parse(D.NameAr);
                }
                if (ServiceID == 912) // borsaeed 
                {
                    Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                    ServiceID = int.Parse(D.OldDenominationID);
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenEfinance/Fees?serviceId={0}", ServiceID);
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
                //feesModel = InquireFeesById(Model, ServiceID);
            }
            return feesModel;
        }
        private FeesResponse GetFees(FeesRequest Model, int ServiceID)
        {
            FeesResponse feesModel = new FeesResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/Fees?serviceId={0}", ServiceID.ToString());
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
        private FeesResponse EfinanaceFees_IN(FeesRequest Model, int serviceId, int userId, int denominationID)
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
                //string requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + billingAcct.Split('-')[0];
                string requestId = string.Empty;
                if (denominationID == 990)
                    requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + GetData.GenerateRandomNumeric(6);
                else
                    requestId = ProviderServiceRequestID + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + billingAcct.Split('-')[0];

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = "http://localhost:8200/api/Efinance/Fees";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        RequestID = requestId,
                        EPayBillRecID = epayBillRec,
                        Amt = originalAmount,
                        Sequence = sequence
                    };
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    Models.EfinanceFees.EFBPS fees = JsonConvert.DeserializeObject<Models.EfinanceFees.EFBPS>(response);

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

        private InquiryResponse KhalesInquiry_IN(int ServiceID, InquiryRequest Model, string requestId, string serviceType)
        {
            InquiryResponse inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8200/api/Efinance/PostEnquireBills");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                string request = @"<EFBPS><SignonRq><ClientDt>2023-08-13T10:52:07.024</ClientDt><LanguagePref>ar-eg</LanguagePref><SignonProfile><Sender>0057</Sender><Receiver>" +
                                "EPAY</Receiver><MsgCode>RBINQRQ</MsgCode></SignonProfile></SignonRq><BankSvcRq>" +
                                "<RqUID>" + requestId + "</RqUID><BillInqRq><BankId>1057</BankId><AccessChannel>POS</AccessChannel><AccountId>" +
                                "<BillingAcct>" + Model.BillingAccount + "</BillingAcct><BillerId>" + ServiceID + "</BillerId></AccountId>" +
                                "<ServiceType>" + serviceType + "</ServiceType></BillInqRq></BankSvcRq></EFBPS>";

                var json = new
                {
                    BillingAcct = Model.BillingAccount,
                    ServiceType = serviceType,
                    BillerID = ServiceID.ToString(),
                    RequestID = requestId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(response);

                    L = new Logging(JsonConvert.SerializeObject(insurance), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
                    {
                        var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        var CurAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt;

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
        private FeesResponse KhalesFees_IN(FeesRequest Model, int serviceId, int userId)
        {
            var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
            Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(inquiryResponseString);


            var epayBillRec = insurance.BankSvcRs.BillInqRs.BillRec.EPayBillRecID;
            FeesResponse feesResponse = null;
            try
            {
                //Add ProviderServiceRequest
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8200/api/Efinance/Fees");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                string requestId = DateTime.Now.ToString("MMddyyyymmss") + "-" + Model.Brn;

                string request = @"<EFBPS><SignonRq><ClientDt>2023-08-13T10:52:07.024</ClientDt><LanguagePref>ar-eg"
                                 + "</LanguagePref><SignonProfile><Sender>0057</Sender><Receiver>EPAY</Receiver><MsgCode>RFINQRQ</MsgCode></SignonProfile>"
                                 + "</SignonRq><BankSvcRq><RqUID>" + requestId + "</RqUID><FeeInqRq><EPayBillRecID>" + epayBillRec + "</EPayBillRecID>"
                                 + "<PayAmt><Sequence>1</Sequence><Amt>" + Model.Amount + "</Amt><CurCode>818</CurCode></PayAmt></FeeInqRq></BankSvcRq></EFBPS>";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        EPayBillRecID = epayBillRec,
                        RequestID = requestId,
                        Sequence = 1,
                        Amt = Model.Amount
                    };
                    streamWriter.Write(new JavaScriptSerializer().Serialize(json));
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

                    Models.EfinanceFees.EFBPS fees = new JavaScriptSerializer().Deserialize<Models.EfinanceFees.EFBPS>(response);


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
                            TotalAmount = decimal.Parse(Model.Amount.ToString()) + decimal.Parse(feesAmt.ToString()),
                            Amount = decimal.Parse(Model.Amount.ToString()),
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
        private SIPayRes KhalesPayment_IN(int ServiceID, PaymentRequest Model, string requestId, string fees, int request, string dateFrom, string dateTo)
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
                string BaseAddress = string.Format("http://localhost:8200/api/Efinance/PostPaidPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                string additionInfo = string.Empty;
                if (!string.IsNullOrEmpty(dateFrom) && !string.IsNullOrEmpty(dateTo))
                {
                    additionInfo = @"<AdditionInfo>"
                                    + "<Values>"
                                      + "<Key>DateFrom</Key>"
                                      + "<Value>" + Convert.ToDateTime(dateFrom).ToString("MM-yyyy") + "</Value>"
                                    + "</Values>"
                                    + "<Values>"
                                      + "<Key>DateTo</Key>"
                                      + "<Value>" + Convert.ToDateTime(dateTo).ToString("MM-yyyy") + "</Value>"
                                    + "</Values>"
                                  + "</AdditionInfo>";
                }
                string body = @"<EFBPS><SignonRq><ClientDt>2023-08-13T15:17:02.862</ClientDt><LanguagePref>ar-eg</LanguagePref><SignonProfile><Sender>0057</Sender>
                                <Receiver>EPAY</Receiver><MsgCode>RPADVRQ</MsgCode></SignonProfile></SignonRq><BankSvcRq><RqUID>" + requestId +
                                "</RqUID><PmtAdviceRq><EPayBillRecID>" + epayBillRec + "</EPayBillRecID><PmtRec><PmtTransId><PmtId>" + request +
                                "</PmtId><PmtIdType>BNKPTN</PmtIdType></PmtTransId><PmtInfo><PayAmt><Sequence>1</Sequence><Amt>" + originalAmount + "</Amt>" +
                                "<CurCode>818</CurCode></PayAmt><FeesAmt><Amt>" + fees + "</Amt><CurCode>818</CurCode></FeesAmt><PrcDt>2023-08-13T15:17:02.862" +
                                "</PrcDt><BillNumber>" + billNumber + "</BillNumber><AccountId><BillingAcct>" + billingAcct + "</BillingAcct><BillerId>"
                                + ServiceID + "</BillerId></AccountId><BankId>1057</BankId><AccessChannel>POS</AccessChannel>" +
                                "<PmtMethod>ACTDEB</PmtMethod><PmtRefInfo>" + pmtRefInfo + "</PmtRefInfo>" + additionInfo + "</PmtInfo></PmtRec></PmtAdviceRq></BankSvcRq></EFBPS>";

                var json = new
                {
                    RequestID = requestId,
                    EPayBillRecID = epayBillRec,
                    PmtID = request.ToString(),
                    PmtRefInfo = pmtRefInfo,
                    BillingAcct = billingAcct,
                    BillNumber = billNumber,
                    FeesAmt = fees,
                    BillerID = ServiceID.ToString(),
                    dateFrom = !string.IsNullOrEmpty(dateFrom) ? Convert.ToDateTime(dateFrom).ToString("MM-yyyy") : string.Empty,
                    dateTo = !string.IsNullOrEmpty(dateTo) ? Convert.ToDateTime(dateTo).ToString("MM-yyyy") : string.Empty,
                    PayAmt = originalAmount,
                    Sequence = 1
                };
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"<EFBPS> <SignonRq> <ClientDt>2022-11-16T15:49:24</ClientDt> <LanguagePref>ar-eg</LanguagePref> <SignonProfile> <Sender>EPAY</Sender> <Receiver>55554</Receiver> <MsgCode>RPADVRS</MsgCode> </SignonProfile> </SignonRq> <BankSvcRs> <Status> <StatusCode>0</StatusCode> <ShortDesc>Payment Advice Accepted</ShortDesc> </Status> <RqUID>2gbzu0-20024415-3292123311405059</RqUID> <PmtAdviceRs> <PmtRecAdviceStatus> <PmtTransId> <PmtId>202299002528871093</PmtId> <PmtIdType>EPTN</PmtIdType> </PmtTransId> <SettlDt>2022-11-17T00:00:00</SettlDt> </PmtRecAdviceStatus> </PmtAdviceRs> </BankSvcRs> </EFBPS>";// 

                    efRes = JsonConvert.DeserializeObject<Models.EfinancePay.EFBPS>(response);

                    L = new Logging(JsonConvert.SerializeObject(efRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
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
                }
            }

            catch (System.Exception ex)
            {
            }
            return payResponse;
        }

        private InquiryResponse InsuranceInquiry_IN(int ServiceID, InquiryRequest Model, string requestId, string serviceType)
        {
            InquiryResponse inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = "http://localhost:8200/api/Efinance/PostEnquireBills";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        BillingAcct = Model.BillingAccount,
                        ServiceType = serviceType,
                        BillerID = ServiceID.ToString(),
                        RequestID = requestId
                    };
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    Models.Efinance.EFBPS insurance = JsonConvert.DeserializeObject<Models.Efinance.EFBPS>(response);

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
                            Description = "خطا عام" + Environment.NewLine + insurance.BankSvcRs.Status.ShortDesc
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
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Efinance/PostPaidPaymentCairoChamber?RequestID=" + requestId + "&EPayBillRecID=" + epayBillRec + "&PmtID=" + requestId + "&BillNumber=" + billNumber + "&PmtRefInfo=" + pmtRefInfo + "&PayAmt=" + originalAmount + "&FeesAmt=" + fees + "&BillingAcct=" + billingAcct + "&BillerID=" + "12223" + "&Sequence=" + sequence + "&Mobile=" + mobile);

                //StringBuilder sb = new StringBuilder();
                //var filePath = @"C:\DB\sohola-cairochamb.txt";
                //sb.Append(Environment.NewLine + " Request Payment>>> " + BaseAddress);
                //File.AppendAllText(filePath, sb.ToString());
                //sb.Clear();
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

                    //sb = new StringBuilder();
                    //sb.Append(Environment.NewLine + " Response Payment>>> " + response);
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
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
                string BaseAddress = string.Format("http://localhost:8200/api/Efinance/PostPaidPayment");

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;



                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        RequestID = request,
                        EPayBillRecID = epayBillRec,
                        PmtID = requestId.ToString(),
                        Sequence = sequence,
                        PmtRefInfo = pmtRefInfo,
                        BillingAcct = billingAcct,
                        BillNumber = billNumber,
                        FeesAmt = fees,
                        BillerID = ServiceID.ToString(),
                        PayAmt = originalAmount
                    };
                    streamWriter.Write(new JavaScriptSerializer().Serialize(json));
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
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
            string customerName = string.Empty;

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
                string BaseAddress = "http://45.240.88.121:8900/api/Efinance/PostPaidPayment";
                if (ServiceID == 15151)
                    BaseAddress = "http://45.240.88.121:8100/api/Efinance/PostPaidPayment";

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    var json = new
                    {
                        RequestID = requestId,
                        EPayBillRecID = epayBillRec,
                        PmtID = request.ToString(),
                        BillNumber = billNumber,
                        PmtRefInfo = pmtRefInfo,
                        PayAmt = Model.Amount,
                        FeesAmt = fees,
                        BillingAcct = billingAcct,
                        BillerID = ServiceID.ToString(),
                        Sequence = sequence
                    };
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }
                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();//"<EFBPS> <SignonRq> <ClientDt>2022-11-16T15:49:24</ClientDt> <LanguagePref>ar-eg</LanguagePref> <SignonProfile> <Sender>EPAY</Sender> <Receiver>55554</Receiver> <MsgCode>RPADVRS</MsgCode> </SignonProfile> </SignonRq> <BankSvcRs> <Status> <StatusCode>0</StatusCode> <ShortDesc>Payment Advice Accepted</ShortDesc> </Status> <RqUID>2gbzu0-20024415-3292123311405059</RqUID> <PmtAdviceRs> <PmtRecAdviceStatus> <PmtTransId> <PmtId>202299002528871093</PmtId> <PmtIdType>EPTN</PmtIdType> </PmtTransId> <SettlDt>2022-11-17T00:00:00</SettlDt> </PmtRecAdviceStatus> </PmtAdviceRs> </BankSvcRs> </EFBPS>";// 
                    efRes = JsonConvert.DeserializeObject<Models.EfinancePay.EFBPS>(response);

                    L = new Logging(JsonConvert.SerializeObject(efRes), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                    L.Exeucte();

                    if (insurance != null && insurance.BankSvcRs.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
                    {
                        customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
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
                    else if (response.Contains("not supported result"))
                    {
                        customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                        payResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = billingAcct,
                            Code = "200",
                            Description = customerName,
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = request.ToString(),
                            ProviderTransactionID = request.ToString(),
                            TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                            Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                            TransactionId = request.ToString(),
                        };
                    }
                }
            }

            catch (System.Exception ex)
            {

                if (ServiceID == 77080 || ServiceID == 50091 || ServiceID == 55580) // erada , sehola
                {
                    payResponse = new SIPayRes()
                    {
                        AddedMoney = "0",
                        AddedTime = DateTime.Now.ToString(),
                        BillingAccount = Model.BillingAccount,
                        Code = "200",
                        Description = customerName,
                        Message = "عمليه ناجحه",
                        ProviderPaymentID = request.ToString(),
                        ProviderTransactionID = request.ToString(),
                        TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                        Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                        TransactionId = request.ToString()
                    };
                    return payResponse;
                }
            }
            return payResponse;
        }
        private InquiryResponse BeeInquiry(int request_id, string Tele_number, string parameterInput2, string serviceId)
        {
            string responseString = "", baseAddress = "";
            InquiryResponse inquiryResponse = null;
            try
            {
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/TransactionRequest";// PSC[0];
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
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\Bein-bee.txt";
                    sb.Append(Environment.NewLine + " Request Inquire >> " + new JavaScriptSerializer().Serialize(topupRequest));
                    sb.Append(Environment.NewLine + " Response Inquire >> " + responseString);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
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
                baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/TransactionPaymentRequest"; //PSC[0];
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
                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\Bein-bee.txt";
                    //sb.Append(Environment.NewLine + " Request Payment >> " + new JavaScriptSerializer().Serialize(directTopupPayment));
                    //sb.Append(Environment.NewLine + " Response Payment >> " + responseSerivce);
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionRequest";// PSC[0];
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
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\masary.txt";
                    sb.Append(Environment.NewLine + " Request Inquire >> " + new JavaScriptSerializer().Serialize(topupRequest));
                    sb.Append(Environment.NewLine + " Response Inquire >> " + responseString);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/TransactionPaymentRequest"; //PSC[0];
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
                directTopupPayment.ServiceVersion = 534;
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
                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\masary.txt";
                    //sb.Append(Environment.NewLine + " Request Payment >> " + new JavaScriptSerializer().Serialize(directTopupPayment));
                    //sb.Append(Environment.NewLine + " Response Payment >> " + responseSerivce);
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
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
                    Code = "200",
                    Description = "عملية معلقة",
                    Message = "عملية معلقة",
                    TotalWithAddedMoney = amount + serviceCharge,
                    Total_Amount = amount + serviceCharge,
                    TransactionId = request_id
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
                baseAddress = @"http://45.240.88.121:8900/api/Masary/GetServiceCharge";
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
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\masary.txt";
                    sb.Append(Environment.NewLine + " Request Fees >> " + new JavaScriptSerializer().Serialize(topupRequest));
                    sb.Append(Environment.NewLine + " Response Fees >> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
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
                        else if (ServiceID == 1000) // sohola service id db and android
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, D.OldDenominationID, "pen", model.NationalId, LoginedUser, model);
                            if (log_in.TotalAmount == 0M)
                            {
                                log_in = new InquiryResponse()
                                {
                                    Code = -1,
                                    Message = "لا توجد فواتير مستحقة على هذا الرقم"
                                };
                            }

                        }
                        else if (ServiceID == 1443) // sohola service id db and android
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, D.OldDenominationID, "pen", model.ExtraFlag + "-" + model.BillingAccount, LoginedUser, model);
                        }
                        else if (ServiceID == 920) // khalespay 
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "KHPAY", "pen", model.BillingAccount, LoginedUser, model);
                        }
                        else if (ServiceID == 921) // bluebus 
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "22055", "pen", model.BillingAccount, LoginedUser, model);
                        }
                        else if (ServiceID == 254) // masr pay 
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "13334", "pen", model.BillingAccount, LoginedUser, model);
                        }
                        else if (D.ID == 909) //  
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "15151", "msl", model.BillingAccount, LoginedUser, model);
                        }
                        else if (D.ID == 775) // refeey
                        {
                            log_in = EfinanceCommonInquiry_API(efinancerequestId, "55580", "rfy", model.BillingAccount, LoginedUser, model);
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

                string URLAddress = string.Format("http://localhost:8200/api/Efinance/PostEnquireBills");

                //StringBuilder sb = new StringBuilder();
                //var filePath = @"C:\DB\sohola-cairochamb.txt";
                //sb.Append(Environment.NewLine + " Request Inquiry>>> " + URLAddress);
                //File.AppendAllText(filePath, sb.ToString());
                //sb.Clear();

                ServicePointManager.ServerCertificateValidationCallback = new
                RemoteCertificateValidationCallback
                (
                   delegate { return true; }
                );
                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";

                httpRequest.Method = "POST";
                httpRequest.Timeout = 120000;

                var json = new
                {
                    BillingAcct = billingAccount,
                    ServiceType = serviceType,
                    BillerID = billerId,
                    RequestID = requestId
                };

                HttpStatusCode statusCode;

                using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(json));
                }

                var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();

                    //sb = new StringBuilder();
                    //sb.Append(Environment.NewLine + " Response Inquiry>>> " + response);
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
                    L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    L.Exeucte();

                    if (statusCode.ToString() == "OK")
                    {
                        MomkenService.Models.TamweelyResponse.Root souholaRes = null;

                        souholaRes = new JavaScriptSerializer().Deserialize<MomkenService.Models.TamweelyResponse.Root>(response);

                        if (souholaRes != null && souholaRes.bankSvcRs.status.statusCode == "0")
                        {

                            var customerName = souholaRes.bankSvcRs.billInqRs.billRec.msg[0].text;
                            if (billerId == "22055")//bluebus
                            {
                                customerName = souholaRes.bankSvcRs.billInqRs.billRec.msg[1].text;
                                customerName = customerName.Replace("|", "\n");
                                customerName = customerName.Replace("ChargeAmount", "القيمة")
                                                            .Replace("CustomerCode", "كود الدفع")
                                                            .Replace("Order Id", "كود الطلب")
                                                            .Replace("Customer Id", "كود العميل")
                                                            .Replace("Customer Phone", "تليفون العميل")
                                                            .Replace("order_number", "رقم الطلب")
                                                            .Replace("StatusMessage", "حالة الدفع")
                                                            .Replace("StatusCode", "كود حالة الدفع");
                            }
                            else if (billerId == "77080")
                            {
                                customerName = souholaRes.bankSvcRs.billInqRs.billRec.msg[1].text;
                                customerName = customerName.Replace("|", "\n");
                                customerName = customerName.Replace("Name", "الاسم")
                                                            .Replace("InstallmentAmount", "قيمة القسط")
                                                            .Replace("TotalUnpaidPrinciple", "اجمالي الغير مدفوع")
                                                            .Replace("PenaltyAmount", "الجزاءات")
                                                            .Replace("DueInstallmentDate", "تاريخ الاستحقاق")
                                                            .Replace("AmountOfInstallmentsPaid", "قيمة الاقساط المدفوعة")
                                                            .Replace("PaidInstalmentsCount", "عدد الاقساط")
                                                            .Replace("AmountOfInstallmentsDue", "قيمة الاقساط")
                                                            .Replace("RequiredInstallmentsAmount", "قيمة القسط المطلوب")
                                                            .Replace("RemainingInstallmentsAmounts", "قيمة باقي الاقساط")
                                                            .Replace("UnpaidInstallmentsCount", "عدد الاقساط الغير مدفوعة");
                            }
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
                string BaseAddress = string.Format("http://localhost:8200/api/Efinance/Fees");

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

                var json = new
                {
                    EPayBillRecID = epayBillRec,
                    RequestID = requestId,
                    Sequence = sequence,
                    Amt = enteredamount
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(new JavaScriptSerializer().Serialize(json));
                }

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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}
                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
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
                        var feesModel = EfinanaceFees_IN(feesRequest, ServiceID, UserId, D.ID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                        Fees = feesModel.Fees;
                        TotalAmount = Model.Amount + Fees;
                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);
                            //Logging Client Request
                            //L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                            //L.Exeucte();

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
                                    Thread.Sleep(5000);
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

                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, Model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId, ServiceID).ToString());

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
                        //}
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

        private SIPayRes InsurancePayment(PaymentRequest paymentRequest, string serviceId)
        {
            SIPayRes paymentResponse = new SIPayRes();
            try
            {
                int servId = serviceId == "786" ? 1390 : 916;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://45.240.88.121:8900/api/MomkenCo/Payment?serviceId={0}", servId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;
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
                    //L = new Logging("serviceId: Request Payment >>" + " " + serviceId + " " + json_new, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    //L.Exeucte();
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\insurance2.txt";
                    sb.Append(Environment.NewLine + " Request Payment>>> " + new JavaScriptSerializer().Serialize(paymentRequest));
                    sb.Append(Environment.NewLine + " Response Payment>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
                    //L = new Logging("serviceId: Response Payment >> " + serviceId + " " + response, ProviderServiceRequestID, ((int)LogTypeID.MyRequestPayment));
                    //L.Exeucte();
                    paymentResponse = new JavaScriptSerializer().Deserialize<SIPayRes>(response);
                }
            }

            catch (System.Exception ex)
            {
            }
            return paymentResponse;
        }
        private InquiryResponse InsuranceInquiry(int ServiceID, InquiryRequest Model)
        {
            InquiryResponse inquiryResponse = new InquiryResponse();
            try
            {
                int servId = ServiceID == 786 ? 1390 : 916;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenCo/Inquiry?serviceID={0}", servId);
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
                    //L = new Logging("serviceId: Inquiry Response >> " + " " + ServiceID.ToString() + " " + response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                    //L.Exeucte();
                    StringBuilder sb = new StringBuilder();
                    var filePath = @"C:\DB\insurance2.txt";
                    sb.Append(Environment.NewLine + " Response inq>>> " + response);
                    File.AppendAllText(filePath, sb.ToString());
                    sb.Clear();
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
        private FeesResponse InquireFees(FeesRequest Model, int ServiceID)
        {
            FeesResponse feesModel = new FeesResponse();
            try
            {
                int servId = ServiceID == 786 ? 1390 : 916;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/MomkenCo/Fees?serviceId={0}", servId);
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
                //feesModel = InquireFeesById(Model, ServiceID);
            }
            return feesModel;
        }

        ///////////////////////////////////////////***Fawry***///////////////////////////////////////////////
        private InquiryResponse FawryCommonInquiry_API(string requestId, string billerTypeCode, string billingAccount, string extraBillingAcct, string extraBillingAcct2, string extraBillingAcct3, string extraBillingAcct4, UserData LoginedUser, InquiryRequest Model /*string mobileNumber*/)
        {

            var inquiryResponse = new InquiryResponse();

            string response = "";

            try
            {
                string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPInquiry");

                ServicePointManager.ServerCertificateValidationCallback = new
                RemoteCertificateValidationCallback
                (
                   delegate { return true; }
                );
                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";

                httpRequest.Method = "POST";
                httpRequest.Timeout = 180000;
                HttpStatusCode statusCode;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestId,
                    billingAcct = billingAccount,
                    billertypeCode = billerTypeCode,
                    extraBillingAcct = extraBillingAcct,
                    extraBillingAcct2 = extraBillingAcct2,
                    extraBillingAcct3 = extraBillingAcct3,
                    extraBillingAcct4 = extraBillingAcct4
                };

                if (string.IsNullOrEmpty(extraBillingAcct))
                {
                    fawryCSPInquiryRequestInput.extraBillingAcct = "";
                }
                if (string.IsNullOrEmpty(extraBillingAcct2)) // insurance
                {
                    fawryCSPInquiryRequestInput.extraBillingAcct2 = "";
                }
                if (string.IsNullOrEmpty(extraBillingAcct3))// insurance
                {
                    fawryCSPInquiryRequestInput.extraBillingAcct3 = "";
                }
                if (string.IsNullOrEmpty(extraBillingAcct4))// insurance
                {
                    fawryCSPInquiryRequestInput.extraBillingAcct4 = "";
                }
                using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryCSPInquiryRequestInput);
                    streamWriter.Write(json);
                }

                var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();

                    if (statusCode.ToString() == "OK")
                    {
                        MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root fawryRes = null;
                        fawryRes = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(response);

                        if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode == 200)
                        {

                            var customerName = string.Empty;

                          //  if (billerTypeCode == "71430" && fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties?.CustomProperty != null
                          //&& fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.Count > 0) // insurance na2l bary
                          //  {
                          //      string endDate = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "end_date").Value.ToString();
                          //      string fromDate = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "start_date").Value.ToString();
                          //      string extraBillInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                          //      string[] billinfoSplit = extraBillInfo.Split(';');
                          //      string payer = billinfoSplit[0].Replace("PAYER NAME :", "اسم السائق:");
                          //      string code = billinfoSplit[1].Replace("code", "منطقة تأمينات السائق:");
                          //      string officeCode = billinfoSplit[2].Replace("office_code", "مكتب تامينات السائق:");
                          //      string billAcct = "الرقم التأميني:" + " " + billingAccount;
                          //      fromDate = "(فترة السداد من (شهر/سنة:" + fromDate;
                          //      endDate = "(فترة السداد الي (شهر/سنة:" + endDate; ;
                          //      customerName = payer + Environment.NewLine + billAcct + Environment.NewLine
                          //          + fromDate + Environment.NewLine + endDate
                          //          + Environment.NewLine + officeCode + Environment.NewLine + code;
                          //  }
                          //  else
                             if (billerTypeCode == "71433") // insurance SANDO2 3AM W 5AS
                            {
                                string extraBillInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                string[] billinfoSplit = extraBillInfo.Split(';');
                                string firmName = billinfoSplit[0].Replace("Firm Name:", "");
                                string billingAcct = "رقم المنشأة:" + " " + billingAccount;
                                customerName = firmName + Environment.NewLine + billingAcct;
                            }
                            //else if (billerTypeCode == "71432" && fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties?.CustomProperty != null
                            //&& fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.Count > 0) // insurance taba3t rakam ta2mini
                            //{
                            //    string payerName = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "payer_name").Value.ToString();
                            //    string payerNumber = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "payer_number").Value.ToString();
                            //    customerName = payerName + Environment.NewLine + "الرقم التأميني: " + payerNumber;
                            //}
                            //else if (billerTypeCode == "70053" && fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties?.CustomProperty != null
                            //&& fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.Count > 0) // car insurance
                            //{
                            //    string endDate = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "end_date").Value.ToString();
                            //    string fromDate = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "start_date").Value.ToString();
                            //    string carChasis = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "car_chassis").Value.ToString();
                            //    string carBrand = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "car_brand").Value.ToString();
                            //    carChasis = "رقم الشاسيه:" + Environment.NewLine + carChasis;
                            //    carBrand = "ماركة السيارة :" + carBrand;
                            //    string extraBillInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                            //    string[] billinfoSplit = extraBillInfo.Split(';');
                            //    string payer = billinfoSplit[0].Replace("payer_name", "");
                            //    string areaCode = billinfoSplit[1].Replace("area_code", "منطقة تأمينات السائق:");
                            //    string officeCode = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "office_code").Value.ToString();
                            //    officeCode = "مكتب تامينات السائق:" + officeCode;
                            //    string billAcct = "رقم العميل:" + " " + billingAccount;
                            //    fromDate = "(فترة السداد من (شهر/سنة:" + fromDate;
                            //    endDate = "(فترة السداد الي (شهر/سنة:" + endDate;
                            //    customerName = payer + Environment.NewLine + billAcct + Environment.NewLine
                            //        + fromDate + Environment.NewLine + endDate
                            //        + Environment.NewLine + officeCode + Environment.NewLine + areaCode
                            //        + Environment.NewLine + carChasis + Environment.NewLine + carBrand;
                            //}
                            else if (billerTypeCode == "71431") // 3amalyat m2awlat
                            {
                                string endDate = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "end_date").Value.ToString();
                                string fromDate = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "start_date").Value.ToString();
                                string extraBillInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                string[] billinfoSplit = extraBillInfo.Split(';');
                                string payer = billinfoSplit[0].Replace("PAYER NAME :", "");
                                string code = billinfoSplit[1].Replace("zone_code", "منطقة تأمينات السائق:");
                                string officeCode = billinfoSplit[2].Replace("office_code", "مكتب تامينات السائق:");
                                string billAcct = "الرقم التأميني:" + " " + billingAccount;
                                fromDate = "(فترة السداد من (شهر/سنة:" + fromDate;
                                endDate = "(فترة السداد الي (شهر/سنة:" + endDate; ;
                                customerName = payer + Environment.NewLine + billAcct + Environment.NewLine
                                    + fromDate + Environment.NewLine + endDate
                                    + Environment.NewLine + officeCode + Environment.NewLine + code;
                            }
                            // else if (billerTypeCode == "71435" && fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties?.CustomProperty != null
                            //&& fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.Count > 0) // ma2awlat bank
                            // {
                            //     string extraBillInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                            //     string[] billinfoSplit = extraBillInfo.Split(';');
                            //     string payer = billinfoSplit[0].Replace("Contractor Name", "اسم المقاول:");
                            //     string billAcct = "كود السداد:" + " " + billingAccount;
                            //     string balance = billinfoSplit[1].Replace("Transaction Balance", "رصيد العملية ");
                            //     string balanceType = billinfoSplit[2].Replace("Transaction Balance Type", " نوع الرصيد ");
                            //     string inquiryType = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "Inquiry_Status_Msg").Value.ToString();
                            //     string transactionAmount = fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.FirstOrDefault(x => x.Key == "sum_item").Value.ToString();
                            //     customerName = billAcct + Environment.NewLine + payer + Environment.NewLine
                            //         + "مبلغ العملية او البند: " + transactionAmount + Environment.NewLine + "رصيد العملية:" + balance +
                            //         Environment.NewLine + balanceType;
                            // }
                            else if (billerTypeCode == "77514") // erada
                            {
                                string extraBillInfo = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0].BillInfo.ExtraBillInfo.ToString();
                                string[] billinfoSplit = extraBillInfo.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                                string customername = billinfoSplit[0];
                                string installmentAmount = billinfoSplit[2];
                                string penaltyAmount = billinfoSplit[3];
                                string remainingAmount = billinfoSplit[4];
                                string unpaidInstallments = billinfoSplit[5];
                                string paidInstallments = billinfoSplit[6];
                                customername = customername.Replace("Customer Name", "الاسم");
                                installmentAmount = installmentAmount.Replace("Installment Amount", "قيمة القسط");
                                penaltyAmount = penaltyAmount.Replace("Penalty Amount", "غرامات");
                                unpaidInstallments = unpaidInstallments.Replace("Unpaid Installments Count", "عدد الأقساط الغير مدفوعة");
                                paidInstallments = paidInstallments.Replace("Paid Installment", "عدد الأقساط");
                                customerName = customername + Environment.NewLine + installmentAmount + Environment.NewLine
                                    + penaltyAmount + Environment.NewLine + unpaidInstallments + Environment.NewLine +
                                    paidInstallments;
                            }
                            //billerTypeCode 7160 Halan service custom customername
                            else if (billerTypeCode != "7160" && !string.IsNullOrEmpty(fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo))
                                customerName = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo.Replace(";", Environment.NewLine);
                            else if (fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties?.CustomProperty != null
                                && fawryRes.Response.PresSvcRs.MsgRqHdr?.CustomProperties.CustomProperty.Count > 0)
                            {
                                customerName = string.Join("|", fawryRes.Response.PresSvcRs.MsgRqHdr.CustomProperties.CustomProperty
                                    .Select(x => new { newstring = x.Key + " " + x.Value }).Select(x => x.newstring))
                                    .Replace("|", "\n")
                                    .Replace("nextInstallmentDate", "تاريخ القسط القادم")
                                    .Replace("clientName", "اسم العميل")
                                    .Replace("installmentCount", "عدد الاقساط")
                                    .Replace("paneltyAmount", "غرامات")
                                    .Replace("nextInstallmentAmount", "قيمة القسط القادم")
                                    .Replace("balanceAmount", "الرصيد");
                            }
                            else
                                customerName = Model.BillingAccount;

                            var asyncRequestId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                            var originalAmount = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                            var fees = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();                                  // DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + log_in.AccountName + "',amount=0 ,Code='" + log_in.Code + "',totalDeducts='" + (log_in.TotalDeducts) + "',minAmount='" + log_in.minAmount + "',billRecId='" + log_in.EPay_Bill_Record_ID + "',account_number='" + log_in.billingAccount + "',ServicesId='" + ServiceID + "',billNumber='" + log_in.Bill_Number + "',Provider_Response='" + response.ToString() + "'where Id='" + requestID + "'");
                            var extraBillingAcctKeys = fawryRes?.Response?.PresSvcRs?.BillInqRs?.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey;
                            var extraBillingAcctKey = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey[0]?.Value?.ToString() ?? "";
                            var extraBillingAcctKey2 = extraBillingAcctKeys != null && extraBillingAcctKeys.Count > 1
                              ? extraBillingAcctKeys[1]?.Value?.ToString() ?? ""
                              : ""; // insurance
                            var extraBillingAcctKey3 = extraBillingAcctKeys != null && extraBillingAcctKeys.Count > 2
                                ? extraBillingAcctKeys[2]?.Value?.ToString() ?? ""
                                : "";// insurance
                            var extraBillingAcctKey4 = extraBillingAcctKeys != null && extraBillingAcctKeys.Count > 3
                                ? extraBillingAcctKeys[3]?.Value?.ToString() ?? ""
                                : "";  // insurance
                            var billref = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillRefNumber.ToString();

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
                            };
                            invoiceList.Add(invoice);
                            inquiryResponse = new InquiryResponse()
                            {
                                Code = 200,
                                Message = "عمليه ناجحه",
                                TotalAmount = decimal.Parse(originalAmount),
                                Brn = ProviderServiceRequestID,
                                Data = datalist,
                                Invoices = invoiceList,
                                Description = customerName,
                                BillingAccount = billingAccount,
                                fees = decimal.Parse(fees),
                                asyncReqyestId = asyncRequestId,
                                extraBillingAcctKey = extraBillingAcct,
                                pmtrefInfo = billref,
                                billerTypeCode = billerTypeCode,
                                extraBillingAcctKey2 = extraBillingAcctKey2, // insurance
                                extraBillingAcctKey3 = extraBillingAcctKey3, // insurance
                                extraBillingAcctKey4 = extraBillingAcctKey4  // insurance
                            };

                        }
                        else if (fawryRes != null && fawryRes.Response.PresSvcRs.Status.StatusCode != 200)
                        {
                            inquiryResponse = new InquiryResponse()
                            {
                                Code = -1,
                                Message = "عمليه فاشلة" + Environment.NewLine + fawryRes.Response.PresSvcRs.Status.StatusDesc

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

                L = new Logging(JsonConvert.SerializeObject(inquiryResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));

                L.Exeucte();



            }
            catch (Exception e)
            {

                L = new Logging(e.Message, ProviderServiceRequestID, 4);
                L.Exeucte();

                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId.ToString()));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);

            }


            return inquiryResponse;
        }

        public FeesResponse FawryFees_Common(FeesRequest Model, int serviceid, int userid)
        {


            FeesResponse feesResponse = null;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                var fawryFees = JsonConvert.DeserializeObject<MomknServices.Models.InquiryResponse>(inquiryResponseString);
                var billingAcct = fawryFees.BillingAccount.ToString();
                var originalAmount = fawryFees.TotalAmount.ToString();
                var fees = fawryFees.fees.ToString();


                if (serviceid == 644) // sando2 3am w 5as
                {
                    if (Model.Amount <= 100M)
                    {
                        fees = "2";
                    }
                    else if (Model.Amount > 100M && Model.Amount <= 200)
                    {
                        fees = "3";
                    }
                    /*else if (Model.Amount > 200M && Model.Amount <= 500)
                    {
                        fees = "4";
                    }
                    else if (Model.Amount > 500M && Model.Amount <= 1000)
                    {
                        fees = "5";
                    }
                    else if (Model.Amount > 1000M)
                    {
                        fees = "0.009";
                        fees = Convert.ToString(Model.Amount * decimal.Parse(fees));

                        if (decimal.Parse(fees) > 250M)
                            fees = "250";
                    }*/
                    else if (Model.Amount > 200M && Model.Amount < 495M)
                    {
                        fees = "4";
                    }
                    else if (Model.Amount >= 495M)
                    {
                        fees = "0.009";
                        fees = Convert.ToString(Model.Amount * decimal.Parse(fees));

                        if (decimal.Parse(fees) > 250M)
                            fees = "250";
                    }
                }
                else if (serviceid == 796 || serviceid == 798) // tab3a
                {
                    if (Model.Amount == 0)
                    {
                        Model.Amount = 10;
                    }
                    if (Model.Amount <= 100M)
                    {
                        fees = "2";
                    }
                    else if (Model.Amount > 100M && Model.Amount <= 200)
                    {
                        fees = "3";
                    }
                    /*else if (Model.Amount > 200M && Model.Amount <= 500)
                    {
                        fees = "4";
                    }
                    else if (Model.Amount > 500M && Model.Amount <= 1000)
                    {
                        fees = "5";
                    }
                    else if (Model.Amount > 1000M)
                    {
                        fees = "0.009";
                        fees = Convert.ToString(Model.Amount * decimal.Parse(fees));

                        if (decimal.Parse(fees) > 250M)
                            fees = "250";
                    }*/
                    else if (Model.Amount > 200M && Model.Amount < 495M)
                    {
                        fees = "4";
                    }
                    else if (Model.Amount >= 495M)
                    {
                        fees = "0.009";
                        fees = Convert.ToString(Model.Amount * decimal.Parse(fees));

                        if (decimal.Parse(fees) > 250M)
                            fees = "250";
                    }
                }
                //Add ProviderServiceRequest
                var ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, billingAcct, null, serviceid, userid);

                if (inquiryResponseString != null)
                {

                    var datalist = new List<data>();
                    var data = new data() { key = "تكلفه الخدمه", name = null, value = fees.ToString() };
                    datalist.Add(data);

                    feesResponse = new FeesResponse()
                    {
                        Code = 200,
                        Message = "عمليه ناجحه",
                        TotalAmount = Model.Amount + decimal.Parse(fees.ToString()),
                        Amount = decimal.Parse(Model.Amount.ToString()),
                        Data = datalist,
                        Fees = decimal.Parse(fees.ToString()),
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
            catch (System.Exception e)
            {

            }
            return feesResponse;
        }
        private SIPayRes FawryCommonPayment_API(int ServiceID, PaymentRequest Model, string requestId, string fees, string totalAmount, int request, string serial /*, string mobile*/, string paymentId)
        {
            SIPayRes payResponse = null;
            string billingAcct = string.Empty;
            string customerName = string.Empty;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                var fawryInquiryResponse = JsonConvert.DeserializeObject<MomknServices.Models.InquiryResponse>(inquiryResponseString);
                billingAcct = fawryInquiryResponse.BillingAccount.ToString();
                var pmtRefInfo = fawryInquiryResponse.pmtrefInfo.ToString();
                var billTypeCode = fawryInquiryResponse.billerTypeCode.ToString();
                if (billTypeCode == "71176" && Model.Amount > 9999)
                {
                    billTypeCode = "7311";
                }
                var asyncRequestId = fawryInquiryResponse.asyncReqyestId.ToString();
                var extraBillingAcctKey = fawryInquiryResponse?.extraBillingAcctKey?.ToString() ?? "";
                var extraBillingAcctKey2 = fawryInquiryResponse?.extraBillingAcctKey2?.ToString() ?? ""; // insurance
                var extraBillingAcctKey3 = fawryInquiryResponse?.extraBillingAcctKey3?.ToString() ?? ""; // insurance
                var extraBillingAcctKey4 = fawryInquiryResponse?.extraBillingAcctKey4?.ToString() ?? ""; // insurance
                customerName = fawryInquiryResponse.Data.FirstOrDefault().value.ToString();

                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
                var PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPpaymentstr");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;
                HttpStatusCode statusCode;

                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = requestId,
                    billerRefInfo = pmtRefInfo,
                    asyncRequestId = asyncRequestId,
                    billTypeCode = billTypeCode,
                    posSerial = serial,
                    amount = totalAmount.ToString(),
                    billingAcct = billingAcct,
                    extraBillingAcct = extraBillingAcctKey,
                    extraBillingAcct2 = extraBillingAcctKey2, // insurance
                    extraBillingAcct3 = extraBillingAcctKey3, // insurance 
                    extraBillingAcct4 = extraBillingAcctKey4, // insurance
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);

                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\btech.txt";
                    //sb.Append(Environment.NewLine + " fawry payment request>>> " + json);
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
                    streamWriter.Write(json);
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    StringBuilder sb = new StringBuilder();

                    var filePath = @"C:\DB\topupexception.txt";


                    if (response.StartsWith("A connection attempt failed because the connected party did not properly respond after a period of time, or established connection failed because connected host has failed to respond"))
                    {
                        var errorMessage = " عملية فاشلة يرجى المحاولة مرة اخري بعد 5 ثواني";

                        sb.Append(Environment.NewLine + "محاولة فاشلة - هعيد المحاولة مرة تانيه | Fawry : " + billTypeCode + " Billing acount  " + billingAcct + DateTime.Now);
                        File.AppendAllText(filePath, sb.ToString());
                        //victorysms.getMessage("el7a2 mosiba Fawry " + ServiceID , "A", "01221578887");
                        payResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = errorMessage

                        };
                    }
                    else
                    {
                        var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                        fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                        if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                        {
                            payResponse = new SIPayRes()
                            {
                                AddedMoney = "0",
                                AddedTime = DateTime.Now.ToString(),
                                BillingAccount = billingAcct,
                                Code = "200",
                                Description = customerName.ToString() + Environment.NewLine + "برقم دفع : " + billingAcct,
                                Message = "عمليه ناجحه",
                                //ProviderPaymentID = paymentId,
                                //ProviderTransactionID = paymentId,
                                ProviderPaymentID = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),
                                ProviderTransactionID = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString(),
                                TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                                Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                                TransactionId = fawryPaymentres.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal[0]?.PmtTransId?.Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString()// paymentId//fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FPTN").FirstOrDefault().PmtId.ToString()
                            };
                        }
                        else
                        {
                            var errorMessage = "عمليه فاشلة";
                            if (!string.IsNullOrEmpty(fawryPaymentres.Response.PaySvcRs.Status.StatusDesc))
                            {
                                if (fawryPaymentres.Response.PaySvcRs.Status.StatusDesc.Contains("Payment Amount is less than allowed Payment amount"))
                                {
                                    errorMessage = "المبلغ المدفوع اقل من الحد الادني";
                                }
                                else if (fawryPaymentres.Response.PaySvcRs.Status.StatusDesc.Contains("Payment Amount validation Error"))
                                {
                                    errorMessage = "لا يمكن تجزئة عملية الدفع";
                                }
                            }

                            payResponse = new SIPayRes()
                            {
                                Code = "-1",
                                Message = errorMessage

                            };
                        }
                    }
               }

                L = new Logging(JsonConvert.SerializeObject(payResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
            }
            catch (System.Exception ex)
            {
                var filePath = @"C:\DB\topupexception.txt";
                StringBuilder sb = new StringBuilder();
                sb.Append(Environment.NewLine + "Services controller: " + ServiceID + " | Billing account: " + billingAcct + " | dt: " + DateTime.Now+"Expextion" + ex.Message.ToString ());
                File.AppendAllText(filePath, sb.ToString());
                payResponse = new SIPayRes()
                {
                    AddedMoney = "0",
                    AddedTime = DateTime.Now.ToString(),
                    BillingAccount = billingAcct,
                    Code = "200",
                    Description = customerName.ToString(),
                    Message = "عمليه ناجحه",
                    ProviderPaymentID = paymentId,
                    ProviderTransactionID = paymentId,
                    TotalWithAddedMoney = (Model.Amount + decimal.Parse(fees)).ToString(),
                    Total_Amount = (Model.Amount + decimal.Parse(fees)).ToString(),
                    TransactionId = paymentId
                };
                L = new Logging(JsonConvert.SerializeObject(payResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();

                return payResponse;
            }
            return payResponse;
        }

        ///////////////////////////////////////////***Fawry***///////////////////////////////////////////////
        //********************************CASH************************************//
        private VodafoneCashResponse OrangeCashInitiateInquiry(OrangeCashRequest model, UserData LoginedUser, int serviceId)
        {
            var OrangeCashResponse = new InquiryResponse();
            var inquiryResponse = new VodafoneCashResponse();
            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(serviceId);
            Denomination D = DB_Denomination.GetDenominationsDetails(serviceId);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);
            string paymentId = string.Empty;

            Guid newGuidRequestId = Guid.NewGuid();
            model.requestId = newGuidRequestId.ToString();

            SIPayRes result = null;
            decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentCashBalance", int.Parse(LoginedUser.AccountID)).ToString());
            int cLimit = int.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentCashLimit", int.Parse(LoginedUser.AccountID)).ToString());
            int Level = int.Parse(DB.ExecuteScalar(ConnectionString2, "GetCenterLevel", int.Parse(LoginedUser.AccountID)).ToString());

            cLimit = (cLimit == 0) ? 2000 : cLimit;
            string batchAccountsFilePath = ConfigurationManager.AppSettings["BatchAccounts"];
            var acc = File.ReadAllText(batchAccountsFilePath);
            BatchAccounts batchAccounts = JsonConvert.DeserializeObject<BatchAccounts>(acc);
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]) || D.Status == 0)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else if (Level == 3 || Level == 1 || Level == 2)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else if (cLimit < model.Amount)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, cLimit, D.Interval);
            }
            else if (cBalance < model.Amount)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
            }
            else
            {
                int ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.billingAccount, null, serviceId, int.Parse(LoginedUser.UserId));
                if (!string.IsNullOrEmpty(model.billingAccount) && Validates.CheckMobileNumber(model.billingAccount) && model.Amount != 0)
                {
                    OrangeCashResponse.Brn = ProviderServiceRequestID;
                    L = new Logging(JsonConvert.SerializeObject(model) + "-DenominationID:" + serviceId, ProviderServiceRequestID, 1);
                    L.Exeucte();

                    paymentId = ProviderServiceRequestID + GetData.GenerateRandomNumeric(6) + DateTime.Now.ToString("MMddyyyy");
                    result = OrangeCashInitiateAPI(model, LoginedUser, D.OldDenominationID, paymentId);

                    L = new Logging(JsonConvert.SerializeObject(result), ProviderServiceRequestID, (int)LogTypeID.ClientResponseInquire);
                    L.Exeucte();

                }
                else if (!Validates.CheckMobileNumber(model.billingAccount))
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, model.Language);
                    result.Code = "-1";
                    result.Message = "برجاء ادخال رقم صحيح";

                }
                else if (model.Amount == 0)
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
                    result.Code = "-1";
                    result.Message = "برجاء ادخال قيمة صحيحة";
                }
                else
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, model.Language);
                }
            }
            return new VodafoneCashResponse
            {
                Brn = OrangeCashResponse.Brn,
                Message = DtMsg?.Rows.Count > 0 ? DtMsg.Rows[0][1].ToString() : result.Message,
                Code = DtMsg?.Rows.Count > 0 ? int.Parse(DtMsg.Rows[0][0].ToString()) : 200
            };
        }
        private SIPayRes OrangeCashInitiateAPI(OrangeCashRequest Model, UserData LoginedUser, string billTypeCode, string paymentId) // initiation api 
        {
            InquiryResponse inquiryResponse = new InquiryResponse();
            SIPayRes orangeCashResponse = null;
            string response = string.Empty;

            try
            {
                string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryOrangeCashInitiate");
                ServicePointManager.ServerCertificateValidationCallback = new
                RemoteCertificateValidationCallback
                (
                   delegate { return true; }
                );
                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";
                httpRequest.Method = "POST";
                httpRequest.Timeout = 180000;
                HttpStatusCode statusCode;

                var fawryPaymentInputDTO = new OrangeCashPaymentRequest()
                {
                    requestId = Model.requestId,
                    notifyMobile = "NCName",
                    billTypeCode = billTypeCode,
                    posSerial = LoginedUser.ChannelIdentifier,
                    Amount = Convert.ToString(Model.Amount),
                    billingAccount = Model.billingAccount,
                    paymentId = paymentId
                };
                using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                    streamWriter.Write(json);
                }
                var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();
                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);
                    string FCRN = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString();
                    string BNKPTN = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "BNKPTN").FirstOrDefault().PmtId.ToString();
                    var fees = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal.FirstOrDefault().PmtInfo.FeesAmt.Amt;

                    if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {
                        orangeCashResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = Model.billingAccount,
                            Code = "200",
                            ProviderPaymentID = paymentId,
                            ProviderTransactionID = FCRN,
                            TotalWithAddedMoney = (Model.Amount + fees).ToString(),
                            Total_Amount = (Model.Amount + fees).ToString(),
                            TransactionId = BNKPTN,
                            Message = "تم ارسال الرسالة بنجاح برجاء التأكيد لتحويل المبلغ \n (لا تقوم بضغط تنفيذ الا بعد تاكيد العميل المرسل اليه)"
                        };
                    }
                    else
                    {
                        orangeCashResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = "عمليه فاشلة"
                        };
                    }
                }
                L = new Logging(JsonConvert.SerializeObject(orangeCashResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
            }
            catch (Exception e)
            {
                L = new Logging(e.Message, ProviderServiceRequestID, 4);
                L.Exeucte();
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId.ToString()));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);

                try
                {
                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                           , LoginedUser.AccountID, UserId, Model.billingAccount, Model.Amount, "OrangeCashInitiate", response, e.Message.ToString(), 0);
                }
                catch (Exception ex)
                {
                }

            }
            return orangeCashResponse;
        }
        private VodafoneCashConfirmResponse OrangeCashConfirm(VodafoneCashRequest model, UserData LoginedUser, int serviceId)
        {
            string TransactionId = "0";
            var OCR = new VodafoneCashConfirmResponse();
            string paymentId = string.Empty;
            SIPayRes OCRResponse = new SIPayRes();
            Guid newGuidRequestId = Guid.NewGuid();
            string requestId = newGuidRequestId.ToString();

            decimal added_money = 0, totalAmount = 0;
            int RequestStatus = 0, ProviderServiceRequestID = 0;
            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(serviceId);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, LoginedUser.AccountID);
            Denomination D = DB_Denomination.GetDenominationsDetails(serviceId);
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]) || D.Status == 0)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }
            else
            {
                OCR.ServiceName = D.Name;

                // if (model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, model.Brn, 2, serviceId, int.Parse(LoginedUser.UserId)) > 0)
                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                // else
                // {
                if (!string.IsNullOrEmpty(model.Mobile))
                {
                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.Mobile, model.Brn, serviceId, int.Parse(LoginedUser.UserId));
                    totalAmount = model.Amount + added_money;
                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentCashBalance", int.Parse(LoginedUser.AccountID)).ToString());

                    if (cBalance >= totalAmount)
                    {
                        int NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), serviceId, float.Parse(model.Amount.ToString()), model.Mobile, LoginedUser.ChannelIdentifier);
                        paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + DateTime.Now.ToString("MMddyyyy");
                        OCRResponse = OrangeCashConfirmAPI(model, LoginedUser, paymentId, requestId, D.OldDenominationID, NewRequestId);

                        if (OCRResponse.Code == "200")
                        {
                            OCR.Amount = model.Amount.ToString();
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                            OCR.TransactionId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "OrangeCash_sendMagic", NewRequestId, model.Mobile, model.Amount, added_money, LoginedUser.UserId, OCRResponse.Message, OCRResponse.TransactionId, serviceId).ToString());
                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), totalAmount, model.Amount, added_money, 0, serviceId.ToString(), OCR.TransactionId, "", false, NewRequestId).ToString();
                            OCR.ProviderTransactionId = OCRResponse.ProviderTransactionID;
                            RequestStatus = 2;
                            Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, model.Amount);
                            commission.Exeucte();
                            L = new Logging(JsonConvert.SerializeObject(OCRResponse), ProviderServiceRequestID, 4);
                            L.Exeucte();
                            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, int.Parse(LoginedUser.UserId), ProviderServiceRequestID);
                        }
                        else
                        {
                            DB_Request.UpdateRequestStatus(3, NewRequestId);
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                    }
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);
                }
                //}
            }
            OCR.AddedMoney = added_money.ToString();
            OCR.AddedTime = DateTime.Now.ToString();
            OCR.Message = OCRResponse.Code == "200" ? OCR.Message + DtMsg.Rows[0][1].ToString() : OCRResponse.Message;
            OCR.Amount = model.Amount.ToString();
            OCR.Total_Amount = totalAmount.ToString();
            OCR.Code = OCRResponse.Code == "200" ? int.Parse(DtMsg.Rows[0][0].ToString()) : -1;
            if (ProviderServiceRequestID != 0)
            {
                L = new Logging(JsonConvert.SerializeObject(OCR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }
            return OCR;
        }
        private SIPayRes OrangeCashConfirmAPI(VodafoneCashRequest Model, UserData LoginedUser, string paymentId, string requestId, string billerTypeCode, int NewRequestId) // initiation api 
        {
            InquiryResponse inquiryResponse = new InquiryResponse();
            SIPayRes orangeCashResponse = null;
            string billingAcct = string.Empty;
            decimal fees = 0M;
            string response = string.Empty;
            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                var fawryInquiryResponse = JsonConvert.DeserializeObject<SIPayRes>(inquiryResponseString);

                billingAcct = fawryInquiryResponse.BillingAccount.ToString();
                var amount = fawryInquiryResponse.Total_Amount.ToString();
                string initiationFCRN = fawryInquiryResponse.ProviderTransactionID;
                string initiationBNKPTN = fawryInquiryResponse.TransactionId;

                string URLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryOrangeCashCorrelation");
                ServicePointManager.ServerCertificateValidationCallback = new
                RemoteCertificateValidationCallback
                (
                   delegate { return true; }
                );
                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";
                httpRequest.Method = "POST";
                httpRequest.Timeout = 180000;
                HttpStatusCode statusCode;

                var fawryPaymentInputDTO = new OrangeCashPaymentRequest()
                {
                    requestId = requestId,
                    notifyMobile = "NCName",
                    billTypeCode = "430",
                    Amount = amount,
                    billingAccount = billingAcct,
                    paymentId = paymentId,
                    FCRN = initiationFCRN,
                    BNKPTN = initiationBNKPTN
                };
                using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                    streamWriter.Write(json);
                }
                var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();
                    var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot();
                    fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(response);

                    if (!response.Contains("General Error") && fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                    {
                        string paymentFCRN = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal[0].PmtTransId.Where(x => x.PmtIdType == "FCRN").FirstOrDefault().PmtId.ToString();

                        orangeCashResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = billingAcct,
                            Code = "200",
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = paymentId,
                            ProviderTransactionID = paymentFCRN,
                            TotalWithAddedMoney = (Model.Amount + fees).ToString(),
                            Total_Amount = (Model.Amount + fees).ToString(),
                            TransactionId = paymentFCRN
                        };
                    }
                    else if (response.Contains("not supported result"))
                    {
                        orangeCashResponse = new SIPayRes()
                        {
                            AddedMoney = "0",
                            AddedTime = DateTime.Now.ToString(),
                            BillingAccount = billingAcct,
                            Code = "200",
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = paymentId,
                            ProviderTransactionID = paymentId,
                            TotalWithAddedMoney = (Model.Amount + fees).ToString(),
                            Total_Amount = (Model.Amount + fees).ToString(),
                            TransactionId = paymentId
                        };
                    }
                    else if (response.Contains("General Error") || fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 2601)
                    {
                        orangeCashResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = "العميل المرسل اليه المعاملة لم يقم بتأكيد العملية!"
                        };
                    }
                    else
                    {
                        orangeCashResponse = new SIPayRes()
                        {
                            Code = "-1",
                            Message = "عمليه فاشلة"
                        };
                    }
                }
                L = new Logging(JsonConvert.SerializeObject(orangeCashResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
            }
            catch (Exception e)
            {
                orangeCashResponse = new SIPayRes()
                {
                    AddedMoney = "0",
                    AddedTime = DateTime.Now.ToString(),
                    BillingAccount = billingAcct,
                    Code = "200",
                    Message = "عمليه ناجحه",
                    ProviderPaymentID = paymentId,
                    ProviderTransactionID = paymentId,
                    TotalWithAddedMoney = (Model.Amount + fees).ToString(),
                    Total_Amount = (Model.Amount + fees).ToString(),
                    TransactionId = paymentId
                };

                L = new Logging(e.Message, ProviderServiceRequestID, 4);
                L.Exeucte();
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId.ToString()));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                return orangeCashResponse;
            }
            return orangeCashResponse;
        }
        //********************************CASH************************************//
        #region "ABA"
        private InquiryResponse ABAInquiry(int request_id, string BillingAccount)
        {
            string responseString = "", baseAddress = "";


            InquiryResponse inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                baseAddress = string.Format(@"http://45.240.88.121:8900/api/ABA/ABAInquiry?BillingAccount={0}", BillingAccount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.ContentLength = 0;
                httpWebRequest.Timeout = 120000;
                httpWebRequest.Method = "POST";
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                    //responseString = "{\r\n   \"status\":{\r\n      \"statusCode\":200,\r\n      \"description\":\"Success\"\r\n   },\r\n   \"serverDt\":\"2022-06-26UTC01:29:38pm\",\r\n   \"customProperties\":[\r\n      {\r\n         \"key\":\"client_name\",\r\n         \"value\":\"شربات جرجس \"\r\n      },\r\n      {\r\n         \"key\":\"branch_code\",\r\n         \"value\":\"071\"\r\n      },\r\n      {\r\n         \"key\":\"dueDate\",\r\n         \"value\":\"2022-06-05\"\r\n      }\r\n   ],\r\n   \"billRec\":[\r\n      {\r\n         \"billingAcct\":\"09700043172\",\r\n         \"billInfo\":{\r\n            \"billAmt\":{\r\n               \"amt\":2520\r\n            }\r\n         }\r\n      }\r\n   ]\r\n}";
                    var response = new JavaScriptSerializer().Deserialize<ABAInquiryResponce>(responseString);
                    if (response.status.statusCode == "200")
                    {
                        var datalist = new List<data>();
                        foreach (CustomProperty custom in response.customProperties)
                        {
                            var data = new data();
                            data.key = custom.key;
                            data.value = custom.value;
                            datalist.Add(data);
                        }
                        var invoiceDataList = new List<data>();
                        var invoiceData = new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = response.billRec[0].billInfo.billAmt.amt.ToString() };
                        invoiceDataList.Add(invoiceData);

                        var invoiceList = new List<Invoices>();
                        var invoice = new Invoices()
                        {
                            Amount = response.billRec[0].billInfo.billAmt.amt,
                            Data = invoiceDataList,
                            openAmount = response.billRec[0].billInfo.billAmt.amt,
                            Sequence = 1
                        };
                        invoiceList.Add(invoice);

                        inquiryResponse = new InquiryResponse()
                        {
                            Code = 200,
                            Message = "عمليه ناجحه",
                            fees = 0,
                            TotalAmount = response.billRec[0].billInfo.billAmt.amt,
                            Brn = ProviderServiceRequestID,
                            Data = datalist,
                            Invoices = invoiceList,
                            Description = response.billRec[0].billingAcct
                        };
                    }
                    else if (response.status.statusCode == "21012")
                    {
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = int.Parse(response.status.statusCode.ToString()),
                            Message = "عمليه ناجحه",
                            TotalAmount = 0,
                            fees = 0,
                            Brn = ProviderServiceRequestID,
                            Description = response.billRec[0].billingAcct + " لا توجد فواتير مستحقة على هذا الرقم"
                        };
                    }
                    else if (response.status.statusCode == "12006")
                    {
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = int.Parse(response.status.statusCode.ToString()),
                            Message = "عمليه ناجحه",
                            TotalAmount = 0,
                            fees = 0,
                            Brn = ProviderServiceRequestID,
                            Description = "هذا الرقم غير موجود "
                        };
                    }
                    else if (response.status.statusCode == "12011")
                    {
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = int.Parse(response.status.statusCode.ToString()),
                            Message = "عمليه ناجحه",
                            TotalAmount = 0,
                            fees = 0,
                            Brn = ProviderServiceRequestID,
                            Description = "هذا الرقم غير صحيح "
                        };
                    }
                    else
                    {
                        inquiryResponse = new InquiryResponse()
                        {
                            Code = int.Parse(response.status.statusCode.ToString()),
                            Message = "عمليه ناجحه",
                            TotalAmount = 0,
                            fees = 0,
                            Brn = ProviderServiceRequestID,
                            Description = response.billRec[0].billingAcct + response?.status?.description
                        };
                    }
                    return inquiryResponse;
                }
            }
            catch (System.Exception ex)
            {
                return null;
            }
            return inquiryResponse;
        }

        private InquiryResponse ABAInquiryResponse(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            string resultstr = String.Empty;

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

                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                try
                {
                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));
                    L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                    L.Exeucte();
                    IR = ABAInquiry(ProviderServiceRequestID, Model.BillingAccount);
                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                    //Logging Provider Response
                    IR.BillingAccount = Model.BillingAccount;
                    IR.NationalId = Model.NationalId;
                    L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                    L.Exeucte();
                    // Extract custom properties

                    if (IR.Code == 200)
                    {
                        string clientName = IR.Data
                        .Find(property => property.key == "client_name")?.value;

                        string branchCode = IR.Data
                            .Find(property => property.key == "branch_code")?.value;

                        string dueDate = IR.Data
                            .Find(property => property.key == "dueDate")?.value;

                        // Create the formatted string
                        resultstr = $"اسم العميل: {clientName}\nتاريخ الاستحقاق: {dueDate}\nرقم الفرع: {branchCode}";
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
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();
            IR.Description = "\n" + resultstr + "\n" + IR.Description;
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();
            return IR;
        }
        private SIPayRes ABAPaymentResponse(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0;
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                        var inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                        if (string.IsNullOrEmpty(Model.BillingAccount))
                        {
                            Model.BillingAccount = inquiryResponse.BillingAccount;
                        }
                        var customFees = IL_Middleware.MagicCustomServiceFees(ServiceFeesCode.ABA, Model.Amount);
                        Fees = customFees;
                        var amount = Model.Amount;
                        TotalAmount = amount + Fees;

                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            int valid_time = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                                            "valid_time_gap2", Model.BillingAccount));

                            if (valid_time == 0)
                            {
                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                paymentResponse = ABAPayment(NewRequestId.ToString(), inquiryResponse.StringBrn, Model.BillingAccount, amount.ToString(), inquiryResponse.fees.ToString(), int.Parse(D.NameAr));

                                if (paymentResponse.Code == "200")
                                {

                                    SPR.Description = paymentResponse.Description + Environment.NewLine + paymentResponse.BillingAccount; //inquiryResponse.Description;
                                    SPR.ProviderTransactionID = NewRequestId.ToString();
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                    invoiceDetails = paymentResponse.Description;
                                    var procFees = inquiryResponse.fees;
                                    try
                                    {
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ABA_SendMagic]", Model.BillingAccount, amount, Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                        commission.Exeucte();
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);

                                    }
                                    catch (Exception ex)
                                    {
                                        victorysms.getMessage("el7a2 mosiba ABA SQL " + ex.Message + " " + ex.InnerException, "A", "01221578887");

                                    }
                                }
                                else if (paymentResponse.Code == "21004")
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, CI.Name);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), inquiryResponse.Invoices.FirstOrDefault().Amount, inquiryResponse.Invoices.FirstOrDefault().Amount, D.Interval);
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
                                    // DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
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
                        //   }
                        //}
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
        private SIPayRes ABAPayment(string request_id, string brn, string Billing_Account, string InvoiceTotal, string serviceCharge, int serviceID)
        {
            string baseAddress;
            SIPayRes payRes = new SIPayRes();

            int serviceId = serviceID;

            string amount = InvoiceTotal;
            string responseSerivce = "";

            try
            {
                Guid newGuid = Guid.NewGuid();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                baseAddress = string.Format(@"http://45.240.88.121:8900/api/ABA/ABAPayment?BillingAccount={0}&GUIDstr={1}&amt={2}", Billing_Account, request_id, amount);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.ContentLength = 0;
                httpWebRequest.Timeout = 180000;
                httpWebRequest.Method = "POST";
                var request = string.Empty;
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseSerivce = streamReader.ReadToEnd();
                    //  responseSerivce ="{\"status\":{\"statusCode\":\"200\",\"description\":\"Success\"},\"msgCode\":null,\"serverDt\":\"2024-06-01UTC12:29:57pm\",\"rqUID\":\"49b708de-7067-4a3f-9ded-c8a8406c4325\",\"customProperties\":[{\"key\":\"client_name\",\"value\":\" ابراهيم عبدالرازق علي محروس \"},{\"key\":\"branch_code\",\"value\":\"006\"},{\"key\":\"dueDate\",\"value\":\"08-07-2024\"}]}";
                    ABAPaymentResponce response = new JavaScriptSerializer().Deserialize<ABAPaymentResponce>(responseSerivce);
                    if (response.status.statusCode == "200")
                    {

                        StringBuilder stringBuilder = new StringBuilder();

                        foreach (CustomProperty property in response.customProperties)
                        {
                            string translatedKey;
                            switch (property.key)
                            {
                                case "client_name":
                                    translatedKey = "اسم العميل";
                                    break;
                                case "dueDate":
                                    translatedKey = "تاريخ الاستحقاق";
                                    break;
                                case "branch_code":
                                    translatedKey = "فرع";
                                    break;
                                default:
                                    translatedKey = property.key;
                                    break;
                            }
                            // stringBuilder.Append($"{property.key}:{property.value},");
                            stringBuilder.Append($"{translatedKey}: {property.value},");

                        }

                        // Remove the trailing comma
                        if (stringBuilder.Length > 0)
                        {
                            stringBuilder.Length -= 1;
                        }

                        string DescriptionStr = stringBuilder.ToString();
                        payRes = new SIPayRes()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = Billing_Account,
                            Code = "200",
                            Description = DescriptionStr + " برقم مرجعي عملية ناجحة " + request_id,
                            Message = "عملية ناجحة",
                            ProviderTransactionID = response.rqUID,
                            TotalWithAddedMoney = amount + serviceCharge,
                            Total_Amount = amount + serviceCharge,
                            TransactionId = response.rqUID
                        };
                    }
                    else if (response.status.statusCode == "21004")
                    {
                        payRes = new SIPayRes()
                        {

                            AddedMoney = serviceCharge,
                            BillingAccount = Billing_Account,
                            Code = "21004",
                            Description = "لا يمكن التجزئة لهذا الرقم",
                            Message = "لا يمكن التجزئة لهذا الرقم",
                        };
                    }
                    else
                    {
                        payRes = new SIPayRes()
                        {
                            AddedMoney = serviceCharge,
                            BillingAccount = Billing_Account,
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
                    BillingAccount = Billing_Account,
                    Code = "-1",
                    Description = "عملية فاشلة",
                    Message = "عملية فاشلة",
                };
                victorysms.getMessage("el7a2 mosiba ABA " + ex.Message + " " + ex.InnerException, "A", "01221578887");

            }
            return payRes;
        }
        #endregion
        #region "Damen"
        private InquiryResponse DamenInquiry(int request_id, string BillingAccount, int DamenServID, string InqRequestName, string FiledName)
        {
            string responseString = "", baseAddress = "http://45.240.88.121:8900/api/Damen/InquiryGeneric";
            InquiryResponse inquiryResponse = new InquiryResponse();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(120000);

                    var request = new InquiryGenericDTO.DamenInquiryRequestRootDTO
                    {
                        ser_id = DamenServID.ToString(),
                        request_type = "I",
                        request_name = InqRequestName,
                        serviceDataFileds = new Dictionary<string, string>
                {
                    { FiledName, BillingAccount }
                }
                    };

                    var requestJson = JsonConvert.SerializeObject(request);
                    var jsonContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = httpClient.PostAsync(baseAddress, jsonContent).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        responseString = response.Content.ReadAsStringAsync().Result;
                        var responseDto = JsonConvert.DeserializeObject<InquiryGenericDTO.DamenInquiryResponseRootDTO>(responseString);

                        if (responseDto != null)
                        {
                            var userServiceData = responseDto.result != null && responseDto.result.userServiceDataFileds != null
                                ? responseDto.result.userServiceDataFileds
                                : new Dictionary<string, string>();
                            string installmentNumber = string.Empty;

                            if (responseDto?.result?.userServiceDataFileds != null &&
                                responseDto.result.userServiceDataFileds.TryGetValue("installment_number", out installmentNumber))
                            {
                                Console.WriteLine($"رقم الدفعة: {installmentNumber}");
                            }
                            decimal amount = 0;
                            if (DamenServID == 627)
                            { //  amount = responseDto.result?.userServiceDataFileds?.current_amount.ToString() ?? "0";
                                amount = GetDecimalValue(userServiceData, new string[] { "CUSTOMERDUEAMOUNT", "customerdueamount", "dueInstallmentAmount", "amount" });
                            }
                            else
                            {
                                amount = GetDecimalValue(userServiceData, new string[] { "CUSTOMERDUEAMOUNT", "customerdueamount", "dueInstallmentAmount", "installment_amount" , "DueAmount" });
                            }
                            decimal paneltyAmount = GetDecimalValue(userServiceData, new string[] { "PELANETIES", "pelaneties", "penaltyAmount" });

                            var invoiceDataList = new List<data>
                    {
                        new data() { key = "OriginalAmount", name = "القيمة الاصلية", value = amount.ToString() }
                    };

                            var invoiceList = new List<Invoices>
                    {
                        new Invoices()
                        {
                            Amount = amount,
                            Data = invoiceDataList,
                            openAmount = amount,
                            Sequence = 1
                        }
                    };

                            inquiryResponse.Brn = request_id;
                            inquiryResponse.Code = responseDto.status != null && responseDto.status.level == "0" ? 200 : (responseDto.status != null ? int.Parse(responseDto.status.code) : 500);
                            inquiryResponse.Message = responseDto.status != null && responseDto.status.msg != null ? responseDto.status.msg.UserMessageAr : "";
                            inquiryResponse.TotalAmount = amount + paneltyAmount;
                            inquiryResponse.fees = inquiryResponse.TotalAmount == 0 ? 0 : decimal.Parse(DamenServiceCharge(DamenServID, inquiryResponse.TotalAmount.ToString()));
                            inquiryResponse.asyncReqyestId = responseDto.result != null ? responseDto.result.inquire_id : "";
                            inquiryResponse.Invoices = invoiceList;
                            inquiryResponse.extraBillingAcctKey2 = installmentNumber;
                            inquiryResponse.Description = GenerateDescription(userServiceData);
                        }
                    }
                    else
                    {
                        inquiryResponse.Code = (int)response.StatusCode;
                        inquiryResponse.Message = "Error retrieving data";
                    }
                }
            }
            catch (Exception ex)
            {
                inquiryResponse.Message = ex.Message;
            }
            return inquiryResponse;
        }
        private decimal GetDecimalValue(Dictionary<string, string> data, string[] keys)
        {
            foreach (var key in keys)
            {
                string upperKey = key.ToUpper();
                foreach (var entry in data)
                {
                    if (entry.Key.ToUpper() == upperKey)
                    {
                        decimal result;
                        if (decimal.TryParse(entry.Value, out result))
                        {
                            return result;
                        }
                    }
                }
            }
            return 0;
        }

        private string GenerateDescription(Dictionary<string, string> userServiceData)
        {
            if (userServiceData == null || userServiceData.Count == 0)
                return "بيانات غير متوفرة";

            var descriptions = new List<string>();
            var fieldTranslations = new Dictionary<string, string>
    {
        { "clientName", "اسم العميل" },
        { "client_name", "اسم العميل" },
        { "installment_amount" , "المبلغ المستحق"},
        { "installment_number", "رقم الدفعة" },
        {"total_amount","المبلغ المستحق" },
        { "remaining_no_installments","الاقساط المتبقية"},
        { "remaining_amount_of_loan","المبلغ المتبقي"},
        { "client_id","رقم العميل"},
        { "NationalID", "الرقم القومي" },
        { "dueDate", "تاريخ الاستحقاق" },
        { "amount", "المبلغ المستحق" },
        { "paneltyAmount", "غرامات تأخير" },
        { "dueInstallmentAmount", "القيمة المستحقة" },
        { "dueInstallmentDate", "تاريخ القسط" },
        { "penaltyAmount", "مبلغ الغرامة" },
        { "outstandingAmount", "المبلغ المستحق الإجمالي" },
        { "paidAmount", "المبلغ المدفوع" },
        { "maxPayAmount", "أقصى مبلغ يمكن دفعه" },
        { "minPayAmount", "أقل مبلغ يمكن دفعه" } , { "CLIENTNAME", "اسم العميل" },
        { "NATIONALID", "الرقم القومي" },
        { "DUEDATE", "تاريخ الاستحقاق" },
        { "PELANETIES", "غرامات التأخير" },
        { "NEXTMONTHLYDUEDATE", "تاريخ القسط الشهري القادم" },
        { "CUSTOMERDUEAMOUNT", "المبلغ المستحق" },
        { "TOTALOUTSTANDING", "إجمالي المبلغ المستحق" },
        { "PAIDAMOUNT", "المبلغ المدفوع" },
        { "NUMBEROFREMAININGINSTALLMENTS", "عدد الأقساط المتبقية" },
        { "NEXTMONTHLYDUEINSTALLMENT", "القسط الشهري القادم" },
        { "PRIMIUM_NO", "رقم الدفعة" }
    };


            foreach (var entry in userServiceData)
            {
                if (fieldTranslations.ContainsKey(entry.Key))
                {
                    descriptions.Add($"{fieldTranslations[entry.Key]}: {entry.Value}");
                }
            }

            return string.Join("\n", descriptions);
        }
        private InquiryResponse DamenInquiryResponse(UserData LoginedUser, int ServiceID, InquiryRequest Model)
        {
            string resultstr = String.Empty;
            int DamenServID = serviceMapping.ContainsKey(ServiceID) ? serviceMapping[ServiceID] : 0;
            string requestName;
            if (!serviceInqRequestNames.TryGetValue(ServiceID, out requestName))
            {
                requestName = "Unknown";
            }
            string FiledName;
            if (!serviceFiledsNames.TryGetValue(ServiceID, out FiledName))
            {
                FiledName = "Unknown";
            }
            string InqrequestName = requestName;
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

                DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                try
                {
                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));
                    L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.Data), ProviderServiceRequestID, 1);
                    L.Exeucte();
                    if (Model.BillingAccount == "")
                    {
                        Model.BillingAccount = Model.NationalId;

                    }
                    IR = DamenInquiry(ProviderServiceRequestID, Model.BillingAccount, DamenServID, InqrequestName, FiledName);
                    ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, IR.Brn, ServiceID, int.Parse(LoginedUser.UserId));
                    IR.NationalId = Model.NationalId;
                    L = new Logging(JsonConvert.SerializeObject(IR), IR.Brn, 4);
                    L.Exeucte();
                    // Extract custom properties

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
            IR.Code = IR.Code != null && IR.Code != 0 ? IR.Code : int.Parse(DtMsg.Rows[0][0].ToString());
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();
            L = new Logging(JsonConvert.SerializeObject(IR), ProviderServiceRequestID, 2);
            L.Exeucte();
            return IR;
        }
        private SIPayRes DamenPaymentResponse(UserData LoginedUser, int ServiceID, PaymentRequest Model)
        {
            string resultstr = String.Empty;
            int DamenServID = serviceMapping.ContainsKey(ServiceID) ? serviceMapping[ServiceID] : 0;
            string requestName;
            if (!servicePayRequestNames.TryGetValue(ServiceID, out requestName))
            {
                requestName = "Unknown";
            }
            string FiledName;
            if (!serviceFiledsNames.TryGetValue(ServiceID, out FiledName))
            {
                FiledName = "Unknown";
            }

            SIPayRes SPR = new SIPayRes();
            SIPayRes paymentResponse = new SIPayRes();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0;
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
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        //else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        //else
                        //{
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                        string ProviderResponse = DB_Log.GetLog(Model.Brn, 4);
                        var inquiryResponse = new JavaScriptSerializer().Deserialize<InquiryResponse>(ProviderResponse);
                        if (string.IsNullOrEmpty(Model.BillingAccount))
                        {
                            Model.BillingAccount = inquiryResponse.BillingAccount;
                        }
                        if (string.IsNullOrEmpty(Model.BillingAccount))
                        {
                            Model.BillingAccount = inquiryResponse.NationalId;
                        }
                        Fees = decimal.Parse(DamenServiceCharge(DamenServID, Model.Amount.ToString()));
                        TotalAmount = Model.Amount + Fees;

                        if (TotalAmount <= cBalance)
                        {
                            ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                            Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                            int valid_time = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                                            "valid_time_gap2", Model.BillingAccount));

                            if (valid_time == 0)
                            {
                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);
                                var userServiceData = new Dictionary<string, string>
{
    { FiledName, Model.BillingAccount ?? "" },
    { "amount", Model.Amount.ToString() ?? "0" },
    { "service_charge", Fees.ToString() ?? "0" }
};

                                if (ServiceID == 997)
                                {
                                    userServiceData.Add("installment_number", inquiryResponse.extraBillingAcctKey2 ?? "");
                                    userServiceData.Add("installment_amount", inquiryResponse.TotalAmount.ToString() ?? "0");
                                }
                                else if (ServiceID == 911)
                                {
                                    userServiceData.Add("installment_number", inquiryResponse.extraBillingAcctKey2 ?? "");
                                }
                                paymentResponse = DamenPayment(NewRequestId.ToString(), Model.BillingAccount, Model.Amount.ToString(), Fees.ToString(), int.Parse(D.NameAr), inquiryResponse.asyncReqyestId, DamenServID, requestName, userServiceData);
                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, Model.BillingAccount);
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {

                                    SPR.Description = inquiryResponse.Description + " برقم دفع" + paymentResponse.Description; //inquiryResponse.Description;
                                    SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
                                    DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                    DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                    DB_Request.UpdateRequestStatus(2, NewRequestId);
                                    invoiceDetails = paymentResponse.Description;
                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[ABA_SendMagic]", Model.BillingAccount, Model.Amount.ToString(), Fees, 1, UserId, Model.BillingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId));
                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, Model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                    Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Model.Amount);
                                    commission.Exeucte();
                                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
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
                        //}
                        //}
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
            SPR.ProviderFooter = "Powered BY Damen";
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
        private SIPayRes DamenPayment(string request_id, string Billing_Account, string InvoiceTotal, string serviceCharge, int serviceID, string inqID, int DamenServID, string paymentrequestName, Dictionary<string, string> userServiceData) // تعديل هنا
        {
            string baseAddress = "http://45.240.88.121:8900/api/Damen/PaymentGeneric";
            SIPayRes payRes = new SIPayRes();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                var requestBody = new PamentGenericDTO.DamenPaymentRequestRootDTO
                {
                    ser_id = DamenServID.ToString(),
                    request_type = "P",
                    request_name = paymentrequestName,
                    inquire_id = inqID,
                    entity_transaction_id = request_id,
                    serviceDataFileds = userServiceData
                };

                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(180000);

                    var jsonRequest = JsonConvert.SerializeObject(requestBody);
                    var jsonContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = httpClient.PostAsync(baseAddress, jsonContent).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        string responseString = response.Content.ReadAsStringAsync().Result;
                        var log_in = JsonConvert.DeserializeObject<PamentGenericDTO.DamenPaymentResponseRootDTO>(responseString);

                        payRes = new SIPayRes()
                        {
                            ProviderTransactionID = log_in.result?.formatedReferance_id,
                            TransactionId = log_in.result?.formatedReferance_id,
                            Code = log_in.status?.level == "0" ? "200" : log_in.status?.code,
                            Message = log_in.status?.msg.UserMessageAr,
                            AddedTime = DateTime.Now.ToString(),
                            TotalWithAddedMoney = (double.Parse(serviceCharge) + double.Parse(InvoiceTotal)).ToString(),
                            AddedMoney = serviceCharge.ToString(),
                            Description = Billing_Account
                        };
                    }
                    else
                    {
                        payRes.Code = response.StatusCode.ToString();
                        payRes.Message = "Error processing payment request";
                    }
                }
            }
            catch (Exception ex)
            {
                payRes.Code = "500";
                payRes.Message = $"Exception: {ex.Message}";
            }
            return payRes;
        }
        public string DamenServiceCharge(int servid, string amount)
        {
            string fees = "";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://45.240.88.121:8900/api/Damen/GetServiceCharge?servid={0}&amount={1}", servid, amount);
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
                    fees = new JavaScriptSerializer().Deserialize<string>(response);
                }
            }
            // Create the object to be sent in the POST body
            catch (Exception ex)
            {
                // Handle error (optional)
                throw new Exception("Request failed with status: " + ex.ToString());
            }
            return fees;
        }

        #endregion
        public FeesResponse CustomFeesFor_Common(FeesRequest Model, int userid)
        {
            FeesResponse feesResponse = null;
            try
            {
                decimal percentageFee = Model.Amount * 0.0089m;
                decimal fees = Math.Min(percentageFee, 250);
                var datalist = new List<data>();
                var data = new data() { key = "تكلفه الخدمه", name = null, value = fees.ToString() };
                datalist.Add(data);
                feesResponse = new FeesResponse()
                {
                    Code = 200,
                    Message = "عمليه ناجحه",
                    TotalAmount = Model.Amount + fees,
                    Amount = Model.Amount,
                    Data = datalist,
                    Fees = fees,
                    Brn = Model.Brn
                };

            }
            catch (System.Exception e)
            {
                feesResponse = new FeesResponse()
                {
                    Code = -1,
                    Message = "حدث خطأ: " + e.Message
                };
            }
            return feesResponse;
        }
    }
}
////****////