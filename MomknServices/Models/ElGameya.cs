using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class ElGameya
    {
    }
    public class ElGameyaReq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Amount { get; set; }
        public string  Mobile { get; set; }
        public string HostTransactionId = "0";
        public string Language = "ar";


    }

    public class ElGameyaInquiryRes
    {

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


        private string mobile;
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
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


    }

    public class ElGameyaInquiryReq
    {

        public string BillingAccount { get; set; }
        public string Language = "ar";


    }

    class PaymentElGameya
    {

        //public string requestId { get; set; }
        public int requestID { get; set; }
        public string mobileNumber { get; set; }

        public double amount { get; set; }


    }


}