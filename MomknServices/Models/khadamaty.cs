using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace MomknServices.Models
{


    public class khadamatyInquiryResponse
    {
        public int ServiceId { get; set; }
        public int StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public string BillerStatus { get; set; }
        public decimal Amount { get; set; }
        public decimal Fees { get; set; }
        public string BillRefNumber { get; set; }
        public string AsyncRqUID { get; set; }
        public string ExtraBillInfo { get; set; }
        public List<PaymentRange> PaymentRange { get; set; }
        public List<BillInfo> BillInfo { get; set; }

    }
    public class PaymentRange
    {
        public decimal MaxAmt { get; set; }
        public decimal MinAmt { get; set; }
    }
    public class KhadamatyPaymentRequest
    {
        [JsonIgnore]
        public Auth Auth { get; set; }
        public int ServiceId { get; set; }
        public string SenderTrans { get; set; }
        public decimal Amount { get; set; }
        public string ServiceCount { get; set; }
        public string Fees { get; set; }
        public string Pin { get; set; }
        public string BillRefNumber { get; set; }
        public string AsyncRqUID { get; set; }
        public string ExtraBillInfo { get; set; }
        public List<string> Attachments { get; set; }
        public List<Fields> Fields { get; set; }

    }
    public class PaymentResponseMessage
    {
        public int ServiceId { get; set; }
        public int KHDTransId { get; set; }
        public string SenderTransId { get; set; }

        public string PaymentStatus { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Fees { get; set; }
        public decimal? NetAmount { get; set; }
        public int? ServiceCount { get; set; }
        public int? StatusCode { get; set; }
        public string Consumer { get; set; }
        public double Balance { get; set; }
        public string StatusDescription { get; set; }
        public List<FieldsDTO> Fields { get; set; }
        public Reciept Reciept { get; set; }

    }
    public class Reciept
    {
        public int InvoiceId { get; set; }
        public int ServiceId { get; set; }
        public string PmtType { get; set; }
        public string ServiceName { get; set; }
        public int ProviderId { get; set; }
        public string ProviderName { get; set; }
        public int Categoryid { get; set; }
        public int AgentCode { get; set; }
        public string AgentName { get; set; }
        public decimal Totalprice { get; set; }
        public decimal Fees { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime AddedTime { get; set; }
        public int ServiceCount { get; set; }
        public int Status { get; set; }
        public string Header { get; set; }
        public string InvoiceDescription { get; set; }
        public string Footer { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public List<FieldsRecieptDTO> Fields { get; set; }

    }
    public class FieldsRecieptDTO
    {
        public int SFId { get; set; }
        public string FieldName { get; set; }
        public string Value { get; set; }
        public int FieldType { get; set; }
        public int Rank { get; set; }
    }
    public class CalculatefeesRequest
    {
        [JsonIgnore]
        public Auth Auth { get; set; }
        public int ServiceId { get; set; }
        public decimal Amount { get; set; }
    }
    public class CalculateFeesResponseMessage
    {
        public int ServiceId { get; set; }
        public decimal Amount { get; set; }
        public int ServiceCount { get; set; }
        public int StatusCode { get; set; }
        public decimal Fees { get; set; }
        public string StatusDescription { get; set; }

    }
    public class FieldsDTO
    {
        public int SFId { get; set; }
        public string Lable { get; set; }
        public string Value { get; set; }
    }

    public class IngueryRequestDTO
    {
        public int ServiceId { get; set; }
        public List<InqFields> InqFields { get; set; }
    }
    public class Fields
    {
        public int SFId { get; set; }
        public string Value { get; set; }

    }
    public class khadamaty
    {
    }

    public class Auth
    {
        public string UserId;
        public string Password;
        public int AgentCode;
        public int AppId;

    }



    public class PetrotradeInq
    {

        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string RegisterNo { get; set; }
        public string MobileNo { get; set; }


    }

    public class PetrotradePay
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string RequestId { get; set; }
        public string HostTransactionId = "0";


    }
    public class PetrotradeInquiryModel
    {
        private string billerStatus = "";
        public string BillerStatus
        {
            get { return billerStatus; }
            set { billerStatus = value; }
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


        private string ePay_Bill_Record_ID = "";

        public string EPay_Bill_Record_ID
        {
            get { return ePay_Bill_Record_ID; }
            set { ePay_Bill_Record_ID = value; }
        }


        private string extraBillInfo = "";
        public string ExtraBillInfo
        {
            get { return extraBillInfo; }
            set { extraBillInfo = value; }
        }


        private string fees = "";
        public string Fees
        {
            get { return fees; }
            set { fees = value; }
        }


        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message = "";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private string addedTime = DateTime.Now.ToString();
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string ref_Info;
        public string Ref_Info
        {
            get { return ref_Info; }
            set { ref_Info = value; }
        }

        private string requestId;
        public string RequestId
        {
            get { return requestId; }
            set { requestId = value; }
        }

        private List<Data> billInfo;
        public List<Data> BillInfo
        {
            get { return billInfo; }
            set { billInfo = value; }
        }
    }
    public class PetrotradePaymentModel
    {

        public string TransactionId { get; set; }

        public string TotalWithAddedMoney { get; set; }

        public string Total_Amount { get; set; }

        public string AddedMoney { get; set; }

        public string Code { get; set; }
        public string Message { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string Invoice_num { get; set; }
        public string AccountName { get; set; }
        public string FCRN { get; set; }
        public List<Data> BillInfo { get; set; }
    }
    public class PetrotradeModel
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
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




        private string code = "";
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message = "";
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private string addedTime = DateTime.Now.ToString();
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


        private string invoice_num = "";
        public string Invoice_num
        {
            get { return invoice_num; }
            set { invoice_num = value; }
        }

        private string accountName = "";
        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }

        private string fcrn = "";
        public string FCRN
        {
            get { return fcrn; }
            set { fcrn = value; }
        }
        private List<Data> billInfo;
        public List<Data> BillInfo
        {
            get { return billInfo; }
            set { billInfo = value; }
        }
    }


    public class InqFields
    {
        public int SFId;
        public string Label;
        public string Value;

    }

    public class BillInfo
    {
        public string item;
        public string value;
    }

    public class BTechOneInquiryReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string Language = "ar";


    }


    public class BTechOnePaymentReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string Language = "ar";
        public string RequestId { get; set; }
        public string HostTransactionId="0";
    
    }

    public class BTechPaymentReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string BillsCount { get; set; }
        public string Language = "ar";
        public string RequestId { get; set; }
        public string HostTransactionId = "0";

    }


    public class BtechInquiryRes
    {

        public string BillInfo { get; set; }
        public string BillerStatus { get; set; }
        public string InquiryId { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string TotalAmount { get; set; }
    }

    public class BtechPaymentRes
    {
        public List<string> CustomerDataList { get; set; }
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string CustomerData { get; set; }
        public string PaymentCode { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string InvoiceNum { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string CenterID { get; set; }
        public string UserId { get; set; }

    }


    public class BTechInquiryReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string PaymentCode { get; set; }
        public string Language = "ar";
        public string BillsCount { get; set; }
    }



    public class LinkEgyptInq
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }

        public string Tele_code { get; set; }
        public string Tele_number { get; set; }


    }


    public class EducationInquiryReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string ServiceId { get; set; }
        public string SSN { get; set; }
    }
    public class EducationInquiryRes
    {
        public string BillInfo { get; set; }
        public string BillerStatus { get; set; }
        public string InquiryId { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string TotalAmount { get; set; }
    }

    public class EducationPaymentReq
    {
        //public string UserName { get; set; }
        //public string Password { get; set; }
        //public string CenterID { get; set; }
        public string Language = "ar";
        public string SSN { get; set; }
        public string RequestId { get; set; }
        public string HostTransactionId = "0";
    }
    public class EducationrPaymentRes
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string CustomerData { get; set; }
        public string PaymentCode { get; set; }
        public string Amount { get; set; }
        public string AddedMoney { get; set; }
        public string TotalAmount { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string InvoiceNum { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string CenterID { get; set; }
        public string UserId { get; set; }
        public string FCRN { get; set; }

    }

    public class EducationServicesReq
    {
        //public string CenterID { get; set; }
        //public string UserName { get; set; }
        //public string Password { get; set; }
        public string Language = "ar";

    }


    public class EducationServicesRes
    {
        public List<EducationService> ServiceList = new List<EducationService>();
        public string Code { get; set; }
        public string Message{ get;set; }
    }


    public class EducationService
        {
            public string ServiceName { get; set; }
            public string ServiceId { get; set; }


        }




 }

