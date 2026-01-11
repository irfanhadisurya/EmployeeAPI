namespace EmployeeAPI.LogException
{
    public class Logger
    {
        private static readonly string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        private static readonly string logFilePath = Path.Combine(logDirectory, $"employeeApi_log_{DateTime.Now:yyyyMMdd}.txt");
        public static void SaveLog(string message)
        {
            try
            {
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }
                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                }
            }
            catch (Exception ex)
            {
                // In case logging fails, we can choose to ignore or handle it accordingly.
                Console.WriteLine($"Logging failed: {ex.Message}");
            }
        }
    }
}
