using NUnit.Framework;

public class MonitorTests
{
    [Test]
    public void AddMeasurement_SavesValues()
    {
        Monitor monitor = new Monitor();

        monitor.AddMeasurement(35, 42, 48);

        Assert.That(monitor.CpuHistory[0], Is.EqualTo(35));
        Assert.That(monitor.RamHistory[0], Is.EqualTo(42));
        Assert.That(monitor.TemperatureHistory[0], Is.EqualTo(48));

        Assert.That(monitor.Count, Is.EqualTo(1));
    }

    [Test]
    public void AddMeasurement_RoundsValues()
    {
        Monitor monitor = new Monitor();

        monitor.AddMeasurement(35.7, 42.3, 48.8);

        Assert.That(monitor.CpuHistory[0], Is.EqualTo(36));
        Assert.That(monitor.RamHistory[0], Is.EqualTo(42));
        Assert.That(monitor.TemperatureHistory[0], Is.EqualTo(49));
    }

    [Test]
    public void AddMeasurement_IncreasesCount()
    {
        Monitor monitor = new Monitor();

        monitor.AddMeasurement(10, 20, 30);
        monitor.AddMeasurement(40, 50, 60);
        monitor.AddMeasurement(70, 80, 90);

        Assert.That(monitor.Count, Is.EqualTo(3));
    }

    [Test]
    public void AddMeasurement_StoresTwentyMeasurements()
    {
        Monitor monitor = new Monitor();

        for (int i = 1; i <= 20; i++)
        {
            monitor.AddMeasurement(i, i, i);
        }

        Assert.That(monitor.Count, Is.EqualTo(20));

        Assert.That(monitor.CpuHistory[0], Is.EqualTo(1));
        Assert.That(monitor.CpuHistory[19], Is.EqualTo(20));
    }

    [Test]
    public void AddMeasurement_RemovesOldestMeasurement()
    {
        Monitor monitor = new Monitor();

        for (int i = 1; i <= 21; i++)
        {
            monitor.AddMeasurement(i, i + 100, i + 200);
        }

        Assert.That(monitor.Count, Is.EqualTo(20));

        Assert.That(monitor.CpuHistory[0], Is.EqualTo(2));
        Assert.That(monitor.CpuHistory[19], Is.EqualTo(21));

        Assert.That(monitor.RamHistory[0], Is.EqualTo(102));
        Assert.That(monitor.RamHistory[19], Is.EqualTo(121));

        Assert.That(monitor.TemperatureHistory[0], Is.EqualTo(202));
        Assert.That(monitor.TemperatureHistory[19], Is.EqualTo(221));
    }

    [Test]
    public void RenderGraph_ReturnsTwentyCharacters()
    {
        string graph = Monitor.RenderGraph(50);

        Assert.That(graph.Length, Is.EqualTo(20));
    }

    [Test]
    public void RenderGraph_ShowsCorrectNumberOfSymbols()
    {
        string graph = Monitor.RenderGraph(50);

        Assert.That(graph, Is.EqualTo("##########.........."));
    }

    [Test]
    public void RenderGraph_ZeroValueReturnsDots()
    {
        string graph = Monitor.RenderGraph(0);

        Assert.That(graph, Is.EqualTo("...................."));
    }

    [Test]
    public void RenderGraph_MaximumValueReturnsHashes()
    {
        string graph = Monitor.RenderGraph(100);

        Assert.That(graph, Is.EqualTo("####################"));
    }

    [Test]
    public void RenderGraph_DoesNotExceedTwentyCharacters()
    {
        string graph = Monitor.RenderGraph(150);

        Assert.That(graph.Length, Is.EqualTo(20));
        Assert.That(graph, Is.EqualTo("####################"));
    }
}
