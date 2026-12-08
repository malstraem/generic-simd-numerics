## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error    | StdDev   | Code Size |
|-------- |---------:|---------:|---------:|----------:|
| Convert | 24.05 μs | 0.830 μs | 2.448 μs |      60 B |
| Back    | 22.92 μs | 0.452 μs | 0.780 μs |      56 B |

```assembly
; System.Numerics.Bench.StressConversionVec2`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,12409800BE0
       mov       rax,[rax]
       mov       rcx,12409800BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx+10]
       vcvtps2pd xmm0,xmm0
       vmovups   [rcx+rdx*2+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 60
```

```assembly
; System.Numerics.Bench.StressConversionVec2`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,255E3400BE8
       mov       rax,[rax]
       mov       rcx,255E3400BE0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vcvtpd2ps xmm0,xmmword ptr [rax+rdx*2+10]
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 56
```
