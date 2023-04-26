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
    public class CheckPaymentStatus : UPG
    {
        private int systemReference;

        public int SystemReference
        {
            get { return systemReference; }
            set { systemReference = value; }
        }


        //private string merchantReference;

        //public string MerchantReference
        //{
        //    get { return merchantReference; }
        //    set { merchantReference = value; }
        //}

        //public CheckPaymentStatus(string _MerchantReference,string _SystemReference)
        //{
        //    MerchantReference = _MerchantReference;
        //    SystemReference = _SystemReference;
        //    //SecureHash = GenerateSecureHash();

        //}
        //public CheckPaymentStatus()
        //{
          

        //}
//----------------------------------
        public CheckPaymentStatus(int _SystemReference)
           
        {
            //MerchantReference = _MerchantReference;
            SystemReference = _SystemReference;
            //SecureHash = GenerateSecureHash();
  
        }
//----------------------------------
        public string CheckTxnStatus()
        {

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            string result = "";
           
           
            
            try
            {

                var baseAddress = PSC[0]+"CheckTxnStatus";

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));


                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);



                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        SystemReference,
                        SecureHash,
                        DateTimeLocalTrxn,
                        MerchantId,
                        TerminalId
                        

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
//----------------------------------
        ~CheckPaymentStatus()
        {

        }



    }
}