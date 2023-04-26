using System;
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class Vouchers
    {
    }
    public class VoucherReq
    {
        public string Language = "ar";
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public int Page { get; set; }
        public int CountPage { get; set; }

        public int TransactionId { get; set; }

        public DateTime From { get; set; }
        public DateTime To { get; set; }

    }
    public class VoucherList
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


        private int totalCount;
        public int TotalCount
        {
            get { return totalCount; }
            set { totalCount = value; }
        }



        public VoucherList()
        {
            VoucherDetails = new List<VoucherDetail>();
        }
        public List<VoucherDetail> VoucherDetails { get; set; }





    }


    public class VoucherDetail
    {


        private string rowNumber;
        public string RowNumber
        {
            get { return rowNumber; }
            set { rowNumber = value; }
        }


        private string serviceName;
        public string ServiceName
        {
            get { return serviceName; }
            set { serviceName = value; }
        }

        private string transactionId;
        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }


        private string voucherNumber;
        public string VoucherNumber
        {
            get { return voucherNumber; }
            set { voucherNumber = value; }
        }


        private string voucherSerial;
        public string VoucherSerial
        {
            get { return voucherSerial; }
            set { voucherSerial = value; }
        }

        private string chargeMethod;
        public string ChargeMethod
        {
            get { return chargeMethod; }
            set { chargeMethod = value; }
        }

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

        private string serviceId;
        public string ServiceId
        {
            get { return serviceId; }
            set { serviceId = value; }
        }


        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }



        private string customerName;
        public string CustomerName
        {
            get { return customerName; }
            set { customerName = value; }
        }

        private string productName;
        public string ProductName
        {
            get { return productName; }
            set { productName = value; }
        }


        private string billDetails;
        public string BillDetails
        {
            get { return billDetails; }
            set { billDetails = value; }
        }



        private string customerData;
        public string CustomerData
        {
            get { return customerData; }
            set { customerData = value; }
        }

        private string expirationDate;
        public string ExpirationDate
        {
            get { return expirationDate; }
            set { expirationDate = value; }
        }

        private string totalAmount;
        public string TotalAmount
        {
            get { return totalAmount; }
            set { totalAmount = value; }
        }
       

    }
}