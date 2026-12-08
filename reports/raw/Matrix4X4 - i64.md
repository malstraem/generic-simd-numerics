## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean       | Error    | StdDev   | Code Size |
|------------ |-----------:|---------:|---------:|----------:|
| Add         |   819.3 μs |  3.50 μs |  3.27 μs |     676 B |
| Subtract    |   808.7 μs |  5.96 μs |  5.57 μs |     676 B |
| Multiply    | 5,059.5 μs | 41.30 μs | 38.63 μs |   1,920 B |
| Transpose   |   380.6 μs |  3.32 μs |  2.77 μs |     279 B |
| Determinant |   730.3 μs |  3.01 μs |  2.82 μs |     412 B |

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int64, System.Private.CoreLib]].Add()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0E8
       mov       rax,1DD6C000BF0
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,1DD6C000BF8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
       jmp       short M00_L01
M00_L00:
       mov       rax,[rsp+10]
M00_L01:
       mov       r8,rdx
       shl       r8,7
       lea       r10,[rax+r8+10]
       mov       r9,[r10]
       mov       r11,[r10+8]
       mov       rbx,[r10+10]
       mov       rsi,[r10+18]
       mov       rdi,[r10+20]
       mov       rbp,[r10+28]
       mov       [rsp+0C0],rbp
       mov       r14,[r10+30]
       mov       [rsp+0B8],r14
       mov       r15,[r10+38]
       mov       [rsp+0B0],r15
       mov       r13,[r10+40]
       mov       [rsp+0A8],r13
       mov       r12,[r10+48]
       mov       [rsp+0A0],r12
       mov       rcx,[r10+50]
       mov       [rsp+98],rcx
       mov       rcx,[r10+58]
       mov       [rsp+90],rcx
       mov       rcx,[r10+60]
       mov       [rsp+88],rcx
       mov       rcx,[r10+68]
       mov       [rsp+80],rcx
       mov       rcx,[r10+70]
       mov       [rsp+78],rcx
       mov       r10,[r10+78]
       mov       [rsp+70],r10
       inc       edx
       mov       r10d,edx
       shl       r10,7
       lea       r10,[rax+r10+10]
       mov       rcx,[r10]
       mov       r12,[r10+8]
       mov       r13,[r10+10]
       mov       r15,[r10+18]
       mov       r14,[r10+20]
       mov       rbp,[r10+28]
       mov       [rsp+68],rbp
       mov       rbp,[r10+30]
       mov       [rsp+60],rbp
       mov       rbp,[r10+38]
       mov       [rsp+58],rbp
       mov       rbp,[r10+40]
       mov       [rsp+50],rbp
       mov       rbp,[r10+48]
       mov       [rsp+48],rbp
       mov       rbp,[r10+50]
       mov       [rsp+40],rbp
       mov       rbp,[r10+58]
       mov       [rsp+38],rbp
       mov       rbp,[r10+60]
       mov       [rsp+30],rbp
       mov       rbp,[r10+68]
       mov       [rsp+28],rbp
       mov       rbp,[r10+70]
       mov       [rsp+20],rbp
       mov       r10,[r10+78]
       mov       [rsp+18],r10
       add       rcx,r9
       add       r11,r12
       add       rbx,r13
       add       rsi,r15
       mov       [rsp+0E0],rsi
       add       rdi,r14
       mov       r9,[rsp+0C0]
       add       r9,[rsp+68]
       mov       r14,[rsp+0B8]
       add       r14,[rsp+60]
       mov       r15,[rsp+0B0]
       add       r15,[rsp+58]
       mov       [rsp+0D8],r15
       mov       r13,[rsp+0A8]
       add       r13,[rsp+50]
       mov       r12,[rsp+0A0]
       add       r12,[rsp+48]
       mov       r15,[rsp+98]
       add       r15,[rsp+40]
       mov       rsi,[rsp+90]
       add       rsi,[rsp+38]
       mov       [rsp+0D0],rsi
       mov       rsi,[rsp+88]
       add       rsi,[rsp+30]
       mov       r10,[rsp+80]
       add       r10,[rsp+28]
       mov       rbp,[rsp+78]
       add       rbp,[rsp+20]
       mov       rax,[rsp+70]
       add       rax,[rsp+18]
       mov       [rsp+0C8],rax
       mov       rax,[rsp+8]
       lea       r8,[rax+r8+10]
       mov       [r8],rcx
       mov       [r8+8],r11
       mov       [r8+10],rbx
       mov       rcx,[rsp+0E0]
       mov       [r8+18],rcx
       mov       [r8+20],rdi
       mov       [r8+28],r9
       mov       [r8+30],r14
       mov       rcx,[rsp+0D8]
       mov       [r8+38],rcx
       mov       [r8+40],r13
       mov       [r8+48],r12
       mov       [r8+50],r15
       mov       rcx,[rsp+0D0]
       mov       [r8+58],rcx
       mov       [r8+60],rsi
       mov       [r8+68],r10
       mov       [r8+70],rbp
       mov       rcx,[rsp+0C8]
       mov       [r8+78],rcx
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,0E8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 676
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int64, System.Private.CoreLib]].Subtract()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0E8
       mov       rax,22768C00BE0
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,22768C00BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
       jmp       short M00_L01
M00_L00:
       mov       rax,[rsp+10]
M00_L01:
       mov       r8,rdx
       shl       r8,7
       lea       r10,[rax+r8+10]
       mov       r9,[r10]
       mov       r11,[r10+8]
       mov       rbx,[r10+10]
       mov       rsi,[r10+18]
       mov       rdi,[r10+20]
       mov       rbp,[r10+28]
       mov       [rsp+0C0],rbp
       mov       r14,[r10+30]
       mov       [rsp+0B8],r14
       mov       r15,[r10+38]
       mov       [rsp+0B0],r15
       mov       r13,[r10+40]
       mov       [rsp+0A8],r13
       mov       r12,[r10+48]
       mov       [rsp+0A0],r12
       mov       rcx,[r10+50]
       mov       [rsp+98],rcx
       mov       rcx,[r10+58]
       mov       [rsp+90],rcx
       mov       rcx,[r10+60]
       mov       [rsp+88],rcx
       mov       rcx,[r10+68]
       mov       [rsp+80],rcx
       mov       rcx,[r10+70]
       mov       [rsp+78],rcx
       mov       r10,[r10+78]
       mov       [rsp+70],r10
       inc       edx
       mov       r10d,edx
       shl       r10,7
       lea       r10,[rax+r10+10]
       mov       rcx,[r10]
       mov       r12,[r10+8]
       mov       r13,[r10+10]
       mov       r15,[r10+18]
       mov       r14,[r10+20]
       mov       rbp,[r10+28]
       mov       [rsp+68],rbp
       mov       rbp,[r10+30]
       mov       [rsp+60],rbp
       mov       rbp,[r10+38]
       mov       [rsp+58],rbp
       mov       rbp,[r10+40]
       mov       [rsp+50],rbp
       mov       rbp,[r10+48]
       mov       [rsp+48],rbp
       mov       rbp,[r10+50]
       mov       [rsp+40],rbp
       mov       rbp,[r10+58]
       mov       [rsp+38],rbp
       mov       rbp,[r10+60]
       mov       [rsp+30],rbp
       mov       rbp,[r10+68]
       mov       [rsp+28],rbp
       mov       rbp,[r10+70]
       mov       [rsp+20],rbp
       mov       r10,[r10+78]
       mov       [rsp+18],r10
       sub       r9,rcx
       sub       r11,r12
       sub       rbx,r13
       sub       rsi,r15
       mov       [rsp+0E0],rsi
       sub       rdi,r14
       mov       rcx,[rsp+0C0]
       sub       rcx,[rsp+68]
       mov       r14,[rsp+0B8]
       sub       r14,[rsp+60]
       mov       r15,[rsp+0B0]
       sub       r15,[rsp+58]
       mov       [rsp+0D8],r15
       mov       r13,[rsp+0A8]
       sub       r13,[rsp+50]
       mov       r12,[rsp+0A0]
       sub       r12,[rsp+48]
       mov       r15,[rsp+98]
       sub       r15,[rsp+40]
       mov       rsi,[rsp+90]
       sub       rsi,[rsp+38]
       mov       [rsp+0D0],rsi
       mov       rsi,[rsp+88]
       sub       rsi,[rsp+30]
       mov       r10,[rsp+80]
       sub       r10,[rsp+28]
       mov       rbp,[rsp+78]
       sub       rbp,[rsp+20]
       mov       rax,[rsp+70]
       sub       rax,[rsp+18]
       mov       [rsp+0C8],rax
       mov       rax,[rsp+8]
       lea       r8,[rax+r8+10]
       mov       [r8],r9
       mov       [r8+8],r11
       mov       [r8+10],rbx
       mov       r9,[rsp+0E0]
       mov       [r8+18],r9
       mov       [r8+20],rdi
       mov       [r8+28],rcx
       mov       [r8+30],r14
       mov       rcx,[rsp+0D8]
       mov       [r8+38],rcx
       mov       [r8+40],r13
       mov       [r8+48],r12
       mov       [r8+50],r15
       mov       rcx,[rsp+0D0]
       mov       [r8+58],rcx
       mov       [r8+60],rsi
       mov       [r8+68],r10
       mov       [r8+70],rbp
       mov       rcx,[rsp+0C8]
       mov       [r8+78],rcx
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,0E8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 676
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int64, System.Private.CoreLib]].Multiply()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,4E8
       mov       rcx,225B0000BE0
       mov       rbx,[rcx]
       mov       rcx,225B0000BE8
       mov       rsi,[rcx]
       xor       edi,edi
M00_L00:
       mov       rcx,rdi
       shl       rcx,7
       vmovdqu32 zmm0,[rbx+rcx+10]
       vmovdqu32 [rsp+468],zmm0
       vmovdqu32 zmm0,[rbx+rcx+50]
       vmovdqu32 [rsp+4A8],zmm0
       lea       ecx,[rdi+1]
       shl       rcx,7
       vmovdqu32 zmm0,[rbx+rcx+10]
       vmovdqu32 [rsp+3E8],zmm0
       vmovdqu32 zmm0,[rbx+rcx+50]
       vmovdqu32 [rsp+428],zmm0
       mov       rbp,[rsp+468]
       mov       r14,[rsp+3E8]
       mov       r15,[rsp+3F0]
       mov       r13,[rsp+3F8]
       mov       r12,[rsp+400]
       imul      r14,rbp
       imul      r15,rbp
       imul      r13,rbp
       imul      rbp,r12
       mov       r12,[rsp+470]
       mov       rax,[rsp+408]
       mov       r10,[rsp+410]
       mov       r11,[rsp+418]
       mov       r9,[rsp+420]
       imul      rax,r12
       imul      r10,r12
       imul      r11,r12
       imul      r12,r9
       add       r14,rax
       add       r15,r10
       add       r13,r11
       add       rbp,r12
       mov       r12,[rsp+478]
       mov       rax,[rsp+428]
       mov       r10,[rsp+430]
       mov       r11,[rsp+438]
       mov       r9,[rsp+440]
       imul      rax,r12
       imul      r10,r12
       imul      r11,r12
       imul      r12,r9
       add       r14,rax
       add       r15,r10
       add       r13,r11
       add       rbp,r12
       mov       rcx,[rsp+480]
       mov       rdx,[rsp+448]
       mov       r8,[rsp+450]
       mov       r9,[rsp+458]
       mov       rax,[rsp+460]
       imul      rdx,rcx
       imul      r8,rcx
       imul      r9,rcx
       imul      rcx,rax
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rsp+0A8],ymm0
       mov       [rsp+20],rcx
       lea       rcx,[rsp+0A8]
       call      qword ptr [7FFDDA85F468]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]]..ctor(Int64, Int64, Int64, Int64)
       mov       rdx,[rsp+0A8]
       mov       r8,[rsp+0B0]
       mov       r9,[rsp+0B8]
       mov       rcx,[rsp+0C0]
       add       rdx,r14
       add       r8,r15
       add       r9,r13
       add       rcx,rbp
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rsp+88],ymm0
       mov       [rsp+20],rcx
       lea       rcx,[rsp+88]
       call      qword ptr [7FFDDA85F468]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]]..ctor(Int64, Int64, Int64, Int64)
       vmovdqu   ymm0,ymmword ptr [rsp+88]
       vmovdqu   ymmword ptr [rsp+3C8],ymm0
       mov       rcx,[rsp+488]
       mov       rdx,[rsp+3E8]
       mov       r8,[rsp+3F0]
       mov       r9,[rsp+3F8]
       mov       rax,[rsp+400]
       imul      rdx,rcx
       imul      r8,rcx
       imul      r9,rcx
       imul      rcx,rax
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rsp+68],ymm0
       mov       [rsp+20],rcx
       lea       rcx,[rsp+68]
       call      qword ptr [7FFDDA85F468]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]]..ctor(Int64, Int64, Int64, Int64)
       vmovdqu   ymm0,ymmword ptr [rsp+68]
       vmovdqu   ymmword ptr [rsp+3A8],ymm0
       mov       rbp,[rsp+490]
       mov       rcx,[rsp+408]
       mov       r14,[rsp+410]
       mov       r15,[rsp+418]
       mov       r13,[rsp+420]
       mov       rdx,rbp
       call      qword ptr [7FFDDA85ED60]; Silk.NET.Maths.Scalar.<Multiply>g__SByte|24_3[[System.Int64, System.Private.CoreLib]](Int64, Int64)
       mov       r12,rax
       mov       rcx,r14
       mov       rdx,rbp
       call      qword ptr [7FFDDA85ECA0]; Silk.NET.Maths.Scalar.Multiply[[System.Int64, System.Private.CoreLib]](Int64, Int64)
       mov       r14,rax
       mov       rcx,r15
       mov       rdx,rbp
       call      qword ptr [7FFDDA85ECA0]; Silk.NET.Maths.Scalar.Multiply[[System.Int64, System.Private.CoreLib]](Int64, Int64)
       mov       r15,rax
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rsp+48],ymm0
       mov       rcx,r13
       mov       rdx,rbp
       call      qword ptr [7FFDDA85ECA0]; Silk.NET.Maths.Scalar.Multiply[[System.Int64, System.Private.CoreLib]](Int64, Int64)
       mov       [rsp+20],rax
       lea       rcx,[rsp+48]
       mov       rdx,r12
       mov       r8,r14
       mov       r9,r15
       call      qword ptr [7FFDDA85F468]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]]..ctor(Int64, Int64, Int64, Int64)
       vmovdqu   ymm0,ymmword ptr [rsp+48]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rdx,[rsp+3A8]
       lea       rcx,[rsp+388]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EB98]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M23()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+428]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+368]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+348]
       lea       rdx,[rsp+388]
       lea       r8,[rsp+368]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EBB0]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M24()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+448]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+328]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+308]
       lea       rdx,[rsp+348]
       lea       r8,[rsp+328]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EBC8]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M31()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+3E8]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+2E8]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EBE0]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M32()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+408]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+2C8]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+2A8]
       lea       rdx,[rsp+2E8]
       lea       r8,[rsp+2C8]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EBF8]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M33()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+428]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+288]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+268]
       lea       rdx,[rsp+2A8]
       lea       r8,[rsp+288]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EC10]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M34()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+448]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+248]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+228]
       lea       rdx,[rsp+268]
       lea       r8,[rsp+248]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EC28]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M41()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+3E8]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+208]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EC40]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M42()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+408]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+1E8]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+1C8]
       lea       rdx,[rsp+208]
       lea       r8,[rsp+1E8]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EC58]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M43()
       mov       rdx,rax
       vmovdqu   ymm0,ymmword ptr [rsp+428]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       lea       r8,[rsp+28]
       lea       rcx,[rsp+1A8]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+188]
       lea       rdx,[rsp+1C8]
       lea       r8,[rsp+1A8]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+468]
       call      qword ptr [7FFDDA85EC70]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M44()
       mov       rdx,rax
       lea       rcx,[rsp+168]
       lea       r8,[rsp+448]
       call      qword ptr [7FFDDA85EAF0]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+0E8],zmm0
       vmovdqu32 [rsp+128],zmm0
       lea       rcx,[rsp+0C8]
       lea       rdx,[rsp+188]
       lea       r8,[rsp+168]
       call      qword ptr [7FFDDA85EB20]; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       lea       rcx,[rsp+0C8]
       mov       [rsp+20],rcx
       lea       rcx,[rsp+0E8]
       lea       rdx,[rsp+3C8]
       lea       r8,[rsp+308]
       lea       r9,[rsp+228]
       call      qword ptr [7FFDDA85EC88]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       mov       rax,rdi
       shl       rax,7
       vmovdqu32 zmm0,[rsp+0E8]
       vmovdqu32 [rsi+rax+10],zmm0
       vmovdqu32 zmm0,[rsp+128]
       vmovdqu32 [rsi+rax+50],zmm0
       inc       edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,4E8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 1691

; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]]..ctor(Int64, Int64, Int64, Int64)
       mov       [rcx],rdx
       mov       [rcx+8],r8
       mov       [rcx+10],r9
       mov       rax,[rsp+28]
       mov       [rcx+18],rax
       ret
; Total bytes of code 21

; Silk.NET.Maths.Scalar.<Multiply>g__SByte|24_3[[System.Int64, System.Private.CoreLib]](Int64, Int64)
       mov       rax,rcx
       imul      rax,rdx
       ret
; Total bytes of code 8

; Silk.NET.Maths.Scalar.Multiply[[System.Int64, System.Private.CoreLib]](Int64, Int64)
       mov       rax,rcx
       imul      rax,rdx
       ret
; Total bytes of code 8

; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       mov       rax,[rdx]
       add       rax,[r8]
       mov       r10,[rdx+8]
       add       r10,[r8+8]
       mov       r9,[rdx+10]
       add       r9,[r8+10]
       mov       rdx,[rdx+18]
       add       rdx,[r8+18]
       mov       [rcx],rax
       mov       [rcx+8],r10
       mov       [rcx+10],r9
       mov       [rcx+18],rdx
       mov       rax,rcx
       ret
; Total bytes of code 49

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M23()
       mov       rax,[rcx+30]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Vector4D`1[[System.Int64, System.Private.CoreLib]].op_Multiply(Int64, Silk.NET.Maths.Vector4D`1<Int64>)
       mov       rax,rdx
       imul      rax,[r8]
       mov       r10,rdx
       imul      r10,[r8+8]
       mov       r9,rdx
       imul      r9,[r8+10]
       imul      rdx,[r8+18]
       mov       [rcx],rax
       mov       [rcx+8],r10
       mov       [rcx+10],r9
       mov       [rcx+18],rdx
       mov       rax,rcx
       ret
; Total bytes of code 47

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M24()
       mov       rax,[rcx+38]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M31()
       mov       rax,[rcx+40]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M32()
       mov       rax,[rcx+48]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M33()
       mov       rax,[rcx+50]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M34()
       mov       rax,[rcx+58]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M41()
       mov       rax,[rcx+60]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M42()
       mov       rax,[rcx+68]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M43()
       mov       rax,[rcx+70]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].get_M44()
       mov       rax,[rcx+78]
       ret
; Total bytes of code 5

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>, Silk.NET.Maths.Vector4D`1<Int64>)
       mov       rax,[rsp+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [r8]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       vmovdqu   ymm0,ymmword ptr [r9]
       vmovdqu   ymmword ptr [rcx+40],ymm0
       vmovdqu   ymm0,ymmword ptr [rax]
       vmovdqu   ymmword ptr [rcx+60],ymm0
       vzeroupper
       ret
; Total bytes of code 46
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int64, System.Private.CoreLib]].Transpose()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rax,22816400BE0
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,22816400BE8
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       mov       r9,[r10]
       mov       r11,[r10+8]
       mov       rbx,[r10+10]
       mov       rsi,[r10+18]
       mov       [rsp+30],rsi
       mov       rdi,[r10+20]
       mov       rbp,[r10+28]
       mov       r14,[r10+30]
       mov       r15,[r10+38]
       mov       [rsp+28],r15
       mov       r13,[r10+40]
       mov       r12,[r10+48]
       mov       rax,[r10+50]
       mov       rcx,[r10+58]
       mov       [rsp+20],rcx
       mov       rcx,[r10+60]
       mov       r15,[r10+68]
       mov       rsi,[r10+70]
       mov       r10,[r10+78]
       mov       [rsp+18],r10
       mov       r10,rdx
       add       r10,[rsp+8]
       mov       [r10],r9
       mov       [r10+8],rdi
       mov       [r10+10],r13
       mov       [r10+18],rcx
       mov       [r10+20],r11
       mov       [r10+28],rbp
       mov       [r10+30],r12
       mov       [r10+38],r15
       mov       [r10+40],rbx
       mov       [r10+48],r14
       mov       [r10+50],rax
       mov       [r10+58],rsi
       mov       rsi,[rsp+30]
       mov       [r10+60],rsi
       mov       r15,[rsp+28]
       mov       [r10+68],r15
       mov       rcx,[rsp+20]
       mov       [r10+70],rcx
       mov       rax,[rsp+18]
       mov       [r10+78],rax
       add       rdx,80
       dec       r8d
       mov       rax,[rsp+10]
       jne       near ptr M00_L00
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 279
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Int64, System.Private.CoreLib]].Determinant()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rcx,2B388400BE0
       mov       rbx,[rcx]
       mov       rcx,2B388400C00
       mov       rsi,[rcx]
       xor       edi,edi
       mov       ebp,186A0
M00_L00:
       mov       rcx,rdi
       shl       rcx,4
       lea       rcx,[rbx+rcx+10]
       call      qword ptr [7FFDDA83EA90]; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].GetDeterminant()
       mov       [rsi+rdi+10],rax
       add       rdi,8
       dec       ebp
       jne       short M00_L00
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 81

; Silk.NET.Maths.Matrix4X4`1[[System.Int64, System.Private.CoreLib]].GetDeterminant()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rax,[rcx]
       mov       rdx,[rcx+8]
       mov       [rsp+20],rdx
       mov       r8,[rcx+10]
       mov       [rsp+18],r8
       mov       r10,[rcx+18]
       mov       [rsp+10],r10
       mov       r9,[rcx+20]
       mov       r11,[rcx+28]
       mov       rbx,[rcx+30]
       mov       rsi,[rcx+38]
       mov       rdi,[rcx+40]
       mov       rbp,[rcx+48]
       mov       r14,[rcx+50]
       mov       r15,[rcx+58]
       mov       r13,[rcx+60]
       mov       r12,[rcx+68]
       mov       r10,[rcx+70]
       mov       rcx,[rcx+78]
       mov       r8,r14
       imul      r8,rcx
       mov       rdx,r15
       imul      rdx,r10
       sub       r8,rdx
       mov       [rsp+8],r8
       mov       rdx,rbp
       imul      rdx,rcx
       mov       r8,r15
       imul      r8,r12
       sub       rdx,r8
       mov       [rsp],rdx
       mov       r8,rbp
       imul      r8,r10
       mov       rdx,r14
       imul      rdx,r12
       sub       r8,rdx
       imul      rcx,rdi
       imul      r15,r13
       sub       rcx,r15
       imul      r10,rdi
       imul      r14,r13
       sub       r10,r14
       imul      rdi,r12
       imul      rbp,r13
       sub       rdi,rbp
       mov       rdx,[rsp+8]
       mov       rbp,r11
       imul      rbp,rdx
       mov       r14,[rsp]
       mov       r15,rbx
       imul      r15,r14
       sub       rbp,r15
       mov       r15,rsi
       imul      r15,r8
       add       rbp,r15
       imul      rax,rbp
       imul      rdx,r9
       mov       rbp,rbx
       imul      rbp,rcx
       sub       rdx,rbp
       mov       rbp,rsi
       imul      rbp,r10
       add       rdx,rbp
       imul      rdx,[rsp+20]
       sub       rax,rdx
       imul      r14,r9
       imul      rcx,r11
       sub       r14,rcx
       imul      rsi,rdi
       add       rsi,r14
       imul      rsi,[rsp+18]
       imul      r8,r9
       imul      r10,r11
       sub       r8,r10
       imul      rbx,rdi
       add       r8,rbx
       imul      r8,[rsp+10]
       sub       rsi,r8
       add       rax,rsi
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
; Total bytes of code 331
```
