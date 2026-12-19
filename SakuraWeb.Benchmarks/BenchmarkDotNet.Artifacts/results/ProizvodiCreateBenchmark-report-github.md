```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i5-1035G1 CPU 1.00GHz (Max: 1.19GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Job-SUGWQI : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

InvocationCount=1000  UnrollFactor=1  

```
| Method         | Mean     | Error   | StdDev   | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|--------------- |---------:|--------:|---------:|------:|--------:|--------:|-------:|----------:|------------:|
| CreateBaseline | 186.5 μs | 4.26 μs | 12.42 μs |  1.00 |    0.09 | 17.0000 | 4.0000 |  60.82 KB |        1.00 |
