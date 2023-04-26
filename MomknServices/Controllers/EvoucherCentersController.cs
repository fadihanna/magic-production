using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;




namespace MomknServices.Controllers
{
    public class EvoucherCentersController : ApiController
    {

        int UserId = 0;
        DataTable DtMsg;
        Evoucher echarge_log = new Evoucher();

        [HttpGet]
        [Tokenization]
        public EvoucherList Get(/*String UserName, string Password, string CenterID,*/ string transactionId, string fromDate, string toDate, string Language = "ar")
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            EvoucherList EList = new EvoucherList();


            try
            {

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{

                //UserId = int.Parse(DR["Id"].ToString());

                echarge_log.BalanceNow = DB.ExecuteScalar(DB_Connection.DB_Connect(), "GetCurrentBalance", LoginedUser.AccountID).ToString();


                SqlCommand cmd = new SqlCommand("GetBalancevoucher_mobiwire", DB_Connection.DB_SQLConnectReplca());

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CenterID", LoginedUser.AccountID);
                cmd.Parameters.AddWithValue("@transactionId", transactionId);
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);
                DataTable dt = new DataTable();
                SqlDataAdapter adapt = new SqlDataAdapter(cmd);
                adapt.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Evoucher couc = new Evoucher();

                        couc.Service_name = "كارت " + dt.Rows[i]["provider_company"].ToString();
                        couc.Invoice_num = dt.Rows[i]["Id"].ToString();
                        couc.Voucher_num = dt.Rows[i]["voucher_number"].ToString();
                        couc.Serial = dt.Rows[i]["serial_number"].ToString();
                       
                        couc.Code = "200";
                        couc.Message = "حركة كارت مسدد";
                        couc.Mobile = GetData.ChargeMethod("Voucher", dt.Rows[i]["provider_company"].ToString(), dt.Rows[i]["invoice_price"].ToString()).Replace("voucher", dt.Rows[i]["voucher_number"].ToString()).Replace("\r", "");
                        if (couc.Mobile == "0")
                            couc.Mobile = dt.Rows[i]["voucher_number"].ToString();
                        couc.AddedTime = dt.Rows[i]["AddedTime"].ToString();
                        couc.Value = dt.Rows[i]["invoice_price"].ToString();
                        couc.totalWithAddedMoney = dt.Rows[i]["invoice_price"].ToString();
                        couc.ServiceId = dt.Rows[i]["ServiceId"].ToString();
                        couc.AddedMoney = dt.Rows[i]["AddedMoney"].ToString();
                        couc.Amount = dt.Rows[i]["Amount"].ToString();
                        couc.ExpirationDate = dt.Rows[i]["ExpirationDate"].ToString();
                        couc.ProductName = dt.Rows[i]["ProductName"].ToString();
                        couc.CustomerName = dt.Rows[i]["CustomerName"].ToString();
                        EList.Evouchers.Add(couc);

                    }
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);

                }
            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

            }

            EList.Message = DtMsg.Rows[0][1].ToString();
            EList.Code = DtMsg.Rows[0][0].ToString();
            return EList;

        }

    }
}
