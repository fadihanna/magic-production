
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class ITunesModel
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string productCode { get; set; }
        public string HostTransactionId ="0";

        
    }
    public class ITunesCancelModel
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        //public string productCode { get; set; }
        //public string Source { get; set; }
        public string Language = "ar";
        public string InvoiceNum { get; set; }
        public string PaymentHostTransactionId { get; set; }
    }

    public class ITunesPayment 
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
        public string AmountUAE { get; set; }
        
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

    public class Package
    {


        private string package_name;
        public string Package_Name
        {
            get { return package_name; }
            set { package_name = value; }
        }


        private string productCode;
        public string ProductCode
        {
            get { return productCode; }
            set { productCode = value; }
        }
         private string eGPPrice;
         public string EGPPrice
        {
            get { return eGPPrice; }
            set { eGPPrice = value; }
        }

        
    }
    public class PackageList
    {


        public PackageList()
        {
            Packages = new List<Package>();
        }

        public List<Package> Packages { get; set; }

        private string code;

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message;

        public string Message
        {
            get { return message; }
            set { message = value; }
        }


    }


    public class ITunesCancelPayment {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string ProviderTransactionId { get; set; }

        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        public string CenterID { get; set; }
    }
}