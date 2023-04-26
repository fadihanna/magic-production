using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;

namespace MomknServices.Classes.UPGIntegeration
{
    public class RefundTransaction : UPG
    {

        private int systemReference;

        public int SystemReference
        {
            get { return systemReference; }
            set { systemReference = value; }
        }


        private string merchantReference;

        public string MerchantReference
        {
            get { return merchantReference; }
            set { merchantReference = value; }
        }

        private int amountTxn;

        public int AmountTxn
        {
            get { return amountTxn; }
            set { amountTxn = value; }
        }

        private string refundReason;

        public string RefundReason
        {
            get { return refundReason; }
            set { refundReason = value; }
        }


        //----------------------------------------------
        ~RefundTransaction()
        {

        }
        //-----------------------------------------------
        public RefundTransaction(string _MerchantReference, int _SystemReference, int _AmountTxn, string _RefundReason)
           
        {
            MerchantReference = _MerchantReference;
            SystemReference = _SystemReference;
            AmountTxn = _AmountTxn;
            RefundReason = _RefundReason;
            //SecureHash = GenerateSecureHash();
  
        }
        //-----------------------------------------------

        public string RefundTxn()
        {

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            string result = "";



            try
            {

                var baseAddress = PSC[0] + "RefundTransaction";

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));


                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);



                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                       
                        SystemReference,
                        MerchantReference,
                        AmountTxn,
                        RefundReason,
                        MerchantId,
                        TerminalId,
                        DateTimeLocalTrxn,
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

                result = e.Message;
            }

            return result;
        }

    }
}