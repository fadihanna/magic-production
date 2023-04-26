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
    public class chgsimController : ApiController
    {

        GlobalService gserv = new GlobalService();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        DataTable DtMsg;

        [HttpGet]
        [Tokenization]

        public GlobalService chgsim(int ServId, string last_serial, string next_serial, string mobile_no, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {

                if (string.IsNullOrEmpty(last_serial) || string.IsNullOrEmpty(next_serial))
                {
                    gserv.Invoice_num = "-1";
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MissingData, 0, Language);
                }
                else
                {
                    string ReadFormField = "";
                    DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);
                    if (ServId == 30)
                    {
                        ReadFormField = "129=" + last_serial + ",130=" + next_serial + ",127=" + mobile_no;
                    }

                    if (ServId == 32)
                    {
                        ReadFormField = "300=" + last_serial + ",301=" + next_serial + ",298=" + mobile_no;
                    }

                    if (ServId == 31)
                    {
                        ReadFormField = "290=" + last_serial + ",291=" + next_serial + ",288=" + mobile_no;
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


                        string result;

                        Single Amount = 0;
                        int InvPayed;
                        int SCount = 1;

                        string fromfiled = ReadFormField;
                        Amount = Single.Parse(myDataSet.Tables[0].Rows[0]["Price"].ToString());


                        Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", LoginedUser.AccountID).ToString());


                        if (Amount <= cBalance)
                        {


                            InvPayed = int.Parse(DB.ExecuteScalar(ConnectionString2, "SendInvoice_mobile",
                                                                      "", "", int.Parse(ServId.ToString()),
                                                                      SCount, Amount, UserId, fromfiled,
                                                                      0).ToString());


                            if (InvPayed > 0)
                            {


                                gserv.Invoice_num = InvPayed.ToString();
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);

                                gserv.Mobile = mobile_no;
                                gserv.Value = Amount.ToString();
                                gserv.Service_name = "تغيير شريحة";
                                gserv.AddedTime = DateTime.Now.ToString();
                                gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                result = "نجحت السداد ورقم فاتورتك" + InvPayed.ToString();
                            }
                            else
                            {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);

                                gserv.Invoice_num = "-1";

                                gserv.Mobile = mobile_no;
                                result = "غير مسموح لك الأن بالارسال";
                            }

                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);

                            gserv.Invoice_num = "-1";

                            gserv.Mobile = mobile_no;
                            result = "رصيدك لايسمح للسداد";
                        }
                        //  }

                        //}
                        //else
                        //{
                        //    gserv.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                        //    gserv.Code = "-3";
                        //    gserv.Mobile = mobile_no;
                        //    gserv.Invoice_num = "-3";
                        //}
                    }

                }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);


                gserv.Invoice_num = "-5";
                gserv.Mobile = mobile_no;
            }
            gserv.Code = DtMsg.Rows[0][0].ToString();
            gserv.Message = DtMsg.Rows[0][1].ToString();
            return gserv;

        }




    }
}
