## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error    | StdDev   | Code Size |
|-------- |---------:|---------:|---------:|----------:|
| Convert | 42.88 μs | 0.778 μs | 0.727 μs |      59 B |
| Back    | 37.98 μs | 0.240 μs | 0.213 μs |      59 B |

```assembly
; System.Numerics.Bench.StressConversionVec4`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,17247000BF0
       mov       rax,[rax]
       mov       rcx,17247000BF8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vcvtdq2pd ymm0,xmmword ptr [rax+rdx+10]
       vmovups   [rcx+rdx*2+10],ymm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 59
```

```assembly
; System.Numerics.Bench.StressConversionVec4`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,1F1FFC00BF8
       mov       rax,[rax]
       mov       rcx,1F1FFC00BF0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vcvtpd2dq xmm0,ymmword ptr [rax+rdx*2+10]
       vmovups   [rcx+rdx+10],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 59
```
