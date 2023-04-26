using System;

using System.Web;
using System.Web.Http.Tracing;
using System.IO;

namespace MomknServices.Models
{
    public class MyTraceWriter : ITraceWriter
    {
        public void Trace(System.Net.Http.HttpRequestMessage request, string category, TraceLevel level, Action<TraceRecord> traceAction)
        {
            TraceRecord record = new TraceRecord(request, category, level);
            traceAction(record);
            string path = HttpContext.Current.Server.MapPath("~/Logs/MyTestLog.txt");
            File.AppendAllText(path, record.Status + " - " + record.Message + "\r\n");
        }

    }
}