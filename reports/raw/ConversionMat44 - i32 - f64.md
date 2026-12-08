## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores 
```

| Method  | Mean     | Error   | StdDev  | Code Size |
|-------- |---------:|--------:|--------:|----------:|
| Convert | 160.5 μs | 3.39 μs | 6.84 μs |     119 B |
| Back    | 149.8 μs | 0.42 μs | 0.37 μs |     119 B |

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,15F5B400BE0
       mov       rax,[rax]
       mov       rcx,15F5B400BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vmovups   xmm0,[r10]
       vmovups   xmm1,[r10+10]
       vmovups   xmm2,[r10+20]
       vmovups   xmm3,[r10+30]
       lea       r10,[rcx+rdx*2+10]
       vcvtdq2pd ymm0,xmm0
       vmovups   [r10],ymm0
       vcvtdq2pd ymm0,xmm1
       vmovups   [r10+20],ymm0
       vcvtdq2pd ymm0,xmm2
       vmovups   [r10+40],ymm0
       vcvtdq2pd ymm0,xmm3
       vmovups   [r10+60],ymm0
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 119
```

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,1DE8A800BF8
       mov       rax,[rax]
       mov       rcx,1DE8A800BF0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vmovups   ymm2,[r10+40]
       vmovups   ymm3,[r10+60]
       lea       r10,[rcx+rdx+10]
       vcvtpd2dq xmm0,ymm0
       vmovups   [r10],xmm0
       vcvtpd2dq xmm0,ymm1
       vmovups   [r10+10],xmm0
       vcvtpd2dq xmm0,ymm2
       vmovups   [r10+20],xmm0
       vcvtpd2dq xmm0,ymm3
       vmovups   [r10+30],xmm0
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 119
```
