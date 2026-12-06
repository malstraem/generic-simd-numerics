## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method     | Mean     | Error    | StdDev   | Code Size |
|----------- |---------:|---------:|---------:|----------:|
| Overlaps   | 59.25 μs | 0.079 μs | 0.070 μs |     115 B |
| Contains   | 56.94 μs | 0.099 μs | 0.093 μs |     110 B |
| Area       | 27.93 μs | 0.120 μs | 0.112 μs |      75 B |

```assembly
; System.Numerics.Bench.StressRect`1[[System.Single, System.Private.CoreLib]].Overlaps()
       xor       eax,eax
       mov       rcx,22C14000BF0
       mov       rcx,[rcx]
       mov       rdx,23BCAF52F20
       vmovups   xmm0,[rdx]
       mov       rdx,22C14000BF8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmulps    xmm1,xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vpermilps xmm2,[rcx+r10+10],4E
       vmulps    xmm2,xmm2,xmm0
       vcmpleps  xmm1,xmm1,xmm2
       vpcmpeqd  xmm2,xmm2,xmm2
       vptest    xmm1,xmm2
       setb      r10b
       movzx     r10d,r10b
       mov       [rdx+r8+10],r10b
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 115
```

```assembly
; System.Numerics.Bench.StressRect`1[[System.Single, System.Private.CoreLib]].Contains()
       xor       eax,eax
       mov       rcx,1B5F6800BE0
       mov       rcx,[rcx]
       mov       rdx,1B5A42E2F20
       vmovups   xmm0,[rdx]
       mov       rdx,1B5F6800BE8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmulps    xmm1,xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vmulps    xmm2,xmm0,[rcx+r10+10]
       vcmpleps  xmm1,xmm1,xmm2
       vpcmpeqd  xmm2,xmm2,xmm2
       vptest    xmm1,xmm2
       setb      r10b
       movzx     r10d,r10b
       mov       [rdx+r8+10],r10b
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 110
```

```assembly
; System.Numerics.Bench.StressRect`1[[System.Single, System.Private.CoreLib]].Area()
       mov       rax,1B052400BE0
       mov       rax,[rax]
       mov       rcx,1B052400C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*4+10]
       vpermilps xmm1,xmm0,4E
       vsubps    xmm0,xmm1,xmm0
       vpshufd   xmm1,xmm0,55
       vmulps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 75
```
