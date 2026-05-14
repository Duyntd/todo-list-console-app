using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListConsoleApp.Services
{
    public class LoggerService
    {
        private readonly string _logFilePath =
            Path.Combine(
                Directory.GetParent(
                    AppDomain.CurrentDomain.BaseDirectory)!
                    .Parent!
                    .Parent!
                    .Parent!
                    .FullName,
                "Logs",
                "logs.txt");

        public void Log(string message)
        {
            try
            {
                string? directory =
                    Path.GetDirectoryName(_logFilePath);

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                string logMessage =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

                File.AppendAllText(
                    _logFilePath,
                    logMessage + Environment.NewLine);
            }
            catch
            {
                // Logging should NEVER crash app
            }

            LoggerService logger = new LoggerService();
        }
    }
}
