using System;

namespace UnifiedAuditSystem
{
    public class AuditManager
    {
        private readonly IAuditLogger _logger;

        // Wstrzykiwanie zależności (Dependency Injection) przez konstruktor
        public AuditManager(IAuditLogger logger)
        {
            _logger = logger;
        }

        public void ProcessUserAction(string user, string action)
        {
            Console.WriteLine($"\n--- Przetwarzanie akcji użytkownika: {user} ---");

            // Polimorfizm w akcji - wywołujemy metody interfejsu
            _logger.LogInfo($"Użytkownik {user} wykonał akcję: {action}.");

            if (action.ToLower().Contains("delete"))
            {
                _logger.LogError("Nieautoryzowana próba usunięcia danych!", 403);
            }

            Console.WriteLine("--- Koniec przetwarzania ---\n");
        }
    }
}