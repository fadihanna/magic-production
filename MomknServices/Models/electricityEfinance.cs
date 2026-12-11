
using System.Collections.Generic;


namespace MomknServices.Models
{

    public class electricityEfinance
    {

        private string account_number;

        public string Account_number
        {
            get { return account_number; }
            set { account_number = value; }
        }

        private string accountName;

        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }


        private string address;

        public string Address
        {
            get { return address; }
            set { address = value; }
        }


        private string due_Date;

        public string Due_Date
        {
            get { return due_Date; }
            set { due_Date = value; }
        }


        private string bill_Number;

        public string Bill_Number
        {
            get { return bill_Number; }
            set { bill_Number = value; }
        }

        private string bills_Count;

        public string Bills_Count
        {
            get { return bills_Count; }
            set { bills_Count = value; }
        }

        private string ePay_Bill_Record_ID;

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }

        private string bill_Number_val;

        public string Bill_Number_val
        {
            get { return bill_Number_val; }
            set { bill_Number_val = value; }
        }


        private string default_Amount;

        public string Default_Amount
        {
            get { return default_Amount; }
            set { default_Amount = value; }
        }


        private string eFinance_Fees;

        public string EFinance_Fees
        {
            get { return eFinance_Fees; }
            set { eFinance_Fees = value; }
        }


        private string request_id_inquiry;

        public string Request_id_inquiry
        {
            get { return request_id_inquiry; }
            set { request_id_inquiry = value; }
        }


        private string ref_Info;

        public string Ref_Info
        {
            get { return ref_Info; }
            set { ref_Info = value; }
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



        private string request_id;

        public string Request_id_payment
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

        private string BillingAccount;

        public string billingAccount
        {
            get { return BillingAccount; }
            set { BillingAccount = value; }
        }




        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        public List<paymentAmounts> Invoices { get; set; }

    }

    public class ElectricityCardEfinanceFees
    {



        private string ePay_Bill_Record_ID;

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }




        private string default_Amount = "0";

        public string Default_Amount
        {
            get { return default_Amount; }
            set { default_Amount = value; }
        }


        private string eFinance_Fees = "0";

        public string EFinance_Fees
        {
            get { return eFinance_Fees; }
            set { eFinance_Fees = value; }
        }


        private string request_id_inquiry = "0";

        public string Request_id_inquiry
        {
            get { return request_id_inquiry; }
            set { request_id_inquiry = value; }
        }

        private string mobile;

        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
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



        private string amount = "0";

        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        private string addedMoney = "0";

        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string total_Amount = "0";

        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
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

        private string TotalWithAddedMoney = "0";

        public string totalWithAddedMoney
        {
            get { return TotalWithAddedMoney; }
            set { TotalWithAddedMoney = value; }
        }




        private string balanceNow = "0";
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

        private string totalDeducts = "0";
        public string TotalDeducts
        {
            get { return totalDeducts; }
            set { totalDeducts = value; }
        }

        private string cardamount = "0";
        public string CardAmount
        {
            get { return cardamount; }
            set { cardamount = value; }
        }


        public List<paymentCardAmounts> Invoices { get; set; }


    }

    public class ElectricityCardEfinance
    {
        private string addedMoney = "0";

        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }

        private string asyncRequestId;
        public string AsyncRequestId
        {
            get { return asyncRequestId; }
            set { asyncRequestId = value; }
        }

        public string maxAmount { get; set; }
        private string test;

        public string Test
        {
            get { return test; }
            set { test = value; }
        }

        private string account_number;

        public string Account_number
        {
            get { return account_number; }
            set { account_number = value; }
        }

        public string Description { get; set; }


        private string accountName;

        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }

        private string bill_Number;

        public string Bill_Number
        {
            get { return bill_Number; }
            set { bill_Number = value; }
        }

        private string ePay_Bill_Record_ID;

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }


        private string request_id_inquiry;

        public string Request_id_inquiry
        {
            get { return request_id_inquiry; }
            set { request_id_inquiry = value; }
        }


        private string ref_Info;

        public string Ref_Info
        {
            get { return ref_Info; }
            set { ref_Info = value; }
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



        private string totaldeducts;

        public string TotalDeducts
        {
            get { return totaldeducts; }
            set { totaldeducts = value; }
        }



        private string total_Amount;

        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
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

        private string BillingAccount;

        public string billingAccount
        {
            get { return BillingAccount; }
            set { BillingAccount = value; }
        }

        private string MinAmount;

        public string minAmount
        {
            get { return MinAmount; }
            set { MinAmount = value; }
        }


        private string PrepaidAmount;

        public string prepaidAmount
        {
            get { return PrepaidAmount; }
            set { PrepaidAmount = value; }
        }


        private string CustomerCode;

        public string customerCode
        {
            get { return CustomerCode; }
            set { CustomerCode = value; }
        }

        // new gas fawry till below

        public string CustAddress { get; set; }
        public string asyncId { get; set; }
        public string ActivityName { get; set; }
        public string companyName { get; set; }
        public string Inq_TotalCreditAdjustment { get; set; }
        public string NOT_PRINT_INQ_INFO { get; set; }
        public string CustomerId { get; set; }
        public string chargeMaxAmount { get; set; }
        public string CustName { get; set; }
        public string LastChargeValue { get; set; }
        public string Inq_ErrCodeMsg { get; set; }
        public string Inq_AvailableCredit { get; set; }
        public string meterSerial { get; set; }
        public string CRN { get; set; }
        // new gas fawry till 
    }

    public class ElectricityCardEfinancePayment
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        private string account_number;

        public string Account_number
        {
            get { return account_number; }
            set { account_number = value; }
        }

        private string accountName;

        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }


        private string bill_Number;

        public string Bill_Number
        {
            get { return bill_Number; }
            set { bill_Number = value; }
        }



        private string ePay_Bill_Record_ID;

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }




        private string billingaccount;

        public string BillingAccount
        {
            get { return billingaccount; }
            set { billingaccount = value; }
        }

        private string providerPaymentId;

        public string ProviderPaymentID
        {
            get { return providerPaymentId; }
            set { providerPaymentId = value; }
        }


        private string carddata;

        public string CardData
        {
            get { return carddata; }
            set { carddata = value; }
        }
        public string PaymentRefInfo { get; set; }
        public string CardMetaData { get; set; }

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

        private string totalwithaddedMoney;

        public string TotalWithAddedMoney
        {
            get { return totalwithaddedMoney; }
            set { totalwithaddedMoney = value; }
        }

        private string total_Amount;

        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }



        private string addedMoney;

        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }



        private string request_id;

        public string Request_id_payment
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



        private string momknPaymentId;

        public string MomknPaymentId
        {
            get { return momknPaymentId; }
            set { momknPaymentId = value; }
        }


        public string ProviderFooter { get; set; }


    }

    public class universityEfinance
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        private string account_number;

        public string Account_number
        {
            get { return account_number; }
            set { account_number = value; }
        }

        private string accountName;

        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }


        private string CollageName;

        public string collageName
        {
            get { return CollageName; }
            set { CollageName = value; }
        }


        private string EducationYear;

        public string educationYear
        {
            get { return EducationYear; }
            set { EducationYear = value; }
        }


        private string bill_Number;

        public string Bill_Number
        {
            get { return bill_Number; }
            set { bill_Number = value; }
        }

        private string bills_Count;

        public string Bills_Count
        {
            get { return bills_Count; }
            set { bills_Count = value; }
        }

        private string ePay_Bill_Record_ID;

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }

        private string bill_Number_val;

        public string Bill_Number_val
        {
            get { return bill_Number_val; }
            set { bill_Number_val = value; }
        }


        private string default_Amount;

        public string Default_Amount
        {
            get { return default_Amount; }
            set { default_Amount = value; }
        }


        private string eFinance_Fees;

        public string EFinance_Fees
        {
            get { return eFinance_Fees; }
            set { eFinance_Fees = value; }
        }


        private string request_id_inquiry;

        public string Request_id_inquiry
        {
            get { return request_id_inquiry; }
            set { request_id_inquiry = value; }
        }


        private string ref_Info;

        public string Ref_Info
        {
            get { return ref_Info; }
            set { ref_Info = value; }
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



        private string request_id;

        public string Request_id_payment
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

        private string BillingAccount;

        public string billingAccount
        {
            get { return BillingAccount; }
            set { BillingAccount = value; }
        }


        public List<paymentAmounts> Invoices { get; set; }

    }

    public class SubscriptionChannelsEfinance
    {

        private string test;
        public string Test
        {
            get { return test; }
            set { test = value; }
        }

        private string bill_Number;
        public string Bill_Number
        {
            get { return bill_Number; }
            set { bill_Number = value; }
        }

        private string ePay_Bill_Record_ID;
        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }


        private string account_number;
        public string Account_number
        {
            get { return account_number; }
            set { account_number = value; }
        }

        private string accountName;
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }


        private string BillingAccount;
        public string billingAccount
        {
            get { return BillingAccount; }
            set { BillingAccount = value; }
        }


        private string eFinance_Fees;
        public string EFinance_Fees
        {
            get { return eFinance_Fees; }
            set { eFinance_Fees = value; }
        }

        private string request_id_inquiry;
        public string Request_id_inquiry
        {
            get { return request_id_inquiry; }
            set { request_id_inquiry = value; }
        }

        private string ref_Info;
        public string Ref_Info
        {
            get { return ref_Info; }
            set { ref_Info = value; }
        }

        private string default_Amount;
        public string Default_Amount
        {
            get { return default_Amount; }
            set { default_Amount = value; }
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

        private string covergeEndDate;
        public string CovergeEndDate
        {
            get { return covergeEndDate; }
            set { covergeEndDate = value; }
        }


        private string programName;
        public string ProgramName
        {
            get { return programName; }
            set { programName = value; }
        }


        private string remainingLateDuesAfterPay;
        public string RemainingLateDuesAfterPay
        {
            get { return remainingLateDuesAfterPay; }
            set { remainingLateDuesAfterPay = value; }
        }

        private string total_Amount;
        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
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



        private string MinAmount;
        public string minAmount
        {
            get { return MinAmount; }
            set { MinAmount = value; }
        }


        private string addedMoney;
        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }


        public List<paymentAmounts> Invoices { get; set; }


    }

    public class SubscriptionChannelsEfinancePayment
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }


        private string account_number;

        public string Account_number
        {
            get { return account_number; }
            set { account_number = value; }
        }

        private string accountName;

        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }


        private string bill_Number;

        public string Bill_Number
        {
            get { return bill_Number; }
            set { bill_Number = value; }
        }



        private string ePay_Bill_Record_ID;

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }




        private string billingaccount;

        public string BillingAccount
        {
            get { return billingaccount; }
            set { billingaccount = value; }
        }

        private string providerPaymentId;

        public string ProviderPaymentID
        {
            get { return providerPaymentId; }
            set { providerPaymentId = value; }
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

        private string totalwithaddedMoney;

        public string TotalWithAddedMoney
        {
            get { return totalwithaddedMoney; }
            set { totalwithaddedMoney = value; }
        }

        private string total_Amount;

        public string Total_Amount
        {
            get { return total_Amount; }
            set { total_Amount = value; }
        }



        private string addedMoney;

        public string AddedMoney
        {
            get { return addedMoney; }
            set { addedMoney = value; }
        }



        private string request_id;

        public string Request_id_payment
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

    public class SubscriptionChannelsEfinanceFees
    {

        private string test;

        public string Test
        {
            get { return test; }
            set { test = value; }
        }

        private string ePay_Bill_Record_ID;

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }




        private string default_Amount;

        public string Default_Amount
        {
            get { return default_Amount; }
            set { default_Amount = value; }
        }


        private string eFinance_Fees;

        public string EFinance_Fees
        {
            get { return eFinance_Fees; }
            set { eFinance_Fees = value; }
        }


        private string request_id_inquiry;

        public string Request_id_inquiry
        {
            get { return request_id_inquiry; }
            set { request_id_inquiry = value; }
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




        private string balanceNow;
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

        public List<paymentAmounts> Invoices { get; set; }

    }


}