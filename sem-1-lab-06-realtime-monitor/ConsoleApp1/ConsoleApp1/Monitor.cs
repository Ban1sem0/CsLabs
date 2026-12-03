using System;
public class Monitor
{
    public int[] CpuHistory = new int[20];
    public int[] RamHistory = new int[20];
    public int[] TemperatureHistory = new int[20];
    public int Count = 0;
    public void AddMeasurement(double cpu, double ram, double temperature)
    {
        if (Count < 20)
        {
            CpuHistory[Count] = (int)Math.Round(cpu);
            RamHistory[Count] = (int)Math.Round(ram);
            TemperatureHistory[Count] = (int)Math.Round(temperature);
            Count++;
        }
        else
        {
            for (int i = 0; i < 19; i++)
            {
                CpuHistory[i] = CpuHistory[i + 1];
                RamHistory[i] = RamHistory[i + 1];
                TemperatureHistory[i] = TemperatureHistory[i + 1];
            }
            CpuHistory[19] = (int)Math.Round(cpu);
            RamHistory[19] = (int)Math.Round(ram);
            TemperatureHistory[19] = (int)Math.Round(temperature);
        }
    }
    public static string RenderGraph(int value)
    {
        int filled = (int)Math.Round(value / 5.0);
        if (filled < 0)
        {
            filled = 0;
        }
        if (filled > 20)
        {
            filled = 20;
        }
        string graph = "";
        for (int i = 0; i < filled; i++)
        {
            graph += "#";
        }
        for (int i = filled; i < 20; i++)
        {
            graph += ".";
        }
        return graph;
    }
}