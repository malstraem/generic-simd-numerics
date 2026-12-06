## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  77.37 μs | 0.076 μs | 0.067 μs |     128 B |
| Subtract        |  77.24 μs | 0.160 μs | 0.142 μs |     128 B |
| Multiply        |  77.22 μs | 0.104 μs | 0.092 μs |     128 B |
| Divide          | 171.85 μs | 0.643 μs | 0.602 μs |     128 B |
| Abs             | 117.58 μs | 0.337 μs | 0.281 μs |     140 B |
| Dot             |  71.87 μs | 1.063 μs | 0.994 μs |     127 B |
| LengthSquared   |  58.34 μs | 0.194 μs | 0.172 μs |     106 B |
| DistanceSquared |  85.70 μs | 0.714 μs | 0.668 μs |     135 B |
| Root            | 290.52 μs | 0.705 μs | 0.659 μs |     101 B |
| Length          |  97.12 μs | 0.361 μs | 0.338 μs |     110 B |
| Distance        |  97.33 μs | 0.175 μs | 0.137 μs |     139 B |
| Normalize       | 275.37 μs | 0.976 μs | 0.913 μs |     125 B |

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].Add()
       mov       rax,23E28C00BF0
       mov       rax,[rax]
       mov       rcx,23E28C00BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*4+10]
       vmovss    xmm3,dword ptr [r10]
       vmovss    xmm4,dword ptr [r10+4]
       vmovss    xmm5,dword ptr [r10+8]
       vaddss    xmm0,xmm0,xmm3
       vaddss    xmm1,xmm1,xmm4
       vaddss    xmm2,xmm2,xmm5
       lea       r8,[rcx+r8*4+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 128
```

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].Subtract()
       mov       rax,1F6B2C00BF0
       mov       rax,[rax]
       mov       rcx,1F6B2C00BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*4+10]
       vmovss    xmm3,dword ptr [r10]
       vmovss    xmm4,dword ptr [r10+4]
       vmovss    xmm5,dword ptr [r10+8]
       vsubss    xmm0,xmm0,xmm3
       vsubss    xmm1,xmm1,xmm4
       vsubss    xmm2,xmm2,xmm5
       lea       r8,[rcx+r8*4+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 128
```

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,1D400000BF0
       mov       rax,[rax]
       mov       rcx,1D400000BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*4+10]
       vmovss    xmm3,dword ptr [r10]
       vmovss    xmm4,dword ptr [r10+4]
       vmovss    xmm5,dword ptr [r10+8]
       vmulss    xmm0,xmm0,xmm3
       vmulss    xmm1,xmm1,xmm4
       vmulss    xmm2,xmm2,xmm5
       lea       r8,[rcx+r8*4+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 128
```

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,226D1800BE0
       mov       rax,[rax]
       mov       rcx,226D1800BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*4+10]
       vmovss    xmm3,dword ptr [r10]
       vmovss    xmm4,dword ptr [r10+4]
       vmovss    xmm5,dword ptr [r10+8]
       vdivss    xmm0,xmm0,xmm3
       vdivss    xmm1,xmm1,xmm4
       vdivss    xmm2,xmm2,xmm5
       lea       r8,[rcx+r8*4+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 128
```

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].Abs()
       mov       rax,190BF000BF0
       mov       rax,[rax]
       mov       rcx,190BF000BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovd     r10d,xmm0
       and       r10d,7FFFFFFF
       vmovd     xmm0,r10d
       vmovd     r10d,xmm1
       and       r10d,7FFFFFFF
       vmovd     xmm1,r10d
       vmovd     r10d,xmm2
       and       r10d,7FFFFFFF
       vmovd     xmm2,r10d
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 140
```

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,1C1C8800BF0
       mov       rcx,[rcx]
       mov       rdx,1C1C8800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       inc       eax
       mov       r10d,eax
       lea       r10,[r10+r10*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm3,dword ptr [r10]
       vmovss    xmm4,dword ptr [r10+4]
       vmovss    xmm5,dword ptr [r10+8]
       vmulss    xmm0,xmm0,xmm3
       vmulss    xmm1,xmm1,xmm4
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm2,xmm5
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 127
```

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       xor       eax,eax
       mov       rcx,1E9ED800BF0
       mov       rcx,[rcx]
       mov       rdx,1E9ED800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovss    xmm2,dword ptr [r10+4]
       vmovaps   xmm3,xmm2
       vmovss    xmm4,dword ptr [r10+8]
       vmovaps   xmm5,xmm4
       vmulss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm5,xmm4
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 106
```

```assembly
; System.Numerics.Bench.BaseStressVector3D`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,242C3C00BF0
       mov       rcx,[rcx]
       mov       rdx,242C3C00C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       inc       eax
       mov       r10d,eax
       lea       r10,[r10+r10*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm3,dword ptr [r10]
       vmovss    xmm4,dword ptr [r10+4]
       vmovss    xmm5,dword ptr [r10+8]
       vsubss    xmm0,xmm0,xmm3
       vsubss    xmm1,xmm1,xmm4
       vsubss    xmm2,xmm2,xmm5
       vmulss    xmm0,xmm0,xmm0
       vmulss    xmm1,xmm1,xmm1
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm2,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 135
```

```assembly
; System.Numerics.Bench.StressVector3D`1[[System.Single, System.Private.CoreLib]].Root()
       mov       rax,2A25CC00BF0
       mov       rax,[rax]
       mov       rcx,2A25CC00BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vsqrtss   xmm0,xmm0,xmm0
       vsqrtss   xmm1,xmm1,xmm1
       vsqrtss   xmm2,xmm2,xmm2
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 101
```

```assembly
; System.Numerics.Bench.StressVector3D`1[[System.Single, System.Private.CoreLib]].Length()
       xor       eax,eax
       mov       rcx,1D80A000BF0
       mov       rcx,[rcx]
       mov       rdx,1D80A000C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovss    xmm2,dword ptr [r10+4]
       vmovaps   xmm3,xmm2
       vmovss    xmm4,dword ptr [r10+8]
       vmovaps   xmm5,xmm4
       vmulss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm5,xmm4
       vaddss    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 110
```

```assembly
; System.Numerics.Bench.StressVector3D`1[[System.Single, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,164FB800BE0
       mov       rcx,[rcx]
       mov       rdx,164FB800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       inc       eax
       mov       r10d,eax
       lea       r10,[r10+r10*2]
       lea       r10,[rcx+r10*4+10]
       vmovss    xmm3,dword ptr [r10]
       vmovss    xmm4,dword ptr [r10+4]
       vmovss    xmm5,dword ptr [r10+8]
       vsubss    xmm0,xmm0,xmm3
       vsubss    xmm1,xmm1,xmm4
       vsubss    xmm2,xmm2,xmm5
       vmulss    xmm0,xmm0,xmm0
       vmulss    xmm1,xmm1,xmm1
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm2,xmm2
       vaddss    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 139
```

```assembly
; System.Numerics.Bench.StressVector3D`1[[System.Single, System.Private.CoreLib]].Normalize()
       mov       rax,18783400BF0
       mov       rax,[rax]
       mov       rcx,18783400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmulss    xmm3,xmm0,xmm0
       vmulss    xmm4,xmm1,xmm1
       vaddss    xmm3,xmm4,xmm3
       vmulss    xmm4,xmm2,xmm2
       vaddss    xmm3,xmm4,xmm3
       vsqrtss   xmm3,xmm3,xmm3
       vdivss    xmm0,xmm0,xmm3
       vdivss    xmm1,xmm1,xmm3
       vdivss    xmm2,xmm2,xmm3
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 125
```
