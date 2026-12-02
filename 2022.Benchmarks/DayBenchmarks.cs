using BenchmarkDotNet.Attributes;
using _2022.Days;

[Config(typeof(ServerConfig))]
public class DayBenchmarks
{
    /// <summary>Number of simulated requests per concurrent benchmark invocation.</summary>
    private const int Requests = 1024;

    // Every IDay in the solutions project is benchmarked automatically.
    public static IEnumerable<IDay> Days() =>
        typeof(IDay).Assembly.GetTypes()
            .Where(t => typeof(IDay).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
            .Select(t => (IDay)Activator.CreateInstance(t)!)
            .OrderBy(d => d.Number);

    [ParamsSource(nameof(Days))]
    public IDay Day { get; set; } = null!;

    private byte[] _input = null!;

    [GlobalSetup]
    public void Setup()
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Inputs", $"day{Day.Number:D2}.txt");
        _input = File.ReadAllBytes(file);
    }

    // ---- Latency: one request, one call, nothing else running.

    [Benchmark, BenchmarkCategory("single")]
    public object Part1() => Day.Part1(_input);

    [Benchmark, BenchmarkCategory("single")]
    public object Part2() => Day.Part2(_input);

    // ---- Throughput under load: many requests at once on all cores, the way a busy server
    //      calls the library. Reported time is per request (total / Requests). If this is much
    //      worse than "single" divided by the core count, the code doesn't scale (usually
    //      allocations/GC or shared state).

    [Benchmark(OperationsPerInvoke = Requests), BenchmarkCategory("concurrent")]
    public void Part1_Concurrent() => Parallel.For(0, Requests, _ => Day.Part1(_input));

    [Benchmark(OperationsPerInvoke = Requests), BenchmarkCategory("concurrent")]
    public void Part2_Concurrent() => Parallel.For(0, Requests, _ => Day.Part2(_input));
}
