using System;
using System.Collections.Generic;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using MomknServices.Classes;
using System.Web.Script.Serialization;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Threading.Tasks;
using System.Text;
using System.Net;
using System.IO;
using System.Linq;

namespace MomknServices.Controllers
{
    public class EvoucherBulkController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataTable DtMsg;
        DenominationServiceProvider DS;
        int UserId = 0, error = 0, ServId;
        string response = "", ProviderTransactionId = "", providerId = "0";
        string[] PSC = new string[4];
        Log l = new Log();
        Denomination D;

        VoucherRes echarge_log = new VoucherRes();

        IAccountsApi api;
        public EvoucherBulkController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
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

        [HttpPost]
        [Tokenization]
        public VoucherRes EvoucherBulk([FromBody] Voucher model)
        {
            //voucher 10 and voucher fakka 10 from bee
            //if (model.Service_ID == "221" || model.Service_ID == "4740" || model.Service_ID == "7202")
            string[] vodafoneServiceIds = new[] { "338", "339", "340", "341", "393", "214", "342", "343", "395", "4757", "4758", "4759", "4761" };

            if (model.Service_ID == "4761" || model.Service_ID == "340" || model.Service_ID == "341" || model.Service_ID == "342")//|| model.Service_ID == "18151" || model.Service_ID == "18153" || model.Service_ID == "18154" || model.Service_ID == "412" || model.Service_ID == "411" || model.Service_ID == "18151"|| model.Service_ID == "284" || model.Service_ID == "18155" || model.Service_ID == "286" || model.Service_ID== "287"||model.Service_ID == "288"||model.Service_ID == "289"||model.Service_ID == "290")
            {
                UserData LoginedUser = new Models.UserData();
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
                UserId = Convert.ToInt32(LoginedUser.UserId);
                l.LoggerFile = "taskVoucherLogger";
                string network_name = model.network_id;
                string network_id = model.network_id;
                string Service_ID = model.Service_ID;
                string value = model.Value;
                //string CenterID = model.CenterID;
                int query_result = 0, DepositeId = 0;
                Single Amount = 0;

                int NewRequestId = 0;
                string TransactionId = "";

                int RequestStatus = 1;
                List<int?> transactionIds = new List<int?>();

                int valid_service_masary = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_voucher_center", get_network_name(network_id, 0), 2, LoginedUser.AccountID));

                try
                {
                    if (valid_service_masary == 1)
                    {

                        int service_id_beee = 0;
                        int code_reg = 0;



                        //if (Validates.Authenticate(model.UserName, model.Password, CenterID, out UserId))
                        //{


                        ServId = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetTopUpServId", "Voucher", get_network_name(network_id, 0)).ToString());
                        D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(value), Service_ID);
                        //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, value, Service_ID));
                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);

                        decimal Amount_real = (D.Value);
                        Amount = float.Parse(model.Value);
                        service_id_beee = int.Parse(model.Service_ID);
                        int isStockAvailable = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                                                "IsStockAvailable", service_id_beee, Amount, model.Count));
                        if (D.ID != 0)
                        {
                            try
                            {
                                error = 1;
                                string ID_ = return_serv_id(service_id_beee.ToString(), Amount.ToString(), get_network_name(network_id, 0));
                                error = 2;

                                if (int.Parse(ID_) > 0)
                                {

                                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());

                                    if (Amount <= 0)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                        echarge_log.BalanceNow = cBalance.ToString();
                                    }
                                    else if (model.Count > 10)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.VoucherExceededLimit, 0, model.Language);
                                        echarge_log.BalanceNow = cBalance.ToString();

                                    }
                                    else if (DB_AccountDenominationLimit.IsLimitExceeded(int.Parse(LoginedUser.AccountID), D.ID, D.Value) == 1)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequiredQuantityNotAvailable, 0, model.Language);
                                        echarge_log.BalanceNow = cBalance.ToString();

                                    }
                                    else
                                    {
                                        if (model.Count * Amount_real <= cBalance)
                                        {

                                            //logger.Trace("=====================================================Begin Voucher===============================================================");

                                            query_result = 1;
                                            query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log_voucher",
                                                                                      get_network_name(network_id, 0), "", D.Value, "From Momkn 2 :" + "value is :" + D.Value.ToString(), code_reg,
                                                                                      UserId, model.Count).ToString());

                                            l.Request = "transaction_id=" + query_result + " & Amount=" + Amount + " & Provider=" + get_network_name(network_id, 0) + " & Service_ID=" + Service_ID;
                                            error = 3;

                                            if (query_result > 0)
                                            {
                                                NewRequestId = DB_Request.AddRequest(model.HostTransactiontId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(D.Value.ToString()), "", LoginedUser.ChannelIdentifier);
                                                //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (model.Count * (double)Amount_real)));
                                                if (isStockAvailable == 1)
                                                {
                                                    List<VoucherDTO> voucherDTO = new List<VoucherDTO>();
                                                    for (int i = 0; i < model.Count; i++)
                                                    {
                                                        string databaseRes = Convert.ToString(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                            "GetVoucherFromStock", service_id_beee, Amount, UserId, NewRequestId));
                                                        voucherDTO.Add(new JavaScriptSerializer().Deserialize<BulkVoucherResponse>(databaseRes).vouchers.FirstOrDefault());
                                                    }
                                                    BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse() { vouchers = voucherDTO };
                                                    response = new JavaScriptSerializer().Serialize(bulkVoucherResponse);
                                                    if (Validates.CheckJSON(response))
                                                    {
                                                        JObject o = JObject.Parse(response);
                                                        List<VoucherData> Vouchers = new JavaScriptSerializer().Deserialize<List<VoucherData>>(o["vouchers"].ToString());
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                        echarge_log.Value = Amount.ToString();
                                                        echarge_log.totalWithAddedMoney = Amount.ToString();
                                                        RequestStatus = 2;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                        try
                                                        {
                                                            echarge_log.Vouchers = Vouchers;
                                                            //To save in db
                                                        }
                                                        catch (System.Exception)
                                                        {
                                                            error = 5;
                                                            echarge_log.Error = error.ToString();
                                                        }

                                                        error = 6;
                                                        echarge_log.Error = error.ToString();

                                                        code_reg = 1;
                                                        error = 7;
                                                        echarge_log.Error = error.ToString();

                                                        foreach (var V in Vouchers)
                                                        {
                                                            error = 8;
                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_newMagic",
                                                                                              get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                                                             UserId, ProviderTransactionId, V.pin.ToString(), V.serial.ToString(), int.Parse(providerId), int.Parse(ID_), query_result, V.providerTransactionID));
                                                            V.transactionId = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(V.transactionId), "", false, NewRequestId).ToString();
                                                            transactionIds.Add(Convert.ToInt32(TransactionId));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
                                                            commission.Exeucte();
                                                            try
                                                            {
                                                                error = 9;

                                                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                                get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(ID_), DepositeId);
                                                            }
                                                            catch
                                                            { }
                                                        }

                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, transactionIds));

                                                        string extraMobile = string.Empty;
                                                        if (Amount == 10 && network_id == "2")
                                                        {
                                                            extraMobile = "\n" + @"لشحن 450 دقيقة اطلب *858*1*كود الشحن#
                                                                        لشحن 450 فليكس اطلب *858*2*كود الشحن#
                                                                        رصيد عادي اطلب *858*1*كود الشحن#";
                                                        }

                                                        string fakka = string.Empty;
                                                        if (Amount <= 15 && network_id == "2")
                                                            fakka = " فكه ";
                                                        else if (Amount < 10 && network_id == "1")
                                                            fakka = " اكسترا ";

                                                        echarge_log.Value = Amount.ToString();

                                                        echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1) + fakka;
                                                        echarge_log.Mobile = GetData.ChargeMethod("Voucher", get_network_name(network_id, 0), value).Replace("\r", "") + extraMobile;
                                                        echarge_log.AddedTime = DateTime.Now.ToString();
                                                    }
                                                    else
                                                    {

                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(GetData.GetCode(response).ToString()), DS.ServiceProviderID, model.Language);
                                                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                        RequestStatus = 3;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    }
                                                }
                                                else
                                                {
                                                    var fromMasaryServiceIds = new Dictionary<string, string>()
                                                    {
                                                        { "340","299739" },
                                                        { "341","299740" },
                                                        { "342","299741" }
                                                    };
                                                    var generateCardResponse = new Classes.GenerateCardOutputDTO();
                                                    if (fromMasaryServiceIds.Keys.Contains(model.Service_ID))
                                                        generateCardResponse = VoucherIntegeration.Masary_Cards(NewRequestId.ToString(), Amount.ToString(), service_id_beee.ToString(), model.Count, D.ID, int.Parse(fromMasaryServiceIds[model.Service_ID]));
                                                    else
                                                        generateCardResponse = VoucherIntegeration.Bee_Cards(NewRequestId.ToString(), Amount.ToString(), service_id_beee.ToString(), model.Count, D.ID);

                                                    response = new JavaScriptSerializer().Serialize(generateCardResponse);
                                                    if (generateCardResponse.success && (generateCardResponse?.data?.status_text == "ناجح" || generateCardResponse.data?.status_text?.ToLower() == "success"))
                                                    {
                                                        //JObject o = JObject.Parse(response);

                                                        List<VoucherData> Vouchers = new List<VoucherData>();

                                                        if (generateCardResponse.data != null && generateCardResponse.data.details_list != null)
                                                        {
                                                            foreach (var item in generateCardResponse.data.details_list)
                                                            {
                                                                VoucherData voucherData = new VoucherData();
                                                                voucherData.pin = item.Find(x => x.key == "pin_code").value;
                                                                voucherData.serial = item.Find(x => x.key == "track_number").value;
                                                                voucherData.transactionId = generateCardResponse?.data?.transaction_id;
                                                                Vouchers.Add(voucherData);
                                                            }
                                                        }
                                                        //List<VoucherData> Vouchers = new JavaScriptSerializer().Deserialize<List<VoucherData>>(o["vouchers"].ToString());
                                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                        echarge_log.Value = Amount.ToString();
                                                        echarge_log.totalWithAddedMoney = Amount.ToString();
                                                        RequestStatus = 2;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                        try
                                                        {


                                                            echarge_log.Vouchers = Vouchers;



                                                            //To save in db


                                                        }
                                                        catch (System.Exception)
                                                        {
                                                            error = 5;
                                                            echarge_log.Error = error.ToString();
                                                        }

                                                        error = 6;
                                                        echarge_log.Error = error.ToString();

                                                        code_reg = 1;



                                                        error = 7;
                                                        echarge_log.Error = error.ToString();

                                                        foreach (var V in Vouchers)
                                                        {


                                                            var providerTransactionId = generateCardResponse.data?.transaction_id;
                                                            try
                                                            {


                                                                error = 8;
                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_newMagic",
                                                                                                  get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                                                                 UserId, ProviderTransactionId, V.pin.ToString(), V.serial.ToString(), int.Parse(providerId), int.Parse(ID_), query_result, providerTransactionId));
                                                                V.transactionId = DepositeId.ToString();

                                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(V.transactionId), "", false, NewRequestId).ToString();
                                                                transactionIds.Add(Convert.ToInt32(TransactionId));
                                                                Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
                                                                commission.Exeucte();
                                                                try
                                                                {
                                                                    error = 9;

                                                                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                                    get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(ID_), DepositeId);




                                                                }
                                                                catch
                                                                { }
                                                            }
                                                            catch (System.Exception exp)
                                                            {



                                                                try
                                                                {

                                                                    error = 10;
                                                                    echarge_log.Error = error.ToString();
                                                                    DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_new_retryMagic",
                                                                                                       get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                                                                      UserId, ProviderTransactionId, V.pin, V.serial, int.Parse(providerId), int.Parse(ID_), query_result, providerTransactionId));

                                                                    try
                                                                    {
                                                                        error = 11;

                                                                        DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                                        get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(ID_), DepositeId);

                                                                    }
                                                                    catch
                                                                    { }

                                                                    error = 12;

                                                                }
                                                                catch (System.Exception exp1)
                                                                {

                                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                                                                    DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                                                  , LoginedUser.AccountID, UserId, "Voucher", D.Value, network_name + " " + "Api", response, exp1.Message.ToString() + " :2 Error : " + error, response));
                                                                }

                                                            }


                                                        }

                                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, transactionIds));


                                                        string extraMobile = string.Empty;
                                                        if (Amount == 10 && network_id == "2")
                                                        {
                                                            extraMobile = "\n" + @"لشحن 450 دقيقة اطلب *858*1*كود الشحن#
                                                                        لشحن 450 فليكس اطلب *858*2*كود الشحن#
                                                                        رصيد عادي اطلب *858*1*كود الشحن#";
                                                        }

                                                        string fakka = string.Empty;
                                                        if (Amount <= 15 && network_id == "2")
                                                            fakka = " فكه ";
                                                        else if (Amount < 10 && network_id == "1")
                                                            fakka = " اكسترا ";

                                                        echarge_log.Value = Amount.ToString();

                                                        echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1) + fakka;
                                                        echarge_log.Mobile = GetData.ChargeMethod("Voucher", get_network_name(network_id, 0), value).Replace("\r", "") + extraMobile;
                                                        echarge_log.AddedTime = DateTime.Now.ToString();



                                                    }
                                                    else
                                                    {

                                                        DtMsg = DB_MessageMapping.GetMessage(int.Parse(GetData.GetCode(response).ToString()), DS.ServiceProviderID, model.Language);
                                                        echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                        RequestStatus = 3;
                                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                    }
                                                }
                                            }
                                            else
                                            {

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }

                                        }
                                        else
                                        {

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);

                                        }

                                    }
                                }
                                else
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);

                                }
                            }
                            catch (SqlException sqlex)
                            {
                                if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                            }

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                        //}
                        //else
                        //{
                        //    RequestStatus = 3;
                        //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                        //    echarge_log.Message = "بياناتك غير صحيحة من فضلك جرب بياناتك بشكل صحيح";
                        //    //echarge_log.Voucher_num = "-1";
                        //    //echarge_log.Serial = "-1";
                        //    echarge_log.Code = "-1";
                        //}

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    }
                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                    var json = new JavaScriptSerializer().Serialize(echarge_log);
                    l.Response = "transaction_id= " + query_result + " & " + json;
                    l.WriteLog();
                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
                    echarge_log.Message = DtMsg.Rows[0][1].ToString();
                    echarge_log.Code = DtMsg.Rows[0][0].ToString();

                }
                catch (System.Exception ex)
                {

                    if (DtMsg.Rows[0][0].ToString() == "200")
                    {
                        RequestStatus = 4;
                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), 0, "", false, NewRequestId).ToString();
                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                        DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                            , LoginedUser.AccountID, UserId, "Voucher", value, network_name + " " + "Api", response, ex.Message.ToString() + " :3 Error : " + error, query_result));
                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                        //+DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, D.Value);
                        commission.Exeucte();
                    }
                    else
                    {
                        RequestStatus = 3;
                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);



                        DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                           , LoginedUser.AccountID, UserId, "Voucher", D.Value, network_name + " " + "Api", response, ex.Message.ToString() + " :4 Error : " + error, query_result));

                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                    }
                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                }

                return echarge_log;
            }
            else
            {
                UserData LoginedUser = new Models.UserData();
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
                UserId = Convert.ToInt32(LoginedUser.UserId);
                l.LoggerFile = "taskVoucherLogger";
                string network_name = model.network_id;
                string network_id = model.network_id;
                string Service_ID = model.Service_ID;
                string value = model.Value;
                //string CenterID = model.CenterID;
                int query_result = 0, DepositeId = 0;
                Single Amount = 0;

                int NewRequestId = 0;
                string TransactionId = "";

                int RequestStatus = 1;
                List<int?> transactionIds = new List<int?>();

                int valid_service_masary = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_voucher_center", get_network_name(network_id, 0), 2, LoginedUser.AccountID));

                try
                {
                    if (valid_service_masary == 1)
                    {

                        int service_id_beee = 0;
                        int code_reg = 0;



                        //if (Validates.Authenticate(model.UserName, model.Password, CenterID, out UserId))
                        //{


                        ServId = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetTopUpServId", "Voucher", get_network_name(network_id, 0)).ToString());
                        D = DB_Denomination.GetDenominationsDetails(ServId, decimal.Parse(value), Service_ID);
                        //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, value, Service_ID));
                        DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);
                        bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));

                        decimal Amount_real = (D.Value);
                        Amount = float.Parse(model.Value);
                        service_id_beee = int.Parse(model.Service_ID);
                        int isStockAvailable = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                        "IsStockAvailable", service_id_beee, Amount, model.Count));
                        var isStock = isStockAvailable == 1;
                        var customValidation = true;
                        if (D.ID == 41)
                        {
                            customValidation = isStock;
                        }
                        if (D.ID != 0 && D.ID != 39)//&& customValidation
                        {
                            try
                            {




                                error = 1;
                                string ID_ = return_serv_id(service_id_beee.ToString(), Amount.ToString(), get_network_name(network_id, 0));
                                error = 2;

                                if (int.Parse(ID_) > 0)
                                {

                                    decimal cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());

                                    if (Amount <= 0)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                                        echarge_log.BalanceNow = cBalance.ToString();
                                    }
                                    else if (model.Count > 10)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.VoucherExceededLimit, 0, model.Language);
                                        echarge_log.BalanceNow = cBalance.ToString();

                                    }
                                    else if (DB_AccountDenominationLimit.IsLimitExceeded(int.Parse(LoginedUser.AccountID), D.ID, D.Value) == 1)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequiredQuantityNotAvailable, 0, model.Language);
                                        echarge_log.BalanceNow = cBalance.ToString();

                                    }
                                    else
                                    {
                                        if (model.Count * Amount_real <= cBalance)
                                        {

                                            //logger.Trace("=====================================================Begin Voucher===============================================================");

                                            query_result = 1;
                                            query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log_voucher",
                                                                                      get_network_name(network_id, 0), "", D.Value, "From Momkn 2 :" + "value is :" + D.Value.ToString(), code_reg,
                                                                                      UserId, model.Count).ToString());

                                            l.Request = "transaction_id=" + query_result + " & Amount=" + Amount + " & Provider=" + get_network_name(network_id, 0) + " & Service_ID=" + Service_ID;
                                            error = 3;

                                            if (query_result > 0)
                                            {
                                                NewRequestId = DB_Request.AddRequest(model.HostTransactiontId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(D.Value.ToString()), "", LoginedUser.ChannelIdentifier);
                                                //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (model.Count * (double)Amount_real)));
                                                if (network_id == "1")
                                                {
                                                    List<VoucherDTO> voucherDTO = new List<VoucherDTO>();
                                                    if (isStockAvailable == 1)
                                                    {
                                                        for (int i = 0; i < model.Count; i++)
                                                        {
                                                            string databaseRes = Convert.ToString(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                                "GetVoucherFromStock", service_id_beee, Amount, UserId, NewRequestId));
                                                            voucherDTO.Add(new JavaScriptSerializer().Deserialize<BulkVoucherResponse>(databaseRes).vouchers.FirstOrDefault());
                                                        }
                                                        BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse() { vouchers = voucherDTO };
                                                        response = new JavaScriptSerializer().Serialize(bulkVoucherResponse);
                                                    }
                                                    else
                                                    {
                                                        var list = GetOrangeBulk(NewRequestId.ToString(), int.Parse(network_id), service_id_beee, Amount, model.Count);
                                                        BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse();
                                                        bulkVoucherResponse.transactionId = list.FirstOrDefault().providerTransactionID;
                                                        bulkVoucherResponse.vouchers = list;
                                                        response = new JavaScriptSerializer().Serialize(bulkVoucherResponse);
                                                    }
                                                }
                                                else
                                                {
                                                    response = VoucherIntegeration.Inquiry_vouchers(network_id.ToString(), Amount.ToString(), service_id_beee.ToString(), model.Count, D.ID, UserId, NewRequestId);
                                                }
                                                if (Validates.CheckJSON(response))
                                                {
                                                    JObject o = JObject.Parse(response);

                                                    List<VoucherData> Vouchers = new JavaScriptSerializer().Deserialize<List<VoucherData>>(o["vouchers"].ToString());
                                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                                                    echarge_log.Value = Amount.ToString();
                                                    echarge_log.totalWithAddedMoney = Amount.ToString();
                                                    RequestStatus = 2;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                                    try
                                                    {
                                                        echarge_log.Vouchers = Vouchers;
                                                    }
                                                    catch (System.Exception)
                                                    {
                                                        error = 5;
                                                        echarge_log.Error = error.ToString();
                                                    }

                                                    error = 6;
                                                    echarge_log.Error = error.ToString();

                                                    code_reg = 1;
                                                    error = 7;
                                                    echarge_log.Error = error.ToString();

                                                    foreach (var V in Vouchers)
                                                    {
                                                        try
                                                        {
                                                            error = 8;
                                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_newMagic",
                                                                                              get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                                                             UserId, ProviderTransactionId, V.pin.ToString(), V.serial.ToString(), int.Parse(providerId), int.Parse(ID_), query_result, V.transactionId));
                                                            V.transactionId = DepositeId.ToString();

                                                            TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(V.transactionId), "", false, NewRequestId).ToString();
                                                            transactionIds.Add(Convert.ToInt32(TransactionId));
                                                            Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
                                                            commission.Exeucte();
                                                            try
                                                            {
                                                                error = 9;

                                                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                                get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(ID_), DepositeId);
                                                            }
                                                            catch
                                                            { }
                                                        }
                                                        catch (System.Exception exp)
                                                        {
                                                            try
                                                            {
                                                                error = 10;
                                                                echarge_log.Error = error.ToString();
                                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_new_retryMagic",
                                                                                                   get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                                                                  UserId, ProviderTransactionId, V.pin, V.serial, int.Parse(providerId), int.Parse(ID_), query_result, V.transactionId));

                                                                try
                                                                {
                                                                    error = 11;

                                                                    DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                                    get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(ID_), DepositeId);

                                                                }
                                                                catch
                                                                { }

                                                                error = 12;
                                                            }
                                                            catch (System.Exception exp1)
                                                            {
                                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                                                                DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                                              , LoginedUser.AccountID, UserId, "Voucher", D.Value, network_name + " " + "Api", response, exp1.Message.ToString() + " :2 Error : " + error, response));
                                                            }

                                                        }
                                                    }

                                                    string extraMobile = string.Empty;
                                                    if (Amount == 10 && network_id == "2")
                                                    {
                                                        extraMobile = "\n" + @"لشحن 450 دقيقة اطلب *858*1*كود الشحن#
                                                                        لشحن 450 فليكس اطلب *858*2*كود الشحن#
                                                                        رصيد عادي اطلب *858*1*كود الشحن#";
                                                    }
                                                    string fakka = string.Empty;
                                                    if (Amount <= 15 && network_id == "2")
                                                        fakka = " فكه ";
                                                    else if (Amount < 10 && network_id == "1")
                                                        fakka = " اكسترا ";

                                                    echarge_log.Value = Amount.ToString();

                                                    echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1) + fakka;
                                                    echarge_log.Mobile = GetData.ChargeMethod("Voucher", get_network_name(network_id, 0), value).Replace("\r", "") + extraMobile;
                                                    echarge_log.AddedTime = DateTime.Now.ToString();


                                                }
                                                else
                                                {

                                                    DtMsg = DB_MessageMapping.GetMessage(int.Parse(GetData.GetCode(response).ToString()), DS.ServiceProviderID, model.Language);
                                                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                                    RequestStatus = 3;
                                                    DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                    Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                                }
                                            }
                                            else
                                            {

                                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                                                RequestStatus = 3;
                                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                                            }

                                        }
                                        else
                                        {

                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, model.Language);

                                        }

                                    }
                                }
                                else
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);

                                }
                            }
                            catch (SqlException sqlex)
                            {
                                if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);

                            }

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, model.Language);
                        }
                        //}
                        //else
                        //{
                        //    RequestStatus = 3;
                        //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                        //    echarge_log.Message = "بياناتك غير صحيحة من فضلك جرب بياناتك بشكل صحيح";
                        //    //echarge_log.Voucher_num = "-1";
                        //    //echarge_log.Serial = "-1";
                        //    echarge_log.Code = "-1";
                        //}

                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                    }
                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                    var json = new JavaScriptSerializer().Serialize(echarge_log);
                    l.Response = "transaction_id= " + query_result + " & " + json;
                    l.WriteLog();
                    DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
                    echarge_log.Message = DtMsg.Rows[0][1].ToString();
                    echarge_log.Code = DtMsg.Rows[0][0].ToString();

                }
                catch (System.Exception ex)
                {

                    if (DtMsg.Rows[0][0].ToString() == "200")
                    {
                        RequestStatus = 4;
                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), 0, "", false, NewRequestId).ToString();
                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);
                        DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                            , LoginedUser.AccountID, UserId, "Voucher", value, network_name + " " + "Api", response, ex.Message.ToString() + " :3 Error : " + error, query_result));
                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                        //+DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, D.Value);
                        commission.Exeucte();
                    }
                    else
                    {
                        RequestStatus = 3;
                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, model.Language);



                        DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                           , LoginedUser.AccountID, UserId, "Voucher", D.Value, network_name + " " + "Api", response, ex.Message.ToString() + " :4 Error : " + error, query_result));

                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
                    }
                    echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                }

                return echarge_log;
            }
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


        public List<VoucherDTO> GetOrangeBulk(string requestId, int networkID, int serviceID, double value, int count)
        {
            try
            {
                List<VoucherDTO> voucherStocks = new List<VoucherDTO>();

                var BaseAddress = string.Format("http://localhost:8100/api/Momken/OrangeVoucher?serviceAmount={0}&requestId={1}&count={2}", value.ToString(), requestId, count);

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));

                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Timeout = 120000;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    response = streamReader.ReadToEnd();

                    List<MomkenOrangeVoucherResponseDTO> evoucherDetail = new JavaScriptSerializer().Deserialize<List<MomkenOrangeVoucherResponseDTO>>(response);
                    foreach (var item in evoucherDetail)
                    {
                        if (item.code != 206 && item.code != 9007)
                        {
                            voucherStocks.Add(new VoucherDTO
                            {
                                pin = item.pin,
                                serial = item.serialNumber,
                                providerTransactionID = item.providerTransactionID,
                                transactionId = item.providerTransactionID
                            });
                        }
                    }
                }
                return voucherStocks;
            }
            catch (TimeoutException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                return null;
                throw;
            }

        }
    }
}
