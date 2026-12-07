## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```
| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  54.97 μs | 0.085 μs | 0.079 μs |      81 B |
| Subtract        |  54.92 μs | 0.076 μs | 0.071 μs |      81 B |
| Multiply        |  55.79 μs | 0.058 μs | 0.055 μs |      85 B |
| Divide          | 989.35 μs | 2.328 μs | 2.178 μs |     415 B |
| Sum             |  36.42 μs | 0.037 μs | 0.034 μs |      82 B |
| Dot             |  57.63 μs | 0.052 μs | 0.047 μs |     105 B |
| LengthSquared   |  39.87 μs | 0.036 μs | 0.034 μs |      88 B |
| DistanceSquared |  58.42 μs | 0.073 μs | 0.068 μs |     107 B |
| Transform       |  75.54 μs | 0.059 μs | 0.055 μs |     136 B |
| Abs             |  51.40 μs | 0.207 μs | 0.193 μs |      62 B |

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].Add()
       mov       rax,19FC6C00BF8
       mov       rax,[rax]
       mov       rcx,19FC6C00C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vpaddq    ymm0,ymm0,[rax+r10+10]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 81
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].Subtract()
       mov       rax,233D7800BF8
       mov       rax,[rax]
       mov       rcx,233D7800C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vpsubq    ymm0,ymm0,[rax+r10+10]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 81
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].Multiply()
       mov       rax,23DE8000BF8
       mov       rax,[rax]
       mov       rcx,23DE8000C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vpmullq   ymm0,ymm0,[rax+r10+10]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 85
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].Divide()
       sub       rsp,0C8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp],zmm4
       vmovdqu32 [rsp+40],zmm4
       vmovdqu32 [rsp+80],ymm4
       mov       rax,15D15800BF8
       mov       rcx,[rax]
       xor       r8d,r8d
M00_L00:
       mov       rax,r8
       shl       rax,5
       vmovups   ymm0,[rcx+rax+10]
       lea       r10d,[r8+1]
       mov       eax,r10d
       shl       rax,5
       vmovups   ymm1,[rcx+rax+10]
       vmovaps   xmm2,xmm0
       vmovaps   [rsp+0B0],xmm2
       vmovaps   xmm2,xmm1
       vmovaps   [rsp+0A0],xmm2
       mov       rax,[rsp+0B0]
       mov       [rsp+90],rax
       mov       rax,[rsp+0A0]
       mov       [rsp+88],rax
       mov       rax,[rsp+90]
       cqo
       idiv      qword ptr [rsp+88]
       mov       [rsp+98],rax
       mov       r9,[rsp+98]
       mov       rax,[rsp+0B8]
       mov       [rsp+78],rax
       mov       rax,[rsp+0A8]
       mov       [rsp+70],rax
       mov       rax,[rsp+78]
       cqo
       idiv      qword ptr [rsp+70]
       mov       [rsp+80],rax
       mov       rax,[rsp+80]
       mov       [rsp+60],r9
       mov       [rsp+68],rax
       vmovaps   xmm2,[rsp+60]
       vextractf128 xmm0,ymm0,1
       vmovaps   [rsp+50],xmm0
       vextractf128 xmm0,ymm1,1
       vmovaps   [rsp+40],xmm0
       mov       rax,[rsp+50]
       mov       [rsp+30],rax
       mov       rax,[rsp+40]
       mov       [rsp+28],rax
       mov       rax,[rsp+30]
       cqo
       idiv      qword ptr [rsp+28]
       mov       [rsp+38],rax
       mov       r9,[rsp+38]
       mov       rax,[rsp+58]
       mov       [rsp+18],rax
       mov       rax,[rsp+48]
       mov       [rsp+10],rax
       mov       rax,[rsp+18]
       cqo
       idiv      qword ptr [rsp+10]
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rsp],r9
       mov       [rsp+8],rax
       mov       rax,15D15800C00
       mov       rax,[rax]
       shl       r8,5
       vinserti128 ymm0,ymm2,xmmword ptr [rsp],1
       vmovups   [rax+r8+10],ymm0
       mov       r8d,r10d
       cmp       r8d,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,0C8
       ret
; Total bytes of code 415
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].Sum()
       mov       rax,1778C400BF8
       mov       rax,[rax]
       mov       rcx,1778C400C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx*4+10]
       vextracti128 xmm1,ymm0,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       mov       [rcx+rdx+10],r10
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 82
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,2CE38800BF8
       mov       rcx,[rcx]
       mov       rdx,2CE38800C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       vmovups   ymm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       vpmullq   ymm0,ymm0,[rcx+r10+10]
       vextracti128 xmm1,ymm0,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       mov       [rdx+r8*8+10],r10
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 105
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].LengthSquared()
       mov       rax,26BABC00BF8
       mov       rax,[rax]
       mov       rcx,26BABC00C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx*4+10]
       vpmullq   ymm0,ymm0,ymm0
       vextracti128 xmm1,ymm0,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       mov       [rcx+rdx+10],r10
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 88
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,21672400BF8
       mov       rcx,[rcx]
       mov       rdx,21672400C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       vmovups   ymm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       vpsubq    ymm0,ymm0,[rcx+r10+10]
       vpmullq   ymm0,ymm0,ymm0
       vextracti128 xmm1,ymm0,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       mov       [rdx+r8*8+10],r10
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 107
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int64, System.Private.CoreLib]].Transform()
       mov       rax,14E2CC00BF8
       mov       rax,[rax]
       mov       rcx,14E2CC00C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx]
       vpermq    ymm1,ymm0,55
       vpmullq   ymm1,ymm1,[7FF7D577EA60]
       vpermq    ymm2,ymm0,0
       vpmullq   ymm2,ymm2,[7FF7D577EA80]
       vpaddq    ymm1,ymm2,ymm1
       vpermq    ymm2,ymm0,0AA
       vpmullq   ymm2,ymm2,[7FF7D577EAA0]
       vpaddq    ymm1,ymm1,ymm2
       vpermq    ymm0,ymm0,0FF
       vpmullq   ymm0,ymm0,[7FF7D577EAC0]
       vpaddq    ymm0,ymm1,ymm0
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 136
```

```assembly
; System.Numerics.Bench.StressVec4I`1[[System.Int64, System.Private.CoreLib]].Abs()
       mov       rax,227BD800BF8
       mov       rax,[rax]
       mov       rcx,227BD800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vpabsq    ymm0,[rax+rdx]
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 62
```
