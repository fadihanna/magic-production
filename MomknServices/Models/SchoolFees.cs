
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class SchoolFeesModel
    {
        //public string UserName { get; set; }
        //public string Password="" ;
        //public string CenterID { get; set; }
        public string StudentId { get; set; }
        public string FeesType { get; set; }
        public string Language = "ar";
    }


    public class SchoolFeesInquiryModel
    {
        public string Code;
        public string Message;
        public List<Fees> Fees;
        public string AddedTime;
        public string InquiryId;
    }

    public class Fees 
    {
        public string BillTypeCode;
        public string CompanyName;
        public string DateTime;
        public string FeesType;
        public string SchoolName;
        public string StudentId;
        public string StudentName;
        public string TotalAmount;
    
    }

    public class SchoolFeesReqPaymentModel
    {
        //public string UserName { get; set; }
        //public string Password = "";
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string StudentId { get; set; }
        public string BillTypeCode { get; set; }
        public string TotalPaymentAmount { get; set; }
        public string inquiryId { get; set; }
        public string HostTransactionId = "0";
    }

    public class SchoolFeesRespPaymentModel 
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
        public TransactionInformation Details { get; set; }
    }
    public class TransactionInformation {
        public string CompanyName;
        public string FeesType;
        public string SchoolName;
        public string StudentName;
    }
}