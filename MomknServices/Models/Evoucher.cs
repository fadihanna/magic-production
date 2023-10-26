
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class Evoucher
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        private string message="";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }



        private string voucher_num = "";
        public string Voucher_num
        {
            get { return voucher_num; }
            set { voucher_num = value; }
        }

        private string serial = "";
        public string Serial
        {
            get { return serial; }
            set { serial = value; }
        }


        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string mobile = "";
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        public string val = "";
        public string Value
        {
            get { return val; }
            set { val = value; }
        }

        public string serv_name = "";
        public string Service_name
        {
            get { return serv_name; }
            set { serv_name = value; }
        }

        private string invoice_num = "";
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }


        private string TotalWithAddedMoney = "";
        public string totalWithAddedMoney
        {
            get { return TotalWithAddedMoney; }
            set { TotalWithAddedMoney = value; }
        }

        private string addedTime = "";
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string balanceNow = "";
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }
        private string serviceId = "";
        public string ServiceId
        {
            get { return serviceId; }
            set { serviceId = value; }
        }
        private string amount = "";
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        private string addedMoney = "";
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string expirationDate = "";
        public string ExpirationDate
        {
            get { return expirationDate; }
            set { expirationDate = value; }
        }

        private string productName = "";
        public string ProductName
        {
            get { return productName; }
            set { productName = value; }
        }
        private string customerName = "";
        public string CustomerName
        {
            get { return customerName; }
            set { customerName = value; }
        }
        private string providerTransactionId = "";
        public string ProviderTransactionId
        {
            get { return providerTransactionId; }
            set { providerTransactionId = value; }
        }
    }

    public class EvoucherList
    {

        private string message;
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }





        public EvoucherList()
        {
            Evouchers = new List<Evoucher>();
        }
        public List<Evoucher> Evouchers { get; set; }





    }

    public class EvoucherDetail
    {


       



        private string voucher_num = "";
        public string Voucher_num
        {
            get { return voucher_num; }
            set { voucher_num = value; }
        }

        private string serial = "";
        public string Serial
        {
            get { return serial; }
            set { serial = value; }
        }


        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }


        private string providerTransactionId = "";
        public string ProviderTransactionId
        {
            get { return providerTransactionId; }
            set { providerTransactionId = value; }
        }


        private string providerId = "";
        public string ProviderId
        {
            get { return providerId; }
            set { providerId = value; }
        }


        private string reponseMessage = "";
        public string ReponseMessage
        {
            get { return reponseMessage; }
            set { reponseMessage = value; }
        }

        private string message = "";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

      

    }

    public class VoucherData
    {
        public string pin { get; set; }
        public string serial { get; set; }
        public string transactionId { get; set; }
        public string providerTransactionID { get; set; }

    }

    public class VoucherRes
    {
        private string message = "";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        public string serv_name = "";
        public string Service_name
        {
            get { return serv_name; }
            set { serv_name = value; }
        }


        public string val = "";
        public string Value
        {
            get { return val; }
            set { val = value; }
        }

        private string error = "";
        public string Error
        {
            get { return error; }
            set { error = value; }
        }

      

        private string TotalWithAddedMoney = "";
        public string totalWithAddedMoney
        {
            get { return TotalWithAddedMoney; }
            set { TotalWithAddedMoney = value; }
        }

        private string addedTime = "";
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string balanceNow = "";
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

        private string mobile = "";
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        public string transactionId { get; set; }
        public List<VoucherData> Vouchers { get; set; }

    }

}