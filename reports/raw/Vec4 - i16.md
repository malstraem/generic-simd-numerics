## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             | 134.53 μs | 0.128 μs | 0.107 μs |     155 B |
| Subtract        | 134.34 μs | 0.151 μs | 0.134 μs |     155 B |
| Multiply        | 138.34 μs | 0.240 μs | 0.225 μs |     159 B |
| Divide          | 432.25 μs | 0.760 μs | 0.711 μs |     165 B |
| Sum             |  67.81 μs | 0.088 μs | 0.078 μs |      89 B |
| Dot             | 184.10 μs | 0.276 μs | 0.258 μs |     154 B |
| LengthSquared   | 159.06 μs | 0.500 μs | 0.467 μs |     120 B |
| DistanceSquared | 240.60 μs | 0.584 μs | 0.547 μs |     187 B |
| Transform       | 346.84 μs | 0.629 μs | 0.526 μs |     344 B |
| Abs             |  74.50 μs | 0.254 μs | 0.238 μs |     185 B |

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].Add()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       xor       eax,eax
       mov       rcx,274DE800BF8
       mov       rcx,[rcx]
       mov       rdx,274DE800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     r10,word ptr [r10+6]
       inc       eax
       mov       esi,eax
       lea       rsi,[rcx+rsi*8+10]
       movsx     rdi,word ptr [rsi]
       movsx     rbp,word ptr [rsi+2]
       movsx     r14,word ptr [rsi+4]
       movsx     rsi,word ptr [rsi+6]
       add       r9d,edi
       movsx     r9,r9w
       add       r11d,ebp
       movsx     r11,r11w
       add       ebx,r14d
       movsx     rbx,bx
       add       r10d,esi
       movsx     r10,r10w
       lea       r8,[rdx+r8*8+10]
       mov       [r8],r9w
       mov       [r8+2],r11w
       mov       [r8+4],bx
       mov       [r8+6],r10w
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 155
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].Subtract()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       xor       eax,eax
       mov       rcx,2B55D400BF8
       mov       rcx,[rcx]
       mov       rdx,2B55D400C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     r10,word ptr [r10+6]
       inc       eax
       mov       esi,eax
       lea       rsi,[rcx+rsi*8+10]
       movsx     rdi,word ptr [rsi]
       movsx     rbp,word ptr [rsi+2]
       movsx     r14,word ptr [rsi+4]
       movsx     rsi,word ptr [rsi+6]
       sub       r9d,edi
       movsx     r9,r9w
       sub       r11d,ebp
       movsx     r11,r11w
       sub       ebx,r14d
       movsx     rbx,bx
       sub       r10d,esi
       movsx     r10,r10w
       lea       r8,[rdx+r8*8+10]
       mov       [r8],r9w
       mov       [r8+2],r11w
       mov       [r8+4],bx
       mov       [r8+6],r10w
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 155
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].Multiply()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       xor       eax,eax
       mov       rcx,1CF28800BF8
       mov       rcx,[rcx]
       mov       rdx,1CF28800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     r10,word ptr [r10+6]
       inc       eax
       mov       esi,eax
       lea       rsi,[rcx+rsi*8+10]
       movsx     rdi,word ptr [rsi]
       movsx     rbp,word ptr [rsi+2]
       movsx     r14,word ptr [rsi+4]
       movsx     rsi,word ptr [rsi+6]
       imul      r9d,edi
       movsx     r9,r9w
       imul      r11d,ebp
       movsx     r11,r11w
       imul      ebx,r14d
       movsx     rbx,bx
       imul      r10d,esi
       movsx     r10,r10w
       lea       r8,[rdx+r8*8+10]
       mov       [r8],r9w
       mov       [r8+2],r11w
       mov       [r8+4],bx
       mov       [r8+6],r10w
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 159
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].Divide()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       xor       ecx,ecx
       mov       rax,1EA17800BF8
       mov       r8,[rax]
       mov       rax,1EA17800C00
       mov       r10,[rax]
M00_L00:
       mov       r9d,ecx
       lea       rax,[r8+r9*8+10]
       movsx     rdx,word ptr [rax]
       movsx     r11,word ptr [rax+2]
       movsx     rbx,word ptr [rax+4]
       movsx     rsi,word ptr [rax+6]
       inc       ecx
       mov       eax,ecx
       lea       rax,[r8+rax*8+10]
       movsx     rdi,word ptr [rax]
       movsx     rbp,word ptr [rax+2]
       movsx     r14,word ptr [rax+4]
       movsx     r15,word ptr [rax+6]
       mov       eax,edx
       cdq
       idiv      edi
       movsx     rdi,ax
       mov       eax,r11d
       cdq
       idiv      ebp
       movsx     r11,ax
       mov       eax,ebx
       cdq
       idiv      r14d
       movsx     rbx,ax
       mov       eax,esi
       cdq
       idiv      r15d
       cwde
       lea       rdx,[r10+r9*8+10]
       mov       [rdx],di
       mov       [rdx+2],r11w
       mov       [rdx+4],bx
       mov       [rdx+6],ax
       cmp       ecx,1869F
       jl        short M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
; Total bytes of code 165
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].Sum()
       push      rbx
       mov       rax,29180000BF8
       mov       rax,[rax]
       mov       rcx,29180000C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*4+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     r10,word ptr [r10+6]
       add       r9d,r11d
       add       r9d,ebx
       add       r10d,r9d
       movsx     r10,r10w
       mov       [rcx+rdx+10],r10w
       add       rdx,2
       dec       r8d
       jne       short M00_L00
       pop       rbx
       ret
; Total bytes of code 89
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].Dot()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       xor       eax,eax
       mov       rcx,1D23F400BF8
       mov       rcx,[rcx]
       mov       rdx,1D23F400C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     r10,word ptr [r10+6]
       inc       eax
       mov       esi,eax
       lea       rsi,[rcx+rsi*8+10]
       movsx     rdi,word ptr [rsi]
       movsx     rbp,word ptr [rsi+2]
       movsx     r14,word ptr [rsi+4]
       movsx     rsi,word ptr [rsi+6]
       imul      r9d,edi
       movsx     r9,r9w
       imul      r11d,ebp
       movsx     r11,r11w
       imul      ebx,r14d
       movsx     rbx,bx
       imul      r10d,esi
       movsx     r10,r10w
       add       r9d,r11d
       add       r9d,ebx
       add       r10d,r9d
       movsx     r10,r10w
       mov       [rdx+r8*2+10],r10w
       cmp       eax,1869F
       jl        short M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 154
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].LengthSquared()
       push      rbx
       mov       rax,2D7DA400BF8
       mov       rax,[rax]
       mov       rcx,2D7DA400C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*4+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     r10,word ptr [r10+6]
       imul      r9d,r9d
       movsx     r9,r9w
       imul      r11d,r11d
       movsx     r11,r11w
       imul      ebx,ebx
       movsx     rbx,bx
       imul      r10d,r10d
       movsx     r10,r10w
       add       r9d,r11d
       add       r9d,ebx
       movsx     r9,r9w
       add       r10d,r9d
       mov       [rcx+rdx+10],r10w
       add       rdx,2
       dec       r8d
       jne       short M00_L00
       pop       rbx
       ret
; Total bytes of code 120
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].DistanceSquared()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,1F0AA400BF8
       mov       rax,[rax]
       mov       rcx,1F0AA400C08
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rax+rdx*8+10]
       movsx     r10,word ptr [r8]
       movsx     r9,word ptr [r8+2]
       movsx     r11,word ptr [r8+4]
       movsx     r8,word ptr [r8+6]
       lea       ebx,[rdx+1]
       mov       esi,ebx
       lea       rsi,[rax+rsi*8+10]
       movsx     rdi,word ptr [rsi]
       movsx     rbp,word ptr [rsi+2]
       movsx     r14,word ptr [rsi+4]
       movsx     rsi,word ptr [rsi+6]
       sub       r10d,edi
       movsx     r10,r10w
       sub       r9d,ebp
       movsx     r9,r9w
       sub       r11d,r14d
       movsx     r11,r11w
       sub       r8d,esi
       movsx     r8,r8w
       imul      r10d,r10d
       movsx     r10,r10w
       imul      r9d,r9d
       movsx     r9,r9w
       imul      r11d,r11d
       movsx     r11,r11w
       imul      r8d,r8d
       movsx     r8,r8w
       add       r10d,r9d
       add       r10d,r11d
       movsx     r10,r10w
       add       r8d,r10d
       mov       [rcx+rdx*2+10],r8w
       mov       edx,ebx
       cmp       edx,1869F
       jl        near ptr M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 187
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int16, System.Private.CoreLib]].Transform()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,27609400BF8
       mov       rax,[rax]
       mov       rcx,27609400C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     r10,word ptr [r10+6]
       mov       esi,r9d
       lea       edi,[r9+r9]
       movsx     rdi,di
       lea       ebp,[r9+r9*2]
       movsx     rbp,bp
       shl       r9d,2
       movsx     r9,r9w
       lea       r14d,[r11+r11*4]
       movsx     r14,r14w
       lea       r15d,[r11+r11*2]
       add       r15d,r15d
       movsx     r15,r15w
       lea       r13d,[r11*8]
       sub       r13d,r11d
       movsx     r13,r13w
       shl       r11d,3
       movsx     r11,r11w
       add       esi,r14d
       movsx     rsi,si
       add       edi,r15d
       movsx     rdi,di
       add       ebp,r13d
       movsx     rbp,bp
       add       r9d,r11d
       movsx     r9,r9w
       lea       r11d,[rbx+rbx*8]
       movsx     r11,r11w
       lea       r14d,[rbx+rbx*4]
       add       r14d,r14d
       movsx     r14,r14w
       imul      r15d,ebx,0B
       movsx     r15,r15w
       lea       ebx,[rbx+rbx*2]
       shl       ebx,2
       movsx     rbx,bx
       add       r11d,esi
       movsx     r11,r11w
       add       edi,r14d
       movsx     rsi,di
       add       ebp,r15d
       movsx     rdi,bp
       add       r9d,ebx
       movsx     r9,r9w
       imul      ebx,r10d,0D
       movsx     rbx,bx
       imul      ebp,r10d,0E
       movsx     rbp,bp
       mov       r14d,r10d
       shl       r14d,4
       sub       r14d,r10d
       movsx     r14,r14w
       shl       r10d,4
       movsx     r10,r10w
       add       r11d,ebx
       movsx     r11,r11w
       add       esi,ebp
       movsx     rbx,si
       add       edi,r14d
       movsx     rsi,di
       add       r10d,r9d
       movsx     r10,r10w
       lea       r9,[rcx+rdx]
       mov       [r9],r11w
       mov       [r9+2],bx
       mov       [r9+4],si
       mov       [r9+6],r10w
       add       rdx,8
       dec       r8d
       jne       near ptr M00_L00
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 344
```

```assembly
; System.Numerics.Bench.StressVec4I`1[[System.Int16, System.Private.CoreLib]].Abs()
       push      rbx
       sub       rsp,20
       mov       rax,21EFC400BF8
       mov       rax,[rax]
       mov       ecx,10
       mov       edx,186A0
       nop       dword ptr [rax]
M00_L00:
       lea       r8,[rax+rcx]
       movsx     r10,word ptr [r8]
       movsx     r9,word ptr [r8+2]
       movsx     r11,word ptr [r8+4]
       movsx     r8,word ptr [r8+6]
       test      r10d,r10d
       jl        short M00_L05
M00_L01:
       test      r9d,r9d
       jl        short M00_L06
M00_L02:
       test      r11d,r11d
       jl        short M00_L07
M00_L03:
       test      r8d,r8d
       jl        short M00_L08
M00_L04:
       mov       rbx,21EFC400C00
       mov       rbx,[rbx]
       add       rbx,rcx
       mov       [rbx],r10w
       mov       [rbx+2],r9w
       mov       [rbx+4],r11w
       mov       [rbx+6],r8w
       add       rcx,8
       dec       edx
       jne       short M00_L00
       add       rsp,20
       pop       rbx
       ret
M00_L05:
       neg       r10d
       movsx     r10,r10w
       test      r10d,r10d
       jge       short M00_L01
       jmp       short M00_L09
M00_L06:
       neg       r9d
       movsx     r9,r9w
       test      r9d,r9d
       jge       short M00_L02
       jmp       short M00_L09
M00_L07:
       neg       r11d
       movsx     r11,r11w
       test      r11d,r11d
       jge       short M00_L03
       jmp       short M00_L09
M00_L08:
       neg       r8d
       movsx     r8,r8w
       test      r8d,r8d
       jge       short M00_L04
M00_L09:
       call      qword ptr [7FF7D56AE910]; Precode of System.Math.ThrowNegateTwosCompOverflow()
       int       3
; Total bytes of code 185
```
