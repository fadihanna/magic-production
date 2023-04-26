using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class DepositsController : ApiController
    {
        Encode_Decode UTF8 = new Encode_Decode();
        DataTable DtMsg;
        GlobalService gserv = new GlobalService();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        int ServId = 33;



        [HttpGet]
        [Tokenization]


        public GlobalService Deposits(string Deposit_action_type, string Recit_trans_no, string Deposit_source_id, string Deposit_Amount, string serial_number = "0", string ReciteDate = "", string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            int DepositeId;
            try
            {



                DataSet myDataSet2 = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                if (!Convert.ToBoolean(myDataSet2.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);

                }
                else
                {
                    string Deposit_action_type_name = "";

                    if (Deposit_action_type == "1")
                    {
                        Deposit_action_type_name = "بنك";
                    }
                    else
                    {
                        Deposit_action_type_name = "مكتب بريد";
                    }

                    if (string.IsNullOrEmpty(Deposit_action_type) || string.IsNullOrEmpty(Recit_trans_no) || string.IsNullOrEmpty(Deposit_source_id) || string.IsNullOrEmpty(Deposit_Amount))
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, Language);
                    }
                    else
                    {

                        //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                        //{

                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "CheckDepositBank", Deposit_action_type, serial_number, Recit_trans_no, Deposit_source_id);

                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            if (Deposit_action_type == "2")

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestAlreadyExists, 0, Language);
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestAlreadyExists, 0, Language);
                            gserv.Invoice_num = "-1";

                        }

                        else
                        {
                            if (Deposit_action_type == "2")
                            {


                                int x = int.Parse(Recit_trans_no);


                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SendDebosite", float.Parse(Deposit_Amount),
                                                   UserId, int.Parse(serial_number),
                                                   int.Parse(Recit_trans_no), Deposit_source_id, Deposit_action_type_name,
                                                   null, ReciteDate));

                                gserv.Invoice_num = DepositeId.ToString();

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                gserv.Value = Deposit_Amount;
                                gserv.Service_name = "إيداع" + " " + Deposit_action_type_name;
                                gserv.AddedTime = DateTime.Now.ToString();
                                //result = "نجحت السداد ورقم فاتورتك" + InvPayed.ToString();
                                gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                            }

                            else
                            {

                                DepositeId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "SendDebosite", Convert.ToSingle(Deposit_Amount),
                                                             UserId, null,
                                                             null, Deposit_source_id, Deposit_action_type_name,
                                                             int.Parse(Recit_trans_no), ReciteDate));

                                gserv.Invoice_num = DepositeId.ToString();

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                                gserv.Value = Deposit_Amount;
                                gserv.Service_name = "إيداع" + " " + Deposit_action_type_name;
                                gserv.AddedTime = DateTime.Now.ToString();
                                //result = "نجحت السداد ورقم فاتورتك" + InvPayed.ToString();
                              

                            }
                        }
                    }
                }

                //}




            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                gserv.Invoice_num = "-5";
            }
            gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            gserv.Message = DtMsg.Rows[0][1].ToString();
            gserv.Code = DtMsg.Rows[0][0].ToString();
            return gserv;

        }

    }
}
