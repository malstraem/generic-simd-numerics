## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  81.45 μs | 0.344 μs | 0.322 μs |     110 B |
| Subtract        |  74.97 μs | 0.344 μs | 0.305 μs |     110 B |
| Multiply        |  94.47 μs | 0.456 μs | 0.426 μs |     113 B |
| Divide          | 321.46 μs | 0.782 μs | 0.731 μs |     123 B |
| Dot             |  85.79 μs | 0.398 μs | 0.353 μs |     110 B |
| LengthSquared   |  76.06 μs | 0.348 μs | 0.308 μs |      98 B |
| DistanceSquared |  98.06 μs | 0.422 μs | 0.374 μs |     119 B |
| Cross           | 158.62 μs | 0.788 μs | 0.737 μs |     144 B |
| Abs             |  87.18 μs | 0.336 μs | 0.298 μs |     124 B |

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].Add()
       push      rdi
       push      rsi
       push      rbx
       mov       rax,19844400BF0
       mov       rax,[rax]
       mov       rcx,19844400BF8
       mov       rcx,[rcx]
       xor       edx,edx
       nop
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       r10d,[r10+8]
       inc       edx
       mov       ebx,edx
       lea       rbx,[rbx+rbx*2]
       lea       rbx,[rax+rbx*4+10]
       mov       esi,[rbx]
       mov       edi,[rbx+4]
       mov       ebx,[rbx+8]
       add       r9d,esi
       add       r11d,edi
       add       r10d,ebx
       lea       r8,[rcx+r8*4+10]
       mov       [r8],r9d
       mov       [r8+4],r11d
       mov       [r8+8],r10d
       cmp       edx,1869F
       jl        short M00_L00
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 110
```

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].Subtract()
       push      rdi
       push      rsi
       push      rbx
       mov       rax,2D28EC00BF0
       mov       rax,[rax]
       mov       rcx,2D28EC00BF8
       mov       rcx,[rcx]
       xor       edx,edx
       nop
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       r10d,[r10+8]
       inc       edx
       mov       ebx,edx
       lea       rbx,[rbx+rbx*2]
       lea       rbx,[rax+rbx*4+10]
       mov       esi,[rbx]
       mov       edi,[rbx+4]
       mov       ebx,[rbx+8]
       sub       r9d,esi
       sub       r11d,edi
       sub       r10d,ebx
       lea       r8,[rcx+r8*4+10]
       mov       [r8],r9d
       mov       [r8+4],r11d
       mov       [r8+8],r10d
       cmp       edx,1869F
       jl        short M00_L00
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 110
```

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].Multiply()
       push      rdi
       push      rsi
       push      rbx
       mov       rax,29BCD800BF0
       mov       rax,[rax]
       mov       rcx,29BCD800BF8
       mov       rcx,[rcx]
       xor       edx,edx
       nop
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       r10d,[r10+8]
       inc       edx
       mov       ebx,edx
       lea       rbx,[rbx+rbx*2]
       lea       rbx,[rax+rbx*4+10]
       mov       esi,[rbx]
       mov       edi,[rbx+4]
       mov       ebx,[rbx+8]
       imul      r9d,esi
       imul      r11d,edi
       imul      r10d,ebx
       lea       r8,[rcx+r8*4+10]
       mov       [r8],r9d
       mov       [r8+4],r11d
       mov       [r8+8],r10d
       cmp       edx,1869F
       jl        short M00_L00
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 113
```

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].Divide()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,1F82EC00BF0
       mov       rcx,[rax]
       mov       rax,1F82EC00BF8
       mov       r8,[rax]
       xor       r10d,r10d
M00_L00:
       lea       r9,[r10+r10*2]
       lea       rax,[rcx+r9*4+10]
       mov       edx,[rax]
       mov       r11d,[rax+4]
       mov       ebx,[rax+8]
       inc       r10d
       mov       eax,r10d
       lea       rax,[rax+rax*2]
       lea       rax,[rcx+rax*4+10]
       mov       esi,[rax]
       mov       edi,[rax+4]
       mov       ebp,[rax+8]
       mov       eax,edx
       cdq
       idiv      esi
       mov       esi,eax
       mov       eax,r11d
       cdq
       idiv      edi
       mov       r11d,eax
       mov       eax,ebx
       cdq
       idiv      ebp
       lea       rdx,[r8+r9*4+10]
       mov       [rdx],esi
       mov       [rdx+4],r11d
       mov       [rdx+8],eax
       cmp       r10d,1869F
       jl        short M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 123
```

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].Dot()
       push      rdi
       push      rsi
       push      rbx
       xor       eax,eax
       mov       rcx,1F19D800BF0
       mov       rcx,[rcx]
       mov       rdx,1F19D800C00
       mov       rdx,[rdx]
       nop
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       r10d,[r10+8]
       inc       eax
       mov       ebx,eax
       lea       rbx,[rbx+rbx*2]
       lea       rbx,[rcx+rbx*4+10]
       mov       esi,[rbx]
       mov       edi,[rbx+4]
       mov       ebx,[rbx+8]
       imul      r9d,esi
       imul      r11d,edi
       add       r9d,r11d
       imul      r10d,ebx
       add       r10d,r9d
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 110
```

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].LengthSquared()
       push      rdi
       push      rsi
       push      rbx
       xor       eax,eax
       mov       rcx,17351000BF0
       mov       rcx,[rcx]
       mov       rdx,17351000C00
       mov       rdx,[rdx]
       nop
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       mov       r9d,[r10]
       mov       r11d,r9d
       mov       ebx,[r10+4]
       mov       esi,ebx
       mov       r10d,[r10+8]
       mov       edi,r10d
       imul      r9d,r11d
       imul      ebx,esi
       add       r9d,ebx
       imul      r10d,edi
       add       r10d,r9d
       mov       [rdx+r8*4+10],r10d
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 98
```

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].DistanceSquared()
       push      rdi
       push      rsi
       push      rbx
       xor       eax,eax
       mov       rcx,1FECB400BF0
       mov       rcx,[rcx]
       mov       rdx,1FECB400C00
       mov       rdx,[rdx]
       nop
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       r10d,[r10+8]
       inc       eax
       mov       ebx,eax
       lea       rbx,[rbx+rbx*2]
       lea       rbx,[rcx+rbx*4+10]
       mov       esi,[rbx]
       mov       edi,[rbx+4]
       mov       ebx,[rbx+8]
       sub       r9d,esi
       sub       r11d,edi
       sub       r10d,ebx
       imul      r9d,r9d
       imul      r11d,r11d
       add       r9d,r11d
       imul      r10d,r10d
       add       r10d,r9d
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 119
```

```assembly
; System.Numerics.Bench.StressVector3DUI`1[[System.Int32, System.Private.CoreLib]].Cross()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,17B9BC00BF0
       mov       rax,[rax]
       mov       rcx,17B9BC00BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       lea       r10,[rax+r8*4+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       r10d,[r10+8]
       inc       edx
       mov       ebx,edx
       lea       rbx,[rbx+rbx*2]
       lea       rbx,[rax+rbx*4+10]
       mov       esi,[rbx]
       mov       edi,[rbx+4]
       mov       ebx,[rbx+8]
       mov       ebp,r11d
       imul      ebp,ebx
       mov       r14d,r10d
       imul      r14d,edi
       sub       ebp,r14d
       imul      r10d,esi
       imul      ebx,r9d
       sub       r10d,ebx
       imul      r9d,edi
       imul      r11d,esi
       sub       r9d,r11d
       lea       r8,[rcx+r8*4+10]
       mov       [r8],ebp
       mov       [r8+4],r10d
       mov       [r8+8],r9d
       cmp       edx,1869F
       jl        short M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 144
```

```assembly
; System.Numerics.Bench.StressVector3DI`1[[System.Int32, System.Private.CoreLib]].Abs()
       push      rbx
       mov       rax,15E91400BF0
       mov       rax,[rax]
       mov       rcx,15E91400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       r10d,[r10+8]
       vmovd     xmm0,r9d
       vpabsd    xmm0,xmm0
       vmovd     r9d,xmm0
       vmovd     xmm0,r11d
       vpabsd    xmm0,xmm0
       vmovd     r11d,xmm0
       vmovd     xmm0,r10d
       vpabsd    xmm0,xmm0
       vmovd     r10d,xmm0
       lea       rbx,[rcx+rdx]
       mov       [rbx],r9d
       mov       [rbx+4],r11d
       mov       [rbx+8],r10d
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       pop       rbx
       ret
; Total bytes of code 124
```
