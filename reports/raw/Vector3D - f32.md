## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  75.00 μs | 0.233 μs | 0.218 μs |     128 B |
| Subtract        |  75.00 μs | 0.196 μs | 0.174 μs |     128 B |
| Multiply        |  74.87 μs | 0.271 μs | 0.240 μs |     128 B |
| Divide          | 161.97 μs | 0.308 μs | 0.288 μs |     128 B |
| Dot             |  68.08 μs | 0.242 μs | 0.226 μs |     127 B |
| LengthSquared   |  56.90 μs | 0.464 μs | 0.434 μs |     106 B |
| DistanceSquared |  81.25 μs | 0.216 μs | 0.191 μs |     135 B |
| Cross           |  93.18 μs | 0.208 μs | 0.174 μs |     163 B |
| Abs             | 110.62 μs | 0.244 μs | 0.216 μs |     140 B |
| Root            | 270.93 μs | 0.164 μs | 0.128 μs |     101 B |
| Length          |  91.62 μs | 0.190 μs | 0.178 μs |     110 B |
| Distance        |  93.33 μs | 0.280 μs | 0.262 μs |     139 B |
| Normalize       | 257.21 μs | 0.243 μs | 0.227 μs |     125 B |

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].Add()
       mov       rax,1E1DB000BF0
       mov       rax,[rax]
       mov       rcx,1E1DB000BF8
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
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].Subtract()
       mov       rax,28D5C000BF0
       mov       rax,[rax]
       mov       rcx,28D5C000BF8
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
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,19942C00BF0
       mov       rax,[rax]
       mov       rcx,19942C00BF8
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
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,18867000BF0
       mov       rax,[rax]
       mov       rcx,18867000BF8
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
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,237CA800BF0
       mov       rcx,[rcx]
       mov       rdx,237CA800C00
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
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       xor       eax,eax
       mov       rcx,1ABA0400BF0
       mov       rcx,[rcx]
       mov       rdx,1ABA0400C00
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
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,210B5C00BF0
       mov       rcx,[rcx]
       mov       rdx,210B5C00C00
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
; System.Numerics.Bench.StressVector3DUI`1[[System.Single, System.Private.CoreLib]].Cross()
       mov       rax,1D1EE800BF0
       mov       rax,[rax]
       mov       rcx,1D1EE800BF8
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
       vmulss    xmm16,xmm1,xmm5
       vmulss    xmm17,xmm2,xmm4
       vsubss    xmm16,xmm16,xmm17
       vmulss    xmm2,xmm2,xmm3
       vmulss    xmm5,xmm0,xmm5
       vsubss    xmm2,xmm2,xmm5
       vmulss    xmm0,xmm0,xmm4
       vmulss    xmm1,xmm1,xmm3
       vsubss    xmm0,xmm0,xmm1
       lea       r8,[rcx+r8*4+10]
       vmovss    dword ptr [r8],xmm16
       vmovss    dword ptr [r8+4],xmm2
       vmovss    dword ptr [r8+8],xmm0
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector3DI`1[[System.Single, System.Private.CoreLib]].Abs()
       mov       rax,1BF85000BF0
       mov       rax,[rax]
       mov       rcx,1BF85000BF8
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
; System.Numerics.Bench.StressVector3D`1[[System.Single, System.Private.CoreLib]].Root()
       mov       rax,2981CC00BF0
       mov       rax,[rax]
       mov       rcx,2981CC00BF8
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
       mov       rcx,29C7E800BF0
       mov       rcx,[rcx]
       mov       rdx,29C7E800C00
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
       mov       rcx,1A61CC00BF0
       mov       rcx,[rcx]
       mov       rdx,1A61CC00C00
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
       mov       rax,23AE2000BF0
       mov       rax,[rax]
       mov       rcx,23AE2000BF8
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
