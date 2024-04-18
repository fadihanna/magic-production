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




                            //obj.ChargeMethod = GetData.ChargeMethod("Voucher", ds.Tables[0].Rows[i]["provider_company"].ToString(), ds.Tables[0].Rows[i]["invoice_price"].ToString()).Replace("voucher", ds.Tables[0].Rows[i]["voucher_number"].ToString()).Replace("\r", "");
                            //if (obj.ChargeMethod == "0")
                            obj.BillingAccount = ds.Tables[0].Rows[i]["BillingAccount"].ToString();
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
        public VoucherList Voucher(VoucherReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            VoucherList VList = new VoucherList();

            try
            {


                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{

                //UserId = int.Parse(DR["Id"].ToString());


                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetBalanceVoucherPaging", LoginedUser.AccountID, model.TransactionId, model.From, model.To, model.Page, model.CountPage);



                if (ds.Tables.Count > 0)
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {


                            VoucherDetail obj = new VoucherDetail();
                            obj.RowNumber = ds.Tables[0].Rows[i]["RowNo"].ToString();
                            obj.ServiceName = "كارت " + ds.Tables[0].Rows[i]["provider_company"].ToString();
                            obj.TransactionId = ds.Tables[0].Rows[i]["Id"].ToString();
                            obj.VoucherNumber = ds.Tables[0].Rows[i]["voucher_number"].ToString();
                            obj.VoucherSerial = ds.Tables[0].Rows[i]["serial_number"].ToString();



                            obj.ChargeMethod = GetData.ChargeMethod("Voucher", ds.Tables[0].Rows[i]["provider_company"].ToString(), ds.Tables[0].Rows[i]["invoice_price"].ToString()).Replace("voucher", ds.Tables[0].Rows[i]["voucher_number"].ToString()).Replace("\r", "");
                            if (obj.ChargeMethod == "0")
                                obj.ChargeMethod = ds.Tables[0].Rows[i]["voucher_number"].ToString();
                            obj.AddedTime = ds.Tables[0].Rows[i]["AddedTime"].ToString();
                            obj.Amount = ds.Tables[0].Rows[i]["Amount"].ToString();
                            obj.AddedMoney = ds.Tables[0].Rows[i]["AddedMoney"].ToString();
                            obj.TotalAmount = ds.Tables[0].Rows[i]["invoice_price"].ToString();
                            obj.ServiceId = ds.Tables[0].Rows[i]["ServiceId"].ToString();
                            obj.CustomerName = ds.Tables[0].Rows[i]["CustomerName"].ToString();
                            obj.ProductName = ds.Tables[0].Rows[i]["ProductName"].ToString();
                            obj.BillDetails = ds.Tables[0].Rows[i]["BillDetails"].ToString();
                            obj.CustomerData = ds.Tables[0].Rows[i]["CustomerData"].ToString();
                            obj.ExpirationDate = ds.Tables[0].Rows[i]["ExpirationDate"].ToString();


                            VList.VoucherDetails.Add(obj);

                        }
                        VList.TotalCount = int.Parse(ds.Tables[1].Rows[0][0].ToString());
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                    }
                    else
                    {
                        VList.TotalCount = 0;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, model.Language);

                    }


                }
                else
                {
                    VList.TotalCount = 0;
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
                VList.TotalCount = 0;
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
            }

            VList.Message = DtMsg.Rows[0][1].ToString();
            VList.Code = DtMsg.Rows[0][0].ToString();

            return VList;

        }

        [Tokenization]
        public BillList Bill(BillReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            //if (model.ServId == 0)
            //    model.ServId = -1;
            if (model.To.Date == Convert.ToDateTime("1/1/0001 12:00:00 AM").Date || model.From.Date == Convert.ToDateTime("1/1/0001 12:00:00 AM").Date)
            {
                model.From = Convert.ToDateTime("01/01/1900");
                model.To = Convert.ToDateTime("01/01/1900");
            }

            BillList BList = new BillList();

            try
            {


                //if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                //{

                //UserId = int.Parse(DR["Id"].ToString());


                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetBillPaging", LoginedUser.AccountID, model.ServId, model.From, model.To, model.Page, model.CountPage);



                if (ds.Tables.Count > 0)
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Bill obj = new Bill();
                            obj.RowNumber = ds.Tables[0].Rows[i]["RowNo"].ToString();
                            obj.ClientPhone = ds.Tables[0].Rows[i][5].ToString();
                            obj.Balance_id = ds.Tables[0].Rows[i][1].ToString();
                            obj.Addedmoney = ds.Tables[0].Rows[i][2].ToString();
                            obj.Amount = double.Parse(ds.Tables[0].Rows[i][4].ToString()) - double.Parse(ds.Tables[0].Rows[i][2].ToString()) + "";
                            obj.Total_Amount = ds.Tables[0].Rows[i][4].ToString();
                            obj.Service_name = ds.Tables[0].Rows[i][7].ToString();
                            obj.AddedTime = ds.Tables[0].Rows[i][6].ToString();
                            DateTime res;
                            obj.AddedTime = !string.IsNullOrEmpty(obj.AddedTime)
                                && DateTime.TryParse(obj.AddedTime, out res)
                                && res != DateTime.MinValue ?
                                Convert.ToDateTime(obj.AddedTime).ToString("dd/MM/yyyy hh:mm tt") :
                                obj.AddedTime;

                            obj.Invoice_num = ds.Tables[0].Rows[i][8].ToString();
                            obj.ServId = ds.Tables[0].Rows[i][10].ToString();
                            if (obj.ServId == "7" || obj.ServId == "26" || obj.ServId == "29")
                                obj.ClientName = "";
                            else
                                obj.ClientName = ds.Tables[0].Rows[i][9].ToString();

                            if (obj.ServId.Equals("180"))
                            {
                                List<string> CustomerDataList = GetData.GetListOfCustomerData(ds.Tables[0].Rows[i][9].ToString());
                                obj.CustomerDataList = CustomerDataList;
                            }
                            else if (obj.ServId == "274")
                            {
                                obj.data = JsonConvert.DeserializeObject<List<data>>(obj.Service_name);
                                obj.CustomFlag = "RW";
                                obj.Service_name = "حجز سكك حديد مصر";
                            }
                            obj.FieldName = GetData.ReturnFieldName(Convert.ToInt32(obj.ServId));
                            BList.Billes.Add(obj);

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
        public BalanceList StatementSummary(StatementReq model)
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



                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetSummaryBalanceReportPaging", model.From, model.To, LoginedUser.AccountID, model.TransactionId, model.Page, model.CountPage);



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
