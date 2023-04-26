using System;
using System.Collections.Generic;
using System.Web;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ElectricityController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 140;
        int UserId = 0;

        electricity log_in = new electricity();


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

        private int get_request_id(string account_number, int serv_id, int userid)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions",
                                                                          account_number, userid,
                                                                         serv_id).ToString());

            return req_id;
        }

        private string send_invoice(int request_id, string account_number, string Amount, string ePay_Bill_Record_ID, string Bill_Number_val, string Default_Amount, string EFinance_Fees)
        {

            string ePay_Bill_Record_ID_ = "ePay Bill Record ID";
            string Bill_Number_ = "Bill Number";
            string Default_Amount_ = "Default Amount";
            string EFinance_Fees_ = "EFinance Fees";



            int service_id = 36625;


            string responseString = "";
            var json_ = "{ \"account_number\": \"" + account_number + "\",\"amount\": \"" + Amount + "\",\"service_Id\": \"" + service_id + "\",\"request_Id\": \"" + request_id + "\",\"user_Name\": \"" + return_user_tony().ToString() + "\",\"password\": \"" + return_password_tony().ToString() + "\", \"data\": [" + "{ \"key\": \"" + ePay_Bill_Record_ID_ + "\", \"value\": \"" + ePay_Bill_Record_ID + "\" },{ \"key\": \"" + Bill_Number_ + "\", \"value\": \"" + Bill_Number_val + "\" },{ \"key\": \"" + Default_Amount_ + "\", \"value\": \"" + Default_Amount + "\" },{ \"key\": \"" + EFinance_Fees_ + "\", \"value\": \"" + EFinance_Fees + "\" }" + "]" + "}";



            try
            {

                using (var client = new WebClient())
                {




                    string url = "http://" + return_ip_tony().ToString().Trim() + "/Electricity/bill";

                    client.Headers.Add(HttpRequestHeader.ContentType, "application/json");


                    var response = client.UploadString(new Uri(url), "POST", json_);

                    responseString = response.ToString();






                }



            }
            catch (System.Exception ex)
            {
                responseString = ex.Message;
            }
            return responseString;
        }


        [HttpGet]
        [Tokenization]
        public electricity electricity(/*String UserName, string Password, string CenterID, */string account_number, string service_id, string ChannelId = "")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);


            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    log_in.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";

                    log_in.Code = "-203";
                    log_in.Account_number = account_number;

                }
                else
                {

                    //36624
                    int user_id = Convert.ToInt32(LoginedUser.UserId);
                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
                    decimal added_money = 0;
                    DB_Fee.GetFees(ServId, 0, int.Parse(LoginedUser.AccountID), out added_money);

                    //SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                    //bool Valid = DR.Read();
                    //if (Valid)
                    //{

                    //log_in.UserId = DR["Id"].ToString();
                    log_in.CenterID = LoginedUser.AccountID;

                    //user_id = int.Parse(DR["Id"].ToString());
                    string js_file = "";
                    int request_id;


                    request_id = get_request_id(account_number, int.Parse(service_id), user_id);

                    log_in.Request_id_inquiry = request_id.ToString();

                    var client = new WebClient();
                    client.Encoding = Encoding.UTF8;

                    var url = "http://" + return_ip_tony().ToString().Trim() + "/Electricity/bill?request_id=" + request_id + "&account_number=" + account_number + "&service_id=" + service_id + "&user_name=" + return_user_tony().ToString() + "&password=" + return_password_tony().ToString();


                    var content = client.DownloadString(url);



                    byte[] bytes = Encoding.Default.GetBytes(content);

                    js_file = Encoding.UTF8.GetString(bytes);

                    JObject o = JObject.Parse(js_file);

                    if (o["Code"].ToString() != "200")
                    {
                        log_in.Message = "غير مسموح بالسداد لهذا الرقم بسبب !" + " : " + o["Message"].ToString();
                        log_in.Code = "-203";
                        log_in.Account_number = account_number;
                    }
                    else
                    {
                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set amount='" + decimal.Parse(o["amount"].ToString()) + "',Code='" + o["Code"].ToString() + "',Message='" + o["Message"].ToString() + "',ProviderTransactionId='" + o["ProviderTransactionId"].ToString() + "',Provider_Response='" + js_file + "' where Id='" + request_id + "'");


                        log_in.Amount = o["amount"].ToString();
                        log_in.AddedMoney = added_money.ToString();
                        log_in.Total_Amount = (decimal.Parse(o["amount"].ToString()) + added_money).ToString();
                        log_in.Code = o["Code"].ToString();
                        log_in.Message = o["Message"].ToString();
                        log_in.Account_number = account_number;
                        log_in.Request_id_inquiry = request_id.ToString();
                        log_in.totalWithAddedMoney = (decimal.Parse(o["amount"].ToString()) + added_money).ToString();
                        log_in.AddedTime = DateTime.Now.ToString();
                        if (decimal.Parse(o["amount"].ToString()) <= 0)
                        {


                            log_in.Total_Amount = o["amount"].ToString();
                            log_in.totalWithAddedMoney = added_money.ToString();
                        }

                        var list = new JavaScriptSerializer().Deserialize<List<data>>(o["data"].ToString());

                        foreach (var kv in list)
                        {
                            if (kv.key == "ePay Bill Record ID")
                            {
                                log_in.EPay_Bill_Record_ID = kv.value;
                            }

                            if (kv.key == "Bill Number")
                            {
                                log_in.Bill_Number_val = kv.value;

                            }


                            if (kv.key == "due Date")
                            {

                                log_in.Due_Date = kv.value;
                            }


                            if (kv.key == "Name")
                            {

                                log_in.AccountName = kv.value;
                            }


                            if (kv.key == "Address")
                            {

                                log_in.Address = kv.value;
                            }


                            if (kv.key == "Bills Count")
                            {

                                log_in.Bills_Count = kv.value;
                            }

                            if (kv.key == "Biller ID")
                            {



                                log_in.Bill_Number = kv.value;
                            }

                            if (kv.key == "Default Amount")
                            {

                                log_in.Default_Amount = kv.value;
                            }


                            if (kv.key == "EFinance Fees")
                            {

                                log_in.EFinance_Fees = kv.value;
                            }


                            if (kv.key == "Ref Info")
                            {

                                log_in.Ref_Info = kv.value;
                            }









                        }



                    }





                    //}
                    //else
                    //{
                    //    log_in.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    log_in.Code = "-203";
                    //    log_in.Account_number = account_number;
                    //}
                }


            }
            catch (System.Exception ex)
            {
                log_in.Message = "لايسمج بالسداد";
                log_in.Code = "-203";
                log_in.Account_number = account_number;

            }

            return log_in;

        }

        [HttpGet]
        [Tokenization]
        public electricity electricity(/*String UserName, string Password, string CenterID,*/ string account_number, string Amount_val, string AccountName, string Address, string Due_Date, string Bills_Count, string ePay_Bill_Record_ID, string Bill_Number_val, string Default_Amount, string EFinance_Fees, string service_id, string ChannelId = "")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();
            decimal added_money = 0;
            DB_Fee.GetFees(ServId, 0, int.Parse(LoginedUser.AccountID), out added_money);

            Single Amount = 0;
            int DepositeId = 0;

            int request_id;
            int user_id;

            try
            {

                //SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                //bool Valid = DR.Read();
                //if (Valid)
                //{
                log_in.UserId = LoginedUser.UserId;
                log_in.CenterID = LoginedUser.AccountID;
                user_id = int.Parse(LoginedUser.UserId);
                // Single Amount;
                // int DepositeId;
                Single total_inv;
                Amount = Single.Parse(Amount_val);
                total_inv = Amount + Single.Parse(added_money.ToString());

                request_id = get_request_id(account_number, int.Parse(service_id), user_id);

                Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

                if (Amount < 1)
                {
                    log_in.Message = " لايسمح بقيمة زيرو واقل قيمة للسداد لكل فواتيرالكهرباء بأقل من  1 جنيها !";
                    log_in.Code = "-201";
                    log_in.Account_number = account_number;
                    log_in.Request_id_payment = request_id.ToString();
                }

                else
                {
                    if (total_inv <= cBalance)
                    {
                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "valid_invoice",
                                                      140, account_number));

                        if (DepositeId == 0)
                        {


                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "electricity_egypt_send",
                                                             service_id, account_number, AccountName,
                                                             Address, Due_Date, Amount, added_money, 1,
                                                             user_id, "", "", null, request_id.ToString()));



                            string msg = "";


                            msg = send_invoice(request_id, account_number, Amount_val, ePay_Bill_Record_ID, Bill_Number_val, Default_Amount, EFinance_Fees);


                            log_in.Account_number = account_number.ToString();
                            log_in.AccountName = AccountName;
                            log_in.Address = Address;
                            log_in.Due_Date = Due_Date;
                            log_in.Bill_Number_val = Bill_Number_val;
                            log_in.Bills_Count = Bills_Count;
                            log_in.Default_Amount = Default_Amount;
                            log_in.EFinance_Fees = EFinance_Fees;
                            log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;


                            log_in.Amount = Amount.ToString();
                            log_in.AddedMoney = added_money.ToString();
                            log_in.Total_Amount = (decimal.Parse(Amount.ToString()) + added_money).ToString();


                            log_in.Code = "200";
                            log_in.Message = "تم السداد بنجاح";
                            log_in.AddedTime = DateTime.Now.ToString();
                            log_in.CenterID = LoginedUser.AccountID;
                            log_in.Request_id_payment = request_id.ToString();
                            log_in.totalWithAddedMoney = (decimal.Parse(Amount.ToString()) + added_money).ToString();

                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "INVOICE_NUM",
                                                                  ServId, int.Parse(LoginedUser.UserId)));

                            log_in.Invoice_num = DepositeId.ToString();
                            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                            int result = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay",
                                                         msg, 140));



                        }
                        else
                        {
                            log_in.Message = "هناك فاتورة مسددة لهذا الرقم من فتره خمسة دقائق";
                            log_in.Code = "-206";
                            log_in.Account_number = account_number;

                        }




                    }
                    else
                    {
                        log_in.Message = "رصيدك لايسمح بالسداد  !";
                        log_in.Code = "-202";
                        log_in.Account_number = account_number;

                    }
                }
                //}
                //else
                //{
                //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                //    log_in.Code = "-203";
                //    log_in.Account_number = account_number;
                //}


            }
            catch (System.Exception ex)
            {

                log_in.Code = "200";
                log_in.Message = "تم السداد بنجاح";
                log_in.Account_number = account_number.ToString();
                log_in.AccountName = AccountName;
                log_in.Address = Address;
                log_in.Due_Date = Due_Date;
                log_in.Bill_Number_val = Bill_Number_val;
                log_in.Bills_Count = Bills_Count;
                log_in.Default_Amount = Default_Amount;
                log_in.EFinance_Fees = EFinance_Fees;
                log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                log_in.CenterID = LoginedUser.AccountID;
                log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

            }

            return log_in;

        }


    }
}
