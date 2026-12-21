```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
Intel Core i7-8665U CPU 1.90GHz (Max: 2.11GHz) (Coffee Lake), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method            | Mean     | Error   | StdDev   | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------ |---------:|--------:|---------:|------:|--------:|--------:|-------:|----------:|------------:|
| PreporukaBaseline | 400.3 μs | 7.73 μs | 12.04 μs |  1.00 |    0.04 | 75.1953 | 1.9531 | 309.74 KB |        1.00 |
| Preporuka1        | 314.2 μs | 6.22 μs | 17.23 μs |  0.79 |    0.05 | 50.7813 | 9.7656 | 210.59 KB |        0.68 |
