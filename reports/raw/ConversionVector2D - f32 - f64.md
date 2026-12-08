## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean      | Error    | StdDev   | Code Size |
|-------- |----------:|---------:|---------:|----------:|
| Convert | 59.28 μs  | 0.859 μs | 0.804 μs |      76 B |
| Back    | 59.36 μs  | 0.651 μs | 0.609 μs |      76 B |

```assembly
; System.Numerics.Bench.StressConversionVec2D`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,16DF2000BF0
       mov       rax,[rax]
       mov       rcx,16DF2000BF8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vcvtss2sd xmm0,xmm0,dword ptr [r10]
       vcvtss2sd xmm1,xmm1,dword ptr [r10+4]
       lea       r10,[rcx+rdx*2+10]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 76
```

```assembly
; System.Numerics.Bench.StressConversionVec2D`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,1CC3C000BF8
       mov       rax,[rax]
       mov       rcx,1CC3C000BF0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vcvtsd2ss xmm0,xmm0,qword ptr [r10]
       vcvtsd2ss xmm1,xmm1,qword ptr [r10+8]
       lea       r10,[rcx+rdx+10]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 76
```
