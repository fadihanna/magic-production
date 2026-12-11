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
using Newtonsoft.Json;
using System.Linq;
using static MomknServices.Classes.Damen.CardDTO.CardDTO;
using System.Net.Security;
using System.Security.Cryptography;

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
                    string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/MomkenVoucher?networkId={0}&serviceID={1}&serviceAmount={2}&requestId={3}", network_id, service_id_beee, Amount, NewRequestId);
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "GET";
                    httpWebRequest.Timeout = 120000;

                    HttpStatusCode statusCode;
                    string databaseRes = Convert.ToString(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                            "GetVoucherFromStock", service_id_beee, Amount, UserId, NewRequestId));

                    if (!string.IsNullOrEmpty(databaseRes) && databaseRes != "No available voucher")
                    {
                        BulkVoucherResponse bulkVoucherResponse = JsonConvert.DeserializeObject<BulkVoucherResponse>(databaseRes);

                        MomkenOrangeVoucherResponseDTO momkenOrangeVoucherResponseDTO = new MomkenOrangeVoucherResponseDTO()
                        {
                            code = 200,
                            message = "عملية ناجحة",
                            pin = bulkVoucherResponse.vouchers[0].pin,
                            providerID = 1,
                            providerTransactionID = bulkVoucherResponse.vouchers[0].transactionId,
                            expireDate = DateTime.Now.ToShortDateString(),
                            providerResponse = string.Empty,
                            serialNumber = bulkVoucherResponse.vouchers[0].serial,
                            requestID = NewRequestId.ToString()
                        };
                        response = JsonConvert.SerializeObject(momkenOrangeVoucherResponseDTO);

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
                        if (network_id == "4")
                        {
                             if (D.Partner == 4) // Khadamaty
                            {
                                voucher = Khadamaty_Voucher(NewRequestId.ToString(), Amount);
                            }
                            else if (D.Partner == 15) //Damen 
                            {
                                voucher = DamenAPI(network_id, Amount);
                            }
                            else if (D.Partner == 6)
                            {
                                voucher = FawryAPI(network_id, Amount);
                            }
                            else // Momken
                            {
                                voucher = MomkenAPI(network_id, Amount, service_id_beee);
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
                    }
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
                 
                    D = DB_Denomination.GetDenominationsDetailsPartner(ServId, decimal.Parse(value), Service_ID);
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, value, Service_ID));
                    int[] numbers = new int[] {
                                    31, 615, 43, 616, 32, 44,  617, 34, 46, 35, 38, 40,
                                    1141, 1142, 1143, 1317, 1144, 10, 5, 6, 1316, 7, 8, 33,
                                    632, 9, 3, 36, 37, 2, 39, 4, 41, /*42,45, 1369, 1318,*/ 566,
                                    567, 47
                                };
                     
                    BatchAccounts batchAccounts = new BatchAccounts();
                    string batchAccountsFilePath = ConfigurationManager.AppSettings["VersionAccounts"];
                    var resulbatchaccount = File.ReadAllText(batchAccountsFilePath);
                    batchAccounts = JsonConvert.DeserializeObject<BatchAccounts>(resulbatchaccount);
                    bool valid4 = batchAccounts.Accounts.Contains(int.Parse(LoginedUser.AccountID));
                    bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));
                   
 
                    //this is to disable 9 voucher
                    if (D != null && D.ID != 0 && valid3 && !valid4   && D.ID != 615 && D.ID != 616 &&  D.ID != 39
                        && D.ID != 1003 && D.ID != 1011 && D.ID != 2 && D.ID != 3 && D.ID != 5 && D.ID != 6 && D.ID != 7
                        && D.ID != 8 && D.ID != 9 && D.ID != 1142 && D.ID != 1316 && D.ID != 1001 && D.ID != 1002 && D.ID != 1004
                        && D.ID != 1005 && D.ID != 1006 && D.ID != 1007 && D.ID != 1008 && D.ID != 1009 && D.ID != 1010
                        && D.ID != 1012 && D.ID != 1013 && D.ID != 1014 && D.ID != 1015 && D.ID != 1016 && D.ID != 1145
                        && D.ID != 1319 && D.ID != 1322 && !numbers.Contains(D.ID))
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


                                                    // ProviderTransactionId = voucher.ProviderTransactionId;
                                                    providerId = voucher.ProviderId;
                                                    //To save in db
                                                    vou_no = voucher.Voucher_num;
                                                    serial_no = voucher.Serial;
                                                    echarge_log.ProviderTransactionId = voucher.ProviderTransactionId;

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
                                                    catch(System.Exception exp)
                                                    {
                                                        StringBuilder sb = new StringBuilder();
                                                        var filePath = @"C:\DB\btech.txt";
                                                        sb.Append(Environment.NewLine + " error 1>>> " + exp.Message.ToString() + exp.InnerException.ToString());
                                                        File.AppendAllText(filePath, sb.ToString());
                                                        sb.Clear();
                                                     }
                                                }
                                                catch (System.Exception exp)
                                                {

                                                    StringBuilder sb = new StringBuilder();
                                                    var filePath = @"C:\DB\btech.txt";
                                                    sb.Append(Environment.NewLine + " error 2>>> " + exp.Message.ToString () + exp.InnerException.ToString());
                                                     File.AppendAllText(filePath, sb.ToString());
                                                    sb.Clear();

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

                                                //if (network_id == "4")
                                                //    echarge_log.ProviderTransactionId = query_result.ToString();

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
            if (echarge_log.Service_name == "كارت المصرية WE")
            {
                echarge_log.Service_name = "كارت   WE";
                echarge_log.serv_name = "كارت   WE";

            }

            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            switch (D.Partner)
            {
                case 4:
                    echarge_log.providerFooter = "powered by Khadamaty";

                    break;
                case 15:
                    echarge_log.providerFooter = "powered by Damen";
                    break;
                case 6:
                    echarge_log.providerFooter = "powered by Fawry"; break;
                default:
                    echarge_log.providerFooter = "powered by Momken"; break;
            }
            echarge_log.Message = DtMsg.Rows[0][1].ToString();
            string result = echarge_log.Serial
    + Environment.NewLine
    + "=================="
    + Environment.NewLine
    + "رقم مرجعي :"
    + Environment.NewLine
    + echarge_log.ProviderTransactionId;

            echarge_log.Serial = result;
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
        private EvoucherDetail Khadamaty_Voucher(string RequestID, string TotalAmount)
        {
            EvoucherDetail evoucherDetail = new EvoucherDetail();
            //NewRequestId.ToString()
            string responseString = "";
            KhadamatyPaymentRequest _PaymentRequest = new KhadamatyPaymentRequest();
            _PaymentRequest.ServiceId = 356;
            List<Fields> inqFields = new List<Fields>();
            Fields Code = new Fields();
            Code.SFId = 1735;
            Code.Value = TotalAmount;
            inqFields.Add(Code);
            _PaymentRequest.Fields = inqFields;
            _PaymentRequest.Amount = decimal.Parse(TotalAmount);
            _PaymentRequest.Fees = "0";
            _PaymentRequest.SenderTrans = RequestID;
            string baseAddress = @"http://45.240.88.121:8900/api/Khadamaty/Payment";// PSC[0];
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

            http.ContentType = "application/json";
            http.Method = "POST";
            http.Timeout = 180000;
            try
            {
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(_PaymentRequest).ToString();

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var res = streamReader.ReadToEnd(); //"{\"ServiceId\":356,\"KHDTransId\":85488429,\"SenderTransId\":\"147742935\",\"PaymentStatus\":\"Success\",\"Amount\":26.00,\"Fees\":0.00,\"NetAmount\":25.77,\"ServiceCount\":0,\"StatusCode\":1,\"Consumer\":null,\"Balance\":0.0,\"StatusDescription\":\"Success\",\"Fields\":[],\"Reciept\":{\"InvoiceId\":85488429,\"ServiceId\":356,\"PmtType\":\"VOCH\",\"ServiceName\":\"كوبون المصرية للاتصالات\",\"ProviderId\":1,\"ProviderName\":\"المصرية للإتصالات\",\"Categoryid\":0,\"AgentCode\":39872,\"AgentName\":\"ماجيك باي \",\"Totalprice\":26.0,\"Fees\":0.00,\"TotalAmount\":26.00,\"AddedTime\":\"2025-12-30T01:52:55.64\",\"ServiceCount\":1,\"Status\":1,\"Header\":null,\"InvoiceDescription\":\"للشحن اطلب # كود الشحن *555* لشحن أجدع شحنة أطلب *566*كود الشحن #\",\"Footer\":\"احجز تذكرة السكة الحديد من خدماتي\",\"Date\":\"2025/12/30\",\"Time\":\"1:52\",\"Fields\":[{\"SFId\":1723,\"FieldName\":\"سريال الكارت\",\"Value\":\"25122409010400\",\"FieldType\":1,\"Rank\":0},{\"SFId\":1724,\"FieldName\":\"كود الشحن\",\"Value\":\"0848588965093811\",\"FieldType\":18,\"Rank\":0},{\"SFId\":1725,\"FieldName\":\"تاريخ الصلاحية\",\"Value\":\"12/30/2027\",\"FieldType\":1,\"Rank\":0}]}}";//streamReader.ReadToEnd();

                responseString = new JavaScriptSerializer().Serialize(res).ToString();
                PaymentResponseMessage dataModel = JsonConvert.DeserializeObject<PaymentResponseMessage>(res);
                evoucherDetail.Code = (dataModel.StatusCode == 1) ? "200" : "-1";
                evoucherDetail.ProviderTransactionId = (!string.IsNullOrEmpty(dataModel.KHDTransId.ToString())) ? dataModel.KHDTransId.ToString() : "";
                evoucherDetail.Message = (!string.IsNullOrEmpty(dataModel.StatusDescription)) ? dataModel.StatusDescription : "";
                evoucherDetail.ReponseMessage = evoucherDetail.Code + " " + evoucherDetail.Message;
                evoucherDetail.Serial = dataModel.Reciept.Fields.Find(r => r.SFId == 1723).Value;
                evoucherDetail.Voucher_num = dataModel.Reciept.Fields.Find(r => r.SFId == 1724).Value;
                evoucherDetail.ProviderId = "0";
                }
                //var res = "{\r\n  \"ServiceId\": 356,\r\n  \"KHDTransId\": 69641728,\r\n  \"SenderTransId\": \"20231116128\",\r\n  \"PaymentStatus\": \"Success\",\r\n  \"Amount\": 5,\r\n  \"Fees\": 0,\r\n  \"NetAmount\": 4.91,\r\n  \"ServiceCount\": 0,\r\n  \"StatusCode\": 1,\r\n  \"Consumer\": null,\r\n  \"Balance\": 0,\r\n  \"StatusDescription\": \"Success\",\r\n  \"Fields\": [],\r\n  \"Reciept\": {\r\n    \"InvoiceId\": 69641728,\r\n    \"ServiceId\": 356,\r\n    \"PmtType\": \"VOCH\",\r\n    \"ServiceName\": \"\u0643\u0648\u0628\u0648\u0646 \u0627\u0644\u0645\u0635\u0631\u064A\u0629 \u0644\u0644\u0627\u062A\u0635\u0627\u0644\u0627\u062A\",\r\n    \"ProviderId\": 1,\r\n    \"ProviderName\": \"\u0627\u0644\u0645\u0635\u0631\u064A\u0629 \u0644\u0644\u0625\u062A\u0635\u0627\u0644\u0627\u062A\",\r\n    \"Categoryid\": 0,\r\n    \"AgentCode\": 39872,\r\n    \"AgentName\": \"\u0645\u0627\u062C\u064A\u0643 \u0628\u0627\u064A \",\r\n    \"Totalprice\": 5,\r\n    \"Fees\": 0,\r\n    \"TotalAmount\": 5,\r\n    \"AddedTime\": \"2023-11-16T17:51:23.27\",\r\n    \"ServiceCount\": 1,\r\n    \"Status\": 3,\r\n    \"Header\": null,\r\n    \"InvoiceDescription\": \"\u0644\u0644\u0634\u062D\u0646 \u0627\u0637\u0644\u0628 # \u0643\u0648\u062F \u0627\u0644\u0634\u062D\u0646 555 \",\r\n    \"Footer\": \"\u0627\u062D\u062C\u0632 \u062A\u0630\u0643\u0631\u0629 \u0627\u0644\u0633\u0643\u0629 \u0627\u0644\u062D\u062F\u064A\u062F \u0645\u0646 \u062E\u062F\u0645\u0627\u062A\u064A\",\r\n    \"Date\": \"2023\",\r\n    \"Time\": \"17:51\",\r\n    \"Fields\": [\r\n      {\r\n        \"SFId\": 1723,\r\n        \"FieldName\": \"\u0633\u0631\u064A\u0627\u0644 \u0627\u0644\u0643\u0627\u0631\u062A\",\r\n        \"Value\": \"23110817033232\",\r\n        \"FieldType\": 1,\r\n        \"Rank\": 0\r\n      },\r\n      {\r\n        \"SFId\": 1724,\r\n        \"FieldName\": \"\u0643\u0648\u062F \u0627\u0644\u0634\u062D\u0646\",\r\n        \"Value\": \"0141347564975700\",\r\n        \"FieldType\": 18,\r\n        \"Rank\": 0\r\n      },\r\n      {\r\n        \"SFId\": 1725,\r\n        \"FieldName\": \"\u062A\u0627\u0631\u064A\u062E \u0627\u0644\u0635\u0644\u0627\u062D\u064A\u0629\",\r\n        \"Value\": \"2025\",\r\n        \"FieldType\": 1,\r\n        \"Rank\": 0\r\n      }\r\n    ]\r\n  }\r\n}";
                //responseString = new JavaScriptSerializer().Serialize(res).ToString();
                //PaymentResponseMessage dataModel = JsonConvert.DeserializeObject<PaymentResponseMessage>(res);
                //evoucherDetail.Code = (dataModel.StatusCode == 1) ? "200" : "-1";
                //evoucherDetail.ProviderTransactionId = (!string.IsNullOrEmpty(dataModel.KHDTransId.ToString())) ? dataModel.KHDTransId.ToString() : "";
                //evoucherDetail.Message = (!string.IsNullOrEmpty(dataModel.StatusDescription)) ? dataModel.StatusDescription : "";
                //evoucherDetail.ReponseMessage = evoucherDetail.Code + " " + evoucherDetail.Message;
                //evoucherDetail.Serial = dataModel.Reciept.Fields.Find(r => r.SFId == 1723).Value;
                //evoucherDetail.Voucher_num = dataModel.Reciept.Fields.Find(r => r.SFId == 1724).Value;
            }
            catch (Exception ex)
            {
                evoucherDetail.ReponseMessage = ex.Message;
                evoucherDetail.Code = "-1";
            }
            return evoucherDetail;
        }
        private string return_serv_id(string Service_ID, string value, string network)
        {
            string serv_id = "0";

            serv_id = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "CheckVoucherValue", Service_ID, network, value).ToString();
            return serv_id;

        }
        private EvoucherDetail MomkenAPI(string network_id, string Amount, string service_id_beee)
        {
            string BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/MomkenVoucher?networkId={0}&serviceID={1}&serviceAmount={2}&requestId={3}", network_id, service_id_beee, Amount, NewRequestId);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "GET";
            httpWebRequest.Timeout = 120000;
            HttpStatusCode statusCode;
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
            return voucher;
        }

        private EvoucherDetail DamenAPI(string network_id, string Amount)
        {
            string servID = string.Empty;
            string requestName = string.Empty;


            switch (network_id)
            {
                case "3":
                    servID = "1815";
                    requestName = "etisalat_pay";
                    break;
                case "4":
                    servID = "2218";
                    requestName = "voucher_pay";
                    break;
                default:
                    throw new Exception("Invalid networkId");
            }

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var requestBody = new Classes.Damen.CardDTO.CardDTO.DamenCardRequestRoot
            {
                ser_id = servID,
                request_type = "P",
                request_name = requestName,
                entity_transaction_id = NewRequestId.ToString(), // Ensure unique transaction IDs for each request
                serviceDataFileds = new ServiceDataFileds
                {
                    quantity = 1,
                    amount = decimal.Parse(Amount),
                    service_charge = 0
                }
            };
            var jsonRequest = new JavaScriptSerializer().Serialize(requestBody);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create("http://45.240.88.121:8900/api/Damen/GenerateCard");
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.Timeout = 120000;

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(jsonRequest);
                streamWriter.Flush();
            }

            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                response = streamReader.ReadToEnd();
                var log_in = new JavaScriptSerializer().Deserialize<DamenCardResponseRoot>(response);
                try
                {
                    if (log_in?.result?.userServiceDataFileds != null)
                    {

                        voucher.ReponseMessage = response;
                        voucher.Voucher_num = log_in.result.userServiceDataFileds.pin_code;
                        voucher.Serial = log_in.result.userServiceDataFileds.serial_number;
                        voucher.ProviderId = "0";
                        voucher.ProviderTransactionId = log_in.result.formatedReferance_id;
                        voucher.Message = log_in.status.msg.UserMessageAr;
                        voucher.Code = log_in.status?.level == "0" ? "200" : log_in.status?.code;


                    }

                }
                catch (System.Exception)
                {

                    error = 4;
                    voucher.Code = "-1";
                    voucher.Voucher_num = "-1";
                    voucher.Serial = "-1";
                }
            }
            return voucher;

        }
        public static string DecryptVoucher(string base64Key, string encryptedValue)
        {
            const string algorithm = "TripleDES";

            byte[] key = Convert.FromBase64String(base64Key);
            byte[] cipherBytes = Convert.FromBase64String(encryptedValue);

            using (var tdes = TripleDES.Create())
            {
                tdes.Key = key;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var decryptor = tdes.CreateDecryptor())
                {
                    byte[] decodedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(decodedBytes);
                }
            }
        }
        private EvoucherDetail FawryAPI(string network_id, string Amount)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });

                string paymentId = NewRequestId.ToString() + GetData.GenerateRandomNumeric(6) + "-" + DateTime.Now.ToString("MMddyyyy");
                var pmtid = DateTime.Now.ToString("yyyyMMddhhmmss");
                Guid newGuid = Guid.NewGuid();
                string requestId = newGuid.ToString();

                var PaymentURLAddress = string.Format("http://45.240.88.121:8900/api/Fawry/FawryCSPPaymentVoucher");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 180000;

                var fawryPaymentInputDTO = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.FawryCSPPaymentReqDTO.CSPPaymentInputDTO()
                {
                    requestId = requestId,
                    billTypeCode = "106", // يمكنك استخدام billTypCode مباشرة
                    asyncRequestId = requestId,
                    amount = Amount,
                    billingAcct = "",
                    paymentId = paymentId
                };

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(fawryPaymentInputDTO);
                    streamWriter.Write(json);
                }

                using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        string response = streamReader.ReadToEnd();  //"{\"Response\":{\"SignonRs\":{\"ServerDt\":\"2025-12-30T15:41:34.164\",\"Language\":\"ar-eg\",\"SignonProfile\":{\"Sender\":\"MAGICPAY\",\"Receiver\":\"MAGICPAY_INT\",\"MsgCode\":\"PmtAddRs\",\"Version\":\"V1.0\"}},\"PaySvcRs\":{\"RqUID\":\"7364156b-0f38-4b9e-bb87-c0b4e1fa1e68\",\"AsyncRqUID\":\"904d6e1d-737f-48a9-8263-016c58371de8\",\"MsgRqHdr\":{\"NetworkTrnInfo\":{\"OriginatorCode\":\"MAGICPAY\",\"TerminalId\":\"14055434\"},\"ClientTerminalSeqId\":\"147827585630712-12302025\",\"CustomProperties\":{\"CustomProperty\":[{\"Key\":\"Func_Id\",\"Value\":\"10100001\"},{\"Key\":\"CustRefNum\",\"Value\":\"100223986341\"},{\"Key\":\"Trxn_Id\",\"Value\":\"6c891c17-bbe8-4bd1-8\"},{\"Key\":\"TrxDate\",\"Value\":\"Tue Dec 30 15:41:33.613 EET 2025\"},{\"Key\":\"Resp_Desc\",\"Value\":\"Success\"},{\"Key\":\"Req_Id\",\"Value\":\"2db62283-5cb4-4b08-a\"},{\"Key\":\"Original_Amount\",\"Value\":\"13.0\"}]}},\"Status\":{\"StatusCode\":200,\"Severity\":\"Info\",\"StatusDesc\":\"Success.\"},\"PmtAddRs\":{\"PmtInfoVal\":[{\"status\":{\"StatusCode\":200,\"Severity\":\"Info\",\"StatusDesc\":\"Success.\"},\"PmtTransId\":[{\"PmtId\":\"2db62283-5cb4-4b08-ade2-1481b9062f12\",\"PmtIdType\":\"FPTN\",\"CreatedDt\":\"2025-12-30T15:41:34.024\"},{\"PmtId\":\"6c891c17-bbe8-4bd1-8c5d-d32528dd1282\",\"PmtIdType\":\"BNKPTN\",\"CreatedDt\":\"2025-12-30T15:41:33.613\"},{\"PmtId\":\"6000747729291\",\"PmtIdType\":\"BNKDTN\",\"CreatedDt\":\"2025-12-30T15:41:33.739\"},{\"PmtId\":\"100223986341\",\"PmtIdType\":\"FCRN\",\"CreatedDt\":\"2025-12-30T15:41:33.613\"}],\"PmtInfo\":{\"CorrelationUID\":\"6c891c17-bbe8-4bd1-8c5d-d32528dd1282\",\"BillingAcct\":\"25092517041043\",\"BillTypeCode\":106,\"BankId\":\"MAGICPAY\",\"PmtType\":\"VOCH\",\"DeliveryMethod\":\"INT\",\"CurAmt\":{\"Amt\":13.00,\"CurCode\":\"EGP\"},\"FeesAmt\":{\"Amt\":0.00,\"CurCode\":\"EGP\"},\"DepAccIdFrom\":{\"AcctId\":\"14055434\",\"AcctType\":\"Default\",\"AcctCur\":\"EGP\",\"Balance\":{\"balance\":5096745.03,\"CurCode\":\"EGP\"}},\"PmtMethod\":\"Cash\",\"PrcDt\":\"2016-07-24\"},\"VouchInfo\":{\"VouchSN\":\"25092517041043\",\"VouchPIN\":\"GNXNfGda5wfOTtwyht/BfPeRhqmVZPKg\",\"VouchExpDt\":\"2027-12-30\",\"VouchDesc\":null}}]}}}}";

                var fawryPaymentres = new MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.CSPPaymentResVoucherDTO.CSPPaymentResRoot();
                fawryPaymentres = new JavaScriptSerializer().Deserialize<MomknServices.Models.FawryDTO.FawryPaymentDTO.FawryAPI.CSPPaymentResVoucherDTO.CSPPaymentResRoot>(response);

                if (fawryPaymentres != null && fawryPaymentres.Response.PaySvcRs.Status.StatusCode == 200)
                {
                    var paymentInfo = fawryPaymentres.Response.PaySvcRs.PmtAddRs.PmtInfoVal.FirstOrDefault();

                    if (paymentInfo != null)
                    {
                        voucher = new EvoucherDetail
                        {
                            Voucher_num = paymentInfo.VouchInfo.VouchPIN,
                            Serial = paymentInfo.VouchInfo.VouchSN,
                            // استخدام PmtIdType FCRN للحصول على ProviderTransactionId
                            ProviderTransactionId = paymentInfo.PmtTransId
                                ?.Where(x => x.PmtIdType == "FCRN")
                                ?.FirstOrDefault()
                                ?.PmtId,
                            // في حالة عدم وجود log_in في هذا السياق، يمكنك استخدام رسالة من الرد
                            Message = "Success", // يمكن تغييرها حسب الحاجة
                            Code = "200",
                            ProviderId = "0"
                        };

                        // فك تشفير رقم الفاتورة إذا لزم الأمر
                        try
                        {
                            voucher.Voucher_num = DecryptVoucher("v5gqV0WobnCniZ3EMQSGUVgmJSOzrv28", paymentInfo.VouchInfo.VouchPIN);
                        }
                        catch (Exception ex)
                        {
                            // يمكنك تسجيل الخطأ هنا
                            Console.WriteLine($"Error decrypting voucher: {ex.Message}");
                        }

                        // معلومات إضافية يمكنك استخدامها إذا لزم الأمر
                        var correlationUID = paymentInfo.PmtInfo.CorrelationUID;
                        var amount = paymentInfo.PmtInfo.CurAmt.Amt;
                        var currency = paymentInfo.PmtInfo.CurAmt.CurCode;
                    }
                }
                else
                {
                    // التعامل مع حالة الخطأ
                    voucher = new EvoucherDetail
                    {
                        Message = fawryPaymentres?.Response?.PaySvcRs?.Status?.StatusDesc ?? "Unknown error",
                        Code = fawryPaymentres?.Response?.PaySvcRs?.Status?.StatusCode.ToString() ?? "500"
                    };
                }

                return voucher;
            }
                }
            }
            catch (WebException ex)
            {
                // التعامل مع استثناءات الشبكة
                return new EvoucherDetail
                {
                    Message = $"Network error: {ex.Message}",
                    Code = "500"
                };
            }
            catch (Exception ex)
            {
                // التعامل مع الاستثناءات العامة
                return new EvoucherDetail
                {
                    Message = $"Error: {ex.Message}",
                    Code = "500"
                };
            }
        }
    }
}

