using MomknServices.DBLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;

namespace MomknServices.Models
{
 

    public class Logging
    {
      
        private int providerServiceRequestID;
        public int ProviderServiceRequestID
        {
            get { return providerServiceRequestID; }
            set { providerServiceRequestID = value; }
        }

        private string log;
        public string Log
        {
            get { return log; }
            set { log = value; }
        }


    

        private int logTypeID;
        public int LogTypeID
        {
            get { return logTypeID; }
            set { logTypeID = value; }
        }

     
        public Logging()
        {
                
        }
        public Logging(string _Log, int _ProviderServiceRequestID, int _LogTypeID)
        {
            log = _Log;
            providerServiceRequestID = _ProviderServiceRequestID;
            logTypeID = _LogTypeID;

        }
        public  void Add()
        {
            DB_Log.AddLog(log, providerServiceRequestID,logTypeID);
        }
        public  void Exeucte()
        {
            Thread workerThread = new Thread(Add);
            workerThread.Start();
        }

        //public void AddClientRequest(string Request,int ProviderServiceRequestID)
        //{
           
        //    this.providerServiceRequestID = ProviderServiceRequestID;
        //    this.logTypeID = 1;
        //    Exeucte();
        //}

        //public void AddClientResponse(string Request, int ProviderServiceRequestID)
        //{
        //    this.logTypeID = 2;
        //    Exeucte();
        //}

        //public void AddProviderRequest(string Request, int ProviderServiceRequestID)
        //{
          
        //    this.providerServiceRequestID = ProviderServiceRequestID;
        //    this.logTypeID = 3;
        //    Exeucte();
        //}
        //public void AddProviderResponse(string Request, int ProviderServiceRequestID)
        //{
        //    this.logTypeID = 4;
        //    Exeucte();
        //}
      
    }


  
}