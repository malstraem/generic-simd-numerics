## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method     | Mean     | Error    | StdDev   | Code Size |
|----------- |---------:|---------:|---------:|----------:|
| Overlaps   | 56.99 μs | 0.097 μs | 0.091 μs |     112 B |
| Contains   | 52.75 μs | 0.137 μs | 0.128 μs |     106 B |
| Area       | 25.51 μs | 0.202 μs | 0.179 μs |      76 B |

```assembly
; System.Numerics.Bench.StressRect`1[[System.Int32, System.Private.CoreLib]].Overlaps()
       xor       eax,eax
       mov       rcx,26963800BE0
       mov       rcx,[rcx]
       mov       rdx,269242E2F20
       vmovups   xmm0,[rdx]
       mov       rdx,26963800BE8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vpmulld   xmm1,xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vpermilps xmm2,[rcx+r10+10],4E
       vpmulld   xmm2,xmm2,xmm0
       vpcmpgtd  k1,xmm1,xmm2
       kortestb  k1,k1
       sete      r10b
       movzx     r10d,r10b
       mov       [rdx+r8+10],r10b
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 112
```

```assembly
; System.Numerics.Bench.StressRect`1[[System.Int32, System.Private.CoreLib]].Contains()
       xor       eax,eax
       mov       rcx,15F56800BE0
       mov       rcx,[rcx]
       mov       rdx,15F242E2F20
       vmovups   xmm0,[rdx]
       mov       rdx,15F56800BE8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vpmulld   xmm1,xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vpmulld   xmm2,xmm0,[rcx+r10+10]
       vpcmpgtd  k1,xmm1,xmm2
       kortestb  k1,k1
       sete      r10b
       movzx     r10d,r10b
       mov       [rdx+r8+10],r10b
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 106
```

```assembly
; System.Numerics.Bench.StressRect`1[[System.Int32, System.Private.CoreLib]].Area()
       mov       rax,23470800BE0
       mov       rax,[rax]
       mov       rcx,23470800C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*4+10]
       vpermilps xmm1,xmm0,4E
       vpsubd    xmm0,xmm1,xmm0
       vpshufd   xmm1,xmm0,0F5
       vpmulld   xmm0,xmm1,xmm0
       vmovd     dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 76
```
