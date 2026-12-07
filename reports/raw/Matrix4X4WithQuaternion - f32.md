## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean       | Error   | StdDev  | Code Size |
|------------ |-----------:|--------:|--------:|----------:|
| Add         |   481.8 μs | 0.84 μs | 0.75 μs |     649 B |
| Subtract    |   481.5 μs | 0.72 μs | 0.64 μs |     649 B |
| Multiply    | 4,523.5 μs | 4.77 μs | 3.98 μs |   2,068 B |
| Transpose   |   296.9 μs | 0.61 μs | 0.51 μs |     274 B |
| Determinant |   345.5 μs | 1.41 μs | 1.10 μs |     438 B |
| Invert      | 1,476.4 μs | 2.96 μs | 2.77 μs |   1,645 B |
| Rotation    | 1,158.8 μs | 5.16 μs | 4.83 μs |     409 B |
| Transform   |   927.3 μs | 3.25 μs | 3.04 μs |     911 B |
| Affine      | 4,994.3 μs | 9.31 μs | 8.25 μs |   2,861 B |

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Add()
       sub       rsp,0C8
       vmovaps   [rsp+0B0],xmm6
       vmovaps   [rsp+0A0],xmm7
       vmovaps   [rsp+90],xmm8
       vmovaps   [rsp+80],xmm9
       vmovaps   [rsp+70],xmm10
       vmovaps   [rsp+60],xmm11
       vmovaps   [rsp+50],xmm12
       vmovaps   [rsp+40],xmm13
       vmovaps   [rsp+30],xmm14
       vmovaps   [rsp+20],xmm15
       xor       eax,eax
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       mov       r10,r8
       mov       r9d,[r10+8]
       cmp       eax,r9d
       jae       near ptr M00_L01
       mov       r11,rax
       shl       r11,6
       lea       r10,[r10+r11+10]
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
       lea       r10d,[rax+1]
       cmp       r10d,r9d
       jae       near ptr M00_L01
       mov       r9d,r10d
       shl       r9,6
       lea       r8,[r8+r9+10]
       vmovss    xmm26,dword ptr [r8]
       vmovss    xmm27,dword ptr [r8+4]
       vmovss    xmm28,dword ptr [r8+8]
       vmovss    xmm29,dword ptr [r8+0C]
       vmovss    xmm30,dword ptr [r8+10]
       vmovss    xmm31,dword ptr [r8+14]
       vmovss    xmm6,dword ptr [r8+18]
       vmovss    xmm7,dword ptr [r8+1C]
       vmovss    xmm8,dword ptr [r8+20]
       vmovss    xmm9,dword ptr [r8+24]
       vmovss    xmm10,dword ptr [r8+28]
       vmovss    xmm11,dword ptr [r8+2C]
       vmovss    xmm12,dword ptr [r8+30]
       vmovss    xmm13,dword ptr [r8+34]
       vmovss    xmm14,dword ptr [r8+38]
       vmovss    xmm15,dword ptr [r8+3C]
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
       cmp       eax,[rdx+8]
       jae       near ptr M00_L01
       lea       rax,[rdx+r11+10]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       vmovss    dword ptr [rax+8],xmm2
       vmovss    dword ptr [rax+0C],xmm3
       vmovss    dword ptr [rax+10],xmm4
       vmovss    dword ptr [rax+14],xmm5
       vmovss    dword ptr [rax+18],xmm16
       vmovss    dword ptr [rax+1C],xmm17
       vmovss    dword ptr [rax+20],xmm18
       vmovss    dword ptr [rax+24],xmm19
       vmovss    dword ptr [rax+28],xmm20
       vmovss    dword ptr [rax+2C],xmm21
       vmovss    dword ptr [rax+30],xmm22
       vmovss    dword ptr [rax+34],xmm23
       vmovss    dword ptr [rax+38],xmm24
       vmovss    dword ptr [rax+3C],xmm25
       mov       eax,r10d
       cmp       eax,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+0B0]
       vmovaps   xmm7,[rsp+0A0]
       vmovaps   xmm8,[rsp+90]
       vmovaps   xmm9,[rsp+80]
       vmovaps   xmm10,[rsp+70]
       vmovaps   xmm11,[rsp+60]
       vmovaps   xmm12,[rsp+50]
       vmovaps   xmm13,[rsp+40]
       vmovaps   xmm14,[rsp+30]
       vmovaps   xmm15,[rsp+20]
       add       rsp,0C8
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 649
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Subtract()
       sub       rsp,0C8
       vmovaps   [rsp+0B0],xmm6
       vmovaps   [rsp+0A0],xmm7
       vmovaps   [rsp+90],xmm8
       vmovaps   [rsp+80],xmm9
       vmovaps   [rsp+70],xmm10
       vmovaps   [rsp+60],xmm11
       vmovaps   [rsp+50],xmm12
       vmovaps   [rsp+40],xmm13
       vmovaps   [rsp+30],xmm14
       vmovaps   [rsp+20],xmm15
       xor       eax,eax
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       mov       r10,r8
       mov       r9d,[r10+8]
       cmp       eax,r9d
       jae       near ptr M00_L01
       mov       r11,rax
       shl       r11,6
       lea       r10,[r10+r11+10]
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
       lea       r10d,[rax+1]
       cmp       r10d,r9d
       jae       near ptr M00_L01
       mov       r9d,r10d
       shl       r9,6
       lea       r8,[r8+r9+10]
       vmovss    xmm26,dword ptr [r8]
       vmovss    xmm27,dword ptr [r8+4]
       vmovss    xmm28,dword ptr [r8+8]
       vmovss    xmm29,dword ptr [r8+0C]
       vmovss    xmm30,dword ptr [r8+10]
       vmovss    xmm31,dword ptr [r8+14]
       vmovss    xmm6,dword ptr [r8+18]
       vmovss    xmm7,dword ptr [r8+1C]
       vmovss    xmm8,dword ptr [r8+20]
       vmovss    xmm9,dword ptr [r8+24]
       vmovss    xmm10,dword ptr [r8+28]
       vmovss    xmm11,dword ptr [r8+2C]
       vmovss    xmm12,dword ptr [r8+30]
       vmovss    xmm13,dword ptr [r8+34]
       vmovss    xmm14,dword ptr [r8+38]
       vmovss    xmm15,dword ptr [r8+3C]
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
       cmp       eax,[rdx+8]
       jae       near ptr M00_L01
       lea       rax,[rdx+r11+10]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       vmovss    dword ptr [rax+8],xmm2
       vmovss    dword ptr [rax+0C],xmm3
       vmovss    dword ptr [rax+10],xmm4
       vmovss    dword ptr [rax+14],xmm5
       vmovss    dword ptr [rax+18],xmm16
       vmovss    dword ptr [rax+1C],xmm17
       vmovss    dword ptr [rax+20],xmm18
       vmovss    dword ptr [rax+24],xmm19
       vmovss    dword ptr [rax+28],xmm20
       vmovss    dword ptr [rax+2C],xmm21
       vmovss    dword ptr [rax+30],xmm22
       vmovss    dword ptr [rax+34],xmm23
       vmovss    dword ptr [rax+38],xmm24
       vmovss    dword ptr [rax+3C],xmm25
       mov       eax,r10d
       cmp       eax,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+0B0]
       vmovaps   xmm7,[rsp+0A0]
       vmovaps   xmm8,[rsp+90]
       vmovaps   xmm9,[rsp+80]
       vmovaps   xmm10,[rsp+70]
       vmovaps   xmm11,[rsp+60]
       vmovaps   xmm12,[rsp+50]
       vmovaps   xmm13,[rsp+40]
       vmovaps   xmm14,[rsp+30]
       vmovaps   xmm15,[rsp+20]
       add       rsp,0C8
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 649
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Multiply()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,2C0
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
       mov       rbx,rcx
       xor       esi,esi
M00_L00:
       mov       rdi,[rbx+10]
       mov       rdx,[rbx+8]
       mov       r8,rdx
       mov       ecx,[r8+8]
       cmp       esi,ecx
       jae       near ptr M00_L01
       mov       rbp,rsi
       shl       rbp,6
       lea       r8,[r8+rbp+10]
       vmovss    xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [r8+8]
       vmovss    xmm3,dword ptr [r8+0C]
       vmovss    xmm4,dword ptr [r8+10]
       vmovss    xmm5,dword ptr [r8+14]
       vmovss    xmm16,dword ptr [r8+18]
       vmovss    xmm6,dword ptr [r8+1C]
       vmovss    xmm7,dword ptr [r8+20]
       vmovss    xmm8,dword ptr [r8+24]
       vmovss    dword ptr [rsp+74],xmm8
       vmovss    xmm9,dword ptr [r8+28]
       vmovss    dword ptr [rsp+70],xmm9
       vmovss    xmm10,dword ptr [r8+2C]
       vmovss    dword ptr [rsp+6C],xmm10
       vmovss    xmm11,dword ptr [r8+30]
       vmovss    dword ptr [rsp+68],xmm11
       vmovss    xmm12,dword ptr [r8+34]
       vmovss    dword ptr [rsp+64],xmm12
       vmovss    xmm13,dword ptr [r8+38]
       vmovss    dword ptr [rsp+60],xmm13
       vmovss    xmm14,dword ptr [r8+3C]
       lea       r14d,[rsi+1]
       cmp       r14d,ecx
       jae       near ptr M00_L01
       mov       r8d,r14d
       shl       r8,6
       lea       rdx,[rdx+r8+10]
       vmovss    xmm15,dword ptr [rdx+30]
       vmovss    xmm17,dword ptr [rdx+34]
       vmovss    dword ptr [rsp+5C],xmm17
       vmovss    xmm18,dword ptr [rdx+38]
       vmovss    dword ptr [rsp+58],xmm18
       vmovss    xmm19,dword ptr [rdx+3C]
       vmovss    dword ptr [rsp+54],xmm19
       vmovdqu32 zmm20,[rdx]
       vmovdqu32 [rsp+1E0],zmm20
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
       vmovss    xmm27,dword ptr [rsp+1F0]
       vmovaps   xmm28,xmm27
       vmovss    xmm29,dword ptr [rsp+1F4]
       vmovaps   xmm30,xmm29
       vmovss    xmm31,dword ptr [rsp+1F8]
       vmovaps   xmm13,xmm31
       vmovss    xmm12,dword ptr [rsp+1FC]
       vmovaps   xmm11,xmm12
       vmulss    xmm28,xmm28,xmm1
       vmulss    xmm30,xmm30,xmm1
       vmulss    xmm13,xmm13,xmm1
       vmulss    xmm1,xmm11,xmm1
       vaddss    xmm21,xmm21,xmm28
       vaddss    xmm23,xmm23,xmm30
       vaddss    xmm25,xmm25,xmm13
       vaddss    xmm0,xmm0,xmm1
       vmovss    xmm1,dword ptr [rsp+200]
       vmovaps   xmm28,xmm1
       vmovss    xmm30,dword ptr [rsp+204]
       vmovaps   xmm11,xmm30
       vmovss    xmm13,dword ptr [rsp+208]
       vmovaps   xmm10,xmm13
       vmovss    xmm9,dword ptr [rsp+20C]
       vmovaps   xmm8,xmm9
       vmulss    xmm28,xmm28,xmm2
       vmulss    xmm11,xmm11,xmm2
       vmulss    xmm10,xmm10,xmm2
       vmulss    xmm2,xmm8,xmm2
       vaddss    xmm21,xmm21,xmm28
       vaddss    xmm23,xmm23,xmm11
       vaddss    xmm25,xmm25,xmm10
       vaddss    xmm0,xmm0,xmm2
       vmulss    xmm2,xmm15,xmm3
       vmulss    xmm28,xmm17,xmm3
       vmulss    xmm8,xmm18,xmm3
       vmulss    xmm3,xmm19,xmm3
       vaddss    xmm10,xmm21,xmm2
       vaddss    xmm11,xmm23,xmm28
       vaddss    xmm8,xmm25,xmm8
       vaddss    xmm0,xmm0,xmm3
       vmovss    dword ptr [rsp+9C],xmm0
       vmulss    xmm2,xmm20,xmm4
       vmulss    xmm3,xmm22,xmm4
       vmulss    xmm20,xmm24,xmm4
       vmulss    xmm4,xmm26,xmm4
       vmulss    xmm21,xmm27,xmm5
       vmulss    xmm22,xmm29,xmm5
       vmulss    xmm23,xmm31,xmm5
       vmulss    xmm5,xmm12,xmm5
       vaddss    xmm2,xmm21,xmm2
       vaddss    xmm3,xmm22,xmm3
       vaddss    xmm20,xmm20,xmm23
       vaddss    xmm4,xmm4,xmm5
       vmulss    xmm1,xmm16,xmm1
       vmulss    xmm5,xmm30,xmm16
       vmulss    xmm21,xmm13,xmm16
       vmulss    xmm16,xmm9,xmm16
       vmovss    dword ptr [rsp+40],xmm2
       vmovss    dword ptr [rsp+44],xmm3
       vmovss    dword ptr [rsp+48],xmm20
       vmovss    dword ptr [rsp+4C],xmm4
       vmovss    dword ptr [rsp+30],xmm1
       vmovss    dword ptr [rsp+34],xmm5
       vmovss    dword ptr [rsp+38],xmm21
       vmovss    dword ptr [rsp+3C],xmm16
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       lea       rcx,[rsp+1D0]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm6
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm9,xmm0
       vmovss    xmm0,dword ptr [rsp+5C]
       vmovaps   xmm1,xmm6
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm12,xmm0
       vmovss    xmm0,dword ptr [rsp+58]
       vmovaps   xmm1,xmm6
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm13,xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+88],xmm0
       vmovss    xmm0,dword ptr [rsp+54]
       vmovaps   xmm1,xmm6
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+20],xmm0
       lea       rcx,[rsp+88]
       vmovaps   xmm1,xmm9
       vmovaps   xmm2,xmm12
       vmovaps   xmm3,xmm13
       call      qword ptr [7FF7D56CF9D8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovups   xmm0,[rsp+88]
       vmovups   [rsp+40],xmm0
       lea       r8,[rsp+40]
       lea       rdx,[rsp+1D0]
       lea       rcx,[rsp+1C0]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+1E0]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+1B0]
       vmovaps   xmm2,xmm7
       call      qword ptr [7FF7D56CF9F0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmovups   xmm2,[rsp+1F0]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+1A0]
       vmovss    xmm2,dword ptr [rsp+74]
       call      qword ptr [7FF7D56CF9F0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+190]
       lea       rdx,[rsp+1B0]
       lea       r8,[rsp+1A0]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+200]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+180]
       vmovss    xmm2,dword ptr [rsp+70]
       call      qword ptr [7FF7D56CF9F0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+170]
       lea       rdx,[rsp+190]
       lea       r8,[rsp+180]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    dword ptr [rsp+210],xmm15
       vmovss    xmm6,dword ptr [rsp+5C]
       vmovss    dword ptr [rsp+214],xmm6
       vmovss    xmm7,dword ptr [rsp+58]
       vmovss    dword ptr [rsp+218],xmm7
       vmovss    xmm9,dword ptr [rsp+54]
       vmovss    dword ptr [rsp+21C],xmm9
       vmovups   xmm2,[rsp+210]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+160]
       vmovss    xmm2,dword ptr [rsp+6C]
       call      qword ptr [7FF7D56CF9F0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+150]
       lea       rdx,[rsp+170]
       lea       r8,[rsp+160]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+1E0]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+140]
       vmovss    xmm2,dword ptr [rsp+68]
       call      qword ptr [7FF7D56CF9F0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmovups   xmm2,[rsp+1F0]
       vmovups   [rsp+40],xmm2
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+130]
       vmovss    xmm2,dword ptr [rsp+64]
       call      qword ptr [7FF7D56CF9F0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+120]
       lea       rdx,[rsp+140]
       lea       r8,[rsp+130]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       lea       rcx,[rsp+110]
       lea       rdx,[rsp+200]
       vmovss    xmm2,dword ptr [rsp+60]
       call      qword ptr [7FF7D56CF9F0]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+100]
       lea       rdx,[rsp+120]
       lea       r8,[rsp+110]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm14
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm12,xmm0
       vmovaps   xmm0,xmm6
       vmovaps   xmm1,xmm14
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm6,xmm0
       vmovaps   xmm0,xmm7
       vmovaps   xmm1,xmm14
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm7,xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+78],xmm0
       vmovaps   xmm0,xmm9
       vmovaps   xmm1,xmm14
       call      qword ptr [7FF7D56CF678]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+20],xmm0
       lea       rcx,[rsp+78]
       vmovaps   xmm1,xmm12
       vmovaps   xmm2,xmm6
       vmovaps   xmm3,xmm7
       call      qword ptr [7FF7D56CF9D8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovups   xmm0,[rsp+78]
       vmovups   [rsp+0F0],xmm0
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+0B0],zmm0
       lea       rcx,[rsp+0A0]
       lea       rdx,[rsp+100]
       lea       r8,[rsp+0F0]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    dword ptr [rsp+40],xmm10
       vmovss    dword ptr [rsp+44],xmm11
       vmovss    dword ptr [rsp+48],xmm8
       vmovss    xmm6,dword ptr [rsp+9C]
       vmovss    dword ptr [rsp+4C],xmm6
       lea       rdx,[rsp+0A0]
       mov       [rsp+20],rdx
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+0B0]
       lea       r8,[rsp+1C0]
       lea       r9,[rsp+150]
       call      qword ptr [7FF7D56CF660]; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]]..ctor(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       cmp       esi,[rdi+8]
       jae       near ptr M00_L01
       vmovdqu32 zmm0,[rsp+0B0]
       vmovdqu32 [rdi+rbp+10],zmm0
       mov       esi,r14d
       cmp       esi,1869F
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
       add       rsp,2C0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 1887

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
       sub       rsp,28
       xor       eax,eax
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       mov       r10,rax
       shl       r10,6
       lea       r8,[r8+r10+10]
       vmovss    xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [r8+8]
       vmovss    xmm3,dword ptr [r8+0C]
       vmovss    xmm4,dword ptr [r8+10]
       vmovss    xmm5,dword ptr [r8+14]
       vmovss    xmm16,dword ptr [r8+18]
       vmovss    xmm17,dword ptr [r8+1C]
       vmovss    xmm18,dword ptr [r8+20]
       vmovss    xmm19,dword ptr [r8+24]
       vmovss    xmm20,dword ptr [r8+28]
       vmovss    xmm21,dword ptr [r8+2C]
       vmovss    xmm22,dword ptr [r8+30]
       vmovss    xmm23,dword ptr [r8+34]
       vmovss    xmm24,dword ptr [r8+38]
       vmovss    xmm25,dword ptr [r8+3C]
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rdx,[rdx+r10+10]
       vmovss    dword ptr [rdx],xmm0
       vmovss    dword ptr [rdx+4],xmm4
       vmovss    dword ptr [rdx+8],xmm18
       vmovss    dword ptr [rdx+0C],xmm22
       vmovss    dword ptr [rdx+10],xmm1
       vmovss    dword ptr [rdx+14],xmm5
       vmovss    dword ptr [rdx+18],xmm19
       vmovss    dword ptr [rdx+1C],xmm23
       vmovss    dword ptr [rdx+20],xmm2
       vmovss    dword ptr [rdx+24],xmm16
       vmovss    dword ptr [rdx+28],xmm20
       vmovss    dword ptr [rdx+2C],xmm24
       vmovss    dword ptr [rdx+30],xmm3
       vmovss    dword ptr [rdx+34],xmm17
       vmovss    dword ptr [rdx+38],xmm21
       vmovss    dword ptr [rdx+3C],xmm25
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 274
```

```assembly
; System.Numerics.Bench.StressMatrix4X4I`1[[System.Single, System.Private.CoreLib]].Determinant()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,21E2F400C20
       mov       rsi,[rcx]
       xor       edi,edi
M00_L00:
       mov       rcx,[rbx+8]
       cmp       edi,[rcx+8]
       jae       short M00_L01
       mov       rax,rdi
       shl       rax,6
       lea       rcx,[rcx+rax+10]
       call      qword ptr [7FF7D56CF4F8]; Silk.NET.Maths.Matrix4X4`1[[System.Single, System.Private.CoreLib]].GetDeterminant()
       vmovss    dword ptr [rsi+rdi*4+10],xmm0
       inc       edi
       cmp       edi,186A0
       jl        short M00_L00
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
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
       push      rsi
       push      rbx
       sub       rsp,68
       mov       rbx,rcx
       xor       esi,esi
M00_L00:
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       short M00_L01
       mov       rdx,rsi
       shl       rdx,6
       vmovdqu32 zmm0,[rcx+rdx+10]
       vmovdqu32 [rsp+28],zmm0
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       short M00_L01
       lea       rdx,[rcx+rdx+10]
       lea       rcx,[rsp+28]
       call      qword ptr [7FFEA6DAEDC0]; Silk.NET.Maths.Matrix4X4.<Invert>g__SoftwareFallback|34_0[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Matrix4X4`1<Single> ByRef)
       inc       esi
       cmp       esi,186A0
       jl        short M00_L00
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 100

; Silk.NET.Maths.Matrix4X4.<Invert>g__SoftwareFallback|34_0[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Matrix4X4`1<Single> ByRef)
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       vmovaps   [rsp+20],xmm9
       vmovaps   [rsp+10],xmm10
       vmovaps   [rsp],xmm11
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
       vxorps    xmm7,xmm7,[7FFEA6E870B0]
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
       vxorps    xmm9,xmm9,[7FFEA6E870B0]
       vmulss    xmm10,xmm0,xmm6
       vmulss    xmm11,xmm1,xmm7
       vaddss    xmm10,xmm11,xmm10
       vmulss    xmm11,xmm8,xmm2
       vaddss    xmm10,xmm11,xmm10
       vmulss    xmm11,xmm9,xmm3
       vaddss    xmm10,xmm11,xmm10
       vmovd     eax,xmm10
       and       eax,7FFFFFFF
       vmovd     xmm11,eax
       vucomiss  xmm11,dword ptr [7FFEA6E870C0]
       jae       short M01_L00
       vbroadcastss zmm1,dword ptr [7FFEA6E870C4]
       vmovups   [rdx],zmm1
       xor       eax,eax
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       vmovaps   xmm9,[rsp+20]
       vmovaps   xmm10,[rsp+10]
       vmovaps   xmm11,[rsp]
       add       rsp,68
       ret
M01_L00:
       vmovss    xmm11,dword ptr [7FFEA6E870C8]
       vdivss    xmm10,xmm11,xmm10
       vxorps    ymm11,ymm11,ymm11
       vmovdqu32 [rdx],zmm11
       vmulss    xmm6,xmm10,xmm6
       vmovss    dword ptr [rdx],xmm6
       vmulss    xmm6,xmm10,xmm7
       vmovss    dword ptr [rdx+10],xmm6
       vmulss    xmm6,xmm8,xmm10
       vmovss    dword ptr [rdx+20],xmm6
       vmulss    xmm6,xmm9,xmm10
       vmovss    dword ptr [rdx+30],xmm6
       vmulss    xmm6,xmm26,xmm1
       vmulss    xmm7,xmm27,xmm2
       vsubss    xmm6,xmm6,xmm7
       vmulss    xmm7,xmm28,xmm3
       vaddss    xmm6,xmm7,xmm6
       vmulss    xmm6,xmm10,xmm6
       vxorps    xmm6,xmm6,[7FFEA6E870B0]
       vmovss    dword ptr [rdx+4],xmm6
       vmulss    xmm26,xmm26,xmm0
       vmulss    xmm6,xmm29,xmm2
       vsubss    xmm26,xmm26,xmm6
       vmulss    xmm6,xmm30,xmm3
       vaddss    xmm26,xmm26,xmm6
       vmulss    xmm26,xmm26,xmm10
       vmovss    dword ptr [rdx+14],xmm26
       vmulss    xmm26,xmm27,xmm0
       vmulss    xmm27,xmm29,xmm1
       vsubss    xmm26,xmm26,xmm27
       vmulss    xmm27,xmm31,xmm3
       vaddss    xmm26,xmm27,xmm26
       vmulss    xmm26,xmm26,xmm10
       vxorps    xmm26,xmm26,[7FFEA6E870B0]
       vmovss    dword ptr [rdx+24],xmm26
       vmulss    xmm26,xmm28,xmm0
       vmulss    xmm27,xmm30,xmm1
       vsubss    xmm26,xmm26,xmm27
       vmulss    xmm27,xmm31,xmm2
       vaddss    xmm26,xmm27,xmm26
       vmulss    xmm26,xmm26,xmm10
       vmovss    dword ptr [rdx+34],xmm26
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
       vmulss    xmm23,xmm26,xmm1
       vmulss    xmm29,xmm27,xmm2
       vsubss    xmm23,xmm23,xmm29
       vmulss    xmm29,xmm28,xmm3
       vaddss    xmm23,xmm29,xmm23
       vmulss    xmm23,xmm23,xmm10
       vmovss    dword ptr [rdx+8],xmm23
       vmulss    xmm23,xmm26,xmm0
       vmulss    xmm26,xmm25,xmm2
       vsubss    xmm23,xmm23,xmm26
       vmulss    xmm26,xmm24,xmm3
       vaddss    xmm23,xmm26,xmm23
       vmulss    xmm23,xmm23,xmm10
       vxorps    xmm23,xmm23,[7FFEA6E870B0]
       vmovss    dword ptr [rdx+18],xmm23
       vmulss    xmm23,xmm27,xmm0
       vmulss    xmm25,xmm25,xmm1
       vsubss    xmm23,xmm23,xmm25
       vmulss    xmm25,xmm22,xmm3
       vaddss    xmm23,xmm25,xmm23
       vmulss    xmm23,xmm23,xmm10
       vmovss    dword ptr [rdx+28],xmm23
       vmulss    xmm23,xmm28,xmm0
       vmulss    xmm24,xmm24,xmm1
       vsubss    xmm23,xmm23,xmm24
       vmulss    xmm22,xmm22,xmm2
       vaddss    xmm22,xmm22,xmm23
       vmulss    xmm22,xmm22,xmm10
       vxorps    xmm22,xmm22,[7FFEA6E870B0]
       vmovss    dword ptr [rdx+38],xmm22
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
       vmulss    xmm5,xmm22,xmm1
       vmulss    xmm18,xmm23,xmm2
       vsubss    xmm5,xmm5,xmm18
       vmulss    xmm18,xmm24,xmm3
       vaddss    xmm5,xmm18,xmm5
       vmulss    xmm5,xmm10,xmm5
       vxorps    xmm5,xmm5,[7FFEA6E870B0]
       vmovss    dword ptr [rdx+0C],xmm5
       vmulss    xmm5,xmm22,xmm0
       vmulss    xmm18,xmm17,xmm2
       vsubss    xmm5,xmm5,xmm18
       vmulss    xmm18,xmm16,xmm3
       vaddss    xmm5,xmm18,xmm5
       vmulss    xmm5,xmm10,xmm5
       vmovss    dword ptr [rdx+1C],xmm5
       vmulss    xmm5,xmm23,xmm0
       vmulss    xmm17,xmm17,xmm1
       vsubss    xmm5,xmm5,xmm17
       vmulss    xmm3,xmm3,xmm4
       vaddss    xmm3,xmm3,xmm5
       vmulss    xmm3,xmm10,xmm3
       vxorps    xmm3,xmm3,[7FFEA6E870B0]
       vmovss    dword ptr [rdx+2C],xmm3
       vmulss    xmm0,xmm24,xmm0
       vmulss    xmm1,xmm16,xmm1
       vsubss    xmm0,xmm0,xmm1
       vmulss    xmm1,xmm2,xmm4
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm0,xmm10,xmm0
       vmovss    dword ptr [rdx+3C],xmm0
       mov       eax,1
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       vmovaps   xmm9,[rsp+20]
       vmovaps   xmm10,[rsp+10]
       vmovaps   xmm11,[rsp]
       add       rsp,68
       ret
; Total bytes of code 1345
```

```assembly
; System.Numerics.Bench.StressMatrix4X4WithQuaternion`1[[System.Single, System.Private.CoreLib]].Rotation()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       mov       rbx,rcx
       xor       esi,esi
M00_L00:
       mov       rdi,[rbx+10]
       mov       rdx,[rbx+28]
       cmp       esi,[rdx+8]
       jae       short 0000000000005D73
       mov       rcx,rsi
       shl       rcx,4
       vmovups   xmm0,[rdx+rcx+10]
       vmovups   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+30]
       call      qword ptr [5608]; Silk.NET.Maths.Matrix4X4.CreateFromQuaternion[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Quaternion`1<Single>)
       cmp       esi,[rdi+8]
       jae       short 0000000000005D73
       mov       rax,rsi
       shl       rax,6
       vmovdqu32 zmm0,[rsp+30]
       vmovdqu32 [rdi+rax+10],zmm0
       inc       esi
       cmp       esi,186A0
       jl        short 0000000000005D0C
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      0000000000001620
       int       3
; Total bytes of code 121

; Silk.NET.Maths.Matrix4X4.CreateFromQuaternion[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Quaternion`1<Single>)
       sub       rsp,48
       vmovss    xmm0,dword ptr [rdx]
       vmovss    xmm1,dword ptr [rdx+4]
       vmovss    xmm2,dword ptr [rdx+8]
       vmovss    xmm3,dword ptr [rdx+0C]
       mov       rax,147A42E3450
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
       vmovss    xmm3,dword ptr [2940]
       vmulss    xmm2,xmm2,xmm3
       vmovss    xmm21,dword ptr [2944]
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
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       mov       rbx,rcx
       xor       esi,esi
M00_L00:
       mov       rdi,[rbx+10]
       mov       rdx,[rbx+8]
       cmp       esi,[rdx+8]
       jae       near ptr 0000000000005F68
       mov       rbp,rsi
       shl       rbp,6
       vmovdqu32 zmm0,[rdx+rbp+10]
       vmovdqu32 [rsp+38],zmm0
       mov       rdx,[rbx+28]
       cmp       esi,[rdx+8]
       jae       short 0000000000005F68
       mov       r8,rsi
       shl       r8,4
       vmovups   xmm0,[rdx+r8+10]
       vmovups   [rsp+28],xmm0
       lea       rdx,[rsp+38]
       lea       r8,[rsp+28]
       lea       rcx,[rsp+78]
       call      qword ptr [54A0]; Silk.NET.Maths.Matrix4X4.Transform[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Quaternion`1<Single>)
       cmp       esi,[rdi+8]
       jae       short 0000000000005F68
       vmovdqu32 zmm0,[rsp+78]
       vmovdqu32 [rdi+rbp+10],zmm0
       inc       esi
       cmp       esi,186A0
       jl        near ptr 0000000000005ED0
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      0000000000001620
       int       3
; Total bytes of code 174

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
       vmovss    xmm16,dword ptr [2E54]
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
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,318
       vmovaps   [rsp+300],xmm6
       vmovaps   [rsp+2F0],xmm7
       vmovaps   [rsp+2E0],xmm8
       vmovaps   [rsp+2D0],xmm9
       vmovaps   [rsp+2C0],xmm10
       vmovaps   [rsp+2B0],xmm11
       vmovaps   [rsp+2A0],xmm12
       vmovaps   [rsp+290],xmm13
       vmovaps   [rsp+280],xmm14
       vmovaps   [rsp+270],xmm15
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+1B0],zmm4
       mov       rbx,rcx
       xor       esi,esi
M00_L00:
       mov       rdi,[rbx+10]
       mov       r8,[rbx+18]
       cmp       esi,[r8+8]
       jae       near ptr 0000000000008F9C
       lea       rbp,[rsi+rsi*2]
       lea       r8,[r8+rbp*4+10]
       vmovss    xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [r8+8]
       mov       r8,238A43E3340
       vmovdqu32 zmm3,[r8]
       vmovdqu32 [rsp+1B0],zmm3
       vmovss    dword ptr [rsp+1B0],xmm0
       vmovss    dword ptr [rsp+1C4],xmm1
       vmovss    dword ptr [rsp+1D8],xmm2
       mov       r8,[rbx+28]
       cmp       esi,[r8+8]
       jae       near ptr 0000000000008F9C
       mov       rdx,rsi
       shl       rdx,4
       vmovups   xmm0,[r8+rdx+10]
       vmovups   [rsp+40],xmm0
       lea       r8,[rsp+40]
       lea       rdx,[rsp+1B0]
       lea       rcx,[rsp+230]
       call      qword ptr [5458]; Silk.NET.Maths.Matrix4X4.Transform[[System.Single, System.Private.CoreLib]](Silk.NET.Maths.Matrix4X4`1<Single>, Silk.NET.Maths.Quaternion`1<Single>)
       mov       rax,[rbx+20]
       cmp       esi,[rax+8]
       jae       near ptr 0000000000008F9C
       lea       rax,[rax+rbp*4+10]
       vmovss    xmm6,dword ptr [rax]
       vmovss    xmm7,dword ptr [rax+4]
       vmovss    xmm8,dword ptr [rax+8]
       vmovups   ymm0,[8FC0]
       vmovups   [rsp+200],ymm0
       vmovss    xmm0,dword ptr [rsp+230]
       vmovss    xmm1,dword ptr [rsp+234]
       vmovss    xmm2,dword ptr [rsp+238]
       vmovss    xmm3,dword ptr [rsp+23C]
       vmovss    xmm4,dword ptr [rsp+240]
       vmovss    xmm5,dword ptr [rsp+244]
       vmovss    xmm16,dword ptr [rsp+248]
       vmovss    xmm17,dword ptr [rsp+24C]
       vmovss    xmm9,dword ptr [rsp+250]
       vmovss    xmm10,dword ptr [rsp+254]
       vmovss    xmm11,dword ptr [rsp+258]
       vmovss    xmm12,dword ptr [rsp+25C]
       vmovss    xmm13,dword ptr [rsp+260]
       vmovss    xmm14,dword ptr [rsp+264]
       vmovss    xmm15,dword ptr [rsp+268]
       vmovss    xmm18,dword ptr [rsp+26C]
       vmovss    dword ptr [rsp+54],xmm18
       vxorps    xmm19,xmm19,xmm19
       vmulss    xmm19,xmm19,xmm0
       vmovaps   xmm20,xmm19
       vmovss    xmm21,dword ptr [rsp+200]
       vmovss    xmm22,dword ptr [rsp+204]
       vmovss    xmm23,dword ptr [rsp+208]
       vmovss    xmm24,dword ptr [rsp+20C]
       vmulss    xmm21,xmm21,xmm1
       vmulss    xmm22,xmm22,xmm1
       vmulss    xmm23,xmm23,xmm1
       vmulss    xmm1,xmm24,xmm1
       vaddss    xmm0,xmm21,xmm0
       vaddss    xmm20,xmm20,xmm22
       vaddss    xmm21,xmm19,xmm23
       vaddss    xmm1,xmm19,xmm1
       vmovss    xmm19,dword ptr [rsp+210]
       vmovss    xmm22,dword ptr [rsp+214]
       vmovss    xmm23,dword ptr [rsp+218]
       vmovss    xmm24,dword ptr [rsp+21C]
       vmulss    xmm19,xmm19,xmm2
       vmulss    xmm22,xmm22,xmm2
       vmulss    xmm23,xmm23,xmm2
       vmulss    xmm2,xmm24,xmm2
       vaddss    xmm0,xmm19,xmm0
       vaddss    xmm19,xmm20,xmm22
       vaddss    xmm20,xmm21,xmm23
       vaddss    xmm1,xmm1,xmm2
       vmulss    xmm2,xmm6,xmm3
       vmulss    xmm21,xmm7,xmm3
       vmulss    xmm22,xmm8,xmm3
       vaddss    xmm0,xmm0,xmm2
       vmovss    dword ptr [rsp+9C],xmm0
       vaddss    xmm0,xmm19,xmm21
       vmovss    dword ptr [rsp+98],xmm0
       vaddss    xmm0,xmm20,xmm22
       vmovss    dword ptr [rsp+94],xmm0
       vaddss    xmm0,xmm1,xmm3
       vmovss    dword ptr [rsp+90],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmulss    xmm0,xmm4,xmm0
       vmovaps   xmm1,xmm0
       vmovss    xmm21,dword ptr [rsp+200]
       vmovss    xmm22,dword ptr [rsp+204]
       vmovss    xmm23,dword ptr [rsp+208]
       vmovss    xmm24,dword ptr [rsp+20C]
       vmulss    xmm21,xmm21,xmm5
       vmulss    xmm22,xmm22,xmm5
       vmulss    xmm23,xmm23,xmm5
       vmulss    xmm5,xmm24,xmm5
       vaddss    xmm4,xmm21,xmm4
       vaddss    xmm1,xmm22,xmm1
       vaddss    xmm21,xmm23,xmm0
       vaddss    xmm0,xmm0,xmm5
       vmovss    xmm5,dword ptr [rsp+210]
       vmovss    xmm22,dword ptr [rsp+214]
       vmovss    xmm23,dword ptr [rsp+218]
       vmovss    xmm24,dword ptr [rsp+21C]
       vmulss    xmm5,xmm16,xmm5
       vmulss    xmm22,xmm22,xmm16
       vmulss    xmm23,xmm23,xmm16
       vmulss    xmm16,xmm24,xmm16
       vaddss    xmm4,xmm4,xmm5
       vaddss    xmm1,xmm22,xmm1
       vaddss    xmm5,xmm21,xmm23
       vaddss    xmm0,xmm16,xmm0
       vmulss    xmm16,xmm17,xmm6
       vmulss    xmm21,xmm17,xmm7
       vmulss    xmm22,xmm8,xmm17
       vaddss    xmm4,xmm16,xmm4
       vmovss    dword ptr [rsp+8C],xmm4
       vaddss    xmm1,xmm21,xmm1
       vmovss    dword ptr [rsp+88],xmm1
       vaddss    xmm1,xmm22,xmm5
       vmovss    dword ptr [rsp+84],xmm1
       vaddss    xmm0,xmm17,xmm0
       vmovss    dword ptr [rsp+80],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmulss    xmm0,xmm9,xmm0
       vmovss    dword ptr [rsp+7C],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   xmm1,xmm9
       call      qword ptr [5AE8]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+78],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+68],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   xmm1,xmm9
       call      qword ptr [5AE8]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+20],xmm0
       lea       rcx,[rsp+68]
       vmovaps   xmm1,xmm9
       vmovss    xmm2,dword ptr [rsp+7C]
       vmovss    xmm3,dword ptr [rsp+78]
       call      qword ptr [5A58]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovups   xmm2,[rsp+68]
       vmovups   [rsp+1A0],xmm2
       vmovups   xmm2,[rsp+200]
       vmovups   [rsp+30],xmm2
       lea       rdx,[rsp+30]
       lea       rcx,[rsp+190]
       vmovaps   xmm2,xmm10
       call      qword ptr [0CF48]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+180]
       lea       rdx,[rsp+1A0]
       lea       r8,[rsp+190]
       call      qword ptr [60B8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm2,[rsp+210]
       vmovups   [rsp+30],xmm2
       lea       rdx,[rsp+30]
       lea       rcx,[rsp+170]
       vmovaps   xmm2,xmm11
       call      qword ptr [0CF48]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+160]
       lea       rdx,[rsp+180]
       lea       r8,[rsp+170]
       call      qword ptr [60B8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovaps   xmm0,xmm6
       vmovaps   xmm1,xmm12
       call      qword ptr [5AE8]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm9,xmm0
       vmovaps   xmm0,xmm7
       vmovaps   xmm1,xmm12
       call      qword ptr [5AE8]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm10,xmm0
       vmovaps   xmm0,xmm8
       vmovaps   xmm1,xmm12
       call      qword ptr [5AE8]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm11,xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+58],xmm0
       vmovss    xmm0,dword ptr [8FE0]
       vmovaps   xmm1,xmm12
       call      qword ptr [5AE8]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    dword ptr [rsp+20],xmm0
       lea       rcx,[rsp+58]
       vmovaps   xmm1,xmm9
       vmovaps   xmm2,xmm10
       vmovaps   xmm3,xmm11
       call      qword ptr [5A58]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]]..ctor(Single, Single, Single, Single)
       vmovups   xmm0,[rsp+58]
       vmovups   [rsp+30],xmm0
       lea       r8,[rsp+30]
       lea       rdx,[rsp+160]
       lea       rcx,[rsp+150]
       call      qword ptr [60B8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       mov       qword ptr [rsp+1F0],3F800000
       xor       edx,edx
       mov       [rsp+1F8],rdx
       vmovups   xmm2,[rsp+1F0]
       vmovups   [rsp+30],xmm2
       lea       rdx,[rsp+30]
       lea       rcx,[rsp+140]
       vmovaps   xmm2,xmm13
       call      qword ptr [0CF48]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vmovups   xmm2,[rsp+200]
       vmovups   [rsp+30],xmm2
       lea       rdx,[rsp+30]
       lea       rcx,[rsp+130]
       vmovaps   xmm2,xmm14
       call      qword ptr [0CF48]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+120]
       lea       rdx,[rsp+140]
       lea       r8,[rsp+130]
       call      qword ptr [60B8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       lea       rcx,[rsp+110]
       lea       rdx,[rsp+210]
       vmovaps   xmm2,xmm15
       call      qword ptr [0CF48]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       lea       rcx,[rsp+100]
       lea       rdx,[rsp+120]
       lea       r8,[rsp+110]
       call      qword ptr [60B8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovss    dword ptr [rsp+220],xmm6
       vmovss    dword ptr [rsp+224],xmm7
       vmovss    dword ptr [rsp+228],xmm8
       mov       dword ptr [rsp+22C],3F800000
       lea       rcx,[rsp+0F0]
       lea       rdx,[rsp+220]
       vmovss    xmm2,dword ptr [rsp+54]
       call      qword ptr [0CF48]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Multiply(Silk.NET.Maths.Vector4D`1<Single>, Single)
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rsp+0D0],ymm0
       lea       rcx,[rsp+0A0]
       lea       rdx,[rsp+100]
       lea       r8,[rsp+0F0]
       call      qword ptr [60B8]; Silk.NET.Maths.Vector4D`1[[System.Single, System.Private.CoreLib]].op_Addition(Silk.NET.Maths.Vector4D`1<Single>, Silk.NET.Maths.Vector4D`1<Single>)
       vmovups   xmm0,[rsp+150]
       vmovups   [rsp+0D0],xmm0
       vmovups   xmm0,[rsp+0A0]
       vmovups   [rsp+0E0],xmm0
       cmp       esi,[rdi+8]
       jae       near ptr 0000000000008F9C
       mov       rax,rsi
       shl       rax,6
       lea       rax,[rdi+rax+10]
       vmovss    xmm6,dword ptr [rsp+9C]
       vmovss    dword ptr [rax],xmm6
       vmovss    xmm6,dword ptr [rsp+98]
       vmovss    dword ptr [rax+4],xmm6
       vmovss    xmm6,dword ptr [rsp+94]
       vmovss    dword ptr [rax+8],xmm6
       vmovss    xmm6,dword ptr [rsp+90]
       vmovss    dword ptr [rax+0C],xmm6
       vmovss    xmm6,dword ptr [rsp+8C]
       vmovss    dword ptr [rax+10],xmm6
       vmovss    xmm6,dword ptr [rsp+88]
       vmovss    dword ptr [rax+14],xmm6
       vmovss    xmm6,dword ptr [rsp+84]
       vmovss    dword ptr [rax+18],xmm6
       vmovss    xmm6,dword ptr [rsp+80]
       vmovss    dword ptr [rax+1C],xmm6
       vmovups   ymm0,[rsp+0D0]
       vmovups   [rax+20],ymm0
       inc       esi
       cmp       esi,186A0
       jl        near ptr 000000000000884F
       vzeroupper
       vmovaps   xmm6,[rsp+300]
       vmovaps   xmm7,[rsp+2F0]
       vmovaps   xmm8,[rsp+2E0]
       vmovaps   xmm9,[rsp+2D0]
       vmovaps   xmm10,[rsp+2C0]
       vmovaps   xmm11,[rsp+2B0]
       vmovaps   xmm12,[rsp+2A0]
       vmovaps   xmm13,[rsp+290]
       vmovaps   xmm14,[rsp+280]
       vmovaps   xmm15,[rsp+270]
       add       rsp,318
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      0000000000001620
       int       3
; Total bytes of code 1986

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
       vmovss    xmm16,dword ptr [2A04]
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
```
