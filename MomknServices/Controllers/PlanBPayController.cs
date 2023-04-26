using System;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Text;
using System.IO;
using System.Data;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class PlanBPayController : ApiController
    {
        DataTable DtMsg;
        PlanB gserv = new PlanB();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
         int UserId = 0;
         int ServId = 151;
    
         private string convert_to_hexa(string s)
         {
             string result = string.Empty;
             foreach (char c in s)
             {
                 int tmp = c;
                 result += String.Format("{0:x4}", (uint)System.Convert.ToUInt32(tmp.ToString()));
             }
             result = result.ToUpper();
             return result;
         }

         private void send_sms(string invoice_id, string amount)
         {
             try
             {
                 string Tele_number = "01147427000";
                 string message = " سداد فاتورة بقيمة " + " " + amount + " برقم فاتورة " + invoice_id;

                 string msg = convert_to_hexa(message);

                 string createdURL = "http://sms5.starsms.net:8800/?user=Momkn&password=Mo438kk7&PhoneNumber=2" + Tele_number.Trim() + "&Data=" + msg.Trim() + "&Sender=Momkn" + "&DCS=8";
                 StringBuilder sb = new StringBuilder();

                 byte[] buf = new byte[8192];

                 HttpWebRequest request = (HttpWebRequest)WebRequest.Create(createdURL);
                 HttpWebResponse response = (HttpWebResponse)
                 request.GetResponse();


                 Stream resStream = response.GetResponseStream();


             }
             catch (System.Exception)
             {

             }

         }

        [HttpGet]

        [Tokenization]
        public PlanB PlanBPay(int Service_ID, string account_name, string identity_no, string mobile, string up_line, string Refer_number, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {

               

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
                            Single addedmoney = 0;
                            Single total_money = 0;
                            string Service_name="";

                            int InvPayed;
                            

                            DataSet myDataSet3 = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from PlanB_Service where ID='" + Service_ID + "'");

                            if (myDataSet3.Tables[0].Rows.Count==0)

                            {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);
                    }

                            else
                            {

                         
                            Service_name= myDataSet3.Tables[0].Rows[0]["Name"].ToString();
                            Amount = Single.Parse(myDataSet3.Tables[0].Rows[0]["Value"].ToString());
                            total_money = Single.Parse(myDataSet3.Tables[0].Rows[0]["Price"].ToString());
                            addedmoney=total_money-Amount;

                          


                            Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", LoginedUser.AccountID).ToString());


                           
                            if (total_money <= cBalance)
                            {

                               

                                InvPayed = int.Parse(DB.ExecuteScalar(ConnectionString2, "planB_pay",
                                                               Service_name, account_name, identity_no,
                                                               mobile, up_line, Refer_number, decimal.Parse(Amount.ToString()),
                                                               decimal.Parse(addedmoney.ToString())
                                                                , 1,
                                                                UserId).ToString());

                               

                                if (InvPayed > 0)
                                {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                                gserv.Invoice_num = InvPayed.ToString();
                                     gserv.Request_id = InvPayed.ToString();
                                    
                                     gserv.Mobile = mobile;
                                     gserv.Account_Name = account_name.ToString();
                                     gserv.ServiceName = Service_name.ToString();
                                     gserv.Identity_no = identity_no.ToString();
                                     gserv.AddedMoney = addedmoney.ToString();
                                     gserv.Amount = Amount.ToString();
                                     gserv.Total_Amount = total_money.ToString();
                                     gserv.totalWithAddedMoney = total_money.ToString();
                                     gserv.Refer_number = Refer_number.ToString();
                                     gserv.Up_Line = up_line.ToString();
                                     gserv.UserId = UserId.ToString();
                                     gserv.AddedTime = DateTime.Now.ToString();
                                     gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                                     result = "نجحت السداد ورقم فاتورتك" + InvPayed.ToString();
                                     send_sms(InvPayed.ToString(), Amount.ToString());
                                }
                                else
                                {

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, Language);
                                gserv.Invoice_num = "-1";
                                  
                                    gserv.Mobile = mobile;
                                    result = "غير مسموح لك الأن بالارسال";
                                }

                            }
                            else
                            {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, Language);
                            gserv.Invoice_num = "-1";
                               
                                gserv.Mobile = mobile;
                                result = "رصيدك لايسمح للسداد";
                            }
                           

                        }
                        //}
                        //else
                        //{
                        //    gserv.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                        //    gserv.Code = "-3";
                        //    gserv.Mobile = mobile;
                        //    gserv.Invoice_num = "-3";
                        //}
                    }
                    }

                
            
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                gserv.Invoice_num = "-5";
                gserv.Mobile = mobile;
            }
            gserv.Message = DtMsg.Rows[0][1].ToString(); 
            gserv.Code = DtMsg.Rows[0][0].ToString();
            return gserv;

        }

   

       
    }
}
