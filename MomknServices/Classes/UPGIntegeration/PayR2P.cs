using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MomknServices.Models;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Security.Cryptography;

namespace MomknServices.Classes.UPGIntegeration
{
    public class PayR2P:UPG
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        //private static string Key = "";


      
        //static string UserId = GetData.return_user(10).ToString();
        //static string Pass = GetData.return_password(10).ToString();
        //static string Paramater = GetData.return_Paramater(10).ToString();

        //private int? systemReference;
        //public int? SystemReference
        //{
        //    get { return systemReference; }
        //    set { systemReference = value; }
        //}

        //private string iSOQR;
        //public string ISOQR
        //{

        //    get { return iSOQR; }
        //    set { iSOQR = value; }
        //}


        private int amountTrxn;
        public int AmountTrxn
        {
            get { return amountTrxn; }
            set { amountTrxn = value; }
        }

        private int currency=818;
        public int Currency
        {
            get { return currency; }
            //set { currency = value; }
        }

        private string merchantReference;
        public string MerchantReference
        {
            get { return merchantReference; }
            set { merchantReference = value; }
        }

        private bool tahweelQR=true;
        public bool TahweelQR
        {
            get { return tahweelQR; }
            //set { tahweelQR = value; }
        }

        private bool mvisaQR=false;
        public bool mVisaQR
        {
            get { return mvisaQR; }
            //set { mvisaQR = value; }
        }

        private string validity;
        public string Validity
        {
            get { return validity; }
            set { validity = value; }
        }


        private string mobileNumber;
        public string MobileNumber
        {
            get { return mobileNumber; }
            set { mobileNumber = value; }
        }

        private string loyaltyNumber;
        public string LoyaltyNumber
        {
            get { return loyaltyNumber; }
            set { loyaltyNumber = value; }
        }

        private string customerLabel;
        public string CustomerLabel
        {
            get { return customerLabel; }
            set { customerLabel = value; }
        }

        private string purposeOfTransaction;
        public string PurposeOfTransaction
        {
            get { return purposeOfTransaction; }
            set { purposeOfTransaction = value; }
        }


        private string billNumber;
        public string BillNumber
        {
            get { return billNumber; }
            set { billNumber = value; }
        }


        private bool tip=false;
        public bool Tip
        {
            get { return tip; }
            //set { tip = value; }
        }

        private decimal convenienceFeeFixed;
        public decimal ConvenienceFeeFixed
        {
            get { return convenienceFeeFixed; }
            set { convenienceFeeFixed = value; }
        }

        private decimal convenienceFeePercentage;
        public decimal ConvenienceFeePercentage
        {
            get { return convenienceFeePercentage; }
            set { convenienceFeePercentage = value; }
        }



        public PayR2P(int? _SystemReference, string _ISOQR, int _AmountTrxn, string _MerchantReference, string _Validity, string _MobileNumber)
           
        {

            AmountTrxn = _AmountTrxn*100;
          
            MerchantReference = _MerchantReference;
          
            Validity = _Validity;
            MobileNumber = _MobileNumber;
          
        }


        public string RequestToPay()
        {

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            string result = "";

            try
            {

                var baseAddress = PSC[0]+ "RequestToPay";

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));


                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);



                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        //SystemReference,
                        //ISOQR,
                        AmountTrxn,
                        Currency,
                        MerchantReference,
                        MobileNumber,
                        MerchantId,
                        TerminalId,
                        DateTimeLocalTrxn,
                        Validity,
                        Tip,
                        SecureHash


                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                    if (statusCode.ToString() == "OK")
                    {
                        return result;

                    }

                    else
                    {

                        result = "";

                    }




                }


            }

            catch (Exception e)
            {
                //Console.WriteLine(e.Message);

                // throw;
                result = e.Message;
            }

            return result;
        }

        ~PayR2P()
        {

        }
    }

}