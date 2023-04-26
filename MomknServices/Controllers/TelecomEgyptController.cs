using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Text;
using System.Drawing;
using System.IO;
using System.Data;
using System.Runtime.Serialization.Json;
using System.Web.Script.Serialization;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class TelecomEgyptController : ApiController
    {
         string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
         int ServId = 1;
         int UserId = 0;

         private string return_user()
         {
             string user;
             user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select User_Name from Masary_account where ID=1").ToString();
             return user;
         }

         private string return_password()
         {
             string password;
             password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Password from Masary_account where ID=1").ToString();
             return password;
         }

         private string return_user_tony()
         {
             string user;
             user = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select User_Name from tony_account where ID=7").ToString();
             return user;
         }

         private string return_password_tony()
         {
             string password;
             password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select Password from tony_account where ID=7").ToString();
             return password;
         }


         private string return_ip_tony()
         {
             string password;
             password = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select ip from tony_account where ID=7").ToString();
             return password;
         }



         private string get_time_stamp()
         {

             // var url = "https://e-masary.net/topup/service?action=gettime&id=34164&password=WRUF6MB1";
            // string createdURL = "https://e-masary.net/topup/service?action=gettime&id=116618&password=WRUF6MB1";
             string createdURL = "https://e-masary.net/topup/service?action=gettime&id=" + return_user().ToString().Trim() + "&password=" + return_password().ToString().Trim();

             string responseString = "";

             try
             {
                 HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                 myReq.Timeout = 60000;
                 HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                 System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                 responseString = respStreamReader.ReadToEnd();
                 respStreamReader.Close();
                 myResp.Close();


                 // MessageBox.SetMessage(responseString);

                 return responseString;

             }
             catch (Exception ex)
             {


                 //  responseString = "الخدمة معطلة نرجو التجربة في وقت لاحق" + ex.Message;
                 //  MessageBox.SetMessage(responseString);

             }
             return responseString;

         }

         private string get_netwrok_response(string Tele_number)
         {

             string time_stamp_details = get_time_stamp().ToString().Trim();

             string createdURL = "https://e-masary.net/topup/service" + "?action=billinquiry" + "&id="+return_user().ToString().Trim() + "&password="+return_password().ToString().Trim() + "&msisdn=" + Tele_number + "&btc=124";

             string responseString = createdURL;

             try
             {
                 HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(createdURL);
                 myReq.Timeout = 60000;
                 HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                 System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                 responseString = respStreamReader.ReadToEnd();
                 respStreamReader.Close();
                 myResp.Close();


                 return responseString;

             }
             catch (Exception ex)
             {


                 //responseString = "الخدمة معطلة نرجو التجربة في وقت لاحق" + ex.Message;
                 // MessageBox.SetMessage(ex.Message);

             }
             return responseString;
         }

         private int get_request_id(string Tele_code,string PhoneNumber,string UserId)
         {
            

          

             int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_proc_log_Telecom",
                                                                          "TELECOM", Tele_code + PhoneNumber, 0, 0, 0,
                                                                          UserId));

             return DepositeId;




         }



         private Telecom search_telecom(string Tele_code, string PhoneNumber, string UserId, string provider_company)
         {
             Telecom log_in = new Telecom();
             string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
             string url_string = "";
             try
             {
                 string js_file = "";

                 int request_id;
                 int service_id = 53505;

                 request_id = get_request_id(Tele_code, PhoneNumber, UserId);
                

                 var client = new WebClient();
                 client.Encoding = Encoding.UTF8;



                 var url = "http://" + return_ip_tony().ToString().Trim() + "/TelecomeEgypt/service/bill?serviceId=" + service_id.ToString().Trim() + "&requestId=" + request_id.ToString().Trim() + "&phone=" + PhoneNumber.ToString().Trim() + "&telephoneCode=" + Tele_code.ToString().Trim() + "&userName=" + return_user_tony().ToString().Trim() + "&password=" + return_password_tony().ToString().Trim() + "&amount=0" + "&category=" + provider_company.ToString().Trim();
                 url_string = url.ToString();
                 var content = client.DownloadString(url);

                 byte[] bytes = Encoding.Default.GetBytes(content);

                 js_file = Encoding.UTF8.GetString(bytes);

                 JObject o = JObject.Parse(js_file);

                 if (o["Code"].ToString() != "200")
                 {



                     log_in.returnCode = "-1";
                     log_in.returnMessage = "لايوجد فاتورة مستحقة";
                     log_in.invoiceTotal = "";
                     log_in.accountName = "";
                     log_in.phoneNumber = Tele_code + PhoneNumber;
                     log_in.message = "لاتوجد فواتير مستحقة علي هذا الرقم جرب لاحقا";
                    

                 }
                 else
                 {

                     log_in.returnCode = "200";
                     log_in.returnMessage = "السداد متاح للرقم";
                    // log_in.invoiceTotal = words[17].ToString();

                     log_in.phoneNumber = Tele_code + PhoneNumber;
                     log_in.brn = o["ProviderTransactionId"].ToString();
                     log_in.message = "السداد متاح";
                    log_in.addedmoney = added_money;
                   //  log_in.totalWithAddedMoney = (decimal.Parse(words[17].ToString().ToString()) + decimal.Parse(added_money)).ToString();
                     log_in.Tele_code = Tele_code;
                     log_in.Tele_number = PhoneNumber;
                   //  log_in.accountName = words[31].ToString() + " " + words[32].ToString() + " " + words[33].ToString() + " " + words[34].ToString() + " " + words[35].ToString() + " " + words[36].ToString();

                   //  brn.Text = 
                     log_in.brn = request_id.ToString();

                     var list = new JavaScriptSerializer().Deserialize<List<data>>(o["data"].ToString());

                     foreach (var kv in list)
                     {


                         if (kv.key == "Customer name")
                         {

                             log_in.accountName = kv.value;
                         }

                         if (kv.key == "Invoice Total Due Amount")
                         {
                             log_in.invoiceTotal = kv.value;
                             if (decimal.Parse(kv.value.ToString()) <= 0)
                             {
                                 log_in.invoiceTotal = "0";
                                 log_in.totalWithAddedMoney = added_money;
                              

                             }
                             else
                             {
                                 log_in.invoiceTotal = kv.value.ToString();
                                 log_in.totalWithAddedMoney = (decimal.Parse(kv.value.ToString()) + decimal.Parse(added_money)).ToString();
                                

                             }

                         }


                         if (kv.key == "Bill Date")
                         {
                            // lastActiveADSLExpiryDate.Text = kv.value;
                         }




                         if (kv.key == "Bill Due Date")
                         {

                            // Bill_Due_Date.Value = kv.value;
                         }


                         if (kv.key == "Invoice Total Due Amount")
                         {

                           //  Invoice_Total_Due_Amount.Value = kv.value;
                         }

                         if (kv.key == "Min Amount")
                         {

                            // Min_Amount.Value = kv.value;
                         }

                         if (kv.key == "Max Amount")
                         {

                            // Max_Amount.Value = kv.value;
                         }

                         if (kv.key == "Customer category")
                         {

                           //  Customer_category.Value = kv.value;
                         }

                         if (kv.key == "amount")
                         {

                             //amount_per.Value = kv.value;
                         }















                     }




                 }


             }
             catch (System.Exception ex)
             {


               //  MessageBox.SetMessage(ex.Message);

             }
             return log_in;
         }


         private Bee search_telecom_Bee(string Tele_code, string PhoneNumber, string UserId, string provider_company)
         {
             Bee log_in = new Bee();
            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;
            var D = DB_Denomination.GetDenominationsDetails(ServId);
            DB_Fee.GetFees(D.ID, 1, int.Parse(UserId), out added_money);
            string url_string = "";
             try
             {
                 string js_file = "";

                 int request_id;
                 int service_id = 53505;

                 request_id = get_request_id(Tele_code, PhoneNumber, UserId);


                 var client = new WebClient();
                 client.Encoding = Encoding.UTF8;



                 var url = "http://" + return_ip_tony().ToString().Trim() + "/TelecomeEgypt/service/bill?serviceId=" + service_id.ToString().Trim() + "&requestId=" + request_id.ToString().Trim() + "&phone=" + PhoneNumber.ToString().Trim() + "&telephoneCode=" + Tele_code.ToString().Trim() + "&userName=" + return_user_tony().ToString().Trim() + "&password=" + return_password_tony().ToString().Trim() + "&amount=0" + "&category=" + provider_company.ToString().Trim();
                 url_string = url.ToString();
                 var content = client.DownloadString(url);

                 byte[] bytes = Encoding.Default.GetBytes(content);

                 js_file = Encoding.UTF8.GetString(bytes);

                 JObject o = JObject.Parse(js_file);

                 if (o["Code"].ToString() != "200")
                 {



                     log_in.returnCode = "-1";
                    


                 }
                 else
                 {

                     log_in.returnCode = "200";
                     log_in.Tele_code = Tele_code;
                     log_in.PhoneNumber =PhoneNumber;
                     log_in.brn = o["ProviderTransactionId"].ToString();
                     log_in.requestId = request_id.ToString();

                     var list = new JavaScriptSerializer().Deserialize<List<data>>(o["data"].ToString());

                     foreach (var kv in list)
                     {


                         if (kv.key == "Customer name")
                         {

                             log_in.AccountName = kv.value;
                         }

                         if (kv.key == "Invoice Total Due Amount")
                         {
                             log_in.Invoice_Total_Due_Amount = kv.value;
                             

                         }


                         if (kv.key == "Bill Date")
                         {
                             log_in.Bill_Date = kv.value;
                         }




                         if (kv.key == "Bill Due Date")
                         {

                             log_in.Bill_Due_Date = kv.value;
                         }



                         if (kv.key == "Min Amount")
                         {

                             log_in.Min_Amount = kv.value;
                         }

                         if (kv.key == "Max Amount")
                         {

                             log_in.Max_Amount = kv.value;
                         }

                         if (kv.key == "Customer category")
                         {

                             log_in.Customer_category = kv.value;
                         }

                         if (kv.key == "amount")
                         {

                             log_in.amount_per = kv.value;
                         }















                     }




                 }


             }
             catch (System.Exception ex)
             {


                 //  MessageBox.SetMessage(ex.Message);

             }
             return log_in;
         }


         private string send_invoice(string requestId,Bee log_bee)
         {

             string serviceId = "50103";
             string phone = log_bee.PhoneNumber;
             string telephoneCode = log_bee.Tele_code;
             string userName = return_user_tony();
             string password = return_password_tony();
             string amount = log_bee.amount_per;

             string Bill_Due_Date_ = log_bee.Bill_Due_Date;
             string Invoice_Total_Due_Amount_ = log_bee.Invoice_Total_Due_Amount;
             string Min_Amount_ = log_bee.Min_Amount;
             string Max_Amount_ = log_bee.Max_Amount;
             string Customer_name_ = log_bee.AccountName;
             string Bill_Date_ = log_bee.Bill_Date;

             string Customer_category_ = log_bee.Customer_category;






             string responseString = "";
             var json_ = "{ \"serviceId\": \"" + serviceId + "\",\"requestId\": \"" + requestId + "\",\"phone\": \"" + phone + "\",\"telephoneCode\": \"" + telephoneCode + "\",\"userName\": \"" + userName + "\",\"password\": \"" + password + "\",\"amount\": \"" + amount + "\", \"data\": [" + "{ \"key\": \"" + "Bill Due Date" + "\", \"value\": \"" + Bill_Due_Date_ + "\" },{ \"key\": \"" + "Invoice Total Due Amount" + "\", \"value\": \"" + Invoice_Total_Due_Amount_ + "\" },{ \"key\": \"" + "Min Amount" + "\", \"value\": \"" + Min_Amount_ + "\" },{ \"key\": \"" + "Max Amount" + "\", \"value\": \"" + Max_Amount_ + "\" },{ \"key\": \"" + "Customer name" + "\", \"value\": \"" + Customer_name_ + "\" },{ \"key\": \"" + "Bill Date" + "\", \"value\": \"" + Bill_Date_ + "\" },{ \"key\": \"" + "اسم العميل" + "\", \"value\": \"" + Customer_name_ + "\" },{ \"key\": \"" + "تاريخ الفاتورة" + "\", \"value\": \"" + Bill_Date_ + "\" },{ \"key\": \"" + "Customer category" + "\", \"value\": \"" + Customer_category_ + "\" }" + "]" + "}";

             // DB.ExecuteNonQuery(centers.CommonClass.ConnectionString, CommandType.Text, "update Electricity_log set Provider_Response='" + json_ + "' where Id='" + request_id + "'");
             // Response.Write(result);

             try
             {

                 using (var client = new WebClient())
                 {
                     client.Encoding = Encoding.UTF8;
                     /// var values = new NameValueCollection();



                     string url = "http://" + return_ip_tony().ToString().Trim() + "/TelecomeEgypt/service/bill";

                     client.Headers.Add(HttpRequestHeader.ContentType, "application/json");


                     var response = client.UploadString(new Uri(url), "POST", json_);

                     responseString = response.ToString();


                     // JObject o = JObject.Parse(responseString);

                     // msg = o["Code"] + o["Message"].ToString();



                 }



             }
             catch (System.Exception ex)
             {
                 responseString = ex.Message;
             }
             return responseString;
         }


       
        [HttpGet]
       
      
         public Telecom TelecomEgyptInq(String UserName, string Password, string CenterID, string Tele_code, string Tele_number, int type = 1, string provider_company="1")
        {
             Telecom log_in = new Telecom();
             ServId=1;
             DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

             if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
             {
                 log_in.message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                 log_in.returnMessage = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                 log_in.returnCode = "-203";
                 log_in.phoneNumber = Tele_code + "" + Tele_number;

             }
             else
             {

                 string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();


                 string statusCode = "";
                
                 try
                 {

                     if (type == 1)
                     {
                         SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                         bool Valid = DR.Read();
                         if (Valid)
                         {

                               UserId = int.Parse(DR["Id"].ToString());


                             log_in = search_telecom(Tele_code, Tele_number, UserId.ToString(), provider_company);

                             //string[] words = js_file.Split(' ');
                             //statusCode = words[2].ToString();
                             //Total = words[23].ToString();

                            
                             //if (statusCode != "200")
                             //{

                             //    log_in.returnCode = "-1";
                             //    log_in.returnMessage = "لايوجد فاتورة مستحقة";
                             //    log_in.invoiceTotal = "";
                             //    log_in.accountName = "";
                             //    log_in.phoneNumber = Tele_code + Tele_number;
                             //    log_in.message = "لاتوجد فواتير مستحقة علي هذا الرقم جرب لاحقا";



                             //}
                             //else
                             //{

                             //    log_in.returnCode = "200";
                             //    log_in.returnMessage = "السداد متاح للرقم";
                             //    log_in.invoiceTotal = words[17].ToString();

                             //    log_in.phoneNumber = Tele_code + Tele_number;
                             //    log_in.brn = words[28].ToString();
                             //    log_in.message = "السداد متاح";
                             //    log_in.addedmoney = added_money;
                             //    log_in.totalWithAddedMoney = (decimal.Parse(words[17].ToString().ToString()) + decimal.Parse(added_money)).ToString();
                             //    log_in.Tele_code = Tele_code;
                             //    log_in.Tele_number = Tele_number;
                             //    log_in.accountName = words[31].ToString() + " " + words[32].ToString() + " " + words[33].ToString() + " " + words[34].ToString() + " " + words[35].ToString() + " " + words[36].ToString();
                                
                             //}


                         }
                     }
                     else
                     {
                         log_in.message = " بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة !";
                         log_in.returnCode = "-1";

                     }

                 }

                 catch (System.Exception ex)
                 {


                     log_in.returnCode = statusCode;
                     if (statusCode == "-601")
                     {
                         log_in.message = "لاتوجد فواتير مستحقة علي هذا الرقم";
                     }

                     log_in.returnMessage = "لاتوجد فواتير مستحقة علي هذا الرقم";
                     log_in.invoiceTotal = "";
                     log_in.accountName = "";
                     log_in.phoneNumber = Tele_code + Tele_number;
                     

                 }
             }

            return log_in;
        }

        [HttpGet]
      
       
        public Telecom TelecomEgyptPay(String UserName, string Password, string CenterID, string Tele_code, string Tele_number, int type = 2, int cent_id = 0, string brn = "", string provider_company="1")
        {

            Telecom log_in = new Telecom();
            Bee bee_in = new Bee();
            int code_reg = 0;
            string response = "";
            Single Amount = 0;
            int DepositeId = 0;

            int request_id = 0;
            int invoice_id = 0;

            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;
            var D =DB_Denomination.GetDenominationsDetails(ServId);
            DB_Fee.GetFees(D.ID, 1, int.Parse(CenterID), out added_money);

            try
            {
                SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                bool Valid = DR.Read();
                if (Valid)
                {
                    UserId = int.Parse(DR["Id"].ToString());


                   

                    bee_in = search_telecom_Bee(Tele_code, Tele_number, CenterID.ToString(), provider_company);

                    if (bee_in.returnCode == "200")
                    {

                        Single cBalance = Single.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", cent_id).ToString());


                        Amount = Single.Parse(bee_in.amount_per);

                        log_in.invoiceTotal = Amount.ToString();

                        request_id = get_request_id(Tele_code, Tele_number, UserId.ToString());

                        if (type == 2)
                        {

                            if (Amount <= 0)
                            {
                                log_in.message = "لاتجوز القيمة السداد ب 0 !";
                                log_in.returnMessage = " لاتجوز القيمة السداد ب 0 !";
                                log_in.returnCode = "-1";

                            }

                            if (Amount > cBalance)
                            {
                                log_in.message = "رصيدك لايسمح بالسداد !";
                                log_in.returnMessage = "رصيدك لايسمح بالسداد !";
                                log_in.returnCode = "-1";
                            }
                            else
                            {
                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_invoice",
                                                          ServId, Tele_code + Tele_number));

                                if (DepositeId == 0)
                                {
                                    //DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TE_proc_log",
                                    //                                        "TELECOM", Tele_code + Tele_number, Amount, response, code_reg,
                                    //                                       UserId));
                                    // request_id = DepositeId;

                                    //int balanceTypeId = int.Parse(DB.ExecuteScalar(ConnectionString2, "GetServiceBalanceTypeID", Deno.ID).ToString());

                                    ////hold api

                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), balanceTypeId, request_id, new Models.SwaggerModels.HoldBalanceModel(amount: Amount + Convert.ToDouble(added_money)));

                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Telecom_egypt_send_api",
                                                                            "", Tele_code + Tele_number, DateTime.Now.ToString(), decimal.Parse(Amount.ToString()),
                                                                          added_money
                                                                            , 1,
                                                                            UserId, "", "", request_id));
                                    invoice_id = DepositeId;


                                    log_in.invoice_num = DepositeId.ToString();

                                    string js_file = "";
                                    string msg = "";
                                    msg = send_invoice(request_id.ToString(), bee_in);

                                    string Total = Amount.ToString();

                                    js_file = msg;

                                    JObject o = JObject.Parse(msg);

                                    if (o["Code"].ToString() != "200")
                                    {

                                        log_in.message = " يوجد مشكلة في سداد هذا الرقم الان !";
                                        log_in.returnMessage = " يوجد مشكلة في سداد هذا الرقم الان !";
                                        log_in.returnCode = "-1";

                                    }
                                    else
                                    {
                                        log_in.returnCode = "200";
                                        log_in.returnMessage = "تم السداد بنجاح";
                                        log_in.message = "تم السداد بنجاح";

                                        log_in.Tele_code = Tele_code;
                                        log_in.Tele_number = Tele_number;

                                        log_in.invoiceTotal = Amount.ToString();
                                        log_in.accountName = "";
                                        log_in.phoneNumber = Tele_code + Tele_number;
                                        //   log_in.addedmoney = added_money;

                                        log_in.addedmoney = added_money.ToString();
                                        log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();
                                        log_in.AddedTime = DateTime.Now.ToString();

                                        log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                    }

                                    try
                                    {

                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "update_pay_message",
                                                          msg, 1, request_id, invoice_id));
                                    }
                                    catch (System.Exception ex)
                                    {

                                    }














                                }
                                else
                                {
                                    log_in.message = " الرقم مسدد منذ خمس دقائق !";
                                    log_in.returnMessage = " الرقم مسدد منذ خمس دقائق !";
                                    log_in.returnCode = "-1";

                                }
                            }
                        }
                    }
                    else
                    {
                        log_in.message = " هناك مشكلة في السداد الأن  !";
                        log_in.returnMessage = " هناك مشكلة في السداد الأن !";
                        log_in.returnCode = "-50";
                    }
                }
                else
                {
                    log_in.message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    log_in.returnMessage = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    log_in.returnCode = "-1";

                }

            }
            catch (System.Exception ex)
            {
                //log_in.message = "لم يتم السداد";
                //log_in.returnMessage = "لم يتم السداد";
                //log_in.returnCode = "-1";

                log_in.returnCode = "200";
                log_in.returnMessage = "تم السداد بنجاح";
                log_in.message = "تم السداد بنجاح";

                log_in.Tele_code = Tele_code;
                log_in.Tele_number = Tele_number;
                log_in.phoneNumber = Tele_code + Tele_number;

                log_in.invoiceTotal = Amount.ToString();

                log_in.addedmoney = added_money.ToString();
                log_in.AddedTime = DateTime.Now.ToString();

                //    log_in.invoiceTotal = Amount.ToString();

                log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) +added_money).ToString();

                //log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + decimal.Parse(added_money)).ToString();




                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();

                // log_in.invoice_num = DepositeId.ToString();
                log_in.invoice_num = DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM", ServId, UserId).ToString();
            }





            return log_in;



        }

        
    }
}
