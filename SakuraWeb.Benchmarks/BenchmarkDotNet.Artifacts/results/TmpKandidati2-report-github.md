```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i5-1035G1 CPU 1.00GHz (Max: 1.19GHz), 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Job-QDEKQG : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

InvocationCount=1000  MaxIterationCount=150  MinIterationCount=60  
UnrollFactor=1  

```
| Method              | Mean     | Error   | StdDev  | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|-------------------- |---------:|--------:|--------:|------:|--------:|--------:|-------:|----------:|------------:|
| Create1             | 157.5 μs | 3.15 μs | 8.88 μs |  1.00 |    0.08 | 14.0000 | 3.0000 |  53.79 KB |        1.00 |
| JedanSave_Nav       | 156.2 μs | 2.97 μs | 6.40 μs |  0.99 |    0.07 | 15.0000 | 3.0000 |  56.38 KB |        1.05 |
| JedanSave_Kolekcija | 155.4 μs | 2.82 μs | 6.32 μs |  0.99 |    0.07 | 16.0000 | 4.0000 |  60.48 KB |        1.12 |
| DvaSave_AddRange    | 135.8 μs | 1.39 μs | 3.04 μs |  0.86 |    0.05 | 14.0000 | 3.0000 |  53.55 KB |        1.00 |
| DvaSave_ContextAdd  | 146.8 μs | 2.93 μs | 7.76 μs |  0.93 |    0.07 | 14.0000 | 3.0000 |   53.6 KB |        1.00 |
