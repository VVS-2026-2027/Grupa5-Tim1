```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
Intel Core i7-8665U CPU 1.90GHz (Max: 2.11GHz) (Coffee Lake), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method            | Mean      | Error    | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------ |----------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| PreporukaBaseline | 101.95 μs | 1.281 μs | 1.070 μs |  1.00 |    0.01 | 9.7656 |  41.04 KB |        1.00 |
| Preporuka1        |  90.05 μs | 1.800 μs | 2.638 μs |  0.88 |    0.03 | 8.7891 |  37.67 KB |        0.92 |
| Preporuka2        |  88.37 μs | 0.832 μs | 0.737 μs |  0.87 |    0.01 | 8.7891 |  37.67 KB |        0.92 |
