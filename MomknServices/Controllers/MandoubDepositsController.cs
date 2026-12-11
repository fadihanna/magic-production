using MomknServices.Classes;
using MomknServices.DBLayer;
using MomknServices.Models;
using MomknServices.Models.MandoubDepositModels;
using MomknServices.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
namespace MomknServices.Controllers
{
    // Mandoub (Centers.Level = 3) uploads the receipts of the cash he collected from merchants and deposited.
    // Receipts are reviewed and approved later from the Admin-portal.
    public class MandoubDepositsController : ApiController
    {
        private const int MaxFileSize = 5 * 1024 * 1024;
        private const int MaxListDays = 31;
        private const int MaxReceiptAgeDays = 7;

        private static readonly Dictionary<string, string> AllowedFiles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".pdf", "application/pdf" }
        };

        [HttpGet]
        [Tokenization]
        [Route("api/mandoubdeposits/types")]
        public List<MandoubDepositType> Types()
        {
            try
            {
                return DB_MandoubDeposits.GetTypes() ?? new List<MandoubDepositType>();
            }
            catch (Exception)
            {
                throw CreateErrorResponse(HttpStatusCode.InternalServerError, "حدث خطأ اثناء تحميل انواع التحويل");
            }
        }

        // multipart/form-data: file, DepositTypeId, Amount, ReceiptNo, ReceiptDate (yyyy-MM-dd), Notes (optional)
        [HttpPost]
        [Tokenization]
        [Route("api/mandoubdeposits")]
        public async Task<MandoubDepositCreated> Create()
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            if (LoginedUser == null)
            {
                throw CreateErrorResponse(HttpStatusCode.Unauthorized, "غير مصرح بالدخول");
            }

            int centerId = Convert.ToInt32(LoginedUser.AccountID);
            int userId = Convert.ToInt32(LoginedUser.UserId);

            var context = HttpContext.Current;
            var httpRequest = context != null ? context.Request : null;
            if (httpRequest == null)
            {
                throw CreateErrorResponse(HttpStatusCode.BadRequest, "تعذر قراءة الطلب");
            }

            MandoubDepositRequest request;
            string error = ReadRequest(httpRequest.Form, out request);
            if (error != null)
            {
                throw CreateErrorResponse(HttpStatusCode.BadRequest, error);
            }

            byte[] fileBytes;
            string extension;
            error = ReadFile(httpRequest.Files["file"], out fileBytes, out extension);
            if (error != null)
            {
                throw CreateErrorResponse(HttpStatusCode.BadRequest, error);
            }

            try
            {
                int code = DB_MandoubDeposits.Validate(centerId, request.DepositTypeId, request.ReceiptNo);
                if (code != MandoubDepositResult.Ok)
                {
                    throw CreateErrorResponse(HttpStatusCode.BadRequest, ResultMessage(code));
                }

                string receiptKey;
                using (var stream = new MemoryStream(fileBytes))
                {
                    receiptKey = await IDriveService.UploadAsync(stream, "mandoub-" + centerId + extension, AllowedFiles[extension]).ConfigureAwait(false);
                }

                if (string.IsNullOrEmpty(receiptKey))
                {
                    throw CreateErrorResponse(HttpStatusCode.InternalServerError, "تعذر رفع صورة الايصال، برجاء المحاولة مرة اخرى");
                }

                int depositId = DB_MandoubDeposits.Add(centerId, userId, request, receiptKey);
                if (depositId <= 0)
                {
                    throw CreateErrorResponse(HttpStatusCode.BadRequest, ResultMessage(depositId));
                }

                return new MandoubDepositCreated
                {
                    Id = depositId,
                    Amount = request.Amount,
                    StatusId = MandoubDepositStatus.Submitted,
                    CreatedAt = DateTime.Now
                };
            }
            catch (HttpResponseException)
            {
                throw;
            }
            catch (Exception)
            {
                throw CreateErrorResponse(HttpStatusCode.InternalServerError, "حدث خطأ اثناء ارسال الايصال");
            }
        }

        // from / to: yyyy-MM-dd, default today
        [HttpGet]
        [Tokenization]
        [Route("api/mandoubdeposits")]
        public MandoubDepositsList List(string from = null, string to = null)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            if (LoginedUser == null)
            {
                throw CreateErrorResponse(HttpStatusCode.Unauthorized, "غير مصرح بالدخول");
            }

            int centerId = Convert.ToInt32(LoginedUser.AccountID);

            DateTime fromDate = DateTime.Today;
            DateTime toDate = DateTime.Today;

            if ((!string.IsNullOrWhiteSpace(from) && !TryParseDate(from, out fromDate)) ||
                (!string.IsNullOrWhiteSpace(to) && !TryParseDate(to, out toDate)))
            {
                throw CreateErrorResponse(HttpStatusCode.BadRequest, "صيغة التاريخ غير صحيحة (yyyy-MM-dd)");
            }

            if (fromDate > toDate || (toDate - fromDate).TotalDays >= MaxListDays)
            {
                throw CreateErrorResponse(HttpStatusCode.BadRequest, "الفترة يجب ألا تزيد عن " + MaxListDays + " يوم");
            }

            try
            {
                var items = DB_MandoubDeposits.GetByCenter(centerId, fromDate, toDate) ?? new List<MandoubDepositItem>();

                return new MandoubDepositsList
                {
                    Items = items,
                    Totals = items.GroupBy(i => i.StatusId)
                                  .OrderBy(g => g.Key)
                                  .Select(g => new MandoubDepositStatusTotal
                                  {
                                      StatusId = g.Key,
                                      StatusName = g.First().StatusName,
                                      Count = g.Count(),
                                      Amount = g.Sum(i => i.Amount)
                                  }).ToList()
                };
            }
            catch (HttpResponseException)
            {
                throw;
            }
            catch (Exception)
            {
                throw CreateErrorResponse(HttpStatusCode.InternalServerError, "حدث خطأ اثناء تحميل الايصالات");
            }
        }

        private static HttpResponseException CreateErrorResponse(HttpStatusCode statusCode, string message)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(message, Encoding.UTF8, "text/plain")
            };
            return new HttpResponseException(response);
        }

        private static string ReadRequest(System.Collections.Specialized.NameValueCollection form, out MandoubDepositRequest request)
        {
            request = new MandoubDepositRequest();

            if (form == null)
                return "بيانات الطلب غير مكتملة";

            int depositTypeId;
            if (!int.TryParse(Normalize(form["DepositTypeId"]), out depositTypeId) || depositTypeId <= 0)
                return "برجاء اختيار نوع التحويل";
            request.DepositTypeId = depositTypeId;

            decimal amount;
            if (!decimal.TryParse(Normalize(form["Amount"]).Replace("٫", ".").Replace(",", "."), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0)
                return "خطا في قيمة المبلغ";
            if (amount != Math.Round(amount, 2))
                return "المبلغ لا يقبل اكثر من رقمين عشريين";
            request.Amount = amount;

            // spaces removed and digits/case unified so the same reference can't be sent twice in another form
            string receiptNo = new string(Normalize(form["ReceiptNo"]).Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
            if (receiptNo.Length == 0)
                return "برجاء ادخال الرقم المرجعي للعملية";
            if (receiptNo.Length > 100)
                return "الرقم المرجعي للعملية طويل جدا";
            request.ReceiptNo = receiptNo;

            DateTime receiptDate;
            if (!TryParseDate(Normalize(form["ReceiptDate"]), out receiptDate))
                return "برجاء ادخال تاريخ الايصال بصيغة yyyy-MM-dd";
            if (receiptDate > DateTime.Today)
                return "تاريخ الايصال لا يمكن ان يكون في المستقبل";
            if (receiptDate < DateTime.Today.AddDays(-MaxReceiptAgeDays))
                return "تاريخ الايصال يجب ألا يكون أقدم من " + MaxReceiptAgeDays + " أيام";
            request.ReceiptDate = receiptDate;

            string notes = (form["Notes"] ?? "").Trim();
            if (notes.Length > 500)
                return "الملاحظات يجب ألا تزيد عن 500 حرف";
            request.Notes = notes.Length == 0 ? null : notes;

            return null;
        }

        private static string ReadFile(HttpPostedFile file, out byte[] bytes, out string extension)
        {
            bytes = null;
            extension = null;

            if (file == null || file.ContentLength == 0)
                return "برجاء ارفاق صورة الايصال";
            if (file.ContentLength > MaxFileSize)
                return "حجم الملف يجب ألا يزيد عن 5 ميجا";

            extension = Path.GetExtension(file.FileName ?? "").ToLowerInvariant();
            if (!AllowedFiles.ContainsKey(extension))
                return "نوع الملف غير مسموح (jpg, png, pdf)";

            using (var memory = new MemoryStream())
            {
                file.InputStream.CopyTo(memory);
                bytes = memory.ToArray();
            }

            // the extension alone can be faked: check the file signature too
            if (!HasValidSignature(bytes, extension))
                return "الملف المرفق غير صالح";

            return null;
        }

        private static bool HasValidSignature(byte[] bytes, string extension)
        {
            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    return StartsWith(bytes, 0xFF, 0xD8, 0xFF);
                case ".png":
                    return StartsWith(bytes, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A);
                case ".pdf":
                    return StartsWith(bytes, 0x25, 0x50, 0x44, 0x46); // %PDF
                default:
                    return false;
            }
        }

        private static bool StartsWith(byte[] bytes, params byte[] signature)
        {
            return bytes.Length >= signature.Length && signature.Select((b, i) => bytes[i] == b).All(x => x);
        }

        private static string ResultMessage(int code)
        {
            switch (code)
            {
                case MandoubDepositResult.NotMandoub:
                    return "هذه الخدمة متاحة للمناديب فقط";
                case MandoubDepositResult.InvalidType:
                    return "نوع التحويل غير متاح";
                case MandoubDepositResult.DuplicateReceipt:
                    return "الرقم المرجعي للعملية مسجل من قبل";
                case MandoubDepositResult.NotActive:
                    return "حساب المندوب غير مفعل";
                default:
                    return "حدث خطأ اثناء ارسال الايصال";
            }
        }

        private static bool TryParseDate(string value, out DateTime date)
        {
            return DateTime.TryParseExact(Normalize(value), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        // trims and converts Arabic-Indic / Persian digits to Latin digits
        private static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";

            var builder = new StringBuilder(value.Trim());
            for (int i = 0; i < builder.Length; i++)
            {
                char c = builder[i];
                if (c >= '٠' && c <= '٩')
                    builder[i] = (char)('0' + (c - '٠'));
                else if (c >= '۰' && c <= '۹')
                    builder[i] = (char)('0' + (c - '۰'));
            }
            return builder.ToString();
        }
    }
}