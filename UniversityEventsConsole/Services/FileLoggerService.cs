using System.Text;

namespace UniversityEventsConsole.Services
{
    public class FileLoggerService
    {
        private readonly string _logFilePath;
        private readonly object _lockObject = new object();

        public FileLoggerService(string logFilePath = "events-log.txt")
        {
            _logFilePath = logFilePath;
        }

        public string LogFilePath => Path.GetFullPath(_logFilePath);

        public void Log(string operation, string status, string? errorDetails = null)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string resultPart = string.IsNullOrWhiteSpace(errorDetails)
                ? status
                : $"{status}: {errorDetails}";

            string logLine = $"{timestamp} | {operation} | {resultPart}";

            // Fayla eyni anda yazma zamanı toqquşmanın qarşısını almaq üçün lock istifadə olunur
            lock (_lockObject)
            {
                File.AppendAllText(_logFilePath, logLine + Environment.NewLine, Encoding.UTF8);
            }
        }
    }
}