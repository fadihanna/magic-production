using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models.Railway.InquirePurchaseTicketDTO
{
    public class InquirePurchaseTicketResponse
    {
        public string correlationId { get; set; }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string epaytrxNumber { get; set; }
        public List<Ticket> tickets { get; set; }
        public string signature { get; set; }
    }

    public class InquirePurchaseTicketResponses
    {
        public InquirePurchaseTicketResponse InquirePurchaseTicketResponse { get; set; }
    }

    public class Ticket
    {
        public string ticketId { get; set; }
        public string qrCode { get; set; }
    }
    public class InquirePurchaseTicketRequest
    {
        public string senderId { get; set; }
        public string bankId { get; set; }
        public string billingAccount { get; set; }
        public string billNumber { get; set; }
        public string epayBillRecId { get; set; }
        public string signature { get; set; }
    }

    public class InquirePurchaseTicketRequests
    {
        public InquirePurchaseTicketRequest InquirePurchaseTicketRequest { get; set; }
    }

}