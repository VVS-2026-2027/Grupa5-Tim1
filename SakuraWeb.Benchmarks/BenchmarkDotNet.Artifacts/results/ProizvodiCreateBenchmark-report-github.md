```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i5-1035G1 CPU 1.00GHz (Max: 1.19GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Job-SUGWQI : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

InvocationCount=1000  UnrollFactor=1  

```
| Method         | Mean      | Error    | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------- |----------:|---------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| CreateBaseline | 136.62 μs | 6.930 μs | 19.773 μs | 127.40 μs |  1.02 |    0.19 | 17.0000 | 4.0000 | 3.0000 |  60.83 KB |        1.00 |
| Create1        | 108.62 μs | 2.166 μs |  3.036 μs | 107.38 μs |  0.81 |    0.10 | 14.0000 | 3.0000 | 2.0000 |  54.31 KB |        0.89 |
| Create2        | 109.40 μs | 1.955 μs |  1.829 μs | 110.15 μs |  0.82 |    0.10 | 14.0000 | 3.0000 | 2.0000 |  54.27 KB |        0.89 |
| Create3        |  99.26 μs | 1.954 μs |  2.250 μs |  99.31 μs |  0.74 |    0.09 | 14.0000 | 3.0000 | 2.0000 |  52.13 KB |        0.86 |
