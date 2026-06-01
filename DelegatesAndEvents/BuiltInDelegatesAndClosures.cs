using System;
using System.Collections.Generic;
using System.Linq;

namespace DelegatesAndEvents
{
    public static class BuiltInDelegatesAndClosures
    {
        public static void Execute()
        {
            Console.WriteLine("=== Завдання 3.2: Func, Action, Predicate та лямбди ===");

           
            Console.WriteLine("\n--- 1. Масив Func<int, int, int> для арифметичних операцій ---");
            Func<int, int, int>[] operations = new Func<int, int, int>[4]
            {
                (a, b) => a + b, 
                (a, b) => a - b, 
                (a, b) => a * b, 
                (a, b) => b != 0 ? a / b : 0 
            };

            string[] opNames = { "Add (Додавання)", "Sub (Віднімання)", "Mul (Множення)", "Div (Ділення)" };
            int left = 10;
            int right = 3;

            for (int i = 0; i < operations.Length; i++)
            {
                int result = operations[i](left, right);
                Console.WriteLine($"Операція {opNames[i]} для чисел {left} і {right} = {result}");
            }

            
            Console.WriteLine("\n--- 2. Робота з Predicate<string> та фільтрація списків ---");
            Predicate<string> IsEmail = s => s.Contains("@");
            Predicate<string> IsPhone = s => s.All(c => char.IsDigit(c) || c == '+') && s.Length > 0;
            Predicate<string> IsLong = s => s.Length > 10;

            List<string> inputs = new List<string>
            {
                "student@e-u.edu.ua",
                "+380501234567",
                "SimpleText",
                "abc",
                "asdsdddfasffffaaaf test",
                "bad_email.com"
            };

            Console.WriteLine("Початковий список елементів: " + string.Join(", ", inputs));
            Console.WriteLine("Фільтрація за IsEmail: " + string.Join(", ", inputs.FindAll(IsEmail)));
            Console.WriteLine("Фільтрація за IsPhone: " + string.Join(", ", inputs.FindAll(IsPhone)));
            Console.WriteLine("Фільтрація за IsLong:  " + string.Join(", ", inputs.FindAll(IsLong)));

            
            Console.WriteLine("\n--- 3. Мультикаст Action<string> та виклик 5 повідомлень ---");
            Action<string> loggers = msg => Console.WriteLine($"   [Екранний модуль]: {msg}");
            loggers += msg => Console.WriteLine($"   [Симуляція файлу]: Записано рядок '{msg}'");
            loggers += msg => Console.WriteLine($"   [Симуляція мережі]: Надіслано пакет з текстом '{msg}'");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Виклик мультикасту для повідомлення №{i}:");
                loggers($"Повідомлення системного моніторингу №{i}");
            }

           
            Console.WriteLine("\n--- 4. Робота із замиканням (функція MakeAdder) ---");
            Func<int, Func<int, int>> MakeAdder = n => x => x + n;

            var add5 = MakeAdder(5);
            int closureResult = add5(10);

            Console.WriteLine($"Результат виконання системи MakeAdder(5)(10) = {closureResult}");
            Console.WriteLine($"Перевірка виконання умови (MakeAdder(5)(10) == 15): {closureResult == 15}");
        }
    }
}