## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error    | StdDev   | Code Size |
|-------- |---------:|---------:|---------:|----------:|
| Convert | 29.71 μs | 0.670 μs | 1.976 μs |      57 B |
| Back    | 28.14 μs | 0.129 μs | 0.120 μs |     108 B |

```assembly
; System.Numerics.Bench.StressConversionVec4`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Convert()
       mov       rax,176E9C00BE0
       mov       rax,[rax]
       mov       rcx,176E9C00BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vcvtdq2ps xmm0,xmmword ptr [rax+rdx]
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 57
```

```assembly
; System.Numerics.Bench.StressConversionVec4`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Back()
       mov       rax,160B2000BE8
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FFDDA90CECC]
       vbroadcastss xmm1,dword ptr [7FFDDA90CED0]
       vbroadcastss xmm2,dword ptr [7FFDDA90CED4]
       mov       rcx,160B2000BE0
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm3,[rax+rdx]
       vfixupimmps xmm3,xmm3,xmm0,0
       vcmpgeps  k1,xmm3,xmm1
       vcvttps2dq xmm3,xmm3
       vblendmps xmm3{k1},xmm3,xmm2
       vmovups   [rcx+rdx],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 108
```
