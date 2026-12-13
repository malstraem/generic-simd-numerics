## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean      | Error    | StdDev   | Code Size |
|-------- |----------:|---------:|---------:|----------:|
| Convert |  41.24 μs | 0.814 μs | 1.291 μs |      84 B |
| Back    | 107.05 μs | 2.850 μs | 8.358 μs |     134 B |

```assembly
; System.Numerics.Bench.StressConversionVec2D`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,2D883C00BE0
       mov       rax,[rax]
       mov       rcx,2D883C00BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,dword ptr [r10]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [r10+4]
       lea       r10,[rcx+rdx*2+10]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 84
```

```assembly
; System.Numerics.Bench.StressConversionVec2D`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,1BBB8800BE8
       mov       rax,[rax]
       mov       rcx,1BBB8800BE0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovsd    xmm0,qword ptr [r10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r9d,7FFFFFFF
       vcvttsd2si r11d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA91CC48]
       cmovb     r9d,r11d
       vmovsd    xmm0,qword ptr [r10+8]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r10d,7FFFFFFF
       vcvttsd2si r11d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA91CC48]
       cmovb     r10d,r11d
       lea       r11,[rcx+rdx+10]
       mov       [r11],r9d
       mov       [r11+4],r10d
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 134
```
