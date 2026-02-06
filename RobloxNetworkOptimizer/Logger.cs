using System;
using System.IO;

namespace RobloxNetworkOptimizer
{
    public static class Logger
    {
        private static readonly string LogFile = "app.log";

        public static void Log(string message)
        {
            try
            {
                File.AppendAllText(LogFile, $"{DateTime.Now}: {message}\n");
            }
            catch
            {
                // Ignore logging errors
            }
        }

        public static void LogError(string message, Exception ex)
        {
            Log($"ERROR: {message} - {ex.Message}");
        }
    }
}