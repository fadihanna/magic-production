using MomknServices.Classes;
using MomknServices.Classes.DAO;
using MomknServices.ClientAPIs;
using MomknServices.Constants;
using MomknServices.DBLayer;
using MomknServices.IntegerationLayer;
using MomknServices.Models;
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

            if (ServiceID == 579)
                return I = WEMobileInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 513 || ServiceID == 514 || ServiceID == 990 || ServiceID == 646 || ServiceID == 504)
                return I = KhalesInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 915 || ServiceID == 916 || ServiceID == 918
                || D.ServiceID == 115 || ServiceID == 513 || ServiceID == 514 || ServiceID == 920 || ServiceID == 921)
                return I = Efinance_CommonInquiry(LoginedUser, Model, ServiceID);
            else if (ServiceID == 593 || ServiceID == 919 || ServiceID == 915 || ServiceID == 916 || ServiceID == 918 || D.ServiceID == 120 || D.ServiceID == 87 || ServiceID == 596 || ServiceID == 597 || ServiceID == 598 || ServiceID == 599)
                return I = ZahaInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 638)
                return I = WEMobileInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 976 || ServiceID == 985 || ServiceID == 986 || ServiceID == 987 
                || ServiceID == 988 || ServiceID == 989 || ServiceID == 970 || ServiceID == 991 || ServiceID == 992 || ServiceID == 994 || ServiceID == 995)
                return I = Fawry_CommonInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 911 || ServiceID == 912 || ServiceID == 508)
                return I = MasaryInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 777 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 || ServiceID == 906 || ServiceID == 907 || ServiceID == 908
                || ServiceID == 910 || ServiceID == 966 || ServiceID == 967 || ServiceID == 968
                || ServiceID == 969 || ServiceID == 970 || ServiceID == 385)
                return I = ABAInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 644)
                return I = InsuranceInquiryMomkn(LoginedUser, ServiceID, Model);
            else if (isCenterAClassInsrance && ServiceID == 786)
                return I = CustomInsuranceInquiryMomkn(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 646 || ServiceID == 909)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                return I = CustomInsuranceInquiry(LoginedUser, ServiceID, Model);
            else if (ServiceID == 762 || ServiceID == 774 || ServiceID == 767)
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
            else if (ServiceID == 513 || ServiceID == 514 || ServiceID == 990 || ServiceID == 646)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
            {
                //F = GetFees(Model, ServiceID);
                F = KhalesFees_IN(Model, D.ServiceID, int.Parse(LoginedUser.UserId));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            else if (ServiceID == 644)
            {
                F = InquireFees(Model, ServiceID);
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            //if (ServiceID == 784 || ServiceID == 786 || ServiceID == 644)
            else if ((D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 646 || ServiceID == 909) && ServiceID != 558 && ServiceID != 557)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
            {
                //F = GetFees(Model, ServiceID);
                F = EfinanaceFees_IN(Model, D.ServiceID, int.Parse(LoginedUser.UserId));
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Model.Language);
            }
            else if (ServiceID == 915 || D.ServiceID == 115 || ServiceID == 513 || ServiceID == 514 || ServiceID == 920 || ServiceID == 921 || ServiceID == 646)
            {
                F = EfinanaceFees_Common(Model, D.ServiceID, int.Parse(LoginedUser.UserId));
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
            else if (ServiceID == 777 || ServiceID == 966 || ServiceID == 967 || ServiceID == 968 || ServiceID == 969 || ServiceID == 970 || ServiceID == 385)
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
            else if (ServiceID == 976 || ServiceID == 985 || ServiceID == 986 || ServiceID == 987
                || ServiceID == 988 || ServiceID == 989 || ServiceID == 970 || ServiceID == 991 || ServiceID == 992 || ServiceID == 994 || ServiceID == 995)
            {
                F = FawryFees_Common(Model, ServiceID, UserId);
            }
            else if (ServiceID == 911 || ServiceID == 912 || ServiceID == 508)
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

            if (ServiceID == 638)
                return Response = WEMobilePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 513 || ServiceID == 514 || ServiceID == 990 || ServiceID == 646 || ServiceID == 504)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                return Response = KhalesPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 976 || ServiceID == 985 || ServiceID == 986 || ServiceID == 987 
                || ServiceID == 988 || ServiceID == 989 || ServiceID == 970 || ServiceID == 991 || ServiceID == 992 || ServiceID == 994 || ServiceID == 995)
                return Response = FawryPayment_Common(LoginedUser, ServiceID, Model);
            else if (ServiceID == 911 || ServiceID == 912 || ServiceID == 508)
                return Response = MasaryPaymentResponse(LoginedUser, ServiceID, Model);
            else if (ServiceID == 777 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904
                || ServiceID == 905 || ServiceID == 906 || ServiceID == 907 || ServiceID == 908
                || ServiceID == 910 || ServiceID == 966 || ServiceID == 967 || ServiceID == 968
                || ServiceID == 969 || ServiceID == 970 || ServiceID == 385)
                return Response = BeePaymentResponse(LoginedUser, ServiceID, Model);
            else if (ServiceID == 762 || ServiceID == 774 || ServiceID == 767)
                return Response = CustomInstallmentsPayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 915 || ServiceID == 920 || ServiceID == 921)
                return Response = EfinanceCommonPayment(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 115)
                return Response = CairoChamberPayment(LoginedUser, ServiceID, Model);
            else if (isCenterAClassInsrance && ServiceID == 786)
                return Response = CustomInsurancePaymentMomkn(LoginedUser, ServiceID, Model);
            else if (ServiceID == 644)
                return Response = InsurancePaymentMomkn(LoginedUser, ServiceID, Model);
            else if (D.ServiceID == 72 || ServiceID == 651 || ServiceID == 775 || ServiceID == 778 || ServiceID == 646 || ServiceID == 909 || ServiceID == 915)     //else if (ServiceID == 786 || ServiceID == 784 || ServiceID == 644)
                return Response = CustomInsurancePayment(LoginedUser, ServiceID, Model);
            else if (ServiceID == 450 || ServiceID == 651)
                return Response = CustomOnLinePayment(LoginedUser, ServiceID, Model);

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

        public InquiryResponse Fawry_CommonInquiry(UserData LoginedUser, int ServiceID, InquiryRequest model)
        {
            string inputParameter = string.Empty;
            string inputParameter2 = string.Empty;
            if (ServiceID == 986 || ServiceID == 991)//Tanmya
            {
                model.BillingAccount = model.NationalId;
                inputParameter = model.BillingAccount;
            }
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

            var log_in = new InquiryResponse();


            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", DS.OldServiceId, CenterID);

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
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));

                        log_in = FawryCommonInquiry_API(requestID, D.NameAr, inputParameter, inputParameter2, LoginedUser, model /*, model.MobileNumber*/);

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


                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, model.BillingAccount, model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(model.Amount.ToString()), model.BillingAccount, LoginedUser.ChannelIdentifier);

                                string paymentId = NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");

                                paymentResponse = FawryCommonPayment_API(int.Parse(D.OldDenominationID), model, PaymentrequestID, Fees.ToString(), model.Amount.ToString(), NewRequestId, LoginedUser.ChannelIdentifier, /*mobile,*/paymentId);

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertCallBackWE", NewRequestId, D.ID, model.BillingAccount);

                                //Logging Provider Response
                                L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                L.Exeucte();

                                if (paymentResponse.Code == "200")
                                {
                                    if (!string.IsNullOrEmpty(paymentResponse.TransactionId))
                                    {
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

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "EfinancePayment_sendMagic", LoginedUser.AccountID, TotalAmount, UserId, model.BillingAccount, DS.OldServiceId, TotalAmount, Fees, string.Empty, paymentResponse.Description, paymentResponse.TransactionId).ToString());

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, model.Amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, model.Amount);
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
                            var feesModel = InquireFees(feesRequest, ServiceID);// GetServicesFees(ServiceID, Model.Amount.ToString());
                            Fees = feesModel.Fees;
                            TotalAmount = Model.Amount + Fees;

                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, Model.BillingAccount, Model.Brn, D.ID, int.Parse(LoginedUser.UserId));
                                Model.BillingAccount = DB_ProviderServiceRequest.GetProviderServiceRequestBillingAccountMagic(ProviderServiceRequestID, int.Parse(LoginedUser.UserId), D.ID);

                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

                                NewRequestId = DB_Request.AddRequest(Model.HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(Model.Amount.ToString()), Model.BillingAccount, LoginedUser.ChannelIdentifier);

                                paymentResponse = InsurancePayment(Model, ServiceID.ToString());//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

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
            if (ServiceID == 966 || ServiceID == 967 || ServiceID == 968 || ServiceID == 969 || ServiceID == 970)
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
            StringBuilder sb = new StringBuilder();
            var filePath = @"C:\DB\masary.txt";
            sb.Append(Environment.NewLine + " Anonymous>>> " + ServiceID + " User>>> " + LoginedUser.AccountID + " Billing Account " + Model.BillingAccount + " " + Model.NationalId);
            File.AppendAllText(filePath, sb.ToString());
            sb.Clear();

            string inputParameter = Model.BillingAccount;
            string inputParameter2 = ServiceID == 508 ? string.Empty : "0128" + GetData.GenerateRandomNumeric(7);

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
                        else if (Model.Brn != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, Model.Brn, 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Model.Language);
                        else
                        {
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
                                L = new Logging("BillingAccount : " + Model.BillingAccount + "-DenominationID:" + D.ID + "-TotalAmount:" + Model.Amount + "-HostTransactionId:" + Model.HostTransactionId, ProviderServiceRequestID, 1);
                                L.Exeucte();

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
                            
                            if (ServiceID == 777 || ServiceID == 910 || ServiceID == 901 || ServiceID == 902 || ServiceID == 903 || ServiceID == 904 || ServiceID == 905 || ServiceID == 906 || ServiceID == 907)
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

                                string requestId = NewRequestId + DateTime.Now.ToString("MMddyyyy");

                                paymentResponse = EfinanceCommonPayment_API(int.Parse(D.OldDenominationID), Model, requestId, Fees.ToString(), NewRequestId);//new JavaScriptSerializer().Deserialize<SIPayRes>("{\n    \"TransactionId\": \"11509361\",\n    \"Invoice_num\": \"13799861\",\n    \"Code\": \"200\",\n    \"عمليه ناجحه\": \"Message \",\n    \"AddedTime\": \"03/07/2022 06:03:34 PM\",\n    \"BalanceNow\": \"122716.085\",\n    \"TotalWithAddedMoney\": \"1333\",\n    \"Total_Amount\": \"13\",\n    \"AddedMoney\": \"10\",\n    \"ProviderTransactionID\": \"12120574\",\n    \"Data\": []\n  }");// 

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
                                feesModel = EfinanaceFees_IN(feesRequest, ServiceID, UserId);// GetServicesFees(ServiceID, Model.Amount.ToString());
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
        private InquiryResponse KhalesInquiry_IN(int ServiceID, InquiryRequest Model, string requestId, string serviceType)
        {
            InquiryResponse inquiryResponse = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8904/Enquiry");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                string request = @"<EFBPS><SignonRq><ClientDt>2023-08-13T10:52:07.024</ClientDt><LanguagePref>ar-eg</LanguagePref><SignonProfile><Sender>0057</Sender><Receiver>" +
                                "EPAY</Receiver><MsgCode>RBINQRQ</MsgCode></SignonProfile></SignonRq><BankSvcRq>" +
                                "<RqUID>" + requestId + "</RqUID><BillInqRq><BankId>1057</BankId><AccessChannel>POS</AccessChannel><AccountId>" +
                                "<BillingAcct>" + Model.BillingAccount + "</BillingAcct><BillerId>" + ServiceID + "</BillerId></AccountId>" +
                                "<ServiceType>" + serviceType + "</ServiceType></BillInqRq></BankSvcRq></EFBPS>";
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = request;
                    streamWriter.Write(json_new);
                }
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
                string BaseAddress = string.Format("http://localhost:8904/Fees");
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
                    string json_new = request;
                    streamWriter.Write(json_new);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();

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
                string BaseAddress = string.Format("http://localhost:8904/Payment");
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

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json_new = body;
                    streamWriter.Write(json_new);
                }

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
                string BaseAddress = string.Format("http://localhost:8100/api/Efinance/PostPaidPayment?RequestID=" + request + "&EPayBillRecID=" + epayBillRec + "&Sequence=" + sequence + "&PmtID=" + requestId + "&BillNumber=" + billNumber + "&PmtRefInfo=" + pmtRefInfo + "&PayAmt=" + originalAmount + "&FeesAmt=" + fees + "&BillingAcct=" + billingAcct + "&BillerID=" + ServiceID, "&Sequence=" + sequence);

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

        private SIPayRes InsurancePayment(PaymentRequest paymentRequest, string serviceId)
        {
            SIPayRes paymentResponse = new SIPayRes();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format(@"http://localhost:8100/api/MomkenCo/Payment?serviceId={0}", 916);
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
                    //StringBuilder sb = new StringBuilder();
                    //var filePath = @"C:\DB\insurance2.txt";
                    //sb.Append(Environment.NewLine + " Request Payment>>> " + new JavaScriptSerializer().Serialize(paymentRequest));
                    //sb.Append(Environment.NewLine + " Response Payment>>> " + response);
                    //File.AppendAllText(filePath, sb.ToString());
                    //sb.Clear();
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
        private InquiryResponse InsuranceInquiry(int ServiceID, InquiryRequest Model)
        {
            InquiryResponse inquiryResponse = new InquiryResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/MomkenCo/Inquiry?serviceID={0}", 916);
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
        private FeesResponse InquireFees(FeesRequest Model, int ServiceID)
        {
            FeesResponse feesModel = new FeesResponse();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string BaseAddress = string.Format("http://localhost:8100/api/MomkenCo/Fees?serviceId={0}", 916);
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

        ///////////////////////////////////////////***Fawry***///////////////////////////////////////////////
        private InquiryResponse FawryCommonInquiry_API(string requestId, string billerTypeCode, string billingAccount, string extraBillingAcct, UserData LoginedUser, InquiryRequest Model /*string mobileNumber*/)
        {

            var inquiryResponse = new InquiryResponse();

            string response = "";

            try
            {
                string URLAddress = string.Format("http://localhost:8100/api/Fawry/FawryCSPInquiry");

                ServicePointManager.ServerCertificateValidationCallback = new
                RemoteCertificateValidationCallback
                (
                   delegate { return true; }
                );
                var httpRequest = (HttpWebRequest)WebRequest.Create(URLAddress);
                httpRequest.ContentType = "application/json";

                httpRequest.Method = "POST";
                httpRequest.Timeout = 120000;
                HttpStatusCode statusCode;

                var fawryCSPInquiryRequestInput = new FawryCSPInquiryRequestInput()
                {
                    requestId = requestId,
                    billingAcct = billingAccount,
                    billertypeCode = billerTypeCode,
                    extraBillingAcct = extraBillingAcct
                };

                if (string.IsNullOrEmpty(extraBillingAcct))
                {
                    fawryCSPInquiryRequestInput.extraBillingAcct = "";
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
                            //billerTypeCode 7160 Halan service custom customername
                            if (billerTypeCode != "7160" && !string.IsNullOrEmpty(fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault().BillInfo.ExtraBillInfo))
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
                            var extraBillingAcctKey = fawryRes.Response.PresSvcRs.BillInqRs.BillRec[0]?.ExtraBillingAcctKeys?.ExtraBillingAcctKey[0]?.Value?.ToString() ?? "";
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
                                billerTypeCode = billerTypeCode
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

            try
            {
                var inquiryResponseString = DB_Log.GetLog(Model.Brn, ((int)LogTypeID.ClientResponseInquire));
                var fawryInquiryResponse = JsonConvert.DeserializeObject<MomknServices.Models.InquiryResponse>(inquiryResponseString);
                var billingAcct = fawryInquiryResponse.BillingAccount.ToString();
                var pmtRefInfo = fawryInquiryResponse.pmtrefInfo.ToString();
                var billTypeCode = fawryInquiryResponse.billerTypeCode.ToString();
                var asyncRequestId = fawryInquiryResponse.asyncReqyestId.ToString();
                var extraBillingAcctKey = fawryInquiryResponse?.extraBillingAcctKey?.ToString() ?? "";
                var customerName = fawryInquiryResponse.Data.FirstOrDefault().value.ToString();

                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
                var PaymentURLAddress = string.Format("http://localhost:8100/api/Fawry/FawryCSPPayment");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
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
                            Description = customerName.ToString(),
                            Message = "عمليه ناجحه",
                            ProviderPaymentID = paymentId,
                            ProviderTransactionID = paymentId,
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

                L = new Logging(JsonConvert.SerializeObject(payResponse), ProviderServiceRequestID, ((int)LogTypeID.ClientResponsePayment));
                L.Exeucte();
            }
            catch (System.Exception ex)
            {
            }
            return payResponse;
        }

        ///////////////////////////////////////////***Fawry***///////////////////////////////////////////////
    }
}
////****