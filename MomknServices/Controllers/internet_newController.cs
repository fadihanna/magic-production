using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;
using MomknServices.ClientAPIs;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class internet_newController : ApiController
    {

        GlobalService gserv = new GlobalService();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        DataTable DtMsg;
        IAccountsApi api;
        public internet_newController()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }



        [HttpGet]
        [Tokenization]

        public GlobalService internet_new(/*String UserName, string Password, string CenterID,*/ int ServId, string tele_num, string mobile_no, string customer_name, string national_no, string address, string speed, string amt, string HostTransactionId = "0", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            int NewRequestId = 0;
            string TransactionId = "";
            int DenominationId = 0;
            int RequestStatus = 1;
            decimal Amount = 0;




            try
            {

                if (string.IsNullOrEmpty(mobile_no) || string.IsNullOrEmpty(tele_num) || string.IsNullOrEmpty(mobile_no) || string.IsNullOrEmpty(customer_name) || string.IsNullOrEmpty(national_no) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(speed) || string.IsNullOrEmpty(amt))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);
                    gserv.Invoice_num = "-1";

                }
                else if (decimal.Parse(amt) <= 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                    gserv.Invoice_num = "-1";

                    gserv.Code = "-1";

                }
                else if (!Validates.CheckSSN(national_no))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidNationalID, 0, Language);
                    gserv.Invoice_num = "-1";
                }
                else if (!Validates.CheckMobileNumber(mobile_no))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidMobileNumber, 0, Language);
                    gserv.Invoice_num = "-1";

                }
                else if (!Validates.CheckLandLineNumber(tele_num))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidTelephoneNumber, 0, Language);
                    gserv.Invoice_num = "-1";

                }
                else
                {

                    string ReadFormField = "";
                    DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);
                    if (ServId == 25)
                    {
                        ReadFormField = "118=" + tele_num + ",120=" + mobile_no + ",119=" + customer_name + ",121=" + national_no + ",122=" + address + ",124=" + speed + ",125=" + amt;
                    }

                    if (ServId == 3)
                    {
                        ReadFormField = "308=" + tele_num + ",310=" + mobile_no + ",309=" + customer_name + ",311=" + national_no + ",312=" + address + ",314=" + speed + ",315=" + amt;
                    }

                    if (ServId == 28)
                    {
                        ReadFormField = "101=" + tele_num + ",144=" + mobile_no + ",100=" + customer_name + ",102=" + national_no + ",103=" + address + ",104=" + speed + ",106=" + amt;
                    }


                    DataSet myDataSet2 = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                    if (!Convert.ToBoolean(myDataSet2.Tables[0].Rows[0]["Active"]))
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    }
                    else
                    {


                        //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                        //{
                        DenominationId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "[SelectDenominationId]", ServId, 0, "0"));

                        if (DenominationId != 0)
                        {
                            try
                            {


                                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                string result;


                                int InvPayed;
                                int SCount = 1;

                                string fromfiled = ReadFormField;
                                Amount = decimal.Parse(amt);

                                decimal cBalance = decimal.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", LoginedUser.AccountID).ToString());


                                if (Amount <= cBalance)
                                {


                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), DenominationId, (float)Amount, tele_num, LoginedUser.ChannelIdentifier);

                                    

                                    //hold api

                                    api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1,  new Models.SwaggerModels.HoldBalanceModel(amount: (double)Amount));

                                    InvPayed = int.Parse(DB.ExecuteScalar(ConnectionString2, "SendInvoice_mobile",
                                                                              "", "", int.Parse(ServId.ToString()),
                                                                              SCount, Amount, UserId, fromfiled,
                                                                              0).ToString());


                                    if (InvPayed > 0)
                                    {

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        gserv.Invoice_num = InvPayed.ToString();


                                        gserv.Mobile = "";
                                        gserv.Value = Amount.ToString();
                                        gserv.Service_name = "تعاقد الانترنت";
                                        gserv.AddedTime = DateTime.Now.ToString();
                                        gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                        result = "نجحت السداد ورقم فاتورتك" + InvPayed.ToString();
                                        RequestStatus = 2;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Amount.ToString()), Convert.ToDecimal(Amount), 0, 0, DenominationId.ToString(), Convert.ToInt32(gserv.Invoice_num), "", false, NewRequestId).ToString();
                                        //confirm api

                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) }));
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), DenominationId, Amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                        gserv.Invoice_num = "-1";



                                        result = "غير مسموح لك الأن بالارسال";
                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        //refund api

                                        Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

                                    }

                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                    gserv.Invoice_num = "-1";

                                    result = "رصيدك لايسمح للسداد";

                                }


                            }
                            catch (SqlException sqlex)
                            {
                                if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);
                                else
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);




                            }
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);

                        }
                        //}
                        //else
                        //{
                        //    gserv.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                        //    gserv.Code = "-3";
                        //    gserv.Invoice_num = "-3";
                        //    RequestStatus = 3;
                        //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();
                        //}

                    }
                }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                gserv.Invoice_num = "-5";
                RequestStatus = 3;

                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                //refund api

                Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));

            }

            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, UserId);
            gserv.TransactionId = TransactionId;
            gserv.Message = DtMsg.Rows[0][1].ToString();
            gserv.Code = DtMsg.Rows[0][0].ToString();
            return gserv;


        }

    }
}
