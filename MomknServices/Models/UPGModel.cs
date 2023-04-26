
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class UPGModel
    {

       
    }


    public class QRGeneratorReq
    {

        //private string userName;
        //public string UserName
        //{
        //    get { return userName; }
        //    set { userName = value; }
        //}

        //private string password;
        //public string Password
        //{
        //    get { return password; }
        //    set { password = value; }
        //}

        //private string centerID;
        //public string CenterID
        //{
        //    get { return centerID; }
        //    set { centerID = value; }
        //}
        public string Language = "ar";

        private int amountTrxn;
        public int AmountTrxn
        {
            get { return amountTrxn; }
            set { amountTrxn = value; }
        }

        private int systemReference;
        public int SystemReference
        {
            get { return systemReference; }
            set { systemReference = value; }
        }

      

        private string validity;
        public string Validity
        {
            get { return validity; }
            set { validity = value; }
        }

        private string consumerMobileNumber;
        public string ConsumerMobileNumber
        {
            get { return consumerMobileNumber; }
            set { consumerMobileNumber = value; }
        }

    }
    public class QRGeneratorRes
    {

        private string code = "";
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



        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string iSOQR;
        public string ISOQR
        {

            get { return iSOQR; }
            set { iSOQR = value; }
        }



      


        private string merchantReference;
        public string MerchantReference
        {

            get { return merchantReference; }
            set { merchantReference = value; }
        }

    }

    public class PayR2PReqReq
    {

        public string ChannelId = "";
        //private string userName;
        //public string UserName
        //{
        //    get { return userName; }
        //    set { userName = value; }
        //}

        //private string password;
        //public string Password
        //{
        //    get { return password; }
        //    set { password = value; }
        //}

        //private string centerID;
        //public string CenterID
        //{
        //    get { return centerID; }
        //    set { centerID = value; }
        //}


        private int amountTrxn;
        public int AmountTrxn
        {
            get { return amountTrxn; }
            set { amountTrxn = value; }
        }

     
        private string validity;
        public string Validity
        {
            get { return validity; }
            set { validity = value; }
        }

        private string consumerMobileNumber;
        public string ConsumerMobileNumber
        {
            get { return consumerMobileNumber; }
            set { consumerMobileNumber = value; }
        }

        private int uPGLogId;
        public int UPGLogId
        {
            get { return uPGLogId; }
            set { uPGLogId = value; }
        }


    }


    public class CheckPaymentStatusReq
    {
        public string ChannelId = "";
        //private string userName;
        //public string UserName
        //{
        //    get { return userName; }
        //    set { userName = value; }
        //}

        //private string password;
        //public string Password
        //{
        //    get { return password; }
        //    set { password = value; }
        //}

        //private string centerID;
        //public string CenterID
        //{
        //    get { return centerID; }
        //    set { centerID = value; }
        //}


        private string merchantReference;
        public string MerchantReference
        {

            get { return merchantReference; }
            set { merchantReference = value; }
        }

    
    }

    public class CheckPaymentStatusRes {
        private string code = "";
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

        private bool isPaid;
        public bool IsPaid
        {

            get { return isPaid; }
            set { isPaid = value; }
        }

        private string centerId;
        public string CenterId
        {

            get { return centerId; }
            set { centerId = value; }
        }

        private string payer;
        public string Payer
        {

            get { return payer; }
            set { payer = value; }
        }

        private string payerName;
        public string PayerName
        {

            get { return payerName; }
            set { payerName = value; }
        }

        private string amountTrxn;
        public string AmountTrxn
        {

            get { return amountTrxn; }
            set { amountTrxn = value; }
        }

        private string trxnDate;
        public string TrxnDate
        {

            get { return trxnDate; }
            set { trxnDate = value; }
        }

        private string merchantReference;
        public string MerchantReference
        {

            get { return merchantReference; }
            set { merchantReference = value; }
        }

        private string invoiceID;
        public string InvoiceID
        {

            get { return invoiceID; }
            set { invoiceID = value; }
        }

        private int systemReference;
        public int SystemReference
        {

            get { return systemReference; }
            set { systemReference = value; }
        }

        private string balance;
        public string Balance
        {

            get { return balance; }
            set { balance = value; }
        }

        private string addedMoney;
        public string AddedMoney
        {

            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string totalWithAddedMoney;
        public string TotalWithAddedMoney
        {

            get { return totalWithAddedMoney; }
            set { totalWithAddedMoney = value; }
        }

        private string addedTime;
        public string AddedTime
        {

            get { return addedTime; }
            set { addedTime = value; }
        }


    }


    public class RefundTrxnReq
    {
        public string ChannelId = "";
        //private string userName;
        //public string UserName
        //{
        //    get { return userName; }
        //    set { userName = value; }
        //}

        //private string password;
        //public string Password
        //{
        //    get { return password; }
        //    set { password = value; }
        //}

        //private string centerID;
        //public string CenterID
        //{
        //    get { return centerID; }
        //    set { centerID = value; }
        //}

        private string merchantReference;
        public string MerchantReference
        {

            get { return merchantReference; }
            set { merchantReference = value; }
        }

        private string amountTrxn;
        public string AmountTrxn
        {
            get { return amountTrxn; }
            set { amountTrxn = value; }
        }

        private int refundReasonId;

        public int RefundReasonId
        {
            get { return refundReasonId; }
            set { refundReasonId = value; }
        }

    }

    public class NotCheckedTrxn
    {
        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string merchantReference;
        public string MerchantReference
        {
            get { return merchantReference; }
            set { merchantReference = value; }
        }

        private string mobile;
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

    }

    public class NotCheckedTrxnList
    {
        public NotCheckedTrxnList()
        {
            trxnList = new List<NotCheckedTrxn>();
        }

        public List<NotCheckedTrxn> trxnList { get; set; }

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
    public class NotCheckedTransactionsReq
    {
        public string ChannelId = "";
        //private string userName;
        //public string UserName
        //{
        //    get { return userName; }
        //    set { userName = value; }
        //}

        //private string password;
        //public string Password
        //{
        //    get { return password; }
        //    set { password = value; }
        //}

        //private string centerID;
        //public string CenterID
        //{
        //    get { return centerID; }
        //    set { centerID = value; }
        //}

        private string toDate;
        public string ToDate
        {
            get { return toDate; }
            set { toDate = value; }
        }

        private string fromDate;
        public string FromDate
        {
            get { return fromDate; }
            set { fromDate = value; }
        }
 
    }


   

}
