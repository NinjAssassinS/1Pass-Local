using System;
using System.IO;

namespace TESTDOAN.Utils
{
    public static class ActivityLogger
    {
        private static readonly string LogFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "activity_log.txt");

        public static void Log(string username, string action, string details = "")
        {
            string logEntry =
                $"🕒 {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n" +
                $"👤 Người dùng: {username}\n" +
                $"⚙️ Hành động: {action}\n" +
                (!string.IsNullOrEmpty(details) ? $"📝 Chi tiết: {details}\n" : "") +
                $"------------------------------------------------------\n";

            File.AppendAllText(LogFilePath, logEntry);
        }

        public static string[] ReadAll()
        {
            if (File.Exists(LogFilePath))
                return File.ReadAllLines(LogFilePath);
            return Array.Empty<string>();
        }
    }
}
