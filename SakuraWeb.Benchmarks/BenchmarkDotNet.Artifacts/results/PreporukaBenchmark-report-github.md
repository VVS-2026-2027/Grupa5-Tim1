```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
Intel Core i7-8665U CPU 1.90GHz (Max: 2.11GHz) (Coffee Lake), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method            | Mean     | Error    | StdDev   | Median   | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------ |---------:|---------:|---------:|---------:|------:|--------:|--------:|-------:|----------:|------------:|
| PreporukaBaseline | 415.6 μs |  8.05 μs |  7.53 μs | 414.9 μs |  1.00 |    0.02 | 75.1953 | 1.9531 | 309.78 KB |        1.00 |
| Preporuka1        | 293.5 μs |  5.23 μs |  6.80 μs | 292.7 μs |  0.71 |    0.02 | 50.7813 | 9.7656 | 210.55 KB |        0.68 |
| Preporuka2        | 251.0 μs | 20.35 μs | 58.40 μs | 234.6 μs |  0.60 |    0.14 | 28.3203 |      - | 115.74 KB |        0.37 |
| Preporuka3        | 201.2 μs | 14.57 μs | 42.95 μs | 184.4 μs |  0.48 |    0.10 | 15.6250 |      - |  65.69 KB |        0.21 |
