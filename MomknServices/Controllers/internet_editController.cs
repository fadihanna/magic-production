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
    public class internet_editController : ApiController
    {

        GlobalService gserv = new GlobalService();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        DataTable DtMsg;

        [HttpGet]

        [Tokenization]
        public GlobalService internet_edit(/*String UserName, string Password, string CenterID,*/ int ServId, string tele_num, string mobile_no, string customer_name, string address, string speed_old, string speed_new, string amt, string Language = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);



            try
            {
                if (string.IsNullOrEmpty(mobile_no) || string.IsNullOrEmpty(tele_num) || string.IsNullOrEmpty(mobile_no) || string.IsNullOrEmpty(customer_name) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(speed_old) || string.IsNullOrEmpty(speed_new) || string.IsNullOrEmpty(amt))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, Language);
                    gserv.Invoice_num = "-1";
                }
                else if (decimal.Parse(amt) <= 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidAmount, 0, Language);
                    gserv.Invoice_num = "-1";
                }
                else
                {

                    string ReadFormField = "";
                    DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);
                    if (ServId == 41)
                    {
                        ReadFormField = "227=" + tele_num + ",231=" + mobile_no + ",226=" + customer_name + ",232=" + address + ",229=" + speed_old + ",230=" + speed_new + ",240=" + amt;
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

                        Amount = Single.Parse(amt);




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
                                gserv.Mobile = "";
                                gserv.Value = Amount.ToString();
                                gserv.Service_name = "تعديل السرعة";
                                gserv.AddedTime = DateTime.Now.ToString();
                                gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                result = "نجحت السداد ورقم فاتورتك" + InvPayed.ToString();
                            }
                            else
                            {


                                gserv.Invoice_num = "-1";

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);

                                result = "غير مسموح لك الأن بالارسال";
                            }

                        }
                        else
                        {

                            gserv.Invoice_num = "-1";

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);

                        }


                        //}
                        //else
                        //{
                        //    gserv.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                        //    gserv.Code = "-3";
                        //    gserv.Invoice_num = "-3";
                        //}

                    }
                }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                gserv.Invoice_num = "-5";
            }
            gserv.Message = DtMsg.Rows[0][1].ToString();
            gserv.Code = DtMsg.Rows[0][0].ToString();
            return gserv;

        }




    }
}
