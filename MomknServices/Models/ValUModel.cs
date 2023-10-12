
using System.Collections.Generic;
using System.Xml.Serialization;

namespace MomknServices.Models
{
    public class ValUModel
    {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string CenterID { get; set; }
        public string MobileNumber { get; set; }
        public string SSN { get; set; }
        public string PassportNumber { get; set; }
        public string CustomerId { get; set; }


    }
    public class ValUInquiryModel
    {
        public List<purchase> purchases;
        public string TotalPayableAmount;
        public string Code;
        public string Message;
    }


    public class purchase
    {
        public string AmountPayable;
        public string PaymentDueDate;
        public string PurchaseCode;
        public string PurchaseId;

    }

    public class ValUPayModel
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

    }
}
namespace MomknServices.Models.ValUInquiryDTO
{

    [XmlRoot(ElementName = "REQUEST_HEADER")]
    public class REQUESTHEADER
    {

        [XmlElement(ElementName = "CLIENT_CODE")]
        public int CLIENTCODE { get; set; }

        [XmlElement(ElementName = "CLIENT_NAME")]
        public string CLIENTNAME { get; set; }

        [XmlElement(ElementName = "OPERATION_CODE")]
        public int OPERATIONCODE { get; set; }

        [XmlElement(ElementName = "OPERATION_NAME")]
        public string OPERATIONNAME { get; set; }

        [XmlElement(ElementName = "SERVICE_NAME")]
        public string SERVICENAME { get; set; }

        [XmlElement(ElementName = "SECRET_PASSWORD")]
        public string SECRETPASSWORD { get; set; }

        [XmlElement(ElementName = "SOURCE_SYSTEM")]
        public string SOURCESYSTEM { get; set; }

        [XmlElement(ElementName = "VERSION")]
        public double VERSION { get; set; }
    }

    [XmlRoot(ElementName = "REQUEST_BODY")]
    public class REQUESTBODY
    {

        [XmlElement(ElementName = "MOBILE_NUMBER")]
        public string MOBILENUMBER { get; set; }
    }

    [XmlRoot(ElementName = "PaymentInquiryRequest")]
    public class PaymentInquiryRequest
    {

        [XmlElement(ElementName = "REQUEST_HEADER")]
        public REQUESTHEADER REQUESTHEADER { get; set; }

        [XmlElement(ElementName = "REQUEST_BODY")]
        public REQUESTBODY REQUESTBODY { get; set; }
    }

    [XmlRoot(ElementName = "RESPONSE_HEADER")]
    public class RESPONSEHEADER
    {

        [XmlElement(ElementName = "CLIENT_CODE")]
        public string CLIENTCODE { get; set; }

        [XmlElement(ElementName = "CLIENT_NAME")]
        public string CLIENTNAME { get; set; }

        [XmlElement(ElementName = "RESPONSE_CODE")]
        public int RESPONSECODE { get; set; }

        [XmlElement(ElementName = "OPERATION_CODE")]
        public int OPERATIONCODE { get; set; }

        [XmlElement(ElementName = "OPERATION_NAME")]
        public string OPERATIONNAME { get; set; }

        [XmlElement(ElementName = "SERVICE_NAME")]
        public string SERVICENAME { get; set; }

        [XmlElement(ElementName = "SOURCE_SYSTEM")]
        public string SOURCESYSTEM { get; set; }

        [XmlElement(ElementName = "VERSION")]
        public double VERSION { get; set; }
    }


    [XmlRoot(ElementName = "PURCHASE")]
    public class PURCHASE
    {

        [XmlElement(ElementName = "PURCHASE_CODE")]
        public string PURCHASECODE { get; set; }

        [XmlElement(ElementName = "AMOUNT_PAYABLE")]
        public double AMOUNTPAYABLE { get; set; }

        [XmlElement(ElementName = "PAYMENT_DUE_DATE")]
        public string PAYMENTDUEDATE { get; set; }

        [XmlAttribute(AttributeName = "id")]
        public int Id { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "PURCHASE_DETAILS")]
    public class PURCHASEDETAILS
    {

        [XmlElement(ElementName = "PURCHASE")]
        public List<PURCHASE> PURCHASE { get; set; }
    }

    [XmlRoot(ElementName = "RESPONSE_BODY")]
    public class RESPONSEBODY
    {

        [XmlElement(ElementName = "MOBILE_NUMBER")]
        public int MOBILENUMBER { get; set; }

        [XmlElement(ElementName = "CUSTOMER_CODE")]
        public string CUSTOMERCODE { get; set; }

        [XmlElement(ElementName = "PURCHASE_DETAILS")]
        public PURCHASEDETAILS PURCHASEDETAILS { get; set; }

        [XmlElement(ElementName = "TOTAL_PAYABLE_AMOUNT")]
        public double TOTALPAYABLEAMOUNT { get; set; }

        [XmlElement(ElementName = "MESSAGE")]
        public string MESSAGE { get; set; }
    }

    public class PaymentInquiryResponse
    {
        public RESPONSEHEADER RESPONSEHEADER { get; set; }
        public RESPONSEBODY RESPONSEBODY { get; set; }
    }

    public class PaymentStatusRequest
    {
        public string clientCode { get; set; }
        public string clientName { get; set; }
        public string dateOfPayment { get; set; }
        public string secretPassword { get; set; }
        public string transactionRefNumber { get; set; }
        public string mobileNumber { get; set; }
        public string customerCode { get; set; }
    }

    public class Loan
    {
        public string paymentRefNumber { get; set; }
        public string amountPaid { get; set; }
        public string dateOfPayment { get; set; }
        public bool isPaid { get; set; }
    }

    public class LoanStatus
    {
        public List<Loan> loan { get; set; }
    }

    public class PaymentStatusResponse
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string mobileNumber { get; set; }
        public LoanStatus loanStatus { get; set; }
    }

}
namespace MomknServices.Models.ValUPaymentDTO
{
    [XmlRoot(ElementName = "RESPONSE_HEADER")]
    public class RESPONSEHEADER
    {

        [XmlElement(ElementName = "CLIENT_CODE")]
        public string CLIENTCODE { get; set; }

        [XmlElement(ElementName = "CLIENT_NAME")]
        public string CLIENTNAME { get; set; }

        [XmlElement(ElementName = "RESPONSE_CODE")]
        public int RESPONSECODE { get; set; }

        [XmlElement(ElementName = "RESPONSE_STATUS")]
        public string RESPONSESTATUS { get; set; }

        [XmlElement(ElementName = "OPERATION_CODE")]
        public int OPERATIONCODE { get; set; }

        [XmlElement(ElementName = "OPERATION_NAME")]
        public string OPERATIONNAME { get; set; }

        [XmlElement(ElementName = "SERVICE_NAME")]
        public string SERVICENAME { get; set; }

        [XmlElement(ElementName = "SOURCE_SYSTEM")]
        public string SOURCESYSTEM { get; set; }

        [XmlElement(ElementName = "VERSION")]
        public double VERSION { get; set; }
    }

    [XmlRoot(ElementName = "RESPONSE_BODY")]
    public class RESPONSEBODY
    {

        [XmlElement(ElementName = "MOBILE_NUMBER")]
        public int MOBILENUMBER { get; set; }

        [XmlElement(ElementName = "PAYMENT_REF_NUMBER")]
        public string PAYMENTREFNUMBER { get; set; }

        [XmlElement(ElementName = "MESSAGE")]
        public string MESSAGE { get; set; }

        [XmlElement(ElementName = "TRANSACTION_REF_NUMBER")]
        public string TRANSACTIONREFNUMBER { get; set; }
    }

    [XmlRoot(ElementName = "EVENT")]
    public class PayDueResponse
    {

        [XmlElement(ElementName = "RESPONSE_HEADER")]
        public RESPONSEHEADER RESPONSEHEADER { get; set; }

        [XmlElement(ElementName = "RESPONSE_BODY")]
        public RESPONSEBODY RESPONSEBODY { get; set; }
    }
}