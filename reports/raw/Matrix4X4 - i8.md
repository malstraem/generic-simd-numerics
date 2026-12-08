## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean       | Error    | StdDev   | Code Size |
|------------ |-----------:|---------:|---------:|----------:|
| Add         |   752.8 μs |  5.63 μs |  4.40 μs |     673 B |
| Subtract    |   761.3 μs |  3.12 μs |  2.27 μs |     674 B |
| Multiply    | 4,623.8 μs |  0.40 μs |  2.09 μs |   2,532 B |
| Transpose   |   354.8 μs |  1.55 μs |  1.29 μs |     287 B |
| Determinant |   711.0 μs | 10.70 μs | 10.01 μs |     491 B |

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Byte, System.Private.CoreLib]].Add()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rax,1E582800BE0
       mov       rax,[rax]
       mov       rcx,1E582800BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       movzx     r9d,byte ptr [r10]
       movzx     r11d,byte ptr [r10+1]
       movzx     ebx,byte ptr [r10+2]
       movzx     esi,byte ptr [r10+3]
       movzx     edi,byte ptr [r10+4]
       movzx     ebp,byte ptr [r10+5]
       mov       [rsp+60],ebp
       movzx     r14d,byte ptr [r10+6]
       mov       [rsp+5C],r14d
       movzx     r15d,byte ptr [r10+7]
       mov       [rsp+58],r15d
       movzx     r13d,byte ptr [r10+8]
       mov       [rsp+54],r13d
       movzx     r12d,byte ptr [r10+9]
       mov       [rsp+50],r12d
       movzx     ecx,byte ptr [r10+0A]
       mov       [rsp+4C],ecx
       movzx     ecx,byte ptr [r10+0B]
       mov       [rsp+48],ecx
       movzx     ecx,byte ptr [r10+0C]
       mov       [rsp+44],ecx
       movzx     ecx,byte ptr [r10+0D]
       mov       [rsp+40],ecx
       movzx     ecx,byte ptr [r10+0E]
       mov       [rsp+3C],ecx
       movzx     r10d,byte ptr [r10+0F]
       mov       [rsp+38],r10d
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       movzx     ecx,byte ptr [r10]
       movzx     r12d,byte ptr [r10+1]
       movzx     r13d,byte ptr [r10+2]
       movzx     r15d,byte ptr [r10+3]
       movzx     r14d,byte ptr [r10+4]
       movzx     ebp,byte ptr [r10+5]
       mov       [rsp+34],ebp
       movzx     ebp,byte ptr [r10+6]
       mov       [rsp+30],ebp
       movzx     ebp,byte ptr [r10+7]
       mov       [rsp+2C],ebp
       movzx     ebp,byte ptr [r10+8]
       mov       [rsp+28],ebp
       movzx     ebp,byte ptr [r10+9]
       mov       [rsp+24],ebp
       movzx     ebp,byte ptr [r10+0A]
       mov       [rsp+20],ebp
       movzx     ebp,byte ptr [r10+0B]
       mov       [rsp+1C],ebp
       movzx     ebp,byte ptr [r10+0C]
       mov       [rsp+18],ebp
       movzx     ebp,byte ptr [r10+0D]
       mov       [rsp+14],ebp
       movzx     ebp,byte ptr [r10+0E]
       movzx     r10d,byte ptr [r10+0F]
       add       ecx,r9d
       movzx     ecx,cl
       add       r11d,r12d
       movzx     r9d,r11b
       add       ebx,r13d
       movzx     r11d,bl
       add       esi,r15d
       movzx     ebx,sil
       add       edi,r14d
       movzx     esi,dil
       mov       edi,[rsp+60]
       mov       r14d,[rsp+34]
       add       edi,r14d
       movzx     edi,dil
       mov       r14d,[rsp+5C]
       mov       r15d,[rsp+30]
       add       r14d,r15d
       movzx     r14d,r14b
       mov       r15d,[rsp+58]
       mov       r13d,[rsp+2C]
       add       r15d,r13d
       movzx     r15d,r15b
       mov       [rsp+74],r15d
       mov       [rsp+70],edi
       mov       [rsp+6C],r14d
       mov       r13d,[rsp+54]
       mov       r12d,[rsp+28]
       add       r13d,r12d
       movzx     r13d,r13b
       mov       r12d,[rsp+50]
       mov       r15d,[rsp+24]
       add       r15d,r12d
       movzx     r15d,r15b
       mov       r12d,[rsp+4C]
       mov       r14d,[rsp+20]
       add       r14d,r12d
       movzx     r14d,r14b
       mov       r12d,[rsp+48]
       mov       edi,[rsp+1C]
       add       edi,r12d
       movzx     edi,dil
       mov       [rsp+68],edi
       mov       [rsp+64],r14d
       mov       r12d,[rsp+44]
       mov       edi,[rsp+18]
       add       edi,r12d
       movzx     edi,dil
       mov       r12d,[rsp+40]
       mov       r14d,[rsp+14]
       add       r14d,r12d
       movzx     r14d,r14b
       mov       r12d,[rsp+3C]
       add       ebp,r12d
       movzx     ebp,bpl
       mov       r12d,[rsp+38]
       add       r10d,r12d
       movzx     r10d,r10b
       mov       r12,[rsp+8]
       lea       r8,[r12+r8+10]
       mov       [r8],cl
       mov       [r8+1],r9b
       mov       [r8+2],r11b
       mov       [r8+3],bl
       mov       [r8+4],sil
       mov       ecx,[rsp+70]
       mov       [r8+5],cl
       mov       ecx,[rsp+6C]
       mov       [r8+6],cl
       mov       ecx,[rsp+74]
       mov       [r8+7],cl
       mov       [r8+8],r13b
       mov       [r8+9],r15b
       mov       ecx,[rsp+64]
       mov       [r8+0A],cl
       mov       ecx,[rsp+68]
       mov       [r8+0B],cl
       mov       [r8+0C],dil
       mov       [r8+0D],r14b
       mov       [r8+0E],bpl
       mov       [r8+0F],r10b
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
; Total bytes of code 673
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Byte, System.Private.CoreLib]].Subtract()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rax,19A32800BF0
       mov       rax,[rax]
       mov       rcx,19A32800BF8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       movzx     r9d,byte ptr [r10]
       movzx     r11d,byte ptr [r10+1]
       movzx     ebx,byte ptr [r10+2]
       movzx     esi,byte ptr [r10+3]
       movzx     edi,byte ptr [r10+4]
       movzx     ebp,byte ptr [r10+5]
       mov       [rsp+60],ebp
       movzx     r14d,byte ptr [r10+6]
       mov       [rsp+5C],r14d
       movzx     r15d,byte ptr [r10+7]
       mov       [rsp+58],r15d
       movzx     r13d,byte ptr [r10+8]
       mov       [rsp+54],r13d
       movzx     r12d,byte ptr [r10+9]
       mov       [rsp+50],r12d
       movzx     ecx,byte ptr [r10+0A]
       mov       [rsp+4C],ecx
       movzx     ecx,byte ptr [r10+0B]
       mov       [rsp+48],ecx
       movzx     ecx,byte ptr [r10+0C]
       mov       [rsp+44],ecx
       movzx     ecx,byte ptr [r10+0D]
       mov       [rsp+40],ecx
       movzx     ecx,byte ptr [r10+0E]
       mov       [rsp+3C],ecx
       movzx     r10d,byte ptr [r10+0F]
       mov       [rsp+38],r10d
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       movzx     ecx,byte ptr [r10]
       movzx     r12d,byte ptr [r10+1]
       movzx     r13d,byte ptr [r10+2]
       movzx     r15d,byte ptr [r10+3]
       movzx     r14d,byte ptr [r10+4]
       movzx     ebp,byte ptr [r10+5]
       mov       [rsp+34],ebp
       movzx     ebp,byte ptr [r10+6]
       mov       [rsp+30],ebp
       movzx     ebp,byte ptr [r10+7]
       mov       [rsp+2C],ebp
       movzx     ebp,byte ptr [r10+8]
       mov       [rsp+28],ebp
       movzx     ebp,byte ptr [r10+9]
       mov       [rsp+24],ebp
       movzx     ebp,byte ptr [r10+0A]
       mov       [rsp+20],ebp
       movzx     ebp,byte ptr [r10+0B]
       mov       [rsp+1C],ebp
       movzx     ebp,byte ptr [r10+0C]
       mov       [rsp+18],ebp
       movzx     ebp,byte ptr [r10+0D]
       mov       [rsp+14],ebp
       movzx     ebp,byte ptr [r10+0E]
       movzx     r10d,byte ptr [r10+0F]
       sub       r9d,ecx
       movzx     ecx,r9b
       sub       r11d,r12d
       movzx     r9d,r11b
       sub       ebx,r13d
       movzx     r11d,bl
       sub       esi,r15d
       movzx     ebx,sil
       sub       edi,r14d
       movzx     esi,dil
       mov       edi,[rsp+60]
       mov       r14d,[rsp+34]
       sub       edi,r14d
       movzx     edi,dil
       mov       r14d,[rsp+5C]
       mov       r15d,[rsp+30]
       sub       r14d,r15d
       movzx     r14d,r14b
       mov       r15d,[rsp+58]
       mov       r13d,[rsp+2C]
       sub       r15d,r13d
       movzx     r15d,r15b
       mov       [rsp+74],r15d
       mov       [rsp+70],edi
       mov       [rsp+6C],r14d
       mov       r13d,[rsp+54]
       mov       r12d,[rsp+28]
       sub       r13d,r12d
       movzx     r13d,r13b
       mov       r12d,[rsp+50]
       mov       r15d,[rsp+24]
       sub       r12d,r15d
       movzx     r15d,r12b
       mov       r12d,[rsp+4C]
       mov       r14d,[rsp+20]
       sub       r12d,r14d
       movzx     r14d,r12b
       mov       r12d,[rsp+48]
       mov       edi,[rsp+1C]
       sub       r12d,edi
       movzx     edi,r12b
       mov       [rsp+68],edi
       mov       [rsp+64],r14d
       mov       r12d,[rsp+44]
       mov       edi,[rsp+18]
       sub       r12d,edi
       movzx     edi,r12b
       mov       r12d,[rsp+40]
       mov       r14d,[rsp+14]
       sub       r12d,r14d
       movzx     r14d,r12b
       mov       r12d,[rsp+3C]
       sub       r12d,ebp
       movzx     ebp,r12b
       mov       r12d,[rsp+38]
       sub       r12d,r10d
       movzx     r10d,r12b
       mov       r12,[rsp+8]
       lea       r8,[r12+r8+10]
       mov       [r8],cl
       mov       [r8+1],r9b
       mov       [r8+2],r11b
       mov       [r8+3],bl
       mov       [r8+4],sil
       mov       ecx,[rsp+70]
       mov       [r8+5],cl
       mov       ecx,[rsp+6C]
       mov       [r8+6],cl
       mov       ecx,[rsp+74]
       mov       [r8+7],cl
       mov       [r8+8],r13b
       mov       [r8+9],r15b
       mov       ecx,[rsp+64]
       mov       [r8+0A],cl
       mov       ecx,[rsp+68]
       mov       [r8+0B],cl
       mov       [r8+0C],dil
       mov       [r8+0D],r14b
       mov       [r8+0E],bpl
       mov       [r8+0F],r10b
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
; Total bytes of code 674
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Byte, System.Private.CoreLib]].Multiply()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,1D8
       mov       rcx,1C8A2400BF0
       mov       rbx,[rcx]
       mov       [rsp+38],rbx
       mov       rcx,1C8A2400BF8
       mov       rsi,[rcx]
       mov       [rsp+30],rsi
       xor       edi,edi
M00_L00:
       mov       rcx,rdi
       shl       rcx,4
       lea       rcx,[rbx+rcx+10]
       movzx     edx,byte ptr [rcx]
       movzx     eax,byte ptr [rcx+1]
       movzx     r8d,byte ptr [rcx+2]
       movzx     r10d,byte ptr [rcx+3]
       mov       [rsp+9C],r10d
       movzx     r9d,byte ptr [rcx+4]
       mov       [rsp+98],r9d
       movzx     r11d,byte ptr [rcx+5]
       mov       [rsp+94],r11d
       movzx     ebp,byte ptr [rcx+6]
       mov       [rsp+90],ebp
       movzx     r14d,byte ptr [rcx+7]
       mov       [rsp+8C],r14d
       movzx     r15d,byte ptr [rcx+8]
       mov       [rsp+88],r15d
       movzx     r13d,byte ptr [rcx+9]
       mov       [rsp+84],r13d
       movzx     r12d,byte ptr [rcx+0A]
       mov       [rsp+80],r12d
       movzx     esi,byte ptr [rcx+0B]
       mov       [rsp+7C],esi
       movzx     esi,byte ptr [rcx+0C]
       mov       [rsp+78],esi
       movzx     esi,byte ptr [rcx+0D]
       mov       [rsp+74],esi
       movzx     r12d,byte ptr [rcx+0E]
       mov       [rsp+70],r12d
       movzx     ecx,byte ptr [rcx+0F]
       mov       [rsp+6C],ecx
       lea       r12d,[rdi+1]
       shl       r12,4
       lea       r12,[rbx+r12+10]
       movzx     r13d,byte ptr [r12]
       mov       [rsp+68],r13d
       movzx     r15d,byte ptr [r12+1]
       movzx     r14d,byte ptr [r12+2]
       movzx     ebp,byte ptr [r12+3]
       movzx     ecx,byte ptr [r12+4]
       mov       [rsp+64],ecx
       movzx     ebx,byte ptr [r12+5]
       movzx     esi,byte ptr [r12+6]
       movzx     r11d,byte ptr [r12+7]
       mov       [rsp+60],r11d
       movzx     r9d,byte ptr [r12+8]
       mov       [rsp+5C],r9d
       movzx     r10d,byte ptr [r12+9]
       mov       [rsp+58],r10d
       movzx     r10d,byte ptr [r12+0A]
       mov       [rsp+54],r10d
       movzx     r10d,byte ptr [r12+0B]
       mov       [rsp+50],r10d
       movzx     r10d,byte ptr [r12+0C]
       mov       [rsp+4C],r10d
       movzx     r10d,byte ptr [r12+0D]
       mov       [rsp+48],r10d
       movzx     r10d,byte ptr [r12+0E]
       mov       [rsp+44],r10d
       movzx     r12d,byte ptr [r12+0F]
       imul      r13d,edx
       movzx     r13d,r13b
       mov       [rsp+144],r13d
       mov       r13d,r15d
       imul      r13d,edx
       movzx     r13d,r13b
       mov       [rsp+140],r13d
       mov       r13d,r14d
       imul      r13d,edx
       movzx     r13d,r13b
       imul      edx,ebp
       movzx     edx,dl
       mov       [rsp+13C],edx
       mov       edx,[rsp+144]
       mov       [rsp+138],edx
       mov       edx,[rsp+140]
       mov       [rsp+134],edx
       mov       [rsp+130],r13d
       mov       r13d,ecx
       imul      r13d,eax
       movzx     r13d,r13b
       mov       edx,ebx
       imul      edx,eax
       movzx     edx,dl
       mov       [rsp+12C],edx
       mov       edx,esi
       imul      edx,eax
       movzx     edx,dl
       imul      eax,r11d
       movzx     eax,al
       mov       [rsp+128],eax
       mov       eax,[rsp+12C]
       mov       [rsp+124],edx
       mov       edx,[rsp+138]
       add       edx,r13d
       movzx     edx,dl
       mov       r13d,[rsp+134]
       add       eax,r13d
       movzx     eax,al
       mov       [rsp+120],eax
       mov       r13d,[rsp+130]
       mov       eax,[rsp+124]
       add       eax,r13d
       movzx     eax,al
       mov       [rsp+11C],eax
       mov       r13d,[rsp+13C]
       mov       eax,[rsp+128]
       add       eax,r13d
       movzx     eax,al
       mov       [rsp+118],eax
       mov       [rsp+114],edx
       mov       r13d,[rsp+120]
       mov       [rsp+110],r13d
       mov       eax,[rsp+11C]
       mov       [rsp+10C],eax
       mov       eax,r9d
       imul      eax,r8d
       movzx     eax,al
       mov       r13d,[rsp+58]
       mov       edx,r13d
       imul      edx,r8d
       movzx     edx,dl
       mov       r13d,[rsp+54]
       imul      r13d,r8d
       movzx     r13d,r13b
       mov       [rsp+108],r13d
       mov       r13d,[rsp+50]
       imul      r8d,r13d
       movzx     r8d,r8b
       mov       [rsp+104],r8d
       mov       r8d,[rsp+108]
       mov       [rsp+100],r8d
       mov       r8d,[rsp+114]
       add       eax,r8d
       movzx     eax,al
       mov       r8d,[rsp+110]
       add       edx,r8d
       movzx     edx,dl
       mov       r8d,[rsp+10C]
       mov       r13d,[rsp+100]
       add       r8d,r13d
       movzx     r8d,r8b
       mov       [rsp+0FC],r8d
       mov       r13d,[rsp+118]
       mov       r8d,[rsp+104]
       add       r8d,r13d
       movzx     r8d,r8b
       mov       [rsp+0F8],r8d
       mov       [rsp+0F4],eax
       mov       [rsp+0F0],edx
       mov       r13d,[rsp+0FC]
       mov       [rsp+0EC],r13d
       mov       r8d,[rsp+4C]
       mov       r13d,[rsp+9C]
       mov       edx,r8d
       imul      edx,r13d
       movzx     edx,dl
       mov       eax,[rsp+48]
       imul      eax,r13d
       movzx     eax,al
       mov       r8d,r10d
       imul      r8d,r13d
       movzx     r8d,r8b
       imul      r13d,r12d
       movzx     r13d,r13b
       mov       [rsp+0E8],r13d
       mov       r13d,[rsp+0F4]
       add       edx,r13d
       movzx     r13d,dl
       mov       edx,[rsp+0F0]
       add       edx,eax
       movzx     eax,dl
       mov       edx,[rsp+0EC]
       add       edx,r8d
       movzx     r8d,dl
       mov       [rsp+0E4],r8d
       mov       edx,[rsp+0F8]
       mov       r8d,[rsp+0E8]
       add       edx,r8d
       movzx     r8d,dl
       mov       [rsp+0E0],r8d
       mov       [rsp+0DC],r13d
       mov       [rsp+0D8],eax
       mov       r8d,[rsp+0E4]
       mov       [rsp+0D4],r8d
       mov       r13d,[rsp+68]
       mov       eax,[rsp+98]
       mov       r8d,r13d
       imul      r8d,eax
       movzx     r8d,r8b
       mov       edx,r15d
       imul      edx,eax
       movzx     edx,dl
       mov       r13d,r14d
       imul      r13d,eax
       movzx     r13d,r13b
       imul      eax,ebp
       movzx     eax,al
       mov       [rsp+0D0],eax
       mov       [rsp+0CC],r8d
       mov       [rsp+0C8],edx
       mov       [rsp+0C4],r13d
       mov       eax,[rsp+94]
       mov       r13d,ecx
       imul      r13d,eax
       movzx     r13d,r13b
       mov       edx,ebx
       imul      edx,eax
       movzx     edx,dl
       mov       r8d,esi
       imul      r8d,eax
       movzx     r8d,r8b
       imul      eax,r11d
       movzx     eax,al
       mov       [rsp+0C0],eax
       mov       eax,[rsp+0CC]
       add       eax,r13d
       movzx     r13d,al
       mov       eax,[rsp+0C8]
       add       edx,eax
       movzx     eax,dl
       mov       [rsp+0BC],eax
       mov       ecx,[rsp+0C4]
       mov       edx,r8d
       call      qword ptr [7FFDDA85EE08]; Silk.NET.Maths.Scalar.Add[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       mov       [rsp+0B8],eax
       mov       ecx,[rsp+0D0]
       mov       edx,[rsp+0C0]
       call      qword ptr [7FFDDA85EE08]; Silk.NET.Maths.Scalar.Add[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       mov       [rsp+0A8],eax
       mov       [rsp+0B4],r13d
       mov       eax,[rsp+0BC]
       mov       [rsp+0B0],eax
       mov       r8d,[rsp+0B8]
       mov       [rsp+0AC],r8d
       mov       r10d,[rsp+58]
       mov       edx,r10d
       shl       edx,8
       mov       r9d,[rsp+5C]
       or        edx,r9d
       mov       r11d,[rsp+54]
       mov       r13d,r11d
       shl       r13d,10
       or        r13d,edx
       mov       edx,[rsp+50]
       mov       eax,edx
       shl       eax,18
       mov       ecx,r13d
       or        ecx,eax
       mov       edx,[rsp+90]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+1D0],eax
       mov       r13d,[rsp+0B0]
       shl       r13d,8
       mov       ecx,[rsp+0B4]
       or        ecx,r13d
       mov       r13d,[rsp+0AC]
       shl       r13d,10
       or        ecx,r13d
       mov       r13d,[rsp+0A8]
       shl       r13d,18
       or        ecx,r13d
       mov       edx,[rsp+1D0]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+1C8],eax
       mov       r13d,[rsp+48]
       mov       ecx,r13d
       shl       ecx,8
       mov       eax,[rsp+4C]
       or        ecx,eax
       mov       r8d,[rsp+44]
       mov       edx,r8d
       shl       edx,10
       or        ecx,edx
       mov       edx,r12d
       shl       edx,18
       or        ecx,edx
       mov       edx,[rsp+8C]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+1C0],eax
       mov       ecx,[rsp+1C8]
       mov       edx,[rsp+1C0]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+1B8],eax
       mov       ecx,r15d
       shl       ecx,8
       mov       eax,[rsp+68]
       or        ecx,eax
       mov       edx,r14d
       shl       edx,10
       or        ecx,edx
       mov       edx,ebp
       shl       edx,18
       or        ecx,edx
       mov       edx,[rsp+88]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+1B0],eax
       mov       ecx,ebx
       shl       ecx,8
       mov       eax,[rsp+64]
       or        ecx,eax
       mov       edx,esi
       shl       edx,10
       or        ecx,edx
       mov       r8d,[rsp+60]
       mov       edx,r8d
       shl       edx,18
       or        ecx,edx
       mov       edx,[rsp+84]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+1A8],eax
       mov       ecx,[rsp+1B0]
       mov       edx,[rsp+1A8]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+1A0],eax
       mov       ecx,[rsp+58]
       mov       edx,ecx
       shl       edx,8
       mov       eax,[rsp+5C]
       or        edx,eax
       mov       r8d,[rsp+54]
       mov       r10d,r8d
       shl       r10d,10
       or        r10d,edx
       mov       r9d,[rsp+50]
       mov       edx,r9d
       shl       edx,18
       mov       ecx,r10d
       or        ecx,edx
       mov       edx,[rsp+80]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+198],eax
       mov       ecx,[rsp+1A0]
       mov       edx,[rsp+198]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+190],eax
       mov       ecx,r13d
       shl       ecx,8
       mov       eax,[rsp+4C]
       or        ecx,eax
       mov       r8d,[rsp+44]
       mov       edx,r8d
       shl       edx,10
       or        ecx,edx
       mov       edx,r12d
       shl       edx,18
       or        ecx,edx
       mov       edx,[rsp+7C]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+188],eax
       mov       ecx,[rsp+190]
       mov       edx,[rsp+188]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+180],eax
       shl       r15d,8
       mov       ecx,[rsp+68]
       or        ecx,r15d
       shl       r14d,10
       or        ecx,r14d
       shl       ebp,18
       or        ecx,ebp
       mov       edx,[rsp+78]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+178],eax
       mov       ecx,[rsp+64]
       mov       edx,[rsp+74]
       call      qword ptr [7FFDDA85ECD0]; Silk.NET.Maths.Scalar.Multiply[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       mov       ebp,eax
       mov       ecx,ebx
       mov       edx,[rsp+74]
       call      qword ptr [7FFDDA85ECD0]; Silk.NET.Maths.Scalar.Multiply[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       mov       ebx,eax
       mov       ecx,esi
       mov       edx,[rsp+74]
       call      qword ptr [7FFDDA85ECD0]; Silk.NET.Maths.Scalar.Multiply[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       mov       esi,eax
       xor       ecx,ecx
       mov       [rsp+0A0],ecx
       mov       ecx,[rsp+60]
       mov       edx,[rsp+74]
       call      qword ptr [7FFDDA85ECD0]; Silk.NET.Maths.Scalar.Multiply[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       mov       [rsp+20],eax
       lea       rcx,[rsp+0A0]
       mov       edx,ebp
       mov       r8d,ebx
       mov       r9d,esi
       call      qword ptr [7FFDDA85F108]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]]..ctor(Byte, Byte, Byte, Byte)
       mov       ecx,[rsp+178]
       mov       edx,[rsp+0A0]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+170],eax
       mov       ecx,[rsp+58]
       shl       ecx,8
       mov       ebx,[rsp+5C]
       or        ecx,ebx
       mov       ebx,[rsp+54]
       shl       ebx,10
       or        ecx,ebx
       mov       ebx,[rsp+50]
       shl       ebx,18
       or        ecx,ebx
       mov       edx,[rsp+70]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+168],eax
       mov       ecx,[rsp+170]
       mov       edx,[rsp+168]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+160],eax
       shl       r13d,8
       mov       ebx,[rsp+4C]
       or        ebx,r13d
       mov       esi,[rsp+44]
       shl       esi,10
       mov       ecx,ebx
       or        ecx,esi
       shl       r12d,18
       or        ecx,r12d
       mov       edx,[rsp+6C]
       call      qword ptr [7FFDDA85F0F0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       mov       [rsp+158],eax
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+148],xmm0
       mov       ecx,[rsp+160]
       mov       edx,[rsp+158]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rsp+20],eax
       mov       ebx,[rsp+0D8]
       shl       ebx,8
       mov       r13d,[rsp+0DC]
       or        ebx,r13d
       mov       esi,[rsp+0D4]
       shl       esi,10
       mov       edx,ebx
       or        edx,esi
       mov       ebx,[rsp+0E0]
       shl       ebx,18
       or        edx,ebx
       lea       rcx,[rsp+148]
       mov       r8d,[rsp+1B8]
       mov       r9d,[rsp+180]
       call      qword ptr [7FFDDA85EC58]; Silk.NET.Maths.Matrix4X4`1[[System.Byte, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       rax,rdi
       shl       rax,4
       vmovups   xmm0,[rsp+148]
       mov       rsi,[rsp+30]
       vmovups   [rsi+rax+10],xmm0
       inc       edi
       cmp       edi,1869F
       mov       rbx,[rsp+38]
       jl        near ptr M00_L00
       add       rsp,1D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 2276

; Silk.NET.Maths.Scalar.Add[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       add       ecx,edx
       movzx     eax,cl
       ret
; Total bytes of code 6

; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Byte>, Byte)
       movzx     eax,cl
       mov       r8,rcx
       shr       r8,8
       movzx     r8d,r8b
       mov       r10,rcx
       shr       r10,10
       movzx     r10d,r10b
       shr       rcx,18
       movzx     ecx,cl
       movzx     edx,dl
       imul      eax,edx
       movzx     eax,al
       imul      r8d,edx
       movzx     r8d,r8b
       imul      r10d,edx
       movzx     r10d,r10b
       imul      ecx,edx
       movzx     ecx,cl
       shl       r8d,8
       or        eax,r8d
       shl       r10d,10
       or        eax,r10d
       shl       ecx,18
       or        eax,ecx
       ret
; Total bytes of code 83

; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       push      rbx
       movzx     eax,cl
       mov       r8,rcx
       shr       r8,8
       movzx     r8d,r8b
       mov       r10,rcx
       shr       r10,10
       movzx     r10d,r10b
       shr       rcx,18
       movzx     ecx,cl
       movzx     r9d,dl
       mov       r11,rdx
       shr       r11,8
       movzx     r11d,r11b
       mov       rbx,rdx
       shr       rbx,10
       movzx     ebx,bl
       shr       rdx,18
       movzx     edx,dl
       add       eax,r9d
       movzx     eax,al
       add       r8d,r11d
       movzx     r8d,r8b
       add       r10d,ebx
       movzx     r10d,r10b
       add       ecx,edx
       movzx     ecx,cl
       shl       r8d,8
       or        eax,r8d
       shl       r10d,10
       or        eax,r10d
       shl       ecx,18
       or        eax,ecx
       pop       rbx
       ret
; Total bytes of code 111

; Silk.NET.Maths.Scalar.Multiply[[System.Byte, System.Private.CoreLib]](Byte, Byte)
       imul      ecx,edx
       movzx     eax,cl
       ret
; Total bytes of code 7

; Silk.NET.Maths.Vector4D`1[[System.Byte, System.Private.CoreLib]]..ctor(Byte, Byte, Byte, Byte)
       movzx     eax,dl
       movzx     edx,r8b
       movzx     r8d,r9b
       movzx     r10d,byte ptr [rsp+28]
       mov       [rcx],al
       mov       [rcx+1],dl
       mov       [rcx+2],r8b
       mov       [rcx+3],r10b
       ret
; Total bytes of code 31

; Silk.NET.Maths.Matrix4X4`1[[System.Byte, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>, Silk.NET.Maths.Vector4D`1<Byte>)
       mov       [rcx],edx
       mov       [rcx+4],r8d
       mov       [rcx+8],r9d
       mov       eax,[rsp+28]
       mov       [rcx+0C],eax
       ret
; Total bytes of code 18
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Byte, System.Private.CoreLib]].Transpose()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rax,276FE000BE0
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,276FE000BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       movzx     r9d,byte ptr [r10]
       movzx     r11d,byte ptr [r10+1]
       movzx     ebx,byte ptr [r10+2]
       movzx     esi,byte ptr [r10+3]
       mov       [rsp+24],esi
       movzx     edi,byte ptr [r10+4]
       movzx     ebp,byte ptr [r10+5]
       movzx     r14d,byte ptr [r10+6]
       movzx     r15d,byte ptr [r10+7]
       mov       [rsp+20],r15d
       movzx     r13d,byte ptr [r10+8]
       movzx     r12d,byte ptr [r10+9]
       movzx     eax,byte ptr [r10+0A]
       movzx     ecx,byte ptr [r10+0B]
       mov       [rsp+1C],ecx
       movzx     ecx,byte ptr [r10+0C]
       movzx     r15d,byte ptr [r10+0D]
       movzx     esi,byte ptr [r10+0E]
       movzx     r10d,byte ptr [r10+0F]
       mov       [rsp+18],r10d
       mov       r10,rdx
       add       r10,[rsp+8]
       mov       [r10],r9b
       mov       [r10+1],dil
       mov       [r10+2],r13b
       mov       [r10+3],cl
       mov       [r10+4],r11b
       mov       [r10+5],bpl
       mov       [r10+6],r12b
       mov       [r10+7],r15b
       mov       [r10+8],bl
       mov       [r10+9],r14b
       mov       [r10+0A],al
       mov       [r10+0B],sil
       mov       esi,[rsp+24]
       mov       [r10+0C],sil
       mov       r15d,[rsp+20]
       mov       [r10+0D],r15b
       mov       ecx,[rsp+1C]
       mov       [r10+0E],cl
       mov       eax,[rsp+18]
       mov       [r10+0F],al
       add       rdx,10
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
; Total bytes of code 287
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Byte, System.Private.CoreLib]].Determinant()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rcx,210D9C00BE0
       mov       rbx,[rcx]
       mov       rcx,210D9C00C00
       mov       rsi,[rcx]
       xor       edi,edi
M00_L00:
       mov       rcx,rdi
       shl       rcx,4
       lea       rcx,[rbx+rcx+10]
       call      qword ptr [7FFDDA85EA00]; Silk.NET.Maths.Matrix4X4`1[[System.Byte, System.Private.CoreLib]].GetDeterminant()
       mov       [rsi+rdi+10],al
       inc       edi
       cmp       edi,186A0
       jl        short M00_L00
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 75

; Silk.NET.Maths.Matrix4X4`1[[System.Byte, System.Private.CoreLib]].GetDeterminant()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,18
       movzx     eax,byte ptr [rcx]
       movzx     edx,byte ptr [rcx+1]
       mov       [rsp+14],edx
       movzx     r8d,byte ptr [rcx+2]
       mov       [rsp+10],r8d
       movzx     r10d,byte ptr [rcx+3]
       mov       [rsp+0C],r10d
       movzx     r9d,byte ptr [rcx+4]
       movzx     r11d,byte ptr [rcx+5]
       movzx     ebx,byte ptr [rcx+6]
       movzx     esi,byte ptr [rcx+7]
       movzx     edi,byte ptr [rcx+8]
       movzx     ebp,byte ptr [rcx+9]
       movzx     r14d,byte ptr [rcx+0A]
       movzx     r15d,byte ptr [rcx+0B]
       movzx     r13d,byte ptr [rcx+0C]
       movzx     r12d,byte ptr [rcx+0D]
       movzx     r10d,byte ptr [rcx+0E]
       movzx     ecx,byte ptr [rcx+0F]
       mov       r8d,r14d
       imul      r8d,ecx
       movzx     r8d,r8b
       mov       edx,r15d
       imul      edx,r10d
       sub       r8d,edx
       movzx     edx,r8b
       mov       [rsp+8],edx
       mov       r8d,ebp
       imul      r8d,ecx
       movzx     r8d,r8b
       mov       edx,r15d
       imul      edx,r12d
       sub       r8d,edx
       movzx     edx,r8b
       mov       [rsp+4],edx
       mov       r8d,ebp
       imul      r8d,r10d
       movzx     r8d,r8b
       mov       edx,r14d
       imul      edx,r12d
       sub       r8d,edx
       movzx     edx,r8b
       imul      ecx,edi
       movzx     ecx,cl
       imul      r15d,r13d
       sub       ecx,r15d
       movzx     ecx,cl
       imul      r10d,edi
       movzx     r8d,r10b
       imul      r14d,r13d
       sub       r8d,r14d
       movzx     r8d,r8b
       imul      edi,r12d
       movzx     r10d,dil
       imul      ebp,r13d
       sub       r10d,ebp
       movzx     r10d,r10b
       mov       edi,[rsp+8]
       mov       ebp,r11d
       imul      ebp,edi
       movzx     ebp,bpl
       mov       r14d,[rsp+4]
       mov       r15d,ebx
       imul      r15d,r14d
       sub       ebp,r15d
       movzx     ebp,bpl
       mov       r15d,esi
       imul      r15d,edx
       add       ebp,r15d
       imul      eax,ebp
       movzx     eax,al
       imul      edi,r9d
       movzx     edi,dil
       mov       ebp,ebx
       imul      ebp,ecx
       sub       edi,ebp
       movzx     edi,dil
       mov       ebp,esi
       imul      ebp,r8d
       add       edi,ebp
       imul      edi,[rsp+14]
       sub       eax,edi
       movzx     eax,al
       imul      r14d,r9d
       movzx     edi,r14b
       imul      ecx,r11d
       sub       edi,ecx
       movzx     ecx,dil
       imul      esi,r10d
       add       ecx,esi
       imul      ecx,[rsp+10]
       movzx     ecx,cl
       imul      edx,r9d
       movzx     edx,dl
       imul      r8d,r11d
       sub       edx,r8d
       movzx     edx,dl
       imul      r10d,ebx
       add       edx,r10d
       imul      edx,[rsp+0C]
       sub       ecx,edx
       movzx     ecx,cl
       add       eax,ecx
       movzx     eax,al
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
; Total bytes of code 416
```
