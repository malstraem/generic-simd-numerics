## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean        | Error     | StdDev    | Code Size |
|------------ |------------:|----------:|----------:|----------:|
| Add         |    29.34 μs |  0.343 μs |  0.304 μs |      78 B |
| Subtract    |    29.53 μs |  0.430 μs |  0.382 μs |      78 B |
| Multiply    | 3,233.75 μs | 19.577 μs | 16.348 μs |   2,461 B |
| Transpose   |    26.11 μs |  0.522 μs |  0.559 μs |      73 B |
| Determinant |   719.02 μs |  1.309 μs |  1.093 μs |     459 B |

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Byte, System.Private.CoreLib]].Add()
       mov       rax,236C8C00BE0
       mov       rax,[rax]
       mov       rcx,236C8C00BE8
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vpaddb    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Byte, System.Private.CoreLib]].Subtract()
       mov       rax,132B3800BF0
       mov       rax,[rax]
       mov       rcx,132B3800BF8
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vpsubb    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Byte, System.Private.CoreLib]].Multiply()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,188
       mov       rax,2C748C00BE0
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,2C748C00BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
M00_L00:
       mov       [rsp+18],rdx
       mov       r8,rdx
       shl       r8,4
       mov       [rsp+28],r8
       lea       r10,[rax+r8+10]
       movzx     r9d,byte ptr [r10]
       movzx     r11d,byte ptr [r10+1]
       movzx     ebx,byte ptr [r10+2]
       movzx     esi,byte ptr [r10+3]
       mov       [rsp+0A0],esi
       movzx     edi,byte ptr [r10+4]
       mov       [rsp+9C],edi
       movzx     ebp,byte ptr [r10+5]
       mov       [rsp+98],ebp
       movzx     r14d,byte ptr [r10+6]
       mov       [rsp+94],r14d
       movzx     r15d,byte ptr [r10+7]
       mov       [rsp+90],r15d
       movzx     r13d,byte ptr [r10+8]
       mov       [rsp+8C],r13d
       movzx     r12d,byte ptr [r10+9]
       mov       [rsp+88],r12d
       movzx     ecx,byte ptr [r10+0A]
       mov       [rsp+84],ecx
       movzx     eax,byte ptr [r10+0B]
       mov       [rsp+80],eax
       movzx     r8d,byte ptr [r10+0C]
       mov       [rsp+7C],r8d
       movzx     edx,byte ptr [r10+0D]
       mov       [rsp+78],edx
       movzx     edx,byte ptr [r10+0E]
       mov       [rsp+74],edx
       movzx     r10d,byte ptr [r10+0F]
       mov       [rsp+70],r10d
       mov       r10,[rsp+18]
       inc       r10d
       mov       [rsp+24],r10d
       shl       r10,4
       mov       rdx,[rsp+10]
       lea       r10,[rdx+r10+10]
       movzx     edx,byte ptr [r10]
       mov       [rsp+44],edx
       movzx     r8d,byte ptr [r10+1]
       movzx     eax,byte ptr [r10+2]
       movzx     ecx,byte ptr [r10+3]
       movzx     r12d,byte ptr [r10+4]
       movzx     r13d,byte ptr [r10+5]
       movzx     r15d,byte ptr [r10+6]
       movzx     r14d,byte ptr [r10+7]
       movzx     ebp,byte ptr [r10+8]
       movzx     edi,byte ptr [r10+9]
       movzx     esi,byte ptr [r10+0A]
       mov       [rsp+40],esi
       movzx     esi,byte ptr [r10+0B]
       mov       [rsp+3C],esi
       movzx     esi,byte ptr [r10+0C]
       mov       [rsp+38],esi
       movzx     esi,byte ptr [r10+0D]
       mov       [rsp+34],esi
       movzx     esi,byte ptr [r10+0E]
       movzx     r10d,byte ptr [r10+0F]
       imul      edx,r9d
       movzx     edx,dl
       mov       [rsp+184],edx
       mov       edx,r8d
       imul      edx,r9d
       movzx     edx,dl
       mov       [rsp+180],edx
       mov       edx,eax
       imul      edx,r9d
       movzx     edx,dl
       mov       [rsp+17C],edx
       mov       edx,[rsp+184]
       mov       [rsp+174],dl
       mov       edx,[rsp+180]
       mov       [rsp+170],dl
       mov       edx,[rsp+17C]
       mov       [rsp+16C],dl
       imul      r9d,ecx
       movzx     r9d,r9b
       mov       [rsp+168],r9b
       mov       r9d,r12d
       imul      r9d,r11d
       movzx     r9d,r9b
       mov       edx,r13d
       imul      edx,r11d
       movzx     edx,dl
       mov       [rsp+178],edx
       mov       edx,r15d
       imul      edx,r11d
       movzx     edx,dl
       mov       [rsp+164],r9b
       mov       r9d,[rsp+178]
       mov       [rsp+160],dl
       imul      r11d,r14d
       movzx     r11d,r11b
       mov       [rsp+15C],r11b
       movzx     r11d,byte ptr [rsp+174]
       add       r11d,[rsp+164]
       movzx     r11d,r11b
       movzx     edx,byte ptr [rsp+170]
       add       edx,r9d
       movzx     edx,dl
       movzx     r9d,byte ptr [rsp+16C]
       add       r9d,[rsp+160]
       movzx     r9d,r9b
       mov       [rsp+158],r11b
       mov       [rsp+154],dl
       mov       [rsp+150],r9b
       movzx     r9d,byte ptr [rsp+168]
       movzx     edx,byte ptr [rsp+15C]
       add       edx,r9d
       movzx     edx,dl
       mov       [rsp+14C],dl
       mov       r9d,ebp
       imul      r9d,ebx
       movzx     r9d,r9b
       mov       edx,edi
       imul      edx,ebx
       movzx     edx,dl
       mov       r11d,[rsp+40]
       imul      r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+148],r11b
       mov       r11d,[rsp+3C]
       imul      ebx,r11d
       movzx     ebx,bl
       mov       [rsp+144],bl
       movzx     ebx,byte ptr [rsp+158]
       add       r9d,ebx
       movzx     r9d,r9b
       movzx     ebx,byte ptr [rsp+154]
       add       edx,ebx
       movzx     edx,dl
       movzx     ebx,byte ptr [rsp+150]
       add       ebx,[rsp+148]
       movzx     ebx,bl
       mov       [rsp+140],r9b
       mov       [rsp+13C],dl
       mov       [rsp+138],bl
       movzx     ebx,byte ptr [rsp+14C]
       movzx     edx,byte ptr [rsp+144]
       add       edx,ebx
       movzx     edx,dl
       mov       [rsp+134],dl
       mov       ebx,[rsp+38]
       mov       edx,[rsp+0A0]
       mov       r9d,ebx
       imul      r9d,edx
       movzx     r9d,r9b
       mov       ebx,[rsp+34]
       imul      ebx,edx
       movzx     ebx,bl
       mov       r11d,esi
       imul      r11d,edx
       movzx     r11d,r11b
       imul      edx,r10d
       movzx     edx,dl
       mov       [rsp+130],dl
       movzx     edx,byte ptr [rsp+140]
       add       edx,r9d
       movzx     edx,dl
       movzx     r9d,byte ptr [rsp+13C]
       add       r9d,ebx
       movzx     r9d,r9b
       movzx     ebx,byte ptr [rsp+138]
       add       r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+12C],r11b
       movzx     ebx,byte ptr [rsp+134]
       movzx     r11d,byte ptr [rsp+130]
       add       r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+6C],edx
       mov       [rsp+68],r9d
       movzx     ebx,byte ptr [rsp+12C]
       mov       [rsp+64],ebx
       mov       [rsp+60],r11d
       mov       r11d,[rsp+44]
       mov       ebx,[rsp+9C]
       mov       r9d,r11d
       imul      r9d,ebx
       movzx     r9d,r9b
       mov       edx,r8d
       imul      edx,ebx
       movzx     edx,dl
       mov       r11d,eax
       imul      r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+128],r9b
       mov       [rsp+124],dl
       mov       [rsp+120],r11b
       imul      ebx,ecx
       movzx     ebx,bl
       mov       [rsp+11C],bl
       mov       ebx,[rsp+98]
       mov       r11d,r12d
       imul      r11d,ebx
       movzx     r11d,r11b
       mov       edx,r13d
       imul      edx,ebx
       movzx     edx,dl
       mov       r9d,r15d
       imul      r9d,ebx
       movzx     r9d,r9b
       imul      ebx,r14d
       movzx     ebx,bl
       mov       [rsp+118],bl
       movzx     ebx,byte ptr [rsp+128]
       add       r11d,ebx
       movzx     r11d,r11b
       movzx     ebx,byte ptr [rsp+124]
       add       edx,ebx
       movzx     edx,dl
       movzx     ebx,byte ptr [rsp+120]
       add       r9d,ebx
       movzx     r9d,r9b
       mov       [rsp+114],r11b
       mov       [rsp+110],dl
       mov       [rsp+10C],r9b
       movzx     ebx,byte ptr [rsp+11C]
       movzx     r9d,byte ptr [rsp+118]
       add       r9d,ebx
       movzx     r9d,r9b
       mov       [rsp+108],r9b
       mov       ebx,[rsp+94]
       mov       r9d,ebp
       imul      r9d,ebx
       movzx     r9d,r9b
       mov       edx,edi
       imul      edx,ebx
       movzx     edx,dl
       mov       r11d,[rsp+40]
       imul      r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+104],r11b
       mov       r11d,[rsp+3C]
       imul      ebx,r11d
       movzx     ebx,bl
       mov       [rsp+100],bl
       movzx     ebx,byte ptr [rsp+114]
       add       r9d,ebx
       movzx     r9d,r9b
       movzx     ebx,byte ptr [rsp+110]
       add       edx,ebx
       movzx     edx,dl
       movzx     ebx,byte ptr [rsp+10C]
       add       ebx,[rsp+104]
       movzx     ebx,bl
       mov       [rsp+0FC],r9b
       mov       [rsp+0F8],dl
       mov       [rsp+0F4],bl
       movzx     ebx,byte ptr [rsp+108]
       movzx     edx,byte ptr [rsp+100]
       add       edx,ebx
       movzx     edx,dl
       mov       [rsp+0F0],dl
       mov       ebx,[rsp+38]
       mov       edx,[rsp+90]
       mov       r9d,ebx
       imul      r9d,edx
       movzx     r9d,r9b
       mov       ebx,[rsp+34]
       imul      ebx,edx
       movzx     ebx,bl
       mov       r11d,esi
       imul      r11d,edx
       movzx     r11d,r11b
       imul      edx,r10d
       movzx     edx,dl
       mov       [rsp+0EC],dl
       movzx     edx,byte ptr [rsp+0FC]
       add       edx,r9d
       movzx     edx,dl
       movzx     r9d,byte ptr [rsp+0F8]
       add       r9d,ebx
       movzx     r9d,r9b
       movzx     ebx,byte ptr [rsp+0F4]
       add       r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+0E8],r11b
       movzx     ebx,byte ptr [rsp+0F0]
       movzx     r11d,byte ptr [rsp+0EC]
       add       r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+5C],edx
       mov       [rsp+58],r9d
       movzx     ebx,byte ptr [rsp+0E8]
       mov       [rsp+54],ebx
       mov       [rsp+50],r11d
       mov       r11d,[rsp+44]
       mov       ebx,[rsp+8C]
       mov       r9d,r11d
       imul      r9d,ebx
       movzx     r9d,r9b
       mov       edx,r8d
       imul      edx,ebx
       movzx     edx,dl
       mov       r11d,eax
       imul      r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+0E4],r9b
       mov       [rsp+0E0],dl
       mov       [rsp+0DC],r11b
       imul      ebx,ecx
       movzx     ebx,bl
       mov       [rsp+0D8],bl
       mov       ebx,[rsp+88]
       mov       r11d,r12d
       imul      r11d,ebx
       movzx     r11d,r11b
       mov       edx,r13d
       imul      edx,ebx
       movzx     edx,dl
       mov       r9d,r15d
       imul      r9d,ebx
       movzx     r9d,r9b
       imul      ebx,r14d
       movzx     ebx,bl
       mov       [rsp+0D4],bl
       movzx     ebx,byte ptr [rsp+0E4]
       add       r11d,ebx
       movzx     r11d,r11b
       movzx     ebx,byte ptr [rsp+0E0]
       add       edx,ebx
       movzx     edx,dl
       movzx     ebx,byte ptr [rsp+0DC]
       add       r9d,ebx
       movzx     r9d,r9b
       mov       [rsp+0D0],r11b
       mov       [rsp+0CC],dl
       mov       [rsp+0C8],r9b
       movzx     ebx,byte ptr [rsp+0D8]
       movzx     r9d,byte ptr [rsp+0D4]
       add       r9d,ebx
       movzx     r9d,r9b
       mov       [rsp+0C4],r9b
       mov       ebx,[rsp+84]
       mov       r9d,ebp
       imul      r9d,ebx
       movzx     r9d,r9b
       mov       edx,edi
       imul      edx,ebx
       movzx     edx,dl
       mov       r11d,[rsp+40]
       imul      r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+0C0],r11b
       mov       r11d,[rsp+3C]
       imul      ebx,r11d
       movzx     ebx,bl
       mov       [rsp+0BC],bl
       movzx     ebx,byte ptr [rsp+0D0]
       add       r9d,ebx
       movzx     r9d,r9b
       movzx     ebx,byte ptr [rsp+0CC]
       add       edx,ebx
       movzx     edx,dl
       movzx     ebx,byte ptr [rsp+0C8]
       add       ebx,[rsp+0C0]
       movzx     ebx,bl
       mov       [rsp+0B8],r9b
       mov       [rsp+0B4],dl
       mov       [rsp+0B0],bl
       movzx     ebx,byte ptr [rsp+0C4]
       movzx     edx,byte ptr [rsp+0BC]
       add       edx,ebx
       movzx     edx,dl
       mov       [rsp+0AC],dl
       mov       ebx,[rsp+38]
       mov       edx,[rsp+80]
       mov       r9d,ebx
       imul      r9d,edx
       movzx     r9d,r9b
       mov       ebx,[rsp+34]
       imul      ebx,edx
       movzx     ebx,bl
       mov       r11d,esi
       imul      r11d,edx
       movzx     r11d,r11b
       imul      edx,r10d
       movzx     edx,dl
       mov       [rsp+0A8],dl
       movzx     edx,byte ptr [rsp+0B8]
       add       edx,r9d
       movzx     edx,dl
       movzx     r9d,byte ptr [rsp+0B4]
       add       r9d,ebx
       movzx     r9d,r9b
       movzx     ebx,byte ptr [rsp+0B0]
       add       r11d,ebx
       movzx     r11d,r11b
       mov       [rsp+0A4],r11b
       movzx     ebx,byte ptr [rsp+0AC]
       movzx     r11d,byte ptr [rsp+0A8]
       add       r11d,ebx
       movzx     r11d,r11b
       movzx     ebx,byte ptr [rsp+0A4]
       mov       [rsp+4C],ebx
       mov       [rsp+48],r11d
       mov       r11d,[rsp+44]
       mov       ebx,[rsp+7C]
       imul      r11d,ebx
       movzx     r11d,r11b
       imul      r8d,ebx
       movzx     r8d,r8b
       imul      eax,ebx
       movzx     eax,al
       imul      ecx,ebx
       movzx     ecx,cl
       mov       ebx,[rsp+78]
       imul      r12d,ebx
       movzx     r12d,r12b
       imul      r13d,ebx
       movzx     r13d,r13b
       imul      r15d,ebx
       movzx     r15d,r15b
       imul      ebx,r14d
       movzx     ebx,bl
       add       r11d,r12d
       movzx     r11d,r11b
       add       r8d,r13d
       movzx     r8d,r8b
       add       eax,r15d
       movzx     eax,al
       add       ecx,ebx
       movzx     ecx,cl
       mov       ebx,[rsp+74]
       imul      ebp,ebx
       movzx     ebp,bpl
       imul      edi,ebx
       movzx     edi,dil
       mov       r14d,[rsp+40]
       imul      r14d,ebx
       movzx     r14d,r14b
       mov       r15d,[rsp+3C]
       imul      ebx,r15d
       movzx     ebx,bl
       add       r11d,ebp
       movzx     r11d,r11b
       add       r8d,edi
       movzx     r8d,r8b
       add       eax,r14d
       movzx     eax,al
       add       ecx,ebx
       movzx     ecx,cl
       mov       ebx,[rsp+38]
       mov       edi,[rsp+70]
       imul      ebx,edi
       movzx     ebx,bl
       mov       ebp,[rsp+34]
       imul      ebp,edi
       movzx     ebp,bpl
       imul      esi,edi
       movzx     esi,sil
       imul      r10d,edi
       movzx     r10d,r10b
       add       r11d,ebx
       movzx     r11d,r11b
       add       r8d,ebp
       movzx     r8d,r8b
       add       eax,esi
       movzx     eax,al
       add       ecx,r10d
       movzx     ecx,cl
       movzx     r10d,r11b
       mov       r11,[rsp+8]
       mov       rbx,[rsp+28]
       lea       rbx,[r11+rbx+10]
       mov       esi,[rsp+6C]
       mov       [rbx],sil
       mov       esi,[rsp+68]
       mov       [rbx+1],sil
       mov       esi,[rsp+64]
       mov       [rbx+2],sil
       mov       esi,[rsp+60]
       mov       [rbx+3],sil
       mov       esi,[rsp+5C]
       mov       [rbx+4],sil
       mov       esi,[rsp+58]
       mov       [rbx+5],sil
       mov       esi,[rsp+54]
       mov       [rbx+6],sil
       mov       esi,[rsp+50]
       mov       [rbx+7],sil
       mov       [rbx+8],dl
       mov       [rbx+9],r9b
       mov       edx,[rsp+4C]
       mov       [rbx+0A],dl
       mov       edx,[rsp+48]
       mov       [rbx+0B],dl
       mov       [rbx+0C],r10b
       mov       [rbx+0D],r8b
       mov       [rbx+0E],al
       mov       [rbx+0F],cl
       mov       r10d,[rsp+24]
       cmp       r10d,1869F
       mov       rdx,r10
       mov       rax,[rsp+10]
       jl        near ptr M00_L00
       add       rsp,188
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 2461
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Byte, System.Private.CoreLib]].Transpose()
       mov       rax,1DF2FC00BE0
       mov       rax,[rax]
       vmovups   xmm0,[7FFDDA8FD290]
       mov       rcx,1DF2FC00BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       nop       dword ptr [rax]
M00_L00:
       vmovups   xmm1,[rax+rdx]
       vpshufb   xmm1,xmm1,xmm0
       vmovups   [rcx+rdx],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Byte, System.Private.CoreLib]].Determinant()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rax,21543400BE0
       mov       rax,[rax]
       mov       [rsp+8],rax
       mov       rcx,21543400C00
       mov       rcx,[rcx]
       mov       [rsp],rcx
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r8,[rax+r8+10]
       movzx     r10d,byte ptr [r8]
       movzx     r9d,byte ptr [r8+1]
       mov       [rsp+24],r9d
       movzx     r11d,byte ptr [r8+2]
       movzx     ebx,byte ptr [r8+3]
       movzx     esi,byte ptr [r8+4]
       movzx     edi,byte ptr [r8+5]
       mov       [rsp+20],edi
       movzx     ebp,byte ptr [r8+6]
       movzx     r14d,byte ptr [r8+7]
       movzx     r15d,byte ptr [r8+8]
       mov       [rsp+1C],r15d
       movzx     r13d,byte ptr [r8+9]
       movzx     r12d,byte ptr [r8+0A]
       mov       [rsp+18],r12d
       movzx     eax,byte ptr [r8+0B]
       mov       [rsp+14],eax
       movzx     ecx,byte ptr [r8+0C]
       mov       [rsp+10],ecx
       movzx     ecx,byte ptr [r8+0D]
       movzx     r15d,byte ptr [r8+0E]
       movzx     r8d,byte ptr [r8+0F]
       imul      edi,r10d
       imul      r9d,esi
       sub       edi,r9d
       mov       r9d,r12d
       imul      r9d,r8d
       mov       r12d,eax
       imul      r12d,r15d
       sub       r9d,r12d
       imul      r9d,edi
       movzx     r9d,r9b
       mov       edi,r10d
       imul      edi,ebp
       mov       r12d,r11d
       imul      r12d,esi
       sub       edi,r12d
       mov       r12d,r13d
       imul      r12d,r8d
       imul      eax,ecx
       sub       r12d,eax
       imul      edi,r12d
       sub       r9d,edi
       movzx     eax,r9b
       imul      r10d,r14d
       imul      esi,ebx
       sub       r10d,esi
       mov       r9d,r13d
       imul      r9d,r15d
       mov       r12d,[rsp+18]
       mov       esi,r12d
       imul      esi,ecx
       sub       r9d,esi
       imul      r10d,r9d
       add       eax,r10d
       movzx     eax,al
       mov       r9d,[rsp+24]
       mov       r10d,r9d
       imul      r10d,ebp
       mov       edi,[rsp+20]
       mov       esi,r11d
       imul      esi,edi
       sub       r10d,esi
       mov       esi,[rsp+1C]
       imul      r8d,esi
       mov       r12d,[rsp+14]
       imul      r12d,[rsp+10]
       sub       r8d,r12d
       imul      r8d,r10d
       add       eax,r8d
       movzx     eax,al
       imul      r9d,r14d
       imul      edi,ebx
       sub       r9d,edi
       imul      r15d,esi
       mov       r12d,[rsp+18]
       mov       r8d,[rsp+10]
       imul      r12d,r8d
       sub       r15d,r12d
       imul      r9d,r15d
       sub       eax,r9d
       movzx     eax,al
       imul      r11d,r14d
       imul      ebx,ebp
       sub       r11d,ebx
       imul      ecx,esi
       imul      r8d,r13d
       sub       ecx,r8d
       imul      ecx,r11d
       add       eax,ecx
       movzx     eax,al
       mov       rcx,[rsp]
       mov       [rcx+rdx+10],al
       inc       edx
       cmp       edx,186A0
       mov       rax,[rsp+8]
       jl        near ptr M00_L00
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
; Total bytes of code 459
```
