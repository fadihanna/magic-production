using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using MomknServices.Classes;
using System.Data;
using MomknServices.DBLayer;
using System.Web;

namespace MomknServices.Controllers
{
    public class CheckTransactionController : ApiController
    {
        DataTable DtMsg;
        int UserId = 0;
        [HttpPost]
        [ActionName("transactions")]
        [Tokenization]
        public CheckTransactionRes CheckTransaction([FromBody] CheckTransactionReq Model, string id = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            CheckTransactionRes TransactionStatus = new CheckTransactionRes();

            int Status = 0; 
            if (id == "0")
                id = "";
            if (string.IsNullOrEmpty(Model.InvoiceID) && string.IsNullOrEmpty(Model.HostTransactionID) && string.IsNullOrEmpty(id))
            {
                Model.InvoiceID = "0";
                TransactionStatus.Code = "-13";
                TransactionStatus.Message = "يوجد بيانات ناقصه";
            }
            else
            {
                try
                {
                    if (string.IsNullOrEmpty(Model.InvoiceID) || string.IsNullOrEmpty(Model.InvoiceID) )
                    {
                        Model.InvoiceID = "0";
                       
                    }
                    //if (Validates.Authenticate(Model.UserName, Model.Password, Model.CenterID, out UserId))
                    //{

                    DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca2(), "[GetRequestStatus]", int.Parse(LoginedUser.AccountID), id, Model.HostTransactionID, Convert.ToInt32(Model.InvoiceID));

                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {


                            TransactionStatus.TransactionID = "0";
                            TransactionStatus.HostTransactionID = ds.Tables[0].Rows[0]["RequestID"].ToString();
                            TransactionStatus.ServiceName = ds.Tables[0].Rows[0]["ServiceName"].ToString();
                            TransactionStatus.TransactionDate = ds.Tables[0].Rows[0]["TransactionDate"].ToString();
                            TransactionStatus.Pin = ds.Tables[0].Rows[0]["Pin"].ToString();
                            TransactionStatus.Serial = ds.Tables[0].Rows[0]["Serial"].ToString();
                            Status = Convert.ToInt32(ds.Tables[0].Rows[0]["Status"].ToString());
                            TransactionStatus.BillingAccount = ds.Tables[0].Rows[0]["BillingAccount"].ToString();
                            TransactionStatus.Amount = decimal.Parse(ds.Tables[0].Rows[0]["Amount"].ToString());


                            SqlDataReader dr = DB.ExecuteReader(DB_Connection.DB_ConnectReplca2(), "[SelectRequestCodeandMessage]", Status);

                            if (dr.Read())
                            {

                                TransactionStatus.Code = dr["Code"].ToString();
                                TransactionStatus.Message = dr["ArMessage"].ToString();

                            }

                            if (Status == 2 || Status == 4)
                            {
                                try
                                {
                                    TransactionStatus.InvoiceID = ds.Tables[0].Rows[0]["InvoiceID"].ToString();
                                    TransactionStatus.TransactionID = ds.Tables[0].Rows[0]["TransactionID"].ToString();
                                }
                                catch
                                { }


                            }
                            if (Status == 5)
                            {
                                //    DataSet DS = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "[GetRefundTrxDetails]", int.Parse(Model.CenterID));

                                TransactionStatus.RefundTransactionID = ds.Tables[0].Rows[0]["RefundTransactionID"].ToString();
                                TransactionStatus.RefundDate = ds.Tables[0].Rows[0]["RefundTransactionDate"].ToString();


                            }

                        }
                        else
                        {

                            TransactionStatus.Code = "-16";
                            TransactionStatus.Message = "لا توجد بيانات";

                        }

                    }


                }
                catch (System.Exception ex)
                {

                    TransactionStatus.Code = "-5";
                    TransactionStatus.Message = " هناك مشكلة ما  !";

                }
            }
          
            return TransactionStatus;

        }


    }
}
