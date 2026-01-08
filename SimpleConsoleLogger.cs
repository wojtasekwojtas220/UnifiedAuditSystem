using System;

namespace UnifiedAuditSystem
{
    public class SimpleConsoleLogger : IAuditLogger
    {
        public void LogInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[STD-LOG] INFO: {message}");
            Console.ResetColor();
        }

        public void LogError(string error, int code)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[STD-LOG] ERROR #{code}: {error}");
            Console.ResetColor();
        }
    }
}