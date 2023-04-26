using System;
using System.Collections.Generic;
using System.Linq;

using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Text.RegularExpressions;

namespace MomknServices.Classes
{
    public static class GetData
    {
        static string TransId = "";
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;



        public static string return_Paramater(int Id)
        {
            string password;
            password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Paramater from tony_account where ID=" + Id).ToString();
            return password;
        }



        public static string RemoveExtraSpaces(this string sender)
        {
            const RegexOptions options = RegexOptions.None;
            var regex = new Regex("[ ]{2,}", options);
            return regex.Replace(sender, " ").Trim();
        }
        public static int GetCode(string msg)
        {
            int code = 0;
            try
            {
                if (msg.Contains('(') && msg.Contains(')'))
                {
                    int start = 0, end = 0;
                    for (int j = 0; j < msg.Length; j++)
                    {
                        string test = msg[j].ToString();
                        if (msg[j].ToString() == "(")
                            start = j;

                        else if (msg[j].ToString() == ")")
                            end = j;

                    }
                    start++;
                    code = int.Parse(msg.Substring(start, end - start));

                }

                return code;

            }
            catch
            {

                return code;
            }
        }


        public static string SetMessage(string code, int ServId)
        {
            string return_message = "";
            if (code == "404")
            {
                return_message = "لا يوجد اتصال بالخادم";
            }
            else if (ServId == 179 || ServId == 180 || ServId == 187 || ServId == 181)
            {
                if (code == "4009")
                {
                    return_message = "الخدمة غير متاحه حاليا";
                }

                else if (code == "4008")
                {
                    return_message = "قيمة غير صحيحة";
                }

                else if (code == "4006" || code == "4005" || code == "3001" || code == "6001")
                {
                    return_message = "خطأ برجاء التجربه لاحقا";
                }
                else if (code == "5001")
                {
                    return_message = "فاتورة مكررة";
                }
                else if (code == "7001")
                {
                    return_message = "طلب غير صحيح";
                }
                else if (code == "2004")
                {
                    return_message = "الاستعلام غير متاح الآن";
                }
                else
                {
                    return_message = "";
                }
            }
            else if (ServId == 2 || ServId == 143)
            {
                if (code == "720")
                {
                    return_message = "حركة في انتظار التنفيذ ";
                }
                else if (code == "702")
                {
                    return_message = "مبلغ غير مسموح للدفع";
                }
                else if (code == "750")
                {
                    return_message = "رقم المستعلم غير صحيح لاتمام عملية البحث";
                }
                else if (code == "705")
                {
                    return_message = "رقم طلب حركة مكرر";
                }
                else if (code == "751")
                {
                    return_message = "رقم العميل غير مفعل";
                }
                else if (code == "800" || code == "401" || code == "700" || code == "710")
                {
                    return_message = "خطأ برجاء التجربه لاحقا";
                }
                else if (code == "0")
                {
                    return_message = "خطأ حاول مره اخرى";
                }

                else if (code == "170002")
                {
                    return_message = "هناك خطا في الاتصال برجاء المحاوله مره اخري";
                }
                else if (code == "170003")
                {
                    return_message = "برجاء المحاوله بعد قليل ";
                }
                else if (code == "170004")
                {
                    return_message = "برجاء التأكد من الرقم المراد سداده";
                }
                else if (code == "170005")
                {
                    return_message = "المبلغ المطلوب لايمكن سداده برجاء تغيير المبلغ المطلوب";
                }
                else if (code == "170006")
                {
                    return_message = "هذا الرقم لا يمكن السداد له";
                }
                else if (code == "170007")
                {
                    return_message = "المبلغ المطلوب لايمكن سداده برجاء تغيير المبلغ المطلوب";
                }
                else if (code == "170008")
                {
                    return_message = "المبلغ المطلوب لايمكن سداده برجاء تغيير المبلغ المطلوب";
                }
                else if (code == "170009")
                {
                    return_message = "المبلغ المطلوب لايمكن سداده برجاء تغيير المبلغ المطلوب";
                }
                else if (code == "170010")
                {
                    return_message = "المبلغ المطلوب لايمكن سداده برجاء تغيير المبلغ المطلوب";
                }
                else if (code == "170011")
                {
                    return_message = "المبلغ المطلوب اقل من المستحق برجاء تغيير المبلغ";
                }
                else
                {
                    return_message = "خطأ عام";
                }

            }
            else if (ServId == 196)
            {
                if (code == "1326")
                {
                    return_message = "لم يتم العثور على نظام المصادقة";
                }
                else if (code == "2404")
                {
                    return_message = "لم يتم العثور على مرجع الفاتورة";
                }
                else if (code == "2057")
                {
                    return_message = "حدث خطأ من خادم العميل";
                }
                else if (code == "3422")
                {
                    return_message = "البيانات المرسلة غير صالحة";
                }
                else if (code == "2041")
                {
                    return_message = "هناك خطأ ما";
                }
                else if (code == "1246")
                {
                    return_message = "المبلغ غير مقبول من قبل التاجر";
                }
                else if (code == "2042")
                {
                    return_message = "بيانات الاستجابة ليست صالحة";
                }
                else if (code == "3063")
                {
                    return_message = "الإجراء غير مسموح به";
                }
                else if (code == "1051")
                {
                    return_message = "المرجع غير موجود";
                }
                else if (code == "3712")
                {
                    return_message = "انتهت صلاحية المرجع";
                }
                else if (code == "1454")
                {
                    return_message = "مبلغ غير صحيح";
                }

            }
            else if (ServId == 199)
            {
                if (code == "2097")
                {
                    return_message = "خطأ وقت التشغيل من العميل";
                }
                else if (code == "1326")
                {
                    return_message = "نظام المصادقة غير موجود";
                }
                else if (code == "2404")
                {
                    return_message = "رقم الاستعلام غير موجود";
                }
                else if (code == "2057")
                {
                    return_message = "حدث خطأ من خادم العميل";
                }
                else if (code == "1042")
                {
                    return_message = "لم يتم التعامل مع الاستجابة";
                }
                else if (code == "3422")
                {
                    return_message = "البيانات المرسلة فارغة";
                }
                else if (code == "2040")
                {
                    return_message = "خطا فى رقم الفاتورة";
                }
                else if (code == "2041")
                {
                    return_message = "خطأ شامل عام";
                }
                else if (code == "3111")
                {
                    return_message = "الرجاء ادخال بيانات صحيحة";
                }
                else if (code == "1246")
                {
                    return_message = "المبلغ غير مقبول من قبل التاجر";
                }
                else if (code == "1460")
                {
                    return_message = "لم يتم تحديد تكوين الرسوم";
                }
                else if (code == "2042")
                {
                    return_message = "بيانات الاستجابة غير صالحة";
                }
                else if (code == "3070")
                {
                    return_message = "كود ليس مناسبًا";
                }
                else if (code == "3063")
                {
                    return_message = "لا يسمح لاتخاذ هذا الإجراء";
                }
                else if (code == "3015")
                {
                    return_message = "نوع القرض غير متوفر";
                }
                else if (code == "3105")
                {
                    return_message = "انتهت صلاحيه رقم البوليصة ، حاول استعلام آخر";
                }
                else if (code == "1051")
                {
                    return_message = "المرجع غير موجود";
                }
                else if (code == "1088")
                {
                    return_message = "لم يتم توفير مبلغ الرسوم";
                }
                else if (code == "1200")
                {
                    return_message = "لم يتم العثور على مبلغ القسط";
                }
                else if (code == "0003")
                {
                    return_message = "تم دفع الفاتورة بنجاح ولكن لم يتم إخطار الموفر";
                }
                else if (code == "0002")
                {
                    return_message = "تم دفع الفاتورة سابقا";
                }
                else if (code == "1111")
                {
                    return_message = "حدثت مشكلة أثناء العملية";
                }
                else if (code == "1450")
                {
                    return_message = "لا يسمح بأداء السداد المبكر";
                }
                else if (code == "1451")
                {
                    return_message = "لا يسمح بدفع كامل مبلغ القرض";
                }
                else if (code == "1452")
                {
                    return_message = "لا يسمح بدفع الغرامات وحدها";
                }
                else if (code == "1453")
                {
                    return_message = "لا يسمح بدفع الغرامات جزئياً";
                }
                else if (code == "1454")
                {
                    return_message = "لا يسمح بدفع جزء";
                }
                else if (code == "1455")
                {
                    return_message = "لا يسمح بدفع أكثر من المبلغ المطلوب";
                }
                else
                {
                    return_message = "خطأ في الاتصال";
                }

            }
            else if (ServId == 183)
            {
                if (code.Contains("200"))
                {
                    return_message = "نجح الاستعلام ";
                }

                else if (code.Contains("720"))
                {
                    return_message = "حركة في انتظار التنفيذ ";
                }

                else if (code.Contains("401"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق ";
                }
                else if (code.Contains("700"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق ";
                }

                else if (code.Contains("400"))
                {
                    return_message = "هناك بيانات غير صحيحة في الطلب ";
                }
                else if (code.Contains("705"))
                {
                    return_message = "رقم حركه مكرر ";
                }
                else if (code.Contains("701"))
                {
                    return_message = "خطأ فى البيانات ";
                }

                else if (code.Contains("730"))
                {
                    return_message = "قيمة مدفوعه غير صحيحة";
                }
                else if (code.Contains("750"))
                {
                    return_message = "غير مسموح بالدفع لهذا الحساب";
                }
                else if (code.Contains("751"))
                {
                    return_message = "الحساب تجاوز مبلغ العمليات المسموح";
                }
                else if (code.Contains("752"))
                {
                    return_message = "الحساب تجاوز حد العمليات المسموح";
                }
                else if (code.Contains("753"))
                {
                    return_message = "رصيد الحساب تجاوز الحد المسموح";
                }
                else if (code.Contains("754"))
                {
                    return_message = "الحساب غير مفعل";
                }
                else if (code.Contains("755"))
                {
                    return_message = "رقم حساب غير موجود";
                }
                else if (code.Contains("716"))
                {
                    return_message = "الحركه غير موجوده ";
                }
                else if (code.Contains("725"))
                {
                    return_message = "خطأ,  حاول مره اخرى";
                }

                else if (code.Contains("710"))
                {
                    return_message = "غير مسموح الأن بعمل الحركة جرب في وقت لاحق";
                }
                else if (code.Contains("800"))
                {
                    return_message = "خطأ ";
                }

                else
                {
                    return_message = "هذا الرقم لايمكن تنفيذ الاستعلام عنه الأن جرب لاحقا" + " : " + code;
                }



            }
            else if(ServId==173)
            {
                if (code.Contains("200"))
                {
                    return_message = "نجح الاستعلام " ;
                }

                else if (code.Contains("720"))
                {
                    return_message = "حركة في انتظار التنفيذ ";
                }

                else if (code.Contains("401"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " ;
                }



                else if (code.Contains("700"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق " ;
                }

                else if (code.Contains("400"))
                {
                    return_message = "هناك بيانات غير صحيحة في الطلب ";
                }

                else if (code.Contains("701"))
                {
                    return_message = "بياناتك غير صحيحة ";
                }

                else if (code.Contains("730"))
                {
                    return_message = "قيمة مدفوعه غير صحيحة" ;
                }

                else if (code.Contains("735"))
                {
                    return_message = "الكارت غير موجود" ;
                }

                else if (code.Contains("736"))
                {
                    return_message = "الكارت قيد الانتظار" ;
                }

                else if (code.Contains("737"))
                {
                    return_message = "الكارت منتهى" + " : " ;
                }

                else if (code.Contains("738"))
                {
                    return_message = "الكارت مستخدم من قبل" ;
                }
                else if (code.Contains("716"))
                {
                    return_message = "الحركه غير موجوده ";
                }
                else if (code.Contains("725"))
                {
                    return_message = "خطأ,  حاول مره اخرى" ;
                }
                else if (code.Contains("709"))
                {
                    return_message = "موفر الخدمة لديه الكثير من الطلبات جرب لاحق" ;

                }

                else if (code.Contains("710"))
                {
                    return_message = "غير مسموح الأن بعمل الحركة جرب في وقت لاحق";
                }

                else if (code.Contains("712"))
                {
                    return_message = "لا يمكن الغاء الفاتوره";
                }
                else if (code.Contains("715"))
                {
                    return_message = "الفاتوره تم الغاءها بالفعل" ;
                }

                else if (code.Contains("800"))
                {
                    return_message = "خطأ " ;
                }

                else
                {
                    return_message = "هذا الرقم لايمكن تنفيذ الاستعلام عنه الأن جرب لاحقا";
                }

            }
            else if (ServId == 175 || ServId == 114 || ServId == 156)
            {
                if (code.Contains("200"))
                {
                    return_message = " عملية ناجحة";
                }
                else if (code.Contains("720"))
                {
                    return_message = "هناك بيانات غير صحيحة في الطلب ";
                }
                else if (code.Contains("401"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق ";
                }
                else if (code.Contains("400"))
                {
                    return_message = "هناك بيانات غير صحيحة في الطلب ";
                }
                else if (code.Contains("700"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق ";
                }
                else if (code.Contains("790"))
                {
                    return_message = "العدد المتاح لا يسمح بطباعة هذه الفئة";
                }
                else
                {
                    return_message = "خطأ عام";
                }
            }
            else
            {
                if (code.Contains("200"))
                {
                    return_message = "نجح الاستعلام ";
                }


                else if (code.Contains("400"))
                {
                    return_message = "هناك بيانات غير صحيحة في الطلب ";
                }

                else if (code.Contains("401"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق ";
                }


                else if (code.Contains("700"))
                {
                    return_message = " غير مسموح الأن بعمل الحركة جرب في وقت لاحق ";
                }

                else if (code.Contains("701"))
                {
                    return_message = "بياناتك غير صحيحة ";
                }

                else if (code.Contains("702"))
                {
                    return_message = "قيمة مدفوعه غير صحيحة";
                }

                else if (code.Contains("703"))
                {
                    return_message = "رسوم خدمة غير صحيح";
                }

                else if (code.Contains("704"))
                {
                    return_message = "لايمكن دفع الفاتورة من فضلك جربها مع موفر الخدمة";
                }

                else if (code.Contains("705"))
                {
                    return_message = "رقم طلب حركة مكرر";
                }

                else if (code.Contains("706"))
                {
                    return_message = "رقم الحساب غير موجود بالخدمة";
                }
                else if (code.Contains("707"))
                {
                    return_message = "المفوتر غير موجود ";
                }
                else if (code.Contains("708"))
                {
                    return_message = "الفاتورة تم دفعها من قبل";
                }
                else if (code.Contains("709"))
                {
                    return_message = "موفر الخدمة لديه الكثير من الطلبات جرب لاحقا";

                }

                else if (code.Contains("710"))
                {
                    if (ServId == 142)
                        return_message = "بيانات الطالب غير متوفره";
                    else
                        return_message = "بيانات العميل غير متوفره";
                }

                else if (code.Contains("711"))
                {
                    return_message = "الفاتورة غير موجودة لاتمام عملية البحث";
                }

                else if (code.Contains("500"))
                {
                    return_message = "خطأ في هذا الرقم لتنفيذ البحث";
                }

                else if (code.Contains("720"))
                {
                    return_message = "حركة في انتظار التنفيذ ";
                }

                else if (code.Contains("0"))
                {
                    return_message = "خطأ في الاتصال";
                }
                else
                {
                    return_message = "هذا الرقم لايمكن تنفيذ الاستعلام عنه الأن جرب لاحقا";
                }
            }
            return return_message;
        }

        public static Object ObjectToXML(string xml, Type objectType)
        {
            StringReader strReader = null;
            XmlSerializer serializer = null;
            XmlTextReader xmlReader = null;
            Object obj = null;
            try
            {
                strReader = new StringReader(xml);
                serializer = new XmlSerializer(objectType);
                xmlReader = new XmlTextReader(strReader);
                obj = serializer.Deserialize(xmlReader);
            }
            catch (Exception exp)
            {
                //Handle Exception Code
            }
            finally
            {
                if (xmlReader != null)
                {
                    xmlReader.Close();
                }
                if (strReader != null)
                {
                    strReader.Close();
                }
            }
            return obj;
        }


        public static string findAllNodes(XmlNode node)
        {



            foreach (XmlNode n in node.ChildNodes)
            {
                if (n.Name == "NS2:RequestHeader")
                    continue;

                if (n.Name == "TransactionId")
                {
                    TransId = n.FirstChild.Value.ToString();
                    break;
                }

                findAllNodes(n);
            }
            return TransId;
        }


        public static string ChargeMethod(string type, string provider, string value)
        {
            string msg = "";



            if (provider == "اورنج")
                provider = "موبينيل";

            msg = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetVoucherChargeMethod", type, provider, value).ToString();




            return msg;
        }

        public static string ReturnFieldName(int ServiceID)
        {
            string FieldName = "رقم العميل";
            if (ServiceID == 140)
            {
                FieldName = "رقم السداد الالكترونى";
            }
            else if (ServiceID == 181)
            {
                FieldName = "الرقم القومى";
            }
            else if (ServiceID == 182)
            {
                FieldName = "رقم المحفظه";
            }
            else if (ServiceID == 183 || ServiceID == 162)
            {
                FieldName = "رقم الحساب";
            }
            else if (ServiceID == 177 || ServiceID == 142)
            {
                FieldName = "رقم الطالب";
            }
            else if (ServiceID == 179 || ServiceID == 180)
            {
                FieldName = "رقم السداد";
            }
            else if (ServiceID == 160 || ServiceID == 219)
            {

                FieldName = "رقم السداد الالكترونى";
            }
            else if (ServiceID == 146)
            {

                FieldName = "السيريال";
            }
            else if (ServiceID == 220)
            {
                FieldName = "كود المشترك";
            }
            else if (ServiceID == 221)
            {

                FieldName = "الرقم القومي";
            }
            else if (ServiceID == 222)
            {

                FieldName = "رقم الهاتف";
            }
            else if (ServiceID == 223)
            {

                FieldName = "رقم الحجز الالكتروني";
            }
            else if (ServiceID == 215 || ServiceID == 224)
            {

                FieldName = " رقم العضوية";
            }
           
            else if (ServiceID == 171 || ServiceID == 173 || ServiceID == 146)
            {
                FieldName = "رقم الطالب";
            }
            else if (ServiceID == 0 || ServiceID == 58 || ServiceID == 33)
            {
                FieldName = "";
            }
            return FieldName;

        }

        public static string GenerateRandomNumeric(int length)
        {
            try
            {
                string numbers = "0123456789";

                string allowedChars = numbers;
                Random objrandom = new Random();
                char[] chars = new char[length];

                for (int i = 0; i < length; i++)
                {
                    chars[i] = allowedChars[Convert.ToInt32((allowedChars.Length - 1) * objrandom.NextDouble())];
                }
                string otp = new string(chars);
                return otp;
            }
            catch
            {
                return "";
            }
        }


        public static int MapVoucherServiceId(int NetworkId)
        {
            int Service_Id = 0;

            if (NetworkId == 1)
            {
                Service_Id = 3;
            }


            if (NetworkId == 2)
            {
                Service_Id = 4;
            }


            if (NetworkId == 3)
            {
                Service_Id = 5;
            }


            if (NetworkId == 4)
            {
                Service_Id = 6;
            }

            return Service_Id;

        }



        public static List<String> GetListOfCustomerData(String customerData)
        {


            List<String> extraBodyData = new List<String>();
            string subString = "";

            if (customerData.Length > 0)
            {
                if (customerData.Contains("اسم العميل:") && customerData.Contains("قيمة القسط:"))
                {
                    subString = customerData.Substring(customerData.IndexOf("اسم العميل:"), customerData.IndexOf("قيمة القسط:") - 1);
                    extraBodyData.Add(subString);
                }
                if (customerData.Contains("قيمة القسط:") && customerData.Contains("تاريخ الإستحقاق:"))
                {
                    subString = customerData.Substring(customerData.IndexOf("قيمة القسط:"), customerData.IndexOf("تاريخ الإستحقاق:") - customerData.IndexOf("قيمة القسط:"));
                    extraBodyData.Add(subString);
                }
                if (customerData.Contains("تاريخ الإستحقاق:") && customerData.Contains("قيمة الغرامه:"))
                {
                    subString = customerData.Substring(
                            customerData.IndexOf("تاريخ الإستحقاق:"),
                            customerData.IndexOf("قيمة الغرامه:") - customerData.IndexOf("تاريخ الإستحقاق:") - 1
                    );
                    extraBodyData.Add(subString);
                }
                if (customerData.Contains("قيمة الغرامه:") && customerData.Contains("عدد الأقساط المتبقيه:"))
                {
                    subString = customerData.Substring(
                            customerData.IndexOf("قيمة الغرامه:"),
                            customerData.IndexOf("عدد الأقساط المتبقيه:") - customerData.IndexOf("قيمة الغرامه:") - 1
                    );
                    extraBodyData.Add(subString);
                }
                if (customerData.Contains("عدد الأقساط المتبقيه:") && customerData.Contains("كود الطلب:"))
                {
                    subString = customerData.Substring(
                            customerData.IndexOf("عدد الأقساط المتبقيه:"),
                            customerData.IndexOf("كود الطلب:") - customerData.IndexOf("عدد الأقساط المتبقيه:") - 1
                    );
                    extraBodyData.Add(subString);
                }
                if (customerData.Contains("كود الطلب:"))
                {
                    subString = customerData.Substring(
                            customerData.IndexOf("كود الطلب:"),
                            customerData.Length - customerData.IndexOf("كود الطلب:")
                    );
                    extraBodyData.Add(subString);
                }
            }

            return extraBodyData;

        }
        public static int GetNetworkName(int NetworkId)
        {
            int msg = 0;

            if (NetworkId == 1)
            {
                msg = 3;

            }

            else if (NetworkId == 2)
            {
                msg = 1;
            }

            else if (NetworkId == 3)
            {
                msg = 2;
            }

            if (NetworkId == 4)
            {
                msg = 4;
            }

            return msg;
        }
    }
}
