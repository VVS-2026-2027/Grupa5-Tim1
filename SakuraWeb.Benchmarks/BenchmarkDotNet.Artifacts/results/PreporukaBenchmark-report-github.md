```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
Intel Core i7-8665U CPU 1.90GHz (Max: 2.11GHz) (Coffee Lake), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method            | Mean      | Error    | StdDev   | Ratio | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------ |----------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| PreporukaBaseline | 158.38 μs | 1.185 μs | 1.051 μs |  1.00 | 35.1563 | 3.9063 | 143.89 KB |        1.00 |
| Preporuka1        |  82.39 μs | 0.654 μs | 0.546 μs |  0.52 | 11.2305 |      - |  46.79 KB |        0.33 |
| Preporuka2        |  78.92 μs | 1.367 μs | 1.519 μs |  0.50 | 10.7422 | 0.4883 |  44.94 KB |        0.31 |
