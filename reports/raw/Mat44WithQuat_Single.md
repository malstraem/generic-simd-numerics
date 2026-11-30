## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method       | Mean      | Error    | StdDev   | Code Size |
|------------- |----------:|---------:|---------:|----------:|
| Add          | 116.35 μs | 0.294 μs | 0.275 μs |     118 B |
| Subtract     | 116.37 μs | 0.332 μs | 0.294 μs |     118 B |
| Multiply     | 227.37 μs | 0.353 μs | 0.330 μs |     363 B |
| Transpose    | 112.16 μs | 0.266 μs | 0.249 μs |      92 B |
| Determinant  | 173.87 μs | 2.133 μs | 1.996 μs |     230 B |
| Invert       | 536.06 μs | 3.180 μs | 2.819 μs |     585 B |
| Rotation     | 183.15 μs | 1.809 μs | 1.692 μs |     285 B |
| Transform    | 299.34 μs | 0.221 μs | 0.196 μs |     415 B |
| Affine       | 241.00 μs | 0.282 μs | 0.264 μs |     404 B |
| EqualEpsilon |  75.35 μs | 1.090 μs | 1.020 μs |     141 B |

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
       sub       rsp,28
       vbroadcastss xmm0,dword ptr [7FFB95D0154C]
       xor       eax,eax
       jmp       near ptr M00_L02
M00_L00:
       vmulps    xmm18,xmm18,xmm1
       vpermilps xmm18,xmm18,4E
       vxorps    xmm18,xmm18,xmm0
       vmulps    xmm20,xmm2,xmm1
       vpermilps xmm20,xmm20,0B1
       vfmadd231ps xmm18,xmm20,xmm4
       vfmsub231ps xmm16,xmm20,xmm3
       vpermilps xmm20,xmm20,4E
       vfmsub231ps xmm18,xmm20,xmm4
       vfnmadd231ps xmm16,xmm20,xmm3
       vmulps    xmm20,xmm4,xmm1
       vpermilps xmm20,xmm20,0B1
       vfnmadd231ps xmm5,xmm20,xmm3
       vfmadd231ps xmm18,xmm20,xmm2
       vpermilps xmm20,xmm20,4E
       vfmadd231ps xmm5,xmm20,xmm3
       vfnmadd231ps xmm18,xmm20,xmm2
       vmulps    xmm20,xmm1,xmm3
       vpermilps xmm20,xmm20,0B1
       vfmadd231ps xmm5,xmm20,xmm4
       vfnmadd231ps xmm16,xmm20,xmm2
       vpermilps xmm20,xmm20,4E
       vfnmadd213ps xmm4,xmm20,xmm5
       vmovaps   xmm5,xmm4
       vfmadd213ps xmm2,xmm20,xmm16
       vmovaps   xmm16,xmm2
       vbroadcastss xmm3,xmm19
       vbroadcastss xmm1,dword ptr [7FFB95D01550]
       vdivps    xmm1,xmm1,xmm3
       vmulps    xmm17,xmm17,xmm1
       vmulps    xmm5,xmm5,xmm1
       vmulps    xmm18,xmm18,xmm1
       vmulps    xmm16,xmm16,xmm1
       vunpcklps xmm1,xmm17,xmm5
       vunpckhps xmm2,xmm17,xmm5
       vunpcklps xmm3,xmm18,xmm16
       vunpckhps xmm4,xmm18,xmm16
       vmovlhps  xmm5,xmm1,xmm3
       vmovups   [rdx],xmm5
       vmovhlps  xmm1,xmm3,xmm1
       vmovups   [rdx+10],xmm1
       vmovlhps  xmm1,xmm2,xmm4
       vmovups   [rdx+20],xmm1
       vmovhlps  xmm1,xmm4,xmm2
       vmovups   [rdx+30],xmm1
M00_L01:
       inc       eax
       cmp       eax,186A0
       jge       near ptr M00_L03
M00_L02:
       mov       rdx,[rcx+30]
       cmp       eax,[rdx+8]
       jae       near ptr M00_L04
       mov       r8,rax
       shl       r8,6
       lea       rdx,[rdx+r8+10]
       vmovups   xmm1,[rdx]
       vmovups   xmm2,[rdx+10]
       vmovups   xmm3,[rdx+20]
       vmovups   xmm4,[rdx+30]
       mov       rdx,[rcx+10]
       cmp       eax,[rdx+8]
       jae       near ptr M00_L04
       lea       rdx,[rdx+r8+10]
       vpermilps xmm2,xmm2,4E
       vpermilps xmm4,xmm4,4E
       vmulps    xmm5,xmm4,xmm3
       vpermilps xmm5,xmm5,0B1
       vpermilps xmm16,xmm5,4E
       vsubps    xmm16,xmm16,xmm5
       vmulps    xmm17,xmm16,xmm2
       vmulps    xmm5,xmm16,xmm1
       vpermilps xmm5,xmm5,4E
       vmulps    xmm16,xmm2,xmm3
       vpermilps xmm16,xmm16,0B1
       vpermilps xmm18,xmm16,4E
       vsubps    xmm16,xmm16,xmm18
       vfmadd231ps xmm17,xmm16,xmm4
       vmulps    xmm16,xmm16,xmm1
       vpermilps xmm16,xmm16,4E
       vxorps    xmm16,xmm16,xmm0
       vpermilps xmm18,xmm2,4E
       vmulps    xmm18,xmm18,xmm4
       vpermilps xmm18,xmm18,0B1
       vpermilps xmm19,xmm18,4E
       vsubps    xmm18,xmm18,xmm19
       vpermilps xmm3,xmm3,4E
       vfmadd231ps xmm17,xmm18,xmm3
       vmulps    xmm19,xmm17,xmm1
       vpermilps xmm20,xmm19,0B1
       vaddps    xmm19,xmm20,xmm19
       vpermilps xmm20,xmm19,4E
       vaddps    xmm19,xmm20,xmm19
       vandps    xmm20,xmm19,[7FFB95D01560]
       vmovss    xmm21,dword ptr [7FFB95D01570]
       vucomiss  xmm21,xmm20
       jae       near ptr M00_L01
       jmp       near ptr M00_L00
M00_L03:
       add       rsp,28
       ret
M00_L04:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 585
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

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].EqualEpsilon()
       sub       rsp,28
       mov       rax,[rcx+8]
       vbroadcastss zmm0,dword ptr [7FFB95CDE0F0]
       vbroadcastss zmm1,dword ptr [7FFB95CDE0F4]
       xor       ecx,ecx
M00_L00:
       mov       rdx,rax
       mov       r8d,[rdx+8]
       cmp       ecx,r8d
       jae       short M00_L01
       mov       r10,rcx
       shl       r10,6
       vmovups   zmm2,[rdx+r10+10]
       mov       rdx,rax
       inc       ecx
       cmp       ecx,r8d
       jae       short M00_L01
       mov       r8d,ecx
       shl       r8,6
       vmovups   zmm3,[rdx+r8+10]
       vsubps    zmm2,zmm2,zmm3
       vandps    zmm2,zmm2,zmm0
       vcmpleps  k1,zmm2,zmm1
       kortestw  k1,k1
       setb      dl
       movzx     edx,dl
       cmp       ecx,1869F
       jl        short M00_L00
       mov       eax,edx
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 141
```
