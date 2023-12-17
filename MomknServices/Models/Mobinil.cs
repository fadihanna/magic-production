

namespace MomknServices.Models
{
    public class Mobinil
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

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

        private string customer_Code;
        public string Customer_Code
        {
            get { return customer_Code; }
            set { customer_Code = value; }
        }

        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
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

        private string mobile;
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        private string request_id;
        public string Request_id
        {
            get { return request_id; }
            set { request_id = value; }
        }

        private string invoice_num;
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string userId;
        public string UserId
        {
            get { return userId; }
            set { userId = value; }
        }


        private string centerID;
        public string CenterID
        {
            get { return centerID; }
            set { centerID = value; }
        }

        private string TotalWithAddedMoney;
        public string totalWithAddedMoney
        {
            get { return TotalWithAddedMoney; }
            set { TotalWithAddedMoney = value; }
        }

        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }


        private string balanceNow;
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

        private string servId;
        public string ServId
        {
            get { return servId; }
            set { servId = value; }
        }

        private string servName;
        public string ServName
        {
            get { return servName; }
            set { servName = value; }
        }


    }
    public class OrangeInquiryOutputDTO
    {
        public string statusCode { get; set; }
        public string statusDescription { get; set; }
        public string pgId { get; set; }
        public string totalDueAmount { get; set; }
        public string releaseAmount { get; set; }

    }
    public class OrangePaymentOutputDTO
    {
        public string statusCode { get; set; }
        public string statusDescription { get; set; }
        public string pgId { get; set; }
        public string requestedAmount { get; set; }
        public string creditedAmount { get; set; }
        public string debitedAmount { get; set; }
    }
    class PaymentOrangeMobile
    {

        public string requestId { get; set; }

        public string billingAccount { get; set; }

        public double amount { get; set; }


        public bool isCompany { get; set; }
    }

    public class MomkenOrangeTopupResponseDTO
    {
        public int code { get; set; }
        public string message { get; set; }
        public string providerResponse { get; set; }
        public string requestID { get; set; }
        public string providerTransactionID { get; set; }
        public int providerID { get; set; }
    }
    public class OrangeInqReq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";


        public string Number { get; set; }
    }

    public class OrangePayReq
    {
        public string Language = "ar";
        public string Number { get; set; }
        public string TotalAmount { get; set; }
        public string HostTransactionId = "0";

    }
}