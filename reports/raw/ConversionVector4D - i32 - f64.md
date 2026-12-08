## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean      | Error    | StdDev   | Code Size |
|-------- |----------:|---------:|---------:|----------:|
| Convert |  86.46 μs | 2.017 μs | 5.948 μs |     116 B |
| Back    | 166.97 μs | 2.017 μs | 5.948 μs |     221 B |

```assembly
; System.Numerics.Bench.StressConversionVector4D`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,21919C00BE0
       mov       rax,[rax]
       mov       rcx,21919C00BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,dword ptr [r10]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [r10+4]
       vxorps    xmm2,xmm2,xmm2
       vcvtsi2sd xmm2,xmm2,dword ptr [r10+8]
       vxorps    xmm3,xmm3,xmm3
       vcvtsi2sd xmm3,xmm3,dword ptr [r10+0C]
       lea       r10,[rcx+rdx*2+10]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       vmovsd    qword ptr [r10+10],xmm2
       vmovsd    qword ptr [r10+18],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 116
```

```assembly
; System.Numerics.Bench.StressConversionVector4D`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       push      rsi
       push      rbx
       mov       rax,2ABCAC00BE8
       mov       rax,[rax]
       mov       rcx,2ABCAC00BE0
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
       vucomisd  xmm0,qword ptr [7FFDDA91CE00]
       cmovb     r9d,r11d
       vmovsd    xmm0,qword ptr [r10+8]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r11d,7FFFFFFF
       vcvttsd2si ebx,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA91CE00]
       cmovb     r11d,ebx
       vmovsd    xmm0,qword ptr [r10+10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       ebx,7FFFFFFF
       vcvttsd2si esi,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA91CE00]
       cmovb     ebx,esi
       vmovsd    xmm0,qword ptr [r10+18]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r10d,7FFFFFFF
       vcvttsd2si esi,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA91CE00]
       cmovb     r10d,esi
       lea       rsi,[rcx+rdx+10]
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
; Total bytes of code 221
```
