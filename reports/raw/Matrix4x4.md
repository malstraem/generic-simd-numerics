## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean     | Error    | StdDev   | Code Size |
|------------ |---------:|---------:|---------:|----------:|
| Add         | 116.1 μs |  1.06 μs |  0.83 μs |     163 B |
| Subtract    | 116.2 μs |  1.67 μs |  1.48 μs |     163 B |
| Multiply    | 275.7 μs |  0.70 μs |  0.62 μs |     425 B |
| Transpose   | 103.3 μs |  2.07 μs |  2.21 μs |     133 B |
| Determinant | 206.3 μs |  1.76 μs |  1.47 μs |     258 B |
| Invert      | 818.7 μs | 14.39 μs | 13.46 μs |     856 B |
| Rotation    | 223.0 μs |  1.39 μs |  1.09 μs |     335 B |
| Transform   | 659.9 μs |  6.26 μs |  5.55 μs |     829 B |
| Affine      | 864.7 μs | 16.76 μs | 15.68 μs |   1,065 B |

```assembly
; System.Numerics.Bench.StressMatrix4x4.Add()
       mov       rax,22D47000BF8
       mov       rax,[rax]
       mov       rcx,22D47000C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,6
       lea       r10,[rax+r8+10]
       vmovups   xmm0,[r10]
       vmovups   xmm1,[r10+10]
       vmovups   xmm2,[r10+20]
       vmovups   xmm3,[r10+30]
       inc       edx
       mov       r10d,edx
       shl       r10,6
       lea       r10,[rax+r10+10]
       vmovups   xmm4,[r10]
       vmovups   xmm5,[r10+10]
       vmovups   xmm16,[r10+20]
       vmovups   xmm17,[r10+30]
       vaddps    xmm0,xmm0,xmm4
       vaddps    xmm1,xmm1,xmm5
       vaddps    xmm2,xmm16,xmm2
       vaddps    xmm3,xmm17,xmm3
       lea       r8,[rcx+r8+10]
       vmovups   [r8],xmm0
       vmovups   [r8+10],xmm1
       vmovups   [r8+20],xmm2
       vmovups   [r8+30],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Subtract()
       mov       rax,1FB07400BF8
       mov       rax,[rax]
       mov       rcx,1FB07400C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,6
       lea       r10,[rax+r8+10]
       vmovups   xmm0,[r10]
       vmovups   xmm1,[r10+10]
       vmovups   xmm2,[r10+20]
       vmovups   xmm3,[r10+30]
       inc       edx
       mov       r10d,edx
       shl       r10,6
       lea       r10,[rax+r10+10]
       vmovups   xmm4,[r10]
       vmovups   xmm5,[r10+10]
       vmovups   xmm16,[r10+20]
       vmovups   xmm17,[r10+30]
       vsubps    xmm0,xmm0,xmm4
       vsubps    xmm1,xmm1,xmm5
       vsubps    xmm2,xmm2,xmm16
       vsubps    xmm3,xmm3,xmm17
       lea       r8,[rcx+r8+10]
       vmovups   [r8],xmm0
       vmovups   [r8+10],xmm1
       vmovups   [r8+20],xmm2
       vmovups   [r8+30],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 163
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Multiply()
       mov       rax,29209400BF8
       mov       rax,[rax]
       mov       rcx,29209400C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,6
       lea       r10,[rax+r8+10]
       vmovups   xmm0,[r10]
       vmovups   xmm1,[r10+10]
       vmovups   xmm2,[r10+20]
       vmovups   xmm3,[r10+30]
       inc       edx
       mov       r10d,edx
       shl       r10,6
       lea       r10,[rax+r10+10]
       vmovups   xmm4,[r10]
       vmovups   xmm5,[r10+10]
       vmovups   xmm16,[r10+20]
       vmovups   xmm17,[r10+30]
       vunpckhps xmm18,xmm0,xmm0
       vbroadcastss xmm18,xmm18
       vmovshdup xmm19,xmm0
       vbroadcastss xmm19,xmm19
       vmovaps   xmm20,xmm0
       vbroadcastss xmm20,xmm20
       vmulps    xmm20,xmm20,xmm4
       vfmadd213ps xmm19,xmm5,xmm20
       vfmadd213ps xmm18,xmm16,xmm19
       vshufps   xmm0,xmm0,xmm0,0FF
       vbroadcastss xmm0,xmm0
       vfmadd213ps xmm0,xmm17,xmm18
       vunpckhps xmm18,xmm1,xmm1
       vbroadcastss xmm18,xmm18
       vmovshdup xmm19,xmm1
       vbroadcastss xmm19,xmm19
       vmovaps   xmm20,xmm1
       vbroadcastss xmm20,xmm20
       vmulps    xmm20,xmm20,xmm4
       vfmadd213ps xmm19,xmm5,xmm20
       vfmadd213ps xmm18,xmm16,xmm19
       vshufps   xmm1,xmm1,xmm1,0FF
       vbroadcastss xmm1,xmm1
       vfmadd213ps xmm1,xmm17,xmm18
       vunpckhps xmm18,xmm2,xmm2
       vbroadcastss xmm18,xmm18
       vmovshdup xmm19,xmm2
       vbroadcastss xmm19,xmm19
       vmovaps   xmm20,xmm2
       vbroadcastss xmm20,xmm20
       vmulps    xmm20,xmm20,xmm4
       vfmadd213ps xmm19,xmm5,xmm20
       vfmadd213ps xmm18,xmm16,xmm19
       vshufps   xmm2,xmm2,xmm2,0FF
       vbroadcastss xmm2,xmm2
       vfmadd213ps xmm2,xmm17,xmm18
       vunpckhps xmm18,xmm3,xmm3
       vbroadcastss xmm18,xmm18
       vmovshdup xmm19,xmm3
       vbroadcastss xmm19,xmm19
       vmovaps   xmm20,xmm3
       vbroadcastss xmm20,xmm20
       vmulps    xmm4,xmm20,xmm4
       vfmadd213ps xmm5,xmm19,xmm4
       vfmadd213ps xmm16,xmm18,xmm5
       vshufps   xmm3,xmm3,xmm3,0FF
       vbroadcastss xmm3,xmm3
       vfmadd213ps xmm3,xmm17,xmm16
       lea       r8,[rcx+r8+10]
       vmovups   [r8],xmm0
       vmovups   [r8+10],xmm1
       vmovups   [r8+20],xmm2
       vmovups   [r8+30],xmm3
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 425
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Transpose()
       mov       rax,1F8A8800BF8
       mov       rax,[rax]
       mov       rcx,1F8A8800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovups   xmm0,[r10]
       vmovups   xmm1,[r10+10]
       vmovups   xmm2,[r10+20]
       vmovups   xmm3,[r10+30]
       vunpcklps xmm4,xmm0,xmm2
       vunpcklps xmm5,xmm1,xmm3
       vunpckhps xmm0,xmm0,xmm2
       vunpckhps xmm1,xmm1,xmm3
       vunpcklps xmm2,xmm4,xmm5
       vunpckhps xmm3,xmm4,xmm5
       vunpcklps xmm4,xmm0,xmm1
       vunpckhps xmm0,xmm0,xmm1
       lea       r10,[rcx+rdx]
       vmovups   [r10],xmm2
       vmovups   [r10+10],xmm3
       vmovups   [r10+20],xmm4
       vmovups   [r10+30],xmm0
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 133
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Determinant()
       mov       rax,1DF47000BF8
       mov       rax,[rax]
       mov       rcx,1DF47000C20
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       mov       r10,rdx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovups   xmm0,[r10]
       vmovups   xmm1,[r10+10]
       vmovups   xmm2,[r10+20]
       vmovups   xmm3,[r10+30]
       vpermilps xmm4,xmm2,16
       vpermilps xmm5,xmm2,40
       vpermilps xmm16,xmm3,0EF
       vpermilps xmm17,xmm3,0B6
       vpermilps xmm18,xmm2,0EF
       vpermilps xmm2,xmm2,0B6
       vpermilps xmm19,xmm3,16
       vpermilps xmm3,xmm3,40
       vpermilps xmm20,xmm1,1
       vpermilps xmm21,xmm1,5A
       vpermilps xmm1,xmm1,0BF
       vmulps    xmm5,xmm17,xmm5
       vmulps    xmm2,xmm2,xmm3
       vsubps    xmm2,xmm5,xmm2
       vmulps    xmm3,xmm16,xmm4
       vmulps    xmm4,xmm18,xmm19
       vsubps    xmm3,xmm3,xmm4
       vshufps   xmm4,xmm3,xmm2,2D
       vmulps    xmm4,xmm21,xmm4
       vpermilps xmm3,xmm3,90
       vmulps    xmm3,xmm20,xmm3
       vsubps    xmm3,xmm3,xmm4
       vpermilps xmm2,xmm2,53
       vmulps    xmm1,xmm2,xmm1
       vaddps    xmm1,xmm1,xmm3
       vmulps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,31
       vsubps    xmm0,xmm0,xmm1
       vmovaps   xmm1,xmm0
       vunpckhps xmm0,xmm0,xmm0
       vaddss    xmm0,xmm1,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 258
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Invert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       rcx,26D88000C08
       mov       rbx,[rcx]
       mov       rcx,26D88000C00
       mov       rsi,[rcx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovdqu32 zmm0,[rbx+rdi]
       vmovdqu32 [rsp+28],zmm0
       lea       rdx,[rsi+rdi]
       lea       rcx,[rsp+28]
       call      qword ptr [7FFDDA85F168]; System.Numerics.Matrix4x4.Invert(Impl ByRef, Impl ByRef)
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

; System.Numerics.Matrix4x4.Invert(Impl ByRef, Impl ByRef)
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rcx+10]
       vmovups   xmm2,[rcx+20]
       vmovups   xmm3,[rcx+30]
       vmovhlps  xmm4,xmm1,xmm0
       vmovlhps  xmm5,xmm2,xmm3
       vmovhlps  xmm3,xmm3,xmm2
       vmovlhps  xmm1,xmm0,xmm1
       vshufps   xmm0,xmm1,xmm5,88
       vshufps   xmm1,xmm1,xmm5,0DD
       vshufps   xmm2,xmm4,xmm3,88
       vshufps   xmm3,xmm4,xmm3,0DD
       vpermilps xmm4,xmm2,50
       vpermilps xmm5,xmm3,0EE
       vpermilps xmm16,xmm0,50
       vpermilps xmm17,xmm1,0EE
       vshufps   xmm18,xmm2,xmm0,88
       vshufps   xmm19,xmm3,xmm1,0DD
       vmulps    xmm5,xmm4,xmm5
       vmulps    xmm17,xmm17,xmm16
       vmulps    xmm19,xmm18,xmm19
       vpermilps xmm4,xmm2,0EE
       vpermilps xmm16,xmm3,50
       vpermilps xmm18,xmm0,0EE
       vpermilps xmm20,xmm1,50
       vshufps   xmm21,xmm2,xmm0,0DD
       vshufps   xmm22,xmm3,xmm1,88
       vbroadcastss xmm23,dword ptr [7FFDDA91AFE8]
       vxorps    xmm4,xmm23,xmm4
       vfmadd231ps xmm5,xmm16,xmm4
       vxorps    xmm16,xmm23,xmm18
       vfmadd231ps xmm17,xmm20,xmm16
       vxorps    xmm20,xmm23,xmm21
       vfmadd231ps xmm19,xmm22,xmm20
       vshufps   xmm20,xmm5,xmm19,5D
       vpermilps xmm4,xmm1,49
       vshufps   xmm16,xmm20,xmm5,32
       vpermilps xmm18,xmm0,12
       vshufps   xmm20,xmm20,xmm5,99
       vshufps   xmm24,xmm17,xmm19,0FD
       vpermilps xmm21,xmm3,49
       vshufps   xmm22,xmm24,xmm17,32
       vpermilps xmm25,xmm2,12
       vshufps   xmm24,xmm24,xmm17,99
       vmulps    xmm26,xmm16,xmm4
       vmulps    xmm27,xmm20,xmm18
       vmulps    xmm28,xmm21,xmm22
       vmulps    xmm24,xmm24,xmm25
       vshufps   xmm20,xmm5,xmm19,4
       vpermilps xmm4,xmm1,9E
       vshufps   xmm16,xmm5,xmm20,93
       vpermilps xmm18,xmm0,7B
       vshufps   xmm20,xmm5,xmm20,26
       vshufps   xmm21,xmm17,xmm19,0A4
       vpermilps xmm22,xmm3,9E
       vshufps   xmm25,xmm17,xmm21,93
       vpermilps xmm29,xmm2,7B
       vshufps   xmm21,xmm17,xmm21,26
       vxorps    xmm4,xmm23,xmm4
       vfmadd231ps xmm26,xmm16,xmm4
       vxorps    xmm16,xmm23,xmm18
       vfmadd231ps xmm27,xmm20,xmm16
       vxorps    xmm18,xmm23,xmm22
       vfmadd231ps xmm28,xmm25,xmm18
       vxorps    xmm20,xmm23,xmm29
       vfmadd231ps xmm24,xmm21,xmm20
       vpermilps xmm4,xmm1,33
       vshufps   xmm22,xmm5,xmm19,4A
       vpermilps xmm16,xmm22,2C
       vpermilps xmm18,xmm0,8D
       vshufps   xmm25,xmm5,xmm19,4C
       vpermilps xmm20,xmm25,93
       vpermilps xmm22,xmm3,33
       vshufps   xmm29,xmm17,xmm19,0EA
       vpermilps xmm25,xmm29,2C
       vpermilps xmm29,xmm2,8D
       vshufps   xmm21,xmm17,xmm19,0EC
       vpermilps xmm21,xmm21,93
       vmulps    xmm4,xmm16,xmm4
       vmulps    xmm18,xmm20,xmm18
       vmulps    xmm22,xmm22,xmm25
       vmulps    xmm29,xmm21,xmm29
       vsubps    xmm1,xmm26,xmm4
       vaddps    xmm26,xmm26,xmm4
       vaddps    xmm2,xmm18,xmm27
       vsubps    xmm27,xmm27,xmm18
       vsubps    xmm3,xmm28,xmm22
       vaddps    xmm28,xmm22,xmm28
       vaddps    xmm4,xmm24,xmm29
       vsubps    xmm24,xmm24,xmm29
       vshufps   xmm26,xmm26,xmm1,0D8
       vshufps   xmm27,xmm27,xmm2,0D8
       vshufps   xmm28,xmm28,xmm3,0D8
       vshufps   xmm24,xmm24,xmm4,0D8
       vpermilps xmm26,xmm26,0D8
       vpermilps xmm27,xmm27,0D8
       vpermilps xmm28,xmm28,0D8
       vpermilps xmm24,xmm24,0D8
       vmulps    xmm0,xmm26,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vandps    xmm1,xmm0,[7FFDDA91AFF0]
       vmovss    xmm2,dword ptr [7FFDDA91B000]
       vucomiss  xmm2,xmm1
       ja        short M01_L00
       vbroadcastss xmm0,xmm0
       vbroadcastss xmm1,dword ptr [7FFDDA91B004]
       vdivps    xmm0,xmm1,xmm0
       vmulps    xmm1,xmm26,xmm0
       vmovups   [rdx],xmm1
       vmulps    xmm1,xmm27,xmm0
       vmovups   [rdx+10],xmm1
       vmulps    xmm1,xmm28,xmm0
       vmovups   [rdx+20],xmm1
       vmulps    xmm0,xmm24,xmm0
       vmovups   [rdx+30],xmm0
       mov       eax,1
       vzeroupper
       ret
M01_L00:
       vbroadcastss zmm0,dword ptr [7FFDDA91B008]
       vmovups   [rdx],zmm0
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 759
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Rotation()
       mov       rax,1C243C00BE0
       mov       rax,[rax]
       vmovss    xmm0,dword ptr [7FFDDA8EE370]
       vmovss    xmm1,dword ptr [7FFDDA8EE374]
       mov       rcx,1C243C00C00
       mov       rcx,[rcx]
       vmovups   xmm2,[7FFDDA8EE380]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm3,[rax+rdx+10]
       vmovaps   xmm4,xmm3
       vmulss    xmm5,xmm4,xmm4
       vmovshdup xmm16,xmm3
       vmulss    xmm17,xmm16,xmm16
       vunpckhps xmm18,xmm3,xmm3
       vmulss    xmm19,xmm18,xmm18
       vmulss    xmm20,xmm16,xmm4
       vshufps   xmm3,xmm3,xmm3,0FF
       vmulss    xmm21,xmm18,xmm3
       vmulss    xmm22,xmm18,xmm4
       vmulss    xmm23,xmm16,xmm3
       vmulss    xmm16,xmm16,xmm18
       vmulss    xmm3,xmm4,xmm3
       vaddss    xmm4,xmm17,xmm19
       vmulss    xmm4,xmm4,xmm0
       vsubss    xmm4,xmm1,xmm4
       vaddss    xmm18,xmm20,xmm21
       vmulss    xmm18,xmm18,xmm0
       vinsertps xmm4,xmm4,xmm18,10
       vsubss    xmm18,xmm22,xmm23
       vmulss    xmm18,xmm18,xmm0
       vinsertps xmm4,xmm4,xmm18,28
       vsubss    xmm18,xmm20,xmm21
       vmulss    xmm18,xmm18,xmm0
       vaddss    xmm19,xmm19,xmm5
       vmulss    xmm19,xmm19,xmm0
       vsubss    xmm19,xmm1,xmm19
       vinsertps xmm18,xmm18,xmm19,10
       vaddss    xmm19,xmm16,xmm3
       vmulss    xmm19,xmm19,xmm0
       vinsertps xmm18,xmm18,xmm19,28
       vaddss    xmm19,xmm22,xmm23
       vmulss    xmm19,xmm19,xmm0
       vsubss    xmm3,xmm16,xmm3
       vmulss    xmm3,xmm3,xmm0
       vinsertps xmm3,xmm19,xmm3,10
       vaddss    xmm5,xmm17,xmm5
       vmulss    xmm5,xmm5,xmm0
       vsubss    xmm5,xmm1,xmm5
       vinsertps xmm3,xmm3,xmm5,28
       lea       r10,[rcx+rdx*4+10]
       vmovups   [r10],xmm4
       vmovups   [r10+10],xmm18
       vmovups   [r10+20],xmm3
       vmovups   [r10+30],xmm2
       add       rdx,10
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 335
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Transform()
       mov       rax,1AE97000BF8
       mov       rax,[rax]
       mov       rcx,1AE97000BE0
       mov       rcx,[rcx]
       vmovss    xmm0,dword ptr [7FFDDA8EEC60]
       mov       rdx,1AE97000C00
       mov       rdx,[rdx]
       xor       r8d,r8d
       mov       r10d,186A0
M00_L00:
       lea       r9,[rax+r8*4+10]
       vmovups   xmm1,[r9]
       vmovups   xmm2,[r9+10]
       vmovups   xmm3,[r9+20]
       vmovups   xmm4,[r9+30]
       vmovups   xmm5,[rcx+r8+10]
       vmovaps   xmm16,xmm5
       vaddss    xmm17,xmm16,xmm16
       vmovshdup xmm18,xmm5
       vaddss    xmm19,xmm18,xmm18
       vunpckhps xmm20,xmm5,xmm5
       vaddss    xmm21,xmm20,xmm20
       vshufps   xmm5,xmm5,xmm5,0FF
       vmulss    xmm22,xmm17,xmm5
       vmulss    xmm23,xmm19,xmm5
       vmulss    xmm5,xmm21,xmm5
       vmulss    xmm17,xmm16,xmm17
       vmulss    xmm24,xmm16,xmm21
       vmulss    xmm25,xmm18,xmm19
       vmulss    xmm18,xmm18,xmm21
       vmulss    xmm20,xmm20,xmm21
       vsubss    xmm21,xmm0,xmm25
       vsubss    xmm21,xmm21,xmm20
       vmulss    xmm16,xmm16,xmm19
       vsubss    xmm19,xmm16,xmm5
       vaddss    xmm26,xmm24,xmm23
       vaddss    xmm5,xmm16,xmm5
       vsubss    xmm16,xmm0,xmm17
       vsubss    xmm17,xmm16,xmm20
       vsubss    xmm20,xmm18,xmm22
       vsubss    xmm23,xmm24,xmm23
       vaddss    xmm18,xmm18,xmm22
       vsubss    xmm16,xmm16,xmm25
       vmovaps   xmm22,xmm1
       vmulss    xmm24,xmm22,xmm21
       vmovshdup xmm25,xmm1
       vmulss    xmm27,xmm25,xmm19
       vaddss    xmm24,xmm24,xmm27
       vunpckhps xmm27,xmm1,xmm1
       vmulss    xmm28,xmm27,xmm26
       vaddss    xmm24,xmm24,xmm28
       vmulss    xmm28,xmm22,xmm5
       vmulss    xmm29,xmm25,xmm17
       vaddss    xmm28,xmm28,xmm29
       vmulss    xmm29,xmm27,xmm20
       vaddss    xmm28,xmm28,xmm29
       vinsertps xmm24,xmm24,xmm28,10
       vmulss    xmm22,xmm22,xmm23
       vmulss    xmm25,xmm25,xmm18
       vaddss    xmm22,xmm22,xmm25
       vmulss    xmm25,xmm27,xmm16
       vaddss    xmm22,xmm22,xmm25
       vinsertps xmm22,xmm24,xmm22,20
       vshufps   xmm1,xmm1,xmm1,0FF
       vinsertps xmm1,xmm22,xmm1,30
       vmovaps   xmm22,xmm2
       vmulss    xmm24,xmm22,xmm21
       vmovshdup xmm25,xmm2
       vmulss    xmm27,xmm25,xmm19
       vaddss    xmm24,xmm24,xmm27
       vunpckhps xmm27,xmm2,xmm2
       vmulss    xmm28,xmm27,xmm26
       vaddss    xmm24,xmm24,xmm28
       vmulss    xmm28,xmm22,xmm5
       vmulss    xmm29,xmm25,xmm17
       vaddss    xmm28,xmm28,xmm29
       vmulss    xmm29,xmm27,xmm20
       vaddss    xmm28,xmm28,xmm29
       vinsertps xmm24,xmm24,xmm28,10
       vmulss    xmm22,xmm22,xmm23
       vmulss    xmm25,xmm25,xmm18
       vaddss    xmm22,xmm22,xmm25
       vmulss    xmm25,xmm27,xmm16
       vaddss    xmm22,xmm22,xmm25
       vinsertps xmm22,xmm24,xmm22,20
       vshufps   xmm2,xmm2,xmm2,0FF
       vinsertps xmm2,xmm22,xmm2,30
       vmovaps   xmm22,xmm3
       vmulss    xmm24,xmm22,xmm21
       vmovshdup xmm25,xmm3
       vmulss    xmm27,xmm25,xmm19
       vaddss    xmm24,xmm24,xmm27
       vunpckhps xmm27,xmm3,xmm3
       vmulss    xmm28,xmm27,xmm26
       vaddss    xmm24,xmm24,xmm28
       vmulss    xmm28,xmm22,xmm5
       vmulss    xmm29,xmm25,xmm17
       vaddss    xmm28,xmm28,xmm29
       vmulss    xmm29,xmm27,xmm20
       vaddss    xmm28,xmm28,xmm29
       vinsertps xmm24,xmm24,xmm28,10
       vmulss    xmm22,xmm22,xmm23
       vmulss    xmm25,xmm25,xmm18
       vaddss    xmm22,xmm22,xmm25
       vmulss    xmm25,xmm27,xmm16
       vaddss    xmm22,xmm22,xmm25
       vinsertps xmm22,xmm24,xmm22,20
       vshufps   xmm3,xmm3,xmm3,0FF
       vinsertps xmm3,xmm22,xmm3,30
       vmovaps   xmm22,xmm4
       vmulss    xmm21,xmm22,xmm21
       vmovshdup xmm24,xmm4
       vmulss    xmm19,xmm24,xmm19
       vaddss    xmm19,xmm21,xmm19
       vunpckhps xmm21,xmm4,xmm4
       vmulss    xmm25,xmm21,xmm26
       vaddss    xmm19,xmm19,xmm25
       vmulss    xmm5,xmm22,xmm5
       vmulss    xmm17,xmm24,xmm17
       vaddss    xmm5,xmm17,xmm5
       vmulss    xmm17,xmm21,xmm20
       vaddss    xmm5,xmm17,xmm5
       vinsertps xmm5,xmm19,xmm5,10
       vmulss    xmm17,xmm22,xmm23
       vmulss    xmm18,xmm24,xmm18
       vaddss    xmm17,xmm17,xmm18
       vmulss    xmm16,xmm21,xmm16
       vaddss    xmm16,xmm17,xmm16
       vinsertps xmm5,xmm5,xmm16,20
       vshufps   xmm4,xmm4,xmm4,0FF
       vinsertps xmm4,xmm5,xmm4,30
       lea       r9,[rdx+r8*4+10]
       vmovups   [r9],xmm1
       vmovups   [r9+10],xmm2
       vmovups   [r9+20],xmm3
       vmovups   [r9+30],xmm4
       add       r8,10
       dec       r10d
       jne       near ptr M00_L00
       ret
; Total bytes of code 829
```

```assembly
; System.Numerics.Bench.StressMatrix4x4.Affine()
       xor       eax,eax
       mov       rcx,23006C00BE0
       mov       rcx,[rcx]
       vmovss    xmm0,dword ptr [7FFDDA91EF6C]
       vmovss    xmm1,dword ptr [7FFDDA91EF70]
       mov       rdx,23006C00BE8
       mov       rdx,[rdx]
       vmovups   xmm2,[7FFDDA91EF80]
       vbroadcastss xmm3,dword ptr [7FFDDA91EF70]
       mov       r8,23006C00BF0
       mov       r8,[r8]
       vmovups   xmm4,[7FFDDA91EF90]
       vmovsd    xmm5,qword ptr [7FFDDA91EFA0]
       vmovss    xmm16,dword ptr [7FFDDA91EF70]
       mov       r10,23006C00C00
       mov       r10,[r10]
M00_L00:
       mov       r9d,eax
       mov       r11,r9
       shl       r11,4
       vmovups   xmm17,[rcx+r11+10]
       vmovaps   xmm18,xmm17
       vmulss    xmm19,xmm18,xmm18
       vmovshdup xmm20,xmm17
       vmulss    xmm21,xmm20,xmm20
       vunpckhps xmm22,xmm17,xmm17
       vmulss    xmm23,xmm22,xmm22
       vmulss    xmm24,xmm18,xmm20
       vshufps   xmm17,xmm17,xmm17,0FF
       vmulss    xmm25,xmm22,xmm17
       vmulss    xmm26,xmm18,xmm22
       vmulss    xmm27,xmm20,xmm17
       vmulss    xmm20,xmm20,xmm22
       vmulss    xmm17,xmm18,xmm17
       vaddss    xmm18,xmm21,xmm23
       vmulss    xmm18,xmm18,xmm0
       vsubss    xmm18,xmm1,xmm18
       vaddss    xmm22,xmm24,xmm25
       vmulss    xmm22,xmm22,xmm0
       vinsertps xmm18,xmm18,xmm22,10
       vsubss    xmm22,xmm26,xmm27
       vmulss    xmm22,xmm22,xmm0
       vinsertps xmm18,xmm18,xmm22,28
       vsubss    xmm22,xmm24,xmm25
       vmulss    xmm22,xmm22,xmm0
       vaddss    xmm23,xmm23,xmm19
       vmulss    xmm23,xmm23,xmm0
       vsubss    xmm23,xmm1,xmm23
       vinsertps xmm22,xmm22,xmm23,10
       vaddss    xmm23,xmm20,xmm17
       vmulss    xmm23,xmm23,xmm0
       vinsertps xmm22,xmm22,xmm23,28
       vaddss    xmm23,xmm26,xmm27
       vmulss    xmm23,xmm23,xmm0
       vsubss    xmm17,xmm20,xmm17
       vmulss    xmm17,xmm17,xmm0
       vinsertps xmm17,xmm23,xmm17,10
       vaddss    xmm19,xmm21,xmm19
       vmulss    xmm19,xmm19,xmm0
       vsubss    xmm19,xmm1,xmm19
       vinsertps xmm17,xmm17,xmm19,28
       lea       r11,[r9+r9*2]
       vmovsd    xmm19,qword ptr [rdx+r11*4+10]
       vinsertps xmm19,xmm19,dword ptr [rdx+r11*4+18],28
       vmovaps   xmm20,xmm19
       vinsertps xmm20,xmm20,xmm20,3E
       vmovshdup xmm21,xmm19
       vinsertps xmm21,xmm21,xmm21,1D
       vunpckhps xmm19,xmm19,xmm19
       vinsertps xmm19,xmm19,xmm19,2B
       vunpckhps xmm23,xmm18,xmm18
       vbroadcastss xmm23,xmm23
       vmovshdup xmm24,xmm18
       vbroadcastss xmm24,xmm24
       vmovaps   xmm25,xmm18
       vbroadcastss xmm25,xmm25
       vmulps    xmm25,xmm25,xmm20
       vfmadd213ps xmm24,xmm21,xmm25
       vfmadd213ps xmm23,xmm19,xmm24
       vshufps   xmm18,xmm18,xmm18,0FF
       vbroadcastss xmm18,xmm18
       vfmadd213ps xmm18,xmm2,xmm23
       vunpckhps xmm23,xmm22,xmm22
       vbroadcastss xmm23,xmm23
       vmovshdup xmm24,xmm22
       vbroadcastss xmm24,xmm24
       vmovaps   xmm25,xmm22
       vbroadcastss xmm25,xmm25
       vmulps    xmm25,xmm25,xmm20
       vfmadd213ps xmm24,xmm21,xmm25
       vfmadd213ps xmm23,xmm19,xmm24
       vshufps   xmm22,xmm22,xmm22,0FF
       vbroadcastss xmm22,xmm22
       vfmadd213ps xmm22,xmm2,xmm23
       vunpckhps xmm23,xmm17,xmm17
       vbroadcastss xmm23,xmm23
       vmovshdup xmm24,xmm17
       vbroadcastss xmm24,xmm24
       vmovaps   xmm25,xmm17
       vbroadcastss xmm25,xmm25
       vmulps    xmm25,xmm25,xmm20
       vfmadd213ps xmm24,xmm21,xmm25
       vfmadd213ps xmm23,xmm19,xmm24
       vshufps   xmm17,xmm17,xmm17,0FF
       vbroadcastss xmm17,xmm17
       vfmadd213ps xmm17,xmm2,xmm23
       vxorps    xmm23,xmm23,xmm23
       vxorps    xmm24,xmm24,xmm24
       vxorps    xmm25,xmm25,xmm25
       vmulps    xmm20,xmm25,xmm20
       vfmadd213ps xmm21,xmm24,xmm20
       vfmadd213ps xmm19,xmm23,xmm21
       vfmadd231ps xmm19,xmm3,xmm2
       vmovsd    xmm20,qword ptr [r8+r11*4+10]
       vinsertps xmm20,xmm20,dword ptr [r8+r11*4+18],28
       vinsertps xmm20,xmm20,xmm1,30
       vunpckhps xmm21,xmm18,xmm18
       vbroadcastss xmm21,xmm21
       vmovshdup xmm23,xmm18
       vbroadcastss xmm23,xmm23
       vmovaps   xmm24,xmm18
       vbroadcastss xmm24,xmm24
       vmulps    xmm24,xmm24,xmm16
       vfmadd213ps xmm23,xmm5,xmm24
       vfmadd213ps xmm21,xmm4,xmm23
       vshufps   xmm18,xmm18,xmm18,0FF
       vbroadcastss xmm18,xmm18
       vfmadd213ps xmm18,xmm20,xmm21
       vunpckhps xmm21,xmm22,xmm22
       vbroadcastss xmm21,xmm21
       vmovshdup xmm23,xmm22
       vbroadcastss xmm23,xmm23
       vmovaps   xmm24,xmm22
       vbroadcastss xmm24,xmm24
       vmulps    xmm24,xmm24,xmm16
       vfmadd213ps xmm23,xmm5,xmm24
       vfmadd213ps xmm21,xmm4,xmm23
       vshufps   xmm22,xmm22,xmm22,0FF
       vbroadcastss xmm22,xmm22
       vfmadd231ps xmm21,xmm22,xmm20
       vunpckhps xmm22,xmm17,xmm17
       vbroadcastss xmm22,xmm22
       vmovshdup xmm23,xmm17
       vbroadcastss xmm23,xmm23
       vmovaps   xmm24,xmm17
       vbroadcastss xmm24,xmm24
       vmulps    xmm24,xmm24,xmm16
       vfmadd213ps xmm23,xmm5,xmm24
       vfmadd213ps xmm22,xmm4,xmm23
       vshufps   xmm17,xmm17,xmm17,0FF
       vbroadcastss xmm17,xmm17
       vfmadd213ps xmm17,xmm20,xmm22
       vunpckhps xmm22,xmm19,xmm19
       vbroadcastss xmm22,xmm22
       vmovshdup xmm23,xmm19
       vbroadcastss xmm23,xmm23
       vmovaps   xmm24,xmm19
       vbroadcastss xmm24,xmm24
       vmulps    xmm24,xmm24,xmm16
       vfmadd213ps xmm23,xmm5,xmm24
       vfmadd213ps xmm22,xmm4,xmm23
       vshufps   xmm19,xmm19,xmm19,0FF
       vbroadcastss xmm19,xmm19
       vfmadd213ps xmm19,xmm20,xmm22
       shl       r9,6
       lea       r9,[r10+r9+10]
       vmovups   [r9],xmm18
       vmovups   [r9+10],xmm21
       vmovups   [r9+20],xmm17
       vmovups   [r9+30],xmm19
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       ret
; Total bytes of code 1065
```
