using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Data;
using System.Web.Script.Serialization;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.Text;
using Newtonsoft.Json;

namespace MomknServices.Controllers
{
    public class OneCardController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        Log l = new Log();
        int ServId = 146;
        decimal Amount = 0;
        int DepositeId = 0, UserId = 0;
        string productName = "";
        int RequestID = 0;
        string[] PSC = new string[4];
        DataTable DtMsg;
        Denomination D;
        DenominationServiceProvider DS;
        PaymentRes log_in = new PaymentRes();

        IAccountsApi api;
        public OneCardController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        private int get_request_id(string userid, string mobile, string ServId, int transactions_types_id, int? request_id_inquiry)
        {
            int req_id;



            req_id = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "OneCard_actions",
                                                                          mobile, userid,
                                                                         ServId, transactions_types_id, request_id_inquiry).ToString());


            return req_id;
        }




        [HttpPost]
        [Tokenization]
        public ProductCategoryRes GetCategory(string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            ProductCategoryRes balList = new ProductCategoryRes();


            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
            //{



            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);
                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                }
                else
                {

                    DataSet ds;

                    ds = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from OneCardCategory");

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        ProductCategory log_ver = new ProductCategory();

                        log_ver.CategoryID = int.Parse(ds.Tables[0].Rows[i]["CategoryID"].ToString());
                        log_ver.CategoryName = ds.Tables[0].Rows[i]["CategoryName"].ToString();
                        log_ver.CategoryNameAr = ds.Tables[0].Rows[i]["CategoryNameAr"].ToString();




                        balList.products_all.Add(log_ver);
                    }

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                    }

                }


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }

            balList.Message = DtMsg.Rows[0][1].ToString();
            balList.Code = DtMsg.Rows[0][0].ToString();
            return balList;

        }

        [HttpPost]
        [Tokenization]
        public ProductRes GetProductCategory([FromBody] ProductCategoryReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            ProductRes balList = new ProductRes();


            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
            //{



            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);
                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {

                    DataSet ds;

                    ds = DB.ExecuteDataset(ConnectionString2, "GetOneCardBycategoryID", model.CategoryID);

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        Product log_ver = new Product();

                        log_ver.productCode = ds.Tables[0].Rows[i]["productCode"].ToString();
                        log_ver.nameAr = ds.Tables[0].Rows[i]["nameAr"].ToString();
                        log_ver.nameEn = ds.Tables[0].Rows[i]["nameEn"].ToString();
                        log_ver.productPrice = ds.Tables[0].Rows[i]["productPrice"].ToString();
                        log_ver.productCurrency = ds.Tables[0].Rows[i]["productCurrency"].ToString();
                        log_ver.posPrice = Math.Round(decimal.Parse(ds.Tables[0].Rows[i]["posPrice"].ToString()), 2).ToString();
                        log_ver.posCurrency = ds.Tables[0].Rows[i]["posCurrency"].ToString();
                        log_ver.available = ds.Tables[0].Rows[i]["available"].ToString();
                        log_ver.merchantNameAr = ds.Tables[0].Rows[i]["merchantNameAr"].ToString();
                        log_ver.merchantNameEn = ds.Tables[0].Rows[i]["merchantNameEn"].ToString();



                        balList.products_all.Add(log_ver);
                    }

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                    }

                }


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            balList.Code = DtMsg.Rows[0][0].ToString();
            balList.Message = DtMsg.Rows[0][1].ToString();

            return balList;

        }

        [HttpPost]
        [Tokenization]
        public ProductRes Get(string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;

            ProductRes balList = new ProductRes();

            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
            //{



            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);
                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                }
                else
                {

                    DataSet ds;

                    ds = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from OneCard");

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        Product log_ver = new Product();

                        log_ver.productCode = ds.Tables[0].Rows[i]["productCode"].ToString();
                        log_ver.nameAr = ds.Tables[0].Rows[i]["nameAr"].ToString();
                        log_ver.nameEn = ds.Tables[0].Rows[i]["nameEn"].ToString();
                        log_ver.productPrice = ds.Tables[0].Rows[i]["productPrice"].ToString();
                        log_ver.productCurrency = ds.Tables[0].Rows[i]["productCurrency"].ToString();
                        log_ver.posPrice = Math.Round(decimal.Parse(ds.Tables[0].Rows[i]["posPrice"].ToString()), 2).ToString();
                        log_ver.posCurrency = ds.Tables[0].Rows[i]["posCurrency"].ToString();
                        log_ver.available = ds.Tables[0].Rows[i]["available"].ToString();
                        log_ver.merchantNameAr = ds.Tables[0].Rows[i]["merchantNameAr"].ToString();
                        log_ver.merchantNameEn = ds.Tables[0].Rows[i]["merchantNameEn"].ToString();



                        balList.products_all.Add(log_ver);
                    }

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                    }

                }


            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            balList.Code = DtMsg.Rows[0][0].ToString(); ;
            balList.Message = DtMsg.Rows[0][1].ToString(); ;
            return balList;

        }



        [HttpPost]
        [Tokenization]
        public ProductRes GetProduct([FromBody] ProductReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string ProductCode = model.ProductCode;


            ProductRes ProList = new ProductRes();
            Product P = new Product();


            log_in.UserId = UserId.ToString();

            log_in.CenterID = CenterID;

            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
            }
            else
            {

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                //string value = Convert.ToString(DB.ExecuteScalar(ConnectionString2, "GetOneCardProduct" + ProductCode));
                DataSet ProductDataSet = DB.ExecuteDataset(ConnectionString2, "GetOneCardProduct", ProductCode);
                if (ProductDataSet.Tables.Count > 0)
                {
                    if (ProductDataSet.Tables[0].Rows.Count > 0)
                    {
                        D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(ProductDataSet.Tables[0].Rows[0]["posPrice"].ToString()), ProductCode);
                        //DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, ProductDataSet.Tables[0].Rows[0]["posCurrency"].ToString(), ProductCode));
                        if (D != null)
                        {
                            DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                            if (D.ID != 0)
                            {


                                RequestID = get_request_id(UserId.ToString(), "0", ServId.ToString(), 19, null);
                                l.LoggerFile = "taskOneCardLogger";
                                l.Request = "productCode=" + ProductCode;

                                //string added_money = DB.ExecuteScalar(ConnectionString2, "Getaddedmoney", ServId).ToString();

                                try
                                {
                                    //Integeration.Instance.DenominationID = DenominationId;
                                    //Integeration.Instance.GetPSC(PSC, DenominationId);

                                    l.ProviderRequest = "productCode=" + ProductCode;
                                    //var baseAddress = PSC[0] + "getProductInfo";

                                    //var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                                    //http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));

                                    //http.ContentType = "application/json";
                                    //http.Method = "POST";
                                    //http.Timeout = int.Parse(PSC[1]);

                                    //using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                                    //{
                                    //string json = new JavaScriptSerializer().Serialize(new
                                    //{
                                    //productCode = ProductCode.ToString()

                                    //});

                                    //streamWriter.Write(json);
                                    //}

                                    //var httpResponse = (HttpWebResponse)http.GetResponse();
                                    //using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                                    //{
                                    //var result = streamReader.ReadToEnd();
                                    //JObject o = JObject.Parse(result);
                                    //P = new JavaScriptSerializer().Deserialize<Product>(o["product"].ToString());
                                    P.productCode = ProductCode;
                                    P.nameAr = ProductDataSet.Tables[0].Rows[0]["nameAr"].ToString();
                                    P.nameEn = ProductDataSet.Tables[0].Rows[0]["nameEn"].ToString();
                                    P.productPrice = ProductDataSet.Tables[0].Rows[0]["productPrice"].ToString();
                                    P.productCurrency = ProductDataSet.Tables[0].Rows[0]["productCurrency"].ToString();
                                    P.available = ProductDataSet.Tables[0].Rows[0]["available"].ToString();
                                    P.merchantNameAr = ProductDataSet.Tables[0].Rows[0]["merchantNameAr"].ToString();
                                    P.merchantNameEn = ProductDataSet.Tables[0].Rows[0]["merchantNameEn"].ToString();
                                    P.posCurrency = ProductDataSet.Tables[0].Rows[0]["posCurrency"].ToString();
                                    P.posPrice = ProductDataSet.Tables[0].Rows[0]["posPrice"].ToString();

                                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(P.posPrice)).ToString();
                                    decimal added_money = 0;
                                    DB_Fee.GetFees(D.ID, decimal.Parse(P.posPrice), int.Parse(CenterID), out added_money);

                                    P.addedMoney = added_money.ToString();
                                    P.totalWithAddedMoney = (decimal.Parse(P.posPrice) + decimal.Parse(P.addedMoney)).ToString();


                                    //l.ProviderResponse = "result=" + result;


                                    //}

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                    ProList.products_all.Add(P);

                                }
                                catch (System.Exception ex)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage(GetData.GetCode(ex.Message), DS.ServiceProviderID, model.Language);
                                }
                            }
                        }
                        else
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                    }
                    else
                    {

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }
            }


            //}
            //else
            //{

            //    ProList.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
            //    ProList.Code = "-203";

            //}
            l.Response = "productCode=" + ProductCode + " & product_details=" + new JavaScriptSerializer().Serialize(ProList);
            l.WriteLog();
            ProList.RequestId = RequestID.ToString();

            ProList.Code = DtMsg.Rows[0][0].ToString();
            ProList.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, "[UpdateOneCard_log]", RequestID, new JavaScriptSerializer().Serialize(ProList), ProList.Code, ProList.Message);
            return ProList;

        }



        [HttpPost]
        [Tokenization]
        public PaymentRes Payment([FromBody] PaymentReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string Mobile = model.MobileNumber;
            string Name_person = model.NamePerson;
            int InqRequestID = int.Parse(model.RequestId);


            string count_trans = "0", ProviderResponse = "", productcode = "", value = "0";
            decimal added_money = 0;
            decimal total_inv = 0;



            int NewRequestId = 0;
            string TransactionId = "", msg = ""; ;

            int RequestStatus = 1;



            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, CenterID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    log_in.Mobile = Mobile;
                }
                else
                {

                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                    log_in.UserId = UserId.ToString();

                    log_in.CenterID = CenterID;




                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", int.Parse(CenterID)).ToString());
                    myDataSet = DB.ExecuteDataset(ConnectionString2, "get_CountOneCard_log", InqRequestID, CenterID);
                    if (myDataSet.Tables.Count > 0)
                    {
                        ProviderResponse = Convert.ToString(myDataSet.Tables[0].Rows[0]["Provider_Response"]);
                        JObject o = JObject.Parse(ProviderResponse);
                        List<Product> Lp = new JavaScriptSerializer().Deserialize<List<Product>>(o["products_all"].ToString());
                        productcode = Lp[0].productCode.ToString();

                        DataSet ProductDataSet = DB.ExecuteDataset(ConnectionString2, "GetOneCardProduct", productcode);
                        if (ProductDataSet.Tables.Count > 0 && ProductDataSet.Tables[0].Rows.Count > 0)
                        {

                            value = ProductDataSet.Tables[0].Rows[0]["posPrice"].ToString();
                            //productName = Lp[0].merchantNameAr.ToString();
                            D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(value), productcode);

                            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, value, productcode));
                            if (D.ID != 0)
                            {

                                count_trans = (DB.ExecuteScalar(ConnectionString2, "CountOneCardTransaction", InqRequestID, 1).ToString());
                                if (count_trans == "0")
                                {



                                    //string added_money = DB.ExecuteScalar(ConnectionString2, "Get_fees_values", ServId, LoginedUser.AccountID, float.Parse(P.posPrice)).ToString();
                                    DB_Fee.GetFees(D.ID, decimal.Parse(Lp[0].posPrice), int.Parse(CenterID), out added_money);

                                    //value
                                    //total_added_money = Single.Parse(added_money) + ((Single.Parse(value) * 8) / 100);

                                    //value
                                    Amount = decimal.Parse(value);
                                    total_inv = Amount + added_money;


                                    try
                                    {



                                        RequestID = get_request_id(UserId.ToString(), Mobile, ServId.ToString(), 1, InqRequestID);

                                        if (Amount < 1)
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, model.Language);
                                            DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                            log_in.Mobile = Mobile;
                                            log_in.Request_id = RequestID.ToString();

                                        }

                                        else
                                        {
                                            if (total_inv <= cBalance)
                                            {



                                                NewRequestId = DB_Request.AddRequest(model.HostTransactionId, Convert.ToInt32(CenterID), D.ID, (float)Amount, "", LoginedUser.ChannelIdentifier);
                                                DataSet ds = DB.ExecuteDataset(ConnectionString2, "GetFailedTransaction", productcode);

                                                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                                {
                                                    DataRow row = ds.Tables[0].Rows[0];
                                                    if (row["Id"] != DBNull.Value)
                                                    {
                                                        var trx = new
                                                        {
                                                            Id = row["Id"].ToString(),
                                                            ProductId = row["ProductCode"].ToString(),
                                                            TrxRefNumber = row["TrxRefNumber"].ToString(),
                                                            Serial = row["Serial"].ToString(),
                                                            Pin = row["Pin"].ToString(),
                                                        };
                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(
              ConnectionString2,
              "OneCard_egypt_sendMagic",
              "EGP",
              productName,
              trx.Serial,
              Amount,
              added_money,
              1,
              UserId,
              Name_person,
              Mobile,
               trx.Serial,
              trx.TrxRefNumber
          ));

                                                        RequestStatus = 2;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);


                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay",
                                                                                  msg, 146));

                                                        // لو محتاج تعمل Insert في تابل تاني أو تكمل باقي الـ Flow
                                                        // تكمله هنا 👇
                                                        log_in.Serial = trx.Serial;
                                                        log_in.Secret = trx.Pin;
                                                        log_in.Amount = Amount.ToString();
                                                        log_in.AddedMoney = added_money.ToString();
                                                        log_in.Total_Amount = (Amount + added_money).ToString();
                                                        log_in.Invoice_num = DepositeId.ToString();
                                                        log_in.Mobile = Mobile;
                                                        log_in.Request_id = RequestID.ToString();
                                                        log_in.AddedTime = DateTime.Now.ToString();
                                                        log_in.totalWithAddedMoney = (Amount + added_money).ToString();

                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(
                                                                                  Convert.ToInt32(CenterID),
                                                                                  (Amount + added_money),
                                                                                  Amount,
                                                                                  added_money,
                                                                                  0,
                                                                                  D.ID.ToString(),
                                                                                  Convert.ToInt32(log_in.Invoice_num),
                                                                                  "",
                                                                                  false,
                                                                                  NewRequestId).ToString();

                                                        log_in.BalanceNow = DB.ExecuteScalar(
                                                                                System.Configuration.ConfigurationManager
                                                                                      .ConnectionStrings["MomknConnection"].ConnectionString,
                                                                                "GetCurrentBalance",
                                                                                CenterID).ToString();

                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), D.ID, Amount);
                                                        commission.Exeucte();
                                                    }
                                                    else
                                                    {
                                                        msg = send_invoice_direct(productcode, NewRequestId.ToString());

                                                        if (!string.IsNullOrEmpty(msg))
                                                        {
                                                            o = JObject.Parse(msg);

                                                            // ✅ بدل الاعتماد على errorCode نعتمد على status
                                                            if (o["Status"] != null && o["Status"].ToObject<bool>() == true)
                                                            {
                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "OneCard_egypt_sendMagic",
                                                                                          "EGP", productName, o["Serial"].ToString(),
                                                                                          Amount, added_money, 1,
                                                                                          UserId, Name_person, Mobile, o["Pin"].ToString(), o["BbTrxRefNumber"].ToString()));

                                                                RequestStatus = 2;
                                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay",
                                                                                          msg, 146));

                                                                log_in.Serial = o["Serial"].ToString();
                                                                // ✅ Secret بقت Pin
                                                                log_in.Secret = o["Pin"].ToString();
                                                                log_in.Amount = Amount.ToString();
                                                                log_in.AddedMoney = added_money.ToString();
                                                                log_in.Total_Amount = (Amount + added_money).ToString();

                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                                log_in.AddedTime = DateTime.Now.ToString();
                                                                log_in.Mobile = Mobile;
                                                                log_in.Request_id = RequestID.ToString();
                                                                log_in.totalWithAddedMoney = (Amount + added_money).ToString();
                                                                log_in.Invoice_num = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(
                                                                                    Convert.ToInt32(CenterID),
                                                                                    (Amount + added_money),
                                                                                    Amount,
                                                                                    added_money,
                                                                                    0,
                                                                                    D.ID.ToString(),
                                                                                    Convert.ToInt32(log_in.Invoice_num),
                                                                                    "",
                                                                                    false,
                                                                                    NewRequestId).ToString();

                                                                log_in.BalanceNow = DB.ExecuteScalar(
                                                                                        System.Configuration.ConfigurationManager
                                                                                              .ConnectionStrings["MomknConnection"].ConnectionString,
                                                                                        "GetCurrentBalance",
                                                                                        CenterID).ToString();

                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), D.ID, Amount);
                                                                commission.Exeucte();
                                                            }
                                                            else
                                                            {
                                                                // ✅ لو status=false نعتبرها خدمة غير مفعلة / فشل
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                                                log_in.Mobile = Mobile;
                                                                log_in.Request_id = RequestID.ToString();
                                                            }
                                                        }
                                                        else
                                                        {
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                                            log_in.Mobile = Mobile;
                                                            log_in.Request_id = RequestID.ToString();
                                                        }
                                                    }
                                                }
                                                //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(CenterID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)total_inv));
                                                //productcode
                                                else
                                                {
                                                    msg = send_invoice_direct(productcode, NewRequestId.ToString());

                                                    if (!string.IsNullOrEmpty(msg))
                                                    {
                                                        o = JObject.Parse(msg);

                                                        // ✅ بدل الاعتماد على errorCode نعتمد على status
                                                        if (o["Status"] != null && o["Status"].ToObject<bool>() == true)
                                                        {
                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "OneCard_egypt_sendMagic",
                                                                                      "EGP", productName, o["Serial"].ToString(),
                                                                                      Amount, added_money, 1,
                                                                                      UserId, Name_person, Mobile, o["Pin"].ToString(), o["BbTrxRefNumber"].ToString()));

                                                            RequestStatus = 2;
                                                            DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Etisalat_pay",
                                                                                      msg, 146));

                                                            log_in.Serial = o["Serial"].ToString();
                                                            // ✅ Secret بقت Pin
                                                            log_in.Secret = o["Pin"].ToString();
                                                            log_in.Amount = Amount.ToString();
                                                            log_in.AddedMoney = added_money.ToString();
                                                            log_in.Total_Amount = (Amount + added_money).ToString();

                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                            log_in.AddedTime = DateTime.Now.ToString();
                                                            log_in.Mobile = Mobile;
                                                            log_in.Request_id = RequestID.ToString();
                                                            log_in.totalWithAddedMoney = (Amount + added_money).ToString();
                                                            log_in.Invoice_num = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(
                                                                                Convert.ToInt32(CenterID),
                                                                                (Amount + added_money),
                                                                                Amount,
                                                                                added_money,
                                                                                0,
                                                                                D.ID.ToString(),
                                                                                Convert.ToInt32(log_in.Invoice_num),
                                                                                "",
                                                                                false,
                                                                                NewRequestId).ToString();

                                                            log_in.BalanceNow = DB.ExecuteScalar(
                                                                                    System.Configuration.ConfigurationManager
                                                                                          .ConnectionStrings["MomknConnection"].ConnectionString,
                                                                                    "GetCurrentBalance",
                                                                                    CenterID).ToString();

                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(CenterID), D.ID, Amount);
                                                            commission.Exeucte();
                                                        }
                                                        else
                                                        {
                                                            // ✅ لو status=false نعتبرها خدمة غير مفعلة / فشل
                                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                                            log_in.Mobile = Mobile;
                                                            log_in.Request_id = RequestID.ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                                        log_in.Mobile = Mobile;
                                                        log_in.Request_id = RequestID.ToString();
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    catch (SqlException sqlex)
                                    {

                                        if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                                        else
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                                        log_in.Mobile = Mobile;
                                        log_in.Request_id = RequestID.ToString();

                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, model.Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);

                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);

                                log_in.Mobile = Mobile;
                                log_in.Request_id = RequestID.ToString();
                            }
                            //}
                            //else
                            //{
                            //    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                            //    log_in.Code = "-203";
                            //    log_in.Mobile = Mobile;
                            //    RequestStatus = 3;
                            //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                            //}

                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                    }
                }
            }
            catch (System.Exception ex)
            {



                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                log_in.Mobile = Mobile;
                log_in.AddedTime = DateTime.Now.ToString();

                RequestStatus = 3;
                string logFilePath = @"C:\DB\NonDeductedCentersOrange.txt";
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("====================================================");
                sb.AppendLine($"DateTime     : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                 sb.AppendLine($"ERROR        : {ex}");
                sb.AppendLine("====================================================");
                File.AppendAllText(logFilePath, sb.ToString());

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                log_in.Request_id = RequestID.ToString();

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(CenterID), NewRequestId));
            }
            log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
            log_in.Code = DtMsg.Rows[0][0].ToString();
            log_in.Message = DtMsg.Rows[0][1].ToString();
            DB.ExecuteNonQuery(ConnectionString2, "[UpdateOneCard_log]", RequestID, msg, log_in.Code, log_in.Message);
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            log_in.TransactionId = TransactionId;
            return log_in;


        }


        private string send_invoice_direct(string productCode, string trxRefNumber)
        {
            string response = string.Empty;
            string logFilePath = @"C:\DB\NonDeductedCentersOrange.txt";

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string BaseAddress = $"http://45.240.88.121:8900/api/OneCard/PurchaseProduct?_productCode={productCode}&_trxRefNumber={trxRefNumber}";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.Method = "POST";
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Timeout = 120000;

                // ✅ لازم تبعت Body علشان Content-Length يتبعت
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write("{}"); // أو ممكن تبعتها فاضية ""
                    streamWriter.Flush();
                }

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        response = streamReader.ReadToEnd();
                    }
                }

                // ====== log success ======
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("====================================================");
                sb.AppendLine($"DateTime     : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine($"ProductCode  : {productCode}");
                sb.AppendLine($"TrxRefNumber : {trxRefNumber}");
                sb.AppendLine($"RequestUrl   : {BaseAddress}");
                sb.AppendLine($"Response     : {response}");
                sb.AppendLine("====================================================");
                File.AppendAllText(logFilePath, sb.ToString());
            }
            catch (System.Exception ex)
            {
                // ====== log error ======
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("====================================================");
                sb.AppendLine($"DateTime     : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine($"ProductCode  : {productCode}");
                sb.AppendLine($"TrxRefNumber : {trxRefNumber}");
                sb.AppendLine($"RequestUrl   : http://45.240.88.121:8900/api/OneCard/PurchaseProduct?_productCode={productCode}&_trxRefNumber={trxRefNumber}");
                sb.AppendLine($"ERROR        : {ex}");
                sb.AppendLine("====================================================");
                File.AppendAllText(logFilePath, sb.ToString());

                response = $"ERROR: {ex.Message}";
            }

            return response;
        }


        private string send_invoice(string productCode, string reqest_id, string mobile, string amount, int DenominationId)
        {
            string action_result = "";

            try
            {

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(PSC[0] + "purchaseProduct");
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = int.Parse(PSC[1]);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {


                        productCode = productCode,
                        terminalId = "123456",
                        transactionId = reqest_id

                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();

                    if (statusCode.ToString() == "OK")
                    {

                        action_result = result;
                    }
                    else
                    {
                        action_result = "";
                    }
                }

            }
            catch (System.Exception ex)
            {
                action_result = ex.Message;
            }

            return action_result;

        }
    }
}
