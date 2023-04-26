using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MomknServices.Models;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Data;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MomknServices.Classes
{
    public class VodafoneCashIntegration
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        //static string Pass = GetData.return_password(12).ToString();
        string[] PSC = new string[4];

        private int amount;
        public int Amount
        {
            get { return amount; }
            set { amount = value; }
        }

       

        private int requestId;
        public int RequestId
        {
            get { return requestId; }
            set { requestId = value; }
        }

        private string mobile;
        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        private int DenominationId;
        public int denominationId
        {
            get { return DenominationId; }
            set { DenominationId = value; }
        }





        public string CashOut()
        {

            //ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            string result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);

                var baseAddress = PSC[0] +"cashout";
                //var baseAddress = "https://acceptstagingtest.paymobsolutions.com/api/acceptance/cagg_cashin/inquiry";
                //      
               
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
              
                //http.Headers.Add("Authorization", "Bearer " + Pass);
              
                http.ContentType = "application/json";
              
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        requestId = requestId,
                        mobile = mobile,
                        amount =amount



                    });

                    streamWriter.Write(json);
                }
                
                HttpStatusCode statusCode;
               
                var httpResponse = (HttpWebResponse)http.GetResponse();
              
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                   
                }



              
               
            

            }

            catch (WebException e)
            {
                
                //result = e.Message.ToString();
                 using (WebResponse response = e.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                        using (var streamReader = new StreamReader(response.GetResponseStream()))
                          result=  streamReader.ReadToEnd();
                 }
            }

            return result;
        }

        public string CashOutInquiry()
        {
            string result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var baseAddress = PSC[0] + "cashoutInquiry";
                     

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                //http.Headers.Add("Authorization", "Bearer " + Pass);

                http.ContentType = "application/json";

                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        requestId = requestId,
                        mobile = mobile,
                        amount = amount



                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();

                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();

                }







            }

            catch (WebException e)
            {

                //result = e.Message.ToString();
                using (WebResponse response = e.Response)
                {
                    HttpWebResponse httpResponse = (HttpWebResponse)response;
                    Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                        result = streamReader.ReadToEnd();
                }
            }

            return result;
        }


        public string CashIn()
        {
            string result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var baseAddress = PSC[0] + "cashin";
                //var baseAddress = "https://acceptstagingtest.paymobsolutions.com/api/acceptance/cagg_cashin/inquiry";
                //      

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                //http.Headers.Add("Authorization", "Bearer " + Pass);

                http.ContentType = "application/json";

                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        requestId = requestId,
                        mobile = mobile,
                        amount = amount



                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();

                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();

                }







            }

            catch (WebException e)
            {

                //result = e.Message.ToString();
                using (WebResponse response = e.Response)
                {
                    HttpWebResponse httpResponse = (HttpWebResponse)response;
                    Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                        result = streamReader.ReadToEnd();
                }
            }

            return result;
        }


        public string CashInConfirm()
        {
            string result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var baseAddress = PSC[0]+ "cashinConfirm";
                //var baseAddress = "https://acceptstagingtest.paymobsolutions.com/api/acceptance/cagg_cashin/inquiry";
                //      

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                //http.Headers.Add("Authorization", "Bearer " + Pass);

                http.ContentType = "application/json";

                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        requestId = requestId,
                        amount = amount



                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();

                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();

                }







            }

            catch (WebException e)
            {

                //result = e.Message.ToString();
                using (WebResponse response = e.Response)
                {
                    HttpWebResponse httpResponse = (HttpWebResponse)response;
                    Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                        result = streamReader.ReadToEnd();
                }
            }

            return result;
        }
     

        ~VodafoneCashIntegration()
        {
           
        }
    }


}