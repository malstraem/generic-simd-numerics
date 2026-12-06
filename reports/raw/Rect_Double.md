## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method     | Mean     | Error    | StdDev   | Code Size |
|----------- |---------:|---------:|---------:|----------:|
| Overlaps   | 65.47 μs | 0.051 μs | 0.043 μs |     127 B |
| Contains   | 57.46 μs | 0.085 μs | 0.079 μs |     113 B |
| Area       | 31.94 μs | 0.134 μs | 0.119 μs |      79 B |

```assembly
; System.Numerics.Bench.StressRect`1[[System.Double, System.Private.CoreLib]].Overlaps()
       xor       eax,eax
       mov       rcx,1BF60800BE0
       mov       rcx,[rcx]
       mov       rdx,1BF243E2F60
       vmovups   ymm0,[rdx]
       mov       rdx,1BF60800BE8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       vmovups   ymm1,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       vmovups   ymm2,[rcx+r10+10]
       vmulpd    ymm1,ymm0,ymm1
       vperm2f128 ymm2,ymm2,ymm2,1
       vmulpd    ymm2,ymm2,ymm0
       vcmplepd  ymm1,ymm1,ymm2
       vpcmpeqd  ymm2,ymm2,ymm2
       vptest    ymm1,ymm2
       setb      r10b
       movzx     r10d,r10b
       mov       [rdx+r8+10],r10b
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 127
```

```assembly
; System.Numerics.Bench.StressRect`1[[System.Double, System.Private.CoreLib]].Contains()
       xor       eax,eax
       mov       rcx,2B158C00BE0
       mov       rcx,[rcx]
       mov       rdx,2B1242E2F60
       vmovups   ymm0,[rdx]
       mov       rdx,2B158C00BE8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       vmulpd    ymm1,ymm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       vmulpd    ymm2,ymm0,[rcx+r10+10]
       vcmplepd  ymm1,ymm1,ymm2
       vpcmpeqd  ymm2,ymm2,ymm2
       vptest    ymm1,ymm2
       setb      r10b
       movzx     r10d,r10b
       mov       [rdx+r8+10],r10b
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 113
```

```assembly
; System.Numerics.Bench.StressRect`1[[System.Double, System.Private.CoreLib]].Area()
       mov       rax,2225AC00BF0
       mov       rax,[rax]
       mov       rcx,2225AC00C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx*4+10]
       vperm2f128 ymm1,ymm0,ymm0,1
       vsubpd    ymm0,ymm1,ymm0
       vpermq    ymm1,ymm0,55
       vmulpd    ymm0,ymm1,ymm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 79
```
