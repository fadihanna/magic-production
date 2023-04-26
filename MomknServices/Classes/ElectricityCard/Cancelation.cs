using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MomknServices.Models;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Data;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.ClientAPIs;
using System.Configuration;

namespace MomknServices.Classes
{
    public class Cancelation
    {
        IAccountsApi api;
        public Cancelation()
        {
            string url = ConfigurationManager.AppSettings["SourceOFFundApiUrl"];
            api = new AccountsApi(url);
        }
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        private string accountNumber;
        public string AccountNumber
        {
            get { return accountNumber; }
            set { accountNumber = value; }
        }

        private string centerId;
        public string CenterId
        {
            get { return centerId; }
            set { centerId = value; }
        }

        private string serviceId;
        public string ServiceId
        {
            get { return serviceId; }
            set { serviceId = value; }
        }

        private int servId;
        public int ServId
        {
            get { return servId; }
            set { servId = value; }
        }

        private int userId;
        public int UserId
        {
            get { return userId; }
            set { userId = value; }
        }

        private string requestIdInquiry;
        public string RequestIdInquiry
        {
            get { return requestIdInquiry; }
            set { requestIdInquiry = value; }
        }

        private string paymentRefInfo;
        public string PaymentRefInfo
        {
            get { return paymentRefInfo; }
            set { paymentRefInfo = value; }
        }

        private string billingAccount;
        public string BillingAccount
        {
            get { return billingAccount; }
            set { billingAccount = value; }
        }

        private string cardType;
        public string CardType
        {
            get { return cardType; }
            set { cardType = value; }
        }

        private string paymentHostTransactionId;
        public string PaymentHostTransactionId
        {
            get { return paymentHostTransactionId; }
            set { paymentHostTransactionId = value; }
        }

     

        private int get_request_id( )
        {




            return Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Electricity_log_actions_new",
                                                                          accountNumber, userId,
                                                                         Convert.ToString(serviceId), 2, requestIdInquiry, ServId));

         

            
        }
        public int Cancel()
        {

            int invoice_id = 0, serviceId = 0, Code, request_id=0;
            string  TotalAmount, paymentAmounts_, ECardmomknPaymentId,billNumber="",billRecId="";
            MessageInfoDetails cls = new MessageInfoDetails();
            request_id = get_request_id();

            string TransactionId = "";
            int DenominationId = 0;
            int RequestStatus = 1;
            try
            {

                DenominationId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[SelectDenominationId]", ServId, 0, serviceId));




                requestIdInquiry = (DB.ExecuteScalar(ConnectionString2, "CheckElectricityCardTransaction", int.Parse(requestIdInquiry), request_id).ToString());

                if (requestIdInquiry != "0" && requestIdInquiry != "-1")
                {


                    DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(requestIdInquiry));




                    if (myDataSet.Tables[0].Rows.Count > 0)
                    {
                        invoice_id = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["InvId"]);
                        TotalAmount = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                        paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                        ECardmomknPaymentId = Convert.ToString(myDataSet.Tables[0].Rows[0]["ECardmomknPaymentId"]);
                        serviceId = Convert.ToInt32(myDataSet.Tables[0].Rows[0]["service_id"]);
                        billNumber = Convert.ToString(myDataSet.Tables[0].Rows[0]["billNumber"]);
                        billRecId = Convert.ToString(myDataSet.Tables[0].Rows[0]["billRecId"]);

                        List<paymentCardAmounts> routes_list = new JavaScriptSerializer().Deserialize<List<paymentCardAmounts>>(paymentAmounts_);
                        DataTable myObjectDT = JsonConvert.DeserializeObject<DataTable>(paymentAmounts_);
                        if (myObjectDT != null)
                        {
                            object sumObject;
                            object sumObject_cnt;
                            sumObject = myObjectDT.Compute("Sum(amount)", "");
                            sumObject_cnt = myObjectDT.Compute("Count(amount)", "");

                            string AddedMoney = decimal.Parse(TotalAmount) - decimal.Parse(sumObject.ToString()) + "";


                            cls = ECIntegeration.Cancel(requestIdInquiry, billingAccount, serviceId, billNumber, billRecId, paymentRefInfo, cardType, request_id, servId, DenominationId);
                            // cls = CancelEligibility_valid(request_id_inquiry, billingAccount, int.Parse(BillerID), Bill_Number_val, ePay_Bill_Record_ID, paymentRefInfo, CardType, request_id);

                            if (cls.StateCode == 200)
                            {



                                try
                                {
                                    //DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(request_id_inquiry));





                                    decimal amountResult = Convert.ToDecimal(DB.ExecuteScalar(ConnectionString2, "GetReturnedAmountByInvoiceNum", invoice_id));

                                    //ProcdureReturnHere
                                    decimal calaculatedAmount = DB.ExecuteNonQuery(ConnectionString2, "ReturnInvoice", invoice_id, userId, cls.MessageDetails.ToString());

                                    //call return api
                                    if (amountResult > 0) api.ApiAccountsReturnBalanceFromAccountIdToAccountIdBalancesAmountPut(26457, int.Parse(CenterId), (double)amountResult);

                                //Single ReturnAmount = Convert.ToSingle(DB.ExecuteScalar(ConnectionString2, "ReturnInvoice", invoice_id, userId, " "));
                                //reason leh et5smt
                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update PengingPaymentCard set PengingPaymentCardStatusID=2 where RequestID='" + requestIdInquiry + "'");
                                RequestStatus = 5;
                               
                                //log_in.Account_number = billingAccount;
                                //log_in.AccountName = myDataSet.Tables[0].Rows[0]["AccountName"].ToString();


                                    //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                    //log_in.BillingAccount = billingAccount;
                                    //log_in.Total_Amount = TotalAmount;
                                    //log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount) + decimal.Parse(AddedMoney)).ToString();
                                    //log_in.AddedMoney = AddedMoney;
                                    //log_in.Code = "200";
                                    //log_in.Message = "تم المرتجع بنجاح";
                                    //log_in.AddedTime = DateTime.Now.ToString();
                                    //log_in.CenterID = CenterID;
                                    //log_in.Request_id_payment = cls.request_id.ToString();
                                    //log_in.MomknPaymentId = ECardmomknPaymentId;
                                    //log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();
                                    //log_in.Bill_Number = Bill_Number_val;


                                    //log_in.Invoice_num = invoice_id.ToString();


                                }

                                catch (System.Exception ex)
                                {

                                    DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", ex.Message, int.Parse(cls.request_id));
                                }


                                DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set billRecId='" + billRecId + "',account_number='" + billingAccount + "',Code='" + cls.StateCode + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "' where Id='" + request_id + "'");



                            }
                            else
                            {
                                RequestStatus = 3;

                                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails, int.Parse(cls.request_id));


                                //log_in.Message = setmessage(cls.StateCode.ToString());
                                //log_in.Code = cls.StateCode.ToString();
                                //log_in.BillingAccount = billingAccount;
                                //log_in.Account_number = billingAccount;
                                //log_in.AccountName = myDataSet.Tables[0].Rows[0]["AccountName"].ToString();


                                //log_in.EPay_Bill_Record_ID = ePay_Bill_Record_ID;
                                //log_in.BillingAccount = billingAccount;
                                //log_in.Total_Amount = TotalAmount;
                                //log_in.TotalWithAddedMoney = (decimal.Parse(TotalAmount) + decimal.Parse(AddedMoney)).ToString();
                                //log_in.AddedMoney = AddedMoney;
                                //log_in.MomknPaymentId = ECardmomknPaymentId;
                                //log_in.AddedTime = DateTime.Now.ToString();
                                //log_in.CenterID = CenterID;
                                //log_in.Request_id_payment = cls.request_id.ToString();
                                //log_in.Bill_Number = Bill_Number_val;
                                //log_in.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", CenterID).ToString();



                                //log_in.Invoice_num = invoice_id.ToString();


                            }


                            Code = cls.StateCode;
                        }
                        else
                        {
                            RequestStatus = 3;
                            //log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + model.Request_id_inquiry;
                            //log_in.Code = "-206";
                            //log_in.BillingAccount = billingAccount;
                            Code = -206;
                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set billRecId='" + billRecId + "',account_number='" + billingAccount + "',Code='" + "-206" + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "' where Id='" + request_id + "'");
                        }
                    }
                    else
                    {
                        RequestStatus = 3;
                        //log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + model.Request_id_inquiry;
                        //log_in.Code = "-205";
                        //log_in.BillingAccount = billingAccount;
                        Code = -205;
                        DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set billRecId='" + billRecId + "',account_number='" + billingAccount + "',Code='" + "-205" + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "' where Id='" + request_id + "'");
                        //DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", CenterID,
                        //      "Request_id_Payment : " + model.Request_id_inquiry, "", "ElectricityCardCancelPayment");

                    }





                }
                else if (requestIdInquiry == "0")
                {
                    RequestStatus = 3;
                    //log_in.Message = " لا يوجد شحن مسدد لهذا الرقم " + requestIdInquiry;
                    //log_in.Code = "-207";
                    //log_in.BillingAccount = billingAccount;
                    Code = -207;
                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set billRecId='" + billRecId + "',account_number='" + billingAccount + "',Code='" + "-207" + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "'where Id='" + request_id + "'");
                    //DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", CenterID,
                    //           "Request_id_Payment : " + model.Request_id_inquiry, "", "ElectricityCardCancelPayment");
                }
                else
                {
                    RequestStatus = 3;
                    //log_in.Message = " لا يجوز تكرار عمليه الالغاء " + model.Request_id_inquiry;
                    //log_in.Code = "-208";
                    //log_in.BillingAccount = billingAccount;
                    Code = -208;
                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set billRecId='" + billRecId + "',account_number='" + billingAccount + "',Code='" + "-208" + "',ServicesId='" + ServId + "',billNumber='" + billNumber + "'where Id='" + request_id + "'");
                    //DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", CenterID,
                    //           "Request_id_Payment : " + model.Request_id_inquiry, "", "ElectricityCardCancelPayment");
                }

                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[UpdateRequest]", TransactionId, PaymentHostTransactionId, "", RequestStatus, userId, null).ToString();
            }
            catch (Exception exp)
            {
                Code = -209;
                RequestStatus = 3;

                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update",Code+":"+ exp.Message, request_id);

            }
            return Code;
        }

        ~Cancelation()
        {

        }
    }


}