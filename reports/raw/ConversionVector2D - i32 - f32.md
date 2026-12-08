## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean      | Error    | StdDev   | Code Size |
|-------- |----------:|---------:|---------:|----------:|
| Convert | 40.62 μs | 0.808 μs | 2.142 μs |      85 B |
| Back    | 80.84 μs | 1.600 μs | 2.673 μs |     135 B |

```assembly
; System.Numerics.Bench.StressConversionVec2D`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Convert()
       mov       rax,143C1000BF0
       mov       rax,[rax]
       mov       rcx,143C1000BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2ss xmm0,xmm0,dword ptr [r10]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2ss xmm1,xmm1,dword ptr [r10+4]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 85
```

```assembly
; System.Numerics.Bench.StressConversionVec2D`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Back()
       mov       rax,1C2AE800BE8
       mov       rax,[rax]
       mov       rcx,1C2AE800BE0
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r9d,7FFFFFFF
       vcvttss2si r11d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91C728]
       cmovb     r9d,r11d
       vmovss    xmm0,dword ptr [r10+4]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r10d,7FFFFFFF
       vcvttss2si r11d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91C728]
       cmovb     r10d,r11d
       lea       r11,[rcx+rdx]
       mov       [r11],r9d
       mov       [r11+4],r10d
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 135
```
