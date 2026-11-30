```

BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 31.15 GB Total (DDR5-5200MT/s), 19.07 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  Job-IHFIKV : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Runtime=.NET 11.0  

```
| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Root            |  97.22 μs | 0.578 μs | 0.540 μs |     115 B |
| Length          |  96.53 μs | 0.362 μs | 0.321 μs |      99 B |
| Distance        |  97.00 μs | 0.092 μs | 0.077 μs |     129 B |
| Normalize       | 153.60 μs | 0.963 μs | 0.853 μs |     109 B |
| Sin             | 671.57 μs | 5.563 μs | 5.203 μs |     744 B |
| Cos             | 634.36 μs | 1.720 μs | 1.525 μs |     773 B |
| Abs             |  92.69 μs | 0.519 μs | 0.485 μs |     124 B |
| Add             |  46.65 μs | 0.111 μs | 0.093 μs |      99 B |
| Subtract        |  58.21 μs | 0.350 μs | 0.327 μs |      99 B |
| Multiply        |  46.77 μs | 0.150 μs | 0.125 μs |      99 B |
| Divide          |  67.53 μs | 0.678 μs | 0.634 μs |     133 B |
| Sum             |  38.37 μs | 0.170 μs | 0.151 μs |      91 B |
| Dot             |  60.51 μs | 0.460 μs | 0.430 μs |     119 B |
| LengthSquared   |  43.09 μs | 0.278 μs | 0.247 μs |      95 B |
| DistanceSquared |  68.75 μs | 0.243 μs | 0.216 μs |     127 B |
