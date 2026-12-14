using System;
using System.IO;

namespace TransportManagementSystem02.Utilities
{
    public static class Logger
    {
        private static readonly string logFilePath = "error_log.txt";

        public static void Log(string message)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    writer.WriteLine(logEntry);
                }
            }
            catch
            {
                // Ignore logging errors so app does not crash
            }
        }
    }
}