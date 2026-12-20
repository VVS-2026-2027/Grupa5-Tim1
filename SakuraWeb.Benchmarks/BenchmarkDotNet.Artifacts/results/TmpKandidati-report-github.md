```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i5-1035G1 CPU 1.00GHz (Max: 1.19GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Job-QDEKQG : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

InvocationCount=1000  MaxIterationCount=150  MinIterationCount=60  
UnrollFactor=1  

```
| Method                | Mean     | Error   | StdDev   | Median   | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|---------------------- |---------:|--------:|---------:|---------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| Original              | 198.0 μs | 4.64 μs | 16.69 μs | 194.6 μs |  1.01 |    0.12 | 16.0000 | 3.0000 | 2.0000 |   60.3 KB |        1.00 |
| JedanSave_AddRange    | 191.0 μs | 3.78 μs | 10.03 μs | 190.0 μs |  0.97 |    0.09 | 17.0000 | 3.0000 | 2.0000 |  61.85 KB |        1.03 |
| DvaSave_BezAutoDetect | 160.1 μs | 3.01 μs |  7.55 μs | 157.3 μs |  0.81 |    0.08 | 14.0000 | 3.0000 | 2.0000 |  53.79 KB |        0.89 |
