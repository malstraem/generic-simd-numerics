## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean      | Error    | StdDev   | Code Size |
|-------- |----------:|---------:|---------:|----------:|
| Convert |  97.79 μs | 0.723 μs | 0.641 μs |     100 B |
| Back    |  83.84 μs | 0.364 μs | 0.323 μs |     100 B |

```assembly
; System.Numerics.Bench.StressConversionVector4D`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,1CD0DC00BE0
       mov       rax,[rax]
       mov       rcx,1CD0DC00BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vcvtss2sd xmm0,xmm0,dword ptr [r10]
       vcvtss2sd xmm1,xmm1,dword ptr [r10+4]
       vcvtss2sd xmm2,xmm2,dword ptr [r10+8]
       vcvtss2sd xmm3,xmm3,dword ptr [r10+0C]
       lea       r10,[rcx+rdx*2+10]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       vmovsd    qword ptr [r10+10],xmm2
       vmovsd    qword ptr [r10+18],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 100
```

```assembly
; System.Numerics.Bench.StressConversionVector4D`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,190DF000BE8
       mov       rax,[rax]
       mov       rcx,190DF000BE0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vcvtsd2ss xmm0,xmm0,qword ptr [r10]
       vcvtsd2ss xmm1,xmm1,qword ptr [r10+8]
       vcvtsd2ss xmm2,xmm2,qword ptr [r10+10]
       vcvtsd2ss xmm3,xmm3,qword ptr [r10+18]
       lea       r10,[rcx+rdx+10]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       vmovss    dword ptr [r10+0C],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 100
```
