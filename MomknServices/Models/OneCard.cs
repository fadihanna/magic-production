using System;
using System.Collections.Generic;
using System.Linq;


namespace MomknServices.Models
{
    public class PaymentRes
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
        public string Serial
        {
            get { return customer_Code; }
            set { customer_Code = value; }
        }


        private string secret;
        public string Secret
        {
            get { return secret; }
            set { secret = value; }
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

    }


    public class PaymentReq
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
        private string namePerson;
        public string NamePerson
        {
            get { return namePerson; }
            set { namePerson = value; }
        }


        private string mobileNumber;
        public string MobileNumber
        {
            get { return mobileNumber; }
            set { mobileNumber = value; }
        }

        private string requestId;
        public string RequestId
        {
            get { return requestId; }
            set { requestId = value; }
        }
        public string HostTransactionId="0";
     

    }

    public class Product
    {
        public string available { get; set; }
        public string merchantNameAr { get; set; }
        public string merchantNameEn { get; set; }
        public string nameAr { get; set; }
        public string nameEn { get; set; }
        public string posCurrency { get; set; }
        public string posPrice { get; set; }
        public string productCode { get; set; }
        public string productCurrency { get; set; }
        public string productPrice { get; set; }
        public string addedMoney { get; set; }
        public string totalWithAddedMoney { get; set; }

    }

    public class ProductReq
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


        private string productCode;
        public string ProductCode
        {
            get { return productCode; }
            set { productCode = value; }
        }

        public string Language = "ar";



    }


    public class ProductRes
    {


        public ProductRes()
        {
            products_all = new List<Product>();
        }

        public List<Product> products_all { get; set; }

        private string requestId;
        public string RequestId
        {
            get { return requestId; }
            set { requestId = value; }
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



    }


    public class ProductCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string CategoryNameAr { get; set; }


    }


    public class ProductCategoryRes
    {


        public ProductCategoryRes()
        {
            products_all = new List<ProductCategory>();
        }

        public List<ProductCategory> products_all { get; set; }

        private string requestId;
        public string RequestId
        {
            get { return requestId; }
            set { requestId = value; }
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



    }


    public class ProductCategoryReq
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


        private int categoryID;
        public int CategoryID
        {
            get { return categoryID; }
            set { categoryID = value; }
        }
        public string Language = "ar";




    }
}
