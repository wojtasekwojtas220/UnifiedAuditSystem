using System;

namespace UnifiedAuditSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "UnifiedAuditSystem - Adapter Pattern Demo";

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SYSTEM AUDYTU (Wzorzec Adapter) ===");
                Console.WriteLine("1. Użyj Nowoczesnego Loggera (SimpleConsoleLogger)");
                Console.WriteLine("2. Użyj Adaptera do Legacy System (XmlToAuditAdapter)");
                Console.WriteLine("3. Wyjście");
                Console.Write("\nWybierz opcję: ");

                string choice = Console.ReadLine();
                if (choice == "3") break;

                IAuditLogger selectedLogger = null;

                switch (choice)
                {
                    case "1":
                        selectedLogger = new SimpleConsoleLogger();
                        Console.WriteLine("\n[System] Wybrano: Standardowy Logger.");
                        break;
                    case "2":
                        // Klient wybiera adapter, który pod spodem uruchamia Legacy System
                        selectedLogger = new XmlToAuditAdapter();
                        Console.WriteLine("\n[System] Wybrano: Adapter Legacy XML.");
                        break;
                    default:
                        continue;
                }

                // Przekazujemy wybrany logger do logiki biznesowej
                AuditManager manager = new AuditManager(selectedLogger);

                // Pobranie danych testowych od użytkownika
                Console.Write("\nPodaj nazwę użytkownika: ");
                string user = Console.ReadLine();
                Console.Write("Podaj akcję (wpisz 'delete' aby wywołać błąd): ");
                string action = Console.ReadLine();

                // Uruchomienie logiki
                manager.ProcessUserAction(user, action);

                Console.WriteLine("Naciśnij dowolny klawisz, aby wrócić do menu...");
                Console.ReadKey();
            }
        }
    }
}