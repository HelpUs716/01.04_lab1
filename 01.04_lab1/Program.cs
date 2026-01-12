using System;
using System.Collections.Generic;
using System.Threading;

namespace ThreadCollectionExample
{
    class Program
    {
        static void Main(string[] args)
        {
            var items = new List<object>
            {
                "Привет, мир!",
                2026,
                DateTime.Now,
                Math.PI,
                new { Name = "Анонимный объект" }
            };
            Thread workerThread = new Thread(() => ProcessItems(items));

            workerThread.Start();

            workerThread.Join();

            Console.WriteLine("\nОсновной поток завершён. Нажмите любую клавишу...");
            Console.ReadKey();
        }
        static void ProcessItems(IEnumerable<object> collection)
        {
            Console.WriteLine("Поток начал обработку:");
            foreach (var item in collection)
            {
                Console.WriteLine(item?.ToString() ?? "null");
            }
            Console.WriteLine("Поток завершил обработку.");
        }
    }
}