## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  97.53 μs | 0.184 μs | 0.163 μs |     163 B |
| Subtract        |  97.63 μs | 0.170 μs | 0.142 μs |     163 B |
| Multiply        |  97.37 μs | 0.237 μs | 0.210 μs |     163 B |
| Divide          | 345.09 μs | 1.431 μs | 1.339 μs |     163 B |
| Dot             |  92.70 μs | 0.108 μs | 0.096 μs |     152 B |
| LengthSquared   |  63.46 μs | 0.448 μs | 0.374 μs |     127 B |
| DistanceSquared | 110.21 μs | 0.148 μs | 0.124 μs |     172 B |
| Transform       | 181.89 μs | 0.351 μs | 0.293 μs |     296 B |
| Abs             | 140.78 μs | 0.184 μs | 0.172 μs |     163 B |
| Root            | 607.46 μs | 0.774 μs | 0.724 μs |     117 B |
| Length          | 161.01 μs | 0.387 μs | 0.362 μs |     131 B |
| Distance        | 162.74 μs | 0.204 μs | 0.170 μs |     176 B |
| Normalize       | 507.17 μs | 0.387 μs | 0.362 μs |     149 B |

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].Add()
       mov       rax,209A4400BF8
       mov       rax,[rax]
       mov       rcx,209A4400C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vaddsd    xmm0,xmm0,xmm4
       vaddsd    xmm1,xmm1,xmm5
       vaddsd    xmm2,xmm16,xmm2
       vaddsd    xmm3,xmm17,xmm3
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       vmovsd    qword ptr [r8+10],xmm2
       vmovsd    qword ptr [r8+18],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].Subtract()
       mov       rax,1BDE4800BF8
       mov       rax,[rax]
       mov       rcx,1BDE4800C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vsubsd    xmm0,xmm0,xmm4
       vsubsd    xmm1,xmm1,xmm5
       vsubsd    xmm2,xmm2,xmm16
       vsubsd    xmm3,xmm3,xmm17
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       vmovsd    qword ptr [r8+10],xmm2
       vmovsd    qword ptr [r8+18],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,268ADC00BF8
       mov       rax,[rax]
       mov       rcx,268ADC00C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vmulsd    xmm0,xmm0,xmm4
       vmulsd    xmm1,xmm1,xmm5
       vmulsd    xmm2,xmm16,xmm2
       vmulsd    xmm3,xmm17,xmm3
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       vmovsd    qword ptr [r8+10],xmm2
       vmovsd    qword ptr [r8+18],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].Divide()
       mov       rax,1E77F800BF8
       mov       rax,[rax]
       mov       rcx,1E77F800C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vdivsd    xmm0,xmm0,xmm4
       vdivsd    xmm1,xmm1,xmm5
       vdivsd    xmm2,xmm2,xmm16
       vdivsd    xmm3,xmm3,xmm17
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       vmovsd    qword ptr [r8+10],xmm2
       vmovsd    qword ptr [r8+18],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,2B8F4C00BF8
       mov       rcx,[rcx]
       mov       rdx,2B8F4C00C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       lea       r10,[rcx+r10+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       lea       r10,[rcx+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vmulsd    xmm0,xmm0,xmm4
       vmulsd    xmm1,xmm1,xmm5
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm16,xmm2
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm17,xmm3
       vaddsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 152
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].LengthSquared()
       mov       rax,2B1C6800BF8
       mov       rax,[rax]
       mov       rcx,2B1C6800C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*4+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovsd    xmm2,qword ptr [r10+8]
       vmovaps   xmm3,xmm2
       vmovsd    xmm4,qword ptr [r10+10]
       vmovaps   xmm5,xmm4
       vmovsd    xmm16,qword ptr [r10+18]
       vmovaps   xmm17,xmm16
       vmulsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm3,xmm2
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm5,xmm4
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm17,xmm16
       vaddsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 127
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,1A6E0800BF8
       mov       rcx,[rcx]
       mov       rdx,1A6E0800C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       lea       r10,[rcx+r10+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       lea       r10,[rcx+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vsubsd    xmm0,xmm0,xmm4
       vsubsd    xmm1,xmm1,xmm5
       vsubsd    xmm2,xmm2,xmm16
       vsubsd    xmm3,xmm3,xmm17
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm1,xmm1
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm2,xmm2
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm3,xmm3
       vaddsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 172
```

```assembly
; System.Numerics.Bench.StressVector4DUI`1[[System.Double, System.Private.CoreLib]].Transform()
       mov       rax,1CB1C800BF8
       mov       rax,[rax]
       mov       rcx,1CB1C800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       vmulsd    xmm4,xmm1,qword ptr [7FFCF906D9A8]
       vaddsd    xmm4,xmm4,xmm0
       vmulsd    xmm5,xmm2,qword ptr [7FFCF906D9B0]
       vaddsd    xmm4,xmm5,xmm4
       vmulsd    xmm5,xmm3,qword ptr [7FFCF906D9B8]
       vaddsd    xmm4,xmm5,xmm4
       vaddsd    xmm5,xmm0,xmm0
       vmulsd    xmm16,xmm1,qword ptr [7FFCF906D9C0]
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm16,xmm2,qword ptr [7FFCF906D9C8]
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm16,xmm3,qword ptr [7FFCF906D9D0]
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm16,xmm0,qword ptr [7FFCF906D9D8]
       vmulsd    xmm17,xmm1,qword ptr [7FFCF906D9E0]
       vaddsd    xmm16,xmm17,xmm16
       vmulsd    xmm17,xmm2,qword ptr [7FFCF906D9E8]
       vaddsd    xmm16,xmm17,xmm16
       vmulsd    xmm17,xmm3,qword ptr [7FFCF906D9F0]
       vaddsd    xmm16,xmm17,xmm16
       vmulsd    xmm0,xmm0,qword ptr [7FFCF906D9F8]
       vmulsd    xmm1,xmm1,qword ptr [7FFCF906DA00]
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm2,qword ptr [7FFCF906DA08]
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm3,qword ptr [7FFCF906DA10]
       vaddsd    xmm0,xmm1,xmm0
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm4
       vmovsd    qword ptr [r10+8],xmm5
       vmovsd    qword ptr [r10+10],xmm16
       vmovsd    qword ptr [r10+18],xmm0
       add       rdx,20
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 296
```

```assembly
; System.Numerics.Bench.StressVector4DI`1[[System.Double, System.Private.CoreLib]].Abs()
       mov       rax,18C2C400BF8
       mov       rax,[rax]
       mov       rcx,18C2C400C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       vmovq     r10,xmm0
       mov       r9,7FFFFFFFFFFFFFFF
       and       r10,r9
       vmovq     xmm0,r10
       vmovq     r10,xmm1
       and       r10,r9
       vmovq     xmm1,r10
       vmovq     r10,xmm2
       and       r10,r9
       vmovq     xmm2,r10
       vmovq     r10,xmm3
       and       r10,r9
       vmovq     xmm3,r10
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       vmovsd    qword ptr [r10+10],xmm2
       vmovsd    qword ptr [r10+18],xmm3
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Double, System.Private.CoreLib]].Root()
       mov       rax,1B0D4400BF8
       mov       rax,[rax]
       mov       rcx,1B0D4400C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       vsqrtsd   xmm0,xmm0,xmm0
       vsqrtsd   xmm1,xmm1,xmm1
       vsqrtsd   xmm2,xmm2,xmm2
       vsqrtsd   xmm3,xmm3,xmm3
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       vmovsd    qword ptr [r10+10],xmm2
       vmovsd    qword ptr [r10+18],xmm3
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 117
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Double, System.Private.CoreLib]].Length()
       mov       rax,25D7F000BF8
       mov       rax,[rax]
       mov       rcx,25D7F000C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*4+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovsd    xmm2,qword ptr [r10+8]
       vmovaps   xmm3,xmm2
       vmovsd    xmm4,qword ptr [r10+10]
       vmovaps   xmm5,xmm4
       vmovsd    xmm16,qword ptr [r10+18]
       vmovaps   xmm17,xmm16
       vmulsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm3,xmm2
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm5,xmm4
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm17,xmm16
       vaddsd    xmm0,xmm1,xmm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 131
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Double, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,1765D000BF8
       mov       rcx,[rcx]
       mov       rdx,1765D000C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       lea       r10,[rcx+r10+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       lea       r10,[rcx+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vsubsd    xmm0,xmm0,xmm4
       vsubsd    xmm1,xmm1,xmm5
       vsubsd    xmm2,xmm2,xmm16
       vsubsd    xmm3,xmm3,xmm17
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm1,xmm1
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm2,xmm2
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm3,xmm3
       vaddsd    xmm0,xmm1,xmm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 176
```

```assembly
; System.Numerics.Bench.StressVector4D`1[[System.Double, System.Private.CoreLib]].Normalize()
       mov       rax,16CDF000BF8
       mov       rax,[rax]
       mov       rcx,16CDF000C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       vmulsd    xmm4,xmm0,xmm0
       vmulsd    xmm5,xmm1,xmm1
       vaddsd    xmm4,xmm5,xmm4
       vmulsd    xmm5,xmm2,xmm2
       vaddsd    xmm4,xmm5,xmm4
       vmulsd    xmm5,xmm3,xmm3
       vaddsd    xmm4,xmm5,xmm4
       vsqrtsd   xmm4,xmm4,xmm4
       vdivsd    xmm0,xmm0,xmm4
       vdivsd    xmm1,xmm1,xmm4
       vdivsd    xmm2,xmm2,xmm4
       vdivsd    xmm3,xmm3,xmm4
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       vmovsd    qword ptr [r10+10],xmm2
       vmovsd    qword ptr [r10+18],xmm3
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 149
```
