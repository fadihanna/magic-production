
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class ValUModel 
    {
        
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string MobileNumber { get; set; }
        public string SSN { get; set; }
        public string PassportNumber { get; set; }
        public string CustomerId { get; set; }
    
    
    }
    public class ValUInquiryModel
    {
        public List<purchase> purchases;
        public string TotalPayableAmount;
        public string Code;
        public string Message;
    }


    public class purchase
    {
        public string AmountPayable;
        public string PaymentDueDate;
        public string PurchaseCode;
        public string PurchaseId;

    }

    public class ValUPayModel 
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string AddedMoney { get; set; }
            public string TotalAmount { get; set; }
            public string AddedTime { get; set; }
            public string BalanceNow { get; set; }
            public string InvoiceNum { get; set; }
            public string Code { get; set; }
            public string Message { get; set; }
            public string CenterID { get; set; }
            public string UserId { get; set; }
            
    }
}