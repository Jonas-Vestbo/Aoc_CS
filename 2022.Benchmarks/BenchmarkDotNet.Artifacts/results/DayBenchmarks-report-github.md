```

BenchmarkDotNet v0.16.0-preview.2, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
AMD Ryzen 7 PRO 8840U w/ Radeon 780M Graphics 2.12GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 61.46 GB Total, 32.09 GB Available
.NET SDK 11.0.100
  [Host]                    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  IIS-like (JIT, Server GC) : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=IIS-like (JIT, Server GC)  Concurrent=True  Server=True  
IterationCount=3  LaunchCount=1  WarmupCount=3  

```
| Method           | Day             | Mean      | P95       | Allocated |
|----------------- |---------------- |----------:|----------:|----------:|
| Part1_Concurrent | _2022.Days.Day1 |  2.014 μs |  2.029 μs |      29 B |
| Part2_Concurrent | _2022.Days.Day1 |  2.093 μs |  2.178 μs |      29 B |
|                  |                 |           |           |           |
| Part1            | _2022.Days.Day1 | 14.424 μs | 14.450 μs |      24 B |
| Part2            | _2022.Days.Day1 | 14.682 μs | 14.908 μs |      24 B |
