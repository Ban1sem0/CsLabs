using System;
internal class Program
{
    private static Monitor monitorData = new Monitor();
    private static void Main()
    {
        ServerMonitor server = new ServerMonitor();
        server.DataReceived += OnDataReceived;
        Console.WriteLine("Мониторинг запущен.");
        Console.WriteLine("Для завершения нажмите Enter.");
        server.Start();
        Console.ReadLine();
        server.Stop();
        Console.WriteLine("Мониторинг остановлен.");
    }
    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        monitorData.AddMeasurement(cpu, ram, temperature);
        Console.Clear();
        Console.WriteLine("МОНИТОРИНГ СЕРВЕРА");
        Console.WriteLine();
        Console.WriteLine($"CPU: {Math.Round(cpu)}%");
        Console.WriteLine(Monitor.RenderGraph((int)Math.Round(cpu)));
        Console.WriteLine();
        Console.WriteLine($"RAM: {Math.Round(ram)}%");
        Console.WriteLine(Monitor.RenderGraph((int)Math.Round(ram)));
        Console.WriteLine();
        Console.WriteLine($"Температура: {Math.Round(temperature)} °C");
        Console.WriteLine(Monitor.RenderGraph((int)Math.Round(temperature)));
        Console.WriteLine();
        Console.WriteLine($"Количество измерений: {monitorData.Count}/20");
    }
}