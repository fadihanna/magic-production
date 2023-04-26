using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NLog;
namespace MomknServices.Classes
{
    public class Log
    {

        string loggerFile;
        public string LoggerFile
        {
            get { return loggerFile; }
            set { loggerFile = value; }
        }


         string request;
         public string Request
        {
            get { return request; }
            set { request = value; }
        }

        string providerRequest;
        public string ProviderRequest
        {
            get { return providerRequest; }
            set { providerRequest = value; }
        }

        string providerResponse;
        public string ProviderResponse
        {
            get { return providerResponse; }
            set { providerResponse = value; }
        }

        string response;
        public string Response
        {
            get { return response; }
            set { response = value; }
        }


        public Log()
        {

        }


        public void WriteLog()
        {
            try
            {
                Logger logger = LogManager.GetLogger(loggerFile);
                logger.Trace("=====================================================Begin===============================================================");
                logger.Trace("[Request] : " + request);
                logger.Trace("[ProviderRequest] : " + providerRequest);
                logger.Trace("[ProviderResponse] : " + providerResponse);
                logger.Trace("[Response] : " + response);
            }
            catch
            {
 
            }

        }
        ~Log()
        {

        }
    }
}