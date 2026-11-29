using System.Text;

namespace dz;

internal class Program
{
    private record StepResult(int ThreadId, int Iteration, long N1, long N2, int EvenCount);

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool running = true;
        while (running)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("     СИНХРОНІЗАЦІЯ ТА КОНКУРЕНТНИЙ ДОСТУП ДО РЕСУРСІВ     ");
            Console.WriteLine("              (3 ПАРАЛЕЛЬНІ ПОТОКИ ПО 10 ІТЕРАЦІЙ)        ");
            Console.WriteLine("==========================================================");
            Console.WriteLine("1. Запустити паралельний розрахунок чисел Фібоначчі");
            Console.WriteLine("2. Запустити двічі для перевірки ідентичності результатів");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("==========================================================");
            Console.Write("Оберіть дію: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    RunMultithreadedCalculation();
                    break;
                case "2":
                    RunDoubleCheck();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Завершення роботи.");
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nНатисніть Enter для повернення в меню...");
                Console.ReadLine();
                try { Console.Clear(); } catch { }
            }
        }
    }

    private static List<StepResult> RunMultithreadedCalculation()
    {
        Console.WriteLine("Запуск 3-ох паралельних потоків (кожен виконує по 10 ітерацій)...\n");

        var counter = new FibonacciCounter();
        var results = new List<StepResult>();
        var resultsLock = new object();

        var threads = new Thread[3];

        for (int i = 0; i < 3; i++)
        {
            int threadId = i + 1;
            threads[i] = new Thread(() =>
            {
                for (int iter = 0; iter < 10; iter++)
                {
                    var (iteration, n1, n2, evenCount) = counter.Step();

                    lock (resultsLock)
                    {
                        results.Add(new StepResult(threadId, iteration, n1, n2, evenCount));
                    }

                    Thread.Sleep(5);
                }
            })
            {
                Name = $"Thread-{threadId}"
            };
        }

        foreach (var t in threads)
        {
            t.Start();
        }

        foreach (var t in threads)
        {
            t.Join();
        }

        var orderedResults = results.OrderBy(r => r.Iteration).ToList();

        Console.WriteLine("{0,-10} {1,-10} {2,-15} {3,-15} {4,-12}", "Потік", "Ітерація", "n1", "n2", "evenCount");
        Console.WriteLine(new string('-', 68));

        foreach (var r in orderedResults)
        {
            Console.WriteLine("{0,-10} {1,-10} {2,-15} {3,-15} {4,-12}", 
                $"Потік {r.ThreadId}", r.Iteration, r.N1, r.N2, r.EvenCount);
        }

        Console.WriteLine(new string('-', 68));
        Console.WriteLine($"Фінальний стан: n1 = {counter.n1}, n2 = {counter.n2}, evenCount = {counter.evenCount}");
        Console.WriteLine($"Всього виконано ітерацій: {orderedResults.Count}");

        return orderedResults;
    }

    private static void RunDoubleCheck()
    {
        Console.WriteLine("=== ТЕСТУВАННЯ НА ІДЕНТИЧНІСТЬ РЕЗУЛЬТАТІВ ПРИ РІЗНИХ ЗАПУСКАХ ===\n");

        Console.WriteLine("--- Перший запуск ---");
        var run1 = RunMultithreadedCalculation();

        Console.WriteLine("\n--- Другий запуск ---");
        var run2 = RunMultithreadedCalculation();

        bool identical = true;
        for (int i = 0; i < Math.Min(run1.Count, run2.Count); i++)
        {
            if (run1[i].Iteration != run2[i].Iteration ||
                run1[i].N1 != run2[i].N1 ||
                run1[i].N2 != run2[i].N2 ||
                run1[i].EvenCount != run2[i].EvenCount)
            {
                identical = false;
                break;
            }
        }

        Console.WriteLine("\n" + new string('=', 68));
        if (identical && run1.Count == 30 && run2.Count == 30)
        {
            Console.WriteLine("РЕЗУЛЬТАТ: Всі 30 ітерацій обох запусків повністю ІДЕНТИЧНІ!");
            Console.WriteLine("Синхронізація (Monitor + Interlocked) працює коректно та детерміновано.");
        }
        else
        {
            Console.WriteLine("РЕЗУЛЬТАТ: Виявлено розбіжності між запусками.");
        }
        Console.WriteLine(new string('=', 68));
    }
}
