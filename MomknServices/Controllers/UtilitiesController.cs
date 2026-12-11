using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.Models;
using MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryRequestDTO;
using Newtonsoft.Json;

namespace MomknServices.Controllers
{
    /// <summary>
    /// Controller شامل وموحد لجميع خدمات المرافق العامة (Utilities):
    /// 1. الكهرباء (Electricity - ServId: 140)
    /// 2. المياه (Water - ServId: 204)
    /// 3. الغاز (Gas: Petrotrade 179, Taqa 450, NatGas 651, Overseas 1419)
    ///
    /// يوحد السيناريو بالكامل في 4 نقاط نهاية قياسية:
    /// GetServices -> Inquiry -> Fees -> Payment
    /// مع التوجيه الديناميكي (Dynamic Dispatch Table) دون استدعاء كائنات Controllers أخرى.
    /// </summary>
    [Tokenization]
    public class UtilitiesController : ApiController
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        private static readonly string GatewayBaseUrl = "http://45.240.88.121:8900";
        private static readonly string LocalBeeUrl = "http://localhost:8100";
        private static readonly string LocalEfinanceUrl = "http://localhost:8200";

        private const int ElectricityParentServId = 140;
        private const int WaterParentServId = 204;
        private const int PetrotradeServiceId = 179;
        private const int TaqaServiceId = 450;
        private const int NatGasServiceId = 651;
        private const int OverseasServiceId = 1419;

        #region Internal Context & Dispatch Delegates

        private class UtilityServiceConfig
        {
            public int ServiceId { get; set; }
            public int ParentServiceId { get; set; }
            public UtilityCategory Category { get; set; }
            public string ServiceName { get; set; }
            public string ProviderName { get; set; }
            public string ProviderFooter { get; set; }
            public bool IsGasFixedService { get; set; }
            public bool SupportsAddReading { get; set; }
        }

        private class UtilityInquiryContext
        {
            public UtilityServiceConfig Config;
            public UtilityInquiryRequest Request;
            public UserData User;
            public Denomination Denomination;
            public DenominationServiceProvider Provider;
            public int DenominationId;
            public string BillingAccount;
            public string MobileNo;
            public string Language;
            public int RequestLogId;
            public int ProviderRequestId;
        }

        private class UtilityPaymentContext
        {
            public UtilityServiceConfig Config;
            public UtilityPaymentRequest Request;
            public UserData User;
            public Denomination Denomination;
            public DenominationServiceProvider Provider;
            public int DenominationId;
            public string BillingAccount;
            public decimal Amount;
            public decimal Fees;
            public decimal TotalAmount;
            public int Brn;
            public int NewRequestId;
            public int ProviderRequestId;
            public string Language;
        }

        private delegate UtilityInquiryResponse UtilityInquiryHandler(UtilityInquiryContext ctx);
        private delegate UtilityPaymentResponse UtilityPaymentHandler(UtilityPaymentContext ctx);

        private static readonly Dictionary<int, UtilityServiceConfig> GasRegistry = InitGasRegistry();
        private static readonly Dictionary<UtilityCategory, UtilityInquiryHandler> CategoryInquiryDispatch = InitCategoryInquiryDispatch();
        private static readonly Dictionary<UtilityCategory, UtilityPaymentHandler> CategoryPaymentDispatch = InitCategoryPaymentDispatch();

        private static Dictionary<int, UtilityServiceConfig> InitGasRegistry()
        {
            return new Dictionary<int, UtilityServiceConfig>
            {
                [PetrotradeServiceId] = new UtilityServiceConfig
                {
                    ServiceId = PetrotradeServiceId,
                    ParentServiceId = PetrotradeServiceId,
                    Category = UtilityCategory.Gas,
                    ServiceName = "فواتير غاز بتروتريد - Petrotrade",
                    ProviderName = "Petrotrade",
                    ProviderFooter = "شركة الخدمات التجارية البترولية - بتروتريد",
                    IsGasFixedService = true,
                    SupportsAddReading = false
                },
                [TaqaServiceId] = new UtilityServiceConfig
                {
                    ServiceId = TaqaServiceId,
                    ParentServiceId = TaqaServiceId,
                    Category = UtilityCategory.Gas,
                    ServiceName = "فواتير غاز طاقة - TAQA Gas",
                    ProviderName = "TAQA",
                    ProviderFooter = "شركة طاقة للغاز",
                    IsGasFixedService = true,
                    SupportsAddReading = true
                },
                [NatGasServiceId] = new UtilityServiceConfig
                {
                    ServiceId = NatGasServiceId,
                    ParentServiceId = 217,
                    Category = UtilityCategory.Gas,
                    ServiceName = "فواتير الغاز الطبيعي - NatGas",
                    ProviderName = "NatGas",
                    ProviderFooter = "الشركة الوطنية للغاز - ناتجاس",
                    IsGasFixedService = true,
                    SupportsAddReading = true
                },
                [OverseasServiceId] = new UtilityServiceConfig
                {
                    ServiceId = OverseasServiceId,
                    ParentServiceId = OverseasServiceId,
                    Category = UtilityCategory.Gas,
                    ServiceName = "فواتير غاز أوفرسيز - Overseas Gas",
                    ProviderName = "Overseas",
                    ProviderFooter = "شركة أوفرسيز للغاز",
                    IsGasFixedService = true,
                    SupportsAddReading = true
                }
            };
        }

        private static Dictionary<UtilityCategory, UtilityInquiryHandler> InitCategoryInquiryDispatch()
        {
            return new Dictionary<UtilityCategory, UtilityInquiryHandler>
            {
                [UtilityCategory.Electricity] = ExecuteElectricityInquiry,
                [UtilityCategory.Water] = ExecuteWaterInquiry,
                [UtilityCategory.Gas] = ExecuteGasInquiry
            };
        }

        private static Dictionary<UtilityCategory, UtilityPaymentHandler> InitCategoryPaymentDispatch()
        {
            return new Dictionary<UtilityCategory, UtilityPaymentHandler>
            {
                [UtilityCategory.Electricity] = ExecuteElectricityPayment,
                [UtilityCategory.Water] = ExecuteWaterPayment,
                [UtilityCategory.Gas] = ExecuteGasPayment
            };
        }

        #endregion

        #region 1. GetServices (قائمة شركات الكهرباء والمياه والغاز)

        [HttpGet]
        [HttpPost]
        [Tokenization]
        [Route("api/utilities/services")]
        public UtilityServicesResponse GetServices(string category = "all", int servId = 0, string language = "ar")
        {
            var response = new UtilityServicesResponse
            {
                Category = string.IsNullOrEmpty(category) ? "all" : category.ToLowerInvariant()
            };

            string lang = string.IsNullOrEmpty(language) ? "ar" : language;
            UtilityCategory parsedCategory = ParseCategory(category);

            try
            {
                if (parsedCategory == UtilityCategory.Electricity || parsedCategory == UtilityCategory.Unknown)
                {
                    LoadElectricityServices(response.Services);
                }

                if (parsedCategory == UtilityCategory.Water || parsedCategory == UtilityCategory.Unknown)
                {
                    int waterServId = servId > 0 ? servId : WaterParentServId;
                    LoadWaterServices(response.Services, waterServId);
                }

                if (parsedCategory == UtilityCategory.Gas || parsedCategory == UtilityCategory.Unknown)
                {
                    LoadGasServices(response.Services);
                }

                DataTable dtMsg = response.Services.Count > 0
                    ? DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, lang)
                    : DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, lang);

                response.Code = dtMsg.Rows[0][0].ToString();
                response.Message = dtMsg.Rows[0][1].ToString();
            }
            catch (Exception)
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, lang);
                response.Code = dtMsg.Rows[0][0].ToString();
                response.Message = dtMsg.Rows[0][1].ToString();
            }

            return response;
        }

        private static void LoadElectricityServices(List<UtilityServiceItem> target)
        {
            DataSet ds = DB.ExecuteDataset(ConnectionString, CommandType.Text,
                "SELECT * FROM Efinance_Services WHERE ID BETWEEN 1 AND 9 AND active = 1");

            if (ds == null || ds.Tables.Count == 0)
                return;

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                target.Add(new UtilityServiceItem
                {
                    Name = row["Service_Name"].ToString(),
                    Value_money = "0",
                    Deduct = "0",
                    Service_ID = row["service_id"].ToString(),
                    Provider = row["Provider_ID"].ToString(),
                    Biller_Id = row["Biller_Id"].ToString(),
                    Status_code = "200",
                    Status_message = "success",
                    Category = "electricity",
                    ParentServiceId = ElectricityParentServId,
                    SupportsFeesStep = true,
                    SupportsPartialBills = true,
                    SupportsAddReading = false
                });
            }
        }

        private static void LoadWaterServices(List<UtilityServiceItem> target, int waterServId)
        {
            DataSet ds = DB.ExecuteDataset(ConnectionString, CommandType.Text,
                "SELECT * FROM Efinance_Services WHERE (BillActive = 1 OR CardChargeActive = 1) AND ServId = @ServId",
                new SqlParameter("@ServId", waterServId));

            if (ds == null || ds.Tables.Count == 0)
                return;

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                target.Add(new UtilityServiceItem
                {
                    Name = row["Service_Name"].ToString(),
                    Value_money = "0",
                    Deduct = "0",
                    Service_ID = row["service_id"].ToString(),
                    Provider = row["Provider_ID"].ToString(),
                    Biller_Id = row["Biller_Id"].ToString(),
                    Status_code = "200",
                    Status_message = "success",
                    Category = "water",
                    ParentServiceId = waterServId,
                    SupportsFeesStep = true,
                    SupportsPartialBills = true,
                    SupportsAddReading = false
                });
            }
        }

        private static void LoadGasServices(List<UtilityServiceItem> target)
        {
            foreach (var gas in GasRegistry.Values)
            {
                target.Add(new UtilityServiceItem
                {
                    Name = gas.ServiceName,
                    Value_money = "0",
                    Deduct = "0",
                    Service_ID = gas.ServiceId.ToString(),
                    Provider = gas.ProviderName,
                    Biller_Id = gas.ServiceId.ToString(),
                    Status_code = "200",
                    Status_message = "success",
                    Category = "gas",
                    ParentServiceId = gas.ParentServiceId,
                    SupportsFeesStep = true,
                    SupportsPartialBills = false,
                    SupportsAddReading = gas.SupportsAddReading
                });
            }
        }

        #endregion

        #region 2. Inquiry (الاستعلام الموحد للكهرباء والمياه والغاز)

        [HttpPost]
        [HttpGet]
        [Route("api/utilities/inquiry")]
        public UtilityInquiryResponse Inquiry([FromBody] UtilityInquiryRequest model, int serviceId = 0, string category = "", string billingAccount = "", string account_number = "", string registerNo = "", string mobileNo = "", string language = "ar")
        {
            if (model == null)
            {
                model = new UtilityInquiryRequest
                {
                    ServiceId = serviceId > 0 ? serviceId.ToString() : null,
                    Category = category,
                    BillingAccount = !string.IsNullOrEmpty(billingAccount) ? billingAccount : (!string.IsNullOrEmpty(account_number) ? account_number : registerNo),
                    Account_number = account_number,
                    RegisterNo = registerNo,
                    MobileNo = mobileNo,
                    Language = language
                };
            }

            var config = ResolveConfig(serviceId, model.ServiceId, !string.IsNullOrEmpty(model.Category) ? model.Category : category, model.Data);
            if (config == null || config.ServiceId <= 0)
            {
                return new UtilityInquiryResponse
                {
                    Code = -1,
                    Message = "يرجى تحديد معرف الخدمة المطلوب (ServiceId Required)"
                };
            }

            UserData loginUser = new UserData().GetLoginUser(HttpContext.Current.Request);
            string lang = string.IsNullOrEmpty(model.Language) ? "ar" : model.Language;

            string unifiedAccount = FirstNonEmpty(model.BillingAccount, model.Account_number, model.RegisterNo, billingAccount, account_number, registerNo);
            string resolvedMobile = FirstNonEmpty(model.MobileNo, model.Mobile, mobileNo);

            if (string.IsNullOrEmpty(unifiedAccount))
            {
                return new UtilityInquiryResponse
                {
                    Code = -1,
                    Message = "يرجى إدخال رقم العداد أو الحساب بشكل صحيح",
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            // توحيد البادئة لخدمة ناتجاس (651)
            if (config.ServiceId == NatGasServiceId && !unifiedAccount.StartsWith("4-"))
            {
                unifiedAccount = "4-" + unifiedAccount;
            }
            model.BillingAccount = unifiedAccount;

            // التحقق من تفعيل الخدمة
            string inactiveMessage;
            if (!IsServiceActiveForUser(config, loginUser.AccountID, lang, out inactiveMessage))
            {
                return new UtilityInquiryResponse
                {
                    Code = -1,
                    Message = inactiveMessage,
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            int denomId = ResolveDenominationId(config);
            if (denomId == 0)
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, lang);
                return new UtilityInquiryResponse
                {
                    Code = -1,
                    Message = dtMsg.Rows[0][1].ToString(),
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            Denomination D = DB_Denomination.GetDenominationsDetailsPartner(config.ServiceId, 0, "0");
            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetailsCustom(denomId);
            int providerRequestId = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, unifiedAccount, null,
                config.Category == UtilityCategory.Gas ? denomId : config.ServiceId, int.Parse(loginUser.UserId));

            var ctx = new UtilityInquiryContext
            {
                Config = config,
                Request = model,
                User = loginUser,
                Denomination = D,
                Provider = DS,
                DenominationId = denomId,
                BillingAccount = unifiedAccount,
                MobileNo = resolvedMobile,
                Language = lang,
                ProviderRequestId = providerRequestId
            };

            Logging logReq = new Logging(JsonConvert.SerializeObject(loginUser) + "-Category:" + config.Category + "-ServiceId:" + config.ServiceId + "-Account:" + unifiedAccount, providerRequestId, 1);
            logReq.Exeucte();

            try
            {
                UtilityInquiryHandler handler;
                if (!CategoryInquiryDispatch.TryGetValue(config.Category, out handler))
                {
                    return new UtilityInquiryResponse
                    {
                        Code = -1,
                        Message = "تصنيف الخدمة غير مدعوم"
                    };
                }

                UtilityInquiryResponse response = handler(ctx);
                if (response == null)
                {
                    response = new UtilityInquiryResponse
                    {
                        Code = -1,
                        Message = "تعذر الحصول على استجابة من مزود الخدمة"
                    };
                }

                response.ServiceId = config.ServiceId.ToString();
                response.ServiceName = !string.IsNullOrEmpty(response.ServiceName) ? response.ServiceName : config.ServiceName;
                response.Category = config.Category.ToString().ToLowerInvariant();
                response.Provider = !string.IsNullOrEmpty(response.Provider) ? response.Provider : config.ProviderName;
                response.BillingAccount = unifiedAccount;
                response.ProviderFooter = !string.IsNullOrEmpty(response.ProviderFooter) ? response.ProviderFooter : config.ProviderFooter;

                if (response.Code == 200)
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 2, int.Parse(loginUser.UserId));
                }
                else
                {
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 3, int.Parse(loginUser.UserId));
                }

                Logging logRes = new Logging(JsonConvert.SerializeObject(response), providerRequestId, 2);
                logRes.Exeucte();

                return response;
            }
            catch (Exception ex)
            {
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 3, int.Parse(loginUser.UserId));
                Logging logErr = new Logging("Utilities Inquiry Exception: " + ex.Message, providerRequestId, 4);
                logErr.Exeucte();

                return new UtilityInquiryResponse
                {
                    Code = -1,
                    Message = "حدث خطأ أثناء تنفيذ الاستعلام: " + ex.Message,
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }
        }

        #endregion

        #region 3. Fees (حساب الرسوم الموحد للكهرباء والمياه والغاز)

        [HttpPost]
        [HttpGet]
        [Route("api/utilities/fees")]
        public UtilityFeesResponse Fees([FromBody] UtilityFeesRequest model, int serviceId = 0, string category = "", decimal amount = 0, int brn = 0, string billingAccount = "", string language = "ar")
        {
            if (model == null)
            {
                model = new UtilityFeesRequest
                {
                    ServiceId = serviceId > 0 ? serviceId.ToString() : null,
                    Category = category,
                    Amount = amount,
                    Brn = brn,
                    BillingAccount = billingAccount,
                    Language = language
                };
            }

            var config = ResolveConfig(serviceId, model.ServiceId, !string.IsNullOrEmpty(model.Category) ? model.Category : category, model.Data);
            if (config == null || config.ServiceId <= 0)
            {
                return new UtilityFeesResponse
                {
                    Code = -1,
                    Message = "يرجى تحديد معرف الخدمة المطلوب (ServiceId Required)"
                };
            }

            UserData loginUser = new UserData().GetLoginUser(HttpContext.Current.Request);
            string lang = string.IsNullOrEmpty(model.Language) ? "ar" : model.Language;
            int resolvedBrn = model.Brn > 0 ? model.Brn : brn;
            decimal reqAmount = model.Amount > 0 ? model.Amount : amount;

            // إذا كان هناك سجل استعلام في Electricity_log (كهرباء/مياه) أو DB_Log (فوري/غاز)
            string reqIdInq;
            decimal calculatedFees = CalculateUtilityFees(config, resolvedBrn, reqAmount, int.Parse(loginUser.AccountID), out reqIdInq);
            decimal totalAmount = reqAmount + calculatedFees;

            var feesResponse = new UtilityFeesResponse
            {
                Code = 200,
                Message = "عملية ناجحة",
                Amount = reqAmount,
                Fees = calculatedFees,
                TotalAmount = totalAmount,
                Brn = resolvedBrn,
                StringBrn = resolvedBrn.ToString(),
                ServiceId = config.ServiceId.ToString(),
                ServiceName = config.ServiceName,
                Category = config.Category.ToString().ToLowerInvariant(),
                CenterID = loginUser.AccountID,
                StringFees = calculatedFees.ToString(CultureInfo.InvariantCulture),
                StringAmount = reqAmount.ToString(CultureInfo.InvariantCulture),
                StringTotalAmount = totalAmount.ToString(CultureInfo.InvariantCulture),
                StringCode = "200",
                RequestIdInquiry = reqIdInq
            };

            feesResponse.Data.Add(new data { key = "Fees", name = "تكلفة الخدمة", value = calculatedFees.ToString("0.000", CultureInfo.InvariantCulture) });
            return feesResponse;
        }

        #endregion

        #region 4. Payment (الدفع الموحد للكهرباء والمياه والغاز)

        [HttpPost]
        [HttpGet]
        [Route("api/utilities/payment")]
        public UtilityPaymentResponse Payment([FromBody] UtilityPaymentRequest model, int serviceId = 0, string category = "", decimal amount = 0, int brn = 0, string billingAccount = "", string hostTransactionId = "0", string language = "ar")
        {
            if (model == null)
            {
                model = new UtilityPaymentRequest
                {
                    ServiceId = serviceId > 0 ? serviceId.ToString() : null,
                    Category = category,
                    Amount = amount,
                    Brn = brn,
                    BillingAccount = billingAccount,
                    HostTransactionId = hostTransactionId,
                    Language = language
                };
            }

            var config = ResolveConfig(serviceId, model.ServiceId, !string.IsNullOrEmpty(model.Category) ? model.Category : category, model.Data);
            if (config == null || config.ServiceId <= 0)
            {
                return new UtilityPaymentResponse
                {
                    Code = "-1",
                    Message = "يرجى تحديد معرف الخدمة المطلوب (ServiceId Required)"
                };
            }

            UserData loginUser = new UserData().GetLoginUser(HttpContext.Current.Request);
            string lang = string.IsNullOrEmpty(model.Language) ? "ar" : model.Language;

            string unifiedAccount = FirstNonEmpty(model.BillingAccount, model.Account_number, billingAccount);
            if (string.IsNullOrEmpty(unifiedAccount) && model.Brn > 0)
            {
                unifiedAccount = TryGetAccountFromInquiryLog(config, model.Brn);
            }

            if (string.IsNullOrEmpty(unifiedAccount))
            {
                return new UtilityPaymentResponse
                {
                    Code = "-1",
                    Message = "يرجى إدخال رقم العداد أو الحساب بشكل صحيح",
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            if (config.ServiceId == NatGasServiceId && !unifiedAccount.StartsWith("4-"))
            {
                unifiedAccount = "4-" + unifiedAccount;
            }
            model.BillingAccount = unifiedAccount;
            model.Account_number = unifiedAccount;

            // التحقق من الفارق الزمني لتجنب الدفع المكرر
            int validTime = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "ValidTimeGAPByCenterIDAndDenominationId2", unifiedAccount, loginUser.AccountID, config.ServiceId));
            if (validTime != 0)
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, lang);
                return new UtilityPaymentResponse
                {
                    Code = dtMsg.Rows[0][0].ToString(),
                    Message = dtMsg.Rows[0][1].ToString(),
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            int denomId = ResolveDenominationId(config);
            if (denomId == 0)
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, lang);
                return new UtilityPaymentResponse
                {
                    Code = dtMsg.Rows[0][0].ToString(),
                    Message = dtMsg.Rows[0][1].ToString(),
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            decimal payAmount = model.Amount > 0 ? model.Amount : ParseDecimalSafe(model.Default_Amount);
            if (payAmount < 1 && (config.Category == UtilityCategory.Electricity || config.Category == UtilityCategory.Water))
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, lang);
                return new UtilityPaymentResponse
                {
                    Code = dtMsg.Rows[0][0].ToString(),
                    Message = dtMsg.Rows[0][1].ToString(),
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            decimal currentBalance = 0;
            object balObj = DB.ExecuteScalar(ConnectionString, "GetCurrentBalance", loginUser.AccountID);
            if (balObj != null)
                decimal.TryParse(balObj.ToString(), out currentBalance);

            string unusedReqIdInq;
            decimal fees = CalculateUtilityFees(config, model.Brn, payAmount, int.Parse(loginUser.AccountID), out unusedReqIdInq);
            if (fees == 0 && !string.IsNullOrEmpty(model.EFinance_Fees))
                fees = ParseDecimalSafe(model.EFinance_Fees);

            decimal totalAmount = payAmount + fees;

            if (totalAmount > currentBalance)
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, lang);
                return new UtilityPaymentResponse
                {
                    Code = dtMsg.Rows[0][0].ToString(),
                    Message = dtMsg.Rows[0][1].ToString(),
                    Amount = payAmount,
                    Fees = fees,
                    TotalAmount = totalAmount,
                    Total_Amount = totalAmount.ToString(CultureInfo.InvariantCulture),
                    TotalWithAddedMoney = totalAmount.ToString(CultureInfo.InvariantCulture),
                    AddedMoney = fees.ToString(CultureInfo.InvariantCulture),
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }

            Denomination D = DB_Denomination.GetDenominationsDetailsPartner(config.ServiceId, 0, "0");
            DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetailsCustom(denomId);

            int newRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(loginUser.AccountID),
                config.Category == UtilityCategory.Gas ? config.ServiceId : denomId,
                float.Parse(payAmount.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
                unifiedAccount, loginUser.ChannelIdentifier);

            int providerRequestId = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, unifiedAccount, model.Brn,
                config.Category == UtilityCategory.Gas ? denomId : config.ServiceId, int.Parse(loginUser.UserId));

            var ctx = new UtilityPaymentContext
            {
                Config = config,
                Request = model,
                User = loginUser,
                Denomination = D,
                Provider = DS,
                DenominationId = denomId,
                BillingAccount = unifiedAccount,
                Amount = payAmount,
                Fees = fees,
                TotalAmount = totalAmount,
                Brn = model.Brn,
                NewRequestId = newRequestId,
                ProviderRequestId = providerRequestId,
                Language = lang
            };

            try
            {
                UtilityPaymentHandler handler;
                if (!CategoryPaymentDispatch.TryGetValue(config.Category, out handler))
                {
                    return new UtilityPaymentResponse
                    {
                        Code = "-1",
                        Message = "تصنيف الخدمة غير مدعوم"
                    };
                }

                UtilityPaymentResponse paymentResponse = handler(ctx);
                if (paymentResponse == null)
                {
                    paymentResponse = new UtilityPaymentResponse
                    {
                        Code = "-1",
                        Message = "تعذر تنفيذ عملية السداد لدى مزود الخدمة"
                    };
                }

                paymentResponse.ServiceId = config.ServiceId.ToString();
                paymentResponse.ServiceName = config.ServiceName;
                paymentResponse.Category = config.Category.ToString().ToLowerInvariant();
                paymentResponse.BillingAccount = unifiedAccount;
                paymentResponse.Amount = payAmount;
                paymentResponse.Fees = fees;
                paymentResponse.TotalAmount = totalAmount;
                paymentResponse.Total_Amount = totalAmount.ToString(CultureInfo.InvariantCulture);
                paymentResponse.TotalWithAddedMoney = totalAmount.ToString(CultureInfo.InvariantCulture);
                paymentResponse.AddedMoney = fees.ToString(CultureInfo.InvariantCulture);
                paymentResponse.AddedTime = DateTime.Now.ToString();

                object balNow = DB.ExecuteScalar(ConnectionString, "GetCurrentBalance", loginUser.AccountID);
                if (balNow != null)
                    paymentResponse.BalanceNow = balNow.ToString();

                if (paymentResponse.Code == "200")
                {
                    DB_Request.UpdateRequestStatus(2, newRequestId);
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 2, int.Parse(loginUser.UserId));
                }
                else
                {
                    DB_Request.UpdateRequestStatus(3, newRequestId);
                    DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 3, int.Parse(loginUser.UserId));
                }

                Logging logRes = new Logging(JsonConvert.SerializeObject(paymentResponse), providerRequestId, 4);
                logRes.Exeucte();

                return paymentResponse;
            }
            catch (Exception ex)
            {
                DB_Request.UpdateRequestStatus(3, newRequestId);
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 3, int.Parse(loginUser.UserId));
                Logging logErr = new Logging("Utilities Payment Exception: " + ex.Message, providerRequestId, 4);
                logErr.Exeucte();

                return new UtilityPaymentResponse
                {
                    Code = "-1",
                    Message = "حدث خطأ أثناء تنفيذ السداد: " + ex.Message,
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Category = config.Category.ToString().ToLowerInvariant()
                };
            }
        }

        #endregion

        #region Electricity Handlers

        private static UtilityInquiryResponse ExecuteElectricityInquiry(UtilityInquiryContext ctx)
        {
            int elecLogId = CreateElectricityLog(ctx.BillingAccount, ctx.Config.ServiceId, int.Parse(ctx.User.UserId), ElectricityParentServId, 19);
            electricityEfinance raw = null;
            string sid = ctx.Config.ServiceId.ToString();

            if (sid == "99021")
            {
                raw = CallMomkenElectricityInquiry(elecLogId, ctx.BillingAccount, ctx.Config.ServiceId);
            }
            else if (ctx.Provider != null && ctx.Provider.Partner == 6)
            {
                raw = CallFawryCspInquiry(elecLogId, ctx.BillingAccount, ctx.Config.ServiceId, ctx.Provider.NameAr);
            }
            else
            {
                raw = CallMasaryElectricityInquiry(elecLogId, ctx.BillingAccount, ctx.Config.ServiceId);
            }

            if (raw != null && raw.Code == "200")
            {
                decimal total = ParseDecimalSafe(raw.Total_Amount);
                DB.ExecuteNonQuery(ConnectionString, CommandType.Text,
                    "UPDATE Electricity_log SET AccountName=@AccName, Address=@Address, billRecId=@BillRecId, amount=@Amt, Code=@Code, paymentAmounts=@PayAmt, feesAmounts=@FeesAmt, RequestIdInquiry=@ReqInq WHERE Id=@Id",
                    new SqlParameter("@AccName", raw.AccountName ?? string.Empty),
                    new SqlParameter("@Address", raw.Address ?? string.Empty),
                    new SqlParameter("@BillRecId", raw.EPay_Bill_Record_ID ?? string.Empty),
                    new SqlParameter("@Amt", total),
                    new SqlParameter("@Code", raw.Code ?? string.Empty),
                    new SqlParameter("@PayAmt", raw.Amount ?? string.Empty),
                    new SqlParameter("@FeesAmt", raw.AddedMoney ?? string.Empty),
                    new SqlParameter("@ReqInq", raw.Request_id_inquiry ?? string.Empty),
                    new SqlParameter("@Id", elecLogId));
            }

            return MapEfinanceToInquiryResponse(raw, elecLogId, ctx.Config);
        }

        private static UtilityPaymentResponse ExecuteElectricityPayment(UtilityPaymentContext ctx)
        {
            var legacyModel = BuildLegacyPaymentModel(ctx);
            string sid = ctx.Config.ServiceId.ToString();
            electricityEfinance raw = null;

            if (sid == "99021")
            {
                raw = PostJson<electricityEfinance>(GatewayBaseUrl + "/api/MomkenElectricity/ElectricityPaymentlast", legacyModel);
            }
            else if (ctx.Provider != null && ctx.Provider.Partner == 6)
            {
                raw = CallFawryCspPayment(legacyModel, ctx.User, ctx.Provider.NameAr, true, ctx.Brn);
            }
            else
            {
                raw = CallMasaryElectricityPayment(legacyModel, ctx.Brn);
            }

            if (raw != null && raw.Code == "200")
            {
                decimal fees = sid == "99021" ? 0 : ParseDecimalSafe(raw.AddedMoney);
                int depositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "electricity_egypt_sendMagic",
                    sid, ctx.BillingAccount, ctx.Request.AccountName ?? string.Empty,
                    string.Empty, legacyModel.Due_Date, raw.Amount, fees, 1,
                    int.Parse(ctx.User.UserId), string.Empty, string.Empty, null, string.Empty, string.Empty, raw.TransactionId ?? string.Empty));

                int invoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "INVOICE_NUM", ElectricityParentServId, int.Parse(ctx.User.UserId)));
                string trxId = DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, fees, 0,
                    ctx.DenominationId.ToString(), invoiceNum, string.Empty, false, ctx.NewRequestId).ToString();

                Commission commission = new Commission(int.Parse(trxId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount);
                commission.Exeucte();
                DB_Request.UpdateRequest(trxId, ctx.NewRequestId, string.Empty, 2, int.Parse(ctx.User.UserId));

                return MapEfinanceToPaymentResponse(raw, trxId, invoiceNum.ToString());
            }

            return new UtilityPaymentResponse
            {
                Code = raw != null && !string.IsNullOrEmpty(raw.Code) ? raw.Code : "-1",
                Message = raw != null && !string.IsNullOrEmpty(raw.Message) ? raw.Message : "عملية فاشلة",
                RawResponse = raw
            };
        }

        #endregion

        #region Water Handlers

        private static UtilityInquiryResponse ExecuteWaterInquiry(UtilityInquiryContext ctx)
        {
            int waterLogId = CreateElectricityLog(ctx.BillingAccount, ctx.Config.ServiceId, int.Parse(ctx.User.UserId), WaterParentServId, 19);
            electricityEfinance raw = null;
            string sid = ctx.Config.ServiceId.ToString();
            string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];

            if (sid == "5179")
            {
                raw = CallFawryCspInquiry(waterLogId, ctx.BillingAccount, ctx.Config.ServiceId, sid);
            }
            else if (sid == "99040" || sid == "99045")
            {
                raw = GetJson<electricityEfinance>(string.Format("{0}/api/MomkenWater/WaterInquiry?account_number={1}&service_id={2}", GatewayBaseUrl, Uri.EscapeDataString(ctx.BillingAccount), sid));
            }
            else if (isBeeService == "1" && sid != "99045")
            {
                raw = CallBeeWaterInquiry(ctx.BillingAccount, sid);
            }
            else
            {
                raw = GetJson<electricityEfinance>(string.Format("{0}/api/MomkenWater/WaterInquiry?account_number={1}&service_id={2}", GatewayBaseUrl, Uri.EscapeDataString(ctx.BillingAccount), sid));
            }

            if (raw != null && raw.Code == "200")
            {
                DB.ExecuteNonQuery(ConnectionString, "electricity_update", new JavaScriptSerializer().Serialize(raw), waterLogId);
                decimal total = ParseDecimalSafe(raw.Total_Amount);
                DB.ExecuteNonQuery(ConnectionString, CommandType.Text,
                    "UPDATE Electricity_log SET AccountName=@AccName, Address=@Address, billRecId=@BillRecId, amount=@Amt, Code=@Code, paymentAmounts=@PayAmt, feesAmounts=@FeesAmt, RequestIdInquiry=@ReqInq WHERE Id=@Id",
                    new SqlParameter("@AccName", raw.AccountName ?? string.Empty),
                    new SqlParameter("@Address", raw.Address ?? string.Empty),
                    new SqlParameter("@BillRecId", raw.EPay_Bill_Record_ID ?? string.Empty),
                    new SqlParameter("@Amt", total),
                    new SqlParameter("@Code", raw.Code ?? string.Empty),
                    new SqlParameter("@PayAmt", raw.Default_Amount ?? raw.Amount ?? string.Empty),
                    new SqlParameter("@FeesAmt", raw.AddedMoney ?? string.Empty),
                    new SqlParameter("@ReqInq", raw.Request_id_inquiry ?? string.Empty),
                    new SqlParameter("@Id", waterLogId));
            }

            return MapEfinanceToInquiryResponse(raw, waterLogId, ctx.Config);
        }

        private static UtilityPaymentResponse ExecuteWaterPayment(UtilityPaymentContext ctx)
        {
            var legacyModel = BuildLegacyPaymentModel(ctx);
            string sid = ctx.Config.ServiceId.ToString();
            string isBeeService = ConfigurationManager.AppSettings["IsBeeService"];
            electricityEfinance raw = null;

            if (sid == "5179")
            {
                raw = CallFawryCspPayment(legacyModel, ctx.User, sid, false, ctx.Brn);
            }
            else if (sid == "99040" || sid == "99045")
            {
                string paySid = sid == "99008" ? "99007" : sid;
                legacyModel.service_id = paySid;
                raw = PostJson<electricityEfinance>(GatewayBaseUrl + "/api/MomkenWater/WaterPaymentlast", legacyModel);
            }
            else if (isBeeService == "1" && sid != "99045")
            {
                raw = CallBeeWaterPayment(legacyModel);
            }
            else
            {
                raw = PostJson<electricityEfinance>(GatewayBaseUrl + "/api/MomkenWater/WaterPaymentlast", legacyModel);
            }

            if (raw != null && raw.Code == "200")
            {
                decimal fees = ParseDecimalSafe(raw.AddedMoney);
                int depositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "Water_egypt_sendMagic",
                    sid, ctx.BillingAccount, ctx.Request.AccountName ?? string.Empty,
                    string.Empty, legacyModel.Due_Date, ParseDecimalSafe(raw.Total_Amount), fees, 1,
                    int.Parse(ctx.User.UserId), string.Empty, string.Empty, ctx.BillingAccount, string.Empty, string.Empty, raw.Invoice_num ?? string.Empty));

                int invoiceNum = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "INVOICE_NUM", WaterParentServId, int.Parse(ctx.User.UserId)));
                string trxId = DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.Amount, 0, fees, 0,
                    ctx.DenominationId.ToString(), invoiceNum, string.Empty, false, ctx.NewRequestId).ToString();

                Commission commission = new Commission(int.Parse(trxId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount);
                commission.Exeucte();
                DB_Request.UpdateRequest(trxId, ctx.NewRequestId, string.Empty, 2, int.Parse(ctx.User.UserId));

                return MapEfinanceToPaymentResponse(raw, trxId, invoiceNum.ToString());
            }

            return new UtilityPaymentResponse
            {
                Code = raw != null && !string.IsNullOrEmpty(raw.Code) ? raw.Code : "-1",
                Message = raw != null && !string.IsNullOrEmpty(raw.Message) ? raw.Message : "عملية فاشلة",
                RawResponse = raw
            };
        }

        #endregion

        #region Gas Handlers (Petrotrade 179, Taqa 450, NatGas 651, Overseas 1419)

        private static UtilityInquiryResponse ExecuteGasInquiry(UtilityInquiryContext ctx)
        {
            if (ctx.Config.ServiceId == PetrotradeServiceId)
            {
                return ExecutePetrotradeInquiry(ctx);
            }
            if (ctx.Config.ServiceId == TaqaServiceId)
            {
                return ExecuteTaqaInquiry(ctx);
            }
            if (ctx.Config.ServiceId == NatGasServiceId)
            {
                return ExecuteNatGasInquiry(ctx);
            }
            if (ctx.Config.ServiceId == OverseasServiceId)
            {
                return ExecuteOverseasInquiry(ctx);
            }

            return new UtilityInquiryResponse
            {
                Code = -1,
                Message = "خدمة الغاز غير معرفة"
            };
        }

        private static UtilityPaymentResponse ExecuteGasPayment(UtilityPaymentContext ctx)
        {
            if (ctx.Config.ServiceId == PetrotradeServiceId)
            {
                return ExecutePetrotradePayment(ctx);
            }
            if (ctx.Config.ServiceId == TaqaServiceId)
            {
                return ExecuteTaqaPayment(ctx);
            }
            if (ctx.Config.ServiceId == NatGasServiceId)
            {
                return ExecuteNatGasPayment(ctx);
            }
            if (ctx.Config.ServiceId == OverseasServiceId)
            {
                return ExecuteOverseasPayment(ctx);
            }

            return new UtilityPaymentResponse
            {
                Code = "-1",
                Message = "خدمة الغاز غير معرفة"
            };
        }

        private static UtilityInquiryResponse ExecutePetrotradeInquiry(UtilityInquiryContext ctx)
        {
            var petroReq = new PetrotradeInq
            {
                RegisterNo = ctx.BillingAccount,
                MobileNo = ctx.MobileNo ?? string.Empty,
                Language = ctx.Language
            };

            Logging reqLog = new Logging(JsonConvert.SerializeObject(petroReq), ctx.ProviderRequestId, (int)LogTypeID.MyRequestInquire);
            reqLog.Exeucte();

            var res = PostJson<PetrotradeInquiryModel>(GatewayBaseUrl + "/api/MomkenGas/PetrotradeInquiry", petroReq);
            Logging resLog = new Logging(JsonConvert.SerializeObject(res), ctx.ProviderRequestId, (int)LogTypeID.ClientResponseInquire);
            resLog.Exeucte();

            decimal amt = res != null ? ParseDecimalSafe(res.Total_Amount) : 0;
            decimal fees = res != null ? ParseDecimalSafe(res.AddedMoney ?? res.Fees) : 0;
            fees = res != null ? ParseDecimalSafe(!string.IsNullOrEmpty(res.AddedMoney) ? res.AddedMoney : res.Fees) : 0;

            int parsedCode = -1;
            if (res != null && !string.IsNullOrEmpty(res.Code))
                int.TryParse(res.Code, out parsedCode);

            string customerName = res?.ExtraBillInfo;
            string address = string.Empty;
            string billsCount = string.Empty;
            var dataList = new List<data>();

            if (res?.BillInfo != null)
            {
                foreach (var info in res.BillInfo)
                {
                    if (info == null) continue;
                    dataList.Add(new data { key = info.Item, name = info.Item, value = info.Value });

                    if (string.IsNullOrEmpty(customerName) && (info.Item == "اسم العميل" || string.Equals(info.Item, "CustomerName", StringComparison.OrdinalIgnoreCase)))
                        customerName = info.Value?.Trim();
                    else if (string.IsNullOrEmpty(address) && (info.Item == "العنوان" || string.Equals(info.Item, "CustomerAddress", StringComparison.OrdinalIgnoreCase)))
                        address = info.Value?.Trim();
                    else if (string.IsNullOrEmpty(billsCount) && (info.Item == "إجمالي الفواتير المتاحة" || string.Equals(info.Item, "TotalCount", StringComparison.OrdinalIgnoreCase)))
                        billsCount = info.Value?.Trim();
                }
            }

            string reqIdInq = res?.RequestId ?? string.Empty;
            if (!string.IsNullOrEmpty(reqIdInq) && !reqIdInq.Contains("|"))
                reqIdInq = ctx.ProviderRequestId + "|" + reqIdInq;

            var unified = new UtilityInquiryResponse
            {
                Code = res != null && res.Code == "200" ? 200 : -1,

                Message = res != null ? res.Message : "تعذر الاستعلام من بتروتريد",
                Brn = ctx.ProviderRequestId,
                Amount = amt,
                TotalAmount = amt,
                fees = fees,
                CustomerName = res?.ExtraBillInfo,
                RequestIdInquiry = ctx.ProviderRequestId + "|" + (res?.RequestId ?? string.Empty),

                Address = address,
                BillsCount = billsCount,

                Data = dataList,
                RawResponse = res
            };

            if (!string.IsNullOrEmpty(res?.ExtraBillInfo))
                unified.Data.Add(new data { key = "CustomerName", name = "اسم العميل", value = res.ExtraBillInfo });

            return unified;
        }

        private static UtilityPaymentResponse ExecutePetrotradePayment(UtilityPaymentContext ctx)
        {
            string reqIdComposite = !string.IsNullOrEmpty(ctx.Request.RequestId)
                ? ctx.Request.RequestId
                : (ctx.Brn > 0 ? ctx.Brn + "|" + (ctx.Request.Request_id_inquiry ?? string.Empty) : "0|0");

            var petroPayReq = new PetrotradePaymentModel
            {
                TransactionId = reqIdComposite
            };

            Logging reqLog = new Logging(JsonConvert.SerializeObject(petroPayReq), ctx.ProviderRequestId, (int)LogTypeID.MyRequestPayment);
            reqLog.Exeucte();

            var res = PostJson<PetrotradeModel>(GatewayBaseUrl + "/api/MomkenGas/PetrotradePayment", petroPayReq);
            Logging resLog = new Logging(JsonConvert.SerializeObject(res), ctx.ProviderRequestId, (int)LogTypeID.ClientResponsePayment);
            resLog.Exeucte();

            if (res != null && res.Code == "200")
            {
                int depositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "ServiceOnLine_sendMagic",
                    ctx.User.AccountID, ctx.Amount, int.Parse(ctx.User.UserId), ctx.BillingAccount,
                    PetrotradeServiceId, ctx.TotalAmount, ctx.Fees, res.AccountName ?? string.Empty, string.Empty, res.TransactionId ?? string.Empty));

                string trxId = DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0,
                    PetrotradeServiceId.ToString(), depositeId, string.Empty, false, ctx.NewRequestId).ToString();

                Commission commission = new Commission(int.Parse(trxId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount);
                commission.Exeucte();
                DB_Request.UpdateRequest(trxId, ctx.NewRequestId, string.Empty, 2, int.Parse(ctx.User.UserId));

                return new UtilityPaymentResponse
                {
                    Code = "200",
                    Message = res.Message ?? "عملية ناجحة",
                    TransactionId = trxId,
                    ProviderTransactionID = res.TransactionId,
                    Invoice_num = depositeId.ToString(),
                    CustomerName = res.AccountName,
                    RawResponse = res
                };
            }

            return new UtilityPaymentResponse
            {
                Code = res != null && !string.IsNullOrEmpty(res.Code) ? res.Code : "-1",
                Message = res != null && !string.IsNullOrEmpty(res.Message) ? res.Message : "عملية فاشلة",
                RawResponse = res
            };
        }

        private static UtilityInquiryResponse ExecuteTaqaInquiry(UtilityInquiryContext ctx)
        {
            var res = PostJson<InquiryResponse>(string.Format("{0}/api/Momken/WEBillInquiry?serviceID={1}", GatewayBaseUrl, TaqaServiceId), ctx.Request);
            if (res != null && res.Data != null)
            {
                foreach (var item in res.Data)
                    item.name = item.value;
            }

            Logging resLog = new Logging(JsonConvert.SerializeObject(res), ctx.ProviderRequestId, (int)LogTypeID.ClientResponseInquire);
            resLog.Exeucte();

            int brn = res != null && res.Brn > 0 ? res.Brn : ctx.ProviderRequestId;
            if (res != null && res.Code == 200)
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatusMagic(ctx.ProviderRequestId, 2, int.Parse(ctx.User.UserId), brn);

            Logging myLog = new Logging(JsonConvert.SerializeObject(res), brn, (int)LogTypeID.MyResponseInquire);
            myLog.Exeucte();

            return new UtilityInquiryResponse
            {
                Code = res != null ? res.Code : -1,
                Message = res != null ? res.Message : "تعذر الاستعلام من طاقة للغاز",
                Brn = brn,
                Amount = res != null ? res.TotalAmount : 0,
                TotalAmount = res != null ? res.TotalAmount : 0,
                fees = res != null ? res.fees : 0,
                Data = res?.Data ?? new List<data>(),
                Invoices = res?.Invoices ?? new List<Invoices>(),
                RawResponse = res
            };
        }

        private static UtilityPaymentResponse ExecuteTaqaPayment(UtilityPaymentContext ctx)
        {
            var payReq = new PaymentRequest
            {
                BillingAccount = ctx.BillingAccount,
                Amount = ctx.Amount,
                Brn = ctx.Brn,
                HostTransactionId = ctx.Request.HostTransactionId,
                localDate = DateTime.Now,
                Language = ctx.Language,
                Data = ctx.Request.Data ?? new List<data>()
            };

            var spr = PostJson<SIPayRes>(string.Format("{0}/api/Momken/WEBillPayment?serviceId={1}", GatewayBaseUrl, TaqaServiceId), payReq);
            Logging resLog = new Logging(JsonConvert.SerializeObject(spr), ctx.ProviderRequestId, (int)LogTypeID.ClientResponsePayment);
            resLog.Exeucte();

            if (spr != null && spr.Code == "200")
            {
                int depositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "ServiceOnLine_sendMagic",
                    ctx.User.AccountID, ctx.Amount, int.Parse(ctx.User.UserId), ctx.BillingAccount,
                    ctx.Provider != null ? ctx.Provider.OldServiceId : TaqaServiceId,
                    ctx.TotalAmount, ctx.Fees, string.Empty, string.Empty, spr.TransactionId ?? string.Empty));

                string trxId = DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0,
                    TaqaServiceId.ToString(), depositeId, string.Empty, false, ctx.NewRequestId).ToString();

                Commission commission = new Commission(int.Parse(trxId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount);
                commission.Exeucte();
                DB_Request.UpdateRequest(trxId, ctx.NewRequestId, string.Empty, 2, int.Parse(ctx.User.UserId));

                return new UtilityPaymentResponse
                {
                    Code = "200",
                    Message = spr.Message ?? "عملية ناجحة",
                    TransactionId = trxId,
                    ProviderTransactionID = spr.TransactionId,
                    Invoice_num = depositeId.ToString(),
                    RawResponse = spr
                };
            }

            return new UtilityPaymentResponse
            {
                Code = spr != null && !string.IsNullOrEmpty(spr.Code) ? spr.Code : "-1",
                Message = spr != null && !string.IsNullOrEmpty(spr.Message) ? spr.Message : "عملية فاشلة",
                RawResponse = spr
            };
        }

        private static UtilityInquiryResponse ExecuteNatGasInquiry(UtilityInquiryContext ctx)
        {
            string efinanceReqId = ctx.ProviderRequestId + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + ctx.BillingAccount.Split('-')[0];
            var payload = new
            {
                BillingAcct = ctx.BillingAccount,
                ServiceType = "NGS",
                BillerID = "55561",
                RequestID = efinanceReqId
            };

            var insurance = PostJson<MomknServices.Models.Efinance.EFBPS>(LocalEfinanceUrl + "/api/Efinance/PostEnquireBills", payload);
            Logging resLog = new Logging(JsonConvert.SerializeObject(insurance), ctx.ProviderRequestId, (int)LogTypeID.ClientResponseInquire);
            resLog.Exeucte();

            if (insurance != null && insurance.BankSvcRs?.Status != null && insurance.BankSvcRs.Status.StatusCode == 0)
            {
                var customerName = insurance.BankSvcRs.BillInqRs.BillRec.Msg[0].Text;
                var curAmt = insurance.BankSvcRs.BillInqRs.BillRec.BillInfo.CurAmt.FirstOrDefault();
                decimal originalAmount = curAmt != null ? decimal.Parse(curAmt.OriginalAmt.ToString(), CultureInfo.InvariantCulture) : 0;

                var unified = new UtilityInquiryResponse
                {
                    Code = 200,
                    Message = "عمليه ناجحه",
                    Brn = ctx.ProviderRequestId,
                    Amount = originalAmount,
                    TotalAmount = originalAmount,
                    CustomerName = customerName,
                    RawResponse = insurance
                };

                unified.Data.Add(new data { key = "CustomerName", name = "التفاصيل", value = customerName });
                unified.Invoices.Add(new Invoices
                {
                    Amount = originalAmount,
                    openAmount = originalAmount,
                    Sequence = curAmt != null ? curAmt.Sequence : 1,
                    Data = new List<data> { new data { key = "OriginalAmount", name = "القيمة الاصلية", value = originalAmount.ToString(CultureInfo.InvariantCulture) } }
                });

                return unified;
            }

            return new UtilityInquiryResponse
            {
                Code = -1,
                Message = insurance?.BankSvcRs?.Status?.ShortDesc ?? "تعذر الاستعلام من ناتجاس",
                Brn = ctx.ProviderRequestId,
                RawResponse = insurance
            };
        }

        private static UtilityPaymentResponse ExecuteNatGasPayment(UtilityPaymentContext ctx)
        {
            string inquiryLogStr = DB_Log.GetLog(ctx.Brn, (int)LogTypeID.ClientResponseInquire);
            var insurance = !string.IsNullOrEmpty(inquiryLogStr)
                ? JsonConvert.DeserializeObject<MomknServices.Models.Efinance.EFBPS>(inquiryLogStr)
                : null;

            if (insurance == null || insurance.BankSvcRs?.BillInqRs?.BillRec == null)
            {
                return new UtilityPaymentResponse
                {
                    Code = "-1",
                    Message = "يرجى تنفيذ الاستعلام أولاً (Inquiry Required)"
                };
            }

            var billRec = insurance.BankSvcRs.BillInqRs.BillRec;
            string reqId = ctx.NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy") + "-" + ctx.BillingAccount;
            var payload = new
            {
                RequestID = reqId,
                EPayBillRecID = billRec.EPayBillRecID,
                PmtID = ctx.NewRequestId.ToString(),
                BillNumber = billRec.BillInfo.BillNumber,
                PmtRefInfo = billRec.BillInfo.BillRefInfo,
                PayAmt = ctx.Amount,
                FeesAmt = ctx.Fees.ToString(CultureInfo.InvariantCulture),
                BillingAcct = billRec.BillInfo.AccountId.BillingAcct.ToString(),
                BillerID = "55561",
                Sequence = billRec.BillInfo.CurAmt.FirstOrDefault()?.Sequence ?? 1
            };

            var efRes = PostJson<MomknServices.Models.EfinancePay.EFBPS>(LocalEfinanceUrl + "/api/Efinance/PostPaidPayment", payload);
            Logging resLog = new Logging(JsonConvert.SerializeObject(efRes), ctx.ProviderRequestId, (int)LogTypeID.ClientResponsePayment);
            resLog.Exeucte();

            if (efRes != null && efRes.BankSvcRs?.Status != null && efRes.BankSvcRs.Status.StatusCode == 0)
            {
                string providerTrxId = efRes.BankSvcRs.PmtAdviceRs?.PmtRecAdviceStatus?.PmtTransId?.PmtId?.ToString() ?? string.Empty;
                int depositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "ServiceOnLine_sendMagic",
                    ctx.User.AccountID, ctx.Amount, int.Parse(ctx.User.UserId), ctx.BillingAccount,
                    ctx.Provider != null ? ctx.Provider.OldServiceId : NatGasServiceId,
                    ctx.TotalAmount, ctx.Fees, string.Empty, string.Empty, providerTrxId));

                string trxId = DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0,
                    NatGasServiceId.ToString(), depositeId, string.Empty, false, ctx.NewRequestId).ToString();

                Commission commission = new Commission(int.Parse(trxId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount);
                commission.Exeucte();
                DB_Request.UpdateRequest(trxId, ctx.NewRequestId, string.Empty, 2, int.Parse(ctx.User.UserId));

                return new UtilityPaymentResponse
                {
                    Code = "200",
                    Message = "عمليه ناجحه",
                    TransactionId = trxId,
                    ProviderTransactionID = providerTrxId,
                    ProviderPaymentID = providerTrxId,
                    Invoice_num = depositeId.ToString(),
                    RawResponse = efRes
                };
            }

            return new UtilityPaymentResponse
            {
                Code = "-1",
                Message = efRes?.BankSvcRs?.Status?.ShortDesc ?? "عملية فاشلة",
                RawResponse = efRes
            };
        }

        private static UtilityInquiryResponse ExecuteOverseasInquiry(UtilityInquiryContext ctx)
        {
            string billTypeCode = ctx.Provider != null && !string.IsNullOrEmpty(ctx.Provider.NameAr)
                ? ctx.Provider.NameAr
                : ctx.Denomination?.OldDenominationID ?? OverseasServiceId.ToString();

            var fawryReq = new FawryCSPInquiryRequestInput
            {
                requestId = Guid.NewGuid().ToString(),
                billingAcct = ctx.BillingAccount,
                billertypeCode = billTypeCode,
                extraBillingAcct = string.Empty
            };

            var fawryRes = PostJson<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(
                GatewayBaseUrl + "/api/Fawry/FawryCSPInquiry", fawryReq);

            if (fawryRes != null && fawryRes.Response?.PresSvcRs?.Status?.StatusCode == 200)
            {
                var billRec = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault();
                decimal originalAmount = ParseDecimalSafe(billRec?.BillInfo?.BillSummAmt?[0]?.CurAmt?.Amt.ToString());
                decimal fawryFees = ParseDecimalSafe(billRec?.BillInfo?.BillSummAmt?.FirstOrDefault(x => x.BillSummAmtCode == "Fees")?.CurAmt?.Amt.ToString());
                string customerName = billRec?.BillInfo?.ExtraBillInfo?.ToString() ?? string.Empty;
                string billRef = billRec?.BillRefNumber?.ToString() ?? string.Empty;
                string asyncReqId = fawryRes.Response.PresSvcRs.AsyncRqUID?.ToString() ?? string.Empty;

                var unified = new UtilityInquiryResponse
                {
                    Code = 200,
                    Message = "عمليه ناجحه",
                    Brn = ctx.ProviderRequestId,
                    Amount = originalAmount,
                    TotalAmount = originalAmount,
                    fees = fawryFees,
                    CustomerName = customerName,
                    EPayBillRecordId = billRef,
                    PaymentRefInfo = billRef,
                    asyncReqyestId = asyncReqId,
                    pmtrefInfo = billRef,
                    billerTypeCode = billTypeCode,
                    RawResponse = fawryRes
                };

                unified.Data.Add(new data { key = "CustomerName", name = "اسم العميل", value = customerName });
                Logging resLog = new Logging(JsonConvert.SerializeObject(unified), ctx.ProviderRequestId, (int)LogTypeID.ClientResponseInquire);
                resLog.Exeucte();

                return unified;
            }

            return new UtilityInquiryResponse
            {
                Code = -1,
                Message = fawryRes?.Response?.PresSvcRs?.Status?.StatusDesc ?? "تعذر الاستعلام من أوفرسيز للغاز",
                Brn = ctx.ProviderRequestId,
                RawResponse = fawryRes
            };
        }

        private static UtilityPaymentResponse ExecuteOverseasPayment(UtilityPaymentContext ctx)
        {
            string inquiryLogStr = DB_Log.GetLog(ctx.Brn, (int)LogTypeID.ClientResponseInquire);
            var fawryInq = !string.IsNullOrEmpty(inquiryLogStr) ? JsonConvert.DeserializeObject<UtilityInquiryResponse>(inquiryLogStr) : null;

            string billTypeCode = fawryInq?.billerTypeCode ?? ctx.Provider?.NameAr ?? OverseasServiceId.ToString();
            string paymentId = ctx.NewRequestId + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");

            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
            var fawryPayReq = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO
            {
                requestId = Guid.NewGuid().ToString(),
                billerRefInfo = fawryInq?.pmtrefInfo ?? ctx.Request.PaymentRefInfo ?? string.Empty,
                asyncRequestId = fawryInq?.asyncReqyestId ?? ctx.Request.Address ?? string.Empty,
                billTypeCode = billTypeCode,
                posSerial = ctx.User.ChannelIdentifier,
                amount = ctx.Amount.ToString(CultureInfo.InvariantCulture),
                billingAcct = ctx.BillingAccount,
                extraBillingAcct = string.Empty,
                paymentId = paymentId
            };

            var fawryPayRes = PostJson<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(
                GatewayBaseUrl + "/api/Fawry/FawryCSPPayment", fawryPayReq);

            if (fawryPayRes != null && fawryPayRes.Response?.PaySvcRs?.Status?.StatusCode == 200)
            {
                string fcrn = fawryPayRes.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal?[0]?.PmtTransId?
                    .Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString() ?? paymentId;

                int depositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "ServiceOnLine_sendMagic",
                    ctx.User.AccountID, ctx.Amount, int.Parse(ctx.User.UserId), ctx.BillingAccount,
                    ctx.Provider != null ? ctx.Provider.OldServiceId : OverseasServiceId,
                    ctx.TotalAmount, ctx.Fees, fawryInq?.CustomerName ?? string.Empty, string.Empty, fcrn));

                string trxId = DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0,
                    OverseasServiceId.ToString(), depositeId, string.Empty, false, ctx.NewRequestId).ToString();

                Commission commission = new Commission(int.Parse(trxId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount);
                commission.Exeucte();
                DB_Request.UpdateRequest(trxId, ctx.NewRequestId, string.Empty, 2, int.Parse(ctx.User.UserId));

                return new UtilityPaymentResponse
                {
                    Code = "200",
                    Message = "عمليه ناجحه",
                    TransactionId = trxId,
                    ProviderTransactionID = fcrn,
                    ProviderPaymentID = fcrn,
                    Invoice_num = depositeId.ToString(),
                    CustomerName = fawryInq?.CustomerName,
                    RawResponse = fawryPayRes
                };
            }

            return new UtilityPaymentResponse
            {
                Code = "-1",
                Message = fawryPayRes?.Response?.PaySvcRs?.Status?.StatusDesc ?? "عملية فاشلة",
                RawResponse = fawryPayRes
            };
        }

        #endregion

        #region Shared Provider & Mapping Helpers

        private static electricityEfinance CallMomkenElectricityInquiry(int requestId, string accountNumber, int serviceId)
        {
            int targetSid = serviceId == 99008 ? 99007 : serviceId;
            return GetJson<electricityEfinance>(string.Format("{0}/api/MomkenElectricity/ElectricityInquiry?AccountNumber={1}&ServiceId={2}",
                GatewayBaseUrl, Uri.EscapeDataString(accountNumber), targetSid));
        }

        private static electricityEfinance CallFawryCspInquiry(int requestId, string accountNumber, int serviceId, string billTypeCode)
        {
            var req = new FawryCSPInquiryRequestInput
            {
                requestId = Guid.NewGuid().ToString(),
                billingAcct = accountNumber,
                billertypeCode = billTypeCode,
                extraBillingAcct = string.Empty
            };

            var fawryRes = PostJson<MomknServices.Models.FawryDTO.FawryCSPInquiryDTO.FawryAPI.FawryCSPInquiryResponseDTO.Root>(
                GatewayBaseUrl + "/api/Fawry/FawryCSPInquiry", req);

            var result = new electricityEfinance();
            if (fawryRes != null && fawryRes.Response?.PresSvcRs?.Status?.StatusCode == 200)
            {
                var billRec = fawryRes.Response.PresSvcRs.BillInqRs.BillRec.FirstOrDefault();
                var asyncReqId = fawryRes.Response.PresSvcRs.AsyncRqUID.ToString();
                var originalAmount = billRec.BillInfo.BillSummAmt[0].CurAmt.Amt.ToString();
                var fees = billRec.BillInfo.BillSummAmt.FirstOrDefault(x => x.BillSummAmtCode == "Fees").CurAmt.Amt.ToString();
                var billRef = billRec.BillRefNumber.ToString();
                var customerName = billRec.BillInfo.ExtraBillInfo.ToString();
                var minAmount = billRec.BillInfo.PaymentRange.FirstOrDefault().Lower.ToString();

                result.Account_number = accountNumber;
                result.AccountName = customerName;
                result.Address = asyncReqId;
                result.Bills_Count = "1";
                result.Ref_Info = billRef;
                result.Default_Amount = originalAmount;
                result.EFinance_Fees = fees;
                result.Request_id_inquiry = requestId.ToString();
                result.Code = "200";
                result.Message = "عمليه ناجحه";
                result.Amount = originalAmount;
                result.AddedMoney = fees;
                result.Total_Amount = (ParseDecimalSafe(originalAmount) + ParseDecimalSafe(fees)).ToString(CultureInfo.InvariantCulture);
                result.totalWithAddedMoney = result.Total_Amount;
                result.AddedTime = DateTime.Now.ToString();
                result.billingAccount = accountNumber;
                result.TransactionId = asyncReqId;
                result.Request_id_payment = asyncReqId;
                result.EPay_Bill_Record_ID = billRef;
                result.Invoices = new List<paymentAmounts>
                {
                    new paymentAmounts
                    {
                        amount = originalAmount,
                        currentCode = "818",
                        minAmount = minAmount,
                        shortDescEN = DateTime.Now.ToShortDateString(),
                        shortDescAR = DateTime.Now.ToShortDateString(),
                        paymentMode = "RANGE",
                        sequence = "1"
                    }
                };
            }
            else
            {
                result.Code = "-1";
                result.Message = fawryRes?.Response?.PresSvcRs?.Status?.StatusDesc ?? "عمليه فاشلة";
            }

            return result;
        }

        private static electricityEfinance CallMasaryElectricityInquiry(int requestId, string accountNumber, int serviceId)
        {
            int newServiceId = int.Parse(DB.ExecuteScalar(ConnectionString, "GetEFinanceNewMasaryServiceID", serviceId).ToString());
            var topupReq = new TopupRequest
            {
                lang = "ar",
                amount = 0,
                serviceId = newServiceId,
                externalId = requestId.ToString(),
                parameterInput = accountNumber,
                parameterInput2 = string.Empty
            };

            var res = PostJson<TopUpResponse>(GatewayBaseUrl + "/api/Masary/TransactionRequest", topupReq);
            var result = new electricityEfinance();
            if (res == null)
            {
                result.Code = "-1";
                result.Message = "تعذر الاستعلام";
                return result;
            }

            Match match = Regex.Match(res.InfoText ?? string.Empty, @"القيمة المستحقة للفاتورة (\d+(\.\d+)?)");
            string amtStr = match.Success ? match.Groups[1].Value : "0";
            decimal amtVal = ParseDecimalSafe(amtStr);
            decimal fees = Electricity_EfinanceController.MasaryGetServiceCharge(newServiceId, (double)amtVal);

            result.Account_number = accountNumber;
            result.AccountName = (res.InfoText ?? string.Empty).Split('\n')[0];
            result.Address = result.AccountName;
            result.Bills_Count = "1";
            result.Ref_Info = accountNumber;
            result.Default_Amount = amtStr;
            result.EFinance_Fees = fees.ToString(CultureInfo.InvariantCulture);
            result.Code = res.success && (res.StatusText == "ناجح" || string.Equals(res.StatusText, "success", StringComparison.OrdinalIgnoreCase) || res.StatusText == "IN_PROGRESS" || string.Equals(res.StatusText, "new", StringComparison.OrdinalIgnoreCase)) ? "200" : "-1";
            result.Message = result.Code == "200" ? "عمليه ناجحه" : res.InfoText;
            result.Amount = amtStr;
            result.AddedMoney = result.EFinance_Fees;
            result.Total_Amount = Math.Round(amtVal + fees, 3).ToString(CultureInfo.InvariantCulture);
            result.totalWithAddedMoney = result.Total_Amount;
            result.AddedTime = DateTime.Now.ToString();
            result.billingAccount = accountNumber;
            result.TransactionId = res.inquiry_transaction_id;
            result.Request_id_inquiry = res.inquiry_transaction_id;
            result.Request_id_payment = res.inquiry_transaction_id;
            result.Invoices = new List<paymentAmounts>
            {
                new paymentAmounts
                {
                    amount = amtStr,
                    currentCode = "818",
                    minAmount = amtStr,
                    shortDescEN = DateTime.Now.ToShortDateString(),
                    shortDescAR = DateTime.Now.ToShortDateString(),
                    paymentMode = "RANGE",
                    sequence = "1"
                }
            };
            return result;
        }

        private static electricityEfinance CallBeeWaterInquiry(string accountNumber, string serviceId)
        {
            int newServiceId = int.Parse(DB.ExecuteScalar(ConnectionString, "GetEFinanceNewBeeServiceID", serviceId).ToString());
            var dto = GetJson<TransactionInqueryRequestOutputDTO>(string.Format("{0}/api/BeeWater/WaterInquiry?AccountNumber={1}&ServiceId={2}&requestId=",
                LocalBeeUrl, Uri.EscapeDataString(accountNumber), newServiceId));

            var result = new electricityEfinance();
            if (dto?.data == null)
            {
                result.Code = "-1";
                result.Message = "تعذر الاستعلام";
                return result;
            }

            decimal fees = Water_EfinanceController.GetServiceCharge(int.Parse(serviceId), dto.data.amount);
            decimal total = Math.Round((decimal)dto.data.amount + fees, 3);

            result.Account_number = accountNumber;
            result.Bill_Number = dto.data.transaction_id;
            result.Bills_Count = "1";
            result.Bill_Number_val = dto.data.transaction_id;
            result.Ref_Info = accountNumber;
            result.Default_Amount = dto.data.amount.ToString(CultureInfo.InvariantCulture);
            result.EFinance_Fees = fees.ToString(CultureInfo.InvariantCulture);
            result.Code = (dto.data.status == 2 || dto.data.status == 1) ? "200" : "-1";
            result.Message = result.Code == "200" ? "عمليه ناجحه" : dto.data.info_text;
            result.Amount = result.Default_Amount;
            result.AddedMoney = result.EFinance_Fees;
            result.Total_Amount = total.ToString(CultureInfo.InvariantCulture);
            result.totalWithAddedMoney = result.Total_Amount;
            result.AddedTime = DateTime.Now.ToString();
            result.billingAccount = accountNumber;
            result.Request_id_inquiry = dto.data.transaction_id;
            result.Request_id_payment = dto.data.transaction_id;
            return result;
        }

        private static electricityEfinance CallFawryCspPayment(Efinance_paymentlast paymentRequest, UserData user, string billTypeCode, bool isElectricity, int brn)
        {
            string paymentId = DateTime.Now.ToString("yyyyMMddhhmmss") + GetData.GenerateRandomNumeric(6);
            string resolvedBillTypeCode = billTypeCode;
            if (isElectricity)
            {
                int newServiceId = int.Parse(DB.ExecuteScalar(ConnectionString, "GetEFinanceNewBeeServiceID", paymentRequest.service_id).ToString());
                paymentRequest.service_id = newServiceId.ToString();
            }

            var req = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO
            {
                requestId = Guid.NewGuid().ToString(),
                billerRefInfo = paymentRequest.ePay_Bill_Record_ID,
                asyncRequestId = paymentRequest.Address,
                billTypeCode = resolvedBillTypeCode,
                posSerial = user.ChannelIdentifier,
                amount = paymentRequest.Default_Amount,
                billingAcct = paymentRequest.account_number,
                extraBillingAcct = string.Empty,
                paymentId = paymentId
            };

            var fawryPayRes = PostJson<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentResDTO.CSPPaymentResRoot>(
                GatewayBaseUrl + "/api/Fawry/FawryCSPPayment", req);

            if (fawryPayRes != null && fawryPayRes.Response?.PaySvcRs?.Status?.StatusCode == 200)
            {
                string fcrn = fawryPayRes.Response?.PaySvcRs?.PmtAddRs?.PmtInfoVal?[0]?.PmtTransId?
                    .Where(x => x.PmtIdType == "FCRN")?.FirstOrDefault()?.PmtId?.ToString() ?? paymentId;

                return new electricityEfinance
                {
                    Account_number = paymentRequest.account_number,
                    AccountName = paymentRequest.AccountName,
                    Address = paymentRequest.Address,
                    Due_Date = DateTime.Now.ToShortDateString(),
                    Bills_Count = "1",
                    AddedMoney = paymentRequest.EFinance_Fees,
                    AddedTime = DateTime.Now.ToString(),
                    Amount = paymentRequest.Default_Amount,
                    Default_Amount = paymentRequest.Default_Amount,
                    billingAccount = paymentRequest.account_number,
                    Code = "200",
                    EFinance_Fees = paymentRequest.EFinance_Fees,
                    EPay_Bill_Record_ID = paymentRequest.ePay_Bill_Record_ID,
                    Invoice_num = fcrn,
                    Message = "عملية ناجحة",
                    Request_id_inquiry = brn.ToString(),
                    Request_id_payment = brn.ToString(),
                    totalWithAddedMoney = (ParseDecimalSafe(paymentRequest.Default_Amount) + ParseDecimalSafe(paymentRequest.EFinance_Fees)).ToString(CultureInfo.InvariantCulture),
                    Total_Amount = (ParseDecimalSafe(paymentRequest.Default_Amount) + ParseDecimalSafe(paymentRequest.EFinance_Fees)).ToString(CultureInfo.InvariantCulture),
                    TransactionId = fcrn
                };
            }

            return new electricityEfinance
            {
                Code = "-1",
                Message = fawryPayRes?.Response?.PaySvcRs?.Status?.StatusDesc ?? "عملية فاشلة"
            };
        }

        private static electricityEfinance CallMasaryElectricityPayment(Efinance_paymentlast paymentRequest, int brn)
        {
            int newServiceId = int.Parse(DB.ExecuteScalar(ConnectionString, "GetEFinanceNewMasaryServiceID", paymentRequest.service_id).ToString());
            decimal amountVal = ParseDecimalSafe(paymentRequest.Default_Amount);
            decimal fees = ElectricityPaymentlastController.MasaryGetServiceCharge(newServiceId, (double)amountVal);

            var req = new DirectTopupPayment
            {
                amount = amountVal,
                externalId = paymentRequest.paymentRefInfo,
                inquiry_transaction_id = paymentRequest.request_id_inquiry,
                lang = "ar",
                parameterInput = paymentRequest.account_number,
                serviceId = newServiceId,
                ServiceVersion = 534,
                chargeAmount = fees
            };

            var res = PostJson<DirectPaymnentResponse>(GatewayBaseUrl + "/api/Masary/TransactionPaymentRequest", req);
            if (res != null && res.success && (res.data?.status_text == "ناجح" || res.data?.status == "SUCCESS" || res.data?.status == "IN_PROGRESS" || res.data?.status == "NEW" || string.Equals(res.data?.status_text, "success", StringComparison.OrdinalIgnoreCase)))
            {
                return new electricityEfinance
                {
                    Account_number = paymentRequest.account_number,
                    Address = paymentRequest.Address,
                    Due_Date = DateTime.Now.ToShortDateString(),
                    Bill_Number = res.data?.transaction_id,
                    Bills_Count = "1",
                    AddedMoney = fees.ToString(CultureInfo.InvariantCulture),
                    AddedTime = DateTime.Now.ToString(),
                    Amount = paymentRequest.Default_Amount,
                    Default_Amount = paymentRequest.Default_Amount,
                    billingAccount = paymentRequest.account_number,
                    Bill_Number_val = res.data?.transaction_id,
                    Code = "200",
                    EFinance_Fees = fees.ToString(CultureInfo.InvariantCulture),
                    EPay_Bill_Record_ID = res.data?.transaction_id,
                    Invoice_num = res.data?.transaction_id,
                    Message = "عمليه ناجحه",
                    Request_id_inquiry = brn.ToString(),
                    Request_id_payment = res.data?.transaction_id,
                    totalWithAddedMoney = (amountVal + fees).ToString(CultureInfo.InvariantCulture),
                    Total_Amount = (amountVal + fees).ToString(CultureInfo.InvariantCulture),
                    TransactionId = res.data?.transaction_id
                };
            }

            return new electricityEfinance
            {
                Code = "-1",
                Message = "عملية فاشلة"
            };
        }

        private static electricityEfinance CallBeeWaterPayment(Efinance_paymentlast paymentRequest)
        {
            int newServiceId = int.Parse(DB.ExecuteScalar(ConnectionString, "GetEFinanceNewBeeServiceID", paymentRequest.service_id).ToString());
            decimal fees = WaterPaymentlastController.GetServiceCharge(newServiceId, double.Parse(paymentRequest.Default_Amount, CultureInfo.InvariantCulture));
            paymentRequest.service_id = newServiceId.ToString();

            var dataModel = PostJson<TransactionPaymentRequestOutputDTO>(LocalBeeUrl + "/api/BeeWater/WaterPaymentlast", paymentRequest);
            if (dataModel?.data != null && (dataModel.data.status == "SUCCESS" || dataModel.data.status == "IN_PROGRESS"))
            {
                return new electricityEfinance
                {
                    Account_number = paymentRequest.account_number,
                    Address = paymentRequest.Address,
                    Due_Date = DateTime.Now.ToShortDateString(),
                    Bill_Number = dataModel.data.transaction_id,
                    Bills_Count = "1",
                    AddedMoney = fees.ToString(CultureInfo.InvariantCulture),
                    AddedTime = DateTime.Now.ToString(),
                    Amount = paymentRequest.Default_Amount,
                    Default_Amount = paymentRequest.Default_Amount,
                    billingAccount = paymentRequest.account_number,
                    Bill_Number_val = dataModel.data.transaction_id,
                    Code = "200",
                    EFinance_Fees = fees.ToString(CultureInfo.InvariantCulture),
                    EPay_Bill_Record_ID = dataModel.data.transaction_id,
                    Invoice_num = dataModel.data.transaction_id,
                    Message = "عمليه ناجحه",
                    Request_id_inquiry = paymentRequest.paymentRefInfo,
                    Request_id_payment = dataModel.data.transaction_id,
                    totalWithAddedMoney = (ParseDecimalSafe(paymentRequest.Default_Amount) + fees).ToString(CultureInfo.InvariantCulture),
                    Total_Amount = (ParseDecimalSafe(paymentRequest.Default_Amount) + fees).ToString(CultureInfo.InvariantCulture),
                    TransactionId = dataModel.data.transaction_id
                };
            }

            return new electricityEfinance
            {
                Code = "-1",
                Message = "عملية فاشلة"
            };
        }

        #endregion

        #region Resolution, Fees, DB & HTTP Helpers

        private UtilityServiceConfig ResolveConfig(int routeServiceId, string bodyServiceId, string categoryHint, List<data> extraData)
        {
            int resolvedId = routeServiceId;
            if (resolvedId <= 0 && !string.IsNullOrEmpty(bodyServiceId))
                int.TryParse(bodyServiceId.Trim(), out resolvedId);

            if (resolvedId <= 0 && extraData != null)
            {
                var item = extraData.FirstOrDefault(x => x.key != null &&
                    (x.key.Equals("serviceId", StringComparison.OrdinalIgnoreCase) || x.key.Equals("servId", StringComparison.OrdinalIgnoreCase)));
                if (item != null)
                    int.TryParse(item.value, out resolvedId);
            }

            if (resolvedId <= 0)
                return null;

            UtilityServiceConfig gasConfig;
            if (GasRegistry.TryGetValue(resolvedId, out gasConfig))
                return gasConfig;

            UtilityCategory cat = ParseCategory(categoryHint);
            if (cat == UtilityCategory.Unknown)
                cat = DetectCategoryFromDb(resolvedId);

            if (cat == UtilityCategory.Unknown)
                cat = UtilityCategory.Electricity;

            string serviceName = cat == UtilityCategory.Water ? "فواتير المياه" : "فواتير الكهرباء";
            int parentId = cat == UtilityCategory.Water ? WaterParentServId : ElectricityParentServId;

            try
            {
                DataSet ds = DB.ExecuteDataset(ConnectionString, CommandType.Text,
                    "SELECT TOP 1 Service_Name, ServId FROM Efinance_Services WHERE service_id = @Sid",
                    new SqlParameter("@Sid", resolvedId.ToString()));
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    serviceName = ds.Tables[0].Rows[0]["Service_Name"].ToString();
                    int dbServId;
                    if (int.TryParse(ds.Tables[0].Rows[0]["ServId"].ToString(), out dbServId) && dbServId > 0)
                        parentId = dbServId;
                }
            }
            catch { }

            return new UtilityServiceConfig
            {
                ServiceId = resolvedId,
                ParentServiceId = parentId,
                Category = cat,
                ServiceName = serviceName,
                ProviderName = cat.ToString(),
                ProviderFooter = serviceName,
                IsGasFixedService = false,
                SupportsAddReading = false
            };
        }

        private static UtilityCategory DetectCategoryFromDb(int serviceId)
        {
            try
            {
                object res = DB.ExecuteScalar(ConnectionString, CommandType.Text,
                    "SELECT TOP 1 ServId FROM Efinance_Services WHERE service_id = @Sid",
                    new SqlParameter("@Sid", serviceId.ToString()));
                if (res != null)
                {
                    int servId;
                    if (int.TryParse(res.ToString(), out servId))
                    {
                        if (servId == WaterParentServId) return UtilityCategory.Water;
                        if (servId == ElectricityParentServId) return UtilityCategory.Electricity;
                    }
                }
            }
            catch { }
            return UtilityCategory.Unknown;
        }

        private static UtilityCategory ParseCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return UtilityCategory.Unknown;

            string normalized = category.Trim().ToLowerInvariant();
            if (normalized == "electricity" || normalized == "elec" || normalized == "كهرباء")
                return UtilityCategory.Electricity;
            if (normalized == "water" || normalized == "مياه")
                return UtilityCategory.Water;
            if (normalized == "gas" || normalized == "غاز")
                return UtilityCategory.Gas;

            return UtilityCategory.Unknown;
        }

        private static bool IsServiceActiveForUser(UtilityServiceConfig config, string accountId, string lang, out string message)
        {
            message = string.Empty;
            try
            {
                DataSet ds = DB.ExecuteDataset(ConnectionString, "GetServicesForm", config.ParentServiceId, accountId);
                bool formActive = ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 && Convert.ToBoolean(ds.Tables[0].Rows[0]["Active"]);
                if (!formActive)
                {
                    DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, lang);
                    message = dtMsg.Rows[0][1].ToString();
                    return false;
                }

                if (config.Category == UtilityCategory.Electricity || config.Category == UtilityCategory.Water)
                {
                    bool servActive = Convert.ToBoolean(DB.ExecuteScalar(ConnectionString, "GetEfinanceServicesStatues", config.ParentServiceId, config.ServiceId.ToString()));
                    if (!servActive)
                    {
                        DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, lang);
                        message = dtMsg.Rows[0][1].ToString();
                        return false;
                    }
                }
            }
            catch { }

            return true;
        }

        private static int ResolveDenominationId(UtilityServiceConfig config)
        {
            if (config.Category == UtilityCategory.Gas)
            {
                return Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "[SelectDenominationId]", config.ServiceId, 0, "0"));
            }

            return Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "[SelectDenominationId]", config.ParentServiceId, 0, config.ServiceId.ToString()));
        }

        private static int CreateElectricityLog(string accountNumber, int serviceId, int userId, int parentServId, int trxTypeId)
        {
            int reqId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "Electricity_log_actions", accountNumber, userId, serviceId).ToString());
            DB.ExecuteNonQuery(ConnectionString, CommandType.Text,
                "UPDATE Electricity_log SET ServicesId=@ServId, transactions_types_id=@TrxType WHERE Id=@Id",
                new SqlParameter("@ServId", parentServId),
                new SqlParameter("@TrxType", trxTypeId),
                new SqlParameter("@Id", reqId));
            return reqId;
        }

        private static decimal CalculateUtilityFees(UtilityServiceConfig config, int brn, decimal amount, int accountId, out string requestIdInquiry)
        {
            requestIdInquiry = string.Empty;

            if (brn > 0 && (config.Category == UtilityCategory.Electricity || config.Category == UtilityCategory.Water))
            {
                try
                {
                    DataSet ds = DB.ExecuteDataset(ConnectionString, "get_electricity_details", brn);
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        requestIdInquiry = Convert.ToString(ds.Tables[0].Rows[0]["RequestIdInquiry"]);
                        decimal storedFees = ParseDecimalSafe(Convert.ToString(ds.Tables[0].Rows[0]["feesAmounts"]));
                        if (storedFees > 0)
                            return storedFees;
                    }
                }
                catch { }
            }

            if (brn > 0 && config.ServiceId == PetrotradeServiceId)
            {
                try
                {
                    string logStr = DB_Log.GetLog(brn, (int)LogTypeID.ClientResponseInquire);
                    var petroInq = JsonConvert.DeserializeObject<PetrotradeInquiryModel>(logStr);
                    decimal petroFees = petroInq != null ? ParseDecimalSafe(!string.IsNullOrEmpty(petroInq.AddedMoney) ? petroInq.AddedMoney : petroInq.Fees) : 0;
                    if (petroFees > 0)
                        return petroFees;
                }
                catch { }
            }

            if (brn > 0 && config.ServiceId == OverseasServiceId)
            {
                try
                {
                    string logStr = DB_Log.GetLog(brn, (int)LogTypeID.ClientResponseInquire);
                    var inq = JsonConvert.DeserializeObject<UtilityInquiryResponse>(logStr);
                    if (inq != null && inq.fees > 0)
                        return inq.fees;
                }
                catch { }
            }

            decimal fees = 0;
            try
            {
                int denomId = ResolveDenominationId(config);
                DB_Fee.GetFees(config.Category == UtilityCategory.Gas ? config.ServiceId : denomId, amount, accountId, out fees);
                if (config.ServiceId == TaqaServiceId)
                    fees += 1;
            }
            catch { }

            return fees;
        }

        private static string TryGetAccountFromInquiryLog(UtilityServiceConfig config, int brn)
        {
            try
            {
                if (config.Category == UtilityCategory.Electricity || config.Category == UtilityCategory.Water)
                {
                    DataSet ds = DB.ExecuteDataset(ConnectionString, "get_electricity_details", brn);
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        return Convert.ToString(ds.Tables[0].Rows[0]["account_number"]);
                }
                else
                {
                    string logStr = DB_Log.GetLog(brn, (int)LogTypeID.ClientResponseInquire);
                    var inq = JsonConvert.DeserializeObject<UtilityInquiryResponse>(logStr);
                    if (inq != null && !string.IsNullOrEmpty(inq.BillingAccount))
                        return inq.BillingAccount;
                }
            }
            catch { }
            return string.Empty;
        }

        private static Efinance_paymentlast BuildLegacyPaymentModel(UtilityPaymentContext ctx)
        {
            string reqInq = !string.IsNullOrEmpty(ctx.Request.Request_id_inquiry)
                ? ctx.Request.Request_id_inquiry
                : ctx.Brn.ToString();

            return new Efinance_paymentlast
            {
                account_number = ctx.BillingAccount,
                billingAccount = ctx.BillingAccount,
                Amount_val = ctx.Amount.ToString(CultureInfo.InvariantCulture),
                Default_Amount = !string.IsNullOrEmpty(ctx.Request.Default_Amount) ? ctx.Request.Default_Amount : ctx.Amount.ToString(CultureInfo.InvariantCulture),
                EFinance_Fees = !string.IsNullOrEmpty(ctx.Request.EFinance_Fees) ? ctx.Request.EFinance_Fees : ctx.Fees.ToString(CultureInfo.InvariantCulture),
                AccountName = ctx.Request.AccountName ?? string.Empty,
                Address = ctx.Request.Address ?? string.Empty,
                Due_Date = !string.IsNullOrEmpty(ctx.Request.Due_Date) ? ctx.Request.Due_Date : DateTime.Now.ToString(),
                Bills_Count = !string.IsNullOrEmpty(ctx.Request.Bills_Count) ? ctx.Request.Bills_Count : "1",
                ePay_Bill_Record_ID = ctx.Request.EPay_Bill_Record_ID ?? string.Empty,
                Bill_Number_val = ctx.Request.Bill_Number_val ?? string.Empty,
                service_id = ctx.Config.ServiceId.ToString(),
                request_id_inquiry = reqInq,
                paymentRefInfo = !string.IsNullOrEmpty(ctx.Request.PaymentRefInfo) ? ctx.Request.PaymentRefInfo : ctx.NewRequestId.ToString(),
                network_id = ctx.Request.Network_id ?? string.Empty,
                mobile_no = ctx.Request.Mobile_no ?? string.Empty,
                HostTransactionId = ctx.Request.HostTransactionId,
                Language = ctx.Language
            };
        }

        private static UtilityInquiryResponse MapEfinanceToInquiryResponse(electricityEfinance raw, int logId, UtilityServiceConfig config)
        {
            if (raw == null)
            {
                return new UtilityInquiryResponse
                {
                    Code = -1,
                    Message = "تعذر الحصول على استجابة من مزود الخدمة",
                    Brn = logId
                };
            }

            decimal amt = ParseDecimalSafe(!string.IsNullOrEmpty(raw.Default_Amount) ? raw.Default_Amount : raw.Amount);
            decimal fees = ParseDecimalSafe(!string.IsNullOrEmpty(raw.EFinance_Fees) ? raw.EFinance_Fees : raw.AddedMoney);

            var response = new UtilityInquiryResponse
            {
                Code = raw.Code == "200" ? 200 : -1,
                Message = raw.Message,
                Brn = logId,
                Amount = amt,
                TotalAmount = amt,
                fees = fees,
                CustomerName = raw.AccountName,
                Address = raw.Address,
                RequestIdInquiry = raw.Request_id_inquiry,
                EPayBillRecordId = raw.EPay_Bill_Record_ID,
                PaymentRefInfo = raw.Ref_Info,
                BillsCount = raw.Bills_Count,
                RawResponse = raw
            };

            if (!string.IsNullOrEmpty(raw.AccountName))
                response.Data.Add(new data { key = "CustomerName", name = "اسم العميل", value = raw.AccountName });
            if (!string.IsNullOrEmpty(raw.Address))
                response.Data.Add(new data { key = "Address", name = "العنوان", value = raw.Address });

            if (raw.Invoices != null)
            {
                foreach (var inv in raw.Invoices)
                {
                    int seq = 1;
                    int.TryParse(inv.sequence, out seq);
                    response.Invoices.Add(new Invoices
                    {
                        Amount = ParseDecimalSafe(inv.amount),
                        openAmount = ParseDecimalSafe(inv.minAmount),
                        Sequence = seq,
                        Data = new List<data>
                        {
                            new data { key = "Description", name = "الوصف", value = inv.shortDescAR ?? inv.shortDescEN }
                        }
                    });
                }
            }

            return response;
        }

        private static UtilityPaymentResponse MapEfinanceToPaymentResponse(electricityEfinance raw, string trxId, string invoiceNum)
        {
            return new UtilityPaymentResponse
            {
                Code = raw.Code,
                Message = raw.Message,
                TransactionId = trxId,
                ProviderTransactionID = raw.TransactionId,
                ProviderPaymentID = raw.Request_id_payment,
                Invoice_num = invoiceNum,
                CustomerName = raw.AccountName,
                RawResponse = raw
            };
        }

        private static T GetJson<T>(string url)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var request = (HttpWebRequest)WebRequest.Create(new Uri(url));
            request.ContentType = "application/json";
            request.Method = "GET";
            request.Timeout = 120000;

            using (var httpResponse = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(httpResponse.GetResponseStream()))
            {
                string response = reader.ReadToEnd();
                return new JavaScriptSerializer().Deserialize<T>(response);
            }
        }

        private static T PostJson<T>(string url, object body)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var request = (HttpWebRequest)WebRequest.Create(new Uri(url));
            request.ContentType = "application/json";
            request.Method = "POST";
            request.Timeout = 180000;

            using (var writer = new StreamWriter(request.GetRequestStream()))
            {
                string json = JsonConvert.SerializeObject(body);
                writer.Write(json);
            }

            using (var httpResponse = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(httpResponse.GetResponseStream()))
            {
                string response = reader.ReadToEnd();
                return JsonConvert.DeserializeObject<T>(response);
            }
        }

        private static decimal ParseDecimalSafe(string val)
        {
            if (string.IsNullOrWhiteSpace(val))
                return 0;

            decimal parsed;
            return decimal.TryParse(val.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out parsed) ? parsed : 0;
        }

        private static string FirstNonEmpty(params string[] values)
        {
            if (values == null) return string.Empty;
            foreach (var v in values)
            {
                if (!string.IsNullOrWhiteSpace(v))
                    return v.Trim();
            }
            return string.Empty;
        }

        #endregion
    }
}
