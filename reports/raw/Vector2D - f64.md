## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  64.01 μs | 0.507 μs | 0.475 μs |     109 B |
| Subtract        |  66.38 μs | 0.081 μs | 0.072 μs |     109 B |
| Multiply        |  66.38 μs | 0.112 μs | 0.093 μs |     109 B |
| Divide          | 177.52 μs | 0.601 μs | 0.562 μs |     109 B |
| Dot             |  63.32 μs | 0.073 μs | 0.057 μs |     106 B |
| LengthSquared   |  37.41 μs | 0.071 μs | 0.063 μs |      86 B |
| DistanceSquared |  64.70 μs | 0.122 μs | 0.108 μs |     118 B |
| Abs             |  84.17 μs | 0.178 μs | 0.148 μs |     113 B |
| Root            | 319.04 μs | 0.569 μs | 0.532 μs |      85 B |
| Length          | 160.16 μs | 0.119 μs | 0.093 μs |      90 B |
| Distance        | 160.89 μs | 0.330 μs | 0.308 μs |     122 B |
| Normalize       | 330.97 μs | 0.723 μs | 0.676 μs |     101 B |

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Double, System.Private.CoreLib]].Add()
       mov       rax,24EE1800BF0
       mov       rax,[rax]
       mov       rcx,24EE1800BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovsd    xmm2,qword ptr [r10]
       vmovsd    xmm3,qword ptr [r10+8]
       vaddsd    xmm0,xmm0,xmm2
       vaddsd    xmm1,xmm1,xmm3
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 109
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Double, System.Private.CoreLib]].Subtract()
       mov       rax,14B65800BF0
       mov       rax,[rax]
       mov       rcx,14B65800BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovsd    xmm2,qword ptr [r10]
       vmovsd    xmm3,qword ptr [r10+8]
       vsubsd    xmm0,xmm0,xmm2
       vsubsd    xmm1,xmm1,xmm3
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 109
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,2C1DD000BF0
       mov       rax,[rax]
       mov       rcx,2C1DD000BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovsd    xmm2,qword ptr [r10]
       vmovsd    xmm3,qword ptr [r10+8]
       vmulsd    xmm0,xmm0,xmm2
       vmulsd    xmm1,xmm1,xmm3
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 109
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Double, System.Private.CoreLib]].Divide()
       mov       rax,1DD3E400BF0
       mov       rax,[rax]
       mov       rcx,1DD3E400BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovsd    xmm2,qword ptr [r10]
       vmovsd    xmm3,qword ptr [r10+8]
       vdivsd    xmm0,xmm0,xmm2
       vdivsd    xmm1,xmm1,xmm3
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 109
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Double, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,25299C00BE0
       mov       rcx,[rcx]
       mov       rdx,25299C00BF0
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovsd    xmm2,qword ptr [r10]
       vmovsd    xmm3,qword ptr [r10+8]
       vmulsd    xmm0,xmm0,xmm2
       vmulsd    xmm1,xmm1,xmm3
       vaddsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 106
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Double, System.Private.CoreLib]].LengthSquared()
       mov       rax,21744800BF0
       mov       rax,[rax]
       mov       rcx,21744800C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovsd    xmm2,qword ptr [r10+8]
       vmovaps   xmm3,xmm2
       vmulsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm3,xmm2
       vaddsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 86
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Double, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,2780C000BF0
       mov       rcx,[rcx]
       mov       rdx,2780C000C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovsd    xmm2,qword ptr [r10]
       vmovsd    xmm3,qword ptr [r10+8]
       vsubsd    xmm0,xmm0,xmm2
       vsubsd    xmm1,xmm1,xmm3
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm1,xmm1
       vaddsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 118
```

```assembly
; System.Numerics.Bench.StressVector2DI`1[[System.Double, System.Private.CoreLib]].Abs()
       mov       rax,2530F000BF0
       mov       rax,[rax]
       mov       rcx,2530F000BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovq     r10,xmm0
       mov       r9,7FFFFFFFFFFFFFFF
       and       r10,r9
       vmovq     xmm0,r10
       vmovq     r10,xmm1
       and       r10,r9
       vmovq     xmm1,r10
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 113
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Double, System.Private.CoreLib]].Root()
       mov       rax,16492000BF0
       mov       rax,[rax]
       mov       rcx,16492000BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vsqrtsd   xmm0,xmm0,xmm0
       vsqrtsd   xmm1,xmm1,xmm1
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 85
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Double, System.Private.CoreLib]].Length()
       mov       rax,25DE6800BF0
       mov       rax,[rax]
       mov       rcx,25DE6800C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovaps   xmm1,xmm0
       vmovsd    xmm2,qword ptr [r10+8]
       vmovaps   xmm3,xmm2
       vmulsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm3,xmm2
       vaddsd    xmm0,xmm1,xmm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 90
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Double, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,1A9A4800BF0
       mov       rcx,[rcx]
       mov       rdx,1A9A4800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       lea       r10,[rcx+r10+10]
       vmovsd    xmm2,qword ptr [r10]
       vmovsd    xmm3,qword ptr [r10+8]
       vsubsd    xmm0,xmm0,xmm2
       vsubsd    xmm1,xmm1,xmm3
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm1,xmm1
       vaddsd    xmm0,xmm1,xmm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 122
```

```assembly
; System.Numerics.Bench.StressVector2D`1[[System.Double, System.Private.CoreLib]].Normalize()
       mov       rax,22DFA800BF0
       mov       rax,[rax]
       mov       rcx,22DFA800BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmulsd    xmm2,xmm0,xmm0
       vmulsd    xmm3,xmm1,xmm1
       vaddsd    xmm2,xmm3,xmm2
       vsqrtsd   xmm2,xmm2,xmm2
       vdivsd    xmm0,xmm0,xmm2
       vdivsd    xmm1,xmm1,xmm2
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 101
```
