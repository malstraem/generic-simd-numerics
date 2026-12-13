## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error    | StdDev   | Code Size |
|-------- |---------:|---------:|---------:|----------:|
| Convert | 40.86 μs | 0.357 μs | 0.334 μs |      59 B |
| Back    | 37.58 μs | 0.220 μs | 0.195 μs |      59 B |

```assembly
; System.Numerics.Bench.StressConversionVec4`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,17F15800BF0
       mov       rax,[rax]
       mov       rcx,17F15800BF8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vcvtps2pd ymm0,xmmword ptr [rax+rdx+10]
       vmovups   [rcx+rdx*2+10],ymm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 59
```

```assembly
; System.Numerics.Bench.StressConversionVec4`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,21E5C000BE8
       mov       rax,[rax]
       mov       rcx,21E5C000BE0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vcvtpd2ps xmm0,ymmword ptr [rax+rdx*2+10]
       vmovups   [rcx+rdx+10],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 59
```
