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
        public Serv BalanceTransfer2(int tocentid, string amount, string HostTransactionId = "0", string Language = "")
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
                    D = DB_Denomination.GetDenominationsDetails(58, 0, "0");
                    //DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", 58, 0, "0"));

                    if (D.ID != 0)
                    {
                        try
                        {

                            //Get Transfer Type
                            DataSet CenterDataDS = DB.ExecuteDataset(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCenterData", LoginedUser.AccountID);
                            //int count = CenterDataDS.Tables.Count;
                            int count = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "CheckValidCenter", tocentid).ToString());
                            if (count > 0)
                            {
                                if (CenterDataDS.Tables.Count > 0)
                                {
                                    if (CenterDataDS.Tables[0].Rows.Count > 0)
                                    {
                                        TransferTree = bool.Parse(CenterDataDS.Tables[0].Rows[0][1].ToString());
                                        if (TransferTree)
                                        {
                                            using (SqlCommand cmd = new SqlCommand("IsEligibleToTransfer", DB_Connection.DB_SQLConnect()))
                                            {
                                                cmd.CommandType = CommandType.StoredProcedure;
                                                cmd.Parameters.AddWithValue("@FromAcctID", LoginedUser.AccountID);
                                                cmd.Parameters.AddWithValue("@ToAcctID", tocentid);
                                                cmd.Parameters.AddWithValue("@AccTypeBalanceTransConfigID", AccTypeBalanceTransConfigID);
                                                cmd.Parameters["@AccTypeBalanceTransConfigID"].Direction = ParameterDirection.Output;
                                                cmd.Parameters.AddWithValue("@InTreeFlag", InTreeFlag);
                                                cmd.Parameters["@InTreeFlag"].Direction = ParameterDirection.Output;
                                                cmd.Parameters.AddWithValue("@IsEligible", IsEligible);
                                                cmd.Parameters["@IsEligible"].Direction = ParameterDirection.Output;




                                                if (DB_Connection.DB_SQLConnect().State == ConnectionState.Open)
                                                    cmd.ExecuteNonQuery();

                                                if (cmd.Parameters["@AccTypeBalanceTransConfigID"].Value != DBNull.Value)
                                                    AccTypeBalanceTransConfigID = int.Parse(cmd.Parameters["@AccTypeBalanceTransConfigID"].Value.ToString());
                                                if (cmd.Parameters["@InTreeFlag"].Value != DBNull.Value)
                                                    InTreeFlag = int.Parse(cmd.Parameters["@InTreeFlag"].Value.ToString());
                                                IsEligible = int.Parse(cmd.Parameters["@IsEligible"].Value.ToString());

                                                if (IsEligible == 1)
                                                {
                                                    DataSet FessDs = DB.ExecuteDataset(DB_Connection.DB_SQLConnect(), "GetAccountTransferFees", AccTypeBalanceTransConfigID, InTreeFlag, amount);
                                                    if (FessDs.Tables.Count > 0)
                                                    {
                                                        if (FessDs.Tables[0].Rows.Count > 0)
                                                        {
                                                            Fees = decimal.Parse(FessDs.Tables[0].Rows[0][2].ToString());
                                                        }
                                                    }
                                                }
                                            }
                                            DB_Connection.DB_SQLConnect().Close();
                                        }
                                    }
                                }

                                int CenterToActive = int.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCenterStatus", tocentid).ToString());

                                decimal cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString());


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
                                else if (TransferTree && IsEligible == 0)
                                {

                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);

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
                                    NewRequestId = DB_Request.AddRequest(HostTransactionId, Convert.ToInt32(LoginedUser.AccountID), D.ID, float.Parse(Amount_val.ToString()), tocentid.ToString(), LoginedUser.ChannelIdentifier);
                                    //api.ApiAccountsAccountIdBalancesBalanceTypeIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, 1, new Models.SwaggerModels.HoldBalanceModel(amount: (double)Amount_val));
                                    if (!TransferTree)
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
                                    if (DepositeId != 0)
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                        //myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                                        //string inv_id = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, CommandType.Text, "select top 1 Id from Transfeer where CenIdFrom='" + LoginedUser.AccountID + "'").ToString();
                                        myserv.Invoice_num = DepositeId.ToString();


                                        RequestStatus = 2;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);
                                        //try
                                        //{
                                        //    api.ApiAccountsConfirmTransferFromAccountIdToAccountIdRequestsRequestIdPost(Convert.ToInt32(LoginedUser.AccountID), tocentid, NewRequestId);
                                        //}
                                        //catch (Exception ex)
                                        //{
                                        //    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "Exceptions_Log_History"
                                        //   , LoginedUser.AccountID, UserId, "", Amount_val, "BalanceTransfer " + "Api", "", ex.Message.ToString(), NewRequestId);
                                        //}
                                        
                                        //api.ApiAccountsAccountIdRequestsRequestIdPut(Convert.ToInt32(LoginedUser.AccountID), NewRequestId, new List<int?> { Convert.ToInt32(TransactionId) });
                                    }
                                    else
                                    {
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                        myserv.Balance_now = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", int.Parse(LoginedUser.AccountID)).ToString();
                                        RequestStatus = 3;
                                        DB_Request.UpdateRequestStatus(RequestStatus, NewRequestId);

                                        //Task.Run(() => api.ApiAccountsAccountIdRequestsRequestIdDelete(Convert.ToInt32(LoginedUser.AccountID), NewRequestId));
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
            myserv.Status_message = DtMsg.Rows[0][1].ToString();
            myserv.Status_code = DtMsg.Rows[0][0].ToString();
            return myserv;



        }
    }
}
