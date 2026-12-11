using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MomknServices.Controllers
{
    public class ReportsController : ApiController
    {
        DataTable DtMsg;
        int UserId = 0;
        [HttpPost]
        [Tokenization]
        public CenterList CenterBalance(CenterBalanceReq model)
        {

            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            CenterList CenList = new CenterList();




            try
            {




                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{
                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "SelectCentersBalance", LoginedUser.AccountID, model.Page, model.CountPage);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            FollowCenterBalance obj_Service = new FollowCenterBalance();
                            obj_Service.RowNumber = ds.Tables[0].Rows[i][0].ToString();
                            obj_Service.CenterId = ds.Tables[0].Rows[i][1].ToString();
                            obj_Service.CenterName = ds.Tables[0].Rows[i][2].ToString();
                            obj_Service.Balance = ds.Tables[0].Rows[i][3].ToString();

                            CenList.Balances.Add(obj_Service);
                        }
                        CenList.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                    {
                        CenList.TotalCount = 0;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                    }


                }
                else
                {
                    CenList.TotalCount = 0;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }
                //}
                //else
                //{
                //    CenList.TotalCount = 0;
                //    CenList.Message = " بياناتك غير صحيحة !";
                //    CenList.Code = "-1";
                //}
            }

            catch (System.Exception ex)
            {
                CenList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            CenList.Message = DtMsg.Rows[0][1].ToString();
            CenList.Code = DtMsg.Rows[0][0].ToString();
            return CenList;
        }

        [HttpPost]
        [Tokenization]
        public CenterTransferList CenterTransfer(CenterTransferByDAteTimeReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            CenterTransferList CenTranList = new CenterTransferList();




            try
            {

                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{

                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "SelectCentersTransferByDateTime", LoginedUser.AccountID, model.CenterIDTo, model.Page, model.CountPage, model.From, model.To);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            FollowCenterTransfer obj_Service = new FollowCenterTransfer();
                            obj_Service.RowNumber = ds.Tables[0].Rows[i][0].ToString();
                            obj_Service.Amount = ds.Tables[0].Rows[i][1].ToString();
                            obj_Service.AddedTime = ds.Tables[0].Rows[i][2].ToString();

                            CenTranList.Balances.Add(obj_Service);
                        }
                        CenTranList.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                        CenTranList.TotalSum = (ds.Tables[2].Rows[0][0].ToString());
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                    {
                        CenTranList.TotalCount = 0;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                    }

                }

                else
                {
                    CenTranList.TotalCount = 0;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }
                //}
                //else
                //{
                //    CenTranList.TotalCount = 0;
                //    CenTranList.Message = " بياناتك غير صحيحة !";
                //    CenTranList.Code = "-1";
                //}

            }

            catch (System.Exception ex)
            {
                CenTranList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            CenTranList.Message = DtMsg.Rows[0][1].ToString();
            CenTranList.Code = DtMsg.Rows[0][0].ToString();
            return CenTranList;
        }
        [HttpPost]
        [Tokenization]
        public TopUpList TopUp(TopUpReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            //if (Convert.ToDateTime(model.From.ToString()))
            //    model.From = Convert.ToDateTime("01/01/1900");

            //if (string.IsNullOrEmpty(model.To.ToString()))
            //    model.To = Convert.ToDateTime("01/01/1900");

            TopUpList TList = new TopUpList();

            try
            {


                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{

                //UserId = int.Parse(DR["Id"].ToString());

                //model.BillingAccount = "";
                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetBalanceTopUpPaging", LoginedUser.AccountID, model.BillingAccount, model.From, model.To, model.Page, model.CountPage);



                if (ds.Tables.Count > 0)
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {


                            TopUpDetail obj = new TopUpDetail();
                            obj.RowNumber = ds.Tables[0].Rows[i]["RowNo"].ToString();
                            obj.ServiceName = ds.Tables[0].Rows[i]["ServiceName"].ToString();
                            obj.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                            obj.InvoiceID = ds.Tables[0].Rows[i]["InvoiceID"].ToString();
                            obj.ProviderFooter = ds.Tables[0].Rows[i]["PoweredBy"].ToString();
                            if (!string.IsNullOrEmpty(obj.ServiceName))
                            {
                                // Case insensitive comparison
                                string serviceNameUpper = obj.ServiceName.ToUpper();
                                if (serviceNameUpper.Contains("شحن وي".ToUpper()))
                                {
                                    obj.ServiceName = "شحن موبايل WE";
                                }
                            }

                            //obj.ChargeMethod = GetData.ChargeMethod("Voucher", ds.Tables[0].Rows[i]["provider_company"].ToString(), ds.Tables[0].Rows[i]["invoice_price"].ToString()).Replace("voucher", ds.Tables[0].Rows[i]["voucher_number"].ToString()).Replace("\r", "");
                            //if (obj.ChargeMethod == "0")
                            obj.BillingAccount = ds.Tables[0].Rows[i]["BillingAccount"].ToString() + Environment.NewLine + "برقم مرجعي " + Environment.NewLine + ds.Tables[0].Rows[i]["ProviderTransactionID"].ToString() ;
                            obj.AddedTime = ds.Tables[0].Rows[i]["Date"].ToString();
                            obj.Amount = ds.Tables[0].Rows[i]["OriginalAmount"].ToString();
                            obj.AddedMoney = ds.Tables[0].Rows[i]["Fees"].ToString();
                            obj.TotalAmount = ds.Tables[0].Rows[i]["TotalAmount"].ToString();



                            TList.TopUpDetails.Add(obj);

                        }
                        TList.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                    {
                        TList.TotalCount = 0;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);

                    }


                }
                else
                {
                    TList.TotalCount = 0;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);

                }

                //}
                //else
                //{
                //    VList.TotalCount = 0;
                //    VList.Message = " بياناتك غير صحيحة !";
                //    VList.Code = "-1";
                //}
            }
            catch (System.Exception ex)
            {
                TList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            TList.Message = DtMsg.Rows[0][1].ToString();
            TList.Code = DtMsg.Rows[0][0].ToString();

            return TList;

        }
        [HttpPost]
        [Tokenization]
        public async Task<VoucherList> Voucher(VoucherReq model)
        {
            UserData LoginedUser = new UserData().GetLoginUser(HttpContext.Current.Request);

            VoucherList VList = new VoucherList();
            DataTable dtResult = new DataTable();
            int totalCount = 0;

            try
            {
                string connectionString = DB_Connection.DB_ConnectReplca();

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("GetBalanceVoucherPaging", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 150;

                    // Parameters → بدون AddWithValue
                    command.Parameters.Add("@CenterID", SqlDbType.Int).Value = LoginedUser.AccountID;
                    command.Parameters.Add("@transactionId", SqlDbType.Int).Value = model.TransactionId;
                        

                    command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = model.From;
                    command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = model.To;
                    command.Parameters.Add("@Page", SqlDbType.Int).Value = model.Page;
                    command.Parameters.Add("@CountPage", SqlDbType.Int).Value = model.CountPage;

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        dtResult.Load(reader);

                        if (await reader.NextResultAsync())
                        {
                            if (reader.Read())
                                totalCount = reader.GetInt32(0);
                        }
                    }
                }

                // ========== Build Result ==========

                if (dtResult.Rows.Count > 0)
                {
                    foreach (DataRow row in dtResult.Rows)
                    {
                        VoucherDetail obj = new VoucherDetail
                        {
                            RowNumber = row["RowNo"].ToString(),
                            ServiceName = "كارت " + row["provider_company"].ToString(),
                            TransactionId = row["Id"].ToString(),
                            VoucherNumber = row["voucher_number"].ToString(),
                            VoucherSerial = row["serial_number"].ToString() + Environment.NewLine + "برقم مرجعي " + Environment.NewLine + row["ProviderTransactionID"].ToString()
    + (row["provider_company"]?.ToString() == "WE" ? Environment.NewLine + row["PoweredBy"].ToString() : ""),
                            ChargeMethod = GetData.ChargeMethod(
                                "Voucher",
                                row["provider_company"].ToString(),
                                row["invoice_price"].ToString()
                            )
                            .Replace("voucher", row["voucher_number"].ToString())
                            .Replace("\r", ""),

                            AddedTime = FormatDate(row["AddedTime"]?.ToString()),
                            Amount = row["Amount"].ToString(),
                            AddedMoney = row["AddedMoney"].ToString(),
                            TotalAmount = row["invoice_price"].ToString(),
                            ServiceId = row["ServiceId"].ToString(),
                            CustomerName = row["CustomerName"].ToString(),
                            ProductName = row["ProductName"].ToString(),
                            BillDetails = row["BillDetails"].ToString()+ Environment.NewLine + "برقم مرجعي " + Environment.NewLine + row["ProviderTransactionID"].ToString() + Environment.NewLine + row["PoweredBy"].ToString(),
                            CustomerData = row["CustomerData"].ToString() + Environment.NewLine + "برقم مرجعي " + Environment.NewLine + row["ProviderTransactionID"].ToString() + Environment.NewLine + row["PoweredBy"].ToString(),
                            ExpirationDate = FormatDate(row["ExpirationDate"]?.ToString())
                        };

                        if (obj.ChargeMethod == "0")
                            obj.ChargeMethod = obj.VoucherNumber;

                        VList.VoucherDetails.Add(obj);
                    }

                    VList.TotalCount = totalCount;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                }
                else
                {
                    VList.TotalCount = 0;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }
            }
            catch (Exception)
            {
                VList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            VList.Message = DtMsg.Rows[0][1].ToString();
            VList.Code = DtMsg.Rows[0][0].ToString();

            return VList;
        }

        [Tokenization]
        public async Task<BillList> Bill(BillReq model)
        {
            UserData LoginedUser = new UserData().GetLoginUser(HttpContext.Current.Request);

            // Normalize dates
            if (model.From.Year == 1 || model.To.Year == 1)
            {
                model.From = new DateTime(1900, 1, 1);
                model.To = new DateTime(1900, 1, 1);
            }

            BillList BList = new BillList();
            DataTable dtResult = new DataTable();
            int totalCount = 0;

            try
            {
                string connectionString = DB_Connection.DB_ConnectReplca();

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("GetBillPaging", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 90;

                    // Add parameters (NO AddWithValue!)
                    command.Parameters.Add("@CenterId", SqlDbType.Int).Value = LoginedUser.AccountID;
                    command.Parameters.Add("@ServId", SqlDbType.Int).Value = model.ServId;
                    command.Parameters.Add("@frm", SqlDbType.DateTime).Value = model.From;
                    command.Parameters.Add("@to", SqlDbType.DateTime).Value = model.To;
                    command.Parameters.Add("@Page", SqlDbType.Int).Value = model.Page;
                    command.Parameters.Add("@CountPage", SqlDbType.Int).Value = model.CountPage;

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        dtResult.Load(reader);

                        // Table 2 = TotalCount
                        if (await reader.NextResultAsync())
                        {
                            if (reader.Read())
                                totalCount = reader.GetInt32(0);
                        }
                    }
                }

                // Build Bills List
                if (dtResult.Rows.Count > 0)
                {
                    foreach (DataRow row in dtResult.Rows)
                    {
                        Bill obj = new Bill();

                        obj.RowNumber = row["RowNo"].ToString();
                        obj.ClientPhone = row[5].ToString();
                        obj.Balance_id = row[1].ToString();
                        obj.Addedmoney = row[2].ToString();
                        obj.Total_Amount = row[4].ToString();
                        obj.Amount = (double.Parse(obj.Total_Amount) - double.Parse(obj.Addedmoney)).ToString();
                        obj.ProviderFooter = row[11].ToString();

                        obj.Service_name = row[7].ToString();
                        obj.AddedTime = FormatDate(row[6]?.ToString());
                        obj.Invoice_num = row[8].ToString();
                        obj.ServId = row[10].ToString();

                        // Client Name Logic
                        if (obj.ServId == "7" || obj.ServId == "26" || obj.ServId == "29")
                            obj.ClientName = "";
                        else
                            obj.ClientName = "عملية صحيحة "+Environment.NewLine+row[9].ToString();
                        obj.ClientName =obj.ClientName + Environment.NewLine + "برقم مرجعي " + Environment.NewLine + row[12].ToString();
                        // Special Logic
                        if (obj.ServId == "180")
                        {
                            obj.CustomerDataList = GetData.GetListOfCustomerData(row[9].ToString());
                        }

                        else if (obj.ServId == "274")
                        {
                            obj.data = JsonConvert.DeserializeObject<List<data>>(obj.Service_name);
                            obj.CustomFlag = "RW";
                            obj.Service_name = "حجز سكك حديد مصر";
                        }
                        else
                        {
                            obj.FieldName = GetData.ReturnFieldName(int.Parse(obj.ServId));
                        }

                        BList.Billes.Add(obj);
                    }

                    BList.TotalCount = totalCount;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                }
                else
                {
                    BList.TotalCount = 0;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }
            }
            catch (Exception)
            {
                BList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            BList.Message = DtMsg.Rows[0][1].ToString();
            BList.Code = DtMsg.Rows[0][0].ToString();

            return BList;
        }
        private string FormatDate(string input)
        {
            DateTime dt;
            if (DateTime.TryParse(input, out dt) && dt != DateTime.MinValue)
                return dt.ToString("dd/MM/yyyy hh:mm tt");

            return input;
        }

        [Tokenization]
        public BalanceList Statement(StatementReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            if (model.TransactionId != -1)
            {
                model.From = Convert.ToDateTime("01/01/1900");
                model.To = Convert.ToDateTime("01/01/1900");
            }

            BalanceList BList = new BalanceList();

            try
            {


                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{



                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetBalanceReportPaging", model.From, model.To, LoginedUser.AccountID, model.TransactionId, model.Page, model.CountPage);



                if (ds.Tables.Count > 0)
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {


                            Balance obj = new Balance();
                            obj.Id = ds.Tables[0].Rows[i]["Id"].ToString();
                            obj.CenterId = ds.Tables[0].Rows[i]["CenterId"].ToString();
                            obj.Before = ds.Tables[0].Rows[i]["Before"].ToString();
                            obj.Descrp = ds.Tables[0].Rows[i]["Descrp"].ToString();
                            obj.AddedTime = ds.Tables[0].Rows[i]["AddedTime"].ToString();
                            obj.Amount = ds.Tables[0].Rows[i]["Amount"].ToString();
                            obj.InvId = ds.Tables[0].Rows[i]["InvId"].ToString();
                            obj.Added = ds.Tables[0].Rows[i]["Added"].ToString();
                            obj.Sub = ds.Tables[0].Rows[i]["Sub"].ToString();
                            obj.After = ds.Tables[0].Rows[i]["After"].ToString();
                            obj.ServName = ds.Tables[0].Rows[i]["ServName"].ToString();
                            obj.UserId = ds.Tables[0].Rows[i]["UserId"].ToString();
                            obj.Tel = ds.Tables[0].Rows[i]["tel"].ToString();
                            obj.ServId = ds.Tables[0].Rows[i]["ServId"].ToString();
                            obj.FieldName = GetData.ReturnFieldName(Convert.ToInt32(obj.ServId));

                            BList.Balances.Add(obj);

                        }
                        BList.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                    {
                        BList.TotalCount = 0;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);

                    }


                }
                else
                {
                    BList.TotalCount = 0;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }

                //}
                //else
                //{
                //    BList.TotalCount = 0;
                //    BList.Message = " بياناتك غير صحيحة !";
                //    BList.Code = "-1";
                //}
            }
            catch (System.Exception ex)
            {
                BList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            BList.Message = DtMsg.Rows[0][1].ToString();
            BList.Code = DtMsg.Rows[0][0].ToString();

            return BList;

        }


        [HttpPost]
        [Tokenization]
        public async Task<BalanceList> StatementSummary(StatementReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            if (model.TransactionId != -1)
            {
                model.From = Convert.ToDateTime("01/01/1900");
                model.To = Convert.ToDateTime("01/01/1900");
            }
            DataSet ds = new DataSet();
            BalanceList BList = new BalanceList();

            try
            {


                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{

                using (SqlConnection connection = new SqlConnection(DB_Connection.DB_ConnectReplca()))
                {
                    using (SqlCommand command = new SqlCommand("GetSummaryBalanceReportPaging3", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 150; // Set the timeout to 60 seconds or more

                        // Add parameters
                        command.Parameters.AddWithValue("@from", model.From);
                        command.Parameters.AddWithValue("@to", model.To);
                        command.Parameters.AddWithValue("@CenId", LoginedUser.AccountID);
                        command.Parameters.AddWithValue("@ID", model.TransactionId);
                        command.Parameters.AddWithValue("@Page", model.Page);
                        command.Parameters.AddWithValue("@CountPage", model.CountPage);

                        // Open the connection asynchronously
                        await connection.OpenAsync();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            await Task.Run(() => adapter.Fill(ds)); // Use Task.Run to execute the synchronous Fill method asynchronously
                        }

                    }
                }

                //DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetSummaryBalanceReportPaging",
                //    model.From, model.To, LoginedUser.AccountID, model.TransactionId, model.Page, model.CountPage, 180);



                if (ds.Tables.Count > 0)
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {


                            Balance obj = new Balance();
                            obj.Id = ds.Tables[0].Rows[i]["Id"].ToString();
                            obj.CenterId = ds.Tables[0].Rows[i]["CenterId"].ToString();
                            obj.Before = ds.Tables[0].Rows[i]["Before"].ToString();
                            obj.Descrp = ds.Tables[0].Rows[i]["Descrp"].ToString();
                            obj.AddedTime = ds.Tables[0].Rows[i]["AddedTime"].ToString();
                            obj.Amount = ds.Tables[0].Rows[i]["Amount"].ToString();
                            obj.InvId = ds.Tables[0].Rows[i]["InvId"].ToString();
                            obj.Added = ds.Tables[0].Rows[i]["Added"].ToString();
                            obj.Sub = ds.Tables[0].Rows[i]["Sub"].ToString();
                            obj.After = ds.Tables[0].Rows[i]["After"].ToString();
                            obj.ServName = ds.Tables[0].Rows[i]["ServName"].ToString();
                            obj.UserId = ds.Tables[0].Rows[i]["UserId"].ToString();
                            //obj.Tel = ds.Tables[0].Rows[i]["tel"].ToString();
                            obj.ServId = ds.Tables[0].Rows[i]["ServId"].ToString();
                            //obj.FieldName = GetData.ReturnFieldName(Convert.ToInt32(obj.ServId));

                            BList.Balances.Add(obj);

                        }
                        BList.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                    {
                        BList.TotalCount = 0;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);

                    }


                }
                else
                {
                    BList.TotalCount = 0;
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                }

                //}
                //else
                //{
                //    BList.TotalCount = 0;
                //    BList.Message = " بياناتك غير صحيحة !";
                //    BList.Code = "-1";
                //}
            }
            catch (System.Exception ex)
            {
                BList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            BList.Message = DtMsg.Rows[0][1].ToString();
            BList.Code = DtMsg.Rows[0][0].ToString();

            return BList;

        }


        [HttpPost]
        [Tokenization]
        public BalanceList StatementDetail(StatementDetailReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            BalanceList BList = new BalanceList();

            try
            {


                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{



                string tel = DB.ExecuteScalar(DB_Connection.DB_ConnectReplca(), CommandType.Text, "select [dbo].[return_tel](" + model.InvId + "+" + model.ServId + ")").ToString();



                //if (ds.Tables.Count > 0)
                //{

                //    if (ds.Tables[0].Rows.Count > 0)
                //    {
                //        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                //        {


                //            Balance obj = new Balance();
                //            obj.Id = ds.Tables[0].Rows[i]["Id"].ToString();
                //            obj.CenterId = ds.Tables[0].Rows[i]["CenterId"].ToString();
                //            obj.Before = ds.Tables[0].Rows[i]["Before"].ToString();
                //            obj.Descrp = ds.Tables[0].Rows[i]["Descrp"].ToString();
                //            obj.AddedTime = ds.Tables[0].Rows[i]["AddedTime"].ToString();
                //            obj.Amount = ds.Tables[0].Rows[i]["Amount"].ToString();
                //            obj.InvId = ds.Tables[0].Rows[i]["InvId"].ToString();
                //            obj.Added = ds.Tables[0].Rows[i]["Added"].ToString();
                //            obj.Sub = ds.Tables[0].Rows[i]["Sub"].ToString();
                //            obj.After = ds.Tables[0].Rows[i]["After"].ToString();
                //            obj.ServName = ds.Tables[0].Rows[i]["ServName"].ToString();
                //            obj.UserId = ds.Tables[0].Rows[i]["UserId"].ToString();
                //            //obj.Tel = ds.Tables[0].Rows[i]["tel"].ToString();
                //            obj.ServId = ds.Tables[0].Rows[i]["ServId"].ToString();
                //            obj.FieldName = GetData.ReturnFieldName(Convert.ToInt32(obj.ServId));

                //            BList.Balances.Add(obj);

                //        }
                //        BList.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                //    }
                //    else
                //    {
                //        BList.TotalCount = 0;
                //        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);

                //    }


                //}
                //else
                //{
                //    BList.TotalCount = 0;
                //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);
                //}

                //}
                //else
                //{
                //    BList.TotalCount = 0;
                //    BList.Message = " بياناتك غير صحيحة !";
                //    BList.Code = "-1";
                //}
            }
            catch (System.Exception ex)
            {
                BList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }
            BList.Message = DtMsg.Rows[0][1].ToString();
            BList.Code = DtMsg.Rows[0][0].ToString();

            return BList;

        }
    }
}
