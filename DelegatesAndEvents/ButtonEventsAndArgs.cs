using System;
using System.Collections.Generic;

namespace DelegatesAndEvents
{
    public class ButtonClickEventArgs : EventArgs
    {
        public string ButtonName { get; }
        public int ClickCount { get; }
        public DateTime DateTime { get; }

        public ButtonClickEventArgs(string buttonName, int clickCount, DateTime dateTime)
        {
            ButtonName = buttonName;
            ClickCount = clickCount;
            DateTime = dateTime;
        }
    }

    public class Button
    {
        private int _clickCount = 0;
        public string Name { get; }

        public event EventHandler<ButtonClickEventArgs> Clicked;

        public Button(string name)
        {
            Name = name;
        }

        public void Click()
        {
            _clickCount++;
            ButtonClickEventArgs args = new ButtonClickEventArgs(Name, _clickCount, DateTime.Now);

            Clicked?.Invoke(this, args);
        }
    }

    public static class ButtonEventsAndArgs
    {
        public static void Execute()
        {
            Console.WriteLine("=== Завдання 3.3: Подія та EventArgs ===");

            Button mainButton = new Button("SubmitButton");

            List<string> clickLog = new List<string>();

            int totalCounterFromClosure = 0;


            EventHandler<ButtonClickEventArgs> consoleHandler = (sender, e) =>
            {
                Console.WriteLine($"[Консольний обробник]: Кнопка '{e.ButtonName}' натиснута. Клік №{e.ClickCount} о {e.DateTime:HH:mm:ss}");
            };

            EventHandler<ButtonClickEventArgs> closureCounterHandler = (sender, e) =>
            {
                totalCounterFromClosure = e.ClickCount; 
            };

            EventHandler<ButtonClickEventArgs> listLogHandler = (sender, e) =>
            {
                clickLog.Add($"Запис: Кнопка {e.ButtonName}, Клік №{e.ClickCount}, Час: {e.DateTime:yyyy-MM-dd HH:mm:ss}");
            };

            mainButton.Clicked += consoleHandler;
            mainButton.Clicked += closureCounterHandler;
            mainButton.Clicked += listLogHandler;

            Console.WriteLine("\n--- Симуляція перших 5 кліків ---");
            for (int i = 0; i < 5; i++)
            {
                mainButton.Click();
                System.Threading.Thread.Sleep(200); 
            }

            Console.WriteLine($"\n[Результат замикання] Загальний лічильник кліків: {totalCounterFromClosure}");
            Console.WriteLine("\n--- Вміст колекції List<string> (Лог подій) ---");
            foreach (string logLine in clickLog)
            {
                Console.WriteLine(logLine);
            }

            Console.WriteLine("\n--- Відписка консольного обробника (mainButton.Clicked -= consoleHandler) ---");
            mainButton.Clicked -= consoleHandler;

            Console.WriteLine("\n--- Симуляція ще 2 кліків  ---");
            mainButton.Click();
            mainButton.Click();

            Console.WriteLine($"\n[Повторна перевірка] Загальний лічильник кліків : {totalCounterFromClosure}");
            Console.WriteLine($"Кількість записів у лозі: {clickLog.Count} (очікується 7)");
        }
    }
}