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
using Newtonsoft.Json.Linq;

using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.Classes
{
    public class MLIIntegration
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        string[] PSC = new string[4];
       
        string result ="";



        static string Token = "";



        private int DenominationId;
        public int denominationId
        {
            get { return DenominationId; }
            set { DenominationId = value; }
        }




        public string GetToken()
        {
            //ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            result = "";

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "";
                var baseAddress = PSC[0] + "api-token-auth/";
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

                        username = PSC[2],
                        password = PSC[3]




                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();

                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                    if (Validates.CheckJSON(result))
                    {
                        JObject o = JObject.Parse(result);
                        Token = "Token " + o["token"].ToString();
                       
                    }

                }







            }

            catch (WebException e)
            {

                result = "Token : "+e.Message.ToString();
            }

            return result;
        }

        public string Inquiry(string billReference, string billReference2, string return_list, ExtraFields extraFields)
        {
          
          


            try
            {
               
               

                if (string.IsNullOrEmpty(Token))
                {
                   
                    GetToken();
                   
                }
                result = "";

                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);
                //PSC[0] = "";
                var baseAddress = PSC[0] + "data/" + PSC[2] + "/";
               
                //ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;

                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                ServicePointManager.DefaultConnectionLimit = 9999;

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                http.KeepAlive = false;
                http.Headers.Add("Authorization", Token);

                http.ContentType = "application/json";

                http.Method = "POST";
                http.Timeout =int.Parse( PSC[1]);
                //tt = "1";
                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {

                        bill_reference = billReference.ToString().Trim(),
                        bill_reference2 = billReference2.ToString().Trim(),
                        biller = "mli",
                        return_list = return_list,
                        extra_fields = extraFields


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


                if (e.Message != "The operation has timed out" && e.Message != "The underlying connection was closed: An unexpected error occurred on a send.")
                    {
                        //result = e.Message.ToString();
                        using (WebResponse response = e.Response)
                        {
                            HttpWebResponse httpResponse = (HttpWebResponse)response;
                            Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                            using (var streamReader = new StreamReader(response.GetResponseStream()))
                                result = streamReader.ReadToEnd();

                            if (Validates.CheckJSON(result))
                            {



                                JObject o = JObject.Parse(result);
                                if (result.Contains("detail"))
                                {
                                    if (o["detail"].ToString() == "Token has expired")

                                        GetToken();

                                    result = "(0)";
                                }
                            }
                        }



                    }
                    else
                        result = "Inquiry : " + e.Message;
               
            }

            return result;
        }

        public string Payment(string reference, string rrn, string amount,string from_user)
        {
             string result = "";
             
                 try
                 {
                //Integeration.Instance.DenominationID = DenominationId;
                Integeration.Instance.GetPSC(PSC, DenominationId);

                if (string.IsNullOrEmpty(Token))
                     {
                       
                         GetToken();

                     }
                     ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                     var baseAddress = PSC[0] + "trx/";
                     //var baseAddress = "http://18.224.116.201/api/acceptance/cagg_cashin/confirmation";
                     //    

                     //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                     var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                     http.Headers.Add("Authorization", Token);

                     http.ContentType = "application/json";

                     http.Method = "POST";
                     http.Timeout = int.Parse(PSC[1]);
                     //tt = "1";
                     using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                     {
                         string json = new JavaScriptSerializer().Serialize(new
                         {

                             @ref = reference,
                             rrn = rrn,
                             amount = amount,
                             from_user = from_user,
                             biller = "mli"


                             //@ref=Ref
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



                     if (e.Message != "The operation has timed out" && e.Message != "The underlying connection was closed: An unexpected error occurred on a send.")
                     {
                         //result = e.Message.ToString();
                         using (WebResponse response = e.Response)
                         {
                             HttpWebResponse httpResponse = (HttpWebResponse)response;
                             Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                             using (var streamReader = new StreamReader(response.GetResponseStream()))
                                 result = streamReader.ReadToEnd();

                             JObject o = JObject.Parse(result);
                             if (result.Contains("detail"))
                             {
                                 if (o["detail"].ToString() == "Token has expired")

                                     GetToken();

                                 result = "(0)";
                             }
                         }

                         //Console.WriteLine(streamReader.ReadToEnd());

                     }
                     else
                         result = e.Message;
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


      
      

        ~MLIIntegration()
        {
           
        }
    }

    public class ExtraFields
    {
        public string service_type { get; set; }
    }

}