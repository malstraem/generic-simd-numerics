## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  96.79 μs | 0.262 μs | 0.219 μs |     163 B |
| Subtract        |  96.73 μs | 0.275 μs | 0.244 μs |     163 B |
| Multiply        |  98.63 μs | 0.103 μs | 0.086 μs |     163 B |
| Divide          | 215.18 μs | 0.447 μs | 0.418 μs |     163 B |
| Dot             |  91.86 μs | 0.092 μs | 0.086 μs |     152 B |
| LengthSquared   |  63.01 μs | 0.383 μs | 0.358 μs |     127 B |
| DistanceSquared | 109.52 μs | 0.226 μs | 0.211 μs |     172 B |
| Transform       | 180.34 μs | 0.355 μs | 0.332 μs |     296 B |
| Abs             | 136.22 μs | 0.261 μs | 0.244 μs |     173 B |
| Root            | 360.78 μs | 0.696 μs | 0.651 μs |     117 B |
| Length          |  92.90 μs | 0.179 μs | 0.149 μs |     131 B |
| Distance        | 121.43 μs | 0.178 μs | 0.148 μs |     176 B |
| Normalize       | 311.53 μs | 0.250 μs | 0.234 μs |     149 B |

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].Add()
       mov       rax,1B19E800BF8
       mov       rax,[rax]
       mov       rcx,1B19E800C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vaddss    xmm0,xmm0,xmm4
       vaddss    xmm1,xmm1,xmm5
       vaddss    xmm2,xmm16,xmm2
       vaddss    xmm3,xmm17,xmm3
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       vmovss    dword ptr [r8+0C],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].Subtract()
       mov       rax,247BDC00BF8
       mov       rax,[rax]
       mov       rcx,247BDC00C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vsubss    xmm0,xmm0,xmm4
       vsubss    xmm1,xmm1,xmm5
       vsubss    xmm2,xmm2,xmm16
       vsubss    xmm3,xmm3,xmm17
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       vmovss    dword ptr [r8+0C],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,21B11800BF8
       mov       rax,[rax]
       mov       rcx,21B11800C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vmulss    xmm0,xmm0,xmm4
       vmulss    xmm1,xmm1,xmm5
       vmulss    xmm2,xmm16,xmm2
       vmulss    xmm3,xmm17,xmm3
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       vmovss    dword ptr [r8+0C],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,1662CC00BF8
       mov       rax,[rax]
       mov       rcx,1662CC00C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vdivss    xmm0,xmm0,xmm4
       vdivss    xmm1,xmm1,xmm5
       vdivss    xmm2,xmm2,xmm16
       vdivss    xmm3,xmm3,xmm17
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       vmovss    dword ptr [r8+0C],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,1A105000BF8
       mov       rcx,[rcx]
       mov       rdx,1A105000C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vmulss    xmm0,xmm0,xmm4
       vmulss    xmm1,xmm1,xmm5
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm16,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm17,xmm3
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 152
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       mov       rax,24B66800BF8
       mov       rax,[rax]
       mov       rcx,24B66800C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovss    xmm2,dword ptr [r10+4]
       vmovaps   xmm3,xmm2
       vmovss    xmm4,dword ptr [r10+8]
       vmovaps   xmm5,xmm4
       vmovss    xmm16,dword ptr [r10+0C]
       vmovaps   xmm17,xmm16
       vmulss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm5,xmm4
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm17,xmm16
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 127
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,207EF800BF8
       mov       rcx,[rcx]
       mov       rdx,207EF800C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vsubss    xmm0,xmm0,xmm4
       vsubss    xmm1,xmm1,xmm5
       vsubss    xmm2,xmm2,xmm16
       vsubss    xmm3,xmm3,xmm17
       vmulss    xmm0,xmm0,xmm0
       vmulss    xmm1,xmm1,xmm1
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm2,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm3
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 172
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Single, System.Private.CoreLib]].Transform()
       mov       rax,1ED9B000BF8
       mov       rax,[rax]
       mov       rcx,1ED9B000C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vmulss    xmm4,xmm1,dword ptr [7FFCF907D3E8]
       vaddss    xmm4,xmm4,xmm0
       vmulss    xmm5,xmm2,dword ptr [7FFCF907D3EC]
       vaddss    xmm4,xmm5,xmm4
       vmulss    xmm5,xmm3,dword ptr [7FFCF907D3F0]
       vaddss    xmm4,xmm5,xmm4
       vaddss    xmm5,xmm0,xmm0
       vmulss    xmm16,xmm1,dword ptr [7FFCF907D3F4]
       vaddss    xmm5,xmm16,xmm5
       vmulss    xmm16,xmm2,dword ptr [7FFCF907D3F8]
       vaddss    xmm5,xmm16,xmm5
       vmulss    xmm16,xmm3,dword ptr [7FFCF907D3FC]
       vaddss    xmm5,xmm16,xmm5
       vmulss    xmm16,xmm0,dword ptr [7FFCF907D400]
       vmulss    xmm17,xmm1,dword ptr [7FFCF907D404]
       vaddss    xmm16,xmm17,xmm16
       vmulss    xmm17,xmm2,dword ptr [7FFCF907D408]
       vaddss    xmm16,xmm17,xmm16
       vmulss    xmm17,xmm3,dword ptr [7FFCF907D40C]
       vaddss    xmm16,xmm17,xmm16
       vmulss    xmm0,xmm0,dword ptr [7FFCF907D410]
       vmulss    xmm1,xmm1,dword ptr [7FFCF907D414]
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm2,dword ptr [7FFCF907D418]
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,dword ptr [7FFCF907D41C]
       vaddss    xmm0,xmm1,xmm0
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm4
       vmovss    dword ptr [r10+4],xmm5
       vmovss    dword ptr [r10+8],xmm16
       vmovss    dword ptr [r10+0C],xmm0
       add       rdx,10
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 296
```

```assembly
; System.Numerics.Bench.StressVector4DI`1[[System.Single, System.Private.CoreLib]].Abs()
       mov       rax,2A0E1800BF8
       mov       rax,[rax]
       mov       rcx,2A0E1800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vmovd     r10d,xmm0
       and       r10d,7FFFFFFF
       vmovd     xmm0,r10d
       vmovd     r10d,xmm1
       and       r10d,7FFFFFFF
       vmovd     xmm1,r10d
       vmovd     r10d,xmm2
       and       r10d,7FFFFFFF
       vmovd     xmm2,r10d
       vmovd     r10d,xmm3
       and       r10d,7FFFFFFF
       vmovd     xmm3,r10d
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       vmovss    dword ptr [r10+0C],xmm3
       add       rdx,10
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 173
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Single, System.Private.CoreLib]].Root()
       mov       rax,1659B800BF8
       mov       rax,[rax]
       mov       rcx,1659B800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vsqrtss   xmm0,xmm0,xmm0
       vsqrtss   xmm1,xmm1,xmm1
       vsqrtss   xmm2,xmm2,xmm2
       vsqrtss   xmm3,xmm3,xmm3
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       vmovss    dword ptr [r10+0C],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 117
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Single, System.Private.CoreLib]].Length()
       mov       rax,2390E000BF8
       mov       rax,[rax]
       mov       rcx,2390E000C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*4+10]
       vmovss    xmm0,dword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovss    xmm2,dword ptr [r10+4]
       vmovaps   xmm3,xmm2
       vmovss    xmm4,dword ptr [r10+8]
       vmovaps   xmm5,xmm4
       vmovss    xmm16,dword ptr [r10+0C]
       vmovaps   xmm17,xmm16
       vmulss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm5,xmm4
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm17,xmm16
       vaddss    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 131
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Single, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,216E0000BF8
       mov       rcx,[rcx]
       mov       rdx,216E0000C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vsubss    xmm0,xmm0,xmm4
       vsubss    xmm1,xmm1,xmm5
       vsubss    xmm2,xmm2,xmm16
       vsubss    xmm3,xmm3,xmm17
       vmulss    xmm0,xmm0,xmm0
       vmulss    xmm1,xmm1,xmm1
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm2,xmm2
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm3,xmm3
       vaddss    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 176
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Single, System.Private.CoreLib]].Normalize()
       mov       rax,1D875400BF8
       mov       rax,[rax]
       mov       rcx,1D875400C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vmulss    xmm4,xmm0,xmm0
       vmulss    xmm5,xmm1,xmm1
       vaddss    xmm4,xmm5,xmm4
       vmulss    xmm5,xmm2,xmm2
       vaddss    xmm4,xmm5,xmm4
       vmulss    xmm5,xmm3,xmm3
       vaddss    xmm4,xmm5,xmm4
       vsqrtss   xmm4,xmm4,xmm4
       vdivss    xmm0,xmm0,xmm4
       vdivss    xmm1,xmm1,xmm4
       vdivss    xmm2,xmm2,xmm4
       vdivss    xmm3,xmm3,xmm4
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       vmovss    dword ptr [r10+0C],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 149
```
