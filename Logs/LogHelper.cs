using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFTPFileProcessor.Logs
{
    public class LogHelper
    {
        public static void Log(string message)
        {
            Console.WriteLine($"{DateTime.Now}: {message}");
        }

        public static void LogError(string message, Exception ex)
        {
            Console.WriteLine($"{DateTime.Now} ERROR: {message} - {ex.Message}");
        }
    }
}
