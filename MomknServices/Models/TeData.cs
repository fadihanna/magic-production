using System;
using System.Collections.Generic;

using System.Xml.Serialization;

namespace MomknServices.Models
{
    public class TeData
    {
        private string transactionId;

        public string TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }
        public string ProviderFooter { get; set; }

        private string ReturnCode;
        public string returnCode
        {
            get { return ReturnCode; }
            set { ReturnCode = value; }
        }

        private string ReturnMessage;
        public string returnMessage
        {
            get { return ReturnMessage; }
            set { ReturnMessage = value; }
        }

        private string InvoiceTotal="";
        public string invoiceTotal
        {
            get { return InvoiceTotal; }
            set { InvoiceTotal = value; }
        }

        private string AccountName;
        public string accountName
        {
            get { return AccountName; }
            set { AccountName = value; }
        }

        private string PhoneNumber;
        public string phoneNumber
        {
            get { return PhoneNumber; }
            set { PhoneNumber = value; }
        }
        private string Message;
        public string message
        {
            get { return Message; }
            set { Message = value; }
        }

        private string Period="";
        public string period
        {
            get { return Period; }
            set { Period = value; }
        }

        private string LastActiveADSLExpiryDate="";
        public string lastActiveADSLExpiryDate
        {
            get { return LastActiveADSLExpiryDate; }
            set { LastActiveADSLExpiryDate = value; }
        }

        private string NewExpiryDateAfterRenewal="";
        public string newExpiryDateAfterRenewal
        {
            get { return NewExpiryDateAfterRenewal; }
            set { NewExpiryDateAfterRenewal = value; }
        }

        private string Invoice_num;
        public string invoice_num 
        {
            get { return Invoice_num; }
            set { Invoice_num = value; }
        }

        private string BRN="";
        public string brn
        {
            get { return BRN; }
            set { BRN = value; }
        }

        private string tele_code;
        public string Tele_code
        {
            get { return tele_code; }
            set { tele_code = value; }
        }

        private string tele_number;
        public string Tele_number
        {
            get { return tele_number; }
            set { tele_number = value; }
        }

        private string TotalWithAddedMoney="";
        public string totalWithAddedMoney
        {
            get { return TotalWithAddedMoney; }
            set { TotalWithAddedMoney = value; }
        }


        private string AddedMoney;
        public string addedmoney
        {
            get { return AddedMoney; }
            set { AddedMoney = value; }
        }

        private string addedTime= DateTime.Now.ToString();
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }


        private string balanceNow="";
        public string BalanceNow
        {
            get { return balanceNow; }
            set { balanceNow = value; }
        }

        private string request_id="";
        public string Request_id
        {
            get { return request_id; }
            set { request_id = value; }
        }
        private int servId;
        public int ServId
        {
            get { return servId; }
            set { servId = value; }
        }

       
    }

        public class ExtraQuotaPackage
    {


        private string package_name;
        public string Package_Name
        {
            get { return package_name; }
            set { package_name = value; }
        }

 
        

        private string packageId;
        public string PackageId
        {
            get { return packageId; }
            set { packageId = value; }
        }
         private string price;
         public string Price
        {
            get { return price; }
            set { price = value; }
        }

        
    }
    public class TeDataExtraQuotaPackageList
    {
        public TeDataExtraQuotaPackageList()
        {
            Packages = new List<ExtraQuotaPackage>();
        }

        public List<ExtraQuotaPackage> Packages { get; set; }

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


    [XmlRoot(ElementName = "Caller")]
    public class Caller
    {
        [XmlElement(ElementName = "CallerId")]
        public string CallerId { get; set; }
    }

    [XmlRoot(ElementName = "CharacteristicValue")]
    public class CharacteristicValue
    {
        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "Value")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "CharacteristicValueList")]
    public class CharacteristicValueList
    {
        [XmlElement(ElementName = "CharacteristicValue")]
        public List<CharacteristicValue> CharacteristicValue { get; set; }
    }

    [XmlRoot(ElementName = "RequestHeader")]
    public class RequestHeader
    {
        [XmlElement(ElementName = "FunctionId")]
        public string FunctionId { get; set; }
        [XmlElement(ElementName = "Version")]
        public string Version { get; set; }
        [XmlElement(ElementName = "RequestId")]
        public string RequestId { get; set; }
        [XmlElement(ElementName = "Timestamp")]
        public string Timestamp { get; set; }
        [XmlElement(ElementName = "ReferenceId")]
        public string ReferenceId { get; set; }
        [XmlElement(ElementName = "Caller")]
        public Caller Caller { get; set; }
        [XmlElement(ElementName = "CharacteristicValueList")]
        public CharacteristicValueList CharacteristicValueList { get; set; }
    }

    [XmlRoot(ElementName = "Transaction")]
    public class Transaction
    {
        [XmlElement(ElementName = "TransactionId")]
        public string TransactionId { get; set; }
    }

    [XmlRoot(ElementName = "RequestBody")]
    public class RequestBody
    {
        [XmlElement(ElementName = "Transaction")]
        public Transaction Transaction { get; set; }
    }

    [XmlRoot(ElementName = "CallBackHandlerRq")]
    public class CallBackHandlerRq
    {
        [XmlElement(ElementName = "RequestHeader")]
        public RequestHeader RequestHeader { get; set; }
        [XmlElement(ElementName = "RequestBody")]
        public RequestBody RequestBody { get; set; }
        [XmlAttribute(AttributeName = "NS2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string NS2 { get; set; }
    }

    [XmlRoot(ElementName = "Body")]
    public class Body
    {
        [XmlElement(ElementName = "CallBackHandlerRq")]
        public CallBackHandlerRq CallBackHandlerRq { get; set; }
    }

    [XmlRoot(ElementName = "Envelope")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "NS1", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string NS1 { get; set; }
    }

    public class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    [XmlRoot(ElementName = "ResponseHeader")]
    public class ResponseHeader
    {
        [XmlElement(ElementName = "orginalReturnCode")]
        public string OrginalReturnCode { get; set; }
        [XmlElement(ElementName = "ReturnCode")]
        public string ReturnCode { get; set; }
    }

    [XmlRoot(ElementName = "CallBackHandlerRs")]
    public class CallBackHandlerRs
    {
        [XmlElement(ElementName = "ResponseHeader")]
        public ResponseHeader ResponseHeader { get; set; }
        [XmlAttribute(AttributeName = "NS1", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string NS1 { get; set; }
    }

    public class Response
    {

        public string RequestId { get; set; }
        public string Transaction { get; set; }
        public string ResultType { get; set; }
        public string ResultCode { get; set; }
        public string ResultDesc { get; set; }
        public string DateTimeLocalTrxn = DateTime.Now.ToString();


    }
}