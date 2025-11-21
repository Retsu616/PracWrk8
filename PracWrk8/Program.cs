using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    // Опис змінних:
    // stepsA, stepsB - кількість кроків у задачах
    // delayA, delayB - затримки (ms) після кожного кроку
    // sw - секундомір для вимірювання загального часу

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Демонстрація різниці синхронного та асинхронного виконання");
        Console.Write("Введіть кількість кроків для задачі A: ");
        if (!int.TryParse(Console.ReadLine(), out int stepsA)) stepsA = 6;
        Console.Write("Введіть затримку (ms) для задачі A: ");
        if (!int.TryParse(Console.ReadLine(), out int delayA)) delayA = 500;

        Console.Write("Введіть кількість кроків для задачі B: ");
        if (!int.TryParse(Console.ReadLine(), out int stepsB)) stepsB = 8;
        Console.Write("Введіть затримку (ms) для задачі B: ");
        if (!int.TryParse(Console.ReadLine(), out int delayB)) delayB = 300;

        Console.WriteLine();
        Console.WriteLine("---- СИНХРОННЕ ВИКОНАННЯ ----");
        RunSynchronous(stepsA, delayA, stepsB, delayB);

        Console.WriteLine();
        Console.WriteLine("---- АСИНХРОННЕ ВИКОНАННЯ ----");
        RunAsynchronous(stepsA, delayA, stepsB, delayB).Wait();

        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }

    // Задача A: імітує роботу з затримкою, друкує свої кроки з мітками часу
    static void TaskA(int steps, int delayMs)
    {
        for (int i = 1; i <= steps; i++)
        {
            Console.WriteLine($"{Timestamp()} [A] Крок {i}/{steps} — початок");         
            Thread.Sleep(delayMs);
            Console.WriteLine($"{Timestamp()} [A] Крок {i}/{steps} — кінець");
        }
    }

    // Задача B: аналогічно
    static void TaskB(int steps, int delayMs)
    {
        for (int i = 1; i <= steps; i++)
        {
            Console.WriteLine($"{Timestamp()} [B] Крок {i}/{steps} — початок");
            Thread.Sleep(delayMs);
            Console.WriteLine($"{Timestamp()} [B] Крок {i}/{steps} — кінець");
        }
    }

    // Синхронний запуск: виконуємо A потім B
    static void RunSynchronous(int stepsA, int delayA, int stepsB, int delayB)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            TaskA(stepsA, delayA); // блокує основний потік до завершення
            TaskB(stepsB, delayB); // виконається після завершення A

            sw.Stop();
            Console.WriteLine($"[СИНХРОННО] Всього часу: {sw.Elapsed.TotalSeconds:F2} с");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка (синхронно): " + ex.Message);
        }
    }

    // Асинхронний запуск: запускаємо обидві задачі в паралельних задачах і чекаємо обох
    static async Task RunAsynchronous(int stepsA, int delayA, int stepsB, int delayB)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            // Запускаємо дві роботи одночасно
            Task tA = Task.Run(() => TaskA(stepsA, delayA));
            Task tB = Task.Run(() => TaskB(stepsB, delayB));
            
            await Task.WhenAll(tA, tB);

            sw.Stop();
            Console.WriteLine($"[АСИНХРОННО] Всього часу: {sw.Elapsed.TotalSeconds:F2} с");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка (асинхронно): " + ex.Message);
        }
    }
    static string Timestamp()
    {
        return DateTime.Now.ToString("HH:mm:ss.fff");
    }
}
