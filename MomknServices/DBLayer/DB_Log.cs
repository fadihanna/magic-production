using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using MomknServices.Models;

namespace MomknServices.DBLayer
{
    public class DB_Log
    {
       
        public static void AddLog(string Log , int ServiceRequestID , int LogTypeID )
        {
            DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "AddLog", Log, ServiceRequestID, LogTypeID).ToString();
        }
        public static string  GetLog(int ServiceRequestID, int LogTypeID)
        {
          return  DB.ExecuteScalar(DB_Connection.DB_Connect(), "GetLog", ServiceRequestID, LogTypeID).ToString();
        }
    }
}