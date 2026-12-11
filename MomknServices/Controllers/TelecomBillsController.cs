using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Classes;
using MomknServices.Classes.Damen;
using MomknServices.DBLayer;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MomknServices.Controllers
{
    /// <summary>
    /// Controller شامل وموحد وديناميكي لجميع فواتير الاتصالات والإنترنت في مصر
    /// (Orange Mobile & Corporate & DSL & Reseller, WE Landline & DSL & Extra Quota & Mobile, 
    ///  Vodafone Mobile & DSL, Etisalat Mobile & DSL).
    /// يدعم الاستعلام (Inquiry)، حساب الرسوم (Fees)، والسداد (Payment) بالكامل بناءً على ServiceID.
    /// يتم التنفيذ ديناميكياً عبر قاموس التوجيه المباشر (Dynamic Dispatch Table) دون Switch ودون استدعاء كائنات Controllers أخرى.
    /// </summary>
    [Tokenization]
    public class TelecomBillsController : ApiController
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        private static readonly string GatewayBaseUrl = "http://45.240.88.121:8900";
        private static readonly string LocalIntermediateUrl = "http://45.240.88.121:8900";

        #region Internal Context Models

        private class TelecomRequestContext
        {
            public int ServiceId;
            public TelecomServiceConfig Config;
            public TelecomBillInquiryRequest Request;
            public UserData User;
            public Denomination Denomination;
            public int DenominationId;
            public string BillingAccount;
            public string TeleCode;
            public string TeleNumber;
            public string Language;
            public int ProviderRequestId;
        }

        private class TelecomPaymentContext
        {
            public int ServiceId;
            public TelecomServiceConfig Config;
            public TelecomBillPaymentRequest Request;
            public UserData User;
            public Denomination Denomination;
            public int DenominationId;
            public string BillingAccount;
            public string TeleCode;
            public string TeleNumber;
            public decimal Amount;
            public decimal Fees;
            public decimal TotalAmount;
            public int Brn;
            public int NewRequestId;
            public string Language;
            public int ProviderRequestId;
        }

        private delegate TelecomBillInquiryResponse InquiryHandler(TelecomRequestContext ctx);
        private delegate TelecomBillPaymentResponse PaymentHandler(TelecomPaymentContext ctx);

        #endregion

        #region Dynamic Service Definition & Dispatch Registry

        public class TelecomServiceConfig
        {
            public int ServiceId { get; set; }
            public string ServiceName { get; set; }
            public string ProviderName { get; set; }
            public int DamenServiceId { get; set; }
            public string DamenInqRequestName { get; set; }
            public string DamenPayRequestName { get; set; }
            public string DamenFieldKey { get; set; }
            public bool IsLandline { get; set; }
            public string ProviderFooter { get; set; }
        }

        private static readonly Dictionary<int, TelecomServiceConfig> ServiceRegistry = InitRegistry();
        private static readonly Dictionary<int, InquiryHandler> InquiryDispatchTable = InitInquiryDispatch();
        private static readonly Dictionary<int, PaymentHandler> PaymentDispatchTable = InitPaymentDispatch();

        private static Dictionary<int, TelecomServiceConfig> InitRegistry()
        {
            var dict = new Dictionary<int, TelecomServiceConfig>();

            // 1. المصرية للاتصالات - فواتير الأرضي (Telecom Egypt Landline)
            dict[1] = new TelecomServiceConfig
            {
                ServiceId = 1,
                ServiceName = "المصرية للاتصالات - فواتير الأرضي",
                ProviderName = "Telecom Egypt",
                DamenServiceId = 856,
                DamenInqRequestName = "bill_inq",
                DamenPayRequestName = "bill_pay",
                DamenFieldKey = "customer_number",
                IsLandline = true,
                ProviderFooter = "الشركة المصرية للاتصالات WE"
            };

            // 2. فواتير وي إنترنت منزلي (WE DSL / TE Data)
            dict[2] = new TelecomServiceConfig
            {
                ServiceId = 2,
                ServiceName = "فواتير وي إنترنت منزلي - WE DSL",
                ProviderName = "WE",
                DamenServiceId = 630,
                DamenInqRequestName = "ADSL_renew_inq",
                DamenPayRequestName = "ADSL_renew_pay",
                DamenFieldKey = "customer_number",
                IsLandline = true,
                ProviderFooter = "WE Data - تي إي داتا"
            };

            // 7. أورانج محمول أفراد (Orange Mobile Individuals)
            dict[7] = new TelecomServiceConfig
            {
                ServiceId = 7,
                ServiceName = "فواتير أورانج محمول - Orange",
                ProviderName = "Orange",
                DamenServiceId = 631,
                DamenInqRequestName = "orange_inq",
                DamenPayRequestName = "orange_pay",
                DamenFieldKey = "customer_number",
                IsLandline = false,
                ProviderFooter = "أورانج مصر - Orange Egypt"
            };

            // 22. أورانج إنترنت منزلي (Orange DSL / Link Egypt)
            dict[22] = new TelecomServiceConfig
            {
                ServiceId = 22,
                ServiceName = "أورانج إنترنت منزلي - Orange DSL",
                ProviderName = "Orange",
                DamenServiceId = 632,
                DamenInqRequestName = "orange_dsl_inq",
                DamenPayRequestName = "orange_dsl_pay",
                DamenFieldKey = "customer_number",
                IsLandline = true,
                ProviderFooter = "Orange DSL - لينك مصر"
            };

            // 24. اتصالات إنترنت منزلي (Etisalat DSL)
            dict[24] = new TelecomServiceConfig
            {
                ServiceId = 24,
                ServiceName = "اتصالات إنترنت منزلي - Etisalat DSL",
                ProviderName = "Etisalat",
                DamenServiceId = 522,
                DamenInqRequestName = "etisalat_inquire",
                DamenPayRequestName = "etisalat_pay",
                DamenFieldKey = "customer_number",
                IsLandline = true,
                ProviderFooter = "اتصالات مصر - Etisalat Egypt"
            };

            // 26. فودافون محمول (Vodafone Mobile)
            dict[26] = new TelecomServiceConfig
            {
                ServiceId = 26,
                ServiceName = "فواتير فودافون محمول - Vodafone",
                ProviderName = "Vodafone",
                DamenServiceId = 1592,
                DamenInqRequestName = "BillInqRq",
                DamenPayRequestName = "PmtAddRq",
                DamenFieldKey = "customer_number",
                IsLandline = false,
                ProviderFooter = "فودافون مصر - Vodafone Egypt"
            };

            // 29. اتصالات محمول (Etisalat Mobile)
            dict[29] = new TelecomServiceConfig
            {
                ServiceId = 29,
                ServiceName = "فواتير اتصالات محمول - Etisalat",
                ProviderName = "Etisalat",
                DamenServiceId = 412,
                DamenInqRequestName = "etisalat_inquire",
                DamenPayRequestName = "etisalat_pay",
                DamenFieldKey = "customer_number",
                IsLandline = false,
                ProviderFooter = "اتصالات مصر - Etisalat Egypt"
            };

            // 49. أورانج ريسيلر (Orange Reseller)
            dict[49] = new TelecomServiceConfig
            {
                ServiceId = 49,
                ServiceName = "أورانج ريسيلر - Orange Reseller",
                ProviderName = "Orange",
                DamenServiceId = 635,
                DamenInqRequestName = "orange_reseller_inq",
                DamenPayRequestName = "orange_reseller_pay",
                DamenFieldKey = "customer_number",
                IsLandline = false,
                ProviderFooter = "أورانج مصر - Orange Reseller"
            };

            // 143. باقات وي إضافية (WE Extra Quota)
            dict[143] = new TelecomServiceConfig
            {
                ServiceId = 143,
                ServiceName = "إضافة سعة وي - WE Extra Quota",
                ProviderName = "WE",
                DamenServiceId = 636,
                DamenInqRequestName = "extra_quota_inq",
                DamenPayRequestName = "extra_quota_pay",
                DamenFieldKey = "customer_number",
                IsLandline = true,
                ProviderFooter = "WE Extra Quota - باقات إضافية"
            };

            // 198. فودافون إنترنت منزلي (Vodafone DSL)
            dict[198] = new TelecomServiceConfig
            {
                ServiceId = 198,
                ServiceName = "فودافون إنترنت منزلي - Vodafone DSL",
                ProviderName = "Vodafone",
                DamenServiceId = 1934,
                DamenInqRequestName = "BillInqRq",
                DamenPayRequestName = "PmtAddRq",
                DamenFieldKey = "customer_number",
                IsLandline = true,
                ProviderFooter = "فودافون مصر - Vodafone DSL"
            };

            // 250. أورانج محمول شركات (Orange Corporate)
            dict[250] = new TelecomServiceConfig
            {
                ServiceId = 250,
                ServiceName = "فواتير أورانج شركات - Orange Corporate",
                ProviderName = "Orange",
                DamenServiceId = 637,
                DamenInqRequestName = "orange_corp_inq",
                DamenPayRequestName = "orange_corp_pay",
                DamenFieldKey = "customer_number",
                IsLandline = false,
                ProviderFooter = "أورانج مصر - Orange Corporate"
            };

            // 638. فواتير وي محمول (WE Mobile)
            dict[638] = new TelecomServiceConfig
            {
                ServiceId = 638,
                ServiceName = "فواتير وي محمول - WE Mobile",
                ProviderName = "WE",
                DamenServiceId = 627,
                DamenInqRequestName = "bill_inq",
                DamenPayRequestName = "bill_pay",
                DamenFieldKey = "customer_number",
                IsLandline = false,
                ProviderFooter = "WE - الشركة المصرية للاتصالات"
            };

            return dict;
        }

        private static Dictionary<int, InquiryHandler> InitInquiryDispatch()
        {
            var dict = new Dictionary<int, InquiryHandler>();

            // 1. فواتير أورانج
            dict[7] = ExecuteOrangeBillsInquiry;
            dict[250] = ExecuteOrangeCorporateInquiry;
            dict[49] = ExecuteOrangeResellerInquiry;

            // 2. فواتير الإنترنت المنزلي ADSL
            dict[2] = ExecuteWeDslInquiry;           // WE DSL
            dict[22] = ExecuteOrangeDslInquiry;       // Orange DSL
            dict[24] = ExecuteEtisalatDslInquiry;     // Etisalat DSL
            dict[198] = ExecuteVodafoneDslInquiry;    // Vodafone DSL
            dict[143] = ExecuteWeExtraQuotaInquiry;   // WE Extra Quota

            // 3. فواتير الأرضي والمحمول
            dict[1] = ExecuteLandlineInquiry;         // المصرية للاتصالات فواتير الأرضي
            dict[26] = ExecuteVodafoneMobileInquiry;  // فودافون محمول
            dict[29] = ExecuteEtisalatMobileInquiry;  // اتصالات محمول
            dict[638] = ExecuteWeMobileInquiry;       // وي محمول

            return dict;
        }

        private static Dictionary<int, PaymentHandler> InitPaymentDispatch()
        {
            var dict = new Dictionary<int, PaymentHandler>();

            // 1. سداد فواتير أورانج
            dict[7] = ExecuteOrangeBillsPayment;
            dict[250] = ExecuteOrangeCorporatePayment;
            dict[49] = ExecuteOrangeResellerPayment;

            // 2. سداد فواتير الإنترنت المنزلي ADSL
            dict[2] = ExecuteWeDslPayment;           // WE DSL
            dict[22] = ExecuteOrangeDslPayment;       // Orange DSL
            dict[24] = ExecuteEtisalatDslPayment;     // Etisalat DSL
            dict[198] = ExecuteVodafoneDslPayment;    // Vodafone DSL
            dict[143] = ExecuteWeExtraQuotaPayment;   // WE Extra Quota

            // 3. سداد فواتير الأرضي والمحمول
            dict[1] = ExecuteLandlinePayment;         // المصرية للاتصالات فواتير الأرضي
            dict[26] = ExecuteVodafoneMobilePayment;  // فودافون محمول
            dict[29] = ExecuteEtisalatMobilePayment;  // اتصالات محمول
            dict[638] = ExecuteWeMobilePayment;       // وي محمول

            return dict;
        }

        private TelecomServiceConfig ResolveConfig(int serviceId, string fallbackId, List<data> extraData)
        {
            int resolvedId = serviceId;
            if (resolvedId <= 0 && !string.IsNullOrEmpty(fallbackId))
            {
                int parsed;
                if (int.TryParse(fallbackId.Trim(), out parsed))
                    resolvedId = parsed;
            }

            if (resolvedId <= 0 && extraData != null)
            {
                var servItem = extraData.FirstOrDefault(x => x.key != null && (x.key.Equals("serviceId", StringComparison.OrdinalIgnoreCase) || x.key.Equals("servId", StringComparison.OrdinalIgnoreCase)));
                if (servItem != null)
                {
                    int parsed;
                    if (int.TryParse(servItem.value, out parsed))
                        resolvedId = parsed;
                }
            }

            TelecomServiceConfig config;
            if (ServiceRegistry.TryGetValue(resolvedId, out config))
                return config;

            return CreateDynamicConfig(resolvedId);
        }

        private TelecomServiceConfig CreateDynamicConfig(int serviceId)
        {
            string name = "خدمة اتصالات عامة";
            try
            {
                var d = DB_Denomination.GetDenominationsDetailsPartner(serviceId, 0, "0");
                if (d != null && !string.IsNullOrEmpty(d.NameAr))
                    name = d.NameAr;
            }
            catch { }

            return new TelecomServiceConfig
            {
                ServiceId = serviceId,
                ServiceName = name,
                ProviderName = "Telecom Provider",
                DamenServiceId = serviceId,
                DamenInqRequestName = "bill_inq",
                DamenPayRequestName = "bill_pay",
                DamenFieldKey = "customer_number",
                IsLandline = false,
                ProviderFooter = name
            };
        }

        #endregion

        #region Helper Dynamic Parameter Extraction

        private void ExtractIdentifiers(TelecomServiceConfig config, string billingAccount, string teleCodeInput, string teleNumberInput, string mobileInput,
                                        out string teleCode, out string teleNumber, out string unifiedAccount)
        {
            teleCode = "";
            teleNumber = "";
            unifiedAccount = "";

            if (config.IsLandline)
            {
                if (!string.IsNullOrEmpty(teleCodeInput) && !string.IsNullOrEmpty(teleNumberInput))
                {
                    teleCode = NormalizeTeleCode(teleCodeInput);
                    teleNumber = teleNumberInput.Trim();
                    unifiedAccount = teleCode + teleNumber;
                    return;
                }

                string acc = !string.IsNullOrEmpty(billingAccount) ? billingAccount.Trim() : (!string.IsNullOrEmpty(mobileInput) ? mobileInput.Trim() : "");
                ExtractTeleCodeAndNumberFromText(acc, out teleCode, out teleNumber);
                unifiedAccount = teleCode + teleNumber;
            }
            else
            {
                string mob = !string.IsNullOrEmpty(mobileInput) ? mobileInput.Trim() : (!string.IsNullOrEmpty(billingAccount) ? billingAccount.Trim() : teleNumberInput);
                unifiedAccount = mob != null ? mob.Trim() : "";
            }
        }

        private void ExtractTeleCodeAndNumberFromText(string text, out string teleCode, out string teleNumber)
        {
            teleCode = "02";
            teleNumber = "";

            if (string.IsNullOrEmpty(text))
                return;

            text = text.Trim();

            char[] delimiters = new char[] { '-', '/', ' ', '_' };
            for (int i = 0; i < delimiters.Length; i++)
            {
                char d = delimiters[i];
                if (text.IndexOf(d) >= 0)
                {
                    string[] parts = text.Split(new char[] { d }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        teleCode = NormalizeTeleCode(parts[0]);
                        teleNumber = parts[1].Trim();
                        return;
                    }
                }
            }

            string norm = text.StartsWith("0") ? text : "0" + text;

            string[] twoDigit = new string[] { "02", "03" };
            for (int i = 0; i < twoDigit.Length; i++)
            {
                string c = twoDigit[i];
                if (norm.StartsWith(c) && norm.Length >= 9)
                {
                    teleCode = c;
                    teleNumber = norm.Substring(c.Length);
                    return;
                }
            }

            string[] threeDigit = new string[]
            {
                "013", "015", "040", "045", "046", "047", "048", "050", "055", "057",
                "062", "064", "065", "066", "068", "069", "082", "084", "086", "088",
                "092", "093", "095", "096", "097"
            };

            for (int i = 0; i < threeDigit.Length; i++)
            {
                string c = threeDigit[i];
                if (norm.StartsWith(c))
                {
                    teleCode = c;
                    teleNumber = norm.Substring(c.Length);
                    return;
                }
            }

            if (norm.Length >= 10)
            {
                teleCode = norm.Substring(0, 3);
                teleNumber = norm.Substring(3);
                return;
            }

            teleCode = "02";
            teleNumber = text;
        }

        private string NormalizeTeleCode(string code)
        {
            if (string.IsNullOrEmpty(code)) return "02";
            code = code.Trim();
            if (!code.StartsWith("0")) code = "0" + code;
            return code;
        }

        private static decimal ParseDecimal(string val)
        {
            if (string.IsNullOrEmpty(val)) return 0;
            decimal d;
            if (decimal.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out d))
                return d;
            if (decimal.TryParse(val, out d))
                return d;
            return 0;
        }

        private static int ParseInt(string val)
        {
            if (string.IsNullOrEmpty(val)) return 0;
            int i;
            if (int.TryParse(val, out i)) return i;
            return 0;
        }

        private static string ExtractAmountFromCustomerInfo(string customerInfo)
        {
            if (string.IsNullOrEmpty(customerInfo))
                return "0";

            Match match = Regex.Match(customerInfo, @"Amount due:\s*([\d,]+\.?\d*)", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                match = Regex.Match(customerInfo, @"القيمة المستحقة للفاتورة\s*([\d,]+\.?\d*)");
            }
            if (!match.Success)
            {
                string[] lines = customerInfo.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length > 0)
                {
                    string lastLine = lines[lines.Length - 1];
                    match = Regex.Match(lastLine, @"(\d[\d,]*\.?\d*)");
                }
            }

            if (match.Success)
            {
                return match.Groups[1].Value.Replace(",", "");
            }

            return "0";
        }

        #endregion

        #region 1. Public Dynamic Endpoints (Inquiry, Fees, Payment)

        [HttpPost]
        [HttpGet]
        [Route("api/telecom/{serviceId:int}/inquiry")]
        [Route("api/telecom/inquiry")]
        [Route("api/telecombills/{serviceId:int}/inquiry")]
        [Route("api/telecombills/inquiry")]
        [Route("api/TelecomBills/Inquiry")]
        public TelecomBillInquiryResponse Inquiry([FromBody] TelecomBillInquiryRequest model, int serviceId = 0, string billingAccount = "", string tele_code = "", string tele_number = "", string mobile = "", string language = "ar")
        {
            if (model == null)
            {
                model = new TelecomBillInquiryRequest
                {
                    ServiceId = serviceId > 0 ? serviceId.ToString() : null,
                    BillingAccount = billingAccount,
                    Tele_code = tele_code,
                    Tele_number = tele_number,
                    Mobile = mobile,
                    Language = language
                };
            }

            var config = ResolveConfig(serviceId, model.ServiceId, model.Data);
            if (config.ServiceId <= 0)
            {
                return new TelecomBillInquiryResponse
                {
                    Code = -1,
                    Message = "يرجى تحديد معرف الخدمة المطلوب (ServiceId Required)"
                };
            }

            UserData loginUser = new UserData().GetLoginUser(HttpContext.Current.Request);
            string lang = string.IsNullOrEmpty(model.Language) ? "ar" : model.Language;

            string teleCode = "";
            string teleNumber = "";
            string unifiedAccount = "";
            ExtractIdentifiers(config, model.BillingAccount, model.Tele_code, model.Tele_number, model.Mobile, out teleCode, out teleNumber, out unifiedAccount);

            if (string.IsNullOrEmpty(unifiedAccount))
            {
                return new TelecomBillInquiryResponse
                {
                    Code = -1,
                    Message = "يرجى إدخال رقم الحساب أو الهاتف بشكل صحيح"
                };
            }

            // التحقق من تفعيل الخدمة للمستخدم
            DataSet formDs = DB.ExecuteDataset(ConnectionString, "GetServicesForm", config.ServiceId, loginUser.AccountID);
            if (formDs != null && formDs.Tables.Count > 0 && formDs.Tables[0].Rows.Count > 0)
            {
                if (!Convert.ToBoolean(formDs.Tables[0].Rows[0]["Active"]))
                {
                    DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, lang);
                    return new TelecomBillInquiryResponse
                    {
                        Code = -1,
                        Message = dtMsg.Rows[0][1].ToString(),
                        BillingAccount = unifiedAccount,
                        ServiceId = config.ServiceId.ToString(),
                        ServiceName = config.ServiceName
                    };
                }
            }

            int denominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "[SelectDenominationId]", config.ServiceId, 0, "0"));
            Denomination D = DB_Denomination.GetDenominationsDetailsPartner(config.ServiceId, 0, "0");
            int providerRequestId = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, unifiedAccount, null, config.ServiceId, int.Parse(loginUser.UserId));

            var ctx = new TelecomRequestContext
            {
                ServiceId = config.ServiceId,
                Config = config,
                Request = model,
                User = loginUser,
                Denomination = D,
                DenominationId = denominationId,
                BillingAccount = unifiedAccount,
                TeleCode = teleCode,
                TeleNumber = teleNumber,
                Language = lang,
                ProviderRequestId = providerRequestId
            };

            // تسجيل الطلب
            Logging L = new Logging(JsonConvert.SerializeObject(loginUser) + "-ServiceId:" + config.ServiceId + "-Account:" + unifiedAccount, providerRequestId, 1);
            L.Exeucte();

            TelecomBillInquiryResponse response = null;

            try
            {
                // توجيه ديناميكي مباشر عبر Dispatch Table بناءً على ServiceID (دون Switch ودون استدعاء كائن كنترولر آخر)
                InquiryHandler handler;
                if (InquiryDispatchTable.TryGetValue(config.ServiceId, out handler))
                {
                    response = handler(ctx);
                }
                else
                {
                    response = ExecuteGenericPartnerInquiry(ctx);
                }

                if (response == null)
                {
                    response = new TelecomBillInquiryResponse
                    {
                        Code = -1,
                        Message = "تعذر الحصول على استجابة من مزود الخدمة"
                    };
                }

                response.ServiceId = config.ServiceId.ToString();
                response.ServiceName = config.ServiceName;
                response.Provider = config.ProviderName;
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

                L = new Logging(JsonConvert.SerializeObject(response), providerRequestId, 2);
                L.Exeucte();

                return response;
            }
            catch (Exception ex)
            {
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 3, int.Parse(loginUser.UserId));
                L = new Logging("Inquiry Exception: " + ex.Message, providerRequestId, 4);
                L.Exeucte();

                return new TelecomBillInquiryResponse
                {
                    Code = -1,
                    Message = "حدث خطأ أثناء تنفيذ الاستعلام: " + ex.Message,
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName
                };
            }
        }

        [HttpPost]
        [HttpGet]
        [Route("api/telecom/{serviceId:int}/fees")]
        [Route("api/telecom/fees")]
        [Route("api/telecombills/{serviceId:int}/fees")]
        [Route("api/telecombills/fees")]
        [Route("api/TelecomBills/Fees")]
        public TelecomBillFeesResponse Fees([FromBody] TelecomBillFeesRequest model, int serviceId = 0, decimal amount = 0, int brn = 0, string billingAccount = "", string tele_code = "", string tele_number = "", string mobile = "")
        {
            if (model == null)
            {
                model = new TelecomBillFeesRequest
                {
                    ServiceId = serviceId > 0 ? serviceId.ToString() : null,
                    Amount = amount,
                    Brn = brn,
                    BillingAccount = billingAccount,
                    Tele_code = tele_code,
                    Tele_number = tele_number,
                    Mobile = mobile
                };
            }

            var config = ResolveConfig(serviceId, model.ServiceId, model.Data);
            if (config.ServiceId <= 0)
            {
                return new TelecomBillFeesResponse
                {
                    Code = -1,
                    Message = "يرجى تحديد معرف الخدمة المطلوب (ServiceId Required)"
                };
            }

            UserData loginUser = new UserData().GetLoginUser(HttpContext.Current.Request);
            decimal reqAmount = model.Amount > 0 ? model.Amount : amount;

            int denominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "[SelectDenominationId]", config.ServiceId, 0, "0"));
            decimal calculatedFees = CalculateServiceFees(config.ServiceId, config.DamenServiceId, denominationId, reqAmount, int.Parse(loginUser.AccountID));
            decimal totalAmount = reqAmount + calculatedFees;

            return new TelecomBillFeesResponse
            {
                Code = 200,
                Message = "عملية ناجحة",
                Amount = reqAmount,
                Fees = calculatedFees,
                TotalAmount = totalAmount,
                Brn = model.Brn > 0 ? model.Brn : brn,
                StringBrn = (model.Brn > 0 ? model.Brn : brn).ToString(),
                ServiceId = config.ServiceId.ToString(),
                ServiceName = config.ServiceName,
                CenterID = loginUser.AccountID,
                StringFees = calculatedFees.ToString(CultureInfo.InvariantCulture),
                StringAmount = reqAmount.ToString(CultureInfo.InvariantCulture),
                StringTotalAmount = totalAmount.ToString(CultureInfo.InvariantCulture),
                StringCode = "200"
            };
        }

        [HttpPost]
        [HttpGet]
        [Route("api/telecom/{serviceId:int}/payment")]
        [Route("api/telecom/payment")]
        [Route("api/telecombills/{serviceId:int}/payment")]
        [Route("api/telecombills/payment")]
        [Route("api/TelecomBills/Payment")]
        public TelecomBillPaymentResponse Payment([FromBody] TelecomBillPaymentRequest model, int serviceId = 0, decimal amount = 0, int brn = 0, string billingAccount = "", string tele_code = "", string tele_number = "", string mobile = "", string hostTransactionId = "0", string language = "ar")
        {
            if (model == null)
            {
                model = new TelecomBillPaymentRequest
                {
                    ServiceId = serviceId > 0 ? serviceId.ToString() : null,
                    Amount = amount,
                    Brn = brn,
                    BillingAccount = billingAccount,
                    Tele_code = tele_code,
                    Tele_number = tele_number,
                    Mobile = mobile,
                    HostTransactionId = hostTransactionId,
                    Language = language
                };
            }

            var config = ResolveConfig(serviceId, model.ServiceId, model.Data);
            if (config.ServiceId <= 0)
            {
                return new TelecomBillPaymentResponse
                {
                    Code = "-1",
                    Message = "يرجى تحديد معرف الخدمة المطلوب (ServiceId Required)"
                };
            }

            UserData loginUser = new UserData().GetLoginUser(HttpContext.Current.Request);
            string lang = string.IsNullOrEmpty(model.Language) ? "ar" : model.Language;

            string teleCode = "";
            string teleNumber = "";
            string unifiedAccount = "";
            ExtractIdentifiers(config, model.BillingAccount, model.Tele_code, model.Tele_number, model.Mobile, out teleCode, out teleNumber, out unifiedAccount);

            if (string.IsNullOrEmpty(unifiedAccount))
            {
                return new TelecomBillPaymentResponse
                {
                    Code = "-1",
                    Message = "يرجى إدخال رقم الحساب أو الهاتف بشكل صحيح"
                };
            }

            // التحقق من الفارق الزمني لتجنب الدفع المكرر
            int validTime = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "ValidTimeGAPByCenterIDAndDenominationId2", unifiedAccount, loginUser.AccountID, config.ServiceId));
            if (validTime != 0)
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, lang);
                return new TelecomBillPaymentResponse
                {
                    Code = dtMsg.Rows[0][0].ToString(),
                    Message = dtMsg.Rows[0][1].ToString(),
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName
                };
            }

            decimal currentBalance = 0;
            object balObj = DB.ExecuteScalar(ConnectionString, "GetCurrentBalance", loginUser.AccountID);
            if (balObj != null)
                decimal.TryParse(balObj.ToString(), out currentBalance);

            decimal payAmount = model.Amount;
            int denomId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "[SelectDenominationId]", config.ServiceId, 0, "0"));
            decimal fees = CalculateServiceFees(config.ServiceId, config.DamenServiceId, denomId, payAmount, int.Parse(loginUser.AccountID));
            decimal totalAmount = payAmount + fees;

            if (totalAmount > currentBalance)
            {
                DataTable dtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, lang);
                return new TelecomBillPaymentResponse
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
                    ServiceName = config.ServiceName
                };
            }

            Denomination D = DB_Denomination.GetDenominationsDetailsPartner(config.ServiceId, 0, "0");
            int newRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(loginUser.AccountID), config.ServiceId, float.Parse(payAmount.ToString()), unifiedAccount, loginUser.ChannelIdentifier);
            int providerRequestId = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, unifiedAccount, model.Brn, config.ServiceId, int.Parse(loginUser.UserId));

            var ctx = new TelecomPaymentContext
            {
                ServiceId = config.ServiceId,
                Config = config,
                Request = model,
                User = loginUser,
                Denomination = D,
                DenominationId = denomId,
                BillingAccount = unifiedAccount,
                TeleCode = teleCode,
                TeleNumber = teleNumber,
                Amount = payAmount,
                Fees = fees,
                TotalAmount = totalAmount,
                Brn = model.Brn,
                NewRequestId = newRequestId,
                Language = lang,
                ProviderRequestId = providerRequestId
            };

            TelecomBillPaymentResponse paymentResponse = null;

            try
            {
                // توجيه ديناميكي مباشر للسداد عبر Dispatch Table
                PaymentHandler handler;
                if (PaymentDispatchTable.TryGetValue(config.ServiceId, out handler))
                {
                    paymentResponse = handler(ctx);
                }
                else
                {
                    paymentResponse = ExecuteGenericPartnerPayment(ctx);
                }

                if (paymentResponse == null)
                {
                    paymentResponse = new TelecomBillPaymentResponse
                    {
                        Code = "-1",
                        Message = "تعذر تنفيذ عملية السداد لدى مزود الخدمة"
                    };
                }

                paymentResponse.ServiceId = config.ServiceId.ToString();
                paymentResponse.ServiceName = config.ServiceName;
                paymentResponse.BillingAccount = unifiedAccount;
                paymentResponse.Amount = payAmount;
                paymentResponse.Fees = fees;
                paymentResponse.TotalAmount = totalAmount;
                paymentResponse.Total_Amount = totalAmount.ToString(CultureInfo.InvariantCulture);
                paymentResponse.TotalWithAddedMoney = totalAmount.ToString(CultureInfo.InvariantCulture);
                paymentResponse.AddedMoney = fees.ToString(CultureInfo.InvariantCulture);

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

                Logging L = new Logging(JsonConvert.SerializeObject(paymentResponse), providerRequestId, 4);
                L.Exeucte();

                return paymentResponse;
            }
            catch (Exception ex)
            {
                DB_Request.UpdateRequestStatus(3, newRequestId);
                DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(providerRequestId, 3, int.Parse(loginUser.UserId));

                Logging L = new Logging("Payment Exception: " + ex.Message, providerRequestId, 4);
                L.Exeucte();

                return new TelecomBillPaymentResponse
                {
                    Code = "-1",
                    Message = "حدث خطأ أثناء معالجة السداد: " + ex.Message,
                    BillingAccount = unifiedAccount,
                    ServiceId = config.ServiceId.ToString(),
                    ServiceName = config.ServiceName,
                    Amount = payAmount,
                    Fees = fees,
                    TotalAmount = totalAmount,
                    Total_Amount = totalAmount.ToString(CultureInfo.InvariantCulture),
                    TotalWithAddedMoney = totalAmount.ToString(CultureInfo.InvariantCulture),
                    AddedMoney = fees.ToString(CultureInfo.InvariantCulture)
                };
            }
        }

        #endregion

        #region 2. Explicit Orange Implementation (فواتير أورانج محمول وشركات وريسيلر)

        private static TelecomBillInquiryResponse ExecuteOrangeBillsInquiry(TelecomRequestContext ctx)
        {
            // تنفيذ استعلام أورانج محمول أفراد (Orange Mobile Bills - Service 7)
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(LocalIntermediateUrl + "/api/Orange/MobinilBillInquiry?mobile={0}&requestId={1}", ctx.BillingAccount, ctx.ProviderRequestId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var dataModel = JsonConvert.DeserializeObject<OrangeInquiryOutputDTO>(json);

                    bool isSuccess = dataModel != null && dataModel.statusCode == "100";
                    decimal billAmount = isSuccess ? (decimal.Parse(dataModel.totalDueAmount) / 100m) : 0;
                    decimal addedMoney = CalculateOrangeTierFees(billAmount);

                    if (isSuccess && dataModel.pgId != null)
                    {
                        try
                        {
                            DB.ExecuteNonQuery(ConnectionString, "mobinil_request_insert", int.Parse(ctx.User.AccountID), ctx.BillingAccount, dataModel.pgId, billAmount);
                        }
                        catch { }
                    }

                    int brnVal = ParseInt(dataModel?.pgId);

                    return new TelecomBillInquiryResponse
                    {
                        Code = isSuccess ? 200 : -1,
                        Message = isSuccess ? "عملية ناجحة" : (dataModel?.statusDescription ?? "فشل الاستعلام من أورانج"),
                        BillingAccount = ctx.BillingAccount,
                        CustomerName = ctx.BillingAccount,
                        Amount = billAmount,
                        fees = addedMoney,
                        TotalAmount = billAmount + addedMoney,
                        Brn = brnVal,
                        StringBrn = dataModel?.pgId,
                        ProviderFooter = ctx.Config.ProviderFooter,
                        Invoices = new List<Invoices>
                        {
                            new Invoices { Amount = billAmount, openAmount = billAmount, Sequence = 1 }
                        },
                        RawResponse = dataModel
                    };
                }
            }
            catch
            {
                return ExecuteGenericDamenInquiry(ctx);
            }
        }

        private static TelecomBillPaymentResponse ExecuteOrangeBillsPayment(TelecomPaymentContext ctx)
        {
            // تنفيذ سداد أورانج محمول أفراد (Orange Mobile Payment - Service 7)
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(GatewayBaseUrl + "/api/Orange/MobinilBillPayment?mobile={0}&totalAmount={1}&requesId={2}", ctx.BillingAccount, ctx.Amount, ctx.NewRequestId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var dataModel = JsonConvert.DeserializeObject<OrangePaymentOutputDTO>(json);

                    bool isSuccess = dataModel != null && (dataModel.statusCode == "100" || dataModel.statusCode == "101");
                    string code = isSuccess ? "200" : (dataModel?.statusCode ?? "-1");
                    string msg = isSuccess ? "عملية ناجحة" : (dataModel?.statusDescription ?? "فشلت عملية سداد أورانج");

                    if (isSuccess)
                    {
                        try
                        {
                            int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "Mobinil_egypt_sendMagic", "", ctx.BillingAccount, DateTime.Now.ToString(), ctx.Amount, ctx.Fees, 1, int.Parse(ctx.User.UserId), "", dataModel.pgId));
                            DB.ExecuteScalar(ConnectionString, "Etisalat_pay_update", "Success", 7, depositId);
                            string transId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                            new Commission(int.Parse(transId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();

                            return new TelecomBillPaymentResponse
                            {
                                Code = "200",
                                Message = msg,
                                BillingAccount = ctx.BillingAccount,
                                TransactionId = transId,
                                ProviderTransactionID = dataModel.pgId,
                                ProviderPaymentID = dataModel.pgId,
                                Amount = ctx.Amount,
                                Fees = ctx.Fees,
                                TotalAmount = ctx.TotalAmount,
                                Total_Amount = ctx.TotalAmount.ToString(),
                                TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                                AddedMoney = ctx.Fees.ToString(),
                                AddedTime = DateTime.Now.ToString(),
                                ProviderFooter = ctx.Config.ProviderFooter,
                                RawResponse = dataModel
                            };
                        }
                        catch { }
                    }

                    return new TelecomBillPaymentResponse
                    {
                        Code = code,
                        Message = msg,
                        BillingAccount = ctx.BillingAccount,
                        Amount = ctx.Amount,
                        Fees = ctx.Fees,
                        TotalAmount = ctx.TotalAmount,
                        Total_Amount = ctx.TotalAmount.ToString(),
                        TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                        AddedMoney = ctx.Fees.ToString(),
                        ProviderFooter = ctx.Config.ProviderFooter,
                        RawResponse = dataModel
                    };
                }
            }
            catch
            {
                return ExecuteGenericDamenPayment(ctx);
            }
        }

        private static TelecomBillInquiryResponse ExecuteOrangeCorporateInquiry(TelecomRequestContext ctx)
        {
            // استعلام أورانج شركات (Orange Corporate - Service 250)
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(LocalIntermediateUrl + "/api/Momken/OrangeCorporateInquiry?CustomerID={0}&requestId={1}", ctx.BillingAccount, ctx.ProviderRequestId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var mob = JsonConvert.DeserializeObject<Mobinil>(json);

                    bool isSuccess = mob != null && (mob.Code == "200" || mob.Code == "1");
                    decimal billAmount = isSuccess ? ParseDecimal(mob.Amount) : 0;
                    decimal addedMoney = CalculateOrangeTierFees(billAmount);

                    return new TelecomBillInquiryResponse
                    {
                        Code = isSuccess ? 200 : ParseInt(mob?.Code),
                        Message = isSuccess ? "عملية ناجحة" : (mob?.Message ?? "فشل استعلام أورانج شركات"),
                        BillingAccount = ctx.BillingAccount,
                        CustomerName = ctx.BillingAccount,
                        Amount = billAmount,
                        fees = addedMoney,
                        TotalAmount = billAmount + addedMoney,
                        Brn = ParseInt(mob?.Request_id),
                        StringBrn = mob?.Request_id,
                        ProviderFooter = ctx.Config.ProviderFooter,
                        Invoices = new List<Invoices>
                        {
                            new Invoices { Amount = billAmount, openAmount = billAmount, Sequence = 1 }
                        },
                        RawResponse = mob
                    };
                }
            }
            catch
            {
                return ExecuteOrangeBillsInquiry(ctx);
            }
        }

        private static TelecomBillPaymentResponse ExecuteOrangeCorporatePayment(TelecomPaymentContext ctx)
        {
            // سداد أورانج شركات (Orange Corporate Payment - Service 250)
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(GatewayBaseUrl + "/api/Momken/OrangeCorporatePayment?CustomerID={0}&totalAmount={1}&requesId={2}", ctx.BillingAccount, ctx.Amount, ctx.NewRequestId);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var mob = JsonConvert.DeserializeObject<Mobinil>(json);

                    bool isSuccess = mob != null && (mob.Code == "200" || mob.Code == "1");
                    string code = isSuccess ? "200" : (mob?.Code ?? "-1");
                    string msg = isSuccess ? "عملية ناجحة" : (mob?.Message ?? "فشلت عملية سداد أورانج شركات");

                    if (isSuccess)
                    {
                        try
                        {
                            int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "Mobinil_egypt_sendMagic", "", ctx.BillingAccount, DateTime.Now.ToString(), ctx.Amount, ctx.Fees, 1, int.Parse(ctx.User.UserId), "", mob.TransactionId));
                            DB.ExecuteScalar(ConnectionString, "Etisalat_pay_update", "Success", 7, depositId);
                            string transId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                            new Commission(int.Parse(transId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();

                            return new TelecomBillPaymentResponse
                            {
                                Code = "200",
                                Message = msg,
                                BillingAccount = ctx.BillingAccount,
                                TransactionId = transId,
                                ProviderTransactionID = mob.TransactionId ?? transId,
                                ProviderPaymentID = mob.TransactionId ?? transId,
                                Amount = ctx.Amount,
                                Fees = ctx.Fees,
                                TotalAmount = ctx.TotalAmount,
                                Total_Amount = ctx.TotalAmount.ToString(),
                                TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                                AddedMoney = ctx.Fees.ToString(),
                                AddedTime = DateTime.Now.ToString(),
                                ProviderFooter = ctx.Config.ProviderFooter,
                                RawResponse = mob
                            };
                        }
                        catch { }
                    }

                    return new TelecomBillPaymentResponse
                    {
                        Code = code,
                        Message = msg,
                        BillingAccount = ctx.BillingAccount,
                        Amount = ctx.Amount,
                        Fees = ctx.Fees,
                        TotalAmount = ctx.TotalAmount,
                        Total_Amount = ctx.TotalAmount.ToString(),
                        TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                        AddedMoney = ctx.Fees.ToString(),
                        ProviderFooter = ctx.Config.ProviderFooter,
                        RawResponse = mob
                    };
                }
            }
            catch
            {
                return ExecuteOrangeBillsPayment(ctx);
            }
        }

        private static TelecomBillInquiryResponse ExecuteOrangeResellerInquiry(TelecomRequestContext ctx)
        {
            // استعلام أورانج ريسيلر (Orange Reseller - Service 49)
            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/Momken/OrangeResellerInquiry?account={0}");
        }

        private static TelecomBillPaymentResponse ExecuteOrangeResellerPayment(TelecomPaymentContext ctx)
        {
            // سداد أورانج ريسيلر (Orange Reseller - Service 49)
            return ExecuteGenericDamenPayment(ctx);
        }

        private static decimal CalculateOrangeTierFees(decimal billAmount)
        {
            if (billAmount >= 1 && billAmount <= 100) return 4.5m;
            if (billAmount > 100 && billAmount <= 125) return 5.5m;
            if (billAmount > 125 && billAmount <= 150) return 6m;
            if (billAmount > 150 && billAmount <= 175) return 6.5m;
            if (billAmount > 175 && billAmount <= 200) return 7m;
            if (billAmount > 200 && billAmount <= 250) return 8m;
            if (billAmount > 250 && billAmount <= 350) return 9m;
            if (billAmount > 350 && billAmount <= 500) return 12m;
            if (billAmount > 500 && billAmount <= 1000) return 14m;
            if (billAmount > 1000 && billAmount <= 5000) return 17m;
            if (billAmount > 5000) return 20m;
            return 4.5m;
        }

        #endregion

        #region 3. Explicit ADSL Implementation (فواتير الإنترنت المنزلي - WE, Orange, Etisalat, Vodafone)

        private static TelecomBillInquiryResponse ExecuteWeDslInquiry(TelecomRequestContext ctx)
        {
            // استعلام وي إنترنت منزلي (TE Data / WE DSL - Service 2)
            if (ctx.Denomination != null && ctx.Denomination.Partner == 15)
            {
                return ExecuteGenericDamenInquiry(ctx);
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(GatewayBaseUrl + "/api/Momken/TEDataBillInquiry?Tele_code={0}&Tele_number={1}", ctx.TeleCode, ctx.TeleNumber);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var jObj = JObject.Parse(json);

                    decimal amount = ParseDecimal(jObj["invoiceTotal"] != null ? jObj["invoiceTotal"].ToString() : (jObj["Amount"] != null ? jObj["Amount"].ToString() : "0"));
                    decimal fees = ParseDecimal(jObj["addedmoney"] != null ? jObj["addedmoney"].ToString() : "0");
                    string brn = jObj["brn"] != null ? jObj["brn"].ToString() : (jObj["Request_id"] != null ? jObj["Request_id"].ToString() : "0");
                    string code = jObj["returnCode"] != null ? jObj["returnCode"].ToString() : (jObj["Code"] != null ? jObj["Code"].ToString() : "200");
                    string msg = jObj["message"] != null ? jObj["message"].ToString() : "عملية ناجحة";

                    return new TelecomBillInquiryResponse
                    {
                        Code = code == "200" ? 200 : ParseInt(code),
                        Message = msg,
                        BillingAccount = ctx.BillingAccount,
                        CustomerName = jObj["accountName"] != null ? jObj["accountName"].ToString() : ctx.BillingAccount,
                        Amount = amount,
                        fees = fees,
                        TotalAmount = amount + fees,
                        Brn = ParseInt(brn),
                        StringBrn = brn,
                        ProviderFooter = ctx.Config.ProviderFooter,
                        Invoices = new List<Invoices>
                        {
                            new Invoices { Amount = amount, openAmount = amount, Sequence = 1 }
                        },
                        RawResponse = jObj
                    };
                }
            }
            catch
            {
                return ExecuteGenericDamenInquiry(ctx);
            }
        }

        private static TelecomBillPaymentResponse ExecuteWeDslPayment(TelecomPaymentContext ctx)
        {
            // سداد وي إنترنت منزلي (WE DSL - Service 2)
            if (ctx.Denomination != null && ctx.Denomination.Partner == 15)
            {
                return ExecuteGenericDamenPayment(ctx);
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(GatewayBaseUrl + "/api/Momken/TEDataBillPayment?Tele_code={0}&Tele_number={1}&Amount={2}", ctx.TeleCode, ctx.TeleNumber, ctx.Amount);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var jObj = JObject.Parse(json);

                    string code = jObj["returnCode"] != null ? jObj["returnCode"].ToString() : (jObj["Code"] != null ? jObj["Code"].ToString() : "200");
                    string msg = jObj["message"] != null ? jObj["message"].ToString() : "عملية ناجحة";
                    string transId = ctx.NewRequestId.ToString();

                    if (code == "200")
                    {
                        try
                        {
                            int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "Tedata_send", "", ctx.BillingAccount, DateTime.Now.ToString(), ctx.Amount, ctx.Fees, 1, int.Parse(ctx.User.UserId), "", ctx.NewRequestId));
                            transId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                            new Commission(int.Parse(transId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();
                        }
                        catch { }
                    }

                    return new TelecomBillPaymentResponse
                    {
                        Code = code,
                        Message = msg,
                        BillingAccount = ctx.BillingAccount,
                        TransactionId = transId,
                        ProviderTransactionID = transId,
                        ProviderPaymentID = transId,
                        Amount = ctx.Amount,
                        Fees = ctx.Fees,
                        TotalAmount = ctx.TotalAmount,
                        Total_Amount = ctx.TotalAmount.ToString(),
                        TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                        AddedMoney = ctx.Fees.ToString(),
                        AddedTime = DateTime.Now.ToString(),
                        ProviderFooter = ctx.Config.ProviderFooter,
                        RawResponse = jObj
                    };
                }
            }
            catch
            {
                return ExecuteGenericDamenPayment(ctx);
            }
        }

        private static TelecomBillInquiryResponse ExecuteOrangeDslInquiry(TelecomRequestContext ctx)
        {
            // استعلام أورانج إنترنت منزلي (Link Egypt / Orange DSL - Service 22)
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(LocalIntermediateUrl + "/api/Momken/LinkBillInquiry?Tele_code={0}&Tele_number={1}", ctx.TeleCode, ctx.TeleNumber);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var link = JsonConvert.DeserializeObject<Linkdsl>(json);

                    bool isSuccess = link != null && link.Code == "200";
                    decimal billAmount = isSuccess ? ParseDecimal(link.Amount) : 0;
                    decimal fees = 2.5m;

                    return new TelecomBillInquiryResponse
                    {
                        Code = isSuccess ? 200 : ParseInt(link?.Code),
                        Message = isSuccess ? "عملية ناجحة" : (link?.Message ?? "فشل استعلام أورانج DSL"),
                        BillingAccount = ctx.BillingAccount,
                        CustomerName = link?.Customer_name ?? ctx.BillingAccount,
                        Amount = billAmount,
                        fees = fees,
                        TotalAmount = billAmount + fees,
                        Brn = ParseInt(link?.TransactionId),
                        StringBrn = link?.TransactionId,
                        ProviderFooter = ctx.Config.ProviderFooter,
                        Invoices = new List<Invoices>
                        {
                            new Invoices { Amount = billAmount, openAmount = billAmount, Sequence = 1 }
                        },
                        RawResponse = link
                    };
                }
            }
            catch
            {
                return ExecuteGenericDamenInquiry(ctx);
            }
        }

        private static TelecomBillPaymentResponse ExecuteOrangeDslPayment(TelecomPaymentContext ctx)
        {
            // سداد أورانج إنترنت منزلي (Link Egypt / Orange DSL - Service 22)
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(GatewayBaseUrl + "/api/Momken/LinkBillPayment?Tele_code={0}&Tele_number={1}&totalAmount={2}", ctx.TeleCode, ctx.TeleNumber, ctx.Amount);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var link = JsonConvert.DeserializeObject<Linkdsl>(json);

                    bool isSuccess = link != null && link.Code == "200";
                    string transId = ctx.NewRequestId.ToString();

                    if (isSuccess)
                    {
                        try
                        {
                            int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "Link_egypt_sendMagic", "", ctx.BillingAccount, DateTime.Now.ToString(), ctx.Amount, ctx.Fees, 1, int.Parse(ctx.User.UserId), "", ctx.NewRequestId));
                            transId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                            new Commission(int.Parse(transId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();
                        }
                        catch { }
                    }

                    return new TelecomBillPaymentResponse
                    {
                        Code = isSuccess ? "200" : (link?.Code ?? "-1"),
                        Message = isSuccess ? "عملية ناجحة" : (link?.Message ?? "فشلت عملية سداد أورانج DSL"),
                        BillingAccount = ctx.BillingAccount,
                        TransactionId = transId,
                        ProviderTransactionID = link?.TransactionId ?? transId,
                        ProviderPaymentID = link?.TransactionId ?? transId,
                        Amount = ctx.Amount,
                        Fees = ctx.Fees,
                        TotalAmount = ctx.TotalAmount,
                        Total_Amount = ctx.TotalAmount.ToString(),
                        TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                        AddedMoney = ctx.Fees.ToString(),
                        AddedTime = DateTime.Now.ToString(),
                        ProviderFooter = ctx.Config.ProviderFooter,
                        RawResponse = link
                    };
                }
            }
            catch
            {
                return ExecuteGenericDamenPayment(ctx);
            }
        }

        private static TelecomBillInquiryResponse ExecuteEtisalatDslInquiry(TelecomRequestContext ctx)
        {
            // استعلام اتصالات إنترنت منزلي (Etisalat DSL - Service 24)
            // دعم البوابة المباشرة لضامن (ser_id 522) مع التوجيه الاحتياطي لـ Momken
            try
            {
                var damenResp = ExecuteDamenInquiryDirect(ctx, 522, "etisalat_inquire", "customer_number");
                if (damenResp != null && damenResp.Code == 200)
                    return damenResp;
            }
            catch { }

            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/Momken/EtisalatBillInquiry?requestID=" + ctx.ProviderRequestId + "&serviceType=int&mobile={0}");
        }

        private static TelecomBillPaymentResponse ExecuteEtisalatDslPayment(TelecomPaymentContext ctx)
        {
            // سداد اتصالات إنترنت منزلي (Etisalat DSL - Service 24)
            try
            {
                var damenPay = ExecuteDamenPaymentDirect(ctx, 522, "etisalat_pay", "customer_number");
                if (damenPay != null && damenPay.Code == "200")
                    return damenPay;
            }
            catch { }

            return ExecuteGenericDamenPayment(ctx);
        }

        private static TelecomBillInquiryResponse ExecuteVodafoneDslInquiry(TelecomRequestContext ctx)
        {
            // استعلام فودافون إنترنت منزلي (Vodafone DSL - Service 198)
            try
            {
                var damenResp = ExecuteDamenInquiryDirect(ctx, 1934, "BillInqRq", "customer_number");
                if (damenResp != null && damenResp.Code == 200)
                    return damenResp;
            }
            catch { }

            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/MomkenDSL/VodafoneDSLInquiry?Tele_code={0}&Tele_number={1}");
        }

        private static TelecomBillPaymentResponse ExecuteVodafoneDslPayment(TelecomPaymentContext ctx)
        {
            // سداد فودافون إنترنت منزلي (Vodafone DSL - Service 198)
            try
            {
                var damenPay = ExecuteDamenPaymentDirect(ctx, 1934, "PmtAddRq", "customer_number");
                if (damenPay != null && damenPay.Code == "200")
                {
                    try
                    {
                        int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "vodafone_Int_sendMagic", "", ctx.BillingAccount, DateTime.Now.ToString(), ctx.Amount, ctx.Fees, 1, int.Parse(ctx.User.UserId), "", damenPay.TransactionId));
                        string dbTransId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                        damenPay.TransactionId = dbTransId;
                        new Commission(int.Parse(dbTransId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();
                    }
                    catch { }
                    return damenPay;
                }
            }
            catch { }

            return ExecuteGenericDamenPayment(ctx);
        }

        private static TelecomBillInquiryResponse ExecuteWeExtraQuotaInquiry(TelecomRequestContext ctx)
        {
            // استعلام وباقات وي إضافية (WE Extra Quota - Service 143)
            var response = new TelecomBillInquiryResponse
            {
                Code = 200,
                Message = "عملية ناجحة",
                BillingAccount = ctx.BillingAccount,
                ProviderFooter = ctx.Config.ProviderFooter,
                Packages = new List<ExtraQuotaPackage>()
            };

            // 1. استرجاع الباقات المتاحة من قاعدة البيانات المحلية
            try
            {
                DataSet ds = DB.ExecuteDataset(ConnectionString, CommandType.Text, "Select * from [WE_ExtraQuotaPackages] where Active=1");
                if (ds != null && ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        var row = ds.Tables[0].Rows[i];
                        response.Packages.Add(new ExtraQuotaPackage
                        {
                            PackageId = Convert.ToString(row["Id"]),
                            Package_Name = Convert.ToString(row["QuotaTopUpPackage"]),
                            Price = (decimal.Parse(row["AmountInPiasters"].ToString()) / 100m).ToString(CultureInfo.InvariantCulture)
                        });
                    }
                }
            }
            catch { }

            // 2. محاولة جلب الباقات المحدثة ديناميكياً من البوابة
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(GatewayBaseUrl + "/api/Momken/TedataExtraQuotaInquiry?Tele_code={0}&Tele_number={1}", ctx.TeleCode, ctx.TeleNumber);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var packageList = JsonConvert.DeserializeObject<TeDataExtraQuotaPackageList>(json);
                    if (packageList != null && packageList.Code == "200" && packageList.Packages != null && packageList.Packages.Count > 0)
                    {
                        response.Packages = packageList.Packages;
                    }
                }
            }
            catch { }

            return response;
        }

        private static TelecomBillPaymentResponse ExecuteWeExtraQuotaPayment(TelecomPaymentContext ctx)
        {
            // سداد باقات وي إضافية (WE Extra Quota - Service 143)
            try
            {
                var damenPay = ExecuteDamenPaymentDirect(ctx, 636, "extra_quota_pay", "customer_number");
                if (damenPay != null && damenPay.Code == "200")
                    return damenPay;
            }
            catch { }

            return ExecuteGenericDamenPayment(ctx);
        }

        #endregion

        #region 4. Explicit Landline & Mobile Implementation (الأرضي وفودافون واتصالات ووي)

        private static TelecomBillInquiryResponse ExecuteLandlineInquiry(TelecomRequestContext ctx)
        {
            // استعلام المصرية للاتصالات - فواتير الأرضي (Service 1)
            try
            {
                var damenResp = ExecuteDamenInquiryDirect(ctx, 856, "bill_inq", "customer_number");
                if (damenResp != null && damenResp.Code == 200)
                    return damenResp;
            }
            catch { }

            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/MomkenDSL/TelecomEgyptDSLInquiry?Tele_code={0}&Tele_number={1}&provider_company=1");
        }

        private static TelecomBillPaymentResponse ExecuteLandlinePayment(TelecomPaymentContext ctx)
        {
            // سداد المصرية للاتصالات - فواتير الأرضي (Service 1)
            try
            {
                var damenPay = ExecuteDamenPaymentDirect(ctx, 856, "bill_pay", "customer_number");
                if (damenPay != null && damenPay.Code == "200")
                {
                    try
                    {
                        int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "Telecom_egypt_send_apiMagic", "", ctx.BillingAccount, DateTime.Now.ToString(), ctx.Amount, ctx.Fees, 1, int.Parse(ctx.User.UserId), "", "", ctx.NewRequestId, damenPay.TransactionId));
                        string dbTransId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                        damenPay.TransactionId = dbTransId;
                        new Commission(int.Parse(dbTransId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();
                    }
                    catch { }
                    return damenPay;
                }
            }
            catch { }

            return ExecuteGenericDamenPayment(ctx);
        }

        private static TelecomBillInquiryResponse ExecuteVodafoneMobileInquiry(TelecomRequestContext ctx)
        {
            // استعلام فودافون محمول (Service 26)
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = GatewayBaseUrl + "/api/Damen/Inquiry";

                var fields = new Dictionary<string, string>();
                fields["customer_number"] = ctx.BillingAccount;

                var req = new InquiryGenericDTO.DamenInquiryRequestRootDTO
                {
                    ser_id = "1592",
                    request_type = "I",
                    request_name = "BillInqRq",
                    serviceDataFileds = fields
                };

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(req));
                }

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var responseDto = JsonConvert.DeserializeObject<InquiryGenericDTO.DamenInquiryResponseRootDTO>(json);

                    if (responseDto != null && responseDto.status?.level == "0")
                    {
                        string customerInfo = responseDto.result?.userServiceDataFileds != null && responseDto.result.userServiceDataFileds.ContainsKey("customer_info")
                            ? responseDto.result.userServiceDataFileds["customer_info"] : "";
                        decimal amount = ParseDecimal(ExtractAmountFromCustomerInfo(customerInfo));
                        decimal fees = amount > 0 ? GetDamenServiceChargeDirect(1886, amount) : 0;
                        int brnVal = ParseInt(responseDto.result?.inquire_id);

                        return new TelecomBillInquiryResponse
                        {
                            Code = 200,
                            Message = responseDto.status?.msg?.UserMessageAr ?? "عملية ناجحة",
                            BillingAccount = ctx.BillingAccount,
                            CustomerName = ctx.BillingAccount,
                            Amount = amount,
                            fees = fees,
                            TotalAmount = amount + fees,
                            Brn = brnVal,
                            StringBrn = responseDto.result?.inquire_id,
                            ProviderFooter = ctx.Config.ProviderFooter,
                            Invoices = new List<Invoices>
                            {
                                new Invoices { Amount = amount, openAmount = amount, Sequence = 1 }
                            },
                            RawResponse = responseDto
                        };
                    }
                }
            }
            catch { }

            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/Momken/VodafoneBillInquiry?mobile={0}");
        }

        private static TelecomBillPaymentResponse ExecuteVodafoneMobilePayment(TelecomPaymentContext ctx)
        {
            // سداد فودافون محمول (Service 26)
            try
            {
                var damenPay = ExecuteDamenPaymentDirect(ctx, 1592, "PmtAddRq", "customer_number");
                if (damenPay != null && damenPay.Code == "200")
                    return damenPay;
            }
            catch { }

            return ExecuteGenericDamenPayment(ctx);
        }

        private static TelecomBillInquiryResponse ExecuteEtisalatMobileInquiry(TelecomRequestContext ctx)
        {
            // استعلام اتصالات محمول (Service 29)
            try
            {
                var damenResp = ExecuteDamenInquiryDirect(ctx, 412, "etisalat_inquire", "customer_number");
                if (damenResp != null && damenResp.Code == 200)
                    return damenResp;
            }
            catch { }

            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/Momken/EtisalatBillInquiry?requestID=" + ctx.ProviderRequestId + "&serviceType=mob&mobile={0}");
        }

        private static TelecomBillPaymentResponse ExecuteEtisalatMobilePayment(TelecomPaymentContext ctx)
        {
            // سداد اتصالات محمول (Service 29)
            try
            {
                var damenPay = ExecuteDamenPaymentDirect(ctx, 412, "etisalat_pay", "customer_number");
                if (damenPay != null && damenPay.Code == "200")
                    return damenPay;
            }
            catch { }

            return ExecuteGenericDamenPayment(ctx);
        }

        private static TelecomBillInquiryResponse ExecuteWeMobileInquiry(TelecomRequestContext ctx)
        {
            // استعلام وي محمول (Service 638)
            try
            {
                var damenResp = ExecuteDamenInquiryDirect(ctx, 627, "bill_inq", "customer_number");
                if (damenResp != null && damenResp.Code == 200)
                    return damenResp;
            }
            catch { }

            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/Momken/WEBillInquiry?serviceID=638&mobile={0}");
        }

        private static TelecomBillPaymentResponse ExecuteWeMobilePayment(TelecomPaymentContext ctx)
        {
            // سداد وي محمول (Service 638)
            try
            {
                var damenPay = ExecuteDamenPaymentDirect(ctx, 627, "bill_pay", "customer_number");
                if (damenPay != null && damenPay.Code == "200")
                    return damenPay;
            }
            catch { }

            return ExecuteGenericDamenPayment(ctx);
        }

        #endregion

        #region 5. Generic Gateway Engines (Damen, Momken)

        private static TelecomBillInquiryResponse ExecuteDamenInquiryDirect(TelecomRequestContext ctx, int damenServId, string requestName, string fieldKey)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = GatewayBaseUrl + "/api/Damen/Inquiry";

                var fields = new Dictionary<string, string>();
                fields[fieldKey] = ctx.BillingAccount;

                var req = new InquiryGenericDTO.DamenInquiryRequestRootDTO
                {
                    ser_id = damenServId.ToString(),
                    request_type = "I",
                    request_name = requestName,
                    serviceDataFileds = fields
                };

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(req));
                }

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string jsonResponse = streamReader.ReadToEnd();
                    var responseDto = JsonConvert.DeserializeObject<InquiryGenericDTO.DamenInquiryResponseRootDTO>(jsonResponse);

                    if (responseDto != null)
                    {
                        bool isSuccess = responseDto.status?.level == "0";
                        int code = isSuccess ? 200 : ParseInt(responseDto.status?.code);
                        string msg = responseDto.status?.msg?.UserMessageAr ?? responseDto.status?.msg?.UserMessage;

                        string customerName = ctx.BillingAccount;
                        decimal billAmount = 0;

                        if (responseDto.result?.userServiceDataFileds != null)
                        {
                            var uFields = responseDto.result.userServiceDataFileds;
                            if (uFields.ContainsKey("customer_name")) customerName = uFields["customer_name"];
                            else if (uFields.ContainsKey("CustomerName")) customerName = uFields["CustomerName"];
                            else if (uFields.ContainsKey("customer_info")) customerName = uFields["customer_info"];

                            string amtStr = "";
                            if (uFields.ContainsKey("billing_amount")) amtStr = uFields["billing_amount"];
                            else if (uFields.ContainsKey("amount")) amtStr = uFields["amount"];
                            else if (uFields.ContainsKey("current_amount")) amtStr = uFields["current_amount"];
                            else if (uFields.ContainsKey("TotalAmount")) amtStr = uFields["TotalAmount"];

                            billAmount = ParseDecimal(amtStr);
                        }

                        decimal fees = billAmount > 0 ? GetDamenServiceChargeDirect(damenServId, billAmount) : 0;
                        decimal total = billAmount + fees;
                        int brnVal = ParseInt(responseDto.result?.inquire_id);

                        return new TelecomBillInquiryResponse
                        {
                            Code = code,
                            Message = msg,
                            BillingAccount = ctx.BillingAccount,
                            CustomerName = customerName,
                            Amount = billAmount,
                            fees = fees,
                            TotalAmount = total,
                            Brn = brnVal,
                            StringBrn = responseDto.result?.inquire_id,
                            ProviderFooter = ctx.Config.ProviderFooter,
                            Invoices = new List<Invoices>
                            {
                                new Invoices { Amount = billAmount, openAmount = billAmount, Sequence = 1 }
                            },
                            RawResponse = responseDto
                        };
                    }
                }
            }
            catch { }

            return null;
        }

        private static TelecomBillPaymentResponse ExecuteDamenPaymentDirect(TelecomPaymentContext ctx, int damenServId, string requestName, string fieldKey)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = GatewayBaseUrl + "/api/Damen/Payment";

                var fields = new Dictionary<string, string>();
                fields[fieldKey] = ctx.BillingAccount;
                fields["amount"] = ctx.Amount.ToString(CultureInfo.InvariantCulture);
                fields["service_charge"] = ctx.Fees.ToString(CultureInfo.InvariantCulture);

                var req = new PamentGenericDTO.DamenPaymentRequestRootDTO
                {
                    ser_id = damenServId.ToString(),
                    request_type = "P",
                    request_name = requestName,
                    serviceDataFileds = fields,
                    inquire_id = ctx.Brn > 0 ? ctx.Brn.ToString() : ctx.NewRequestId.ToString(),
                    entity_transaction_id = ctx.NewRequestId.ToString()
                };

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(req));
                }

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string jsonResponse = streamReader.ReadToEnd();
                    var responseDto = JsonConvert.DeserializeObject<PamentGenericDTO.DamenPaymentResponseRootDTO>(jsonResponse);

                    if (responseDto != null)
                    {
                        bool isSuccess = responseDto.status?.level == "0";
                        string code = isSuccess ? "200" : (responseDto.status?.code ?? "-1");
                        string msg = responseDto.status?.msg?.UserMessageAr ?? responseDto.status?.msg?.UserMessage;
                        string transId = responseDto.result?.formatedReferance_id ?? responseDto.result?.referance_id ?? ctx.NewRequestId.ToString();

                        if (isSuccess)
                        {
                            try
                            {
                                int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "[ABA_SendMagic]", ctx.BillingAccount, ctx.Amount.ToString(), ctx.Fees, 1, int.Parse(ctx.User.UserId), ctx.BillingAccount, 0, msg, ctx.Config.ServiceId + "-" + ctx.NewRequestId, transId, "", 0));
                                string dbTransId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                                transId = dbTransId;
                                new Commission(int.Parse(dbTransId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();
                            }
                            catch { }
                        }

                        return new TelecomBillPaymentResponse
                        {
                            Code = code,
                            Message = msg,
                            BillingAccount = ctx.BillingAccount,
                            TransactionId = transId,
                            ProviderTransactionID = transId,
                            ProviderPaymentID = transId,
                            Amount = ctx.Amount,
                            Fees = ctx.Fees,
                            TotalAmount = ctx.TotalAmount,
                            Total_Amount = ctx.TotalAmount.ToString(),
                            TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                            AddedMoney = ctx.Fees.ToString(),
                            AddedTime = DateTime.Now.ToString(),
                            ProviderFooter = ctx.Config.ProviderFooter,
                            RawResponse = responseDto
                        };
                    }
                }
            }
            catch { }

            return null;
        }

        private static TelecomBillInquiryResponse ExecuteGenericMomkenOrDamenInquiry(TelecomRequestContext ctx, string momkenPath)
        {
            int partner = ctx.Denomination != null ? ctx.Denomination.Partner : 15;
            if (partner == 15)
            {
                return ExecuteGenericDamenInquiry(ctx);
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = "";
                if (ctx.Config.IsLandline)
                    url = string.Format(GatewayBaseUrl + momkenPath, ctx.TeleCode, ctx.TeleNumber);
                else
                    url = string.Format(GatewayBaseUrl + momkenPath, ctx.BillingAccount);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string json = streamReader.ReadToEnd();
                    var jObj = JObject.Parse(json);

                    string codeStr = jObj["Code"] != null ? jObj["Code"].ToString() : (jObj["code"] != null ? jObj["code"].ToString() : (jObj["returnCode"] != null ? jObj["returnCode"].ToString() : "200"));
                    string msgStr = jObj["Message"] != null ? jObj["Message"].ToString() : (jObj["message"] != null ? jObj["message"].ToString() : "عملية ناجحة");
                    string amtStr = jObj["Amount"] != null ? jObj["Amount"].ToString() : (jObj["amount"] != null ? jObj["amount"].ToString() : (jObj["invoiceTotal"] != null ? jObj["invoiceTotal"].ToString() : "0"));
                    string feesStr = jObj["AddedMoney"] != null ? jObj["AddedMoney"].ToString() : (jObj["addedmoney"] != null ? jObj["addedmoney"].ToString() : "0");
                    string brnStr = jObj["brn"] != null ? jObj["brn"].ToString() : (jObj["Brn"] != null ? jObj["Brn"].ToString() : (jObj["Request_id"] != null ? jObj["Request_id"].ToString() : "0"));

                    decimal billAmount = ParseDecimal(amtStr);
                    decimal fees = ParseDecimal(feesStr);
                    if (fees == 0 && billAmount > 0)
                        fees = GetDamenServiceChargeDirect(ctx.Config.DamenServiceId > 0 ? ctx.Config.DamenServiceId : ctx.Config.ServiceId, billAmount);

                    int code = ParseInt(codeStr);
                    if (code == 0 && (msgStr.Contains("ناجح") || msgStr.ToLower().Contains("success"))) code = 200;

                    return new TelecomBillInquiryResponse
                    {
                        Code = code,
                        Message = msgStr,
                        BillingAccount = ctx.BillingAccount,
                        CustomerName = jObj["accountName"] != null ? jObj["accountName"].ToString() : ctx.BillingAccount,
                        Amount = billAmount,
                        fees = fees,
                        TotalAmount = billAmount + fees,
                        Brn = ParseInt(brnStr),
                        StringBrn = brnStr,
                        ProviderFooter = ctx.Config.ProviderFooter,
                        Invoices = new List<Invoices>
                        {
                            new Invoices { Amount = billAmount, openAmount = billAmount, Sequence = 1 }
                        },
                        RawResponse = jObj
                    };
                }
            }
            catch
            {
                return ExecuteGenericDamenInquiry(ctx);
            }
        }

        private static TelecomBillInquiryResponse ExecuteGenericPartnerInquiry(TelecomRequestContext ctx)
        {
            int partner = ctx.Denomination != null ? ctx.Denomination.Partner : 15;
            if (partner == 15) return ExecuteGenericDamenInquiry(ctx);
            return ExecuteGenericMomkenOrDamenInquiry(ctx, "/api/Momken/BillInquiry?serviceId=" + ctx.Config.ServiceId);
        }

        private static TelecomBillPaymentResponse ExecuteGenericPartnerPayment(TelecomPaymentContext ctx)
        {
            return ExecuteGenericDamenPayment(ctx);
        }

        private static TelecomBillInquiryResponse ExecuteGenericDamenInquiry(TelecomRequestContext ctx)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = GatewayBaseUrl + "/api/Damen/Inquiry";

                int damenServId = ctx.Config.DamenServiceId > 0 ? ctx.Config.DamenServiceId : ctx.Config.ServiceId;
                string inqReqName = !string.IsNullOrEmpty(ctx.Config.DamenInqRequestName) ? ctx.Config.DamenInqRequestName : "bill_inq";
                string fieldKey = !string.IsNullOrEmpty(ctx.Config.DamenFieldKey) ? ctx.Config.DamenFieldKey : "customer_number";

                var fields = new Dictionary<string, string>();
                fields[fieldKey] = ctx.BillingAccount;

                var req = new InquiryGenericDTO.DamenInquiryRequestRootDTO
                {
                    ser_id = damenServId.ToString(),
                    request_type = "I",
                    request_name = inqReqName,
                    serviceDataFileds = fields
                };

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(req));
                }

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string jsonResponse = streamReader.ReadToEnd();
                    var responseDto = JsonConvert.DeserializeObject<InquiryGenericDTO.DamenInquiryResponseRootDTO>(jsonResponse);

                    if (responseDto != null)
                    {
                        bool isSuccess = responseDto.status?.level == "0";
                        int code = isSuccess ? 200 : ParseInt(responseDto.status?.code);
                        string msg = responseDto.status?.msg?.UserMessageAr ?? responseDto.status?.msg?.UserMessage;

                        string customerName = "";
                        decimal billAmount = 0;

                        if (responseDto.result?.userServiceDataFileds != null)
                        {
                            var uFields = responseDto.result.userServiceDataFileds;
                            if (uFields.ContainsKey("customer_name")) customerName = uFields["customer_name"];
                            else if (uFields.ContainsKey("CustomerName")) customerName = uFields["CustomerName"];
                            else if (uFields.ContainsKey("customer_info")) customerName = uFields["customer_info"];

                            string amtStr = "";
                            if (uFields.ContainsKey("billing_amount")) amtStr = uFields["billing_amount"];
                            else if (uFields.ContainsKey("amount")) amtStr = uFields["amount"];
                            else if (uFields.ContainsKey("TotalAmount")) amtStr = uFields["TotalAmount"];

                            billAmount = ParseDecimal(amtStr);
                        }

                        decimal fees = billAmount > 0 ? GetDamenServiceChargeDirect(damenServId, billAmount) : 0;
                        decimal total = billAmount + fees;
                        int brnVal = ParseInt(responseDto.result?.inquire_id);

                        return new TelecomBillInquiryResponse
                        {
                            Code = code,
                            Message = msg,
                            BillingAccount = ctx.BillingAccount,
                            CustomerName = customerName,
                            Amount = billAmount,
                            fees = fees,
                            TotalAmount = total,
                            Brn = brnVal,
                            StringBrn = responseDto.result?.inquire_id,
                            ProviderFooter = ctx.Config.ProviderFooter,
                            Invoices = new List<Invoices>
                            {
                                new Invoices { Amount = billAmount, openAmount = billAmount, Sequence = 1 }
                            },
                            RawResponse = responseDto
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return new TelecomBillInquiryResponse
                {
                    Code = -1,
                    Message = "خطأ في اتصال ضامن: " + ex.Message,
                    BillingAccount = ctx.BillingAccount
                };
            }

            return null;
        }

        private static TelecomBillPaymentResponse ExecuteGenericDamenPayment(TelecomPaymentContext ctx)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = GatewayBaseUrl + "/api/Damen/Payment";

                int damenServId = ctx.Config.DamenServiceId > 0 ? ctx.Config.DamenServiceId : ctx.Config.ServiceId;
                string payReqName = !string.IsNullOrEmpty(ctx.Config.DamenPayRequestName) ? ctx.Config.DamenPayRequestName : "bill_pay";
                string fieldKey = !string.IsNullOrEmpty(ctx.Config.DamenFieldKey) ? ctx.Config.DamenFieldKey : "customer_number";

                var fields = new Dictionary<string, string>();
                fields[fieldKey] = ctx.BillingAccount;
                fields["amount"] = ctx.Amount.ToString(CultureInfo.InvariantCulture);
                fields["service_charge"] = ctx.Fees.ToString(CultureInfo.InvariantCulture);

                var req = new PamentGenericDTO.DamenPaymentRequestRootDTO
                {
                    ser_id = damenServId.ToString(),
                    request_type = "P",
                    request_name = payReqName,
                    serviceDataFileds = fields,
                    inquire_id = ctx.Brn > 0 ? ctx.Brn.ToString() : ctx.NewRequestId.ToString(),
                    entity_transaction_id = ctx.NewRequestId.ToString()
                };

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(JsonConvert.SerializeObject(req));
                }

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string jsonResponse = streamReader.ReadToEnd();
                    var responseDto = JsonConvert.DeserializeObject<PamentGenericDTO.DamenPaymentResponseRootDTO>(jsonResponse);

                    if (responseDto != null)
                    {
                        bool isSuccess = responseDto.status?.level == "0";
                        string code = isSuccess ? "200" : (responseDto.status?.code ?? "-1");
                        string msg = responseDto.status?.msg?.UserMessageAr ?? responseDto.status?.msg?.UserMessage;
                        string transId = responseDto.result?.formatedReferance_id ?? responseDto.result?.referance_id ?? ctx.NewRequestId.ToString();

                        if (isSuccess)
                        {
                            try
                            {
                                int oldServId = 0;
                                try
                                {
                                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ctx.DenominationId);
                                    if (DS != null) oldServId = DS.OldServiceId;
                                }
                                catch { }

                                int depositId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString, "[ABA_SendMagic]", ctx.BillingAccount, ctx.Amount.ToString(), ctx.Fees, 1, int.Parse(ctx.User.UserId), ctx.BillingAccount, 0, msg, ctx.Config.ServiceId + "-" + ctx.NewRequestId, transId, "", oldServId));
                                string dbTransId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(ctx.User.AccountID), ctx.TotalAmount, ctx.Amount, ctx.Fees, 0, ctx.DenominationId.ToString(), depositId, "", false, ctx.NewRequestId);
                                transId = dbTransId;
                                new Commission(int.Parse(dbTransId), int.Parse(ctx.User.AccountID), ctx.DenominationId, ctx.Amount).Exeucte();
                            }
                            catch { }
                        }

                        return new TelecomBillPaymentResponse
                        {
                            Code = code,
                            Message = msg,
                            BillingAccount = ctx.BillingAccount,
                            TransactionId = transId,
                            ProviderTransactionID = transId,
                            ProviderPaymentID = transId,
                            Amount = ctx.Amount,
                            Fees = ctx.Fees,
                            TotalAmount = ctx.TotalAmount,
                            Total_Amount = ctx.TotalAmount.ToString(),
                            TotalWithAddedMoney = ctx.TotalAmount.ToString(),
                            AddedMoney = ctx.Fees.ToString(),
                            AddedTime = DateTime.Now.ToString(),
                            ProviderFooter = ctx.Config.ProviderFooter,
                            RawResponse = responseDto
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return new TelecomBillPaymentResponse
                {
                    Code = "-1",
                    Message = "خطأ في سداد ضامن: " + ex.Message,
                    BillingAccount = ctx.BillingAccount
                };
            }

            return null;
        }

        private static decimal CalculateServiceFees(int serviceId, int damenServId, int denominationId, decimal amount, int accountId)
        {
            if (serviceId == 7 || serviceId == 250)
            {
                return CalculateOrangeTierFees(amount);
            }
            if (serviceId == 22)
            {
                return 2.5m;
            }

            try
            {
                int targetServId = damenServId > 0 ? damenServId : serviceId;
                decimal damenFee = GetDamenServiceChargeDirect(targetServId, amount);
                if (damenFee > 0) return damenFee;
            }
            catch { }

            decimal dbFee = 0;
            try
            {
                DB_Fee.GetFees(denominationId, amount, accountId, out dbFee);
            }
            catch { }
            return dbFee;
        }

        private static decimal GetDamenServiceChargeDirect(int servId, decimal amount)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string url = string.Format(GatewayBaseUrl + "/api/Damen/GetServiceCharge?servid={0}&amount={1}", servId, amount.ToString(CultureInfo.InvariantCulture));
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 60000;

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    string clean = new JavaScriptSerializer().Deserialize<string>(response);
                    return ParseDecimal(clean);
                }
            }
            catch
            {
                return 0;
            }
        }

        #endregion
    }
}
