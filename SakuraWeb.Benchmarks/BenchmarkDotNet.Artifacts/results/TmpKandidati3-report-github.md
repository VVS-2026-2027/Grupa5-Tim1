```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i5-1035G1 CPU 1.00GHz (Max: 1.19GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Job-QDEKQG : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

InvocationCount=1000  MaxIterationCount=150  MinIterationCount=60  
UnrollFactor=1  

```
| Method            | Mean     | Error   | StdDev   | Median   | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|------------------ |---------:|--------:|---------:|---------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| Create2           | 160.2 μs | 3.49 μs | 12.18 μs | 156.7 μs |  1.01 |    0.10 | 14.0000 | 3.0000 |      - |  53.74 KB |        1.00 |
| ClearPoslijePrvog | 126.7 μs | 2.17 μs |  4.66 μs | 125.9 μs |  0.80 |    0.06 | 14.0000 | 3.0000 | 2.0000 |   51.6 KB |        0.96 |
| BezTransakcije    | 159.4 μs | 3.18 μs |  7.43 μs | 158.6 μs |  1.00 |    0.08 | 14.0000 | 3.0000 | 2.0000 |  53.74 KB |        1.00 |
| Nizovi            | 215.5 μs | 8.92 μs | 31.49 μs | 206.1 μs |  1.35 |    0.22 | 14.0000 | 3.0000 | 2.0000 |  53.45 KB |        0.99 |
| BezPracenjaVeza   | 183.6 μs | 5.50 μs | 19.13 μs | 181.9 μs |  1.15 |    0.14 | 14.0000 | 3.0000 |      - |  51.89 KB |        0.97 |
