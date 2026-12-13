## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  55.24 μs | 0.190 μs | 0.169 μs |      91 B |
| Subtract        |  55.24 μs | 0.136 μs | 0.127 μs |      91 B |
| Multiply        |  56.66 μs | 0.092 μs | 0.082 μs |      93 B |
| Divide          | 213.88 μs | 0.310 μs | 0.290 μs |      94 B |
| Dot             |  56.73 μs | 0.165 μs | 0.154 μs |      89 B |
| LengthSquared   |  59.14 μs | 0.093 μs | 0.082 μs |      80 B |
| DistanceSquared |  75.31 μs | 0.228 μs | 0.213 μs |      95 B |
| Abs             |  55.27 μs | 0.093 μs | 0.082 μs |      99 B |

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Int32, System.Private.CoreLib]].Add()
       push      rbx
       xor       eax,eax
       mov       rcx,2D14C800BF0
       mov       rcx,[rcx]
       mov       rdx,2D14C800BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       mov       r9d,[r10]
       mov       r10d,[r10+4]
       inc       eax
       mov       r11d,eax
       lea       r11,[rcx+r11*8+10]
       mov       ebx,[r11]
       mov       r11d,[r11+4]
       add       r9d,ebx
       add       r10d,r11d
       lea       r8,[rdx+r8*8+10]
       mov       [r8],r9d
       mov       [r8+4],r10d
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       ret
; Total bytes of code 91
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Int32, System.Private.CoreLib]].Subtract()
       push      rbx
       xor       eax,eax
       mov       rcx,1FFF9C00BF0
       mov       rcx,[rcx]
       mov       rdx,1FFF9C00BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       mov       r9d,[r10]
       mov       r10d,[r10+4]
       inc       eax
       mov       r11d,eax
       lea       r11,[rcx+r11*8+10]
       mov       ebx,[r11]
       mov       r11d,[r11+4]
       sub       r9d,ebx
       sub       r10d,r11d
       lea       r8,[rdx+r8*8+10]
       mov       [r8],r9d
       mov       [r8+4],r10d
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       ret
; Total bytes of code 91
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Int32, System.Private.CoreLib]].Multiply()
       push      rbx
       xor       eax,eax
       mov       rcx,25820800BF0
       mov       rcx,[rcx]
       mov       rdx,25820800BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       mov       r9d,[r10]
       mov       r10d,[r10+4]
       inc       eax
       mov       r11d,eax
       lea       r11,[rcx+r11*8+10]
       mov       ebx,[r11]
       mov       r11d,[r11+4]
       imul      r9d,ebx
       imul      r10d,r11d
       lea       r8,[rdx+r8*8+10]
       mov       [r8],r9d
       mov       [r8+4],r10d
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       ret
; Total bytes of code 93
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Int32, System.Private.CoreLib]].Divide()
       push      rsi
       push      rbx
       xor       ecx,ecx
       mov       rax,286B2400BF0
       mov       r8,[rax]
       mov       rax,286B2400BF8
       mov       r10,[rax]
       xchg      ax,ax
M00_L00:
       mov       r9d,ecx
       lea       rax,[r8+r9*8+10]
       mov       edx,[rax]
       mov       r11d,[rax+4]
       inc       ecx
       mov       eax,ecx
       lea       rax,[r8+rax*8+10]
       mov       ebx,[rax]
       mov       esi,[rax+4]
       mov       eax,edx
       cdq
       idiv      ebx
       mov       ebx,eax
       mov       eax,r11d
       cdq
       idiv      esi
       lea       rdx,[r10+r9*8+10]
       mov       [rdx],ebx
       mov       [rdx+4],eax
       cmp       ecx,1869F
       jl        short M00_L00
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 94
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Int32, System.Private.CoreLib]].Dot()
       push      rbx
       xor       eax,eax
       mov       rcx,1EC54800BF0
       mov       rcx,[rcx]
       mov       rdx,1EC54800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       mov       r9d,[r10]
       mov       r10d,[r10+4]
       inc       eax
       mov       r11d,eax
       lea       r11,[rcx+r11*8+10]
       mov       ebx,[r11]
       mov       r11d,[r11+4]
       imul      r9d,ebx
       imul      r10d,r11d
       add       r10d,r9d
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       ret
; Total bytes of code 89
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Int32, System.Private.CoreLib]].LengthSquared()
       push      rbx
       mov       rax,153BEC00BF0
       mov       rax,[rax]
       mov       rcx,153BEC00C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       mov       r9d,[r10]
       mov       r11d,r9d
       mov       r10d,[r10+4]
       mov       ebx,r10d
       imul      r9d,r11d
       imul      r10d,ebx
       add       r10d,r9d
       mov       [rcx+rdx+10],r10d
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       pop       rbx
       ret
; Total bytes of code 80
```

```assembly
; System.Numerics.Bench.StressVector2DUI`1[[System.Int32, System.Private.CoreLib]].DistanceSquared()
       push      rbx
       xor       eax,eax
       mov       rcx,1DA00000BF0
       mov       rcx,[rcx]
       mov       rdx,1DA00000C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       mov       r9d,[r10]
       mov       r10d,[r10+4]
       inc       eax
       mov       r11d,eax
       lea       r11,[rcx+r11*8+10]
       mov       ebx,[r11]
       mov       r11d,[r11+4]
       sub       r9d,ebx
       sub       r10d,r11d
       imul      r9d,r9d
       imul      r10d,r10d
       add       r10d,r9d
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       ret
; Total bytes of code 95
```

```assembly
; System.Numerics.Bench.StressVector2DI`1[[System.Int32, System.Private.CoreLib]].Abs()
       mov       rax,2994C400BF0
       mov       rax,[rax]
       mov       rcx,2994C400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       mov       r9d,[r10]
       mov       r10d,[r10+4]
       vmovd     xmm0,r9d
       vpabsd    xmm0,xmm0
       vmovd     r9d,xmm0
       vmovd     xmm0,r10d
       vpabsd    xmm0,xmm0
       vmovd     r10d,xmm0
       lea       r11,[rcx+rdx]
       mov       [r11],r9d
       mov       [r11+4],r10d
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 99
```
