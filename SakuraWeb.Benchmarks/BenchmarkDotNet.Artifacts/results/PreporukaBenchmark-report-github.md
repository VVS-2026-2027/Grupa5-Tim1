```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
Intel Core i7-8665U CPU 1.90GHz (Max: 2.11GHz) (Coffee Lake), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method            | Mean     | Error   | StdDev  | Ratio | RatioSD | Gen0    | Gen1    | Allocated | Alloc Ratio |
|------------------ |---------:|--------:|--------:|------:|--------:|--------:|--------:|----------:|------------:|
| PreporukaBaseline | 285.7 μs | 4.43 μs | 3.70 μs |  1.00 |    0.02 | 75.6836 |  0.9766 | 309.78 KB |        1.00 |
| Preporuka1        | 215.7 μs | 1.52 μs | 1.27 μs |  0.76 |    0.01 | 51.2695 | 10.2539 | 210.59 KB |        0.68 |
| Preporuka2        | 119.9 μs | 1.04 μs | 0.93 μs |  0.42 |    0.01 | 28.3203 |  2.4414 | 116.03 KB |        0.37 |
| Preporuka3        | 107.3 μs | 1.20 μs | 1.13 μs |  0.38 |    0.01 | 15.6250 |  0.9766 |   65.5 KB |        0.21 |
