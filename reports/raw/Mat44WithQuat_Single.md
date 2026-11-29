## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method       | Mean     | Error   | StdDev  | Code Size |
|------------- |---------:|--------:|--------:|----------:|
| Add          | 104.7 μs | 0.42 μs | 0.40 μs |     118 B |
| Subtract     | 104.6 μs | 0.40 μs | 0.37 μs |     118 B |
| Multiply     | 293.7 μs | 1.19 μs | 1.00 μs |     451 B |
| Transpose    | 103.6 μs | 0.10 μs | 0.08 μs |      92 B |
| Determinant  | 178.5 μs | 0.19 μs | 0.15 μs |     230 B |
| Invert       | 321.2 μs | 0.42 μs | 0.35 μs |     616 B |
| Rotation     | 188.0 μs | 0.68 μs | 0.63 μs |     282 B |
| Transform    | 310.1 μs | 1.05 μs | 0.98 μs |     415 B |
| Affine       | 246.6 μs | 0.39 μs | 0.34 μs |     404 B |

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Single, System.Private.CoreLib]].Add()
       push      rbx
       sub       rsp,20
       mov       rax,[rcx+10]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       mov       r9,r10
       mov       r11d,[r9+8]
       cmp       edx,r11d
       jae       short M00_L01
       mov       rbx,rdx
       shl       rbx,6
       vmovups   zmm0,[r9+rbx+10]
       lea       r9d,[rdx+1]
       cmp       r9d,r11d
       jae       short M00_L01
       mov       r11d,r9d
       shl       r11,6
       vaddps    zmm0,zmm0,[r10+r11+10]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+rbx+10],zmm0
       mov       edx,r9d
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 118
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Single, System.Private.CoreLib]].Subtract()
       push      rbx
       sub       rsp,20
       mov       rax,[rcx+10]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       mov       r9,r10
       mov       r11d,[r9+8]
       cmp       edx,r11d
       jae       short M00_L01
       mov       rbx,rdx
       shl       rbx,6
       vmovups   zmm0,[r9+rbx+10]
       lea       r9d,[rdx+1]
       cmp       r9d,r11d
       jae       short M00_L01
       mov       r11d,r9d
       shl       r11,6
       vsubps    zmm0,zmm0,[r10+r11+10]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+rbx+10],zmm0
       mov       edx,r9d
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 118
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Single, System.Private.CoreLib]].Multiply()
       sub       rsp,28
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
       vmovups   xmm0,[r10]
       vmovups   xmm1,[r10+10]
       vmovups   xmm2,[r10+20]
       vmovups   xmm3,[r10+30]
       lea       r10d,[rax+1]
       cmp       r10d,r9d
       jae       near ptr M00_L01
       mov       r9d,r10d
       shl       r9,6
       lea       r8,[r8+r9+10]
       vmovups   xmm4,[r8]
       vmovups   xmm5,[r8+10]
       vmovups   xmm16,[r8+20]
       vmovups   xmm17,[r8+30]
       vpshufd   xmm18,xmm0,0FF
       vpshufd   xmm19,xmm0,0AA
       vpshufd   xmm20,xmm0,55
       vpshufd   xmm0,xmm0,0
       vmulps    xmm0,xmm0,xmm4
       vfmadd231ps xmm0,xmm20,xmm5
       vfmadd231ps xmm0,xmm19,xmm16
       vfmadd231ps xmm0,xmm18,xmm17
       vpshufd   xmm18,xmm1,0FF
       vpshufd   xmm19,xmm1,0AA
       vpshufd   xmm20,xmm1,55
       vpshufd   xmm1,xmm1,0
       vmulps    xmm1,xmm1,xmm4
       vfmadd231ps xmm1,xmm20,xmm5
       vfmadd231ps xmm1,xmm19,xmm16
       vfmadd231ps xmm1,xmm18,xmm17
       vpshufd   xmm18,xmm2,0FF
       vpshufd   xmm19,xmm2,0AA
       vpshufd   xmm20,xmm2,55
       vpshufd   xmm2,xmm2,0
       vmulps    xmm2,xmm2,xmm4
       vfmadd231ps xmm2,xmm20,xmm5
       vfmadd231ps xmm2,xmm19,xmm16
       vfmadd231ps xmm2,xmm18,xmm17
       vpshufd   xmm18,xmm3,0FF
       vpshufd   xmm19,xmm3,0AA
       vpshufd   xmm20,xmm3,55
       vpshufd   xmm3,xmm3,0
       vmulps    xmm3,xmm3,xmm4
       vfmadd213ps xmm5,xmm20,xmm3
       vfmadd213ps xmm16,xmm19,xmm5
       vfmadd213ps xmm17,xmm18,xmm16
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rax,[rdx+r11+10]
       vmovups   [rax],xmm0
       vmovups   [rax+10],xmm1
       vmovups   [rax+20],xmm2
       vmovups   [rax+30],xmm17
       mov       eax,r10d
       cmp       eax,1869F
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 363
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Single, System.Private.CoreLib]].Transpose()
       sub       rsp,28
       mov       rax,[rcx+10]
       vmovups   zmm0,[7FFE955F70C0]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       cmp       edx,[r10+8]
       jae       short M00_L01
       mov       r9,rdx
       shl       r9,6
       vpermd    zmm1,zmm0,[r10+r9+10]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+r9+10],zmm1
       inc       edx
       cmp       edx,186A0
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 92
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Single, System.Private.CoreLib]].Determinant()
       sub       rsp,28
       xor       eax,eax
       mov       rcx,[rcx+8]
       mov       rdx,19E8D000BF8
       mov       rdx,[rdx]
M00_L00:
       mov       r8,rcx
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       mov       r10d,eax
       mov       r9,r10
       shl       r9,6
       lea       r8,[r8+r9+10]
       vmovups   xmm0,[r8]
       vmovups   xmm1,[r8+10]
       vmovups   xmm2,[r8+20]
       vmovups   xmm3,[r8+30]
       vpermilps xmm1,xmm1,4E
       vpermilps xmm3,xmm3,4E
       vmulps    xmm4,xmm2,xmm3
       vpermilps xmm4,xmm4,0B1
       vpermilps xmm5,xmm4,4E
       vsubps    xmm4,xmm5,xmm4
       vmulps    xmm4,xmm4,xmm1
       vmulps    xmm5,xmm1,xmm2
       vpermilps xmm5,xmm5,0B1
       vpermilps xmm16,xmm5,4E
       vsubps    xmm5,xmm5,xmm16
       vfmadd231ps xmm4,xmm5,xmm3
       vpermilps xmm1,xmm1,4E
       vmulps    xmm1,xmm1,xmm3
       vpermilps xmm5,xmm1,0B1
       vpermilps xmm1,xmm2,4E
       vpermilps xmm2,xmm5,4E
       vsubps    xmm2,xmm5,xmm2
       vfmadd213ps xmm1,xmm2,xmm4
       vmulps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r10*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 230
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Invert()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,90
       vmovaps   [rsp+80],xmm6
       vmovaps   [rsp+70],xmm7
       vmovaps   [rsp+60],xmm8
       vmovaps   [rsp+50],xmm9
       vmovaps   [rsp+40],xmm10
       vmovaps   [rsp+30],xmm11
       vmovaps   [rsp+20],xmm12
       mov       rbx,rcx
       vbroadcastss xmm6,dword ptr [7FFEA6E6DCA0]
       vmovss    xmm7,dword ptr [7FFEA6E6DCA4]
       xor       esi,esi
M00_L00:
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L03
       mov       rax,rsi
       shl       rax,6
       lea       rcx,[rcx+rax+10]
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rcx+10]
       vmovups   xmm2,[rcx+20]
       vmovups   xmm3,[rcx+30]
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L03
       lea       rdi,[rcx+rax+10]
       vunpcklps xmm4,xmm0,xmm2
       vunpcklps xmm5,xmm1,xmm3
       vunpckhps xmm0,xmm0,xmm2
       vunpckhps xmm1,xmm1,xmm3
       vunpcklps xmm2,xmm4,xmm5
       vunpckhps xmm3,xmm4,xmm5
       vunpcklps xmm4,xmm0,xmm1
       vunpckhps xmm0,xmm0,xmm1
       vpshufd   xmm1,xmm4,50
       vpshufd   xmm5,xmm0,0EE
       vpshufd   xmm16,xmm2,50
       vpshufd   xmm17,xmm3,0EE
       vshufps   xmm18,xmm4,xmm2,88
       vshufps   xmm19,xmm0,xmm3,0DD
       vmulps    xmm1,xmm1,xmm5
       vmulps    xmm16,xmm17,xmm16
       vmulps    xmm18,xmm18,xmm19
       vpshufd   xmm5,xmm4,0EE
       vpshufd   xmm17,xmm0,50
       vpshufd   xmm19,xmm2,0EE
       vpshufd   xmm20,xmm3,50
       vshufps   xmm21,xmm4,xmm2,0DD
       vshufps   xmm22,xmm0,xmm3,88
       vxorps    xmm17,xmm17,xmm6
       vfmadd231ps xmm1,xmm17,xmm5
       vxorps    xmm20,xmm20,xmm6
       vfmadd231ps xmm16,xmm20,xmm19
       vxorps    xmm22,xmm22,xmm6
       vfmadd231ps xmm18,xmm22,xmm21
       vshufps   xmm20,xmm1,xmm18,5D
       vshufps   xmm17,xmm16,xmm18,0FD
       vshufps   xmm5,xmm20,xmm1,32
       vshufps   xmm20,xmm20,xmm1,99
       vshufps   xmm22,xmm17,xmm16,32
       vshufps   xmm17,xmm17,xmm16,99
       vpshufd   xmm19,xmm3,49
       vpshufd   xmm21,xmm2,12
       vpshufd   xmm23,xmm0,49
       vpshufd   xmm8,xmm4,12
       vmulps    xmm9,xmm19,xmm5
       vmulps    xmm10,xmm20,xmm21
       vmulps    xmm11,xmm23,xmm22
       vmulps    xmm8,xmm17,xmm8
       vshufps   xmm20,xmm1,xmm18,4
       vshufps   xmm17,xmm16,xmm18,0A4
       vshufps   xmm5,xmm1,xmm20,93
       vshufps   xmm20,xmm1,xmm20,26
       vshufps   xmm22,xmm16,xmm17,93
       vshufps   xmm17,xmm16,xmm17,26
       vpshufd   xmm19,xmm3,9E
       vpshufd   xmm21,xmm2,7B
       vpshufd   xmm23,xmm0,9E
       vpshufd   xmm24,xmm4,7B
       vxorps    xmm5,xmm6,xmm5
       vfmadd231ps xmm9,xmm5,xmm19
       vxorps    xmm20,xmm20,xmm6
       vfmadd231ps xmm10,xmm20,xmm21
       vxorps    xmm22,xmm22,xmm6
       vfmadd231ps xmm11,xmm22,xmm23
       vxorps    xmm17,xmm17,xmm6
       vfmadd231ps xmm8,xmm17,xmm24
       vshufps   xmm19,xmm1,xmm18,4A
       vpshufd   xmm5,xmm19,2C
       vshufps   xmm21,xmm1,xmm18,4C
       vpshufd   xmm20,xmm21,93
       vshufps   xmm23,xmm16,xmm18,0EA
       vpshufd   xmm22,xmm23,2C
       vshufps   xmm24,xmm16,xmm18,0EC
       vpshufd   xmm17,xmm24,93
       vpshufd   xmm19,xmm3,33
       vpshufd   xmm21,xmm2,8D
       vpshufd   xmm23,xmm0,33
       vpshufd   xmm24,xmm4,8D
       vmulps    xmm19,xmm19,xmm5
       vmulps    xmm21,xmm20,xmm21
       vmulps    xmm23,xmm23,xmm22
       vmulps    xmm24,xmm17,xmm24
       vsubps    xmm0,xmm9,xmm19
       vaddps    xmm9,xmm19,xmm9
       vaddps    xmm1,xmm21,xmm10
       vsubps    xmm10,xmm10,xmm21
       vsubps    xmm3,xmm11,xmm23
       vaddps    xmm11,xmm23,xmm11
       vaddps    xmm4,xmm24,xmm8
       vsubps    xmm8,xmm8,xmm24
       vshufps   xmm0,xmm9,xmm0,0D8
       vpshufd   xmm9,xmm0,0D8
       vshufps   xmm0,xmm10,xmm1,0D8
       vpshufd   xmm10,xmm0,0D8
       vshufps   xmm0,xmm11,xmm3,0D8
       vpshufd   xmm11,xmm0,0D8
       vshufps   xmm0,xmm8,xmm4,0D8
       vpshufd   xmm8,xmm0,0D8
       vmulps    xmm0,xmm9,xmm2
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm12,xmm1,xmm0
       vandps    xmm0,xmm12,[7FFEA6E6DCB0]
       vucomiss  xmm7,xmm0
       jb        short M00_L02
M00_L01:
       inc       esi
       cmp       esi,186A0
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+80]
       vmovaps   xmm7,[rsp+70]
       vmovaps   xmm8,[rsp+60]
       vmovaps   xmm9,[rsp+50]
       vmovaps   xmm10,[rsp+40]
       vmovaps   xmm11,[rsp+30]
       vmovaps   xmm12,[rsp+20]
       add       rsp,90
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L02:
       mov       rcx,offset MT_System.Numerics.Vec4<System.Single>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,29E243C84B0
       vmovups   xmm0,[rax]
       vbroadcastss xmm1,xmm12
       vdivps    xmm0,xmm0,xmm1
       vmulps    xmm1,xmm9,xmm0
       vmovups   [rdi],xmm1
       vmulps    xmm1,xmm10,xmm0
       vmovups   [rdi+10],xmm1
       vmulps    xmm1,xmm11,xmm0
       vmovups   [rdi+20],xmm1
       vmulps    xmm0,xmm8,xmm0
       vmovups   [rdi+30],xmm0
       jmp       near ptr M00_L01
M00_L03:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 895

; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFEA66A5B48]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Rotation()
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rax
       xor       eax,eax
       vbroadcastss xmm0,dword ptr [7FF8E116C0E0]
       mov       rdx,213BEA38510
M00_L00:
       mov       r8,[rcx+10]
       mov       r10,[rcx+18]
       cmp       eax,[r10+8]
       jae       near ptr M00_L01
       mov       r9d,eax
       mov       r11,r9
       shl       r11,4
       vmovups   xmm1,[r10+r11+10]
       vpshufd   xmm2,xmm1,0D2
       vpshufd   xmm3,xmm1,0C9
       vmulps    xmm3,xmm3,xmm1
       vpshufd   xmm4,xmm1,0FF
       vmulps    xmm2,xmm4,xmm2
       vmulps    xmm1,xmm1,xmm1
       vaddps    xmm4,xmm3,xmm2
       vsubps    xmm2,xmm3,xmm2
       vaddps    xmm3,xmm4,xmm4
       vaddps    xmm2,xmm2,xmm2
       vpshufd   xmm4,xmm1,0C9
       vaddps    xmm1,xmm4,xmm1
       vaddps    xmm1,xmm1,xmm1
       vsubps    xmm1,xmm0,xmm1
       vmovshdup xmm4,xmm1
       vinsertps xmm4,xmm2,xmm4,0
       vmovaps   xmm5,xmm3
       vinsertps xmm4,xmm4,xmm5,10
       vunpckhps xmm5,xmm1,xmm1
       vinsertps xmm5,xmm2,xmm5,10
       vmovshdup xmm16,xmm3
       vinsertps xmm5,xmm5,xmm16,20
       vunpckhps xmm3,xmm3,xmm3
       vinsertps xmm2,xmm2,xmm3,0
       vinsertps xmm1,xmm2,xmm1,20
       vmovups   xmm2,[rdx]
       vmovups   [rsp+58],xmm2
       vmovups   xmm2,[rsp+58]
       cmp       eax,[r8+8]
       jae       short M00_L01
       shl       r9,6
       lea       r8,[r8+r9+10]
       vmovups   [r8],xmm4
       vmovups   [r8+10],xmm5
       vmovups   [r8+20],xmm1
       vmovups   [r8+30],xmm2
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       add       rsp,68
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 285
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Transform()
       sub       rsp,28
       xor       eax,eax
       vbroadcastss xmm0,dword ptr [7FF8E112C5A0]
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       mov       r10d,eax
       mov       r9,r10
       shl       r9,6
       lea       r8,[r8+r9+10]
       vmovups   xmm1,[r8]
       vmovups   xmm2,[r8+10]
       vmovups   xmm3,[r8+20]
       vmovups   xmm4,[r8+30]
       mov       r8,[rcx+18]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       shl       r10,4
       vmovups   xmm5,[r8+r10+10]
       vpshufd   xmm16,xmm5,0C9
       vpshufd   xmm17,xmm5,0FF
       vpshufd   xmm18,xmm5,0D2
       vmulps    xmm19,xmm16,xmm16
       vmulps    xmm16,xmm16,xmm5
       vmulps    xmm17,xmm18,xmm17
       vaddps    xmm5,xmm16,xmm17
       vsubps    xmm18,xmm16,xmm17
       vpshufd   xmm5,xmm5,0D2
       vpshufd   xmm16,xmm19,0C9
       vaddps    xmm19,xmm16,xmm19
       vaddps    xmm5,xmm5,xmm5
       vaddps    xmm18,xmm18,xmm18
       vaddps    xmm19,xmm19,xmm19
       vsubps    xmm19,xmm0,xmm19
       vpshufd   xmm16,xmm1,0D2
       vpshufd   xmm17,xmm1,0C9
       vmulps    xmm20,xmm19,xmm1
       vfmadd213ps xmm17,xmm18,xmm20
       vfmadd213ps xmm16,xmm5,xmm17
       vshufps   xmm1,xmm1,xmm1,0FF
       vinsertps xmm1,xmm16,xmm1,30
       vpshufd   xmm16,xmm2,0D2
       vpshufd   xmm17,xmm2,0C9
       vmulps    xmm20,xmm19,xmm2
       vfmadd213ps xmm17,xmm18,xmm20
       vfmadd213ps xmm16,xmm5,xmm17
       vshufps   xmm2,xmm2,xmm2,0FF
       vinsertps xmm2,xmm16,xmm2,30
       vpshufd   xmm16,xmm3,0D2
       vpshufd   xmm17,xmm3,0C9
       vmulps    xmm20,xmm19,xmm3
       vfmadd213ps xmm17,xmm18,xmm20
       vfmadd213ps xmm16,xmm5,xmm17
       vshufps   xmm3,xmm3,xmm3,0FF
       vinsertps xmm3,xmm16,xmm3,30
       vpshufd   xmm16,xmm4,0D2
       vpshufd   xmm17,xmm4,0C9
       vmulps    xmm19,xmm19,xmm4
       vfmadd231ps xmm19,xmm18,xmm17
       vfmadd213ps xmm5,xmm16,xmm19
       vshufps   xmm4,xmm4,xmm4,0FF
       vinsertps xmm4,xmm5,xmm4,30
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rdx,[rdx+r9+10]
       vmovups   [rdx],xmm1
       vmovups   [rdx+10],xmm2
       vmovups   [rdx+20],xmm3
       vmovups   [rdx+30],xmm4
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 415
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Affine()
       sub       rsp,28
       xor       eax,eax
       vbroadcastss xmm0,dword ptr [7FF8E112C414]
       vmovss    xmm1,dword ptr [7FF8E112C414]
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       mov       r10d,eax
       mov       r9,r10
       shl       r9,4
       vmovups   xmm2,[r8+r9+10]
       mov       r8,[rcx+20]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       lea       r9,[r10+r10*2]
       lea       r8,[r8+r9*4+10]
       vmovss    xmm3,dword ptr [r8]
       vmovss    xmm4,dword ptr [r8+4]
       vmovss    xmm5,dword ptr [r8+8]
       mov       r8,[rcx+28]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       lea       r8,[r8+r9*4+10]
       vmovss    xmm16,dword ptr [r8]
       vmovss    xmm17,dword ptr [r8+4]
       vmovss    xmm18,dword ptr [r8+8]
       vpshufd   xmm19,xmm2,0D2
       vpshufd   xmm20,xmm2,0C9
       vmulps    xmm20,xmm20,xmm2
       vpshufd   xmm21,xmm2,0FF
       vmulps    xmm19,xmm21,xmm19
       vmulps    xmm2,xmm2,xmm2
       vaddps    xmm21,xmm20,xmm19
       vsubps    xmm19,xmm20,xmm19
       vaddps    xmm20,xmm21,xmm21
       vaddps    xmm19,xmm19,xmm19
       vpshufd   xmm21,xmm2,0C9
       vaddps    xmm2,xmm21,xmm2
       vaddps    xmm2,xmm2,xmm2
       vsubps    xmm2,xmm0,xmm2
       vmovshdup xmm21,xmm2
       vinsertps xmm21,xmm19,xmm21,0
       vmovaps   xmm22,xmm20
       vinsertps xmm21,xmm21,xmm22,10
       vunpckhps xmm22,xmm2,xmm2
       vinsertps xmm22,xmm19,xmm22,10
       vmovshdup xmm23,xmm20
       vinsertps xmm22,xmm22,xmm23,20
       vunpckhps xmm20,xmm20,xmm20
       vinsertps xmm19,xmm19,xmm20,0
       vinsertps xmm2,xmm19,xmm2,20
       vbroadcastss xmm3,xmm3
       vmulps    xmm21,xmm21,xmm3
       vbroadcastss xmm3,xmm4
       vmulps    xmm22,xmm22,xmm3
       vbroadcastss xmm3,xmm5
       vmulps    xmm2,xmm3,xmm2
       cmp       eax,[rdx+8]
       jae       short M00_L01
       shl       r10,6
       lea       rdx,[rdx+r10+10]
       vmovups   [rdx],xmm21
       vmovups   [rdx+10],xmm22
       vmovups   [rdx+20],xmm2
       vmovss    dword ptr [rdx+30],xmm16
       vmovss    dword ptr [rdx+34],xmm17
       vmovss    dword ptr [rdx+38],xmm18
       vmovss    dword ptr [rdx+3C],xmm1
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 404
```
