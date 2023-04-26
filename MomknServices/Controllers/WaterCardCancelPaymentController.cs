using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;

using System.Data;
using MomknServices.Classes;


namespace MomknServices.Controllers
{
    public class WaterCardCancelPaymentController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 203,  UserId = 0;
     
        ElectricityCardEfinancePayment log_in = new ElectricityCardEfinancePayment();

        
     
      
       

     

          private AccountInformation get_account_info(string request_id_inquiry)
          {
              AccountInformation Account_info = new AccountInformation();
              try
              {


                  DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));

                  Account_info.AccountName = myDataSet.Tables[0].Rows[0]["AccountName"].ToString();
                  Account_info.Address = myDataSet.Tables[0].Rows[0]["Address"].ToString();

              }
              catch (System.Exception)
              {

              }

              return Account_info;
          }







       


          [HttpPost]
        //[Tokenization]
        public ElectricityCardEfinancePayment WaterCardCancelPayment([FromBody] Efinance_Card_paymentlast model)
          {

            //UserData LoginedUser = new Models.UserData();
            //LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            //UserId = Convert.ToInt32(LoginedUser.UserId);

            string UserName = model.UserName;
            string Password = model.Password;
            string CenterID = model.CenterID;
            //Payment Log ID
            string request_id_inquiry = model.Request_id_inquiry;

              string ePay_Bill_Record_ID = model.EPay_Bill_Record_ID;

              string CardType = model.CardType;
              string billingAccount = model.BillingAccount;
              string BillerID = model.BillerID;
              string Bill_Number_val = model.Bill_Number_val;
              string paymentRefInfo = model.PaymentRefInfo;







            

            
             
              MessageInfoDetails cls = new MessageInfoDetails();

              try
              {
                 


                if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                {


                      log_in.UserId =UserId.ToString();
                      log_in.CenterID = CenterID;


                      Cancelation C = new Cancelation();
                      C.AccountNumber = billingAccount;
                      C.BillingAccount = billingAccount;
                      C.CardType = CardType;
                      C.PaymentRefInfo = paymentRefInfo;
                      C.RequestIdInquiry = request_id_inquiry;
                      C.ServiceId = BillerID;
                      C.ServId = ServId;
                      C.UserId = UserId;
                       C.CenterId = CenterID;
                       C.PaymentHostTransactionId = model.HostTransactionId;
                      int code=C.Cancel();

                      log_in.Code = code.ToString();
                      if (log_in.Code == "200")
                          log_in.Message = "فشلت العملية وتم استرداد القيمة";
                    else if (log_in.Code == "-206")
                          log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                      else if (log_in.Code == "-205")
                          log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                      else if (log_in.Code == "-207")
                          log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + request_id_inquiry;
                      else if (log_in.Code == "-208")
                          log_in.Message = " يوجد طلب إلغاء سابقاً " + request_id_inquiry;

                }

                else
                {
                    log_in.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    log_in.Code = "-203";
                    log_in.BillingAccount = billingAccount;
                }


              }
              catch (WebException e)
              {

                  if (e.Response != null)
                  {
                      using (WebResponse response = e.Response)
                      {

                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        log_in.Code = (httpResponse.StatusCode.ToString()).ToString();
                        log_in.Message = GetData.SetMessage(e.Message, ServId);
                      }
                  }
                  else
                  {
                      log_in.Message = e.Message;

                      log_in.Code = "-203";
                  }
              




              }

              return log_in;

          }
        

    }
}
