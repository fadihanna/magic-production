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
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ElectricityCardCancelPaymentController : ApiController
    {

        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int ServId = 160, UserId = 0;
        DataTable DtMsg;

        string[] UPT = new string[3];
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
        public ElectricityCardEfinancePayment ElectricityCardCancelPayment([FromBody] Efinance_Card_paymentlast model)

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


                    log_in.UserId = UserId.ToString();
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
                    int code = C.Cancel();

                    log_in.Code = code.ToString();
                    if (log_in.Code == "200")
                    {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.SucceesfulCancelation, 0, model.Language);

                    }
                    else if (log_in.Code == "-206")
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                    else if (log_in.Code == "-205")
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                    else if (log_in.Code == "-207")
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, model.Language);
                    else if (log_in.Code == "-208")
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, model.Language);
                    else
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidData, 0, model.Language);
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
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                    }

                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }

            }
            log_in.Message = DtMsg.Rows[0][1].ToString();
            log_in.Code = (DtMsg.Rows[0][0].ToString());
            return log_in;

        }


    }
}
