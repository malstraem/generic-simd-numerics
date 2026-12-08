## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean       | Error    | StdDev  | Code Size |
|------------ |-----------:|---------:|--------:|----------:|
| Add         |   697.8 μs |  4.13 μs | 3.22 μs |     690 B |
| Subtract    |   703.7 μs | 10.15 μs | 8.47 μs |     690 B |
| Multiply    | 5,456.2 μs |  4.49 μs | 2.63 μs |   2,845 B |
| Transpose   |   357.2 μs |  1.21 μs | 1.07 μs |     303 B |
| Determinant |   771.9 μs |  3.14 μs | 2.62 μs |     505 B |

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int16, System.Private.CoreLib]].Add()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rax,19EB2800BE0
       mov       rax,[rax]
       mov       rcx,19EB2800BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     rsi,word ptr [r10+6]
       movsx     rdi,word ptr [r10+8]
       movsx     rbp,word ptr [r10+0A]
       mov       [rsp+60],ebp
       movsx     r14,word ptr [r10+0C]
       mov       [rsp+5C],r14d
       movsx     r15,word ptr [r10+0E]
       mov       [rsp+58],r15d
       movsx     r13,word ptr [r10+10]
       mov       [rsp+54],r13d
       movsx     r12,word ptr [r10+12]
       mov       [rsp+50],r12d
       movsx     rcx,word ptr [r10+14]
       mov       [rsp+4C],ecx
       movsx     rcx,word ptr [r10+16]
       mov       [rsp+48],ecx
       movsx     rcx,word ptr [r10+18]
       mov       [rsp+44],ecx
       movsx     rcx,word ptr [r10+1A]
       mov       [rsp+40],ecx
       movsx     rcx,word ptr [r10+1C]
       mov       [rsp+3C],ecx
       movsx     r10,word ptr [r10+1E]
       mov       [rsp+38],r10d
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       movsx     rcx,word ptr [r10]
       movsx     r12,word ptr [r10+2]
       movsx     r13,word ptr [r10+4]
       movsx     r15,word ptr [r10+6]
       movsx     r14,word ptr [r10+8]
       movsx     rbp,word ptr [r10+0A]
       mov       [rsp+34],ebp
       movsx     rbp,word ptr [r10+0C]
       mov       [rsp+30],ebp
       movsx     rbp,word ptr [r10+0E]
       mov       [rsp+2C],ebp
       movsx     rbp,word ptr [r10+10]
       mov       [rsp+28],ebp
       movsx     rbp,word ptr [r10+12]
       mov       [rsp+24],ebp
       movsx     rbp,word ptr [r10+14]
       mov       [rsp+20],ebp
       movsx     rbp,word ptr [r10+16]
       mov       [rsp+1C],ebp
       movsx     rbp,word ptr [r10+18]
       mov       [rsp+18],ebp
       movsx     rbp,word ptr [r10+1A]
       mov       [rsp+14],ebp
       movsx     rbp,word ptr [r10+1C]
       movsx     r10,word ptr [r10+1E]
       add       ecx,r9d
       movsx     rcx,cx
       add       r11d,r12d
       movsx     r9,r11w
       add       ebx,r13d
       movsx     r11,bx
       add       esi,r15d
       movsx     rbx,si
       add       edi,r14d
       movsx     rsi,di
       mov       edi,[rsp+60]
       mov       r14d,[rsp+34]
       add       edi,r14d
       movsx     rdi,di
       mov       r14d,[rsp+5C]
       mov       r15d,[rsp+30]
       add       r14d,r15d
       movsx     r14,r14w
       mov       r15d,[rsp+58]
       mov       r13d,[rsp+2C]
       add       r15d,r13d
       movsx     r15,r15w
       mov       [rsp+74],r15d
       mov       [rsp+70],edi
       mov       [rsp+6C],r14d
       mov       r13d,[rsp+54]
       mov       r12d,[rsp+28]
       add       r13d,r12d
       movsx     r13,r13w
       mov       r12d,[rsp+50]
       mov       r15d,[rsp+24]
       add       r15d,r12d
       movsx     r15,r15w
       mov       r12d,[rsp+4C]
       mov       r14d,[rsp+20]
       add       r14d,r12d
       movsx     r14,r14w
       mov       r12d,[rsp+48]
       mov       edi,[rsp+1C]
       add       edi,r12d
       movsx     rdi,di
       mov       [rsp+68],edi
       mov       [rsp+64],r14d
       mov       r12d,[rsp+44]
       mov       edi,[rsp+18]
       add       edi,r12d
       movsx     rdi,di
       mov       r12d,[rsp+40]
       mov       r14d,[rsp+14]
       add       r14d,r12d
       movsx     r14,r14w
       mov       r12d,[rsp+3C]
       add       ebp,r12d
       movsx     rbp,bp
       mov       r12d,[rsp+38]
       add       r10d,r12d
       movsx     r10,r10w
       mov       r12,[rsp+8]
       lea       r8,[r12+r8+10]
       mov       [r8],cx
       mov       [r8+2],r9w
       mov       [r8+4],r11w
       mov       [r8+6],bx
       mov       [r8+8],si
       mov       ecx,[rsp+70]
       mov       [r8+0A],cx
       mov       ecx,[rsp+6C]
       mov       [r8+0C],cx
       mov       ecx,[rsp+74]
       mov       [r8+0E],cx
       mov       [r8+10],r13w
       mov       [r8+12],r15w
       mov       ecx,[rsp+64]
       mov       [r8+14],cx
       mov       ecx,[rsp+68]
       mov       [r8+16],cx
       mov       [r8+18],di
       mov       [r8+1A],r14w
       mov       [r8+1C],bp
       mov       [r8+1E],r10w
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 690
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int16, System.Private.CoreLib]].Subtract()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rax,22E70C00BE0
       mov       rax,[rax]
       mov       rcx,22E70C00BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     rsi,word ptr [r10+6]
       movsx     rdi,word ptr [r10+8]
       movsx     rbp,word ptr [r10+0A]
       mov       [rsp+60],ebp
       movsx     r14,word ptr [r10+0C]
       mov       [rsp+5C],r14d
       movsx     r15,word ptr [r10+0E]
       mov       [rsp+58],r15d
       movsx     r13,word ptr [r10+10]
       mov       [rsp+54],r13d
       movsx     r12,word ptr [r10+12]
       mov       [rsp+50],r12d
       movsx     rcx,word ptr [r10+14]
       mov       [rsp+4C],ecx
       movsx     rcx,word ptr [r10+16]
       mov       [rsp+48],ecx
       movsx     rcx,word ptr [r10+18]
       mov       [rsp+44],ecx
       movsx     rcx,word ptr [r10+1A]
       mov       [rsp+40],ecx
       movsx     rcx,word ptr [r10+1C]
       mov       [rsp+3C],ecx
       movsx     r10,word ptr [r10+1E]
       mov       [rsp+38],r10d
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       movsx     rcx,word ptr [r10]
       movsx     r12,word ptr [r10+2]
       movsx     r13,word ptr [r10+4]
       movsx     r15,word ptr [r10+6]
       movsx     r14,word ptr [r10+8]
       movsx     rbp,word ptr [r10+0A]
       mov       [rsp+34],ebp
       movsx     rbp,word ptr [r10+0C]
       mov       [rsp+30],ebp
       movsx     rbp,word ptr [r10+0E]
       mov       [rsp+2C],ebp
       movsx     rbp,word ptr [r10+10]
       mov       [rsp+28],ebp
       movsx     rbp,word ptr [r10+12]
       mov       [rsp+24],ebp
       movsx     rbp,word ptr [r10+14]
       mov       [rsp+20],ebp
       movsx     rbp,word ptr [r10+16]
       mov       [rsp+1C],ebp
       movsx     rbp,word ptr [r10+18]
       mov       [rsp+18],ebp
       movsx     rbp,word ptr [r10+1A]
       mov       [rsp+14],ebp
       movsx     rbp,word ptr [r10+1C]
       movsx     r10,word ptr [r10+1E]
       sub       r9d,ecx
       movsx     rcx,r9w
       sub       r11d,r12d
       movsx     r9,r11w
       sub       ebx,r13d
       movsx     r11,bx
       sub       esi,r15d
       movsx     rbx,si
       sub       edi,r14d
       movsx     rsi,di
       mov       edi,[rsp+60]
       mov       r14d,[rsp+34]
       sub       edi,r14d
       movsx     rdi,di
       mov       r14d,[rsp+5C]
       mov       r15d,[rsp+30]
       sub       r14d,r15d
       movsx     r14,r14w
       mov       r15d,[rsp+58]
       mov       r13d,[rsp+2C]
       sub       r15d,r13d
       movsx     r15,r15w
       mov       [rsp+74],r15d
       mov       [rsp+70],edi
       mov       [rsp+6C],r14d
       mov       r13d,[rsp+54]
       mov       r12d,[rsp+28]
       sub       r13d,r12d
       movsx     r13,r13w
       mov       r12d,[rsp+50]
       mov       r15d,[rsp+24]
       sub       r12d,r15d
       movsx     r15,r12w
       mov       r12d,[rsp+4C]
       mov       r14d,[rsp+20]
       sub       r12d,r14d
       movsx     r14,r12w
       mov       r12d,[rsp+48]
       mov       edi,[rsp+1C]
       sub       r12d,edi
       movsx     rdi,r12w
       mov       [rsp+68],edi
       mov       [rsp+64],r14d
       mov       r12d,[rsp+44]
       mov       edi,[rsp+18]
       sub       r12d,edi
       movsx     rdi,r12w
       mov       r12d,[rsp+40]
       mov       r14d,[rsp+14]
       sub       r12d,r14d
       movsx     r14,r12w
       mov       r12d,[rsp+3C]
       sub       r12d,ebp
       movsx     rbp,r12w
       mov       r12d,[rsp+38]
       sub       r12d,r10d
       movsx     r10,r12w
       mov       r12,[rsp+8]
       lea       r8,[r12+r8+10]
       mov       [r8],cx
       mov       [r8+2],r9w
       mov       [r8+4],r11w
       mov       [r8+6],bx
       mov       [r8+8],si
       mov       ecx,[rsp+70]
       mov       [r8+0A],cx
       mov       ecx,[rsp+6C]
       mov       [r8+0C],cx
       mov       ecx,[rsp+74]
       mov       [r8+0E],cx
       mov       [r8+10],r13w
       mov       [r8+12],r15w
       mov       ecx,[rsp+64]
       mov       [r8+14],cx
       mov       ecx,[rsp+68]
       mov       [r8+16],cx
       mov       [r8+18],di
       mov       [r8+1A],r14w
       mov       [r8+1C],bp
       mov       [r8+1E],r10w
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 690
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int16, System.Private.CoreLib]].Multiply()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,208
       mov       rcx,1E5CC400BE0
       mov       rbx,[rcx]
       mov       [rsp+38],rbx
       mov       rcx,1E5CC400BE8
       mov       rsi,[rcx]
       mov       [rsp+30],rsi
       xor       edi,edi
M00_L00:
       mov       rcx,rdi
       shl       rcx,5
       lea       rcx,[rbx+rcx+10]
       movsx     rdx,word ptr [rcx]
       movsx     r8,word ptr [rcx+2]
       movsx     r9,word ptr [rcx+4]
       movsx     rax,word ptr [rcx+6]
       mov       [rsp+9C],eax
       movsx     r10,word ptr [rcx+8]
       mov       [rsp+98],r10d
       movsx     r11,word ptr [rcx+0A]
       mov       [rsp+94],r11d
       movsx     rbp,word ptr [rcx+0C]
       mov       [rsp+90],ebp
       movsx     r14,word ptr [rcx+0E]
       mov       [rsp+8C],r14d
       movsx     r15,word ptr [rcx+10]
       mov       [rsp+88],r15d
       movsx     r13,word ptr [rcx+12]
       mov       [rsp+84],r13d
       movsx     r12,word ptr [rcx+14]
       mov       [rsp+80],r12d
       movsx     rsi,word ptr [rcx+16]
       mov       [rsp+7C],esi
       movsx     rsi,word ptr [rcx+18]
       mov       [rsp+78],esi
       movsx     rsi,word ptr [rcx+1A]
       mov       [rsp+74],esi
       movsx     rsi,word ptr [rcx+1C]
       mov       [rsp+70],esi
       movsx     rcx,word ptr [rcx+1E]
       mov       [rsp+6C],ecx
       lea       esi,[rdi+1]
       shl       rsi,5
       lea       rsi,[rbx+rsi+10]
       movsx     r12,word ptr [rsi]
       mov       [rsp+68],r12d
       movsx     r15,word ptr [rsi+2]
       movsx     r14,word ptr [rsi+4]
       movsx     rbp,word ptr [rsi+6]
       movsx     rcx,word ptr [rsi+8]
       mov       [rsp+64],ecx
       movsx     rbx,word ptr [rsi+0A]
       movsx     r13,word ptr [rsi+0C]
       movsx     r11,word ptr [rsi+0E]
       mov       [rsp+60],r11d
       movsx     r10,word ptr [rsi+10]
       mov       [rsp+5C],r10d
       movsx     rax,word ptr [rsi+12]
       mov       [rsp+58],eax
       movsx     rax,word ptr [rsi+14]
       mov       [rsp+54],eax
       movsx     rax,word ptr [rsi+16]
       mov       [rsp+50],eax
       movsx     rax,word ptr [rsi+18]
       mov       [rsp+4C],eax
       movsx     rax,word ptr [rsi+1A]
       mov       [rsp+48],eax
       movsx     rax,word ptr [rsi+1C]
       mov       [rsp+44],eax
       movsx     rsi,word ptr [rsi+1E]
       imul      r12d,edx
       movsx     r12,r12w
       mov       [rsp+15C],r12d
       mov       r12d,r15d
       imul      r12d,edx
       movsx     r12,r12w
       mov       [rsp+158],r12d
       mov       r12d,r14d
       imul      r12d,edx
       movsx     r12,r12w
       imul      edx,ebp
       movsx     rdx,dx
       mov       [rsp+154],edx
       mov       edx,[rsp+15C]
       mov       [rsp+150],edx
       mov       edx,[rsp+158]
       mov       [rsp+14C],edx
       mov       [rsp+148],r12d
       mov       r12d,ecx
       imul      r12d,r8d
       movsx     r12,r12w
       mov       edx,ebx
       imul      edx,r8d
       movsx     rdx,dx
       mov       [rsp+144],edx
       mov       edx,r13d
       imul      edx,r8d
       movsx     rdx,dx
       imul      r8d,r11d
       movsx     r8,r8w
       mov       [rsp+140],r8d
       mov       r8d,[rsp+144]
       mov       [rsp+13C],edx
       mov       edx,[rsp+150]
       add       edx,r12d
       movsx     rdx,dx
       mov       r12d,[rsp+14C]
       add       r8d,r12d
       movsx     r8,r8w
       mov       [rsp+138],r8d
       mov       r12d,[rsp+148]
       mov       r8d,[rsp+13C]
       add       r8d,r12d
       movsx     r8,r8w
       mov       [rsp+134],r8d
       mov       r12d,[rsp+154]
       mov       r8d,[rsp+140]
       add       r8d,r12d
       movsx     r8,r8w
       mov       [rsp+130],r8d
       mov       [rsp+12C],edx
       mov       r12d,[rsp+138]
       mov       [rsp+128],r12d
       mov       r8d,[rsp+134]
       mov       [rsp+124],r8d
       mov       r8d,r10d
       imul      r8d,r9d
       movsx     r8,r8w
       mov       r12d,[rsp+58]
       mov       edx,r12d
       imul      edx,r9d
       movsx     rdx,dx
       mov       r12d,[rsp+54]
       imul      r12d,r9d
       movsx     r12,r12w
       mov       [rsp+120],r12d
       mov       r12d,[rsp+50]
       imul      r9d,r12d
       movsx     r9,r9w
       mov       [rsp+11C],r9d
       mov       r9d,[rsp+120]
       mov       [rsp+118],r9d
       mov       r9d,[rsp+12C]
       add       r8d,r9d
       movsx     r8,r8w
       mov       r9d,[rsp+128]
       add       edx,r9d
       movsx     rdx,dx
       mov       r9d,[rsp+124]
       mov       r12d,[rsp+118]
       add       r9d,r12d
       movsx     r9,r9w
       mov       [rsp+114],r9d
       mov       r12d,[rsp+130]
       mov       r9d,[rsp+11C]
       add       r9d,r12d
       movsx     r9,r9w
       mov       [rsp+110],r9d
       mov       [rsp+10C],r8d
       mov       [rsp+108],edx
       mov       r12d,[rsp+114]
       mov       [rsp+104],r12d
       mov       r9d,[rsp+4C]
       mov       r12d,[rsp+9C]
       mov       edx,r9d
       imul      edx,r12d
       movsx     rdx,dx
       mov       r8d,[rsp+48]
       mov       r9d,r8d
       imul      r9d,r12d
       movsx     r9,r9w
       mov       r8d,eax
       imul      r8d,r12d
       movsx     r8,r8w
       imul      r12d,esi
       movsx     r12,r12w
       mov       [rsp+100],r12d
       mov       r12d,[rsp+10C]
       add       edx,r12d
       movsx     r12,dx
       mov       edx,[rsp+108]
       add       edx,r9d
       movsx     r9,dx
       mov       edx,[rsp+104]
       add       edx,r8d
       movsx     r8,dx
       mov       [rsp+0FC],r8d
       mov       edx,[rsp+110]
       mov       r8d,[rsp+100]
       add       edx,r8d
       movsx     r8,dx
       mov       [rsp+0F8],r8d
       mov       [rsp+0F4],r12d
       mov       [rsp+0F0],r9d
       mov       edx,[rsp+0FC]
       mov       [rsp+0EC],edx
       mov       r12d,[rsp+68]
       mov       r9d,[rsp+98]
       mov       r8d,r12d
       imul      r8d,r9d
       movsx     r8,r8w
       mov       edx,r15d
       imul      edx,r9d
       movsx     rdx,dx
       mov       r12d,r14d
       imul      r12d,r9d
       movsx     r12,r12w
       imul      r9d,ebp
       movsx     r9,r9w
       mov       [rsp+0E8],r9d
       mov       [rsp+0E4],r8d
       mov       [rsp+0E0],edx
       mov       [rsp+0DC],r12d
       mov       r12d,[rsp+94]
       mov       r9d,ecx
       imul      r9d,r12d
       movsx     r9,r9w
       mov       r8d,ebx
       imul      r8d,r12d
       movsx     r8,r8w
       mov       edx,r13d
       imul      edx,r12d
       movsx     rdx,dx
       mov       [rsp+0D8],edx
       imul      r12d,r11d
       movsx     r12,r12w
       mov       [rsp+0CC],r12d
       xor       r12d,r12d
       mov       [rsp+0D0],r12
       mov       r12d,[rsp+0CC]
       mov       [rsp+20],r12d
       lea       rcx,[rsp+0D0]
       mov       edx,r9d
       mov       r9d,[rsp+0D8]
       call      qword ptr [7FFDDA84F018]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]]..ctor(Int16, Int16, Int16, Int16)
       movsx     rcx,word ptr [rsp+0D0]
       movsx     rdx,word ptr [rsp+0D2]
       movsx     rax,word ptr [rsp+0D4]
       movsx     r12,word ptr [rsp+0D6]
       mov       r8d,[rsp+0E4]
       add       ecx,r8d
       movsx     r8,cx
       mov       [rsp+0C8],r8d
       mov       ecx,[rsp+0E0]
       add       ecx,edx
       movsx     r10,cx
       mov       [rsp+0C4],r10d
       mov       ecx,[rsp+0DC]
       mov       edx,eax
       call      qword ptr [7FFDDA84ED48]; Silk.NET.Maths.Scalar.Add[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       mov       [rsp+0C0],eax
       xor       ecx,ecx
       mov       [rsp+0B8],rcx
       mov       ecx,[rsp+0E8]
       mov       edx,r12d
       call      qword ptr [7FFDDA84ED48]; Silk.NET.Maths.Scalar.Add[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       mov       [rsp+20],eax
       lea       rcx,[rsp+0B8]
       mov       edx,[rsp+0C8]
       mov       r8d,[rsp+0C4]
       mov       r9d,[rsp+0C0]
       call      qword ptr [7FFDDA84F018]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]]..ctor(Int16, Int16, Int16, Int16)
       mov       rcx,[rsp+0B8]
       mov       [rsp+200],rcx
       mov       r12d,[rsp+5C]
       movzx     ecx,r12w
       mov       eax,[rsp+58]
       movzx     edx,ax
       shl       edx,10
       or        ecx,edx
       mov       r8d,[rsp+54]
       movzx     edx,r8w
       shl       rdx,20
       or        rcx,rdx
       mov       r10d,[rsp+50]
       mov       edx,r10d
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+90]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+1F8],rax
       mov       rcx,[rsp+200]
       mov       rdx,[rsp+1F8]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+1F0],rax
       mov       eax,[rsp+4C]
       movzx     ecx,ax
       mov       r8d,[rsp+48]
       movzx     edx,r8w
       shl       edx,10
       or        ecx,edx
       mov       r10d,[rsp+44]
       movzx     edx,r10w
       shl       rdx,20
       or        rcx,rdx
       mov       edx,esi
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+8C]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+1E8],rax
       mov       rcx,[rsp+1F0]
       mov       rdx,[rsp+1E8]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+1E0],rax
       mov       eax,[rsp+68]
       movzx     ecx,ax
       movzx     edx,r15w
       shl       edx,10
       or        ecx,edx
       movzx     edx,r14w
       shl       rdx,20
       or        rcx,rdx
       mov       edx,ebp
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+88]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+1D8],rax
       mov       ecx,[rsp+64]
       mov       edx,[rsp+84]
       call      qword ptr [7FFDDA84EBE0]; Silk.NET.Maths.Scalar.Multiply[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       mov       [rsp+0B4],eax
       mov       ecx,ebx
       mov       edx,[rsp+84]
       call      qword ptr [7FFDDA84EBE0]; Silk.NET.Maths.Scalar.Multiply[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       mov       [rsp+0B0],eax
       mov       ecx,r13d
       mov       edx,[rsp+84]
       call      qword ptr [7FFDDA84EBE0]; Silk.NET.Maths.Scalar.Multiply[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       mov       [rsp+0AC],eax
       xor       ecx,ecx
       mov       [rsp+0A0],rcx
       mov       ecx,[rsp+60]
       mov       edx,[rsp+84]
       call      qword ptr [7FFDDA84EBE0]; Silk.NET.Maths.Scalar.Multiply[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       mov       [rsp+20],eax
       lea       rcx,[rsp+0A0]
       mov       edx,[rsp+0B4]
       mov       r8d,[rsp+0B0]
       mov       r9d,[rsp+0AC]
       call      qword ptr [7FFDDA84F018]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]]..ctor(Int16, Int16, Int16, Int16)
       mov       rcx,[rsp+1D8]
       mov       rdx,[rsp+0A0]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+1D0],rax
       movzx     ecx,r12w
       mov       eax,[rsp+58]
       movzx     edx,ax
       shl       edx,10
       or        ecx,edx
       mov       r8d,[rsp+54]
       movzx     edx,r8w
       shl       rdx,20
       or        rcx,rdx
       mov       r10d,[rsp+50]
       mov       edx,r10d
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+80]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+1C8],rax
       mov       rcx,[rsp+1D0]
       mov       rdx,[rsp+1C8]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+1C0],rax
       mov       eax,[rsp+4C]
       movzx     ecx,ax
       mov       r8d,[rsp+48]
       movzx     edx,r8w
       shl       edx,10
       or        ecx,edx
       mov       r10d,[rsp+44]
       movzx     edx,r10w
       shl       rdx,20
       or        rcx,rdx
       mov       edx,esi
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+7C]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+1B8],rax
       mov       rcx,[rsp+1C0]
       mov       rdx,[rsp+1B8]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+1B0],rax
       mov       ecx,[rsp+68]
       movzx     ecx,cx
       movzx     edx,r15w
       shl       edx,10
       or        ecx,edx
       movzx     edx,r14w
       shl       rdx,20
       or        rcx,rdx
       mov       edx,ebp
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+78]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+1A8],rax
       mov       ebp,[rsp+64]
       movzx     ecx,bp
       movzx     edx,bx
       shl       edx,10
       or        ecx,edx
       movzx     edx,r13w
       shl       rdx,20
       or        rcx,rdx
       mov       ebx,[rsp+60]
       mov       edx,ebx
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+74]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+1A0],rax
       mov       rcx,[rsp+1A8]
       mov       rdx,[rsp+1A0]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+198],rax
       movzx     ecx,r12w
       mov       r12d,[rsp+58]
       movzx     edx,r12w
       shl       edx,10
       or        ecx,edx
       mov       r12d,[rsp+54]
       movzx     edx,r12w
       shl       rdx,20
       or        rcx,rdx
       mov       r12d,[rsp+50]
       mov       edx,r12d
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+70]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+190],rax
       mov       rcx,[rsp+198]
       mov       rdx,[rsp+190]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+188],rax
       mov       ebx,[rsp+4C]
       movzx     ecx,bx
       mov       ebx,[rsp+48]
       movzx     edx,bx
       shl       edx,10
       or        ecx,edx
       mov       ebx,[rsp+44]
       movzx     edx,bx
       shl       rdx,20
       or        rcx,rdx
       mov       edx,esi
       shl       rdx,30
       or        rcx,rdx
       mov       edx,[rsp+6C]
       call      qword ptr [7FFDDA84F030]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       mov       [rsp+180],rax
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+160],ymm0
       mov       rcx,[rsp+188]
       mov       rdx,[rsp+180]
       call      qword ptr [7FFDDA84EA60]; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rsp+20],rax
       mov       r12d,[rsp+0F4]
       movzx     edx,r12w
       mov       ebx,[rsp+0F0]
       movzx     ecx,bx
       shl       ecx,10
       or        edx,ecx
       mov       ebx,[rsp+0EC]
       movzx     ecx,bx
       shl       rcx,20
       or        rdx,rcx
       mov       ebx,[rsp+0F8]
       mov       ecx,ebx
       shl       rcx,30
       or        rdx,rcx
       lea       rcx,[rsp+160]
       mov       r8,[rsp+1E0]
       mov       r9,[rsp+1B0]
       call      qword ptr [7FFDDA84EBC8]; Silk.NET.Maths.Matrix4X4`1[[System.Int16, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       rax,rdi
       shl       rax,5
       mov       rsi,[rsp+30]
       vmovdqu32 ymm0,[rsp+160]
       vmovdqu   ymmword ptr [rsi+rax+10],ymm0
       inc       edi
       cmp       edi,1869F
       mov       rbx,[rsp+38]
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,208
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 2548

; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]]..ctor(Int16, Int16, Int16, Int16)
       movsx     rax,dx
       movsx     rdx,r8w
       movsx     r8,r9w
       movsx     r10,word ptr [rsp+28]
       mov       [rcx],ax
       mov       [rcx+2],dx
       mov       [rcx+4],r8w
       mov       [rcx+6],r10w
       ret
; Total bytes of code 36

; Silk.NET.Maths.Scalar.Add[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       add       ecx,edx
       movsx     rax,cx
       ret
; Total bytes of code 7

; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int16>, Int16)
       movsx     rax,cx
       mov       r8,rcx
       sar       r8,10
       movsx     r8,r8w
       mov       r10,rcx
       sar       r10,20
       movsx     r10,r10w
       sar       rcx,30
       movsx     rcx,cx
       movsx     rdx,dx
       imul      eax,edx
       cwde
       imul      r8d,edx
       movsx     r8,r8w
       imul      r10d,edx
       movsx     r10,r10w
       imul      ecx,edx
       movsx     rcx,cx
       movzx     eax,ax
       movzx     edx,r8w
       shl       edx,10
       or        eax,edx
       movzx     edx,r10w
       shl       rdx,20
       or        rax,rdx
       mov       ecx,ecx
       shl       rcx,30
       or        rax,rcx
       ret
; Total bytes of code 98

; Silk.NET.Maths.Vector4D`1[[System.Int16, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       push      rbx
       movsx     rax,cx
       mov       r8,rcx
       sar       r8,10
       movsx     r8,r8w
       mov       r10,rcx
       sar       r10,20
       movsx     r10,r10w
       sar       rcx,30
       movsx     rcx,cx
       movsx     r9,dx
       mov       r11,rdx
       sar       r11,10
       movsx     r11,r11w
       mov       rbx,rdx
       sar       rbx,20
       movsx     rbx,bx
       sar       rdx,30
       movsx     rdx,dx
       add       eax,r9d
       cwde
       add       r8d,r11d
       movsx     r8,r8w
       add       r10d,ebx
       movsx     r10,r10w
       add       ecx,edx
       movsx     rcx,cx
       movzx     eax,ax
       movzx     edx,r8w
       shl       edx,10
       or        eax,edx
       movzx     edx,r10w
       shl       rdx,20
       or        rax,rdx
       mov       ecx,ecx
       shl       rcx,30
       or        rax,rcx
       pop       rbx
       ret
; Total bytes of code 127

; Silk.NET.Maths.Scalar.Multiply[[System.Int16, System.Private.CoreLib]](Int16, Int16)
       imul      ecx,edx
       movsx     rax,cx
       ret
; Total bytes of code 8

; Silk.NET.Maths.Matrix4X4`1[[System.Int16, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>, Silk.NET.Maths.Vector4D`1<Int16>)
       mov       [rcx],rdx
       mov       [rcx+8],r8
       mov       [rcx+10],r9
       mov       rax,[rsp+28]
       mov       [rcx+18],rax
       ret
; Total bytes of code 21
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int16, System.Private.CoreLib]].Transpose()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rax,251CC400BE0
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,251CC400BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       movsx     r9,word ptr [r10]
       movsx     r11,word ptr [r10+2]
       movsx     rbx,word ptr [r10+4]
       movsx     rsi,word ptr [r10+6]
       mov       [rsp+24],esi
       movsx     rdi,word ptr [r10+8]
       movsx     rbp,word ptr [r10+0A]
       movsx     r14,word ptr [r10+0C]
       movsx     r15,word ptr [r10+0E]
       mov       [rsp+20],r15d
       movsx     r13,word ptr [r10+10]
       movsx     r12,word ptr [r10+12]
       movsx     rax,word ptr [r10+14]
       movsx     rcx,word ptr [r10+16]
       mov       [rsp+1C],ecx
       movsx     rcx,word ptr [r10+18]
       movsx     r15,word ptr [r10+1A]
       movsx     rsi,word ptr [r10+1C]
       movsx     r10,word ptr [r10+1E]
       mov       [rsp+18],r10d
       mov       r10,rdx
       add       r10,[rsp+8]
       mov       [r10],r9w
       mov       [r10+2],di
       mov       [r10+4],r13w
       mov       [r10+6],cx
       mov       [r10+8],r11w
       mov       [r10+0A],bp
       mov       [r10+0C],r12w
       mov       [r10+0E],r15w
       mov       [r10+10],bx
       mov       [r10+12],r14w
       mov       [r10+14],ax
       mov       [r10+16],si
       mov       esi,[rsp+24]
       mov       [r10+18],si
       mov       r15d,[rsp+20]
       mov       [r10+1A],r15w
       mov       ecx,[rsp+1C]
       mov       [r10+1C],cx
       mov       eax,[rsp+18]
       mov       [r10+1E],ax
       add       rdx,20
       dec       r8d
       mov       rax,[rsp+10]
       jne       near ptr M00_L00
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 303
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int16, System.Private.CoreLib]].Determinant()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rcx,1F87FC00BE0
       mov       rbx,[rcx]
       mov       rcx,1F87FC00C00
       mov       rsi,[rcx]
       xor       edi,edi
       mov       ebp,186A0
M00_L00:
       mov       rcx,rdi
       shl       rcx,4
       lea       rcx,[rbx+rcx+10]
       call      qword ptr [7FFDDA85EAC0]; Silk.NET.Maths.Matrix4X4`1[[System.Int16, System.Private.CoreLib]].GetDeterminant()
       mov       [rsi+rdi+10],ax
       add       rdi,2
       dec       ebp
       jne       short M00_L00
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 81

; Silk.NET.Maths.Matrix4X4`1[[System.Int16, System.Private.CoreLib]].GetDeterminant()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,18
       movsx     rax,word ptr [rcx]
       movsx     rdx,word ptr [rcx+2]
       mov       [rsp+14],edx
       movsx     r8,word ptr [rcx+4]
       mov       [rsp+10],r8d
       movsx     r10,word ptr [rcx+6]
       mov       [rsp+0C],r10d
       movsx     r9,word ptr [rcx+8]
       movsx     r11,word ptr [rcx+0A]
       movsx     rbx,word ptr [rcx+0C]
       movsx     rsi,word ptr [rcx+0E]
       movsx     rdi,word ptr [rcx+10]
       movsx     rbp,word ptr [rcx+12]
       movsx     r14,word ptr [rcx+14]
       movsx     r15,word ptr [rcx+16]
       movsx     r13,word ptr [rcx+18]
       movsx     r12,word ptr [rcx+1A]
       movsx     r10,word ptr [rcx+1C]
       movsx     rcx,word ptr [rcx+1E]
       mov       r8d,r14d
       imul      r8d,ecx
       movsx     r8,r8w
       mov       edx,r15d
       imul      edx,r10d
       sub       r8d,edx
       movsx     rdx,r8w
       mov       [rsp+8],edx
       mov       r8d,ebp
       imul      r8d,ecx
       movsx     r8,r8w
       mov       edx,r15d
       imul      edx,r12d
       sub       r8d,edx
       movsx     rdx,r8w
       mov       [rsp+4],edx
       mov       r8d,ebp
       imul      r8d,r10d
       movsx     r8,r8w
       mov       edx,r14d
       imul      edx,r12d
       sub       r8d,edx
       movsx     rdx,r8w
       imul      ecx,edi
       movsx     rcx,cx
       imul      r15d,r13d
       sub       ecx,r15d
       movsx     rcx,cx
       imul      r10d,edi
       movsx     r8,r10w
       imul      r14d,r13d
       sub       r8d,r14d
       movsx     r8,r8w
       imul      edi,r12d
       movsx     r10,di
       imul      ebp,r13d
       sub       r10d,ebp
       movsx     r10,r10w
       mov       edi,[rsp+8]
       mov       ebp,r11d
       imul      ebp,edi
       movsx     rbp,bp
       mov       r14d,[rsp+4]
       mov       r15d,ebx
       imul      r15d,r14d
       sub       ebp,r15d
       movsx     rbp,bp
       mov       r15d,esi
       imul      r15d,edx
       add       ebp,r15d
       imul      eax,ebp
       cwde
       imul      edi,r9d
       movsx     rdi,di
       mov       ebp,ebx
       imul      ebp,ecx
       sub       edi,ebp
       movsx     rdi,di
       mov       ebp,esi
       imul      ebp,r8d
       add       edi,ebp
       imul      edi,[rsp+14]
       movsx     rdi,di
       sub       eax,edi
       cwde
       imul      r14d,r9d
       movsx     rdi,r14w
       imul      ecx,r11d
       sub       edi,ecx
       movsx     rcx,di
       imul      esi,r10d
       add       ecx,esi
       imul      ecx,[rsp+10]
       movsx     rcx,cx
       imul      edx,r9d
       movsx     rdx,dx
       imul      r8d,r11d
       sub       edx,r8d
       movsx     rdx,dx
       imul      r10d,ebx
       add       edx,r10d
       imul      edx,[rsp+0C]
       movsx     rdx,dx
       sub       ecx,edx
       add       eax,ecx
       cwde
       add       rsp,18
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 424
```
