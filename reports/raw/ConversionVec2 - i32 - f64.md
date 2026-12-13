## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error    | StdDev   | Code Size |
|-------- |---------:|---------:|---------:|----------:|
| Convert | 21.85 μs | 0.430 μs | 0.945 μs |      60 B |
| Back    | 21.56 μs | 0.431 μs | 0.788 μs |      56 B |

```assembly
; System.Numerics.Bench.StressConversionVec2`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,26563000BF0
       mov       rax,[rax]
       mov       rcx,26563000BF8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx+10]
       vcvtdq2pd xmm0,xmm0
       vmovups   [rcx+rdx*2+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 60
```

```assembly
; System.Numerics.Bench.StressConversionVec2`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,1F6F9800BF8
       mov       rax,[rax]
       mov       rcx,1F6F9800BF0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vcvtpd2dq xmm0,xmmword ptr [rax+rdx*2+10]
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 56
```
