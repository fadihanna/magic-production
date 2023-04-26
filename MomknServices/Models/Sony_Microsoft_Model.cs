

namespace MomknServices.Models
{
    public class Sony_Microsoft_Model
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string productCode { get; set; }
        public string HostTransactionId = "0";
    }

    public class Sony_Microsoft_Res
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string CenterID { get; set; }
        public string Pin { get; set; }
        public string AmountEGP { get; set; }
        
        public string ReceiptLines { get; set; }
        public string Serial { get; set; }
        public string ProviderTransactionId { get; set; }

        public string ValidTo { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        public string InvoiceNum { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        
    }



    
}