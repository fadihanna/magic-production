using System;
using System.Collections.Generic;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;

namespace MomknServices.Controllers
{
    public class Bill_centersController : ApiController
    {

        int UserId = 0;
        DataTable DtMsg;




        [HttpGet]
        [Tokenization]
        public BillList Bill_centers(string ServId, string fromDate = "", string toDate = "", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);



            BillList blist = new BillList();



            try
            {

                if (fromDate == "null")
                    fromDate = "";

                if (toDate == "null")
                    toDate = "";


                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{


                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "GetBill_mobiwire", int.Parse(LoginedUser.AccountID), int.Parse(ServId), fromDate, (toDate));

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Bill b = new Bill();
                            b.ClientPhone = ds.Tables[0].Rows[i][4].ToString();
                            b.Balance_id = ds.Tables[0].Rows[i][0].ToString();
                            b.Addedmoney = ds.Tables[0].Rows[i][1].ToString();
                            b.Amount = double.Parse(ds.Tables[0].Rows[i][3].ToString()) - double.Parse(ds.Tables[0].Rows[i][1].ToString()) + "";
                            b.Total_Amount = ds.Tables[0].Rows[i][3].ToString();
                            b.Service_name = ds.Tables[0].Rows[i][6].ToString();
                            b.AddedTime = ds.Tables[0].Rows[i][5].ToString();
                            b.Invoice_num = ds.Tables[0].Rows[i][7].ToString();
                            b.ServId = ds.Tables[0].Rows[i][9].ToString();
                            if (b.ServId.Equals("180"))
                            {
                                List<string> CustomerDataList = GetData.GetListOfCustomerData(ds.Tables[0].Rows[i][9].ToString());
                                b.CustomerDataList = CustomerDataList;
                            }
                            b.ClientName = ds.Tables[0].Rows[i][8].ToString();
                            b.FieldName = GetData.ReturnFieldName(Convert.ToInt32(b.ServId));
                            blist.Billes.Add(b);






                        }

                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);


                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);

                    }

                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);

                }



                //}
                //else
                //{


                //    blist.Code = "-1";
                //    blist.Message = "بيانات المركز غير صحيحة ";


                //}


            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);


            }



            blist.Code = DtMsg.Rows[0][0].ToString();
            blist.Message = DtMsg.Rows[0][1].ToString();

            return blist;



        }

        [HttpGet]
        [Tokenization]
        public BillList CheckTransaction(string ServId, decimal value, string tel = "", string provider_company = "", string Language = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            BillList blist = new BillList();



            try
            {



                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{

                //(@CenterId int,@ServId int,@tel nvarchar(50),@provider_company nvarchar(50),@value real)
                DataSet ds = DB.ExecuteDataset(DB_Connection.DB_ConnectReplca(), "CheckTransaction", int.Parse(LoginedUser.AccountID), int.Parse(ServId), tel, provider_company, value);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            Bill b = new Bill();
                            b.ClientPhone = ds.Tables[0].Rows[i][4].ToString();
                            b.Balance_id = ds.Tables[0].Rows[i][0].ToString();
                            b.Addedmoney = ds.Tables[0].Rows[i][1].ToString();
                            b.Amount = double.Parse(ds.Tables[0].Rows[i][3].ToString()) - double.Parse(ds.Tables[0].Rows[i][1].ToString()) + "";
                            b.Total_Amount = ds.Tables[0].Rows[i][3].ToString();
                            b.Service_name = ds.Tables[0].Rows[i][6].ToString();
                            b.AddedTime = ds.Tables[0].Rows[i][5].ToString();
                            b.Invoice_num = ds.Tables[0].Rows[i][7].ToString();
                            b.ClientName = ds.Tables[0].Rows[i][8].ToString();
                            b.ServId = ds.Tables[0].Rows[i][9].ToString();
                            b.Type = ds.Tables[0].Rows[i][10].ToString();
                            b.FieldName = GetData.ReturnFieldName(Convert.ToInt32(b.ServId));
                            blist.Billes.Add(b);






                        }


                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                    }
                    else
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);

                    }

                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);

                }



                //}
                //else
                //{


                //    blist.Code = "-1";
                //    blist.Message = "بيانات المركز غير صحيحة ";


                //}


            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);


            }



            blist.Code = DtMsg.Rows[0][0].ToString();
            blist.Message = DtMsg.Rows[0][1].ToString();

            return blist;



        }
    }
}
