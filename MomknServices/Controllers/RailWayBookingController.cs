using MomknServices.Models;
using MomknServices.Models.Railway;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.DBLayer;
using MomknServices.Models.Railway.LockTicketRequestDTO;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using System.Data.SqlClient;
using MomknServices.Models.Railway.InquirePurchaseTicketDTO;
using MomknServices.Classes;
using MomknServices.Models.Railway.PurchaseTicket;
using System.Text;

namespace MomknServices.Controllers
{
    public class RailWayBookingController : ApiController
    {
        Logging L = new Logging();
        DataTable DtMsg;
        DataSet ds = new DataSet();
        string URL, Response;
        int UserId = 0, ProviderServiceRequestID = 0;
        string[] PSC = new string[4];
        CultureInfo CI = new CultureInfo("ar-EG");
        List<Invoices> InList;
        decimal TotalAmount = 0;

        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        [HttpPost]
        [Tokenization]
        public SearchTripResponseforAndroid SearchTrip(SearchTripRequest searchTripRequest)
        {
            TripsSearchRequest tripsSearchRequest = new TripsSearchRequest();
            tripsSearchRequest.searchTripRequest = searchTripRequest;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            SearchTripResponseforAndroid searchTripResponseforAndroid = new SearchTripResponseforAndroid();
            try
            {
                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, "", null, 1301, int.Parse(LoginedUser.UserId));
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
                var PaymentURLAddress = string.Format("http://localhost:8200/api/Railway/TripSearch");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 120000;
                HttpStatusCode statusCode;
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    searchTripRequest.departureDate = Convert.ToDateTime(searchTripRequest.departureDate).ToString("yyyy-MM-dd");
                    string json = new JavaScriptSerializer().Serialize(tripsSearchRequest);
                    streamWriter.Write(json);
                }
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string response = streamReader.ReadToEnd();
                    TripsSearchResponce lockTicketResponceDTO = JsonConvert.DeserializeObject<TripsSearchResponce>(response);
                    List<SearchTripResponseList> searchTripResponseLists = new List<SearchTripResponseList>();
                    if (!string.IsNullOrEmpty(lockTicketResponceDTO.responseMessage) && lockTicketResponceDTO.responseMessage.ToLower().Contains("no available"))
                    {
                        searchTripResponseforAndroid = new SearchTripResponseforAndroid()
                        {
                            Message = "لا توجد رحلات متاحة",
                            Code = "-1"
                        };
                        return searchTripResponseforAndroid;
                    }
                    else
                    {
                        foreach (Trip trip in lockTicketResponceDTO.searchTripResponse.trips)
                        {
                            foreach (Models.Railway.ServicePoint servicePoint in trip.trip.train.servicePoints)
                            {
                                SearchTripResponseList searchTripResponseList = new SearchTripResponseList();
                                searchTripResponseList.startTime = trip.trip.startTime;
                                searchTripResponseList.finishTime = trip.trip.finishTime;
                                searchTripResponseList.trainWorkOrderId = trip.trip.train.trainWorkOrderId;
                                searchTripResponseList.availableSeatsCount = servicePoint.availableSeatsCount;
                                searchTripResponseList.CoachClassid = servicePoint.coachClass.id.ToString();
                                searchTripResponseList.CoachName = servicePoint.coachClass.arDesc.ToString();
                                searchTripResponseList.cost = servicePoint.cost;
                                searchTripResponseList.startpoint = searchTripRequest.fromStation;
                                searchTripResponseList.endpoint = searchTripRequest.toStation;
                                searchTripResponseLists.Add(searchTripResponseList);
                            }
                        }

                        searchTripResponseforAndroid.searchTripResponseLists = searchTripResponseLists;
                        searchTripResponseforAndroid.Code = "200";
                        searchTripResponseforAndroid.BRN = ProviderServiceRequestID;
                    }
                }
                L = new Logging(JsonConvert.SerializeObject(searchTripRequest), ProviderServiceRequestID, ((int)LogTypeID.MyRequestInquire));
                L.Exeucte();
                L = new Logging(JsonConvert.SerializeObject(searchTripResponseforAndroid), ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                L.Exeucte();
            }

            catch (System.Exception ex)
            {
            }
            return searchTripResponseforAndroid;
        }

        [HttpPost]
        [Tokenization]
        public LockTicketResponseforAndroid LockTicket(LockTicketRequestAndroid Model)
        {
            int ServiceID = 1301;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

            LockTicketResponseforAndroid IR = new LockTicketResponseforAndroid();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 274, LoginedUser.AccountID);
            int count = 1;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, CI.Name);
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetails(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(1, 1, Model.BillingAccount, null, ServiceID, int.Parse(LoginedUser.UserId));
                        L = new Logging(JsonConvert.SerializeObject(LoginedUser) + "-DenominationID:" + ServiceID + "-BillingAccount:" + Model.BillingAccount + JsonConvert.SerializeObject(Model.BillingAccount), ProviderServiceRequestID, 1);
                        L.Exeucte();
                        var inquiryRequestString = DB_Log.GetLog(Model.BRN, ((int)LogTypeID.MyRequestInquire));
                        SearchTripRequest searchTripRequest = JsonConvert.DeserializeObject<SearchTripRequest>(inquiryRequestString);
                        LockTicketRequestDTO lockTicketRequestDTO = new LockTicketRequestDTO();
                        List<string> TripPoints = new List<string>();
                        TripPoints.Add(searchTripRequest.fromStation);
                        TripPoints.Add(searchTripRequest.toStation);
                        LockTicketRequest lockTicketRequest = new LockTicketRequest();
                        lockTicketRequest.billingAccount = Model.BillingAccount;
                        List<Models.Railway.LockTicketRequestDTO.Ticket> tickets = new List<Models.Railway.LockTicketRequestDTO.Ticket>();
                        Models.Railway.LockTicketRequestDTO.Ticket ticket = new Models.Railway.LockTicketRequestDTO.Ticket();
                        ticket.noOfSeats = Model.noOfSeats;
                        ticket.coachClass = Model.coachClass;
                        ticket.trainWorkOrderId = Model.trainWorkOrderId;
                        ticket.tripPoints = TripPoints;
                        tickets.Add(ticket);
                        lockTicketRequest.tickets = tickets;
                        lockTicketRequestDTO.lockTicketRequest = lockTicketRequest;
                        IR = LockTicketResponces(lockTicketRequestDTO);
                        IR.Brn = ProviderServiceRequestID.ToString();

                        if (IR.Code == "200")
                        {
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                            DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        }
                    }
                    catch (Exception exp)
                    {
                        L = new Logging(exp.Message, ProviderServiceRequestID, 4);
                        L.Exeucte();
                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 3, int.Parse(LoginedUser.UserId));
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, CI.Name);
                    }
                }

            }
            IR.Message = !string.IsNullOrEmpty(IR.Message) ? IR.Message : DtMsg.Rows[0][1].ToString();
            return IR;
        }
        private LockTicketResponseforAndroid LockTicketResponces(LockTicketRequestDTO Model)
        {

            LockTicketResponseforAndroid lockTicketResponseforAndroid = new LockTicketResponseforAndroid();
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
            var PaymentURLAddress = string.Format("http://localhost:8200/api/Railway/Lockticket");
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(PaymentURLAddress));
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";
            httpWebRequest.Timeout = 120000;
            HttpStatusCode statusCode;
            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(Model);
                streamWriter.Write(json);
            }
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                string response = streamReader.ReadToEnd();
                LockTicketResponce lockTicketResponce = JsonConvert.DeserializeObject<LockTicketResponce>(response);
                L = new Logging(response, ProviderServiceRequestID, ((int)LogTypeID.ClientResponseInquire));
                L.Exeucte();
                lockTicketResponseforAndroid.Amount = decimal.Parse(lockTicketResponce.originalAmount.ToString());
                lockTicketResponseforAndroid.Fees = decimal.Parse(lockTicketResponce.fees.ToString());
                lockTicketResponseforAndroid.TotalAmount = decimal.Parse(lockTicketResponce.totalAmount.ToString());
                lockTicketResponseforAndroid.Message = lockTicketResponce.responseMessage;
                lockTicketResponseforAndroid.BillNumber = lockTicketResponce.epayBillRecId;
                lockTicketResponseforAndroid.Code = lockTicketResponce.responseCode == "0" ? "200" : "-1";
                List<string> TicketIds = new List<string>();
                List<string> SeatsDetails = new List<string>();
                foreach (Models.Railway.Ticket ticket in lockTicketResponce.tickets)
                {
                    TicketIds.Add(ticket.ticketid);
                    SeatsDetails.Add(" قطار " + ticket.trainName + " " + ticket.coachclassLocalizationMap.ar + " " + ticket.profileLocalizationMap.ar + " عربة رقم " + ticket.coachName + " مقعد رقم  " + ticket.seat.number);
                }
                lockTicketResponseforAndroid.ListofTicketID = TicketIds;
                lockTicketResponseforAndroid.ListofDetails = SeatsDetails;
            }
            L = new Logging(JsonConvert.SerializeObject(lockTicketResponseforAndroid), ProviderServiceRequestID, ((int)LogTypeID.MyResponseInquire));
            L.Exeucte();
            return lockTicketResponseforAndroid;
        }
        [HttpPost]
        [Tokenization]
        public TicketPaymentResponseAndroid RailwayTicketPayment(string ChannelId, string brn)
        {
            TicketPaymentResponseAndroid SPR = new TicketPaymentResponseAndroid();
            int ServiceID = 1301;
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            int UserId = Convert.ToInt32(LoginedUser.UserId);
            string UserName = LoginedUser.UserName;
            string CenterID = LoginedUser.AccountID;
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            TicketPaymentResponseAndroid paymentResponse = new TicketPaymentResponseAndroid();
            string TransactionId = "";
            int NewRequestId = 0, DepositeId = 0, CheckStatusProviderServiceRequestID = 0;
            decimal TotalAmount = 0, Fees = 0, amount = 0, cBalance;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", 274, LoginedUser.AccountID);
            string invoiceDetails = string.Empty;
            if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, "Ar");
            }
            else
            {
                Denomination D = DB_Denomination.GetDenominationsDetailsCustom(ServiceID);
                if (D != null)
                {
                    DenominationServiceProvider DS = DB_DenominationServiceProvider.GetDenominationServiceProviderDetails(ServiceID);
                    try
                    {
                        //if (D.Inquirable && DB_ProviderServiceRequest.GetCountProviderServiceRequest(1, int.Parse(brn), 2, ServiceID, int.Parse(LoginedUser.UserId)) == 0)
                        //{
                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.RequestNotFound, 0, CI.Name);
                        //}

                        //else if (int.Parse(brn) != 0 && DB_ProviderServiceRequest.GetCountProviderServiceRequest(3, int.Parse(brn), 2, ServiceID, int.Parse(LoginedUser.UserId)) > 0)

                        //    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, "Ar");
                        //else
                        //{
                            cBalance = decimal.Parse(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString());
                            string ProviderResponse = DB_Log.GetLog(int.Parse(brn), ((int)LogTypeID.ClientResponseInquire));
                            LockTicketResponce lockTicketResponceDTO = new JavaScriptSerializer().Deserialize<LockTicketResponce>(ProviderResponse);
                            Fees = decimal.Parse(lockTicketResponceDTO.fees.ToString());
                            amount = decimal.Parse(lockTicketResponceDTO.originalAmount.ToString());
                            TotalAmount = amount + Fees;

                            if (TotalAmount <= cBalance)
                            {
                                ProviderServiceRequestID = DB_ProviderServiceRequest.AddProviderServiceRequest(3, 1, lockTicketResponceDTO.billingAccount, int.Parse(brn), D.ID, int.Parse(LoginedUser.UserId));

                                int valid_time = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnectionReplca"].ConnectionString,
                                                                                "valid_time_gap", lockTicketResponceDTO.billingAccount));

                                if (valid_time == 0)
                                {
                                    NewRequestId = DB_Request.AddRequest("0", Convert.ToInt32(LoginedUser.AccountID), ServiceID, float.Parse(amount.ToString()), lockTicketResponceDTO.billingAccount, LoginedUser.ChannelIdentifier);
                                    PurchaseTicketRequests inquirepurchaseTicketRequests = new PurchaseTicketRequests();
                                    PurchaseTicketRequest inquirePurchaseTicketRequest = new PurchaseTicketRequest();
                                    inquirePurchaseTicketRequest.billingAccount = lockTicketResponceDTO.billingAccount;
                                    inquirePurchaseTicketRequest.billNumber = lockTicketResponceDTO.billNumber;
                                    inquirePurchaseTicketRequest.epayBillRecId = lockTicketResponceDTO.epayBillRecId;
                                    inquirePurchaseTicketRequest.fees = lockTicketResponceDTO.fees;
                                    inquirePurchaseTicketRequest.originalAmount = lockTicketResponceDTO.originalAmount;
                                    inquirePurchaseTicketRequest.currency = "EGP";
                                    inquirePurchaseTicketRequest.BnkPmt = NewRequestId.ToString();
                                    List<string> TicketIds = new List<string>();
                                    List<TicketIDDescription> listTicketIDDescription = new List<TicketIDDescription>();
                                    List<string> SeatsDetails = new List<string>();
                                    StringBuilder stringBuilder = new StringBuilder();
                                    foreach (Models.Railway.Ticket ticket in lockTicketResponceDTO.tickets)
                                    {
                                        TicketIDDescription ticketIDDescription = new TicketIDDescription();
                                        TicketIds.Add(ticket.ticketid);
                                        ticketIDDescription.Key = ticket.ticketid;
                                        ticketIDDescription.value = Environment.NewLine + " رقم التذكرة " + Environment.NewLine + ticket.ticketid + Environment.NewLine + "الرقم القومي" + lockTicketResponceDTO.billingAccount + Environment.NewLine + "وقت المغادرة " + ticket.timeStart + Environment.NewLine + "تاريخ الوصول" + ticket.timeFinish + Environment.NewLine + "من محطة " + ticket.fromLocalizationMap.ar + Environment.NewLine + "الى محطة" + ticket.toLocalizationMap.ar + Environment.NewLine + " رقم القطار " + ticket.trainName + Environment.NewLine + " الدرجة " + ticket.coachclassLocalizationMap.ar + Environment.NewLine + "نوع الراكب  " + ticket.profileLocalizationMap.ar + Environment.NewLine + " عربة رقم " + ticket.coachName + Environment.NewLine + " مقعد رقم  " + ticket.seat.number + Environment.NewLine + "سعر التذكرة  " + (ticket.amount - ticket.agentCommission) + Environment.NewLine + "تكلفة الخدمة" + ticket.agentCommission + Environment.NewLine + "السعر الكلي " + ticket.amount;
                                        stringBuilder.Append(Environment.NewLine + " رقم التذكرة " + Environment.NewLine + ticket.ticketid + Environment.NewLine + "الرقم القومي" + lockTicketResponceDTO.billingAccount + Environment.NewLine + "وقت المغادرة " + ticket.timeStart + Environment.NewLine + "تاريخ الوصول" + ticket.timeFinish + Environment.NewLine + "من محطة " + ticket.fromLocalizationMap.ar + Environment.NewLine + "الى محطة" + ticket.toLocalizationMap.ar + Environment.NewLine + " رقم القطار " + ticket.trainName + Environment.NewLine + " الدرجة " + ticket.coachclassLocalizationMap.ar + Environment.NewLine + "نوع الراكب  " + ticket.profileLocalizationMap.ar + Environment.NewLine + " عربة رقم " + ticket.coachName + Environment.NewLine + " مقعد رقم  " + ticket.seat.number + Environment.NewLine + "سعر التذكرة  " + (ticket.amount - ticket.agentCommission) + Environment.NewLine + "تكلفة الخدمة" + ticket.agentCommission + Environment.NewLine + "السعر الكلي " + ticket.amount);
                                        listTicketIDDescription.Add(ticketIDDescription);
                                    }
                                    inquirePurchaseTicketRequest.tickets = TicketIds;
                                    inquirepurchaseTicketRequests.purchaseTicketRequest = inquirePurchaseTicketRequest;
                                    paymentResponse = PrchaseTicketResponse(inquirepurchaseTicketRequests, listTicketIDDescription);
                                    L = new Logging(JsonConvert.SerializeObject(paymentResponse), ProviderServiceRequestID, 4);
                                    L.Exeucte();
                                    if (paymentResponse.Code == "200")
                                    {
                                        //SPR.Description = stringBuilder.ToString();
                                        DB_ProviderServiceRequest.UpdateCallBackWEMagic(NewRequestId);
                                        DataSet ds = DB.ExecuteDataset(ConnectionString2, "SelectCallBackWE", NewRequestId);

                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, CI.Name);
                                        DB_Request.UpdateRequestStatus(2, NewRequestId);
                                        invoiceDetails = stringBuilder.ToString();
                                        var procFees = Fees;
                                        List<data> TicketsforReprint = new List<data>();
                                        foreach (PurchasedTicket ticketreprint in paymentResponse.Tickets)
                                        {
                                            data newticket = new data();
                                            newticket.key = ticketreprint.ticketId;
                                            newticket.value = ticketreprint.qrCode;
                                            TicketsforReprint.Add(newticket);
                                        }
                                        string TicketsforReprintstr = JsonConvert.SerializeObject(TicketsforReprint);

                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[RailWay_SendMagic]", lockTicketResponceDTO.billingAccount, amount, procFees, 1, UserId, lockTicketResponceDTO.billingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId, paymentResponse.TransactionId, invoiceDetails, DS.OldServiceId, TicketsforReprintstr));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, amount, decimal.Parse(paymentResponse.AddedMoney), 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, amount);
                                        commission.Exeucte();
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 2, UserId);
                                    }

                                    else if (paymentResponse.Code == "-300")
                                    {
                                        DB_ProviderServiceRequest.UpdateProviderServiceRequestStatus(ProviderServiceRequestID, 2, int.Parse(LoginedUser.UserId));
                                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.PendingTrx, 0, CI.Name);
                                        DepositeId = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "[WEMobile_send]", lockTicketResponceDTO.billingAccount, amount, Fees, 1, UserId, lockTicketResponceDTO.billingAccount, 0, paymentResponse.Message, ServiceID + "-" + NewRequestId));
                                        TransactionId = DBLayer.DB_Transaction.AddTransactions(Convert.ToInt32(LoginedUser.AccountID), TotalAmount, amount, Fees, 0, ServiceID.ToString(), DepositeId, "", false, NewRequestId).ToString();
                                        DB_Request.UpdateRequestStatus(4, NewRequestId);
                                        DB_Request.UpdateRequest(TransactionId, NewRequestId, "", 4, UserId);
                                        Commission commission = new Commission(int.Parse(TransactionId), int.Parse(LoginedUser.AccountID), D.ID, amount);
                                        commission.Exeucte();
                                    }
                                    else
                                    {
                                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                                        DtMsg = DB_MessageMapping.GetMessage(0, DS.ServiceProviderID, CI.Name);
                                    }
                                }
                                else
                                {
                                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InvalidInterval, 0, "ar");
                                    DtMsg.Rows[0][1] = DB_MessageMapping.ReplaceMessage(DtMsg.Rows[0][1].ToString(), D.MinValue, D.MaxValue, D.Interval);
                                    SPR.Invoice_num = "-1";
                                    SPR.BalanceNow = cBalance.ToString();
                                    SPR.AddedTime = DateTime.Now.ToString();
                                }
                            }
                            else
                            {
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InsufficientBalance, 0, "Ar");
                            }
                        //}
                    }
                    catch (SqlException sqlex)
                    {
                        if (sqlex.Message.Contains(""))
                        {
                            if (sqlex.Message.Contains("Cannot insert duplicate key"))

                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedTrx, 0, "Ar");
                            else
                                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, "Ar");


                        }
                        DB_Request.UpdateRequestStatus(3, NewRequestId);
                    }
                }
                else
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.ServiceUnavailable, 0, "Ar");
            }
            SPR.AddedMoney = Fees.ToString();
            SPR.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();
            SPR.Invoice_num = DepositeId.ToString();
            SPR.TotalWithAddedMoney = TotalAmount.ToString();
            SPR.Total_Amount = amount.ToString();
            SPR.BillingAccount = paymentResponse.BillingAccount;
            SPR.ProviderTransactionID = paymentResponse.ProviderTransactionID;
            SPR.TransactionId = paymentResponse.TransactionId;
            SPR.AddedTime = DateTime.Now.ToString();
            SPR.ProviderFooter = "powered by ekhales";
            SPR.Message = !string.IsNullOrEmpty(paymentResponse.Message) ? paymentResponse.Message : DtMsg.Rows[0][1].ToString();
            SPR.Code = !string.IsNullOrEmpty(paymentResponse.Code) ? paymentResponse.Code : DtMsg.Rows[0][0].ToString();
            SPR.Tickets = paymentResponse.Tickets;
            if (ProviderServiceRequestID != 0)
            {
                //Logging Client Response
                L = new Logging(JsonConvert.SerializeObject(SPR), ProviderServiceRequestID, 2);
                L.Exeucte();
            }
            return SPR;
        }
        private TicketPaymentResponseAndroid PrchaseTicketResponse(PurchaseTicketRequests purchaseTicketRequests, List<TicketIDDescription> list)
        {
            string baseAddress;
            TicketPaymentResponseAndroid payRes = new TicketPaymentResponseAndroid();
            string responseSerivce = "";
            try
            {
                baseAddress = @"http://localhost:8200/api/Railway/Purchaseticket";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 180000;
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(purchaseTicketRequests).ToString();
                    streamWriter.Write(json);
                }
                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseSerivce = streamReader.ReadToEnd();
                    PurchaseTicketResponses response = new JavaScriptSerializer().Deserialize<PurchaseTicketResponses>(responseSerivce);
                    if (response?.purchaseTicketResponse?.responseCode == "0" && response?.purchaseTicketResponse?.responseMessage.ToLower() == "success")////o["success"].ToString() == "true"
                    {
                        List<PurchasedTicket> Tickets = new List<PurchasedTicket>();
                        foreach (Models.Railway.PurchaseTicket.Ticket ticket in response.purchaseTicketResponse.tickets)
                        {
                            PurchasedTicket prchasedTicket = new PurchasedTicket();
                            prchasedTicket.qrCode = ticket.qrCode;
                            prchasedTicket.ticketId = ticket.ticketId + Environment.NewLine + "المسافر الرئيسي هو صاحب الرقم القومي المسجل في الايصال وفي حالة الرغبة " + Environment.NewLine + "في الغاء التذكرة يرجي التوجه الي محطة القطار" + Environment.NewLine + "عندالبطء في الشبكات قد يستغرق العملية 24 ساعة";
                            prchasedTicket.description = list.Where(x => x.Key == ticket.ticketId).Select(x => x.value).FirstOrDefault();
                            Tickets.Add(prchasedTicket);
                        }
                        payRes = new TicketPaymentResponseAndroid()
                        {
                            AddedMoney = purchaseTicketRequests.purchaseTicketRequest.fees.ToString(),
                            BillingAccount = purchaseTicketRequests.purchaseTicketRequest.billingAccount,
                            Code = "200",
                            Tickets = Tickets,
                            Message = "عملية ناجحة",
                            ProviderTransactionID = response.purchaseTicketResponse.epaytrxNumber,
                            TotalWithAddedMoney = purchaseTicketRequests.purchaseTicketRequest.originalAmount.ToString() + purchaseTicketRequests.purchaseTicketRequest.fees.ToString(),
                            Total_Amount = purchaseTicketRequests.purchaseTicketRequest.originalAmount.ToString() + purchaseTicketRequests.purchaseTicketRequest.fees.ToString(),
                            TransactionId = response.purchaseTicketResponse.epaytrxNumber
                        };
                    }
                    else
                    {
                        payRes = new TicketPaymentResponseAndroid()
                        {

                            AddedMoney = purchaseTicketRequests.purchaseTicketRequest.fees.ToString(),
                            BillingAccount = purchaseTicketRequests.purchaseTicketRequest.billingAccount,
                            Code = "-1",
                            Description = "عملية فاشلة",
                            Message = "عملية فاشلة",
                        };
                    }
                }

            }
            catch (System.Exception ex)
            {
                responseSerivce = ex.Message;
                payRes = new TicketPaymentResponseAndroid()
                {
                    AddedMoney = purchaseTicketRequests.purchaseTicketRequest.fees.ToString(),
                    BillingAccount = purchaseTicketRequests.purchaseTicketRequest.billingAccount,
                    Code = "-1",
                    Description = "عملية فاشلة",
                    Message = "عملية فاشلة",
                };
            }
            return payRes;
        }

    }
}