namespace sharpcalc;


using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        
        Console.WriteLine("1. СИНХРОН:");
        Stopwatch syncStopwatch = Stopwatch.StartNew();
        
        string result1 = ProcessData("Файл 1");
        Console.WriteLine(result1);
        
        string result2 = ProcessData("Файл 2");
        Console.WriteLine(result2);
        
        string result3 = ProcessData("Файл 3");
        Console.WriteLine(result3);
        
        syncStopwatch.Stop();
        Console.WriteLine($"Общее время синхронной обработки: {syncStopwatch.Elapsed.TotalSeconds:F2} секунд\n");
        
        //Асинхронность
        Console.WriteLine("2. АСИНХРОННость:");
        Stopwatch asyncStopwatch = Stopwatch.StartNew();
        
        Task<string> task1 = ProcessDataAsync("Файл 1");
        Task<string> task2 = ProcessDataAsync("Файл 2");
        Task<string> task3 = ProcessDataAsync("Файл 3");
        
        Console.WriteLine("Все задачи запущены одновременно...");
        
        List<Task<string>> tasks = new List<Task<string>> { task1, task2, task3 };
        
        while (tasks.Count > 0)
        {
            Task<string> completedTask = await Task.WhenAny(tasks);
            tasks.Remove(completedTask);
            
            string result = await completedTask;
            Console.WriteLine(result);
        }
        
        asyncStopwatch.Stop();
        Console.WriteLine($"Общее время асинхронной обработки: {asyncStopwatch.Elapsed.TotalSeconds:F2} секунд\n");
        
        Console.WriteLine("3. АСИНХРОННАЯ ОБРАБОТКА (С Task.WhenAll):");
        Stopwatch whenAllStopwatch = Stopwatch.StartNew();
        
        Task<string>[] allTasks = new Task<string>[]
        {
            ProcessDataAsync("Файл A"),
            ProcessDataAsync("Файл B"),
            ProcessDataAsync("Файл C")
        };
        
        Console.WriteLine("Все задачи запущены одновременно...");
        
        string[] results = await Task.WhenAll(allTasks);
        
        foreach (string result in results)
        {
            Console.WriteLine(result);
        }
        
        whenAllStopwatch.Stop();
        Console.WriteLine($"Общее время асинхронной обработки (WhenAll): {whenAllStopwatch.Elapsed.TotalSeconds:F2} секунд\n");

        Console.WriteLine($"Синхронная обработка: {syncStopwatch.Elapsed.TotalSeconds:F2} секунд");
        Console.WriteLine($"Асинхронная обработка: {asyncStopwatch.Elapsed.TotalSeconds:F2} секунд");
        Console.WriteLine($"Асинхронная обработка (WhenAll): {whenAllStopwatch.Elapsed.TotalSeconds:F2} секунд");
        
        double syncTime = syncStopwatch.Elapsed.TotalSeconds;
        double asyncTime = asyncStopwatch.Elapsed.TotalSeconds;
        double efficiency = (syncTime - asyncTime) / syncTime * 100;
        
        Console.WriteLine($"\nЭффективность асинхронного подхода: {efficiency:F1}%");
    }
    
    
    static string ProcessData(string dataName)
    {
        Console.WriteLine($"Начало синхронной обработки: {dataName}");
        Thread.Sleep(3000);

        return $"Обработка '{dataName}' завершена за 3 секунды";
    }
    
    
    static async Task<string> ProcessDataAsync(string dataName)
    {
        Console.WriteLine($"Начало асинхронной обработки: {dataName}");

        await Task.Delay(3000);

        return $"Обработка '{dataName}' завершена за 3 секунды";
    }
}
