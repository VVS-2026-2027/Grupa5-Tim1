```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
Intel Core i7-8665U CPU 1.90GHz (Max: 2.11GHz) (Coffee Lake), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method            | Mean      | Error    | StdDev   | Median    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------ |----------:|---------:|---------:|----------:|------:|--------:|-------:|----------:|------------:|
| PreporukaBaseline | 103.22 μs | 1.917 μs | 1.882 μs | 103.08 μs |  1.00 |    0.03 | 9.7656 |     41 KB |        1.00 |
| Preporuka1        |  90.81 μs | 1.683 μs | 3.799 μs |  89.33 μs |  0.88 |    0.04 | 8.7891 |  37.63 KB |        0.92 |
