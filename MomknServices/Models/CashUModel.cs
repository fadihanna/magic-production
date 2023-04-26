
using System.Collections.Generic;


namespace MomknServices.Models
{


    public class CashUModel
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string DenominationID { get; set; }
        public string Language = "ar";
        //public string Quantity { get; set; }
        public string HostTransactionId = "0";


    }
    public class CashUCancelModel
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string InvoiceNum { get; set; }
        public string Language = "ar";
        public string Serial { get; set; }
        public string PaymentHostTransactionId { get; set; }
    }
    public class CashUAmount
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string EGPPrice { get; set; }


    }
    public class CashU
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string CenterID { get; set; }
        public string UserId { get; set; }
        public List<CashUCoupon> Coupons { get; set; }
        public string ProviderOrderId { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string Fees { get; set; }
        public string InvoiceNum { get; set; }
        public string AmountEGP { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }

    }

    public class CashUCoupon
    {
        public string CardNumber { get; set; }
        private string creationDate;
        public string CreationDate
        {
            get { return creationDate; }
            set { creationDate = value; }
        }
        public string DenominationValue { get; set; }
        private string expirationDate;
        public string ExpirationDate
        {
            get { return expirationDate; }
            set { expirationDate = value; }
        }
        public string Serial { get; set; }

    }

    public class CashUCancel
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        public string CenterID { get; set; }
    }

    public class CashUPackage
    {


        private string denominationId;
        public string DenominationId
        {
            get { return denominationId; }
            set { denominationId = value; }
        }


        private string denominationValue;
        public string DenominationValue
        {
            get { return denominationValue; }
            set { denominationValue = value; }
        }


    }

    public class CashUPackageList
    {


        public CashUPackageList()
        {
            CashUPackage = new List<CashUPackage>();
        }

        public List<CashUPackage> CashUPackage { get; set; }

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

    public class CashUTopUpInqModel
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }

        public string Language = "ar";
        public string Amount { get; set; }
        public string AccountId { get; set; }
    }

    public class CashUTopUpModel
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string RequestId { get; set; }
        public string Language = "ar";
        public string HostTransactionId = "0";
    }


    public class CashUTopUpAccountInfo
    {
        public string CenterID { get; set; }
        public string UserId { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string AmountEGP { get; set; }
        public string AmountUSD { get; set; }
        public string HolderName { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string RequestIdInquiry { get; set; }
    }



    public class CashUTopUpPayment
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string CenterID { get; set; }
        public string UserId { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string InvoiceNum { get; set; }
        public string AmountEGP { get; set; }
        public string AmountUSD { get; set; }
        public string HolderName { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
    }

}
