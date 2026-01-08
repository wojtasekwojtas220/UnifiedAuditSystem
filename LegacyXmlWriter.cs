using System;
using System.Threading;

namespace UnifiedAuditSystem
{
    public class LegacyXmlWriter
    {
        public void Connect()
        {
            Console.Write("Łączenie z Legacy System...");
            Thread.Sleep(500); // Symulacja opóźnienia sieciowego
            Console.WriteLine(" POŁĄCZONO.");
        }

        // Metoda niekompatybilna z IAuditLogger - przyjmuje XML i priorytet
        public void WriteSpecificXmlFormat(string xmlContent, int priority)
        {
            Console.WriteLine("   >> [LEGACY DRIVER] Zapisywanie ramki danych...");

            if (priority > 50)
                Console.ForegroundColor = ConsoleColor.DarkRed;
            else
                Console.ForegroundColor = ConsoleColor.DarkGray;

            Console.WriteLine($"   >> DATA: {xmlContent}");
            Console.WriteLine($"   >> PRIORITY: {priority}");
            Console.ResetColor();
        }
    }
}