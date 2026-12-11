using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.IO;
using Newtonsoft.Json;

namespace MomknServices.Classes
{
    public static class victorysms
    {

        //public static int SendSMS()
        //{
        //    SmsProvider.ServiceSoapClient sms = new SmsProvider.ServiceSoapClient();
        //    return sms.SendSMS("Momkn", "Y8UIFZWZwH", "My Message", "E", "Momkn", "01228870718");

        //}
        static string uri = "";
        private static HttpWebRequest CreateWebRequest(string endPoint)
        {
            var request = (HttpWebRequest)WebRequest.Create(endPoint);
            request.Method = "Get";
            request.ContentLength = 0;
            request.ContentType = "text/xml";
            return request;
        }
        public static string getMessage(string body, string lang, string receiver)
        {
            string responseString = string.Empty;

            try
            {
                var baseAddress = "https://app.community-ads.com/SendSMSAPI/api/SMSSender/SendSMS";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                // Prepare the JSON payload
                var jsonPayload = new
                {
                    UserName = "MagicpayAPI",
                    Password = "f5u]%^[qmL",
                    SMSText = body,
                    SMSLang = "a",
                    SMSSender = "Magic Pay",
                    SMSReceiver = receiver,
                    SMSID = Guid.NewGuid()
                };

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = JsonConvert.SerializeObject(jsonPayload);
                    streamWriter.Write(json);
                    streamWriter.Flush();
                }

                // Get the response
                var httpResponse = (HttpWebResponse)http.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending SMS: {ex.Message}");
            }

            return responseString;
        }
        public static string getMessage2(string body, string lang, string receiver)
        {
            try
            {
               // if(receiver.Substring(0,3).ToString()!="011")
                uri = string.Format("https://smsvas.vlserv.com/KannelSending/service.asmx/SendSMS?username={0}&password={1}&SMSText={2}&SMSLang={3}&SMSSender={4}&SMSReceiver={5}", "MagicAPI", "g3yZj9FOgi", body, lang, "Magic", receiver);
               //else
                    //uri = string.Format("http://epusheg.com/api/api.php/sendbulk/?username={0}&password={1}&message={2}&from={3}&to={4}&lang={5}", "momkn@epusheg.com", "test", body, "Momkn", "2" + receiver, "a");
                HttpWebRequest request = CreateWebRequest(uri);
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    var responseValue = string.Empty;
                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        string message = string.Format("POST failed. Received HTTP {0}", response.StatusCode);
                        throw new ApplicationException(message);
                    }
                    //grab the response
                    using (var responseStream = response.GetResponseStream())
                    {
                        using (var reader = new StreamReader(responseStream))
                        {
                            responseValue = reader.ReadToEnd();
                        }
                    }
                    return responseValue;
                }
            }
            catch
            {
                return "0";
            }
        }

        public static string getMessage(string body, string receiver)
        {
            try
            {
                string uri = string.Format("http://epusheg.com/api/api.php/sendbulk/?username={0}&password={1}&message={2}&from={3}&to={4}&lang={5}", "momkn@epusheg.com", "test", body, "Offers", "2"+receiver, "a");

                HttpWebRequest request = CreateWebRequest(uri);
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    var responseValue = string.Empty;
                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        string message = string.Format("POST failed. Received HTTP {0}", response.StatusCode);
                        throw new ApplicationException(message);
                    }
                    //grab the response
                    using (var responseStream = response.GetResponseStream())
                    {
                        using (var reader = new StreamReader(responseStream))
                        {
                            responseValue = reader.ReadToEnd();
                        }
                    }
                    return responseValue;
                }
            }
            catch
            {
                return "0";
            }
        }
    }
}