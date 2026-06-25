using System;
using System.IO;
using PharmacyApp.Component1.Interfaces;

namespace PharmacyApp.Component1.Services
{
    public class LogService : ILogService
    {
        private readonly string _logFilePath = "pharmacy_log.txt";

        public void Log(string message)
        {
            string logEntry = string.Format("[{0}] {1}", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), message);
            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
        }
    }
}