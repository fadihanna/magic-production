using System;
using System.IO;
using System.Web;

namespace MomknServices
{
    public static class UPGLogger
    {
        private static readonly string LogFilePath;
        private static readonly object LockObject = new object();

        static UPGLogger()
        {
            string logDirectory = HttpContext.Current?.Server?.MapPath("~/App_Data/Logs") ??
                               Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Logs");

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            string fileName = $"UPG_Service_{DateTime.Now:yyyyMMdd}.log";
            LogFilePath = Path.Combine(logDirectory, fileName);
        }

        public static void LogInfo(string message)
        {
            Log("INFO", message);
        }

        public static void LogError(string message)
        {
            Log("ERROR", message);
        }

        public static void LogWarning(string message)
        {
            Log("WARNING", message);
        }

        public static void LogDebug(string message)
        {
            Log("DEBUG", message);
        }

        private static void Log(string level, string message)
        {
            lock (LockObject)
            {
                try
                {
                    string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}";

                    File.AppendAllText(LogFilePath, logEntry);

                    System.Diagnostics.Debug.WriteLine($"[{level}] {message}");
                }
                catch (Exception ex)
                {
                    try
                    {
                        System.Diagnostics.EventLog.WriteEntry("Application",
                            $"UPG Logger Error: {ex.Message}",
                            System.Diagnostics.EventLogEntryType.Error);
                    }
                    catch
                    {
                    }
                }
            }
        }
    }
}