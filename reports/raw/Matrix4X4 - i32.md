## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean       | Error   | StdDev  | Code Size |
|------------ |-----------:|--------:|--------:|----------:|
| Add         |   729.4 μs | 2.94 μs | 2.60 μs |     559 B |
| Subtract    |   731.0 μs | 3.41 μs | 3.03 μs |     558 B |
| Multiply    | 4,119.4 μs | 5.05 μs | 3.43 μs |   1,712 B |
| Transpose   |   360.4 μs | 1.13 μs | 1.06 μs |     271 B |
| Determinant |   724.7 μs | 2.67 μs | 2.49 μs |     386 B |

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int32, System.Private.CoreLib]].Add()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rax,25D67C00BF0
       mov       rax,[rax]
       mov       [rsp+8],rax
       mov       rcx,25D67C00BF8
       mov       rcx,[rcx]
       mov       [rsp],rcx
       xor       edx,edx
       jmp       short M00_L01
M00_L00:
       mov       rax,[rsp+8]
M00_L01:
       mov       r8,rdx
       shl       r8,6
       lea       r10,[rax+r8+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       ebx,[r10+8]
       mov       esi,[r10+0C]
       mov       edi,[r10+10]
       mov       ebp,[r10+14]
       mov       [rsp+64],ebp
       mov       r14d,[r10+18]
       mov       [rsp+60],r14d
       mov       r15d,[r10+1C]
       mov       [rsp+5C],r15d
       mov       r13d,[r10+20]
       mov       [rsp+58],r13d
       mov       r12d,[r10+24]
       mov       [rsp+54],r12d
       mov       ecx,[r10+28]
       mov       [rsp+50],ecx
       mov       ecx,[r10+2C]
       mov       [rsp+4C],ecx
       mov       ecx,[r10+30]
       mov       [rsp+48],ecx
       mov       ecx,[r10+34]
       mov       [rsp+44],ecx
       mov       ecx,[r10+38]
       mov       [rsp+40],ecx
       mov       r10d,[r10+3C]
       mov       [rsp+3C],r10d
       inc       edx
       mov       r10d,edx
       shl       r10,6
       lea       r10,[rax+r10+10]
       mov       ecx,[r10]
       mov       r12d,[r10+4]
       mov       r13d,[r10+8]
       mov       r15d,[r10+0C]
       mov       r14d,[r10+10]
       mov       ebp,[r10+14]
       mov       [rsp+38],ebp
       mov       ebp,[r10+18]
       mov       [rsp+34],ebp
       mov       ebp,[r10+1C]
       mov       [rsp+30],ebp
       mov       ebp,[r10+20]
       mov       [rsp+2C],ebp
       mov       ebp,[r10+24]
       mov       [rsp+28],ebp
       mov       ebp,[r10+28]
       mov       [rsp+24],ebp
       mov       ebp,[r10+2C]
       mov       [rsp+20],ebp
       mov       ebp,[r10+30]
       mov       [rsp+1C],ebp
       mov       ebp,[r10+34]
       mov       [rsp+18],ebp
       mov       ebp,[r10+38]
       mov       [rsp+14],ebp
       mov       r10d,[r10+3C]
       mov       [rsp+10],r10d
       add       ecx,r9d
       add       r11d,r12d
       add       ebx,r13d
       add       esi,r15d
       mov       [rsp+74],esi
       add       edi,r14d
       mov       r9d,[rsp+64]
       add       r9d,[rsp+38]
       mov       r14d,[rsp+60]
       add       r14d,[rsp+34]
       mov       r15d,[rsp+5C]
       add       r15d,[rsp+30]
       mov       [rsp+70],r15d
       mov       r13d,[rsp+58]
       add       r13d,[rsp+2C]
       mov       r12d,[rsp+54]
       add       r12d,[rsp+28]
       mov       r15d,[rsp+50]
       add       r15d,[rsp+24]
       mov       esi,[rsp+4C]
       add       esi,[rsp+20]
       mov       [rsp+6C],esi
       mov       esi,[rsp+48]
       add       esi,[rsp+1C]
       mov       r10d,[rsp+44]
       add       r10d,[rsp+18]
       mov       ebp,[rsp+40]
       add       ebp,[rsp+14]
       mov       eax,[rsp+3C]
       add       eax,[rsp+10]
       mov       [rsp+68],eax
       mov       rax,[rsp]
       lea       r8,[rax+r8+10]
       mov       [r8],ecx
       mov       [r8+4],r11d
       mov       [r8+8],ebx
       mov       ecx,[rsp+74]
       mov       [r8+0C],ecx
       mov       [r8+10],edi
       mov       [r8+14],r9d
       mov       [r8+18],r14d
       mov       ecx,[rsp+70]
       mov       [r8+1C],ecx
       mov       [r8+20],r13d
       mov       [r8+24],r12d
       mov       [r8+28],r15d
       mov       ecx,[rsp+6C]
       mov       [r8+2C],ecx
       mov       [r8+30],esi
       mov       [r8+34],r10d
       mov       [r8+38],ebp
       mov       ecx,[rsp+68]
       mov       [r8+3C],ecx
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
; Total bytes of code 559
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int32, System.Private.CoreLib]].Subtract()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rax,23D59C00BE0
       mov       rax,[rax]
       mov       [rsp+8],rax
       mov       rcx,23D59C00BE8
       mov       rcx,[rcx]
       mov       [rsp],rcx
       xor       edx,edx
       jmp       short M00_L01
M00_L00:
       mov       rax,[rsp+8]
M00_L01:
       mov       r8,rdx
       shl       r8,6
       lea       r10,[rax+r8+10]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       ebx,[r10+8]
       mov       esi,[r10+0C]
       mov       edi,[r10+10]
       mov       ebp,[r10+14]
       mov       [rsp+64],ebp
       mov       r14d,[r10+18]
       mov       [rsp+60],r14d
       mov       r15d,[r10+1C]
       mov       [rsp+5C],r15d
       mov       r13d,[r10+20]
       mov       [rsp+58],r13d
       mov       r12d,[r10+24]
       mov       [rsp+54],r12d
       mov       ecx,[r10+28]
       mov       [rsp+50],ecx
       mov       ecx,[r10+2C]
       mov       [rsp+4C],ecx
       mov       ecx,[r10+30]
       mov       [rsp+48],ecx
       mov       ecx,[r10+34]
       mov       [rsp+44],ecx
       mov       ecx,[r10+38]
       mov       [rsp+40],ecx
       mov       r10d,[r10+3C]
       mov       [rsp+3C],r10d
       inc       edx
       mov       r10d,edx
       shl       r10,6
       lea       r10,[rax+r10+10]
       mov       ecx,[r10]
       mov       r12d,[r10+4]
       mov       r13d,[r10+8]
       mov       r15d,[r10+0C]
       mov       r14d,[r10+10]
       mov       ebp,[r10+14]
       mov       [rsp+38],ebp
       mov       ebp,[r10+18]
       mov       [rsp+34],ebp
       mov       ebp,[r10+1C]
       mov       [rsp+30],ebp
       mov       ebp,[r10+20]
       mov       [rsp+2C],ebp
       mov       ebp,[r10+24]
       mov       [rsp+28],ebp
       mov       ebp,[r10+28]
       mov       [rsp+24],ebp
       mov       ebp,[r10+2C]
       mov       [rsp+20],ebp
       mov       ebp,[r10+30]
       mov       [rsp+1C],ebp
       mov       ebp,[r10+34]
       mov       [rsp+18],ebp
       mov       ebp,[r10+38]
       mov       [rsp+14],ebp
       mov       r10d,[r10+3C]
       mov       [rsp+10],r10d
       sub       r9d,ecx
       sub       r11d,r12d
       sub       ebx,r13d
       sub       esi,r15d
       mov       [rsp+74],esi
       sub       edi,r14d
       mov       ecx,[rsp+64]
       sub       ecx,[rsp+38]
       mov       r14d,[rsp+60]
       sub       r14d,[rsp+34]
       mov       r15d,[rsp+5C]
       sub       r15d,[rsp+30]
       mov       [rsp+70],r15d
       mov       r13d,[rsp+58]
       sub       r13d,[rsp+2C]
       mov       r12d,[rsp+54]
       sub       r12d,[rsp+28]
       mov       r15d,[rsp+50]
       sub       r15d,[rsp+24]
       mov       esi,[rsp+4C]
       sub       esi,[rsp+20]
       mov       [rsp+6C],esi
       mov       esi,[rsp+48]
       sub       esi,[rsp+1C]
       mov       r10d,[rsp+44]
       sub       r10d,[rsp+18]
       mov       ebp,[rsp+40]
       sub       ebp,[rsp+14]
       mov       eax,[rsp+3C]
       sub       eax,[rsp+10]
       mov       [rsp+68],eax
       mov       rax,[rsp]
       lea       r8,[rax+r8+10]
       mov       [r8],r9d
       mov       [r8+4],r11d
       mov       [r8+8],ebx
       mov       r9d,[rsp+74]
       mov       [r8+0C],r9d
       mov       [r8+10],edi
       mov       [r8+14],ecx
       mov       [r8+18],r14d
       mov       ecx,[rsp+70]
       mov       [r8+1C],ecx
       mov       [r8+20],r13d
       mov       [r8+24],r12d
       mov       [r8+28],r15d
       mov       ecx,[rsp+6C]
       mov       [r8+2C],ecx
       mov       [r8+30],esi
       mov       [r8+34],r10d
       mov       [r8+38],ebp
       mov       ecx,[rsp+68]
       mov       [r8+3C],ecx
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
; Total bytes of code 558
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int32, System.Private.CoreLib]].Multiply()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,278
       mov       rcx,1E6C7800BE0
       mov       rbx,[rcx]
       mov       rcx,1E6C7800BE8
       mov       rsi,[rcx]
       xor       edi,edi
M00_L00:
       mov       rcx,rdi
       shl       rcx,6
       vmovdqu32 zmm0,[rbx+rcx+10]
       vmovdqu32 [rsp+238],zmm0
       lea       ecx,[rdi+1]
       shl       rcx,6
       vmovdqu32 zmm0,[rbx+rcx+10]
       vmovdqu32 [rsp+1F8],zmm0
       mov       ecx,[rsp+238]
       mov       edx,[rsp+1F8]
       mov       r8d,[rsp+1FC]
       mov       r9d,[rsp+200]
       mov       eax,[rsp+204]
       imul      edx,ecx
       imul      r8d,ecx
       imul      r9d,ecx
       imul      ecx,eax
       mov       eax,[rsp+23C]
       mov       r10d,[rsp+208]
       mov       r11d,[rsp+20C]
       mov       ebp,[rsp+210]
       mov       r14d,[rsp+214]
       imul      r10d,eax
       imul      r11d,eax
       imul      ebp,eax
       imul      eax,r14d
       add       edx,r10d
       add       r8d,r11d
       add       r9d,ebp
       add       ecx,eax
       mov       eax,[rsp+240]
       mov       r10d,[rsp+218]
       mov       r11d,[rsp+21C]
       mov       ebp,[rsp+220]
       mov       r14d,[rsp+224]
       imul      r10d,eax
       imul      r11d,eax
       imul      ebp,eax
       imul      eax,r14d
       add       edx,r10d
       add       r8d,r11d
       add       r9d,ebp
       add       ecx,eax
       mov       eax,[rsp+244]
       mov       r10d,[rsp+228]
       mov       r11d,[rsp+22C]
       mov       ebp,[rsp+230]
       mov       r14d,[rsp+234]
       imul      r10d,eax
       imul      r11d,eax
       imul      ebp,eax
       imul      eax,r14d
       add       edx,r10d
       add       r8d,r11d
       add       r9d,ebp
       add       ecx,eax
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+68],xmm0
       mov       [rsp+20],ecx
       lea       rcx,[rsp+68]
       call      qword ptr [7FFDDA85F570]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]]..ctor(Int32, Int32, Int32, Int32)
       vmovups   xmm0,[rsp+68]
       vmovups   [rsp+1E8],xmm0
       mov       ecx,[rsp+248]
       mov       edx,[rsp+1F8]
       mov       r8d,[rsp+1FC]
       mov       r9d,[rsp+200]
       mov       eax,[rsp+204]
       imul      edx,ecx
       imul      r8d,ecx
       imul      r9d,ecx
       imul      ecx,eax
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+58],xmm0
       mov       [rsp+20],ecx
       lea       rcx,[rsp+58]
       call      qword ptr [7FFDDA85F570]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]]..ctor(Int32, Int32, Int32, Int32)
       mov       ebp,[rsp+58]
       mov       r14d,[rsp+5C]
       mov       r15d,[rsp+60]
       mov       r13d,[rsp+64]
       mov       ecx,[rsp+24C]
       mov       edx,[rsp+208]
       mov       r8d,[rsp+20C]
       mov       r9d,[rsp+210]
       mov       eax,[rsp+214]
       imul      edx,ecx
       imul      r8d,ecx
       imul      r9d,ecx
       imul      ecx,eax
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+48],xmm0
       mov       [rsp+20],ecx
       lea       rcx,[rsp+48]
       call      qword ptr [7FFDDA85F570]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]]..ctor(Int32, Int32, Int32, Int32)
       mov       r12d,[rsp+48]
       mov       eax,[rsp+4C]
       mov       r8d,[rsp+50]
       mov       edx,[rsp+54]
       add       ebp,r12d
       add       r14d,eax
       add       r15d,r8d
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+38],xmm0
       mov       ecx,r13d
       call      qword ptr [7FFDDA85EFE8]; Silk.NET.Maths.Scalar.Add[[System.Int32, System.Private.CoreLib]](Int32, Int32)
       mov       [rsp+20],eax
       lea       rcx,[rsp+38]
       mov       edx,ebp
       mov       r8d,r14d
       mov       r9d,r15d
       call      qword ptr [7FFDDA85F570]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]]..ctor(Int32, Int32, Int32, Int32)
       vmovups   xmm0,[rsp+38]
       vmovups   [rsp+1D8],xmm0
       vmovups   xmm0,[rsp+218]
       vmovups   [rsp+28],xmm0
       lea       rdx,[rsp+28]
       lea       rcx,[rsp+1C8]
       mov       r8d,[rsp+250]
       call      qword ptr [7FFDDA85F588]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int32>, Int32)
       lea       rcx,[rsp+1B8]
       lea       rdx,[rsp+1D8]
       lea       r8,[rsp+1C8]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       vmovups   xmm0,[rsp+228]
       vmovups   [rsp+28],xmm0
       lea       rdx,[rsp+28]
       lea       rcx,[rsp+1A8]
       mov       r8d,[rsp+254]
       call      qword ptr [7FFDDA85F588]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int32>, Int32)
       lea       rcx,[rsp+198]
       lea       rdx,[rsp+1B8]
       lea       r8,[rsp+1A8]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85ED18]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M31()
       mov       edx,eax
       vmovups   xmm0,[rsp+1F8]
       vmovups   [rsp+28],xmm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+188]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85ED30]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M32()
       mov       edx,eax
       vmovups   xmm0,[rsp+208]
       vmovups   [rsp+28],xmm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+178]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+168]
       lea       rdx,[rsp+188]
       lea       r8,[rsp+178]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85ED48]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M33()
       mov       edx,eax
       vmovups   xmm0,[rsp+218]
       vmovups   [rsp+28],xmm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+158]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+148]
       lea       rdx,[rsp+168]
       lea       r8,[rsp+158]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85ED60]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M34()
       mov       edx,eax
       vmovups   xmm0,[rsp+228]
       vmovups   [rsp+28],xmm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+138]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+128]
       lea       rdx,[rsp+148]
       lea       r8,[rsp+138]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85ED78]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M41()
       mov       edx,eax
       vmovups   xmm0,[rsp+1F8]
       vmovups   [rsp+28],xmm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+118]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85ED90]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M42()
       mov       edx,eax
       vmovups   xmm0,[rsp+208]
       vmovups   [rsp+28],xmm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+108]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+0F8]
       lea       rdx,[rsp+118]
       lea       r8,[rsp+108]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85EDA8]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M43()
       mov       edx,eax
       vmovups   xmm0,[rsp+218]
       vmovups   [rsp+28],xmm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+0E8]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+0D8]
       lea       rdx,[rsp+0F8]
       lea       r8,[rsp+0E8]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+238]
       call      qword ptr [7FFDDA85EDC0]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M44()
       mov       edx,eax
       lea       rcx,[rsp+0C8]
       lea       r8,[rsp+228]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+88],zmm0
       lea       rcx,[rsp+78]
       lea       rdx,[rsp+0D8]
       lea       r8,[rsp+0C8]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       lea       rcx,[rsp+78]
       mov       [rsp+20],rcx
       lea       rcx,[rsp+88]
       lea       rdx,[rsp+1E8]
       lea       r8,[rsp+198]
       lea       r9,[rsp+128]
       call      qword ptr [7FFDDA85EDD8]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       mov       rax,rdi
       shl       rax,6
       vmovdqu32 zmm0,[rsp+88]
       vmovdqu32 [rsi+rax+10],zmm0
       inc       edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,278
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 1481

; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]]..ctor(Int32, Int32, Int32, Int32)
       mov       [rcx],edx
       mov       [rcx+4],r8d
       mov       [rcx+8],r9d
       mov       eax,[rsp+28]
       mov       [rcx+0C],eax
       ret
; Total bytes of code 18

; Silk.NET.Maths.Scalar.Add[[System.Int32, System.Private.CoreLib]](Int32, Int32)
       lea       eax,[rcx+rdx]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Int32>, Int32)
       mov       eax,r8d
       imul      eax,[rdx]
       mov       r10d,r8d
       imul      r10d,[rdx+4]
       mov       r9d,r8d
       imul      r9d,[rdx+8]
       imul      r8d,[rdx+0C]
       mov       [rcx],eax
       mov       [rcx+4],r10d
       mov       [rcx+8],r9d
       mov       [rcx+0C],r8d
       mov       rax,rcx
       ret
; Total bytes of code 45

; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       mov       eax,[rdx]
       add       eax,[r8]
       mov       r10d,[rdx+4]
       add       r10d,[r8+4]
       mov       r9d,[rdx+8]
       add       r9d,[r8+8]
       mov       edx,[rdx+0C]
       add       edx,[r8+0C]
       mov       [rcx],eax
       mov       [rcx+4],r10d
       mov       [rcx+8],r9d
       mov       [rcx+0C],edx
       mov       rax,rcx
       ret
; Total bytes of code 45

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M31()
       mov       eax,[rcx+20]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Vector4D`1[[System.Int32, System.Private.CoreLib]].op_Multiply(Int32, Silk.NET.Maths.Vector4D`1<Int32>)
       mov       eax,edx
       imul      eax,[r8]
       mov       r10d,edx
       imul      r10d,[r8+4]
       mov       r9d,edx
       imul      r9d,[r8+8]
       imul      edx,[r8+0C]
       mov       [rcx],eax
       mov       [rcx+4],r10d
       mov       [rcx+8],r9d
       mov       [rcx+0C],edx
       mov       rax,rcx
       ret
; Total bytes of code 44

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M32()
       mov       eax,[rcx+24]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M33()
       mov       eax,[rcx+28]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M34()
       mov       eax,[rcx+2C]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M41()
       mov       eax,[rcx+30]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M42()
       mov       eax,[rcx+34]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M43()
       mov       eax,[rcx+38]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].get_M44()
       mov       eax,[rcx+3C]
       ret
; Total bytes of code 4

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>, Silk.NET.Maths.Vector4D`1<Int32>)
       mov       rax,[rsp+28]
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       vmovups   xmm0,[r8]
       vmovups   [rcx+10],xmm0
       vmovups   xmm0,[r9]
       vmovups   [rcx+20],xmm0
       vmovups   xmm0,[rax]
       vmovups   [rcx+30],xmm0
       ret
; Total bytes of code 43
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int32, System.Private.CoreLib]].Transpose()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rax,1C618C00BE0
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,1C618C00BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       mov       r9d,[r10]
       mov       r11d,[r10+4]
       mov       ebx,[r10+8]
       mov       esi,[r10+0C]
       mov       [rsp+24],esi
       mov       edi,[r10+10]
       mov       ebp,[r10+14]
       mov       r14d,[r10+18]
       mov       r15d,[r10+1C]
       mov       [rsp+20],r15d
       mov       r13d,[r10+20]
       mov       r12d,[r10+24]
       mov       eax,[r10+28]
       mov       ecx,[r10+2C]
       mov       [rsp+1C],ecx
       mov       ecx,[r10+30]
       mov       r15d,[r10+34]
       mov       esi,[r10+38]
       mov       r10d,[r10+3C]
       mov       [rsp+18],r10d
       mov       r10,rdx
       add       r10,[rsp+8]
       mov       [r10],r9d
       mov       [r10+4],edi
       mov       [r10+8],r13d
       mov       [r10+0C],ecx
       mov       [r10+10],r11d
       mov       [r10+14],ebp
       mov       [r10+18],r12d
       mov       [r10+1C],r15d
       mov       [r10+20],ebx
       mov       [r10+24],r14d
       mov       [r10+28],eax
       mov       [r10+2C],esi
       mov       esi,[rsp+24]
       mov       [r10+30],esi
       mov       r15d,[rsp+20]
       mov       [r10+34],r15d
       mov       ecx,[rsp+1C]
       mov       [r10+38],ecx
       mov       eax,[rsp+18]
       mov       [r10+3C],eax
       add       rdx,40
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
; Total bytes of code 271
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int32, System.Private.CoreLib]].Determinant()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rcx,23CBC800BE0
       mov       rbx,[rcx]
       mov       rcx,23CBC800C00
       mov       rsi,[rcx]
       xor       edi,edi
       mov       ebp,186A0
M00_L00:
       mov       rcx,rdi
       shl       rcx,4
       lea       rcx,[rbx+rcx+10]
       call      qword ptr [7FFDDA86EA90]; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].GetDeterminant()
       mov       [rsi+rdi+10],eax
       add       rdi,4
       dec       ebp
       jne       short M00_L00
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 80

; Silk.NET.Maths.Matrix4X4`1[[System.Int32, System.Private.CoreLib]].GetDeterminant()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,18
       mov       eax,[rcx]
       mov       edx,[rcx+4]
       mov       [rsp+14],edx
       mov       r8d,[rcx+8]
       mov       [rsp+10],r8d
       mov       r10d,[rcx+0C]
       mov       [rsp+0C],r10d
       mov       r9d,[rcx+10]
       mov       r11d,[rcx+14]
       mov       ebx,[rcx+18]
       mov       esi,[rcx+1C]
       mov       edi,[rcx+20]
       mov       ebp,[rcx+24]
       mov       r14d,[rcx+28]
       mov       r15d,[rcx+2C]
       mov       r13d,[rcx+30]
       mov       r12d,[rcx+34]
       mov       r10d,[rcx+38]
       mov       ecx,[rcx+3C]
       mov       r8d,r14d
       imul      r8d,ecx
       mov       edx,r15d
       imul      edx,r10d
       sub       r8d,edx
       mov       [rsp+8],r8d
       mov       edx,ebp
       imul      edx,ecx
       mov       r8d,r15d
       imul      r8d,r12d
       sub       edx,r8d
       mov       [rsp+4],edx
       mov       r8d,ebp
       imul      r8d,r10d
       mov       edx,r14d
       imul      edx,r12d
       sub       r8d,edx
       imul      ecx,edi
       imul      r15d,r13d
       sub       ecx,r15d
       imul      r10d,edi
       imul      r14d,r13d
       sub       r10d,r14d
       imul      edi,r12d
       imul      ebp,r13d
       sub       edi,ebp
       mov       edx,[rsp+8]
       mov       ebp,r11d
       imul      ebp,edx
       mov       r14d,[rsp+4]
       mov       r15d,ebx
       imul      r15d,r14d
       sub       ebp,r15d
       mov       r15d,esi
       imul      r15d,r8d
       add       ebp,r15d
       imul      eax,ebp
       imul      edx,r9d
       mov       ebp,ebx
       imul      ebp,ecx
       sub       edx,ebp
       mov       ebp,esi
       imul      ebp,r10d
       add       edx,ebp
       imul      edx,[rsp+14]
       sub       eax,edx
       imul      r14d,r9d
       imul      ecx,r11d
       sub       r14d,ecx
       imul      esi,edi
       add       esi,r14d
       imul      esi,[rsp+10]
       imul      r8d,r9d
       imul      r10d,r11d
       sub       r8d,r10d
       imul      ebx,edi
       add       r8d,ebx
       imul      r8d,[rsp+0C]
       sub       esi,r8d
       add       eax,esi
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
; Total bytes of code 306
```
