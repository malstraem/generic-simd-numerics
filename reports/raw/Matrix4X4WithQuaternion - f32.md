## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean       | Error   | StdDev  | Code Size |
|------------ |-----------:|--------:|--------:|----------:|
| Add         |   369.4 μs | 0.78 μs | 0.65 μs |     621 B |
| Subtract    |   370.7 μs | 2.35 μs | 2.08 μs |     621 B |
| Multiply    | 4,370.2 μs | 9.27 μs | 8.22 μs |   2,048 B |
| Transpose   |   293.3 μs | 0.66 μs | 0.55 μs |     269 B |
| Determinant |   334.8 μs | 1.04 μs | 0.92 μs |     438 B |
| Invert      | 1,350.4 μs | 7.01 μs | 6.21 μs |   1,642 B |
| Rotation    | 1,085.8 μs | 6.19 μs | 5.79 μs |     399 B |
| Transform   |   873.7 μs | 3.15 μs | 2.80 μs |     900 B |
| Affine      | 4,527.1 μs | 6.46 μs | 6.04 μs |   2,826 B |

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Add()
       sub       rsp,0A8
       vmovaps   [rsp+90],xmm6
       vmovaps   [rsp+80],xmm7
       vmovaps   [rsp+70],xmm8
       vmovaps   [rsp+60],xmm9
       vmovaps   [rsp+50],xmm10
       vmovaps   [rsp+40],xmm11
       vmovaps   [rsp+30],xmm12
       vmovaps   [rsp+20],xmm13
       vmovaps   [rsp+10],xmm14
       vmovaps   [rsp],xmm15
       mov       rax,219FD400C40
       mov       rax,[rax]
       mov       rcx,219FD400C48
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,6
       lea       r10,[rax+r8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vmovss    xmm4,dword ptr [r10+10]
       vmovss    xmm5,dword ptr [r10+14]
       vmovss    xmm16,dword ptr [r10+18]
       vmovss    xmm17,dword ptr [r10+1C]
       vmovss    xmm18,dword ptr [r10+20]
       vmovss    xmm19,dword ptr [r10+24]
       vmovss    xmm20,dword ptr [r10+28]
       vmovss    xmm21,dword ptr [r10+2C]
       vmovss    xmm22,dword ptr [r10+30]
       vmovss    xmm23,dword ptr [r10+34]
       vmovss    xmm24,dword ptr [r10+38]
       vmovss    xmm25,dword ptr [r10+3C]
       inc       edx
       mov       r10d,edx
       shl       r10,6
       lea       r10,[rax+r10+10]
       vmovss    xmm26,dword ptr [r10]
       vmovss    xmm27,dword ptr [r10+4]
       vmovss    xmm28,dword ptr [r10+8]
       vmovss    xmm29,dword ptr [r10+0C]
       vmovss    xmm30,dword ptr [r10+10]
       vmovss    xmm31,dword ptr [r10+14]
       vmovss    xmm6,dword ptr [r10+18]
       vmovss    xmm7,dword ptr [r10+1C]
       vmovss    xmm8,dword ptr [r10+20]
       vmovss    xmm9,dword ptr [r10+24]
       vmovss    xmm10,dword ptr [r10+28]
       vmovss    xmm11,dword ptr [r10+2C]
       vmovss    xmm12,dword ptr [r10+30]
       vmovss    xmm13,dword ptr [r10+34]
       vmovss    xmm14,dword ptr [r10+38]
       vmovss    xmm15,dword ptr [r10+3C]
       vaddss    xmm0,xmm26,xmm0
       vaddss    xmm1,xmm27,xmm1
       vaddss    xmm2,xmm28,xmm2
       vaddss    xmm3,xmm29,xmm3
       vaddss    xmm4,xmm30,xmm4
       vaddss    xmm5,xmm31,xmm5
       vaddss    xmm16,xmm16,xmm6
       vaddss    xmm17,xmm17,xmm7
       vaddss    xmm18,xmm18,xmm8
       vaddss    xmm19,xmm19,xmm9
       vaddss    xmm20,xmm20,xmm10
       vaddss    xmm21,xmm21,xmm11
       vaddss    xmm22,xmm22,xmm12
       vaddss    xmm23,xmm23,xmm13
       vaddss    xmm24,xmm24,xmm14
       vaddss    xmm25,xmm25,xmm15
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       vmovss    dword ptr [r8+0C],xmm3
       vmovss    dword ptr [r8+10],xmm4
       vmovss    dword ptr [r8+14],xmm5
       vmovss    dword ptr [r8+18],xmm16
       vmovss    dword ptr [r8+1C],xmm17
       vmovss    dword ptr [r8+20],xmm18
       vmovss    dword ptr [r8+24],xmm19
       vmovss    dword ptr [r8+28],xmm20
       vmovss    dword ptr [r8+2C],xmm21
       vmovss    dword ptr [r8+30],xmm22
       vmovss    dword ptr [r8+34],xmm23
       vmovss    dword ptr [r8+38],xmm24
       vmovss    dword ptr [r8+3C],xmm25
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+90]
       vmovaps   xmm7,[rsp+80]
       vmovaps   xmm8,[rsp+70]
       vmovaps   xmm9,[rsp+60]
       vmovaps   xmm10,[rsp+50]
       vmovaps   xmm11,[rsp+40]
       vmovaps   xmm12,[rsp+30]
       vmovaps   xmm13,[rsp+20]
       vmovaps   xmm14,[rsp+10]
       vmovaps   xmm15,[rsp]
       add       rsp,0A8
       ret
; Total bytes of code 621
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Subtract()
       sub       rsp,0A8
       vmovaps   [rsp+90],xmm6
       vmovaps   [rsp+80],xmm7
       vmovaps   [rsp+70],xmm8
       vmovaps   [rsp+60],xmm9
       vmovaps   [rsp+50],xmm10
       vmovaps   [rsp+40],xmm11
       vmovaps   [rsp+30],xmm12
       vmovaps   [rsp+20],xmm13
       vmovaps   [rsp+10],xmm14
       vmovaps   [rsp],xmm15
       mov       rax,200DF000C18
       mov       rax,[rax]
       mov       rcx,200DF000C20
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,6
       lea       r10,[rax+r8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vmovss    xmm4,dword ptr [r10+10]
       vmovss    xmm5,dword ptr [r10+14]
       vmovss    xmm16,dword ptr [r10+18]
       vmovss    xmm17,dword ptr [r10+1C]
       vmovss    xmm18,dword ptr [r10+20]
       vmovss    xmm19,dword ptr [r10+24]
       vmovss    xmm20,dword ptr [r10+28]
       vmovss    xmm21,dword ptr [r10+2C]
       vmovss    xmm22,dword ptr [r10+30]
       vmovss    xmm23,dword ptr [r10+34]
       vmovss    xmm24,dword ptr [r10+38]
       vmovss    xmm25,dword ptr [r10+3C]
       inc       edx
       mov       r10d,edx
       shl       r10,6
       lea       r10,[rax+r10+10]
       vmovss    xmm26,dword ptr [r10]
       vmovss    xmm27,dword ptr [r10+4]
       vmovss    xmm28,dword ptr [r10+8]
       vmovss    xmm29,dword ptr [r10+0C]
       vmovss    xmm30,dword ptr [r10+10]
       vmovss    xmm31,dword ptr [r10+14]
       vmovss    xmm6,dword ptr [r10+18]
       vmovss    xmm7,dword ptr [r10+1C]
       vmovss    xmm8,dword ptr [r10+20]
       vmovss    xmm9,dword ptr [r10+24]
       vmovss    xmm10,dword ptr [r10+28]
       vmovss    xmm11,dword ptr [r10+2C]
       vmovss    xmm12,dword ptr [r10+30]
       vmovss    xmm13,dword ptr [r10+34]
       vmovss    xmm14,dword ptr [r10+38]
       vmovss    xmm15,dword ptr [r10+3C]
       vsubss    xmm0,xmm0,xmm26
       vsubss    xmm1,xmm1,xmm27
       vsubss    xmm2,xmm2,xmm28
       vsubss    xmm3,xmm3,xmm29
       vsubss    xmm4,xmm4,xmm30
       vsubss    xmm5,xmm5,xmm31
       vsubss    xmm16,xmm16,xmm6
       vsubss    xmm17,xmm17,xmm7
       vsubss    xmm18,xmm18,xmm8
       vsubss    xmm19,xmm19,xmm9
       vsubss    xmm20,xmm20,xmm10
       vsubss    xmm21,xmm21,xmm11
       vsubss    xmm22,xmm22,xmm12
       vsubss    xmm23,xmm23,xmm13
       vsubss    xmm24,xmm24,xmm14
       vsubss    xmm25,xmm25,xmm15
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       vmovss    dword ptr [r8+0C],xmm3
       vmovss    dword ptr [r8+10],xmm4
       vmovss    dword ptr [r8+14],xmm5
       vmovss    dword ptr [r8+18],xmm16
       vmovss    dword ptr [r8+1C],xmm17
       vmovss    dword ptr [r8+20],xmm18
       vmovss    dword ptr [r8+24],xmm19
       vmovss    dword ptr [r8+28],xmm20
       vmovss    dword ptr [r8+2C],xmm21
       vmovss    dword ptr [r8+30],xmm22
       vmovss    dword ptr [r8+34],xmm23
       vmovss    dword ptr [r8+38],xmm24
       vmovss    dword ptr [r8+3C],xmm25
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+90]
       vmovaps   xmm7,[rsp+80]
       vmovaps   xmm8,[rsp+70]
       vmovaps   xmm9,[rsp+60]
       vmovaps   xmm10,[rsp+50]
       vmovaps   xmm11,[rsp+40]
       vmovaps   xmm12,[rsp+30]
       vmovaps   xmm13,[rsp+20]
       vmovaps   xmm14,[rsp+10]
       vmovaps   xmm15,[rsp]
       add       rsp,0A8
       ret
; Total bytes of code 621
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Multiply()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,2C8
       vmovaps   [rsp+2B0],xmm6
       vmovaps   [rsp+2A0],xmm7
       vmovaps   [rsp+290],xmm8
       vmovaps   [rsp+280],xmm9
       vmovaps   [rsp+270],xmm10
       vmovaps   [rsp+260],xmm11
       vmovaps   [rsp+250],xmm12
       vmovaps   [rsp+240],xmm13
       vmovaps   [rsp+230],xmm14
       vmovaps   [rsp+220],xmm15
       mov       rax,2DFA2C00C40
       mov       rbx,[rax]
       mov       rax,2DFA2C00C48
       mov       rsi,[rax]
       xor       edi,edi
M00_L00:
       mov       rbp,rdi
       shl       rbp,6
       lea       rax,[rbx+rbp+10]
       vmovss    xmm0,dword ptr [rax]
       vmovss    xmm1,dword ptr [rax+4]
       vmovss    xmm2,dword ptr [rax+8]
       vmovss    xmm3,dword ptr [rax+0C]
       vmovss    xmm4,dword ptr [rax+10]
       vmovss    xmm5,dword ptr [rax+14]
       vmovss    xmm6,dword ptr [rax+18]
       vmovss    xmm7,dword ptr [rax+1C]
       vmovss    xmm8,dword ptr [rax+20]
       vmovss    xmm9,dword ptr [rax+24]
       vmovss    xmm10,dword ptr [rax+28]
       vmovss    xmm11,dword ptr [rax+2C]
       vmovss    xmm12,dword ptr [rax+30]
       vmovss    xmm13,dword ptr [rax+34]
       vmovss    xmm14,dword ptr [rax+38]
       vmovss    dword ptr [rsp+64],xmm14
       vmovss    xmm15,dword ptr [rax+3C]
       vmovss    dword ptr [rsp+60],xmm15
       inc       edi
       mov       eax,edi
       shl       rax,6
       lea       rax,[rbx+rax+10]
       vmovss    xmm16,dword ptr [rax+10]
       vmovss    dword ptr [rsp+5C],xmm16
       vmovss    xmm17,dword ptr [rax+14]
       vmovss    dword ptr [rsp+58],xmm17
       vmovss    xmm18,dword ptr [rax+18]
       vmovss    dword ptr [rsp+54],xmm18
       vmovss    xmm19,dword ptr [rax+1C]
       vmovss    dword ptr [rsp+50],xmm19
       vmovups   zmm20,[rax]
       vmovups   [rsp+1E0],zmm20
       vmovss    xmm20,dword ptr [rsp+1E0]
       vmovaps   xmm21,xmm20
       vmovss    xmm22,dword ptr [rsp+1E4]
       vmovaps   xmm23,xmm22
       vmovss    xmm24,dword ptr [rsp+1E8]
       vmovaps   xmm25,xmm24
       vmovss    xmm26,dword ptr [rsp+1EC]
       vmovaps   xmm27,xmm26
       vmulss    xmm21,xmm21,xmm0
       vmulss    xmm23,xmm23,xmm0
       vmulss    xmm25,xmm25,xmm0
       vmulss    xmm0,xmm27,xmm0
       vmulss    xmm27,xmm16,xmm1
       vmulss    xmm28,xmm17,xmm1
       vmulss    xmm29,xmm18,xmm1
       vmulss    xmm1,xmm19,xmm1
       vaddss    xmm21,xmm21,xmm27
       vaddss    xmm23,xmm23,xmm28
       vaddss    xmm25,xmm25,xmm29
       vaddss    xmm0,xmm0,xmm1
       vmovss    xmm1,dword ptr [rsp+200]
       vmovaps   xmm27,xmm1
       vmovss    xmm28,dword ptr [rsp+204]
       vmovaps   xmm29,xmm28
       vmovss    xmm30,dword ptr [rsp+208]
       vmovaps   xmm31,xmm30
       vmovss    xmm15,dword ptr [rsp+20C]
       vmovaps   xmm14,xmm15
       vmulss    xmm27,xmm27,xmm2
       vmulss    xmm29,xmm29,xmm2
       vmulss    xmm31,xmm31,xmm2
       vmulss    xmm2,xmm14,xmm2
       vaddss    xmm21,xmm21,xmm27
       vaddss    xmm23,xmm23,xmm29
       vaddss    xmm25,xmm25,xmm31
       vaddss    xmm0,xmm0,xmm2
       vmovss    xmm2,dword ptr [rsp+210]
       vmovss    xmm27,dword ptr [rsp+214]
       vmovss    xmm29,dword ptr [rsp+218]
       vmovss    xmm31,dword ptr [rsp+21C]
       vmulss    xmm2,xmm2,xmm3
       vmulss    xmm27,xmm27,xmm3
       vmulss    xmm29,xmm29,xmm3
       vmulss    xmm3,xmm31,xmm3
       vaddss    xmm14,xmm21,xmm2
       vaddss    xmm2,xmm23,xmm27
       vmovss    dword ptr [rsp+9C],xmm2
       vaddss    xmm21,xmm25,xmm29
       vmovss    dword ptr [rsp+98],xmm21
       vaddss    xmm0,xmm0,xmm3
       vmovss    dword ptr [rsp+94],xmm0
       vmulss    xmm0,xmm20,xmm4
       vmulss    xmm20,xmm22,xmm4
       vmulss    xmm22,xmm24,xmm4
       vmulss    xmm4,xmm26,xmm4
       vmulss    xmm23,xmm16,xmm5
       vmulss    xmm24,xmm17,xmm5
       vmulss    xmm25,xmm18,xmm5
       vmulss    xmm5,xmm19,xmm5
       vaddss    xmm0,xmm23,xmm0
       vmovss    dword ptr [rsp+90],xmm0
       vaddss    xmm0,xmm20,xmm24
       vmovss    dword ptr [rsp+8C],xmm0
       vaddss    xmm0,xmm22,xmm25
       vmovss    dword ptr [rsp+88],xmm0
       vaddss    xmm0,xmm4,xmm5
       vmovss    dword ptr [rsp+84],xmm0
       vmulss    xmm0,xmm1,xmm6
       vmovss    dword ptr [rsp+80],xmm0
       vmulss    xmm0,xmm28,xmm6
       vmovss    dword ptr [rsp+7C],xmm0
       vmovaps   xmm0,xmm30
       vmovaps   xmm1,xmm6
       call      qword ptr [7FFDDA86FBD0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+78],xmm0
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm6
       call      qword ptr [7FFDDA86FBD0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    xmm6,dword ptr [rsp+90]
       vmovss    dword ptr [rsp+40],xmm6
       vmovss    xmm6,dword ptr [rsp+8C]
       vmovss    dword ptr [rsp+44],xmm6
       vmovss    xmm6,dword ptr [rsp+88]
       vmovss    dword ptr [rsp+48],xmm6
       vmovss    xmm6,dword ptr [rsp+84]
       vmovss    dword ptr [rsp+4C],xmm6
       vmovss    xmm6,dword ptr [rsp+80]
       vmovss    dword ptr [rsp+30],xmm6
       vmovss    xmm6,dword ptr [rsp+7C]
       vmovss    dword ptr [rsp+34],xmm6
       vmovss    xmm6,dword ptr [rsp+78]
       vmovss    dword ptr [rsp+38],xmm6
       vmovss    dword ptr [rsp+3C],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       lea       rcx,[rsp+1D0]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+210]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+1C0]
       vmovaps   xmm2,xmm7
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+1B0]
       lea       rdx,[rsp+1D0]
       lea       r8,[rsp+1C0]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+1E0]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+1A0]
       vmovaps   xmm2,xmm8
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmovss    xmm6,dword ptr [rsp+5C]
       vmovss    dword ptr [rsp+1F0],xmm6
       vmovss    xmm7,dword ptr [rsp+58]
       vmovss    dword ptr [rsp+1F4],xmm7
       vmovss    xmm8,dword ptr [rsp+54]
       vmovss    dword ptr [rsp+1F8],xmm8
       vmovss    xmm15,dword ptr [rsp+50]
       vmovss    dword ptr [rsp+1FC],xmm15
       vmovups   xmm2,[rsp+1F0]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+190]
       vmovaps   xmm2,xmm9
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+180]
       lea       rdx,[rsp+1A0]
       lea       r8,[rsp+190]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+200]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+170]
       vmovaps   xmm2,xmm10
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+160]
       lea       rdx,[rsp+180]
       lea       r8,[rsp+170]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+210]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+150]
       vmovaps   xmm2,xmm11
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+140]
       lea       rdx,[rsp+160]
       lea       r8,[rsp+150]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+1E0]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+130]
       vmovaps   xmm2,xmm12
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmovaps   xmm0,xmm6
       vmovaps   xmm1,xmm13
       call      qword ptr [7FFDDA86FBD0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm6,xmm0
       vmovaps   xmm0,xmm7
       vmovaps   xmm1,xmm13
       call      qword ptr [7FFDDA86FBD0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm7,xmm0
       vmovaps   xmm0,xmm8
       vmovaps   xmm1,xmm13
       call      qword ptr [7FFDDA86FBD0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm8,xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+68],xmm0
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm13
       call      qword ptr [7FFDDA86FBD0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+20],xmm0
       lea       rcx,[rsp+68]
       vmovaps   xmm1,xmm6
       vmovaps   xmm2,xmm7
       vmovaps   xmm3,xmm8
       call      qword ptr [7FFDDA52DC20]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovups   xmm0,[rsp+68]
       vmovups   [rsp+40],xmm0
       lea       r8,[rsp+40]
       lea       rdx,[rsp+130]
       lea       rcx,[rsp+120]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+200]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+110]
       vmovss    xmm2,dword ptr [rsp+64]
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+100]
       lea       rdx,[rsp+120]
       lea       r8,[rsp+110]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       lea       rcx,[rsp+0F0]
       lea       rdx,[rsp+210]
       vmovss    xmm2,dword ptr [rsp+60]
       call      qword ptr [7FFDDA86FEE8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+0B0],zmm0
       lea       rcx,[rsp+0A0]
       lea       rdx,[rsp+100]
       lea       r8,[rsp+0F0]
       call      qword ptr [7FFDDA86FA08]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    dword ptr [rsp+40],xmm14
       vmovss    xmm6,dword ptr [rsp+9C]
       vmovss    dword ptr [rsp+44],xmm6
       vmovss    xmm6,dword ptr [rsp+98]
       vmovss    dword ptr [rsp+48],xmm6
       vmovss    xmm6,dword ptr [rsp+94]
       vmovss    dword ptr [rsp+4C],xmm6
       lea       rdx,[rsp+0A0]
       mov       [rsp+20],rdx
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+0B0]
       lea       r8,[rsp+1B0]
       lea       r9,[rsp+140]
       call      qword ptr [7FFDDA52DB78]; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovdqu32 zmm0,[rsp+0B0]
       vmovdqu32 [rsi+rbp+10],zmm0
       mov       edi,edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+2B0]
       vmovaps   xmm7,[rsp+2A0]
       vmovaps   xmm8,[rsp+290]
       vmovaps   xmm9,[rsp+280]
       vmovaps   xmm10,[rsp+270]
       vmovaps   xmm11,[rsp+260]
       vmovaps   xmm12,[rsp+250]
       vmovaps   xmm13,[rsp+240]
       vmovaps   xmm14,[rsp+230]
       vmovaps   xmm15,[rsp+220]
       add       rsp,2C8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 1867

; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmulss    xmm0,xmm0,xmm1
       ret
; Total bytes of code 5

; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    xmm0,dword ptr [rdx]
       vaddss    xmm0,xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [rdx+4]
       vaddss    xmm1,xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [rdx+8]
       vaddss    xmm2,xmm2,dword ptr [r8+8]
       vmovss    xmm3,dword ptr [rdx+0C]
       vaddss    xmm3,xmm3,dword ptr [r8+0C]
       vmovss    dword ptr [rcx],xmm0
       vmovss    dword ptr [rcx+4],xmm1
       vmovss    dword ptr [rcx+8],xmm2
       vmovss    dword ptr [rcx+0C],xmm3
       mov       rax,rcx
       ret
; Total bytes of code 65

; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmulss    xmm0,xmm2,dword ptr [rdx]
       vmulss    xmm1,xmm2,dword ptr [rdx+4]
       vmulss    xmm3,xmm2,dword ptr [rdx+8]
       vmulss    xmm2,xmm2,dword ptr [rdx+0C]
       vmovss    dword ptr [rcx],xmm0
       vmovss    dword ptr [rcx+4],xmm1
       vmovss    dword ptr [rcx+8],xmm3
       vmovss    dword ptr [rcx+0C],xmm2
       mov       rax,rcx
       ret
; Total bytes of code 42

; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovss    dword ptr [rcx],xmm1
       vmovss    dword ptr [rcx+4],xmm2
       vmovss    dword ptr [rcx+8],xmm3
       vmovss    xmm0,dword ptr [rsp+28]
       vmovss    dword ptr [rcx+0C],xmm0
       ret
; Total bytes of code 26

; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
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
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Transpose()
       mov       rax,20FB4000C40
       mov       rax,[rax]
       mov       rcx,20FB4000C48
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vmovss    xmm4,dword ptr [r10+10]
       vmovss    xmm5,dword ptr [r10+14]
       vmovss    xmm16,dword ptr [r10+18]
       vmovss    xmm17,dword ptr [r10+1C]
       vmovss    xmm18,dword ptr [r10+20]
       vmovss    xmm19,dword ptr [r10+24]
       vmovss    xmm20,dword ptr [r10+28]
       vmovss    xmm21,dword ptr [r10+2C]
       vmovss    xmm22,dword ptr [r10+30]
       vmovss    xmm23,dword ptr [r10+34]
       vmovss    xmm24,dword ptr [r10+38]
       vmovss    xmm25,dword ptr [r10+3C]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm4
       vmovss    dword ptr [r10+8],xmm18
       vmovss    dword ptr [r10+0C],xmm22
       vmovss    dword ptr [r10+10],xmm1
       vmovss    dword ptr [r10+14],xmm5
       vmovss    dword ptr [r10+18],xmm19
       vmovss    dword ptr [r10+1C],xmm23
       vmovss    dword ptr [r10+20],xmm2
       vmovss    dword ptr [r10+24],xmm16
       vmovss    dword ptr [r10+28],xmm20
       vmovss    dword ptr [r10+2C],xmm24
       vmovss    dword ptr [r10+30],xmm3
       vmovss    dword ptr [r10+34],xmm17
       vmovss    dword ptr [r10+38],xmm21
       vmovss    dword ptr [r10+3C],xmm25
       add       rdx,40
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 269
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Determinant()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rcx,223F0400C18
       mov       rbx,[rcx]
       mov       rcx,223F0400C50
       mov       rsi,[rcx]
       xor       edi,edi
       mov       ebp,186A0
M00_L00:
       mov       rcx,rdi
       shl       rcx,4
       lea       rcx,[rbx+rcx+10]
       call      qword ptr [7FFDDA85F828]; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]].GetDeterminant()
       vmovss    dword ptr [rsi+rdi+10],xmm0
       add       rdi,4
       dec       ebp
       jne       short M00_L00
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 82

; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]].GetDeterminant()
       vmovss    xmm0,dword ptr [rcx]
       vmovss    xmm1,dword ptr [rcx+4]
       vmovss    xmm2,dword ptr [rcx+8]
       vmovss    xmm3,dword ptr [rcx+0C]
       vmovss    xmm4,dword ptr [rcx+10]
       vmovss    xmm5,dword ptr [rcx+14]
       vmovss    xmm16,dword ptr [rcx+18]
       vmovss    xmm17,dword ptr [rcx+1C]
       vmovss    xmm18,dword ptr [rcx+20]
       vmovss    xmm19,dword ptr [rcx+24]
       vmovss    xmm20,dword ptr [rcx+28]
       vmovss    xmm21,dword ptr [rcx+2C]
       vmovss    xmm22,dword ptr [rcx+30]
       vmovss    xmm23,dword ptr [rcx+34]
       vmovss    xmm24,dword ptr [rcx+38]
       vmovss    xmm25,dword ptr [rcx+3C]
       vmulss    xmm26,xmm20,xmm25
       vmulss    xmm27,xmm21,xmm24
       vsubss    xmm26,xmm26,xmm27
       vmulss    xmm27,xmm19,xmm25
       vmulss    xmm28,xmm21,xmm23
       vsubss    xmm27,xmm27,xmm28
       vmulss    xmm28,xmm19,xmm24
       vmulss    xmm29,xmm20,xmm23
       vsubss    xmm28,xmm28,xmm29
       vmulss    xmm25,xmm18,xmm25
       vmulss    xmm21,xmm21,xmm22
       vsubss    xmm21,xmm25,xmm21
       vmulss    xmm24,xmm18,xmm24
       vmulss    xmm20,xmm20,xmm22
       vsubss    xmm20,xmm24,xmm20
       vmulss    xmm18,xmm18,xmm23
       vmulss    xmm19,xmm19,xmm22
       vsubss    xmm18,xmm18,xmm19
       vmulss    xmm19,xmm26,xmm5
       vmulss    xmm22,xmm16,xmm27
       vsubss    xmm19,xmm19,xmm22
       vmulss    xmm22,xmm17,xmm28
       vaddss    xmm19,xmm22,xmm19
       vmulss    xmm0,xmm19,xmm0
       vmulss    xmm19,xmm26,xmm4
       vmulss    xmm22,xmm16,xmm21
       vsubss    xmm19,xmm19,xmm22
       vmulss    xmm22,xmm17,xmm20
       vaddss    xmm19,xmm22,xmm19
       vmulss    xmm1,xmm19,xmm1
       vsubss    xmm0,xmm0,xmm1
       vmulss    xmm1,xmm27,xmm4
       vmulss    xmm19,xmm21,xmm5
       vsubss    xmm1,xmm1,xmm19
       vmulss    xmm17,xmm17,xmm18
       vaddss    xmm1,xmm17,xmm1
       vmulss    xmm1,xmm2,xmm1
       vmulss    xmm2,xmm28,xmm4
       vmulss    xmm4,xmm20,xmm5
       vsubss    xmm2,xmm2,xmm4
       vmulss    xmm4,xmm16,xmm18
       vaddss    xmm2,xmm4,xmm2
       vmulss    xmm2,xmm3,xmm2
       vsubss    xmm1,xmm1,xmm2
       vaddss    xmm0,xmm1,xmm0
       ret
; Total bytes of code 356
```

```assembly
; System.Numerics.Bench.StressMatrix4X4WithQuaternion`1[[System.Single, System.Private.CoreLib]].Invert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       rcx,1F03B000BE8
       mov       rbx,[rcx]
       mov       rcx,1F03B000C20
       mov       rsi,[rcx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovdqu32 zmm0,[rbx+rdi]
       vmovdqu32 [rsp+28],zmm0
       lea       rcx,[rsp+28]
       lea       rdx,[rsi+rdi]
       call      qword ptr [7FFDDA83F7C8]; Silk.NET.Maths.Matrix4X4.<Invert>g__SoftwareFallback|34_0[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Matrix4X4`1<Single> ByRef)
       add       rdi,40
       dec       ebp
       jne       short M00_L00
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 97

; Silk.NET.Maths.Matrix4X4.<Invert>g__SoftwareFallback|34_0[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Matrix4X4`1<Single> ByRef)
       push      rbp
       push      rbx
       sub       rsp,138
       vmovaps   [rsp+120],xmm6
       vmovaps   [rsp+110],xmm7
       vmovaps   [rsp+100],xmm8
       vmovaps   [rsp+0F0],xmm9
       vmovaps   [rsp+0E0],xmm10
       vmovaps   [rsp+0D0],xmm11
       lea       rbp,[rsp+140]
       mov       rbx,rdx
       vmovss    xmm1,dword ptr [rcx]
       vmovss    xmm2,dword ptr [rcx+4]
       vmovss    xmm3,dword ptr [rcx+8]
       vmovss    xmm0,dword ptr [rcx+0C]
       vmovss    xmm4,dword ptr [rcx+10]
       vmovss    xmm5,dword ptr [rcx+14]
       vmovss    xmm16,dword ptr [rcx+18]
       vmovss    xmm17,dword ptr [rcx+1C]
       vmovss    xmm18,dword ptr [rcx+20]
       vmovss    xmm19,dword ptr [rcx+24]
       vmovss    xmm20,dword ptr [rcx+28]
       vmovss    xmm21,dword ptr [rcx+2C]
       vmovss    xmm22,dword ptr [rcx+30]
       vmovss    xmm23,dword ptr [rcx+34]
       vmovss    xmm24,dword ptr [rcx+38]
       vmovss    xmm25,dword ptr [rcx+3C]
       vmulss    xmm26,xmm20,xmm25
       vmulss    xmm27,xmm21,xmm24
       vsubss    xmm26,xmm26,xmm27
       vmulss    xmm27,xmm19,xmm25
       vmulss    xmm28,xmm21,xmm23
       vsubss    xmm27,xmm27,xmm28
       vmulss    xmm28,xmm19,xmm24
       vmulss    xmm29,xmm20,xmm23
       vsubss    xmm28,xmm28,xmm29
       vmulss    xmm29,xmm18,xmm25
       vmulss    xmm30,xmm21,xmm22
       vsubss    xmm29,xmm29,xmm30
       vmulss    xmm30,xmm18,xmm24
       vmulss    xmm31,xmm20,xmm22
       vsubss    xmm30,xmm30,xmm31
       vmulss    xmm31,xmm18,xmm23
       vmulss    xmm6,xmm19,xmm22
       vsubss    xmm31,xmm31,xmm6
       vmulss    xmm6,xmm26,xmm5
       vmulss    xmm7,xmm16,xmm27
       vsubss    xmm6,xmm6,xmm7
       vmulss    xmm7,xmm17,xmm28
       vaddss    xmm6,xmm7,xmm6
       vmulss    xmm7,xmm26,xmm4
       vmulss    xmm8,xmm16,xmm29
       vsubss    xmm7,xmm7,xmm8
       vmulss    xmm8,xmm17,xmm30
       vaddss    xmm7,xmm8,xmm7
       vxorps    xmm7,xmm7,[7FFDDA90EFE0]
       vmulss    xmm8,xmm27,xmm4
       vmulss    xmm9,xmm29,xmm5
       vsubss    xmm8,xmm8,xmm9
       vmulss    xmm9,xmm17,xmm31
       vaddss    xmm8,xmm9,xmm8
       vmulss    xmm9,xmm28,xmm4
       vmulss    xmm10,xmm30,xmm5
       vsubss    xmm9,xmm9,xmm10
       vmulss    xmm10,xmm16,xmm31
       vaddss    xmm9,xmm10,xmm9
       vxorps    xmm9,xmm9,[7FFDDA90EFE0]
       vmulss    xmm10,xmm1,xmm6
       vmulss    xmm11,xmm2,xmm7
       vaddss    xmm10,xmm11,xmm10
       vmulss    xmm11,xmm8,xmm3
       vaddss    xmm10,xmm11,xmm10
       vmulss    xmm11,xmm9,xmm0
       vaddss    xmm10,xmm11,xmm10
       vmovd     eax,xmm10
       and       eax,7FFFFFFF
       vmovd     xmm11,eax
       vucomiss  xmm11,dword ptr [7FFDDA90EFF0]
       jb        near ptr M01_L00
       vmovss    xmm11,dword ptr [7FFDDA90EFF4]
       vdivss    xmm10,xmm11,xmm10
       vxorps    ymm11,ymm11,ymm11
       vmovdqu32 [rbx],zmm11
       vmulss    xmm6,xmm10,xmm6
       vmovss    dword ptr [rbx],xmm6
       vmulss    xmm6,xmm10,xmm7
       vmovss    dword ptr [rbx+10],xmm6
       vmulss    xmm6,xmm8,xmm10
       vmovss    dword ptr [rbx+20],xmm6
       vmulss    xmm6,xmm9,xmm10
       vmovss    dword ptr [rbx+30],xmm6
       vmulss    xmm6,xmm26,xmm2
       vmulss    xmm7,xmm27,xmm3
       vsubss    xmm6,xmm6,xmm7
       vmulss    xmm7,xmm28,xmm0
       vaddss    xmm6,xmm7,xmm6
       vmulss    xmm6,xmm10,xmm6
       vxorps    xmm6,xmm6,[7FFDDA90EFE0]
       vmovss    dword ptr [rbx+4],xmm6
       vmulss    xmm26,xmm26,xmm1
       vmulss    xmm6,xmm29,xmm3
       vsubss    xmm26,xmm26,xmm6
       vmulss    xmm6,xmm30,xmm0
       vaddss    xmm26,xmm26,xmm6
       vmulss    xmm26,xmm26,xmm10
       vmovss    dword ptr [rbx+14],xmm26
       vmulss    xmm26,xmm27,xmm1
       vmulss    xmm27,xmm29,xmm2
       vsubss    xmm26,xmm26,xmm27
       vmulss    xmm27,xmm31,xmm0
       vaddss    xmm26,xmm27,xmm26
       vmulss    xmm26,xmm26,xmm10
       vxorps    xmm26,xmm26,[7FFDDA90EFE0]
       vmovss    dword ptr [rbx+24],xmm26
       vmulss    xmm26,xmm28,xmm1
       vmulss    xmm27,xmm30,xmm2
       vsubss    xmm26,xmm26,xmm27
       vmulss    xmm27,xmm31,xmm3
       vaddss    xmm26,xmm27,xmm26
       vmulss    xmm26,xmm26,xmm10
       vmovss    dword ptr [rbx+34],xmm26
       vmulss    xmm26,xmm16,xmm25
       vmulss    xmm27,xmm17,xmm24
       vsubss    xmm26,xmm26,xmm27
       vmulss    xmm27,xmm25,xmm5
       vmulss    xmm28,xmm17,xmm23
       vsubss    xmm27,xmm27,xmm28
       vmulss    xmm28,xmm24,xmm5
       vmulss    xmm29,xmm16,xmm23
       vsubss    xmm28,xmm28,xmm29
       vmulss    xmm25,xmm25,xmm4
       vmulss    xmm29,xmm17,xmm22
       vsubss    xmm25,xmm25,xmm29
       vmulss    xmm24,xmm24,xmm4
       vmulss    xmm29,xmm16,xmm22
       vsubss    xmm24,xmm24,xmm29
       vmulss    xmm23,xmm23,xmm4
       vmulss    xmm22,xmm22,xmm5
       vsubss    xmm22,xmm23,xmm22
       vmulss    xmm23,xmm26,xmm2
       vmulss    xmm29,xmm27,xmm3
       vsubss    xmm23,xmm23,xmm29
       vmulss    xmm29,xmm28,xmm0
       vaddss    xmm23,xmm29,xmm23
       vmulss    xmm23,xmm23,xmm10
       vmovss    dword ptr [rbx+8],xmm23
       vmulss    xmm23,xmm26,xmm1
       vmulss    xmm26,xmm25,xmm3
       vsubss    xmm23,xmm23,xmm26
       vmulss    xmm26,xmm24,xmm0
       vaddss    xmm23,xmm26,xmm23
       vmulss    xmm23,xmm23,xmm10
       vxorps    xmm23,xmm23,[7FFDDA90EFE0]
       vmovss    dword ptr [rbx+18],xmm23
       vmulss    xmm23,xmm27,xmm1
       vmulss    xmm25,xmm25,xmm2
       vsubss    xmm23,xmm23,xmm25
       vmulss    xmm25,xmm22,xmm0
       vaddss    xmm23,xmm25,xmm23
       vmulss    xmm23,xmm23,xmm10
       vmovss    dword ptr [rbx+28],xmm23
       vmulss    xmm23,xmm28,xmm1
       vmulss    xmm24,xmm24,xmm2
       vsubss    xmm23,xmm23,xmm24
       vmulss    xmm22,xmm22,xmm3
       vaddss    xmm22,xmm22,xmm23
       vmulss    xmm22,xmm22,xmm10
       vxorps    xmm22,xmm22,[7FFDDA90EFE0]
       vmovss    dword ptr [rbx+38],xmm22
       vmulss    xmm22,xmm16,xmm21
       vmulss    xmm23,xmm17,xmm20
       vsubss    xmm22,xmm22,xmm23
       vmulss    xmm23,xmm21,xmm5
       vmulss    xmm24,xmm17,xmm19
       vsubss    xmm23,xmm23,xmm24
       vmulss    xmm24,xmm20,xmm5
       vmulss    xmm25,xmm16,xmm19
       vsubss    xmm24,xmm24,xmm25
       vmulss    xmm21,xmm21,xmm4
       vmulss    xmm17,xmm17,xmm18
       vsubss    xmm17,xmm21,xmm17
       vmulss    xmm20,xmm20,xmm4
       vmulss    xmm16,xmm16,xmm18
       vsubss    xmm16,xmm20,xmm16
       vmulss    xmm4,xmm19,xmm4
       vmulss    xmm5,xmm18,xmm5
       vsubss    xmm4,xmm4,xmm5
       vmulss    xmm5,xmm22,xmm2
       vmulss    xmm18,xmm23,xmm3
       vsubss    xmm5,xmm5,xmm18
       vmulss    xmm18,xmm24,xmm0
       vaddss    xmm5,xmm18,xmm5
       vmulss    xmm5,xmm10,xmm5
       vxorps    xmm5,xmm5,[7FFDDA90EFE0]
       vmovss    dword ptr [rbx+0C],xmm5
       vmulss    xmm5,xmm22,xmm1
       vmulss    xmm18,xmm17,xmm3
       vsubss    xmm5,xmm5,xmm18
       vmulss    xmm18,xmm16,xmm0
       vaddss    xmm5,xmm18,xmm5
       vmulss    xmm5,xmm10,xmm5
       vmovss    dword ptr [rbx+1C],xmm5
       vmulss    xmm5,xmm23,xmm1
       vmulss    xmm17,xmm17,xmm2
       vsubss    xmm5,xmm5,xmm17
       vmulss    xmm0,xmm0,xmm4
       vaddss    xmm0,xmm0,xmm5
       vmulss    xmm0,xmm10,xmm0
       vxorps    xmm0,xmm0,[7FFDDA90EFE0]
       vmovss    dword ptr [rbx+2C],xmm0
       vmulss    xmm1,xmm24,xmm1
       vmulss    xmm2,xmm16,xmm2
       vsubss    xmm1,xmm1,xmm2
       vmulss    xmm2,xmm3,xmm4
       vaddss    xmm1,xmm2,xmm1
       vmulss    xmm1,xmm10,xmm1
       vmovss    dword ptr [rbx+3C],xmm1
       mov       eax,1
       vzeroupper
       vmovaps   xmm6,[rsp+120]
       vmovaps   xmm7,[rsp+110]
       vmovaps   xmm8,[rsp+100]
       vmovaps   xmm9,[rsp+0F0]
       vmovaps   xmm10,[rsp+0E0]
       vmovaps   xmm11,[rsp+0D0]
       add       rsp,138
       pop       rbx
       pop       rbp
       ret
M01_L00:
       vxorps    ymm1,ymm1,ymm1
       vmovdqu32 [rbp-0B0],zmm1
       vmovss    xmm1,dword ptr [7FFDDA90EFF8]
       vmovss    dword ptr [rsp+20],xmm1
       vmovss    dword ptr [rsp+28],xmm1
       vmovss    dword ptr [rsp+30],xmm1
       vmovss    dword ptr [rsp+38],xmm1
       vmovss    dword ptr [rsp+40],xmm1
       vmovss    dword ptr [rsp+48],xmm1
       vmovss    dword ptr [rsp+50],xmm1
       vmovss    dword ptr [rsp+58],xmm1
       vmovss    dword ptr [rsp+60],xmm1
       vmovss    dword ptr [rsp+68],xmm1
       vmovss    dword ptr [rsp+70],xmm1
       vmovss    dword ptr [rsp+78],xmm1
       vmovss    dword ptr [rsp+80],xmm1
       vmovss    xmm2,dword ptr [7FFDDA90EFF8]
       vmovss    xmm3,dword ptr [7FFDDA90EFF8]
       lea       rcx,[rbp-0B0]
       call      qword ptr [7FFDDA83FBB8]; Precode of Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single, Single, Single, Single, Single, Single, Single, Single, Single, Single, Single, Single, Single)
       vmovdqu32 zmm0,[rbp-0B0]
       vmovdqu32 [rbx],zmm0
       xor       eax,eax
       vzeroupper
       vmovaps   xmm6,[rsp+120]
       vmovaps   xmm7,[rsp+110]
       vmovaps   xmm8,[rsp+100]
       vmovaps   xmm9,[rsp+0F0]
       vmovaps   xmm10,[rsp+0E0]
       vmovaps   xmm11,[rsp+0D0]
       add       rsp,138
       pop       rbx
       pop       rbp
       ret
; Total bytes of code 1545
```

```assembly
; System.Numerics.Bench.StressMatrix4X4WithQuaternion`1[[System.Single, System.Private.CoreLib]].Rotation()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rdx,14436C00BE0
       mov       rbx,[rdx]
       mov       rdx,14436C00C48
       mov       rsi,[rdx]
       xor       edi,edi
       mov       ebp,186A0
M00_L00:
       vmovups   xmm0,[rbx+rdi+10]
       vmovups   [rsp+28],xmm0
       lea       rdx,[rsp+28]
       lea       rcx,[rsp+38]
       call      qword ptr [7FFDDA86FA50]; Silk.NET.Maths.Matrix4X4.CreateFromQuaternion[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Quaternion`1<Single>)
       vmovdqu32 zmm0,[rsp+38]
       vmovdqu32 [rsi+rdi*4+10],zmm0
       add       rdi,10
       dec       ebp
       jne       short M00_L00
       vzeroupper
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 111

; Silk.NET.Maths.Matrix4X4.CreateFromQuaternion[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Quaternion`1<Single>)
       sub       rsp,48
       vmovss    xmm0,dword ptr [rdx]
       vmovss    xmm1,dword ptr [rdx+4]
       vmovss    xmm2,dword ptr [rdx+8]
       vmovss    xmm3,dword ptr [rdx+0C]
       mov       rax,144243C8530
       vmovdqu32 zmm4,[rax]
       vmovdqu32 [rsp+8],zmm4
       vmulss    xmm4,xmm0,xmm0
       vmulss    xmm5,xmm1,xmm1
       vmulss    xmm16,xmm2,xmm2
       vmulss    xmm17,xmm0,xmm1
       vmulss    xmm18,xmm2,xmm3
       vmulss    xmm19,xmm2,xmm0
       vmulss    xmm20,xmm1,xmm3
       vmulss    xmm1,xmm1,xmm2
       vmulss    xmm0,xmm0,xmm3
       vmovdqu32 zmm2,[rsp+8]
       vmovdqu32 [rcx],zmm2
       vaddss    xmm2,xmm16,xmm5
       vmovss    xmm3,dword ptr [7FFDDA95CA90]
       vmulss    xmm2,xmm2,xmm3
       vmovss    xmm21,dword ptr [7FFDDA95CA94]
       vsubss    xmm2,xmm21,xmm2
       vmovss    dword ptr [rcx],xmm2
       vaddss    xmm2,xmm17,xmm18
       vmulss    xmm2,xmm2,xmm3
       vmovss    dword ptr [rcx+4],xmm2
       vsubss    xmm2,xmm19,xmm20
       vmulss    xmm2,xmm2,xmm3
       vmovss    dword ptr [rcx+8],xmm2
       vsubss    xmm2,xmm17,xmm18
       vmulss    xmm2,xmm2,xmm3
       vmovss    dword ptr [rcx+10],xmm2
       vaddss    xmm2,xmm16,xmm4
       vmulss    xmm2,xmm2,xmm3
       vsubss    xmm2,xmm21,xmm2
       vmovss    dword ptr [rcx+14],xmm2
       vaddss    xmm2,xmm1,xmm0
       vmulss    xmm2,xmm2,xmm3
       vmovss    dword ptr [rcx+18],xmm2
       vaddss    xmm2,xmm19,xmm20
       vmulss    xmm2,xmm2,xmm3
       vmovss    dword ptr [rcx+20],xmm2
       vsubss    xmm0,xmm1,xmm0
       vmulss    xmm0,xmm0,xmm3
       vmovss    dword ptr [rcx+24],xmm0
       vaddss    xmm0,xmm5,xmm4
       vmulss    xmm0,xmm0,xmm3
       vsubss    xmm0,xmm21,xmm0
       vmovss    dword ptr [rcx+28],xmm0
       mov       rax,rcx
       vzeroupper
       add       rsp,48
       ret
; Total bytes of code 288
```

```assembly
; System.Numerics.Bench.StressMatrix4X4WithQuaternion`1[[System.Single, System.Private.CoreLib]].Transform()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B0
       mov       rdx,1E11CC00C18
       mov       rbx,[rdx]
       mov       rdx,1E11CC00BE0
       mov       rsi,[rdx]
       mov       rdx,1E11CC00C20
       mov       rdi,[rdx]
       xor       ebp,ebp
       mov       r14d,186A0
M00_L00:
       vmovdqu32 zmm0,[rbx+rbp*4+10]
       vmovdqu32 [rsp+30],zmm0
       vmovups   xmm0,[rsi+rbp+10]
       vmovups   [rsp+20],xmm0
       lea       rdx,[rsp+30]
       lea       r8,[rsp+20]
       lea       rcx,[rsp+70]
       call      qword ptr [7FFDDA86F978]; Silk.NET.Maths.Matrix4X4.Transform[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Quaternion`1<Single>)
       vmovdqu32 zmm0,[rsp+70]
       vmovdqu32 [rdi+rbp*4+10],zmm0
       add       rbp,10
       dec       r14d
       jne       short M00_L00
       vzeroupper
       add       rsp,0B0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 163

; Silk.NET.Maths.Matrix4X4.Transform[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Quaternion`1<Single>)
       sub       rsp,18
       vmovaps   [rsp],xmm6
       vmovss    xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [r8+8]
       vmovss    xmm3,dword ptr [r8+0C]
       vaddss    xmm4,xmm0,xmm0
       vaddss    xmm5,xmm1,xmm1
       vaddss    xmm16,xmm2,xmm2
       vmulss    xmm17,xmm3,xmm4
       vmulss    xmm18,xmm3,xmm5
       vmulss    xmm3,xmm16,xmm3
       vmulss    xmm4,xmm0,xmm4
       vmulss    xmm19,xmm0,xmm5
       vmulss    xmm0,xmm16,xmm0
       vmulss    xmm5,xmm1,xmm5
       vmulss    xmm1,xmm16,xmm1
       vmulss    xmm2,xmm16,xmm2
       vmovss    xmm16,dword ptr [7FFDDA93D544]
       vsubss    xmm20,xmm16,xmm5
       vsubss    xmm20,xmm20,xmm2
       vsubss    xmm21,xmm19,xmm3
       vaddss    xmm22,xmm18,xmm0
       vaddss    xmm3,xmm19,xmm3
       vsubss    xmm4,xmm16,xmm4
       vsubss    xmm2,xmm4,xmm2
       vsubss    xmm16,xmm1,xmm17
       vsubss    xmm0,xmm0,xmm18
       vaddss    xmm1,xmm17,xmm1
       vsubss    xmm4,xmm4,xmm5
       vmovss    xmm5,dword ptr [rdx]
       vmulss    xmm17,xmm20,xmm5
       vmulss    xmm18,xmm3,xmm5
       vmulss    xmm5,xmm0,xmm5
       vmovss    xmm19,dword ptr [rdx+4]
       vmulss    xmm23,xmm21,xmm19
       vmulss    xmm24,xmm19,xmm2
       vmulss    xmm19,xmm19,xmm1
       vaddss    xmm17,xmm17,xmm23
       vaddss    xmm18,xmm18,xmm24
       vaddss    xmm5,xmm19,xmm5
       vmovss    xmm19,dword ptr [rdx+8]
       vmulss    xmm23,xmm22,xmm19
       vmulss    xmm24,xmm16,xmm19
       vmulss    xmm19,xmm19,xmm4
       vaddss    xmm17,xmm17,xmm23
       vaddss    xmm18,xmm18,xmm24
       vaddss    xmm5,xmm19,xmm5
       vmovss    xmm19,dword ptr [rdx+0C]
       vmovss    xmm23,dword ptr [rdx+10]
       vmulss    xmm24,xmm20,xmm23
       vmulss    xmm25,xmm23,xmm3
       vmulss    xmm23,xmm23,xmm0
       vmovss    xmm26,dword ptr [rdx+14]
       vmulss    xmm27,xmm21,xmm26
       vmulss    xmm28,xmm26,xmm2
       vmulss    xmm26,xmm26,xmm1
       vaddss    xmm24,xmm24,xmm27
       vaddss    xmm25,xmm25,xmm28
       vaddss    xmm23,xmm23,xmm26
       vmovss    xmm26,dword ptr [rdx+18]
       vmulss    xmm27,xmm22,xmm26
       vmulss    xmm28,xmm16,xmm26
       vmulss    xmm26,xmm26,xmm4
       vaddss    xmm24,xmm24,xmm27
       vaddss    xmm25,xmm25,xmm28
       vaddss    xmm23,xmm23,xmm26
       vmovss    xmm26,dword ptr [rdx+1C]
       vmovss    xmm27,dword ptr [rdx+20]
       vmulss    xmm28,xmm20,xmm27
       vmulss    xmm29,xmm27,xmm3
       vmulss    xmm27,xmm27,xmm0
       vmovss    xmm30,dword ptr [rdx+24]
       vmulss    xmm31,xmm21,xmm30
       vmulss    xmm6,xmm30,xmm2
       vmulss    xmm30,xmm30,xmm1
       vaddss    xmm28,xmm28,xmm31
       vaddss    xmm29,xmm29,xmm6
       vaddss    xmm27,xmm27,xmm30
       vmovss    xmm30,dword ptr [rdx+28]
       vmulss    xmm31,xmm22,xmm30
       vmulss    xmm6,xmm16,xmm30
       vmulss    xmm30,xmm30,xmm4
       vaddss    xmm28,xmm28,xmm31
       vaddss    xmm29,xmm29,xmm6
       vaddss    xmm27,xmm27,xmm30
       vmovss    xmm30,dword ptr [rdx+2C]
       vmovss    xmm31,dword ptr [rdx+30]
       vmulss    xmm20,xmm20,xmm31
       vmulss    xmm3,xmm31,xmm3
       vmulss    xmm0,xmm31,xmm0
       vmovss    xmm31,dword ptr [rdx+34]
       vmulss    xmm21,xmm21,xmm31
       vmulss    xmm2,xmm31,xmm2
       vmulss    xmm1,xmm31,xmm1
       vaddss    xmm20,xmm20,xmm21
       vaddss    xmm2,xmm3,xmm2
       vaddss    xmm0,xmm0,xmm1
       vmovss    xmm1,dword ptr [rdx+38]
       vmulss    xmm3,xmm22,xmm1
       vmulss    xmm16,xmm16,xmm1
       vmulss    xmm1,xmm4,xmm1
       vaddss    xmm3,xmm20,xmm3
       vaddss    xmm2,xmm16,xmm2
       vaddss    xmm0,xmm0,xmm1
       vmovss    xmm1,dword ptr [rdx+3C]
       vmovss    dword ptr [rcx],xmm17
       vmovss    dword ptr [rcx+4],xmm18
       vmovss    dword ptr [rcx+8],xmm5
       vmovss    dword ptr [rcx+0C],xmm19
       vmovss    dword ptr [rcx+10],xmm24
       vmovss    dword ptr [rcx+14],xmm25
       vmovss    dword ptr [rcx+18],xmm23
       vmovss    dword ptr [rcx+1C],xmm26
       vmovss    dword ptr [rcx+20],xmm28
       vmovss    dword ptr [rcx+24],xmm29
       vmovss    dword ptr [rcx+28],xmm27
       vmovss    dword ptr [rcx+2C],xmm30
       vmovss    dword ptr [rcx+30],xmm3
       vmovss    dword ptr [rcx+34],xmm2
       vmovss    dword ptr [rcx+38],xmm0
       vmovss    dword ptr [rcx+3C],xmm1
       mov       rax,rcx
       vmovaps   xmm6,[rsp]
       add       rsp,18
       ret
; Total bytes of code 737
```

```assembly
; System.Numerics.Bench.StressMatrix4X4WithQuaternion`1[[System.Single, System.Private.CoreLib]].Affine()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,358
       vmovaps   [rsp+340],xmm6
       vmovaps   [rsp+330],xmm7
       vmovaps   [rsp+320],xmm8
       vmovaps   [rsp+310],xmm9
       vmovaps   [rsp+300],xmm10
       vmovaps   [rsp+2F0],xmm11
       vmovaps   [rsp+2E0],xmm12
       vmovaps   [rsp+2D0],xmm13
       vmovaps   [rsp+2C0],xmm14
       vmovaps   [rsp+2B0],xmm15
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+1F0],zmm4
       mov       r8,2437EC00BF0
       mov       rbx,[r8]
       mov       rsi,243243C8530
       mov       r8,2437EC00BE0
       mov       rdi,[r8]
       mov       r8,2437EC00BF8
       mov       rbp,[r8]
       xor       r14d,r14d
M00_L00:
       lea       r15,[r14+r14*2]
       lea       r8,[rbx+r15*4+10]
       vmovss    xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [r8+8]
       vmovdqu32 zmm3,[rsi]
       vmovdqu32 [rsp+1F0],zmm3
       vmovss    dword ptr [rsp+1F0],xmm0
       vmovss    dword ptr [rsp+204],xmm1
       vmovss    dword ptr [rsp+218],xmm2
       mov       r8,r14
       shl       r8,4
       vmovups   xmm0,[rdi+r8+10]
       vmovups   [rsp+48],xmm0
       lea       r8,[rsp+48]
       lea       rdx,[rsp+1F0]
       lea       rcx,[rsp+270]
       call      qword ptr [7FFDDA85FBE8]; Silk.NET.Maths.Matrix4X4.Transform[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Quaternion`1<Single>)
       lea       rdx,[rbp+r15*4+10]
       vmovss    xmm6,dword ptr [rdx]
       vmovss    xmm7,dword ptr [rdx+4]
       vmovss    xmm8,dword ptr [rdx+8]
       vmovdqu32 zmm2,[rsi]
       vmovdqu32 [rsp+1B0],zmm2
       vmovdqu32 [rsp+230],zmm2
       vmovss    xmm2,dword ptr [rsp+270]
       vmovss    xmm0,dword ptr [rsp+274]
       vmovss    xmm1,dword ptr [rsp+278]
       vmovss    xmm3,dword ptr [rsp+27C]
       vmovaps   xmm4,xmm3
       vmovss    xmm5,dword ptr [rsp+280]
       vmovss    xmm16,dword ptr [rsp+284]
       vmovss    xmm17,dword ptr [rsp+288]
       vmovss    xmm18,dword ptr [rsp+28C]
       vmovaps   xmm19,xmm18
       vmovss    xmm20,dword ptr [rsp+290]
       vmovss    dword ptr [rsp+74],xmm20
       vmovss    xmm9,dword ptr [rsp+294]
       vmovss    dword ptr [rsp+70],xmm9
       vmovss    xmm10,dword ptr [rsp+298]
       vmovss    dword ptr [rsp+6C],xmm10
       vmovss    xmm11,dword ptr [rsp+29C]
       vmovss    dword ptr [rsp+68],xmm11
       vmovss    xmm12,dword ptr [rsp+2A0]
       vmovss    dword ptr [rsp+64],xmm12
       vmovss    xmm13,dword ptr [rsp+2A4]
       vmovss    dword ptr [rsp+60],xmm13
       vmovss    xmm14,dword ptr [rsp+2A8]
       vmovss    dword ptr [rsp+5C],xmm14
       vmovss    xmm15,dword ptr [rsp+2AC]
       vmovss    xmm21,dword ptr [rsp+1B0]
       vmovaps   xmm22,xmm21
       vmovss    xmm23,dword ptr [rsp+1B4]
       vmovaps   xmm24,xmm23
       vmovss    xmm25,dword ptr [rsp+1B8]
       vmovaps   xmm26,xmm25
       vmovss    xmm27,dword ptr [rsp+1BC]
       vmovaps   xmm28,xmm27
       vmulss    xmm22,xmm22,xmm2
       vmulss    xmm24,xmm24,xmm2
       vmulss    xmm26,xmm26,xmm2
       vmulss    xmm2,xmm28,xmm2
       vmovss    xmm28,dword ptr [rsp+1C0]
       vmovaps   xmm29,xmm28
       vmovss    xmm30,dword ptr [rsp+1C4]
       vmovaps   xmm31,xmm30
       vmovss    xmm14,dword ptr [rsp+1C8]
       vmovaps   xmm13,xmm14
       vmovss    xmm12,dword ptr [rsp+1CC]
       vmovaps   xmm11,xmm12
       vmulss    xmm29,xmm29,xmm0
       vmulss    xmm31,xmm31,xmm0
       vmulss    xmm13,xmm13,xmm0
       vmulss    xmm0,xmm11,xmm0
       vaddss    xmm22,xmm22,xmm29
       vaddss    xmm24,xmm24,xmm31
       vaddss    xmm26,xmm26,xmm13
       vaddss    xmm2,xmm2,xmm0
       vmovss    xmm0,dword ptr [rsp+1D0]
       vmovaps   xmm29,xmm0
       vmovss    xmm31,dword ptr [rsp+1D4]
       vmovaps   xmm11,xmm31
       vmovss    xmm13,dword ptr [rsp+1D8]
       vmovaps   xmm10,xmm13
       vmovss    xmm9,dword ptr [rsp+1DC]
       vmovaps   xmm20,xmm9
       vmulss    xmm29,xmm29,xmm1
       vmulss    xmm11,xmm11,xmm1
       vmulss    xmm10,xmm10,xmm1
       vmulss    xmm1,xmm20,xmm1
       vaddss    xmm20,xmm22,xmm29
       vaddss    xmm22,xmm24,xmm11
       vaddss    xmm24,xmm26,xmm10
       vaddss    xmm2,xmm2,xmm1
       vmulss    xmm1,xmm6,xmm4
       vmulss    xmm26,xmm7,xmm4
       vmulss    xmm4,xmm8,xmm4
       vaddss    xmm10,xmm20,xmm1
       vaddss    xmm11,xmm22,xmm26
       vaddss    xmm1,xmm24,xmm4
       vmovss    dword ptr [rsp+8C],xmm1
       vaddss    xmm2,xmm2,xmm3
       vmovss    dword ptr [rsp+88],xmm2
       vmulss    xmm2,xmm21,xmm5
       vmulss    xmm4,xmm23,xmm5
       vmulss    xmm20,xmm25,xmm5
       vmulss    xmm5,xmm27,xmm5
       vmulss    xmm21,xmm28,xmm16
       vmulss    xmm22,xmm30,xmm16
       vmulss    xmm23,xmm14,xmm16
       vmulss    xmm16,xmm12,xmm16
       vaddss    xmm2,xmm21,xmm2
       vaddss    xmm4,xmm22,xmm4
       vaddss    xmm20,xmm20,xmm23
       vaddss    xmm5,xmm16,xmm5
       vmulss    xmm0,xmm17,xmm0
       vmulss    xmm16,xmm31,xmm17
       vmulss    xmm21,xmm13,xmm17
       vmulss    xmm17,xmm9,xmm17
       vaddss    xmm2,xmm2,xmm0
       vaddss    xmm0,xmm16,xmm4
       vaddss    xmm4,xmm20,xmm21
       vaddss    xmm5,xmm17,xmm5
       vmulss    xmm16,xmm19,xmm6
       vmulss    xmm17,xmm19,xmm7
       vmulss    xmm19,xmm8,xmm19
       vaddss    xmm9,xmm16,xmm2
       vaddss    xmm12,xmm17,xmm0
       vaddss    xmm13,xmm19,xmm4
       vaddss    xmm14,xmm18,xmm5
       vmovups   xmm2,[rsp+1B0]
       vmovups   [rsp+38],xmm2
       lea       rdx,[rsp+38]
       lea       rcx,[rsp+1A0]
       vmovss    xmm2,dword ptr [rsp+74]
       call      qword ptr [7FFDDA8F4EA0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmovups   xmm2,[rsp+1C0]
       vmovups   [rsp+38],xmm2
       lea       rdx,[rsp+38]
       lea       rcx,[rsp+190]
       vmovss    xmm2,dword ptr [rsp+70]
       call      qword ptr [7FFDDA8F4EA0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+180]
       lea       rdx,[rsp+1A0]
       lea       r8,[rsp+190]
       call      qword ptr [7FFDDA8F4AF8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+1D0]
       vmovups   [rsp+38],xmm2
       lea       rdx,[rsp+38]
       lea       rcx,[rsp+170]
       vmovss    xmm2,dword ptr [rsp+6C]
       call      qword ptr [7FFDDA8F4EA0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+160]
       lea       rdx,[rsp+180]
       lea       r8,[rsp+170]
       call      qword ptr [7FFDDA8F4AF8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    dword ptr [rsp+260],xmm6
       vmovss    dword ptr [rsp+264],xmm7
       vmovss    dword ptr [rsp+268],xmm8
       mov       dword ptr [rsp+26C],3F800000
       vmovups   xmm2,[rsp+260]
       vmovups   [rsp+38],xmm2
       lea       rdx,[rsp+38]
       lea       rcx,[rsp+150]
       vmovss    xmm2,dword ptr [rsp+68]
       call      qword ptr [7FFDDA8F4EA0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+140]
       lea       rdx,[rsp+160]
       lea       r8,[rsp+150]
       call      qword ptr [7FFDDA8F4AF8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+230]
       vmovups   [rsp+38],xmm2
       lea       rdx,[rsp+38]
       lea       rcx,[rsp+130]
       vmovss    xmm2,dword ptr [rsp+64]
       call      qword ptr [7FFDDA8F4EA0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmovups   xmm2,[rsp+240]
       vmovups   [rsp+38],xmm2
       lea       rdx,[rsp+38]
       lea       rcx,[rsp+120]
       vmovss    xmm2,dword ptr [rsp+60]
       call      qword ptr [7FFDDA8F4EA0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+110]
       lea       rdx,[rsp+130]
       lea       r8,[rsp+120]
       call      qword ptr [7FFDDA8F4AF8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       lea       rcx,[rsp+100]
       lea       rdx,[rsp+250]
       vmovss    xmm2,dword ptr [rsp+5C]
       call      qword ptr [7FFDDA8F4EA0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+0F0]
       lea       rdx,[rsp+110]
       lea       r8,[rsp+100]
       call      qword ptr [7FFDDA8F4AF8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovaps   xmm0,xmm6
       vmovaps   xmm1,xmm15
       call      qword ptr [7FFDDA8F44B0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm6,xmm0
       vmovaps   xmm0,xmm7
       vmovaps   xmm1,xmm15
       call      qword ptr [7FFDDA8F44B0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm7,xmm0
       vmovaps   xmm0,xmm8
       vmovaps   xmm1,xmm15
       call      qword ptr [7FFDDA8F44B0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm8,xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+78],xmm0
       vmovss    xmm0,dword ptr [7FFDDA943F54]
       vmovaps   xmm1,xmm15
       call      qword ptr [7FFDDA8F44B0]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+20],xmm0
       lea       rcx,[rsp+78]
       vmovaps   xmm1,xmm6
       vmovaps   xmm2,xmm7
       vmovaps   xmm3,xmm8
       call      qword ptr [7FFDDA51DC20]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovups   xmm0,[rsp+78]
       vmovups   [rsp+0E0],xmm0
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+0A0],zmm0
       lea       rcx,[rsp+90]
       lea       rdx,[rsp+0F0]
       lea       r8,[rsp+0E0]
       call      qword ptr [7FFDDA8F4AF8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    dword ptr [rsp+38],xmm10
       vmovss    dword ptr [rsp+3C],xmm11
       vmovss    xmm6,dword ptr [rsp+8C]
       vmovss    dword ptr [rsp+40],xmm6
       vmovss    xmm6,dword ptr [rsp+88]
       vmovss    dword ptr [rsp+44],xmm6
       vmovss    dword ptr [rsp+28],xmm9
       vmovss    dword ptr [rsp+2C],xmm12
       vmovss    dword ptr [rsp+30],xmm13
       vmovss    dword ptr [rsp+34],xmm14
       lea       rdx,[rsp+90]
       mov       [rsp+20],rdx
       lea       rdx,[rsp+38]
       lea       r8,[rsp+28]
       lea       rcx,[rsp+0A0]
       lea       r9,[rsp+140]
       call      qword ptr [7FFDDA51DB78]; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       mov       rax,2437EC00C48
       mov       rax,[rax]
       mov       rcx,r14
       shl       rcx,6
       vmovdqu32 zmm0,[rsp+0A0]
       vmovdqu32 [rax+rcx+10],zmm0
       inc       r14d
       cmp       r14d,186A0
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+340]
       vmovaps   xmm7,[rsp+330]
       vmovaps   xmm8,[rsp+320]
       vmovaps   xmm9,[rsp+310]
       vmovaps   xmm10,[rsp+300]
       vmovaps   xmm11,[rsp+2F0]
       vmovaps   xmm12,[rsp+2E0]
       vmovaps   xmm13,[rsp+2D0]
       vmovaps   xmm14,[rsp+2C0]
       vmovaps   xmm15,[rsp+2B0]
       add       rsp,358
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
; Total bytes of code 1908

; Silk.NET.Maths.Matrix4X4.Transform[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Quaternion`1<Single>)
       sub       rsp,18
       vmovaps   [rsp],xmm6
       vmovss    xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [r8+8]
       vmovss    xmm3,dword ptr [r8+0C]
       vaddss    xmm4,xmm0,xmm0
       vaddss    xmm5,xmm1,xmm1
       vaddss    xmm16,xmm2,xmm2
       vmulss    xmm17,xmm3,xmm4
       vmulss    xmm18,xmm3,xmm5
       vmulss    xmm3,xmm16,xmm3
       vmulss    xmm4,xmm0,xmm4
       vmulss    xmm19,xmm0,xmm5
       vmulss    xmm0,xmm16,xmm0
       vmulss    xmm5,xmm1,xmm5
       vmulss    xmm1,xmm16,xmm1
       vmulss    xmm2,xmm16,xmm2
       vmovss    xmm16,dword ptr [7FFDDA93FA84]
       vsubss    xmm20,xmm16,xmm5
       vsubss    xmm20,xmm20,xmm2
       vsubss    xmm21,xmm19,xmm3
       vaddss    xmm22,xmm18,xmm0
       vaddss    xmm3,xmm19,xmm3
       vsubss    xmm4,xmm16,xmm4
       vsubss    xmm2,xmm4,xmm2
       vsubss    xmm16,xmm1,xmm17
       vsubss    xmm0,xmm0,xmm18
       vaddss    xmm1,xmm17,xmm1
       vsubss    xmm4,xmm4,xmm5
       vmovss    xmm5,dword ptr [rdx]
       vmulss    xmm17,xmm20,xmm5
       vmulss    xmm18,xmm3,xmm5
       vmulss    xmm5,xmm0,xmm5
       vmovss    xmm19,dword ptr [rdx+4]
       vmulss    xmm23,xmm21,xmm19
       vmulss    xmm24,xmm19,xmm2
       vmulss    xmm19,xmm19,xmm1
       vaddss    xmm17,xmm17,xmm23
       vaddss    xmm18,xmm18,xmm24
       vaddss    xmm5,xmm19,xmm5
       vmovss    xmm19,dword ptr [rdx+8]
       vmulss    xmm23,xmm22,xmm19
       vmulss    xmm24,xmm16,xmm19
       vmulss    xmm19,xmm19,xmm4
       vaddss    xmm17,xmm17,xmm23
       vaddss    xmm18,xmm18,xmm24
       vaddss    xmm5,xmm19,xmm5
       vmovss    xmm19,dword ptr [rdx+0C]
       vmovss    xmm23,dword ptr [rdx+10]
       vmulss    xmm24,xmm20,xmm23
       vmulss    xmm25,xmm23,xmm3
       vmulss    xmm23,xmm23,xmm0
       vmovss    xmm26,dword ptr [rdx+14]
       vmulss    xmm27,xmm21,xmm26
       vmulss    xmm28,xmm26,xmm2
       vmulss    xmm26,xmm26,xmm1
       vaddss    xmm24,xmm24,xmm27
       vaddss    xmm25,xmm25,xmm28
       vaddss    xmm23,xmm23,xmm26
       vmovss    xmm26,dword ptr [rdx+18]
       vmulss    xmm27,xmm22,xmm26
       vmulss    xmm28,xmm16,xmm26
       vmulss    xmm26,xmm26,xmm4
       vaddss    xmm24,xmm24,xmm27
       vaddss    xmm25,xmm25,xmm28
       vaddss    xmm23,xmm23,xmm26
       vmovss    xmm26,dword ptr [rdx+1C]
       vmovss    xmm27,dword ptr [rdx+20]
       vmulss    xmm28,xmm20,xmm27
       vmulss    xmm29,xmm27,xmm3
       vmulss    xmm27,xmm27,xmm0
       vmovss    xmm30,dword ptr [rdx+24]
       vmulss    xmm31,xmm21,xmm30
       vmulss    xmm6,xmm30,xmm2
       vmulss    xmm30,xmm30,xmm1
       vaddss    xmm28,xmm28,xmm31
       vaddss    xmm29,xmm29,xmm6
       vaddss    xmm27,xmm27,xmm30
       vmovss    xmm30,dword ptr [rdx+28]
       vmulss    xmm31,xmm22,xmm30
       vmulss    xmm6,xmm16,xmm30
       vmulss    xmm30,xmm30,xmm4
       vaddss    xmm28,xmm28,xmm31
       vaddss    xmm29,xmm29,xmm6
       vaddss    xmm27,xmm27,xmm30
       vmovss    xmm30,dword ptr [rdx+2C]
       vmovss    xmm31,dword ptr [rdx+30]
       vmulss    xmm20,xmm20,xmm31
       vmulss    xmm3,xmm31,xmm3
       vmulss    xmm0,xmm31,xmm0
       vmovss    xmm31,dword ptr [rdx+34]
       vmulss    xmm21,xmm21,xmm31
       vmulss    xmm2,xmm31,xmm2
       vmulss    xmm1,xmm31,xmm1
       vaddss    xmm20,xmm20,xmm21
       vaddss    xmm2,xmm3,xmm2
       vaddss    xmm0,xmm0,xmm1
       vmovss    xmm1,dword ptr [rdx+38]
       vmulss    xmm3,xmm22,xmm1
       vmulss    xmm16,xmm16,xmm1
       vmulss    xmm1,xmm4,xmm1
       vaddss    xmm3,xmm20,xmm3
       vaddss    xmm2,xmm16,xmm2
       vaddss    xmm0,xmm0,xmm1
       vmovss    xmm1,dword ptr [rdx+3C]
       vmovss    dword ptr [rcx],xmm17
       vmovss    dword ptr [rcx+4],xmm18
       vmovss    dword ptr [rcx+8],xmm5
       vmovss    dword ptr [rcx+0C],xmm19
       vmovss    dword ptr [rcx+10],xmm24
       vmovss    dword ptr [rcx+14],xmm25
       vmovss    dword ptr [rcx+18],xmm23
       vmovss    dword ptr [rcx+1C],xmm26
       vmovss    dword ptr [rcx+20],xmm28
       vmovss    dword ptr [rcx+24],xmm29
       vmovss    dword ptr [rcx+28],xmm27
       vmovss    dword ptr [rcx+2C],xmm30
       vmovss    dword ptr [rcx+30],xmm3
       vmovss    dword ptr [rcx+34],xmm2
       vmovss    dword ptr [rcx+38],xmm0
       vmovss    dword ptr [rcx+3C],xmm1
       mov       rax,rcx
       vmovaps   xmm6,[rsp]
       add       rsp,18
       ret
; Total bytes of code 737

; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmulss    xmm0,xmm2,dword ptr [rdx]
       vmulss    xmm1,xmm2,dword ptr [rdx+4]
       vmulss    xmm3,xmm2,dword ptr [rdx+8]
       vmulss    xmm2,xmm2,dword ptr [rdx+0C]
       vmovss    dword ptr [rcx],xmm0
       vmovss    dword ptr [rcx+4],xmm1
       vmovss    dword ptr [rcx+8],xmm3
       vmovss    dword ptr [rcx+0C],xmm2
       mov       rax,rcx
       ret
; Total bytes of code 42

; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    xmm0,dword ptr [rdx]
       vaddss    xmm0,xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [rdx+4]
       vaddss    xmm1,xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [rdx+8]
       vaddss    xmm2,xmm2,dword ptr [r8+8]
       vmovss    xmm3,dword ptr [rdx+0C]
       vaddss    xmm3,xmm3,dword ptr [r8+0C]
       vmovss    dword ptr [rcx],xmm0
       vmovss    dword ptr [rcx+4],xmm1
       vmovss    dword ptr [rcx+8],xmm2
       vmovss    dword ptr [rcx+0C],xmm3
       mov       rax,rcx
       ret
; Total bytes of code 65

; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmulss    xmm0,xmm0,xmm1
       ret
; Total bytes of code 5

; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovss    dword ptr [rcx],xmm1
       vmovss    dword ptr [rcx+4],xmm2
       vmovss    dword ptr [rcx+8],xmm3
       vmovss    xmm0,dword ptr [rsp+28]
       vmovss    dword ptr [rcx+0C],xmm0
       ret
; Total bytes of code 26

; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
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
