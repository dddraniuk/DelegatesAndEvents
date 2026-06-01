using System;

namespace DelegatesAndEvents
{
    public static class CustomDelegateAndMulticast
    {
        public delegate void Logger(string level, string message);

        public static void Execute()
        {
            Console.WriteLine("=== Завдання 3.1: Власний делегат та мультикаст ===");

            Logger all = ConsoleLog;
            all += FileLog;
            all += NetworkLog;

            Console.WriteLine("--- Виклик повного ланцюга мультикаст-делегату ---");
            all("INFO", "Система успішно ініціалізована.");

            Console.WriteLine("\n--- Видалення FileLog через оператор -= ---");
            all -= FileLog;

            Console.WriteLine("\n--- Виклик делегату після видалення одного обробника ---");
            all("WARNING", "Ресурс вичерпано на 80%.");

            Console.WriteLine("\n--- Перевірка залишку методів через GetInvocationList() ---");
            Delegate[] invocationList = all.GetInvocationList();
            foreach (Delegate d in invocationList)
            {
                Console.WriteLine($"Залишився метод: {d.Method.Name}");
            }
        }

        private static void ConsoleLog(string level, string message)
        {
            Console.WriteLine($"[Console] [{level}]: {message}");
        }

        private static void FileLog(string level, string message)
        {
            Console.WriteLine($"[File Simulation] [{level}]: {message} (записано в log.txt)");
        }

        private static void NetworkLog(string level, string message)
        {
            Console.WriteLine($"[Network Simulation] [{level}]: {message} (надіслано на сервер)");
        }
    }
}