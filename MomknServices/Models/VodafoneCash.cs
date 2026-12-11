

using System.Collections.Generic;

namespace MomknServices.Models
{
    public class VodafoneCashResponse
    {
        public VodafoneCashResponse()
        {
            Data = new List<data>();
        }
        public int Code { get; set; } = 200;
        public string Message { get; set; }
        public string ProviderTransactionId { get; set; }
        public int Brn { get; set; }
        public List<data> Data { get; set; }


    }
    public class VodafoneCashConfirmResponse
    {
        public string ServiceName { get; set; }
        private int code = 200;
        public int Code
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

        private string providerTransactionId;
        public string ProviderTransactionId
        {
            get { return providerTransactionId; }
            set { providerTransactionId = value; }
        }

   

        public int TransactionId { get; set; }

        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string total_Amount;
        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }

        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

    }
    public class VodafoneCashRequest
    {
        public VodafoneCashRequest()
        {
            Data = new List<data>();
        }
        public int Brn { get; set; }
        public string Mobile { get; set; }
        public decimal Amount { get; set; }
        public string Language { get; set; }  = "ar";
        public string HostTransactionId { get; set; } = "0";
        public List<data> Data { get; set; }
    }

    public class VodafoneCashLogin
    {

        public string username { get; set; }
        public string password { get; set; }
    }

    public class VodafoneCashIn
    {
        public int requestId { get; set; }
        public string mobile { get; set; }
        public decimal amount { get; set; }
        public string agentmsisdn { get; set; }
        public string pin { get; set; }
    }
    public class OrangeCashRequest
    {
        public string requestId { get; set; }
        public string billerTypeCode { get; set; }
        public string billingAccount { get; set; }
        public decimal Amount { get; set; }
        public int Brn { get; set; }
        public string Language { get; set; } = "ar";
        public string HostTransactionId { get; set; } = "0";
    }
    public class OrangeCashPaymentRequest
    {
        public string billingAccount { get; set; }
        public string requestId { get; set; }
        public string billTypeCode { get; set; }
        public string posSerial { get; set; }
        public string Amount { get; set; }
        public string paymentId { get; set; }
        public string FCRN { get; set; }// FCRN
        public string BNKPTN { get; set; }// BNKPTN
        public string notifyMobile { get; set; }

    }
}