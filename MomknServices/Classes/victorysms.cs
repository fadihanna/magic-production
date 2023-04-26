using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.IO;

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