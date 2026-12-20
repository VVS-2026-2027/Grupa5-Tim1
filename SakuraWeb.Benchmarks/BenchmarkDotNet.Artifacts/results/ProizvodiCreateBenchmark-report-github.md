```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i5-1035G1 CPU 1.00GHz (Max: 1.19GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Job-SUGWQI : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

InvocationCount=1000  UnrollFactor=1  

```
| Method         | Mean     | Error   | StdDev   | Median   | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|--------------- |---------:|--------:|---------:|---------:|------:|--------:|--------:|-------:|----------:|------------:|
| CreateBaseline | 177.4 μs | 3.86 μs | 11.26 μs | 174.3 μs |  1.00 |    0.09 | 17.0000 | 4.0000 |  60.82 KB |        1.00 |
| Create1        | 142.2 μs | 2.23 μs |  2.19 μs | 141.6 μs |  0.80 |    0.05 | 14.0000 | 3.0000 |  54.31 KB |        0.89 |
| Create2        | 141.3 μs | 2.77 μs |  4.55 μs | 141.1 μs |  0.80 |    0.05 | 14.0000 | 3.0000 |  54.26 KB |        0.89 |
