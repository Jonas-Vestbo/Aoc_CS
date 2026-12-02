using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Jobs;

/// <summary>
/// Models how the code runs in a long-lived ASP.NET Core app on IIS:
/// - JIT with tiered compilation + dynamic PGO (the defaults; BenchmarkDotNet warms up until
///   the code has been recompiled to its final optimized form, so we measure steady state),
/// - Server GC with concurrent/background GC (the ASP.NET Core default),
/// - allocations per call (MemoryDiagnoser): under load, allocations mean GC pauses,
/// - P95 alongside the mean, because tail latency is what users feel.
/// </summary>
public class ServerConfig : ManualConfig
{
    /// <summary>Set by --quick: fewer iterations, for a fast sanity check while coding.</summary>
    public static bool Quick { get; set; }

    public ServerConfig()
    {
        AddJob((Quick ? Job.ShortRun : Job.Default)
            .WithGcServer(true)
            .WithGcConcurrent(true)
            .WithId("IIS-like (JIT, Server GC)"));
        AddDiagnoser(MemoryDiagnoser.Default);
        AddColumn(StatisticColumn.P95);
        AddLogicalGroupRules(BenchmarkLogicalGroupRule.ByCategory);
        HideColumns(Column.Error, Column.StdDev);
    }
}
