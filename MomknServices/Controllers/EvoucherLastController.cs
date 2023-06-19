using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Collections.Specialized;
using MomknServices.Classes;
using System.Web.Script.Serialization;
using MomknServices.DBLayer;
using System.Web;
using System.IO;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.Text;

namespace MomknServices.Controllers
{
    public class EvoucherLastController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        string[] PSC = new string[4];
        int UserId = 0, error = 0, ServId;
        string vou_no = "", response = "", serial_no = "", ProviderTransactionId = "", providerId = "", resp = "";
        int query_result = 0, DepositeId = 0, NewRequestId = 0;
        string TransactionId = "";
        int RequestStatus = 1;
        DataTable DtMsg;
        Log l = new Log();
        Denomination D;
        DenominationServiceProvider DS;
        Evoucher echarge_log = new Evoucher();
        EvoucherDetail voucher = new EvoucherDetail();
        DenominationProviderConfiguration DPC;

        IAccountsApi api;
        public EvoucherLastController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        //private EvoucherDetail Inquiry_vouchers_we(string SenderTrans, string Amount)
        //{



        //    string result = "", voucher_no = "", serial_number = "", StatusCode = "";



        //    try
        //    {


        //        InqFields Fields_ = new InqFields();
        //        Fields_.SFId = 1735;
        //        Fields_.Label = "Amount";
        //        Fields_.Value = Amount.ToString();

        //        List<InqFields> Fields = new List<InqFields>();

        //        Fields.Add(Fields_);


        //        khadamatyIntegration k = new khadamatyIntegration();

        //        k.khadamatyIntegrationPay(decimal.Parse(Amount), 0, null, null, null, null, 356, Fields, SenderTrans, 1, DenominationId);
        //        l.ProviderRequest = "transaction_id= " + SenderTrans + " & " + k.ToString();

        //        result = k.Payment();
        //        l.ProviderResponse = "transaction_id= " + SenderTrans + " & " + result;

        //        if (!string.IsNullOrEmpty(result) && Validates.CheckJSON(result))
        //        {
        //            JObject o = JObject.Parse(result);

        //            try
        //            {


        //                voucher.Code = o["StatusCode"].ToString();

        //                voucher.ProviderTransactionId = o["KHDTransId"].ToString();

        //                voucher.ProviderId = "5";

        //                StatusCode = o["StatusCode"].ToString();
        //                voucher.Message = o["StatusDescription"].ToString();
        //                voucher.ReponseMessage = o["StatusCode"].ToString() + " " + o["StatusDescription"].ToString();
        //            }

        //            catch (Exception e)
        //            {
        //                voucher.Message = e.Message;
        //            }

        //            try
        //            {

        //                if (StatusCode == "1")
        //                {


        //                    JObject Reciept = JObject.Parse(o["Reciept"].ToString());
        //                    var list = new JavaScriptSerializer().Deserialize<List<InqFields>>(Reciept["Fields"].ToString());

        //                    foreach (var payed in list)
        //                    {
        //                        if (payed.SFId == 1723)
        //                        {
        //                            serial_number = payed.Value.ToString();
        //                            voucher.Serial = serial_number;
        //                        }

        //                        if (payed.SFId == 1724)
        //                        {
        //                            voucher_no = payed.Value.ToString();
        //                            voucher.Voucher_num = voucher_no;

        //                        }
        //                    }

        //                }

        //            }

        //            catch (Exception ex)
        //            {
        //                voucher.Code = "-1";
        //                voucher.Voucher_num = "-1";
        //                voucher.Serial = "-1";
        //                voucher.ReponseMessage = ex.Message;
        //                voucher.Message = ex.Message;
        //            }


        //        }

        //        else
        //        {
        //            voucher.Code = "-1";
        //            voucher.Voucher_num = "-1";
        //            voucher.Serial = "-1";
        //            voucher.ReponseMessage = result;


        //        }







        //    }




        //    catch (Exception e)
        //    {
        //        voucher.Code = "-1";
        //        voucher.Voucher_num = "-1";
        //        voucher.Serial = "-1";


        //        voucher.ReponseMessage = e.Message;
        //    }


        //    return voucher;
        //}
        private EvoucherDetail Inquiry_vouchers(string query_result, string Amount, string service_id_beee, string network_id, int DenominationId, int providerID, string OperatorID, int UserId, int NewRequestId)
        {
            try
            {


                if (network_id == "2" || network_id == "3")
                {
                    response = VoucherIntegeration.Inquiry_vouchers(query_result.ToString(), Amount.ToString(), service_id_beee.ToString(), 1, DenominationId, UserId, NewRequestId);
                    if (Validates.CheckJSON(response))
                    {
                        JObject o = JObject.Parse(response);
                        List<VoucherData> Vouchers = new JavaScriptSerializer().Deserialize<List<VoucherData>>(o["vouchers"].ToString());
                        voucher.ReponseMessage = response;
                        voucher.Code = "200";
                        foreach (var V in Vouchers)
                        {
                            voucher.Voucher_num = V.pin;
                            voucher.Serial = V.serial;
                        }
                        voucher.ProviderTransactionId = "";
                        voucher.ProviderId = "0";
                        voucher.Message = "تم طباعه الكارت بنجاح " + " From Momkn 2 " + " " + "[رسالة رقم 8]";
                    }
                    else
                    {
                        voucher.Code = GetData.GetCode(response).ToString();
                        voucher.Message = GetData.SetMessage(voucher.Code, ServId);


                    }
                }
                else
                {
                    //Integeration.Instance.DenominationID = DenominationId;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    //var client = new WebClientEx();
                    //client.Timeout = int.Parse(PSC[1]); // Daft timeout period

                    //l.ProviderRequest = "transaction_id= " + query_result + " & amount= " + Amount + " & service_id= " + service_id_beee;
                    //action_result = PSC[0] + "request_id=" + query_result + "&amount=" + Amount.ToString() + "&service_id=" + service_id_beee + "&user_name=" + PSC[2] + "&password=" + PSC[3] + "&terminalId=101";
                    //error = 2;
                    //PSC[0] = "";
                    string BaseAddress = string.Format("http://localhost:8100/api/Momken/MomkenVoucher?networkId={0}&serviceID={1}&serviceAmount={2}&requestId={3}", network_id, service_id_beee, Amount, NewRequestId);
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "GET";
                    httpWebRequest.Timeout = 60000;

                    HttpStatusCode statusCode;
                    string databaseRes = null;
                    if (UserId != 5762 && UserId != 7115)
                        databaseRes = Convert.ToString(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                            "GetVoucherFromStock", service_id_beee, Amount, UserId, NewRequestId));

                    if (!string.IsNullOrEmpty(databaseRes))
                    {
                        response = databaseRes;

                        JObject o = JObject.Parse(response);
                        voucher.ReponseMessage = response;
                        if (o["code"].ToString() == "200")
                        {
                            voucher.Code = "200";
                            try
                            {
                                voucher.Voucher_num = o["pin"].ToString();
                                voucher.Serial = o["serialNumber"].ToString();
                                if ((o["providerTransactionID"] != null))
                                    voucher.ProviderTransactionId = o["providerTransactionID"].ToString();
                                else
                                    voucher.ProviderTransactionId = "";
                                voucher.ProviderId = o["providerID"].ToString();
                                voucher.Message = o["message"].ToString();

                            }
                            catch (System.Exception)
                            {
                                error = 4;
                                voucher.Code = "-1";
                                voucher.Voucher_num = "-1";
                                voucher.Serial = "-1";
                            }
                        }
                        else
                        {
                            voucher.Code = o["code"].ToString();
                            voucher.Voucher_num = "-1";
                            voucher.Serial = "-1";
                        }
                    }
                    else
                    {
                        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();

                        statusCode = httpResponse.StatusCode;

                        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            response = streamReader.ReadToEnd();

                            JObject o = JObject.Parse(response);
                            voucher.ReponseMessage = response;
                            if (o["code"].ToString() == "200")
                            {
                                voucher.Code = "200";
                                try
                                {
                                    voucher.Voucher_num = o["pin"].ToString();
                                    voucher.Serial = o["serialNumber"].ToString();
                                    if ((o["providerTransactionID"] != null))
                                        voucher.ProviderTransactionId = o["providerTransactionID"].ToString();
                                    else
                                        voucher.ProviderTransactionId = "";
                                    voucher.ProviderId = o["providerID"].ToString();
                                    voucher.Message = o["message"].ToString();

                                }
                                catch (System.Exception)
                                {
                                    error = 4;
                                    voucher.Code = "-1";
                                    voucher.Voucher_num = "-1";
                                    voucher.Serial = "-1";
                                }
                            }
                            else
                            {
                                voucher.Code = o["code"].ToString();
                                voucher.Voucher_num = "-1";
                                voucher.Serial = "-1";
                            }
                        }
                    }
                    //var values = new NameValueCollection();
                    //var rese = client.UploadValues(action_result, values);
                    //error = 3;
                    //var responseString = System.Text.Encoding.UTF8.GetString(rese);
                    //l.ProviderResponse = "transaction_id= " + query_result + " & " + responseString;

                    //JObject o = JObject.Parse(responseString);

                    //voucher.ReponseMessage = responseString.ToString();
                    //if (o["Code"].ToString() == "200")
                    //{

                    //    voucher.Code = "200";

                    //    try
                    //    {
                    //        voucher.Voucher_num = o["pin"].ToString();
                    //        voucher.Serial = o["serial_number"].ToString();



                    //        voucher.ProviderTransactionId = o["ProviderTransactionId"].ToString();
                    //        voucher.ProviderId = o["providerId"].ToString();
                    //        voucher.Message = o["Message"].ToString();

                    //    }
                    //    catch (System.Exception)
                    //    {
                    //        error = 4;
                    //        voucher.Code = "-1";
                    //        voucher.Voucher_num = "-1";
                    //        voucher.Serial = "-1";
                    //    }
                    //}
                    //else
                    //{
                    //    voucher.Code = "-1";
                    //    voucher.Voucher_num = "-1";
                    //    voucher.Serial = "-1";
                    //}
                }
            }
            catch (Exception e)
            {

                try
                {
                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", 0,
                                                            "", PSC[0] + ":" + PSC[1] + ":" + PSC[2] + ":" + PSC[3] + ":" + service_id_beee + ":" + Amount + ":" + providerID + ":" + OperatorID + " : DenominationId : " + DenominationId, "Voucher");
                }
                catch
                { }
                voucher.Code = "-1";
                voucher.ReponseMessage = e.Message;
            }

            return voucher;
        }


        //[HttpGet]
        //[Tokenization]
        //public Evoucher EvoucherLast(/*String UserName, string Password, string CenterID, */string network_id, string Service_ID, string value, string HostTransactionId = "0", string Language = "ar")
        //{
        //    UserData LoginedUser = new Models.UserData();
        //    LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
        //    UserId = Convert.ToInt32(LoginedUser.UserId);
        //    l.LoggerFile = "taskVoucherLogger";
        //    string network_name = network_id;


        //    if (network_id == null || Service_ID == null || value == null
        //      || network_id.Length == 0 || Service_ID.Length == 0 || value.Length == 0)
        //    {
        //        throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.BadRequest));
        //    }

        //    int valid_service_masary = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_voucher_center", get_network_name(network_id, 0), 2, LoginedUser.AccountID));

        //    try
        //    {
        //        if (valid_service_masary == 1)
        //        {

        //            int service_id_beee = 0;
        //            int code_reg = 0;



        //            //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
        //            //{



        //            ServId = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetTopUpServId", "Voucher", get_network_name(network_id, 0)).ToString());
        //            D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(value), Service_ID);
        //            //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, value, Service_ID));

        //            if (D != null && D.ID != 0)
        //            {
        //                DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
        //                DPC = DB_DenominationProviderConfiguration.GetDenominationProviderConfigurationDetails(D.ID);
        //                try
        //                {

        //                    decimal Amount = 0;
        //                    decimal Amount_real = decimal.Parse(value);


        //                    Amount = decimal.Parse(value);



        //                    service_id_beee = int.Parse(Service_ID);
        //                    error = 1;
        //                    string ID_ = return_serv_id(service_id_beee.ToString(), Amount.ToString(), get_network_name(network_id, 0));
        //                    error = 2;

        //                    if (int.Parse(ID_) > 0)
        //                    {

        //                        decimal cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());

        //                        if (Amount <= 0)
        //                        {
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
        //                            echarge_log.Voucher_num = "-1";
        //                            echarge_log.Serial = "-1";
        //                            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

        //                        }
        //                        else if (DB_AccountDenominationLimit.IsLimitExceeded(int.Parse(LoginedUser.AccountID), D.ID, D.Value) == 1)
        //                        {
        //                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequiredQuantityNotAvailable, 0, Language);
        //                            echarge_log.Voucher_num = "-1";
        //                            echarge_log.Serial = "-1";
        //                            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

        //                        }
        //                        else
        //                        {
        //                            if (D.Value <= cBalance)
        //                            {
        //                                int count = 1;

        //                                //logger.Trace("=====================================================Begin Voucher===============================================================");

        //                                query_result = 1;
        //                                query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log_voucher",
        //                                                                          get_network_name(network_id, 0), "", D.Value, "From Momkn 2 :" + "value is :" + Amount.ToString(), code_reg,
        //                                                                          UserId, count).ToString());

        //                                l.Request = "transaction_id=" + query_result + " & Amount=" + Amount + " & Provider=" + get_network_name(network_id, 0) + " & Service_ID=" + Service_ID;
        //                                error = 3;

        //                                if (query_result > 0)
        //                                {

        //                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(D.Value.ToString()), "", LoginedUser.ChannelIdentifier);

        //                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)Amount_real));
        //                                    //if (network_id != "4")

        //                                    Inquiry_vouchers(query_result.ToString(), Amount.ToString(), service_id_beee.ToString(), network_id, D.ID, DS.ServiceProviderID, DPC != null ? DPC.Value : DS.ServiceProviderID.ToString());
        //                                    //else
        //                                    //    Inquiry_vouchers_we(query_result.ToString() + "v", Amount.ToString());



        //                                    response = voucher.Code + " " + voucher.Message;
        //                                    if (voucher.Code == "200" || voucher.Code == "1" || string.IsNullOrEmpty(response))
        //                                    {
        //                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
        //                                        echarge_log.Value = Amount.ToString();

        //                                        RequestStatus = 2;


        //                                        try
        //                                        {



        //                                            echarge_log.Voucher_num = voucher.Voucher_num;
        //                                            echarge_log.Serial = voucher.Serial;

        //                                            ProviderTransactionId = voucher.ProviderTransactionId;
        //                                            providerId = voucher.ProviderId;

        //                                            //To save in db
        //                                            vou_no = voucher.Voucher_num;
        //                                            serial_no = voucher.Serial;


        //                                        }
        //                                        catch (System.Exception)
        //                                        {


        //                                            RequestStatus = 4;
        //                                        }

        //                                        error = 6;

        //                                        resp = response + ": From Momkn 2 " + ": value of " + value;
        //                                        resp = resp + ":" + "Service ID:" + service_id_beee.ToString() + ":" + "With Details of :voucher:serial:providerId" + vou_no + ":" + serial_no + ":" + ProviderTransactionId + " New Service from tony";

        //                                        code_reg = 1;


        //                                        response = response + " " + "برقم  حركة " + query_result.ToString() + "برقم :" + vou_no + "[رسالة رقم 8]";
        //                                        response = response + ":" + "Service ID:" + service_id_beee.ToString() + ":" + "With Details of :voucher:serial:providerId " + vou_no + ":" + serial_no + ":" + ProviderTransactionId + " New Service from tony";

        //                                        error = 7;



        //                                        try
        //                                        {


        //                                            error = 8;
        //                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_new",
        //                                                                              get_network_name(network_id, 0), "", D.Value, response, code_reg,
        //                                                                             UserId, ProviderTransactionId, vou_no, serial_no, int.Parse(providerId), int.Parse(ID_), query_result));

        //                                            try
        //                                            {
        //                                                error = 9;

        //                                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
        //                                                                                get_network_name(network_id, 0), Amount, UserId, vou_no, int.Parse(providerId), int.Parse(ID_), DepositeId);




        //                                            }
        //                                            catch
        //                                            { }
        //                                        }
        //                                        catch (System.Exception exp)
        //                                        {



        //                                            try
        //                                            {

        //                                                error = 10;

        //                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_new_retry",
        //                                                                                   get_network_name(network_id, 0), "", D.Value, response, code_reg,
        //                                                                                  UserId, ProviderTransactionId, vou_no, serial_no, int.Parse(providerId), int.Parse(ID_), query_result));

        //                                                try
        //                                                {
        //                                                    error = 11;

        //                                                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
        //                                                                                    get_network_name(network_id, 0), Amount, UserId, vou_no, int.Parse(providerId), int.Parse(ID_), DepositeId);

        //                                                }
        //                                                catch
        //                                                { }

        //                                                error = 12;

        //                                            }
        //                                            catch (System.Exception exp1)
        //                                            {

        //                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

        //                                                echarge_log.Voucher_num = "-1";
        //                                                echarge_log.Serial = "-1";
        //                                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


        //                                                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
        //                                              , LoginedUser.AccountID, UserId, "Voucher", value, network_name + " " + "Api", response, exp1.Message.ToString() + " :2 Error : " + error, voucher.ReponseMessage));
        //                                            }

        //                                        }

        //                                        echarge_log.Invoice_num = DepositeId.ToString();
        //                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(echarge_log.Invoice_num), "", false, NewRequestId).ToString();


        //                                        echarge_log.Value = Amount.ToString();

        //                                        echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1);
        //                                        echarge_log.Mobile = GetData.ChargeMethod("Voucher", get_network_name(network_id, 0), value).Replace("voucher", echarge_log.Voucher_num).Replace("\r", "");

        //                                        echarge_log.AddedTime = DateTime.Now.ToString();
        //                                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
        //                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
        //                                        commission.Exeucte();
        //                                    }

        //                                    else
        //                                    {

        //                                        resp = response + ": From Momkn 2" + ": value of " + Amount.ToString() + "[رسالة رقم 9]";
        //                                        RequestStatus = 3;

        //                                        DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update electronic_charge_log_voucher set charge_status='" + resp + "',Provider_Response='" + voucher.ReponseMessage + "' where Id='" + query_result + "'");
        //                                        //if (network_id == "2" || network_id == "3")
        //                                        //    echarge_log.Message = voucher.Message;
        //                                        //else
        //                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(voucher.Code), DS.ServiceProviderID, Language);


        //                                        echarge_log.Voucher_num = "-1";
        //                                        echarge_log.Serial = "-1";
        //                                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
        //                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
        //                                    }
        //                                }
        //                                else
        //                                {

        //                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

        //                                    echarge_log.Voucher_num = "-1";
        //                                    echarge_log.Serial = "-1";
        //                                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

        //                                    RequestStatus = 3;
        //                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
        //                                }

        //                            }
        //                            else
        //                            {
        //                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);

        //                                echarge_log.Voucher_num = "-1";
        //                                echarge_log.Serial = "-1";

        //                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();



        //                            }

        //                        }
        //                    }
        //                    else
        //                    {

        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);
        //                        echarge_log.Voucher_num = "-1";
        //                        echarge_log.Serial = "-1";

        //                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
        //                    }
        //                }
        //                catch (SqlException sqlex)
        //                {
        //                    RequestStatus = 3;
        //                    if (sqlex.Message.Contains("Cannot insert duplicate key"))

        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
        //                    else
        //                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

        //                    echarge_log.Voucher_num = "-1";
        //                    echarge_log.Serial = "-1";


        //                }
        //            }
        //            else
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

        //                echarge_log.Voucher_num = "-1";
        //                echarge_log.Serial = "-1";
        //            }

        //            //}
        //            //else
        //            //{
        //            //    echarge_log.Message = "بياناتك غير صحيحة من فضلك جرب بياناتك بشكل صحيح";
        //            //    echarge_log.Voucher_num = "-1";
        //            //    echarge_log.Serial = "-1";
        //            //    echarge_log.Code = "-1";
        //            //    RequestStatus = 3;
        //            //}

        //        }
        //        else
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);

        //            echarge_log.Voucher_num = "-1";
        //            echarge_log.Serial = "-1";
        //            RequestStatus = 3;

        //        }


        //    }
        //    catch (System.Exception ex)
        //    {

        //        if (DtMsg.Rows[0][0].ToString() == "200")
        //        {
        //            echarge_log.Message = "  من فضلك راجع اعادة طباعة الكروت لمتابعة تنفيذ الحركة :200";
        //            if (!string.IsNullOrEmpty(vou_no))
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
        //                RequestStatus = 4;



        //            }
        //            else
        //            {
        //                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
        //                RequestStatus = 3;
        //            }
        //            echarge_log.Voucher_num = vou_no;
        //            echarge_log.Serial = serial_no;
        //            echarge_log.Invoice_num = DepositeId.ToString();
        //            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


        //            DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
        //                                , LoginedUser.AccountID, UserId, "Voucher", value, network_name + " " + "Api", response, ex.Message.ToString() + " :3 Error : " + error, query_result));


        //        }
        //        else
        //        {
        //            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
        //            echarge_log.Voucher_num = vou_no;
        //            echarge_log.Serial = serial_no;
        //            echarge_log.Invoice_num = DepositeId.ToString();
        //            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


        //            DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
        //                               , LoginedUser.AccountID, UserId, "Voucher", D.Value, network_name + " " + "Api", response, ex.Message.ToString() + " :4 Error : " + error, query_result));


        //        }

        //    }
        //    var json = new JavaScriptSerializer().Serialize(echarge_log);

        //    l.Response = "transaction_id= " + query_result + " & " + json;
        //    l.WriteLog();
        //    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
        //    echarge_log.TransactionId = TransactionId;
        //    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

        //    echarge_log.Message = DtMsg.Rows[0][1].ToString();
        //    echarge_log.Code = DtMsg.Rows[0][0].ToString();
        //    return echarge_log;

        //}
        private bool ValidateSales(int centerId)
        {
            bool Valid = true;

            int count = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "ValidateSales", centerId).ToString());

            if (count == 0)
            {
                Valid = false;
            }

            return Valid;
        }
        [HttpGet]
        [Tokenization]
        public Evoucher EvoucherLast(/*String UserName, string Password, string CenterID, */string network_id, string Service_ID, string value, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            l.LoggerFile = "taskVoucherLogger";
            string network_name = network_id;


            if (network_id == null || Service_ID == null || value == null
              || network_id.Length == 0 || Service_ID.Length == 0 || value.Length == 0)
            {
                throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.BadRequest));
            }
            if (UserId == 5762)
            {
                StringBuilder sb = new StringBuilder();
                var filePath = @"C:\DB\wakty.txt";
                sb.Append(Environment.NewLine + "HostTransactionId>>>" + HostTransactionId);

                // flush every 20 seconds as you do it
                File.AppendAllText(filePath, sb.ToString());
                sb.Clear();

            }
            int valid_service_masary = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_voucher_center", get_network_name(network_id, 0), 2, LoginedUser.AccountID));

            try
            {
                if (valid_service_masary == 1)
                {

                    int service_id_beee = 0;
                    int code_reg = 0;



                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{



                    ServId = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetTopUpServId", "Voucher", get_network_name(network_id, 0)).ToString());

                    D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(value), Service_ID);
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, value, Service_ID));

                    bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));
                    //this is to disable 9 voucher
                    if (D != null && D.ID != 0 && valid3 && D.ID != 41 && D.ID != 39)
                    {
                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                        DPC = DB_DenominationProviderConfiguration.GetDenominationProviderConfigurationDetails(D.ID);
                        try
                        {

                            Single Amount = 0;
                            decimal Amount_real = decimal.Parse(value);


                            Amount = float.Parse(value);



                            service_id_beee = int.Parse(Service_ID);
                            error = 1;
                            string ID_ = return_serv_id(service_id_beee.ToString(), Amount.ToString(), get_network_name(network_id, 0));
                            error = 2;

                            if (int.Parse(ID_) > 0)
                            {

                                decimal cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());

                                if (Amount <= 0)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                                    echarge_log.Voucher_num = "-1";
                                    echarge_log.Serial = "-1";
                                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                                }
                                else if (DB_AccountDenominationLimit.IsLimitExceeded(int.Parse(LoginedUser.AccountID), D.ID, D.Value) == 1)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequiredQuantityNotAvailable, 0, Language);
                                    echarge_log.Voucher_num = "-1";
                                    echarge_log.Serial = "-1";
                                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                                }
                                else
                                {
                                    if (D.Value <= cBalance)
                                    {
                                        int count = 1;

                                        //logger.Trace("=====================================================Begin Voucher===============================================================");

                                        query_result = 1;
                                        query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log_voucher",
                                                                                  get_network_name(network_id, 0), "", D.Value, "From Momkn 2 :" + "value is :" + Amount.ToString(), code_reg,
                                                                                  UserId, count).ToString());

                                        l.Request = "transaction_id=" + query_result + " & Amount=" + Amount + " & Provider=" + get_network_name(network_id, 0) + " & Service_ID=" + Service_ID;
                                        error = 3;

                                        if (query_result > 0)
                                        {

                                            NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(D.Value.ToString()) * count, "", LoginedUser.ChannelIdentifier);
                                            //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)Amount_real));

                                            //if (network_id != "4")

                                            Inquiry_vouchers(query_result.ToString(), Amount.ToString(), service_id_beee.ToString(), network_id, D.ID, DS.ServiceProviderID, DPC != null ? DPC.Value : DS.ServiceProviderID.ToString(), UserId, NewRequestId);
                                            //else
                                            //    Inquiry_vouchers_we(query_result.ToString() + "v", Amount.ToString());



                                            response = voucher.Code + " " + voucher.Message;
                                            if (voucher.Code == "200" || voucher.Code == "1" || string.IsNullOrEmpty(response))
                                            {
                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                                echarge_log.Value = Amount.ToString();

                                                RequestStatus = 2;


                                                try
                                                {



                                                    echarge_log.Voucher_num = voucher.Voucher_num;
                                                    echarge_log.Serial = voucher.Serial;


                                                    ProviderTransactionId = voucher.ProviderTransactionId;
                                                    providerId = voucher.ProviderId;

                                                    //To save in db
                                                    vou_no = voucher.Voucher_num;
                                                    serial_no = voucher.Serial;


                                                }
                                                catch (System.Exception)
                                                {


                                                    RequestStatus = 4;
                                                }

                                                error = 6;

                                                resp = response + ": From Momkn 2 " + ": value of " + value;
                                                resp = resp + ":" + "Service ID:" + service_id_beee.ToString() + ":" + "With Details of :voucher:serial:providerId" + vou_no + ":" + serial_no + ":" + ProviderTransactionId + " New Service from tony";

                                                code_reg = 1;


                                                response = response + " " + "برقم  حركة " + query_result.ToString() + "برقم :" + vou_no + "[رسالة رقم 8]";
                                                response = response + ":" + "Service ID:" + service_id_beee.ToString() + ":" + "With Details of :voucher:serial:providerId " + vou_no + ":" + serial_no + ":" + ProviderTransactionId + " New Service from tony";

                                                error = 7;



                                                try
                                                {


                                                    error = 8;
                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_newMagic",
                                                                                      get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                                                     UserId, ProviderTransactionId, vou_no, serial_no, int.Parse(providerId), int.Parse(ID_), query_result, voucher?.ProviderTransactionId));

                                                    try
                                                    {
                                                        error = 9;

                                                        DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                        get_network_name(network_id, 0), Amount, UserId, vou_no, int.Parse(providerId), int.Parse(ID_), DepositeId);




                                                    }
                                                    catch
                                                    { }
                                                }
                                                catch (System.Exception exp)
                                                {



                                                    try
                                                    {

                                                        error = 10;

                                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_new_retry",
                                                                                           get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                                                          UserId, ProviderTransactionId, vou_no, serial_no, int.Parse(providerId), int.Parse(ID_), query_result));

                                                        try
                                                        {
                                                            error = 11;

                                                            DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                            get_network_name(network_id, 0), Amount, UserId, vou_no, int.Parse(providerId), int.Parse(ID_), DepositeId);

                                                        }
                                                        catch
                                                        { }

                                                        error = 12;

                                                    }
                                                    catch (System.Exception exp1)
                                                    {

                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                                                        echarge_log.Voucher_num = "-1";
                                                        echarge_log.Serial = "-1";
                                                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                                                        DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                                      , LoginedUser.AccountID, UserId, "Voucher", value, network_name + " " + "Api", response, exp1.Message.ToString() + " :2 Error : " + error, voucher.ReponseMessage));
                                                    }

                                                }

                                                echarge_log.Invoice_num = DepositeId.ToString();
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(echarge_log.Invoice_num), "", false, NewRequestId).ToString();


                                                echarge_log.Value = Amount.ToString();

                                                echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1);
                                                echarge_log.Mobile = GetData.ChargeMethod("Voucher", get_network_name(network_id, 0), value).Replace("voucher", echarge_log.Voucher_num).Replace("\r", "");

                                                echarge_log.AddedTime = DateTime.Now.ToString();
                                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                                                if (network_id == "4")
                                                    echarge_log.ProviderTransactionId = query_result.ToString();

                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
                                                commission.Exeucte();
                                            }

                                            else
                                            {

                                                resp = response + ": From Momkn 2" + ": value of " + Amount.ToString() + "[رسالة رقم 9]";
                                                RequestStatus = 3;

                                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "update electronic_charge_log_voucher set charge_status='" + resp + "',Provider_Response='" + voucher.ReponseMessage + "' where Id='" + query_result + "'");
                                                //if (network_id == "2" || network_id == "3")
                                                //    echarge_log.Message = voucher.Message;
                                                //else
                                                DtMsg = DB_MessageMapping.GetMessage(int.Parse(voucher.Code), DS.ServiceProviderID, Language);


                                                echarge_log.Voucher_num = "-1";
                                                echarge_log.Serial = "-1";
                                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }
                                        }
                                        else
                                        {

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                                            echarge_log.Voucher_num = "-1";
                                            echarge_log.Serial = "-1";
                                            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

                                            RequestStatus = 3;
                                            //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                        }

                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);

                                        echarge_log.Voucher_num = "-1";
                                        echarge_log.Serial = "-1";

                                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();



                                    }

                                }
                            }
                            else
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);
                                echarge_log.Voucher_num = "-1";
                                echarge_log.Serial = "-1";

                                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                            }
                        }
                        catch (SqlException sqlex)
                        {
                            RequestStatus = 3;
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                            echarge_log.Voucher_num = "-1";
                            echarge_log.Serial = "-1";


                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                        echarge_log.Voucher_num = "-1";
                        echarge_log.Serial = "-1";
                    }

                    //}
                    //else
                    //{
                    //    echarge_log.Message = "بياناتك غير صحيحة من فضلك جرب بياناتك بشكل صحيح";
                    //    echarge_log.Voucher_num = "-1";
                    //    echarge_log.Serial = "-1";
                    //    echarge_log.Code = "-1";
                    //    RequestStatus = 3;
                    //}

                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);

                    echarge_log.Voucher_num = "-1";
                    echarge_log.Serial = "-1";
                    RequestStatus = 3;

                }


            }
            catch (System.Exception ex)
            {

                if (DtMsg.Rows[0][0].ToString() == "200")
                {
                    echarge_log.Message = "  من فضلك راجع اعادة طباعة الكروت لمتابعة تنفيذ الحركة :200";
                    if (!string.IsNullOrEmpty(vou_no))
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                        RequestStatus = 4;



                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                        RequestStatus = 3;
                    }
                    echarge_log.Voucher_num = vou_no;
                    echarge_log.Serial = serial_no;
                    echarge_log.Invoice_num = DepositeId.ToString();
                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                        , LoginedUser.AccountID, UserId, "Voucher", value, network_name + " " + "Api", response, ex.Message.ToString() + " :3 Error : " + error, query_result));


                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, Language);
                    echarge_log.Voucher_num = vou_no;
                    echarge_log.Serial = serial_no;
                    echarge_log.Invoice_num = DepositeId.ToString();
                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                       , LoginedUser.AccountID, UserId, "Voucher", D.Value, network_name + " " + "Api", response, ex.Message.ToString() + " :4 Error : " + error, query_result));


                }

            }
            var json = new JavaScriptSerializer().Serialize(echarge_log);

            l.Response = "transaction_id= " + query_result + " & " + json;
            l.WriteLog();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            echarge_log.TransactionId = TransactionId;
            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();

            echarge_log.Message = DtMsg.Rows[0][1].ToString();
            echarge_log.Code = DtMsg.Rows[0][0].ToString();
            return echarge_log;

        }



        private string get_network_name(string message, int type)
        {
            string msg = "";

            if (message == "1" && type == 0)
            {
                msg = "موبينيل";
            }
            else if (message == "1" && type == 1)
            {
                msg = "اورنج";
            }

            else if (message == "2")
            {
                msg = "فودافون";
            }

            else if (message == "3")
            {
                msg = "إتصالات";
            }


            else if (message == "4")
            {
                msg = "المصرية WE";
            }

            return msg;
        }

        private string return_serv_id(string Service_ID, string value, string network)
        {
            string serv_id = "0";

            serv_id = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "CheckVoucherValue", Service_ID, network, value).ToString();
            return serv_id;

        }


    }
}
