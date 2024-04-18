using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models.Railway.LockTicketRequestDTO
{
    public class LockTicketRequest
    {
        public string senderId { get; set; }
        public string bankId { get; set; }
        public string billingAccount { get; set; }
        public List<Ticket> tickets { get; set; }
        public string signature { get; set; }
    }

    public class LockTicketRequestDTO
    {
        public LockTicketRequest lockTicketRequest { get; set; }
    }

    public class Ticket
    {
        public int noOfSeats { get; set; }
        public string coachClass { get; set; }
        public string trainWorkOrderId { get; set; }
        public List<string> tripPoints { get; set; }
    }
}