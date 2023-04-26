using System;
using System.Net;
using System.Web.Http;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Data;

using MomknServices.Classes.UPGIntegeration;
using MomknServices.Classes;
using MomknServices.DBLayer;
using System.Web;

namespace MomknServices.Controllers
{
    public class UPGController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        DataTable DtMsg;
        //DataSet DS;
        DB_Service DB_ServicesInstance ;
        DB_User DB_UsersInstance ;
        DB_UPG DB_UPGInstance ;
        DB_Center DB_CentersInstance ;
        QRGeneratorRes QRGeneratorResponse ;
        CheckPaymentStatusRes CheckPaymentStatusResponse ;
        NotCheckedTrxnList NotCheckedTrxnList;

        public UPGController()
        {
            DB_Service DB_ServicesInstance = new DB_Service();
            DB_User DB_UsersInstance = new DB_User();
            DB_UPG DB_UPGInstance = new DB_UPG();
            DB_Center DB_CentersInstance = new DB_Center();
            QRGeneratorRes QRGeneratorResponse = new QRGeneratorRes();
            CheckPaymentStatusRes CheckPaymentStatusResponse = new CheckPaymentStatusRes();
            NotCheckedTrxnList NotCheckedTrxnList=new NotCheckedTrxnList();
        }

        private int ServiceID = 182;

        int RequestID,UserId=0;

        string ResponseString;
        int SystemReference;

      
        string ISOQR;

      
        [HttpPost]
        [Tokenization]
        public QRGeneratorRes GenerateQRRequest([FromBody] QRGeneratorReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            string ConsumerMobileNumber = model.ConsumerMobileNumber;
            int AmountTrxn = model.AmountTrxn;



            RequestID = 0;
            ResponseString = "";
            SystemReference = 0;
           
   



            try
            {

                if (!DB_ServicesInstance.ActiveService(ServiceID, Convert.ToInt32(LoginedUser.AccountID)))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, model.Language);
                }
                else
                {
                   
                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                       



                        RequestID = DB_UPGInstance.ReturnRequestID(int.Parse(CenterID), model.AmountTrxn * 100, ConsumerMobileNumber, 23, null, 182, null, null);

                        

                            QRGenerator Qr = new QRGenerator(model.AmountTrxn, RequestID.ToString(), "1200", model.ConsumerMobileNumber);
                            ResponseString = Qr.GenerateQR();

                            if (Validates.CheckJSON(ResponseString))
                            {
                                JObject o = JObject.Parse(ResponseString);
                                string m = o["Success"].ToString();
                                if (o["Success"].ToString().ToLower() == "true")
                                {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, model.Language);
                            QRGeneratorResponse.ISOQR = o["ISOQR"].ToString();
                                    QRGeneratorResponse.MerchantReference = o["MerchantReference"].ToString();
                                    QRGeneratorResponse.AddedTime =DateTime.Now.ToString();
                                    SystemReference = int.Parse(o["SystemReference"].ToString());

                                }
                                else
                                {
                                 
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                            DtMsg.Rows[0][1] = o["Message"].ToString();
                        }
                            }
                            else
                            {
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.FailedTrx, 0, model.Language);
                    }


                            DB_UPGInstance.UpdateUPGTransaction(RequestID, SystemReference, ResponseString, null);


                     

                    //}



                    //else
                    //{
                    //    QRGeneratorResponse.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    QRGeneratorResponse.Code = "-204";

                    //}
                   
                }
            }
            catch (WebException EX)
            {


                if (EX.Response != null)
                {
                    using (WebResponse response = EX.Response)
                    {


                        QRGeneratorResponse.Code = GetData.GetCode(EX.Message).ToString();
                        QRGeneratorResponse.Message = EX.Message;
                    }
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, model.Language);
                }
               
                DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, EX.Message + " : " + ResponseString,null);

            }

            QRGeneratorResponse.Message = DtMsg.Rows[0][1].ToString();
            QRGeneratorResponse.Code = DtMsg.Rows[0][0].ToString();
            return QRGeneratorResponse;


        }

        [HttpPost]
        [Tokenization]
        public QRGeneratorRes RequestToPay([FromBody] PayR2PReqReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string Password = model.Password;
            string CenterID = LoginedUser.AccountID;
            int AmountTrxn = model.AmountTrxn;
            string ConsumerMobileNumber = model.ConsumerMobileNumber;
            int? UPGLogId = model.UPGLogId;

            DB_ServicesInstance=new DB_Service();
            DB_UsersInstance=new DB_User();
            DB_UPGInstance=new DB_UPG();
            DB_CentersInstance=new DB_Center();
            QRGeneratorResponse=new QRGeneratorRes();


            RequestID=0;
            ResponseString="";
            SystemReference=0;
            
            ISOQR = null;
           









            try
            {

                if (!DB_ServicesInstance.ActiveService(ServiceID, Convert.ToInt32(LoginedUser.AccountID)))
                {
                    QRGeneratorResponse.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                    QRGeneratorResponse.Code = "-203";

                }
                else
                {
                   
                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                       

                        RequestID = DB_UPGInstance.ReturnRequestID(int.Parse(CenterID), model.AmountTrxn * 100, ConsumerMobileNumber, 25, SystemReference, 182, null, UPGLogId);
                          

                            PayR2P Pr = new PayR2P(SystemReference, ISOQR, model.AmountTrxn, RequestID.ToString(), "1200", model.ConsumerMobileNumber);
                            ResponseString = Pr.RequestToPay();

                            if (Validates.CheckJSON(ResponseString))
                            {
                                JObject o = JObject.Parse(ResponseString);
                                string m = o["Success"].ToString();
                                if (o["Success"].ToString().ToLower() == "true")
                                {
                                    QRGeneratorResponse.Code = "200";
                                    QRGeneratorResponse.Message = "Succssed";
                                    QRGeneratorResponse.ISOQR = o["ISOQR"].ToString();
                                    QRGeneratorResponse.MerchantReference = o["MerchantReference"].ToString();
                                    SystemReference = Convert.ToInt32( o["SystemReference"].ToString());
                                }
                                else
                                {
                                    QRGeneratorResponse.Code = "201";
                                    QRGeneratorResponse.Message = o["Message"].ToString();
                                }
                            }
                            else
                            {
                                QRGeneratorResponse.Code = "202";
                                QRGeneratorResponse.Message = ResponseString;

                            }

                           
                            DB_UPGInstance.UpdateUPGTransaction(RequestID, SystemReference,ResponseString, null);



                    //}



                    //else
                    //{
                    //    QRGeneratorResponse.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    //    QRGeneratorResponse.Code = "-204";

                    //}
                }
            }
            catch (WebException Ex)
            {


                if (Ex.Response != null)
                {
                    using (WebResponse response = Ex.Response)
                    {

                        QRGeneratorResponse.Code = GetData.GetCode(Ex.Message).ToString();
                        QRGeneratorResponse.Message = Ex.Message;
                    }
                }
                else
                {
                    QRGeneratorResponse.Message = Ex.Message;
                    QRGeneratorResponse.Code = "-205";
                }
                DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, Ex.Message + " : " + ResponseString, Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));
            }

            return QRGeneratorResponse;


        }
        [HttpPost]
        [Tokenization]
        public CheckPaymentStatusRes CheckPaymentStatus([FromBody] CheckPaymentStatusReq model) 
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string CenterID = model.CenterID;
            string CenterID = LoginedUser.AccountID;
            string MerchantReference = model.MerchantReference;

            

            DB_ServicesInstance=new DB_Service();
            DB_UsersInstance=new DB_User();
            DB_UPGInstance=new DB_UPG();
            DB_CentersInstance = new DB_Center();
            CheckPaymentStatusResponse=new CheckPaymentStatusRes();

            ResponseString = "";
          
            SystemReference = 0;
            RequestID = 0;
          
           
            try
            {

               

                if (!DB_ServicesInstance.ActiveService(ServiceID,Convert.ToInt32(LoginedUser.AccountID)))
                {
                    CheckPaymentStatusResponse.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                    CheckPaymentStatusResponse.Code = "-203";

                }
                else
                {
                   
                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                       
                       DataSet myDataSet = DB_UPGInstance.TransactionDetails(Convert.ToInt32(MerchantReference),Convert.ToInt32(CenterID));
                        if (myDataSet.Tables[0].Rows.Count > 0)
                        {
                            SystemReference = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["SystemReference"].ToString());
                            RequestID = DB_UPGInstance.ReturnRequestID(int.Parse(CenterID), 0,null, 26, 0, 182, 0,Convert.ToInt32(MerchantReference));
                            CheckPaymentStatus cps = new CheckPaymentStatus( Convert.ToInt32(SystemReference));
                            ResponseString = cps.CheckTxnStatus();
                            if (Validates.CheckJSON(ResponseString))
                            {
                                JObject o = JObject.Parse(ResponseString);
                                if (Convert.ToBoolean(o["Success"].ToString()))
                                 {
                                     CheckPaymentStatusResponse.Code= "200";
                                     CheckPaymentStatusResponse.Message = "عمليه ناجحه";
                                     CheckPaymentStatusResponse.SystemReference = Convert.ToInt32(o["SystemReference"].ToString());
                                     CheckPaymentStatusResponse.Payer=o["Payer"].ToString();
                                     CheckPaymentStatusResponse.PayerName=o["PayerName"].ToString();
                                     CheckPaymentStatusResponse.AmountTrxn=(Single.Parse(o["AmountTrxn"].ToString())/100).ToString();
                                     CheckPaymentStatusResponse.AddedMoney = DB_ServicesInstance.ServiceFees(ServiceID, CenterID, float.Parse((Single.Parse(o["AmountTrxn"].ToString()) / 100).ToString()));
                                     CheckPaymentStatusResponse.TotalWithAddedMoney = (decimal.Parse(CheckPaymentStatusResponse.AmountTrxn) + decimal.Parse(CheckPaymentStatusResponse.AddedMoney)).ToString();
                                     CheckPaymentStatusResponse.TrxnDate=o["TxnDate"].ToString();
                                     CheckPaymentStatusResponse.IsPaid = Convert.ToBoolean(o["IsPaid"].ToString());
                                     CheckPaymentStatusResponse.MerchantReference=o["MerchantReference"].ToString();
                                     CheckPaymentStatusResponse.AddedTime = DateTime.Now.ToString();
                                     CheckPaymentStatusResponse.CenterId = CenterID;
                                     CheckPaymentStatusResponse.InvoiceID = DB_UPGInstance.SumbitTransaction(RequestID.ToString(),Single.Parse(CheckPaymentStatusResponse.AmountTrxn),Single.Parse(CheckPaymentStatusResponse.AddedMoney),UserId,CheckPaymentStatusResponse.Payer,CheckPaymentStatusResponse.PayerName,CheckPaymentStatusResponse.SystemReference).ToString();
                                     CheckPaymentStatusResponse.Balance = DB_CentersInstance.GetCurrentBalance(Convert.ToInt32(CenterID)).ToString();

                                     DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, ResponseString,Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));



                                  

                                 }
                                 else
                                 {
                                     CheckPaymentStatusResponse.Code = "201";
                                     CheckPaymentStatusResponse.Message = o["Message"].ToString();
                                     DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, ResponseString, Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));
                                 }
                            }
                            else
                            {
                                CheckPaymentStatusResponse.Code = "202";
                                CheckPaymentStatusResponse.Message = "هناك مشكله من فضلك جرب لاحقا";
                                DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference,ResponseString,Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));



                            }


                        }
                        else
                        {
                            CheckPaymentStatusResponse.Code = "203";
                            CheckPaymentStatusResponse.Message = "لا يوجد عمليه سابقه بهذا الرقم";

                        }
                    //}
                    //else
                    //{
                    //    CheckPaymentStatusResponse.Code = "204";
                    //    CheckPaymentStatusResponse.Message = "بيانات غير صحيحه لدى شركه ممكن";
                    //}
                }
            }
            catch(Exception Ex)
            {
                CheckPaymentStatusResponse.Code = "-205";
                CheckPaymentStatusResponse.Message =Ex.Message;
                DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, Ex.Message+" : "+ResponseString,Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));


            
            }





            return CheckPaymentStatusResponse;
        }

        [HttpPost]
        [Tokenization]
        public CheckPaymentStatusRes RefundTrxn([FromBody] RefundTrxnReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            //string CenterID = model.CenterID;
            string CenterID = LoginedUser.AccountID;
            string MerchantReference = model.MerchantReference;
            string AmountTrxn = model.AmountTrxn;
            int RefundReasonId = model.RefundReasonId;

            string RefundReason = "";

            DB_ServicesInstance = new DB_Service();
            DB_UsersInstance = new DB_User();
            DB_UPGInstance = new DB_UPG();
            DB_CentersInstance = new DB_Center();
            CheckPaymentStatusResponse = new CheckPaymentStatusRes();

            ResponseString = "";
           
            SystemReference = 0;
            RequestID = 0;


            try
            {



                if (!DB_ServicesInstance.ActiveService(ServiceID, Convert.ToInt32(CenterID)))
                {
                    CheckPaymentStatusResponse.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                    CheckPaymentStatusResponse.Code = "-203";

                }
                else
                {
                  
                    //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                    //{
                      
                        DataSet myDataSet = DB_UPGInstance.TransactionDetails(Convert.ToInt32(MerchantReference), Convert.ToInt32(CenterID));
                        if (myDataSet.Tables[0].Rows.Count > 0)
                        {
                            SystemReference = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["SystemReference"].ToString());
                            RequestID = DB_UPGInstance.ReturnRequestID(int.Parse(CenterID), float.Parse(AmountTrxn),null, 26, 0, 182, 0, Convert.ToInt32(MerchantReference));
                            RefundTransaction RTrxn = new RefundTransaction(RequestID.ToString(),Convert.ToInt32(SystemReference),Convert.ToInt32(AmountTrxn)*100,RefundReason);
                            ResponseString = RTrxn.RefundTxn();
                            if (Validates.CheckJSON(ResponseString))
                            {
                                JObject o = JObject.Parse(ResponseString);
                                if (Convert.ToBoolean(o["Success"].ToString()))
                                {
                                    CheckPaymentStatusResponse.Code = "200";
                                    CheckPaymentStatusResponse.Message = "عمليه ناجحه";
                                    CheckPaymentStatusResponse.SystemReference = Convert.ToInt32(o["SystemReference"].ToString());
                                    CheckPaymentStatusResponse.Payer = o["ReceiverAccountNumber"].ToString();
                                    CheckPaymentStatusResponse.PayerName = o["ReceiverName"].ToString();
                                    CheckPaymentStatusResponse.AmountTrxn = AmountTrxn.ToString();
                                    CheckPaymentStatusResponse.AddedMoney = DB_ServicesInstance.ServiceFees(ServiceID, CenterID, float.Parse((Single.Parse(o["AmountTrxn"].ToString()) / 100).ToString()));
                                    CheckPaymentStatusResponse.TotalWithAddedMoney = (decimal.Parse(CheckPaymentStatusResponse.AmountTrxn) + decimal.Parse(CheckPaymentStatusResponse.AddedMoney)).ToString();
                                    CheckPaymentStatusResponse.TrxnDate = o["TxnDate"].ToString();
                                    CheckPaymentStatusResponse.MerchantReference = o["MerchantReference"].ToString();
                                    CheckPaymentStatusResponse.AddedTime = DateTime.Now.ToString();
                                    CheckPaymentStatusResponse.CenterId = CenterID;
                                    //make a new procedure to deduct amount from merchat
                                    //CheckPaymentStatusResponse.InvoiceID = DB_UPGInstance.SumbitTransaction(RequestID.ToString(), Single.Parse(CheckPaymentStatusResponse.AmountTrxn), Single.Parse(CheckPaymentStatusResponse.AddedMoney), Convert.ToInt32(UserID), CheckPaymentStatusResponse.Payer, CheckPaymentStatusResponse.PayerName, CheckPaymentStatusResponse.SystemReference.ToString()).ToString();
                                    CheckPaymentStatusResponse.Balance = DB_CentersInstance.GetCurrentBalance(Convert.ToInt32(CenterID)).ToString();

                                    DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, ResponseString, Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));





                                }
                                else
                                {
                                    CheckPaymentStatusResponse.Code = "201";
                                    CheckPaymentStatusResponse.Message = o["Message"].ToString();
                                    DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, ResponseString, Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));
                                }
                            }
                            else
                            {
                                CheckPaymentStatusResponse.Code = "202";
                                CheckPaymentStatusResponse.Message = "هناك مشكله من فضلك جرب لاحقا";
                                DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, ResponseString, Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));



                            }


                        }
                        else
                        {
                            CheckPaymentStatusResponse.Code = "203";
                            CheckPaymentStatusResponse.Message = "لا يوجد عمليه سابقه بهذا الرقم";

                        }
                    //}
                    //else
                    //{
                    //    CheckPaymentStatusResponse.Code = "204";
                    //    CheckPaymentStatusResponse.Message = "بيانات غير صحيحه لدى شركه ممكن";
                    //}
                }
            }
            catch (Exception Ex)
            {
                CheckPaymentStatusResponse.Code = "-205";
                CheckPaymentStatusResponse.Message = Ex.Message;
                DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, Ex.Message + " : " + ResponseString, Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));



            }





            return CheckPaymentStatusResponse;
        }

        [HttpPost]
        [Tokenization]
        public NotCheckedTrxnList NotCheckedTransactions([FromBody] NotCheckedTransactionsReq model)
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string CenterID = LoginedUser.AccountID;
            //string Password = model.Password;
            string FromDate = model.FromDate;
            string ToDate = model.ToDate;


            DB_ServicesInstance = new DB_Service();
            DB_UsersInstance = new DB_User();
            DB_UPGInstance = new DB_UPG();
            DB_CentersInstance = new DB_Center();
            NotCheckedTrxnList = new NotCheckedTrxnList();
            

            ResponseString = "";
            
            SystemReference = 0;
            RequestID = 0;


            try
            {




               
                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{
                  
                    DataSet myDataSet = DB_UPGInstance.NotCheckedTrxn(Convert.ToInt32(CenterID), FromDate, ToDate);
                    if (myDataSet.Tables.Count > 0)
                    {
                        if (myDataSet.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < myDataSet.Tables[0].Rows.Count; i++)
                            {
                                NotCheckedTrxn NotCheckedTrxn = new NotCheckedTrxn();

                                NotCheckedTrxn.AddedTime = myDataSet.Tables[0].Rows[i]["AddedTime"].ToString();
                                NotCheckedTrxn.Amount = myDataSet.Tables[0].Rows[i]["Amount"].ToString();
                                NotCheckedTrxn.MerchantReference = myDataSet.Tables[0].Rows[i]["Id"].ToString();
                                NotCheckedTrxn.Mobile = myDataSet.Tables[0].Rows[i]["Mobile"].ToString();

                                NotCheckedTrxnList.trxnList.Add(NotCheckedTrxn);
                            }


                            NotCheckedTrxnList.Code = "200";
                            NotCheckedTrxnList.Message = "عمليه ناجحه";

                        }
                    }
                    else
                    {
                        NotCheckedTrxnList.Code = "203";
                        NotCheckedTrxnList.Message = "لا يوجد عمليات";

                    }
                    
                //}
                //else
                //{
                //    NotCheckedTrxnList.Code = "204";
                //    NotCheckedTrxnList.Message = "بيانات غير صحيحه لدى شركه ممكن";
                //}

                
            }
            catch (Exception Ex)
            {
                NotCheckedTrxnList.Code = "-205";
                NotCheckedTrxnList.Message = Ex.Message;
                //DB_UPGInstance.UpdateUPGTransaction(RequestID, CheckPaymentStatusResponse.SystemReference, Ex.Message + " : " + ResponseString, Convert.ToInt32(CheckPaymentStatusResponse.InvoiceID));



            }





            return NotCheckedTrxnList;
        }


     

    }
}
