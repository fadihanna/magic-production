using MomknServices.Controllers;
using System;
using System.Collections.Generic;

namespace MomknServices.Models
{
    public class WE
    {

    }

    class InquiryWEMobile
    {

        public string msisdn { get; set; }
        public string transactionId { get; set; }
 
    }

    class InquiryWEQuota
    {

        public string telephoneNumber { get; set; }
        public string transactionId { get; set; }

    }

    class PaymentWEMobile : InquiryWEMobile
    {


        public string invoiceAmount { get; set; }


    }

    class PaymentWEQuota : InquiryWEQuota
    {

        public string invoiceAmount { get; set; }
        public bool extraQuota { get; set; }

    }
    class InquiryWEMobileResponse
    {
        public InquiryWEMobileResponse()
        {
            invoiceAmounts = new List<InvoiceWEMobile>();
        }
        public string totalInvoiceAmount { get; set; }
        public string transactionId { get; set; }
        public List<InvoiceWEMobile> invoiceAmounts { get; set; }
    }
    class InvoiceWEMobile
    {

        public string dueDate { get; set; }
        public string invoiceAmount { get; set; }

    }


    class CheckStaus
    {

        public string paymentTransactionId { get; set; }
        public string transactionId { get; set; }

    }
    class ProviderDetails
    {
        public string userName { get; set; }
        public string pass { get; set; }
        public string shortCode { get; set; }
    }

    class CheckStausTopUp
    {

        public CheckStausTopUp()
        {
            providerDetails = new ProviderDetails();
        }

        public string paymentTransactionId { get; set; }
        public string transactionId { get; set; }

        public ProviderDetails providerDetails { get; set; }
    }

    class PaymentWe
    {
        public string telephoneNumber { get; set; }
        public string transactionId { get; set; }
        public string invoiceAmount { get; set; }
        public string extraQuota = "false";
    }
}