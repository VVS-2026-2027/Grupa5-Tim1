```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
Intel Core i7-8665U CPU 1.90GHz (Max: 2.11GHz) (Coffee Lake), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method            | Mean      | Error    | StdDev    | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------ |----------:|---------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| PreporukaBaseline | 119.19 μs | 4.892 μs | 14.115 μs | 114.77 μs |  1.01 |    0.16 | 9.7656 |     41 KB |        1.00 |
| Preporuka1        |  90.49 μs | 1.748 μs |  1.943 μs |  90.17 μs |  0.77 |    0.09 | 8.7891 |  37.63 KB |        0.92 |
| Preporuka2        |  91.65 μs | 1.698 μs |  2.643 μs |  91.93 μs |  0.78 |    0.09 | 8.7891 |  37.63 KB |        0.92 |
| Preporuka3        |  97.93 μs | 1.869 μs |  4.890 μs |  97.96 μs |  0.83 |    0.10 | 8.7891 |  37.87 KB |        0.92 |
