using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models.Railway.PurchaseTicket
{
    public class PurchaseTicketResponse
    {
        public string correlationId { get; set; }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string epaytrxNumber { get; set; }
        public List<Ticket> tickets { get; set; }
        public string signature { get; set; }
    }

    public class PurchaseTicketResponses
    {
        public PurchaseTicketResponse purchaseTicketResponse { get; set; }
    }

    public class Ticket
    {
        public string ticketId { get; set; }
        public string qrCode { get; set; }
    }
}