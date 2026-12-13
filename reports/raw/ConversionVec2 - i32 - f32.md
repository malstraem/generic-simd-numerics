## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error    | StdDev   | Code Size |
|-------- |---------:|---------:|---------:|----------:|
| Convert | 22.88 μs | 0.830 μs | 2.448 μs |      61 B |
| Back    | 29.80 μs | 0.452 μs | 0.780 μs |     108 B |

```assembly
; System.Numerics.Bench.StressConversionVec2`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Convert()
       mov       rax,242CE400BF0
       mov       rax,[rax]
       mov       rcx,242CE400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vcvtdq2ps xmm0,xmm0
       vmovsd    qword ptr [rcx+rdx],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 61
```

```assembly
; System.Numerics.Bench.StressConversionVec2`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Back()
       mov       rax,18CDC800BE8
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FFDDA8FCE2C]
       vbroadcastss xmm1,dword ptr [7FFDDA8FCE30]
       vbroadcastss xmm2,dword ptr [7FFDDA8FCE34]
       mov       rcx,18CDC800BE0
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm3,qword ptr [rax+rdx]
       vfixupimmps xmm3,xmm3,xmm0,0
       vcmpgeps  k1,xmm3,xmm1
       vcvttps2dq xmm3,xmm3
       vblendmps xmm3{k1},xmm3,xmm2
       vmovsd    qword ptr [rcx+rdx],xmm3
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 108
```
