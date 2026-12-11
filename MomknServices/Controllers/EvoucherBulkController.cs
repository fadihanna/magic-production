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
using System.Security.Cryptography;
using System.Reflection;
using System.Web.Util;
using System.Collections;
using System.Web.Http.Results;
using System.Threading;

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

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            l.LoggerFile = "taskVoucherLogger";
            string network_name = model.network_id;
            string network_id = model.network_id;
            string Service_ID = model.Service_ID;
            string value = model.Value;
            int query_result = 0, DepositeId = 0;
            Single Amount = 0;
            int NewRequestId = 0;
            string TransactionId = "";
            int RequestStatus = 1;
            List<int?> transactionIds = new List<int?>();
            int valid_service_masary = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "valid_Service_voucher_center", get_network_name(network_id, 0), 2, LoginedUser.AccountID));
            bool valid3 = ValidateSales(int.Parse(LoginedUser.AccountID));

            try
            {
                if (valid_service_masary == 1 && valid3)
                {
                    int serviceId = 0;
                    int code_reg = 0;

                    ServId = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetTopUpServId", "Voucher", get_network_name(network_id, 0)).ToString());
                    D = DB_Denomination.GetDenominationsDetailsPartner(ServId, decimal.Parse(value), Service_ID);
                    DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(D.ID);

                    decimal Amount_real = (D.Value);
                    Amount = float.Parse(model.Value);
                    serviceId = int.Parse(model.Service_ID);
                    int isStockAvailable = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                                    "IsStockAvailable", serviceId, Amount, model.Count));
                    var isStock = isStockAvailable == 1;

                    if (D.ID != 0 && D.ID != 39)
                    {
                        try
                        {
                            error = 1;
                            string BeeSevId = return_serv_id(serviceId.ToString(), Amount.ToString(), get_network_name(network_id, 0));
                            error = 2;

                            if (int.Parse(BeeSevId) > 0)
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
                                        query_result = 1;
                                        query_result = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_log_voucher",
                                                                                  get_network_name(network_id, 0), "", D.Value, "From Momkn 2 :" + "value is :" + D.Value.ToString(), code_reg,
                                                                                  UserId, model.Count).ToString());

                                        l.Request = "transaction_id=" + query_result + " & Amount=" + Amount + " & Provider=" + get_network_name(network_id, 0) + " & Service_ID=" + Service_ID;
                                        error = 3;

                                        if (query_result > 0)
                                        {
                                            NewRequestId = DB_Request.AddRequest(model.HostTransactiontId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(D.Value.ToString()), "", LoginedUser.ChannelIdentifier);

                                            if (isStockAvailable == 1)
                                            {
                                                response = GetVoucherFromStock(model.Count, serviceId, Amount, NewRequestId);
                                            }
                                            else
                                            {
                                                if (network_id == "1")
                                                {
                                                    List<VoucherDTO> voucherDTO = new List<VoucherDTO>();
                                                    var list = GetOrangeBulk(NewRequestId.ToString(), Amount, model.Count);
                                                    BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse();
                                                    bulkVoucherResponse.transactionId = list.FirstOrDefault().providerTransactionID;
                                                    bulkVoucherResponse.vouchers = list;
                                                    response = new JavaScriptSerializer().Serialize(bulkVoucherResponse);
                                                }
                                                else
                                                {
                                                    if (D.Partner == 7)//Masary
                                                    {
                                                        echarge_log = MasaryVoucherAPI(query_result, network_name, network_id, BeeSevId, NewRequestId, Amount, Amount_real, value, serviceId, model, D, RequestStatus, LoginedUser);
                                                        return echarge_log;
                                                    }
                                                    else if (D.Partner == 3) //bee
                                                    {
                                                        echarge_log = BeeVoucherAPI(query_result, network_name, network_id, BeeSevId, NewRequestId, Amount, Amount_real, value, serviceId, model, D, RequestStatus, LoginedUser);
                                                        return echarge_log;
                                                    }
                                                    else if (D.Partner == 15) //Damen
                                                    {
                                                        response = VoucherIntegeration.Damen_vouchers(network_id.ToString(), Amount.ToString(), model.Count, model.HostTransactiontId, Convert.ToInt32(LoginedUser.AccountID), LoginedUser.ChannelIdentifier, D.ID, float.Parse(D.Value.ToString()), NewRequestId);
                                                    }
                                                    else if (D.Partner == 6) // Fawry
                                                    {
                                                        response = VoucherIntegeration.FawryCommonPayment_API(network_id.ToString(), Amount.ToString(), model.Count, model.HostTransactiontId, Convert.ToInt32(LoginedUser.AccountID), LoginedUser.ChannelIdentifier, D, float.Parse(D.Value.ToString()), NewRequestId);
                                                    }
                                                    else // Momken 
                                                    {
                                                        response = VoucherIntegeration.Inquiry_vouchers(network_id.ToString(), Amount.ToString(), serviceId.ToString(), model.Count, D.ID, UserId, NewRequestId);
                                                    }
                                                    //if (D.Partner == 2)
                                                    //{
                                                    //    response = VoucherIntegeration.Inquiry_vouchers(network_id.ToString(), Amount.ToString(), serviceId.ToString(), model.Count, D.ID, UserId, NewRequestId);
                                                    //}
                                                    //else if (D.Partner == 3)
                                                    //{
                                                    //    echarge_log = BeeVoucherAPI(query_result, network_name, network_id, BeeSevId, NewRequestId, Amount, Amount_real, value, serviceId, model, D, RequestStatus, LoginedUser);
                                                    //    return echarge_log;
                                                    //}

                                                }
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
                                                                                         UserId, ProviderTransactionId, V.pin.ToString(), V.serial.ToString(), int.Parse(providerId), int.Parse(BeeSevId), query_result, V.transactionId));
                                                        V.transactionId = DepositeId.ToString();

                                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(V.transactionId), "", false, NewRequestId).ToString();
                                                        transactionIds.Add(Convert.ToInt32(TransactionId));
                                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
                                                        commission.Exeucte();
                                                        try
                                                        {
                                                            error = 9;
                                                            DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                            get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(BeeSevId), DepositeId);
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
                                                                                              UserId, ProviderTransactionId, V.pin, V.serial, int.Parse(providerId), int.Parse(BeeSevId), query_result, V.transactionId));
                                                            try
                                                            {
                                                                error = 11;

                                                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                                                get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(BeeSevId), DepositeId);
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
                                                string type = MapVoucherType(Amount, network_id);

                                                echarge_log.Value = Amount.ToString();
                                                echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1) + type;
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

        private string MapVoucherType(float Amount, string network_id)
        {
            string type = string.Empty;
            if (Amount <= 15 && network_id == "2")
                type = " فكه ";
            else if (Amount < 10 && network_id == "1")
                type = " اكسترا ";
            return type;
        }
        private VoucherRes BeeVoucherAPI(int query_result, string network_name, string network_id, string BeeSevId, int NewRequestId, Single Amount, decimal Amount_real, string value, int serviceId, Voucher model, Denomination D, int RequestStatus, UserData LoginedUser)
        {
            string TransactionId = string.Empty;
            var generateCardResponse = VoucherIntegeration.Bee_Cards(NewRequestId.ToString(), Amount.ToString(), serviceId.ToString(), model.Count, D.ID);
            List<int?> transactionIds = new List<int?>();
            response = new JavaScriptSerializer().Serialize(generateCardResponse);
            if (generateCardResponse.success && (generateCardResponse?.data?.status_text == "ناجح" || generateCardResponse.data?.status_text?.ToLower() == "success"))
            {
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
                int code_reg = 1;
                error = 7;
                echarge_log.Error = error.ToString();

                foreach (var V in Vouchers)
                {
                    var providerTransactionId = generateCardResponse.data?.transaction_id;
                    try
                    {
                        error = 8;
                        int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_newMagic",
                                                           get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                          UserId, ProviderTransactionId, V.pin.ToString(), V.serial.ToString(), int.Parse(providerId), int.Parse(BeeSevId), query_result, providerTransactionId));
                        V.transactionId = DepositeId.ToString();
                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(V.transactionId), "", false, NewRequestId).ToString();
                        transactionIds.Add(Convert.ToInt32(TransactionId));
                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
                        commission.Exeucte();
                        try
                        {
                            error = 9;
                            DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                            get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(BeeSevId), DepositeId);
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
                            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_new_retryMagic",
                                                               get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                               UserId, ProviderTransactionId, V.pin, V.serial, int.Parse(providerId), int.Parse(BeeSevId), query_result, providerTransactionId));
                            try
                            {
                                error = 11;
                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(BeeSevId), DepositeId);
                            }
                            catch
                            { }
                            error = 12;
                        }
                        catch (System.Exception exp1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            int DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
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
                string type = MapVoucherType(Amount, network_id);

                echarge_log.Value = Amount.ToString();
                echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1) + type;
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


            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            var json = new JavaScriptSerializer().Serialize(echarge_log);
            l.Response = "transaction_id= " + query_result + " & " + json;
            l.WriteLog();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            echarge_log.Message = DtMsg.Rows[0][1].ToString();
            echarge_log.Code = DtMsg.Rows[0][0].ToString();
            return echarge_log;
        }
        private VoucherRes MasaryVoucherAPI(int query_result, string network_name, string network_id, string BeeSevId, int NewRequestId, Single Amount, decimal Amount_real, string value, int serviceId, Voucher model, Denomination D, int RequestStatus, UserData LoginedUser)
        {
            string TransactionId = string.Empty;
            var fromMasaryServiceIds = new Dictionary<string, string>()
                                                    {
                                                        { "340","299739" },
                                                        { "341","299740" },
                                                        { "342","299741" },
                                                        {"287","299723" },
                                                        {"414","304343"},
                                                        {"464" ,"304943"},
                                                        {"465" ,"304944"},
                                                        {"466" ,"304937"},
                                                        {"463" ,"304942"},
                                                        {"510","305176" },
                                                        {"511","305177" },
                                                          { "603","305944" },
    { "604","305945" },
    { "605","305946" },
    { "606","305947" },
    { "607","305948" },
    { "598","305959" },
    { "599","305960" },
    { "600","305961" },
    { "601","305962" },
    { "602","305963" },
                                                        { "4757","245121"},//vodafone crad25
                                                        { "4758","245127"},//vodafone crad50
                                                        { "4759","245128"},//vodafone crad100
                                                        { "4761","302566"},//vodafone crad200
                                                        {"426","304357"},
                                                        {"343","299742"}, // vodafone fakka 17.5
                                                        {"289","299725"}, // etisalat 17.5
                                                        {"286","299722" },
                                                        {"411","301330" },
                                                        {"18151","541" },
                                                        {"288","299724" },
                                                        {"412","301331" },
                                                        {"290","299726" },
                                                        {"338","299737" },
                                                        {"339","299738" },
                                                        {"393","301299" },
                                                        {"395","301300" },
                                                        {"425","797" },
                                                        {"380","301760" }, // kart hekaya 35
                                                        {"381","288255" } ,// kart hekaya 28.58
                                                         {"509","305175" }, // vodafone  13
                                                         {"512","305178" } ,// vodafone fakka 26
                                                         {"692357","286502" },
                                                         {"692363","286503" },
                                                         {"692365","286504" },{"467" ,"304938"},
                                {"468" ,"304939"}, {"469" ,"304945"}   ,
                { "616","306002" },
    { "617","306004" },
    { "618","306005" },
    { "619","306007" },
    { "620","306008" },
    { "621","306009" },
    { "622","306010" },
    { "623","306011" },
    { "608","540" }
                                                    };
            var generateCardResponse = VoucherIntegeration.Masary_Cards(NewRequestId.ToString(), Amount.ToString(), serviceId.ToString(), model.Count, D.ID, int.Parse(fromMasaryServiceIds[model.Service_ID]));
            List<int?> transactionIds = new List<int?>();
            response = new JavaScriptSerializer().Serialize(generateCardResponse);
            if (generateCardResponse.success && (generateCardResponse?.data?.status_text == "ناجح" || generateCardResponse.data?.status_text?.ToLower() == "success"))
            {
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
                int code_reg = 1;
                error = 7;
                echarge_log.Error = error.ToString();

                foreach (var V in Vouchers)
                {
                    var providerTransactionId = generateCardResponse.data?.transaction_id;
                    try
                    {
                        error = 8;
                        int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_newMagic",
                                                           get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                          UserId, ProviderTransactionId, V.pin.ToString(), V.serial.ToString(), int.Parse(providerId), int.Parse(BeeSevId), query_result, providerTransactionId));
                        V.transactionId = DepositeId.ToString();
                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), D.Value, D.Value, 0, 0, D.ID.ToString(), Convert.ToInt32(V.transactionId), "", false, NewRequestId).ToString();
                        transactionIds.Add(Convert.ToInt32(TransactionId));
                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, Amount_real);
                        commission.Exeucte();
                        try
                        {
                            error = 9;
                            DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                            get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(BeeSevId), DepositeId);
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
                            int DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_new_retryMagic",
                                                               get_network_name(network_id, 0), "", D.Value, response, code_reg,
                                                               UserId, ProviderTransactionId, V.pin, V.serial, int.Parse(providerId), int.Parse(BeeSevId), query_result, providerTransactionId));
                            try
                            {
                                error = 11;
                                DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electronic_charge_proc_voucher_Income_new",
                                                                get_network_name(network_id, 0), Amount, UserId, V.pin, int.Parse(providerId), int.Parse(BeeSevId), DepositeId);
                            }
                            catch
                            { }
                            error = 12;
                        }
                        catch (System.Exception exp1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                            int DepositeId = Convert.ToInt32(DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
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
                string type = MapVoucherType(Amount, network_id);

                echarge_log.Value = Amount.ToString();
                echarge_log.Service_name = "كارت" + " " + get_network_name(network_id, 1) + type;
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


            echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            var json = new JavaScriptSerializer().Serialize(echarge_log);
            l.Response = "transaction_id= " + query_result + " & " + json;
            l.WriteLog();
            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            echarge_log.Message = DtMsg.Rows[0][1].ToString();
            echarge_log.Code = DtMsg.Rows[0][0].ToString();
            return echarge_log;
        }

        [HttpPost]
        [Tokenization]
        public List<VoucherDTO> GetOrangeBulk(string requestId, double value, int count)
        {
            try
            {
                List<VoucherDTO> voucherStocks = new List<VoucherDTO>();
                var BaseAddress = string.Format("http://45.240.88.121:8900/api/Momken/OrangeVoucher?serviceAmount={0}&requestId={1}&count={2}", value.ToString(), requestId, count);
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
        private string GetVoucherFromStock(int Count, int serviceId, float Amount, int NewRequestId)
        {
            List<VoucherDTO> voucherDTO = new List<VoucherDTO>();
            for (int i = 0; i < Count; i++)
            {
                string databaseRes = Convert.ToString(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                    "GetVoucherFromStock", serviceId, Amount, UserId, NewRequestId));
                voucherDTO.Add(new JavaScriptSerializer().Deserialize<BulkVoucherResponse>(databaseRes).vouchers.FirstOrDefault());
            }
            BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse() { vouchers = voucherDTO };
            response = new JavaScriptSerializer().Serialize(bulkVoucherResponse);
            return response;
        }
        /*private string GetVoucherFromStock(int Count, int serviceId, float Amount, int NewRequestId)
        {
            int retryCount = 2;
            bool success = false;
            List<VoucherDTO> voucherDTO = new List<VoucherDTO>();

            while (retryCount > 0 && !success)
            {
                try
                {
                    for (int i = 0; i < Count; i++)
                    {
                        string databaseRes = Convert.ToString(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                            "GetVoucherFromStock", serviceId, Amount, UserId, NewRequestId));
                        voucherDTO.Add(new JavaScriptSerializer().Deserialize<BulkVoucherResponse>(databaseRes).vouchers.FirstOrDefault());
                    }
                    success = true;
                    BulkVoucherResponse bulkVoucherResponse = new BulkVoucherResponse() { vouchers = voucherDTO };
                    response = new JavaScriptSerializer().Serialize(bulkVoucherResponse);
                }
                catch (Exception ex)
                {
                    retryCount--;
                    Thread.Sleep(2000);
                }
            }
            return response;
        }*/
        private Boolean DisableCenterVoucherPool(string centerId)
        {
            string disabledCentersConfig = ConfigurationManager.AppSettings["VoucherPoolCenterDisable"];
            if (string.IsNullOrEmpty(disabledCentersConfig))
            {
                return true;
            }
            string[] centerIds = disabledCentersConfig.Split(',');

            List<string> disabledCentersList = new List<string>();
            foreach (string id in centerIds)
            {
                disabledCentersList.Add(id);
            }

            return disabledCentersList.Contains(centerId);
        }
    }
}