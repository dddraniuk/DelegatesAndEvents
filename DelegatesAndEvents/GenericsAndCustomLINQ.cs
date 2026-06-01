using System;
using System.Collections.Generic;

namespace DelegatesAndEvents
{
    public static class GenericsAndCustomLINQ
    {
        public static T[] Filter<T>(T[] arr, Predicate<T> pred)
        {
            List<T> resultList = new List<T>();
            foreach (T item in arr)
            {
                if (pred(item)) 
                {
                    resultList.Add(item);
                }
            }
            return resultList.ToArray();
        }

        public static R[] Transform<T, R>(T[] arr, Func<T, R> selector)
        {
            R[] resultArray = new R[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                resultArray[i] = selector(arr[i]); 
            }
            return resultArray;
        }

        public static Func<T, bool> And<T>(Predicate<T> a, Predicate<T> b)
        {
            return item => a(item) && b(item);
        }

        public static void Execute()
        {
            Console.WriteLine("=== Завдання 3.4: Делегат як параметр та повернення ===");

            Console.WriteLine("\n--- 1. Тестування Filter та комбінатора And (Парні І > 10) ---");
            int[] numbers = { 2, 5, 8, 10, 12, 14, 15, 20, 23, 30 };
            Console.WriteLine("Вхідний масив чисел: " + string.Join(", ", numbers));

            Predicate<int> isEven = x => x % 2 == 0;
            Predicate<int> isGreaterThan10 = x => x > 10;

            Func<int, bool> combinedCondition = And(isEven, isGreaterThan10);

            Predicate<int> finalPredicate = new Predicate<int>(combinedCondition);

            int[] filteredNumbers = Filter(numbers, finalPredicate);
            Console.WriteLine("Результат фільтрації (парні й > 10): " + string.Join(", ", filteredNumbers));


            Console.WriteLine("\n--- 2. Тестування Transform (Конвертація рядків у їх довжини) ---");
            string[] words = { "C#", ".NET", "Delegate", "Lambda", "Stanislav", "VisualStudio" };
            Console.WriteLine("Вхідний масив рядків: " + string.Join(", ", words));

            int[] wordLengths = Transform(words, s => s.Length);

            Console.WriteLine("Результат трансформації (довжини слів): " + string.Join(", ", wordLengths));

            Console.WriteLine("\nДетальна відповідність трансформації:");
            for (int i = 0; i < words.Length; i++)
            {
                Console.WriteLine($"   Рядок \"{words[i]}\" -> довжина: {wordLengths[i]}");
            }
        }
    }
}