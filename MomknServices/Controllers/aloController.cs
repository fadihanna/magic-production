using System;
using System.Web;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;




namespace MomknServices.Controllers
{
    public class aloController : ApiController
    {

        GlobalService gserv = new GlobalService();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
         int UserId = 0;
         int ServId = 63;



        [HttpGet]
        [Tokenization]

        public GlobalService alo(string mobile_no,string serial,string name_person,string national_no,string address, string type, string ChannelId = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            try
            {

                if (string.IsNullOrEmpty(mobile_no) || string.IsNullOrEmpty(serial) || string.IsNullOrEmpty(name_person) || string.IsNullOrEmpty(national_no) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(type))
                {
                    gserv.Message = "من فضلك ادخل البيانات بشكل كامل ";
                    gserv.Invoice_num = "-1";
                  
                    gserv.Code = "-1";
                }
                else
                {
                    DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, LoginedUser.AccountID);

                    //SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
                    //bool Valid = DR.Read();
                    //if (Valid)
                    //{
                        //UserId = int.Parse(DR["Id"].ToString());



                        string result;





                        Single Amount = 0;
                        int InvPayed;
                        int SCount = 1;
                        string ReadFormField = "";
                        ReadFormField = "254=" + mobile_no + ",255=" + serial + ",257=" + name_person + ",260=" + national_no + ",258=" + address + ",267=" + type;
                        string fromfiled = ReadFormField;
                        Amount = Single.Parse(myDataSet.Tables[0].Rows[0]["Price"].ToString());


                        Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                         // api call sof getbalances

                    
                        if (Amount <= cBalance)
                        {


                            InvPayed = int.Parse(DB.ExecuteScalar(ConnectionString2, "  ",
                                                                      "", "", int.Parse(ServId.ToString()),
                                                                      SCount, Amount, LoginedUser.UserId, fromfiled,
                                                                      0).ToString());


                            if (InvPayed > 0)
                            {

                                gserv.Message = "تم السداد بنجاح";
                                gserv.Invoice_num = InvPayed.ToString();
                         
                                gserv.Code = "200";
                                gserv.Mobile = mobile_no;
                                gserv.Value = Amount.ToString();
                                gserv.Service_name = "موبينيل - تحويل خط ستار";
                                gserv.AddedTime = DateTime.Now.ToString();
                                result = "نجحت السداد ورقم فاتورتك" + InvPayed.ToString();
                                gserv.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
                            }
                            else
                            {

                                gserv.Message = "فشلت العملية ";
                                gserv.Invoice_num = "-1";
                         
                                gserv.Code = "-1";

                                result = "غير مسموح لك الأن بالارسال";
                            }

                        }
                        else
                        {
                            gserv.Message = "رصيدك لايسمح للسداد";
                            gserv.Invoice_num = "-1";
                       
                            gserv.Code = "-4";
                            result = "رصيدك لايسمح للسداد";
                        }
                    //}
                    //// }


                    //else
                    //{
                    //    gserv.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                    //    gserv.Code = "-3";
                    //    gserv.Invoice_num = "-3";
                    //}
                }

            }
            catch (System.Exception ex)
            {
                gserv.Message = ex.Message;
                gserv.Code = "-5";
                gserv.Invoice_num = "-5";
            }

             return gserv;

        }

   

       
    }
}
