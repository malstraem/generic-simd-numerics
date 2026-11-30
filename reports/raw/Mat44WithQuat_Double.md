## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method       | Mean     | Error   | StdDev   | Code Size |
|------------- |---------:|--------:|---------:|----------:|
| Add          | 285.8 μs | 5.55 μs |  9.58 μs |     144 B |
| Subtract     | 292.1 μs | 5.33 μs |  4.45 μs |     144 B |
| Multiply     | 340.6 μs | 6.47 μs | 14.06 μs |     370 B |
| Transpose    | 277.0 μs | 6.08 μs | 17.82 μs |     173 B |
| Determinant  | 186.9 μs | 0.99 μs |  0.93 μs |     242 B |
| Invert       | 695.1 μs | 2.93 μs |  2.29 μs |     682 B |
| Rotation     | 273.8 μs | 0.55 μs |  0.51 μs |     398 B |
| Transform    | 490.8 μs | 4.20 μs |  3.28 μs |     491 B |
| Affine       | 332.4 μs | 4.26 μs |  3.56 μs |     495 B |
| EqualEpsilon | 153.4 μs | 1.37 μs |  1.22 μs |     194 B |

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Double, System.Private.CoreLib]].Add()
       sub       rsp,28
       xor       eax,eax
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       mov       r10,r8
       mov       r9d,[r10+8]
       cmp       eax,r9d
       jae       short M00_L01
       mov       r11,rax
       shl       r11,7
       lea       r10,[r10+r11+10]
       vmovups   zmm0,[r10]
       vmovups   zmm1,[r10+40]
       lea       r10d,[rax+1]
       cmp       r10d,r9d
       jae       short M00_L01
       mov       r9d,r10d
       shl       r9,7
       lea       r8,[r8+r9+10]
       vmovups   zmm2,[r8]
       vmovups   zmm3,[r8+40]
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rax,[rdx+r11+10]
       vaddpd    zmm0,zmm0,zmm2
       vmovups   [rax],zmm0
       vaddpd    zmm0,zmm1,zmm3
       vmovups   [rax+40],zmm0
       mov       eax,r10d
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 144
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Double, System.Private.CoreLib]].Subtract()
       sub       rsp,28
       xor       eax,eax
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       mov       r10,r8
       mov       r9d,[r10+8]
       cmp       eax,r9d
       jae       short M00_L01
       mov       r11,rax
       shl       r11,7
       lea       r10,[r10+r11+10]
       vmovups   zmm0,[r10]
       vmovups   zmm1,[r10+40]
       lea       r10d,[rax+1]
       cmp       r10d,r9d
       jae       short M00_L01
       mov       r9d,r10d
       shl       r9,7
       lea       r8,[r8+r9+10]
       vmovups   zmm2,[r8]
       vmovups   zmm3,[r8+40]
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rax,[rdx+r11+10]
       vsubpd    zmm0,zmm0,zmm2
       vmovups   [rax],zmm0
       vsubpd    zmm0,zmm1,zmm3
       vmovups   [rax+40],zmm0
       mov       eax,r10d
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 144
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Double, System.Private.CoreLib]].Multiply()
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
       shl       r11,7
       lea       r10,[r10+r11+10]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vmovups   ymm2,[r10+40]
       vmovups   ymm3,[r10+60]
       lea       r10d,[rax+1]
       cmp       r10d,r9d
       jae       near ptr M00_L01
       mov       r9d,r10d
       shl       r9,7
       lea       r8,[r8+r9+10]
       vmovups   ymm4,[r8]
       vmovups   ymm5,[r8+20]
       vmovups   ymm16,[r8+40]
       vmovups   ymm17,[r8+60]
       vpermq    ymm18,ymm0,0FF
       vpermq    ymm19,ymm0,0AA
       vpermq    ymm20,ymm0,55
       vpermq    ymm0,ymm0,0
       vmulpd    ymm0,ymm0,ymm4
       vfmadd231pd ymm0,ymm20,ymm5
       vfmadd231pd ymm0,ymm19,ymm16
       vfmadd231pd ymm0,ymm18,ymm17
       vpermq    ymm18,ymm1,0FF
       vpermq    ymm19,ymm1,0AA
       vpermq    ymm20,ymm1,55
       vpermq    ymm1,ymm1,0
       vmulpd    ymm1,ymm1,ymm4
       vfmadd231pd ymm1,ymm20,ymm5
       vfmadd231pd ymm1,ymm19,ymm16
       vfmadd231pd ymm1,ymm18,ymm17
       vpermq    ymm18,ymm2,0FF
       vpermq    ymm19,ymm2,0AA
       vpermq    ymm20,ymm2,55
       vpermq    ymm2,ymm2,0
       vmulpd    ymm2,ymm2,ymm4
       vfmadd231pd ymm2,ymm20,ymm5
       vfmadd231pd ymm2,ymm19,ymm16
       vfmadd231pd ymm2,ymm18,ymm17
       vpermq    ymm18,ymm3,0FF
       vpermq    ymm19,ymm3,0AA
       vpermq    ymm20,ymm3,55
       vpermq    ymm3,ymm3,0
       vmulpd    ymm3,ymm3,ymm4
       vfmadd213pd ymm5,ymm20,ymm3
       vfmadd213pd ymm16,ymm19,ymm5
       vfmadd213pd ymm17,ymm18,ymm16
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rax,[rdx+r11+10]
       vmovups   [rax],ymm0
       vmovups   [rax+20],ymm1
       vmovups   [rax+40],ymm2
       vmovups   [rax+60],ymm17
       mov       eax,r10d
       cmp       eax,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 370
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Double, System.Private.CoreLib]].Transpose()
       sub       rsp,28
       vmovups   zmm0,[7FFE955C7740]
       vmovups   zmm1,[7FFE955C7780]
       vmovups   zmm2,[7FFE955C77C0]
       vmovups   zmm3,[7FFE955C7800]
       xor       eax,eax
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       cmp       eax,[r8+8]
       jae       short M00_L01
       mov       r10,rax
       shl       r10,7
       lea       r8,[r8+r10+10]
       vmovups   zmm4,[r8]
       vmovups   zmm5,[r8+40]
       vpermq    zmm4,zmm0,zmm4
       vpermq    zmm5,zmm0,zmm5
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rdx,[rdx+r10+10]
       vmovaps   zmm16,zmm4
       vpermt2pd zmm16,zmm1,zmm5
       vpermq    zmm16,zmm2,zmm16
       vmovups   [rdx],zmm16
       vpermt2pd zmm4,zmm3,zmm5
       vpermq    zmm4,zmm2,zmm4
       vmovups   [rdx+40],zmm4
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 173
```

```assembly
; System.Numerics.Bench.BaseStressMat44`1[[System.Double, System.Private.CoreLib]].Determinant()
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       xor       eax,eax
       mov       rcx,[rcx+8]
       mov       rdx,1EA16400C20
       mov       rdx,[rdx]
M00_L00:
       mov       r8,rcx
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       mov       r10d,eax
       mov       r9,r10
       shl       r9,7
       lea       r8,[r8+r9+10]
       vmovups   ymm0,[r8]
       vmovups   ymm1,[r8+20]
       vmovups   ymm2,[r8+40]
       vmovups   ymm3,[r8+60]
       vperm2f128 ymm1,ymm1,ymm1,1
       vperm2f128 ymm3,ymm3,ymm3,1
       vmulpd    ymm4,ymm2,ymm3
       vpermilpd ymm4,ymm4,5
       vperm2f128 ymm5,ymm4,ymm4,1
       vsubpd    ymm4,ymm5,ymm4
       vmulpd    ymm4,ymm4,ymm1
       vmulpd    ymm5,ymm1,ymm2
       vpermilpd ymm5,ymm5,5
       vperm2f128 ymm6,ymm5,ymm5,1
       vsubpd    ymm5,ymm5,ymm6
       vfmadd231pd ymm4,ymm5,ymm3
       vperm2f128 ymm1,ymm1,ymm1,1
       vmulpd    ymm1,ymm1,ymm3
       vpermilpd ymm5,ymm1,5
       vperm2f128 ymm1,ymm5,ymm5,1
       vsubpd    ymm1,ymm5,ymm1
       vperm2f128 ymm2,ymm2,ymm2,1
       vfmadd213pd ymm1,ymm2,ymm4
       vmulpd    ymm0,ymm1,ymm0
       vpermilpd ymm1,ymm0,55
       vaddpd    ymm0,ymm1,ymm0
       vextractf128 xmm1,ymm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r10*8+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 242
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Invert()
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       vbroadcastsd ymm0,qword ptr [7FFB95D22810]
       xor       eax,eax
M00_L00:
       mov       rdx,[rcx+30]
       cmp       eax,[rdx+8]
       jae       near ptr M00_L02
       mov       r8,rax
       shl       r8,7
       lea       rdx,[rdx+r8+10]
       vmovups   ymm1,[rdx]
       vmovups   ymm2,[rdx+20]
       vmovups   ymm3,[rdx+40]
       vmovups   ymm4,[rdx+60]
       mov       rdx,[rcx+10]
       cmp       eax,[rdx+8]
       jae       near ptr M00_L02
       lea       rdx,[rdx+r8+10]
       vperm2f128 ymm2,ymm2,ymm2,1
       vperm2f128 ymm4,ymm4,ymm4,1
       vmulpd    ymm5,ymm4,ymm3
       vpermilpd ymm5,ymm5,5
       vperm2f128 ymm6,ymm5,ymm5,1
       vsubpd    ymm16,ymm6,ymm5
       vmulpd    ymm17,ymm16,ymm2
       vmulpd    ymm5,ymm16,ymm1
       vperm2f128 ymm5,ymm5,ymm5,1
       vmulpd    ymm16,ymm2,ymm3
       vpermilpd ymm16,ymm16,5
       vmovaps   ymm6,ymm16
       vmovaps   ymm7,ymm16
       vperm2f128 ymm6,ymm6,ymm7,1
       vsubpd    ymm16,ymm16,ymm6
       vfmadd231pd ymm17,ymm16,ymm4
       vmulpd    ymm6,ymm16,ymm1
       vperm2f128 ymm6,ymm6,ymm6,1
       vxorpd    ymm18,ymm6,ymm0
       vperm2f128 ymm6,ymm2,ymm2,1
       vmulpd    ymm16,ymm6,ymm4
       vpermilpd ymm16,ymm16,5
       vmovaps   ymm6,ymm16
       vmovaps   ymm7,ymm16
       vperm2f128 ymm6,ymm6,ymm7,1
       vsubpd    ymm16,ymm16,ymm6
       vperm2f128 ymm3,ymm3,ymm3,1
       vfmadd231pd ymm17,ymm16,ymm3
       vmulpd    ymm19,ymm17,ymm1
       vpermilpd ymm20,ymm19,55
       vaddpd    ymm19,ymm20,ymm19
       vextractf32x4 xmm20,ymm19,1
       vaddpd    xmm19,xmm20,xmm19
       vandps    xmm20,xmm19,[7FFB95D22820]
       vmovsd    xmm21,qword ptr [7FFB95D22830]
       vucomisd  xmm21,xmm20
       jae       near ptr M00_L01
       vmulpd    ymm6,ymm16,ymm1
       vperm2f128 ymm6,ymm6,ymm6,1
       vxorpd    ymm16,ymm6,ymm0
       vmulpd    ymm20,ymm2,ymm1
       vpermilpd ymm20,ymm20,5
       vfmadd231pd ymm16,ymm20,ymm4
       vfmsub231pd ymm18,ymm20,ymm3
       vmovaps   ymm6,ymm20
       vmovaps   ymm7,ymm20
       vperm2f128 ymm6,ymm6,ymm7,1
       vfmsub231pd ymm16,ymm6,ymm4
       vfnmadd213pd ymm6,ymm3,ymm18
       vmovaps   ymm18,ymm6
       vmulpd    ymm20,ymm4,ymm1
       vpermilpd ymm6,ymm20,5
       vfnmadd231pd ymm5,ymm6,ymm3
       vfmadd231pd ymm16,ymm6,ymm2
       vperm2f128 ymm6,ymm6,ymm6,1
       vfmadd231pd ymm5,ymm6,ymm3
       vfnmadd231pd ymm16,ymm6,ymm2
       vmulpd    ymm3,ymm3,ymm1
       vpermilpd ymm6,ymm3,5
       vfmadd231pd ymm5,ymm6,ymm4
       vfnmadd231pd ymm18,ymm6,ymm2
       vperm2f128 ymm6,ymm6,ymm6,1
       vfnmadd213pd ymm4,ymm6,ymm5
       vmovaps   ymm5,ymm4
       vfmadd213pd ymm2,ymm6,ymm18
       vmovaps   ymm18,ymm2
       vbroadcastsd ymm1,xmm19
       vbroadcastsd ymm2,qword ptr [7FFB95D22838]
       vdivpd    ymm1,ymm2,ymm1
       vmulpd    ymm17,ymm17,ymm1
       vmulpd    ymm5,ymm5,ymm1
       vmulpd    ymm16,ymm16,ymm1
       vmulpd    ymm18,ymm18,ymm1
       vmovups   ymm3,[7FFB95D22840]
       vmovaps   ymm1,ymm17
       vpermt2pd ymm1,ymm3,ymm5
       vmovups   ymm2,[7FFB95D22860]
       vmovaps   ymm4,ymm17
       vpermt2pd ymm4,ymm2,ymm5
       vpermi2pd ymm3,ymm16,ymm18
       vmovaps   ymm5,ymm16
       vpermt2pd ymm5,ymm2,ymm18
       vinsertf128 ymm2,ymm1,xmm3,1
       vmovups   [rdx],ymm2
       vextractf128 xmm1,ymm1,1
       vinsertf128 ymm1,ymm3,xmm1,0
       vmovups   [rdx+20],ymm1
       vinsertf128 ymm1,ymm4,xmm5,1
       vmovups   [rdx+40],ymm1
       vextractf128 xmm1,ymm4,1
       vinsertf128 ymm1,ymm5,xmm1,0
       vmovups   [rdx+60],ymm1
M00_L01:
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       ret
M00_L02:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 682
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Rotation()
       sub       rsp,0A8
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+30],zmm4
       vmovdqu32 [rsp+60],zmm4
       mov       [rsp+0A0],rax
       xor       eax,eax
       vbroadcastsd ymm0,qword ptr [7FF8E112C250]
       mov       rdx,247242D8580
M00_L00:
       mov       r8,[rcx+10]
       mov       r10,[rcx+18]
       cmp       eax,[r10+8]
       jae       near ptr M00_L01
       mov       r9d,eax
       mov       r11,r9
       shl       r11,5
       vmovups   ymm1,[r10+r11+10]
       vpermq    ymm2,ymm1,0D2
       vpermq    ymm3,ymm1,0C9
       vmulpd    ymm3,ymm3,ymm1
       vpermq    ymm4,ymm1,0FF
       vmulpd    ymm2,ymm4,ymm2
       vmulpd    ymm1,ymm1,ymm1
       vaddpd    ymm4,ymm3,ymm2
       vsubpd    ymm2,ymm3,ymm2
       vaddpd    ymm3,ymm4,ymm4
       vaddpd    ymm2,ymm2,ymm2
       vpermq    ymm4,ymm1,0C9
       vaddpd    ymm1,ymm4,ymm1
       vaddpd    ymm1,ymm1,ymm1
       vsubpd    ymm1,ymm0,ymm1
       vmovaps   xmm4,xmm1
       vmovaps   xmm5,xmm2
       vunpckhpd xmm4,xmm4,xmm4
       vmovsd    xmm4,xmm5,xmm4
       vinsertf128 ymm4,ymm2,xmm4,0
       vmovaps   xmm5,xmm4
       vmovaps   ymm16,ymm3
       vunpcklpd xmm5,xmm5,xmm16
       vinsertf128 ymm4,ymm4,xmm5,0
       vextractf128 xmm5,ymm1,1
       vmovaps   xmm16,xmm2
       vunpcklpd xmm5,xmm16,xmm5
       vinsertf128 ymm5,ymm2,xmm5,0
       vmovaps   xmm16,xmm3
       vextractf32x4 xmm17,ymm5,1
       vunpckhpd xmm16,xmm16,xmm16
       vmovsd    xmm16,xmm17,xmm16
       vinsertf32x4 ymm5,ymm5,xmm16,1
       vextractf128 xmm3,ymm3,1
       vmovaps   xmm16,xmm2
       vmovsd    xmm3,xmm16,xmm3
       vinsertf128 ymm2,ymm2,xmm3,0
       vextractf128 xmm3,ymm2,1
       vmovsd    xmm1,xmm3,xmm1
       vinsertf128 ymm1,ymm2,xmm1,1
       vmovdqu   ymm2,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+88],ymm2
       vmovups   ymm2,[rsp+88]
       cmp       eax,[r8+8]
       jae       short M00_L01
       shl       r9,7
       lea       r8,[r8+r9+10]
       vmovups   [r8],ymm4
       vmovups   [r8+20],ymm5
       vmovups   [r8+40],ymm1
       vmovups   [r8+60],ymm2
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,0A8
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 398
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Transform()
       sub       rsp,28
       xor       eax,eax
       vbroadcastsd ymm0,qword ptr [7FFB95D206F0]
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+8]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       mov       r10d,eax
       mov       r9,r10
       shl       r9,7
       lea       r8,[r8+r9+10]
       vmovups   ymm1,[r8]
       vmovups   ymm2,[r8+20]
       vmovups   ymm3,[r8+40]
       vmovups   ymm4,[r8+60]
       mov       r8,[rcx+18]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       shl       r10,5
       vmovups   ymm5,[r8+r10+10]
       vpermq    ymm16,ymm5,0C9
       vpermq    ymm17,ymm5,0FF
       vpermq    ymm18,ymm5,0D2
       vmulpd    ymm19,ymm16,ymm16
       vmulpd    ymm16,ymm16,ymm5
       vmulpd    ymm17,ymm18,ymm17
       vaddpd    ymm5,ymm16,ymm17
       vsubpd    ymm18,ymm16,ymm17
       vpermq    ymm5,ymm5,0D2
       vpermq    ymm16,ymm19,0C9
       vaddpd    ymm19,ymm16,ymm19
       vaddpd    ymm5,ymm5,ymm5
       vaddpd    ymm18,ymm18,ymm18
       vaddpd    ymm19,ymm19,ymm19
       vsubpd    ymm19,ymm0,ymm19
       vpermq    ymm16,ymm1,0D2
       vpermq    ymm17,ymm1,0C9
       vmulpd    ymm20,ymm19,ymm1
       vfmadd213pd ymm17,ymm18,ymm20
       vfmadd213pd ymm16,ymm5,ymm17
       vextractf128 xmm1,ymm1,1
       vextractf32x4 xmm17,ymm16,1
       vunpckhpd xmm1,xmm1,xmm1
       vunpcklpd xmm1,xmm17,xmm1
       vinsertf32x4 ymm1,ymm16,xmm1,1
       vpermq    ymm16,ymm2,0D2
       vpermq    ymm17,ymm2,0C9
       vmulpd    ymm20,ymm19,ymm2
       vfmadd213pd ymm17,ymm18,ymm20
       vfmadd213pd ymm16,ymm5,ymm17
       vextractf128 xmm2,ymm2,1
       vextractf32x4 xmm17,ymm16,1
       vunpckhpd xmm2,xmm2,xmm2
       vunpcklpd xmm2,xmm17,xmm2
       vinsertf32x4 ymm2,ymm16,xmm2,1
       vpermq    ymm16,ymm3,0D2
       vpermq    ymm17,ymm3,0C9
       vmulpd    ymm20,ymm19,ymm3
       vfmadd213pd ymm17,ymm18,ymm20
       vfmadd213pd ymm16,ymm5,ymm17
       vextractf128 xmm3,ymm3,1
       vextractf32x4 xmm17,ymm16,1
       vunpckhpd xmm3,xmm3,xmm3
       vunpcklpd xmm3,xmm17,xmm3
       vinsertf32x4 ymm3,ymm16,xmm3,1
       vpermq    ymm16,ymm4,0D2
       vpermq    ymm17,ymm4,0C9
       vmulpd    ymm19,ymm19,ymm4
       vfmadd231pd ymm19,ymm18,ymm17
       vfmadd213pd ymm5,ymm16,ymm19
       vextractf128 xmm4,ymm4,1
       vextractf32x4 xmm16,ymm5,1
       vunpckhpd xmm4,xmm4,xmm4
       vunpcklpd xmm4,xmm16,xmm4
       vinsertf128 ymm4,ymm5,xmm4,1
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rdx,[rdx+r9+10]
       vmovups   [rdx],ymm1
       vmovups   [rdx+20],ymm2
       vmovups   [rdx+40],ymm3
       vmovups   [rdx+60],ymm4
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 491
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Affine()
       sub       rsp,28
       xor       eax,eax
       vbroadcastsd ymm0,qword ptr [7FFB95D204F0]
       vmovsd    xmm1,qword ptr [7FFB95D204F0]
M00_L00:
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       mov       r10d,eax
       mov       r9,r10
       shl       r9,5
       vmovups   ymm2,[r8+r9+10]
       mov       r8,[rcx+20]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       lea       r9,[r10+r10*2]
       lea       r8,[r8+r9*8+10]
       vmovsd    xmm3,qword ptr [r8]
       vmovsd    xmm4,qword ptr [r8+8]
       vmovsd    xmm5,qword ptr [r8+10]
       mov       r8,[rcx+28]
       cmp       eax,[r8+8]
       jae       near ptr M00_L01
       lea       r8,[r8+r9*8+10]
       vmovsd    xmm16,qword ptr [r8]
       vmovsd    xmm17,qword ptr [r8+8]
       vmovsd    xmm18,qword ptr [r8+10]
       vpermq    ymm19,ymm2,0D2
       vpermq    ymm20,ymm2,0C9
       vmulpd    ymm20,ymm20,ymm2
       vpermq    ymm21,ymm2,0FF
       vmulpd    ymm19,ymm21,ymm19
       vmulpd    ymm2,ymm2,ymm2
       vaddpd    ymm21,ymm20,ymm19
       vsubpd    ymm19,ymm20,ymm19
       vaddpd    ymm20,ymm21,ymm21
       vaddpd    ymm19,ymm19,ymm19
       vpermq    ymm21,ymm2,0C9
       vaddpd    ymm2,ymm21,ymm2
       vaddpd    ymm2,ymm2,ymm2
       vsubpd    ymm2,ymm0,ymm2
       vmovaps   xmm21,xmm2
       vmovaps   xmm22,xmm19
       vunpckhpd xmm21,xmm21,xmm21
       vmovsd    xmm21,xmm22,xmm21
       vinsertf32x4 ymm21,ymm19,xmm21,0
       vmovaps   xmm22,xmm21
       vmovaps   ymm23,ymm20
       vunpcklpd xmm22,xmm22,xmm23
       vinsertf32x4 ymm21,ymm21,xmm22,0
       vextractf32x4 xmm22,ymm2,1
       vmovaps   xmm23,xmm19
       vunpcklpd xmm22,xmm23,xmm22
       vinsertf32x4 ymm22,ymm19,xmm22,0
       vmovaps   xmm23,xmm20
       vextractf32x4 xmm24,ymm22,1
       vunpckhpd xmm23,xmm23,xmm23
       vmovsd    xmm23,xmm24,xmm23
       vinsertf32x4 ymm22,ymm22,xmm23,1
       vextractf32x4 xmm20,ymm20,1
       vmovaps   xmm23,xmm19
       vmovsd    xmm20,xmm23,xmm20
       vinsertf32x4 ymm19,ymm19,xmm20,0
       vextractf32x4 xmm20,ymm19,1
       vmovsd    xmm2,xmm20,xmm2
       vinsertf32x4 ymm2,ymm19,xmm2,1
       vbroadcastsd ymm3,xmm3
       vmulpd    ymm21,ymm21,ymm3
       vbroadcastsd ymm3,xmm4
       vmulpd    ymm22,ymm22,ymm3
       vbroadcastsd ymm3,xmm5
       vmulpd    ymm2,ymm3,ymm2
       cmp       eax,[rdx+8]
       jae       short M00_L01
       shl       r10,7
       lea       rdx,[rdx+r10+10]
       vmovups   [rdx],ymm21
       vmovups   [rdx+20],ymm22
       vmovups   [rdx+40],ymm2
       vmovsd    qword ptr [rdx+60],xmm16
       vmovsd    qword ptr [rdx+68],xmm17
       vmovsd    qword ptr [rdx+70],xmm18
       vmovsd    qword ptr [rdx+78],xmm1
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 495
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].EqualEpsilon()
       sub       rsp,28
       mov       rax,[rcx+8]
       vbroadcastsd zmm0,qword ptr [7FFB95CCE288]
       vbroadcastsd zmm1,qword ptr [7FFB95CCE290]
       xor       ecx,ecx
M00_L00:
       mov       rdx,rax
       mov       r8d,[rdx+8]
       cmp       ecx,r8d
       jae       near ptr M00_L03
       mov       r10,rcx
       shl       r10,7
       lea       rdx,[rdx+r10+10]
       vmovups   zmm2,[rdx]
       vmovups   zmm3,[rdx+40]
       mov       rdx,rax
       inc       ecx
       cmp       ecx,r8d
       jae       short M00_L03
       mov       r8d,ecx
       shl       r8,7
       lea       rdx,[rdx+r8+10]
       vmovups   zmm4,[rdx]
       vmovups   zmm5,[rdx+40]
       vsubpd    zmm2,zmm2,zmm4
       vandpd    zmm2,zmm2,zmm0
       vcmplepd  k1,zmm2,zmm1
       kortestb  k1,k1
       jae       short M00_L02
       vsubpd    zmm2,zmm3,zmm5
       vandpd    zmm2,zmm2,zmm0
       vcmplepd  k1,zmm2,zmm1
       kortestb  k1,k1
       setb      dl
       movzx     edx,dl
M00_L01:
       mov       ecx,ecx
       cmp       ecx,1869F
       jl        near ptr M00_L00
       mov       eax,edx
       vzeroupper
       add       rsp,28
       ret
M00_L02:
       xor       edx,edx
       jmp       short M00_L01
M00_L03:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 194
```
