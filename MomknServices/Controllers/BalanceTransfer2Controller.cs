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
    public class BalanceTransfer2Controller : ApiController
    {
        Serv myserv = new Serv();
        DataTable DtMsg;
        Denomination D;

        IAccountsApi api;
        public BalanceTransfer2Controller()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }

        [HttpGet]
        [Tokenization]
        public Serv BalanceTransfer2(int tocentid, string amount, int balanceType, string HostTransactionId = "0", string Language = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);


            bool TransferTree = false;
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            int DepositeId = 0, NewRequestId = 0, RequestStatus = 1, AccTypeBalanceTransConfigID = 0, InTreeFlag = 0, IsEligible = 0;
            decimal Amount_val = 0, Fees = 0;


            string TransactionId = "";





            try
            {



                DataSet myDataSet = DB.ExecuteDataset(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetServicesForm", 58, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);


                    myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();


                }

                else
                {
                    decimal cBalance = 0m;
                    if (balanceType == 2)
                    {
                        D = DB_Denomination.GetDenominationsDetails(290, 0, "0");
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalanceCash", int.Parse(LoginedUser.AccountID)).ToString());

                    }
                    else
                    {
                        D = DB_Denomination.GetDenominationsDetails(58, 0, "0");
                        cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());

                    }
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", 58, 0, "0"));

                    if (D.ID != 0)
                    {
                        try
                        {

                            //Get Transfer Type
                            DataSet CenterDataDS = DB.ExecuteDataset(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCenterData", LoginedUser.AccountID);
                            //int count = CenterDataDS.Tables.Count;
                            DataSet CenterTreeValidation = DB.ExecuteDataset(
                                System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString,
                                "ValidateSalesTree",
                                LoginedUser.AccountID,
                                tocentid
                            );

                            if (CenterTreeValidation.Tables.Count > 0)
                            {
                                if (CenterTreeValidation.Tables[0].Rows.Count > 0)
                                {
                                    TransferTree = bool.Parse(CenterTreeValidation.Tables[0].Rows[0]["ValidationResult"].ToString());
                                }

                                int CenterToActive = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCenterStatus", tocentid).ToString());



                                Amount_val = decimal.Parse(amount);

                                if (Amount_val <= 0)
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();


                                }
                                else if (CenterToActive == 0)
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.CannotTransferBalanceToClosedAccount, 0, Language);

                                    myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                                }
                                else if (!TransferTree)
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NotTransferToThisAccount, 0, Language);

                                    myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                                }
                                else if (Amount_val > cBalance)
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);

                                    myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                                }
                                else if (tocentid.ToString() == LoginedUser.AccountID)
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NotTransferToSameAccount, 0, Language);

                                    myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                                }
                                else
                                {
                                    bool valid3 = ValidateSales(tocentid, Amount_val);
                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(Amount_val.ToString()), tocentid.ToString(), LoginedUser.ChannelIdentifier);
                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)Amount_val));
                                    if (balanceType == 2)
                                    {
                                        if (!valid3 || LoginedUser.AccountID == "14043")
                                        {
                                            if (TransferTree)
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "SendTransfeerCashBalanceMagic",
                                                                                        tocentid, Amount_val,
                                                                                        LoginedUser.UserId));
                                                if (DepositeId != 0)
                                                    TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Amount_val.ToString()), Convert.ToDecimal(Amount_val), 0, tocentid, D.ID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            }
                                            else
                                            {
                                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TransferBalance",
                                                                                        tocentid, Amount_val,
                                                                                        LoginedUser.UserId, AccTypeBalanceTransConfigID, InTreeFlag, Fees));
                                                if (DepositeId != 0)
                                                    TransactionId = DBLayer.DB_Transaction.AddTransactionsTransfer(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Amount_val.ToString()), Convert.ToDecimal(Amount_val), Fees, tocentid, D.ID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                            }
                                        }
                                        else
                                        {
                                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                                            myserv.Status_code = "-2";
                                        }
                                    }
                                    else
                                    {
                                        if (TransferTree)
                                        {
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "SendTransfeer2_newMagic",
                                                                                    tocentid, Amount_val,
                                                                                    LoginedUser.UserId));
                                            if (DepositeId != 0)
                                                TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Amount_val.ToString()), Convert.ToDecimal(Amount_val), 0, tocentid, D.ID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        }
                                        else
                                        {
                                            DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "TransferBalance",
                                                                                    tocentid, Amount_val,
                                                                                    LoginedUser.UserId, AccTypeBalanceTransConfigID, InTreeFlag, Fees));
                                            if (DepositeId != 0)
                                                TransactionId = DBLayer.DB_Transaction.AddTransactionsTransfer(Convert.ToInt32(LoginedUser.AccountID), decimal.Parse(Amount_val.ToString()), Convert.ToDecimal(Amount_val), Fees, tocentid, D.ID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        }
                                    }
                                    if (DepositeId != 0)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        myserv.Invoice_num = DepositeId.ToString();
                                        RequestStatus = 2;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                        myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                    }

                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                                myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();


                            }

                        }
                        catch (SqlException sqlex)
                        {

                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, Language);


                            else

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);


                            myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();

                        }
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, Language);



                    }
                }


            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                RequestStatus = 3;
                DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                          , LoginedUser.AccountID, UserId, "", Amount_val, "BalanceTransfer1 " + "Api", "", ex.Message.ToString(), NewRequestId);
            }



            DB_Request.UpdateRequest(TransactionId, NewRequestId, "", RequestStatus, Convert.ToInt32(LoginedUser.UserId));
            myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
            myserv.TransactionId = TransactionId;
            myserv.Status_message = (myserv.Status_code == "-2") ? "لقد تخطيت الحد الأقصى لك من تحويلات محفظة الكاش" : DtMsg.Rows[0][1].ToString();
            myserv.Status_code = DtMsg.Rows[0][0].ToString();
            return myserv;



        }
        private bool ValidateSales(int centerId, decimal amount)
        {
            bool valid = false;
            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
                object result = DB.ExecuteScalar(connectionString, "ValidateCashTransfersPerDay", centerId, amount);

                if (result != null && bool.TryParse(result.ToString(), out valid))
                {
                    return valid;
                }
                else
                {
                    throw new Exception("Invalid result from database.");
                }
            }
            catch (Exception ex)
            {
                // Log the exception here
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return valid;
        }
    }
}
