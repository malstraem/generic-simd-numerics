## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  55.42 μs | 0.147 μs | 0.130 μs |     100 B |
| Subtract        |  55.47 μs | 0.120 μs | 0.107 μs |     100 B |
| Multiply        |  55.41 μs | 0.154 μs | 0.137 μs |     100 B |
| Divide          | 107.57 μs | 0.029 μs | 0.023 μs |     100 B |
| Dot             |  50.96 μs | 0.191 μs | 0.170 μs |      95 B |
| LengthSquared   |  37.09 μs | 0.071 μs | 0.063 μs |      86 B |
| DistanceSquared |  55.11 μs | 0.097 μs | 0.086 μs |     103 B |
| Abs             |  83.89 μs | 0.262 μs | 0.219 μs |     111 B |
| Root            | 182.92 μs | 0.582 μs | 0.516 μs |      85 B |
| Length          |  89.58 μs | 0.123 μs | 0.109 μs |      90 B |
| Distance        |  92.67 μs | 0.598 μs | 0.530 μs |     107 B |
| Normalize       | 202.29 μs | 0.064 μs | 0.057 μs |     101 B |

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Single, System.Private.CoreLib]].Add()
       xor       eax,eax
       mov       rcx,1D01CC00BF0
       mov       rcx,[rcx]
       mov       rdx,1D01CC00BF8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       inc       eax
       mov       r10d,eax
       lea       r10,[rcx+r10*8+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vaddss    xmm0,xmm0,xmm2
       vaddss    xmm1,xmm1,xmm3
       lea       r8,[rdx+r8*8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 100
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Single, System.Private.CoreLib]].Subtract()
       xor       eax,eax
       mov       rcx,1C7CE800BF0
       mov       rcx,[rcx]
       mov       rdx,1C7CE800BF8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       inc       eax
       mov       r10d,eax
       lea       r10,[rcx+r10*8+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vsubss    xmm0,xmm0,xmm2
       vsubss    xmm1,xmm1,xmm3
       lea       r8,[rdx+r8*8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 100
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Single, System.Private.CoreLib]].Multiply()
       xor       eax,eax
       mov       rcx,11F7A000BF0
       mov       rcx,[rcx]
       mov       rdx,11F7A000BF8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       inc       eax
       mov       r10d,eax
       lea       r10,[rcx+r10*8+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vmulss    xmm0,xmm0,xmm2
       vmulss    xmm1,xmm1,xmm3
       lea       r8,[rdx+r8*8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 100
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Single, System.Private.CoreLib]].Divide()
       xor       eax,eax
       mov       rcx,19DF3800BF0
       mov       rcx,[rcx]
       mov       rdx,19DF3800BF8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       inc       eax
       mov       r10d,eax
       lea       r10,[rcx+r10*8+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vdivss    xmm0,xmm0,xmm2
       vdivss    xmm1,xmm1,xmm3
       lea       r8,[rdx+r8*8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 100
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,1BFC2400BF0
       mov       rcx,[rcx]
       mov       rdx,1BFC2400C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       inc       eax
       mov       r10d,eax
       lea       r10,[rcx+r10*8+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vmulss    xmm0,xmm0,xmm2
       vmulss    xmm1,xmm1,xmm3
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 95
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       mov       rax,2B950C00BF0
       mov       rax,[rax]
       mov       rcx,2B950C00C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovss    xmm0,dword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovss    xmm2,dword ptr [r10+4]
       vmovaps   xmm3,xmm2
       vmulss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 86
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,257FCC00BF0
       mov       rcx,[rcx]
       mov       rdx,257FCC00C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       inc       eax
       mov       r10d,eax
       lea       r10,[rcx+r10*8+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vsubss    xmm0,xmm0,xmm2
       vsubss    xmm1,xmm1,xmm3
       vmulss    xmm0,xmm0,xmm0
       vmulss    xmm1,xmm1,xmm1
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 103
```

```assembly
; System.Numerics.Bench.StressVector2DI`1[[System.Single, System.Private.CoreLib]].Abs()
       mov       rax,185BA800BF0
       mov       rax,[rax]
       mov       rcx,185BA800BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovd     r10d,xmm0
       and       r10d,7FFFFFFF
       vmovd     xmm0,r10d
       vmovd     r10d,xmm1
       and       r10d,7FFFFFFF
       vmovd     xmm1,r10d
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 111
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Single, System.Private.CoreLib]].Root()
       mov       rax,27C4E400BF0
       mov       rax,[rax]
       mov       rcx,27C4E400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vsqrtss   xmm0,xmm0,xmm0
       vsqrtss   xmm1,xmm1,xmm1
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 85
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Single, System.Private.CoreLib]].Length()
       mov       rax,15AD4400BF0
       mov       rax,[rax]
       mov       rcx,15AD4400C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovss    xmm0,dword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovss    xmm2,dword ptr [r10+4]
       vmovaps   xmm3,xmm2
       vmulss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm2
       vaddss    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 90
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Single, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,1731D000BE0
       mov       rcx,[rcx]
       mov       rdx,1731D000BF0
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       inc       eax
       mov       r10d,eax
       lea       r10,[rcx+r10*8+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vsubss    xmm0,xmm0,xmm2
       vsubss    xmm1,xmm1,xmm3
       vmulss    xmm0,xmm0,xmm0
       vmulss    xmm1,xmm1,xmm1
       vaddss    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 107
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Single, System.Private.CoreLib]].Normalize()
       mov       rax,249EDC00BF0
       mov       rax,[rax]
       mov       rcx,249EDC00BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmulss    xmm2,xmm0,xmm0
       vmulss    xmm3,xmm1,xmm1
       vaddss    xmm2,xmm3,xmm2
       vsqrtss   xmm2,xmm2,xmm2
       vdivss    xmm0,xmm0,xmm2
       vdivss    xmm1,xmm1,xmm2
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 101
```
