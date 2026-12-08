## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean      | Error    | StdDev   | Code Size |
|-------- |----------:|---------:|---------:|----------:|
| Convert |  75.55 μs | 0.656 μs | 0.548 μs |     117 B |
| Back    | 166.52 μs | 2.017 μs | 5.948 μs |     222 B |

```assembly
; System.Numerics.Bench.StressConversionVector4D`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Convert()
       mov       rax,19085000BE0
       mov       rax,[rax]
       mov       rcx,19085000BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2ss xmm0,xmm0,dword ptr [r10]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2ss xmm1,xmm1,dword ptr [r10+4]
       vxorps    xmm2,xmm2,xmm2
       vcvtsi2ss xmm2,xmm2,dword ptr [r10+8]
       vxorps    xmm3,xmm3,xmm3
       vcvtsi2ss xmm3,xmm3,dword ptr [r10+0C]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       vmovss    dword ptr [r10+0C],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 117
```

```assembly
; System.Numerics.Bench.StressConversionVector4D`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Back()
       push      rsi
       push      rbx
       mov       rax,23212400BF8
       mov       rax,[rax]
       mov       rcx,23212400BF0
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
       vucomiss  xmm0,dword ptr [7FFDDA92CD00]
       cmovb     r9d,r11d
       vmovss    xmm0,dword ptr [r10+4]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r11d,7FFFFFFF
       vcvttss2si ebx,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA92CD00]
       cmovb     r11d,ebx
       vmovss    xmm0,dword ptr [r10+8]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       ebx,7FFFFFFF
       vcvttss2si esi,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA92CD00]
       cmovb     ebx,esi
       vmovss    xmm0,dword ptr [r10+0C]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r10d,7FFFFFFF
       vcvttss2si esi,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA92CD00]
       cmovb     r10d,esi
       lea       rsi,[rcx+rdx]
       mov       [rsi],r9d
       mov       [rsi+4],r11d
       mov       [rsi+8],ebx
       mov       [rsi+0C],r10d
       add       rdx,10
       dec       r8d
       jne       near ptr M00_L00
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 222
```
