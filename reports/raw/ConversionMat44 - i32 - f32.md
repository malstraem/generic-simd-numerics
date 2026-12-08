## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error   | StdDev  | Code Size |
|-------- |---------:|--------:|--------:|----------:|
| Convert | 107.3 μs | 1.29 μs | 1.21 μs |      64 B |
| Back    | 106.9 μs | 1.72 μs | 1.84 μs |     120 B |

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Convert()
       mov       rax,209BEC00BE0
       mov       rax,[rax]
       mov       rcx,209BEC00BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vcvtdq2ps zmm0,zmmword ptr [rax+rdx]
       vmovups   [rcx+rdx],zmm0
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 64
```

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Back()
       mov       rax,18FDA000BF8
       mov       rax,[rax]
       vbroadcastss zmm0,dword ptr [7FFDDA94DB18]
       vbroadcastss zmm1,dword ptr [7FFDDA94DB1C]
       vbroadcastss zmm2,dword ptr [7FFDDA94DB20]
       mov       rcx,18FDA000BF0
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   zmm3,[rax+rdx]
       vfixupimmps zmm3,zmm3,zmm0,0
       vcmpgeps  k1,zmm3,zmm1
       vcvttps2dq zmm3,zmm3
       vblendmps zmm3{k1},zmm3,zmm2
       vmovups   [rcx+rdx],zmm3
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 120
```
