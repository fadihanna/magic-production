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
    public class CashInIntegration
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


        string[] PSC = new string[4];

        private string amount;
        public string Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        //private decimal Fees;
        //public decimal fee
        //{
        //    get { return Fees; }
        //    set { Fees = value; }
        //}

        private string billReference;
        public string BillReference
        {
            get { return billReference; }
            set { billReference = value; }
        }

        private string billerId;
        public string BillerId
        {
            get { return billerId; }
            set { billerId = value; }
        }



        private string @ref;
        public string @Ref
        {
            get { return @ref; }
            set { @ref = value; }
        }

        private string rrn;
        public string Rrn
        {
            get { return rrn; }
            set { rrn = value; }
        }

        private int DenominationId;
        public int denominationId
        {
            get { return DenominationId; }
            set { DenominationId = value; }
        }

        public string Inquiry()
        {

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            string result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC,DenominationId);

                var baseAddress = PSC[0] +"inquiry";
                //var baseAddress = "https://acceptstagingtest.paymobsolutions.com/api/acceptance/cagg_cashin/inquiry";
                //      
               
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
              
                http.Headers.Add("Authorization", "Bearer " + PSC[3]);
              
                http.ContentType = "application/json";
              
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        bill_reference = billReference.ToString().Trim(),
                        biller_id = BillerId.ToString().Trim(),
                        biller = "accept"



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

        public string Payment()
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            string result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var baseAddress = PSC[0] + "confirmation";
                //var baseAddress = "http://18.224.116.201/api/acceptance/cagg_cashin/confirmation";
                //      
              
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.Headers.Add("Authorization", "Bearer " + PSC[3]);

                http.ContentType = "application/json";

                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        bill_reference = billReference.ToString().Trim(),
                        biller_id = BillerId.ToString().Trim(),
                        from_user="test",
                        biller = "accept",
                        amount=amount,
                        rrn=rrn,
                        @ref=Ref
                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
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

        public string RrnInquiry()
        {


            string result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                var baseAddress =  PSC[0] + "rrn_inquiry";
                //var baseAddress = "https://accept.paymobsolutions.com/api/acceptance/cagg_cashin/inquiry";
                //      
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.Headers.Add("Authorization", "Bearer " + PSC[3]);

                http.ContentType = "application/json";

                http.Method = "POST";
                http.Timeout =int.Parse( PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                     rrn=rrn


                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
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

        //public override string ToString()
        //{
        //    try
        //    {
        //        return "Amount=" + Amount + " & Fees=" + Fees + " & Pin=" + Pin + " & BillRefNumber=" + BillRefNumber + " & AsyncRqUID=" + AsyncRqUID + " & ExtraBillInfo=" + ExtraBillInfo + " & ServiceId=" + ServiceId + " & SenderTrans=" + SenderTrans + " & ServiceCount=" + ServiceCount + " & [InqFields] : " + ConvertList(InqFields);
        //    }
        //    catch
        //    {
        //        return "";
        //    }
        
        //}
        //private  string ConvertList(List<InqFields> _InqFields)
        //{
        //    int i = 0;
        //    string statment = "";
        //    try
        //    {
        //        foreach (InqFields Inq in _InqFields)
        //        {
        //            statment += "SFId=" + Inq.SFId + " &Label=" + Inq.Label + " &Value=" + Inq.Value;
        //            i++;
        //            if (i < _InqFields.Count)
        //                statment += "\n";

        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        statment = exp.Message;
        //    }
        //    return statment;
        //}


        private void Login()
        {
           
        }
        //class User
        //{
           
        //    public string bill_reference;
        //    public string biller_id;
        //    public string biller = "accept";
        //}

        ~CashInIntegration()
        {
           
        }
    }


}