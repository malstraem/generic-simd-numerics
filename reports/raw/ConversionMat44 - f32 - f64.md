## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error   | StdDev  | Code Size |
|-------- |---------:|--------:|--------:|----------:|
| Convert | 155.4 μs | 0.98 μs | 0.82 μs |      93 B |
| Back    | 158.2 μs | 0.82 μs | 0.77 μs |      93 B |

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,1F5E7C00BE0
       mov       rax,[rax]
       mov       rcx,1F5E7C00BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       lea       r10,[rcx+rdx*2+10]
       vcvtps2pd zmm0,ymm0
       vmovups   [r10],zmm0
       vcvtps2pd zmm0,ymm1
       vmovups   [r10+40],zmm0
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 93
```

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,29727400BF8
       mov       rax,[rax]
       mov       rcx,29727400BF0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovups   zmm0,[r10]
       vmovups   zmm1,[r10+40]
       lea       r10,[rcx+rdx+10]
       vcvtpd2ps ymm0,zmm0
       vmovups   [r10],ymm0
       vcvtpd2ps ymm0,zmm1
       vmovups   [r10+20],ymm0
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 93
```
