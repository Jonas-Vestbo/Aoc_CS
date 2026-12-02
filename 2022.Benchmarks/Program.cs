using BenchmarkDotNet.Running;

// Run all benchmarks (IIS-like setup, ~1.5 min):
//   dotnet run -c Release -- --filter '*'
// Quick check (same server setup, fewer iterations, less precise, ~20 s):
//   dotnet run -c Release -- --filter '*' --quick
// Only some benchmarks:
//   dotnet run -c Release -- --filter '*Part1*'
//   dotnet run -c Release -- --filter '*' --anyCategories single        (latency only)
//   dotnet run -c Release -- --filter '*' --anyCategories concurrent    (throughput only)
// Results are also written to BenchmarkDotNet.Artifacts/results/.

ServerConfig.Quick = args.Contains("--quick");
args = args.Where(a => a != "--quick").ToArray();

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
