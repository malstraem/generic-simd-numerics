## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method       | Mean     | Error   | StdDev  | Code Size |
|------------- |---------:|--------:|--------:|----------:|
| Add          | 238.8 μs | 3.29 μs | 3.07 μs |     126 B |
| Subtract     | 230.6 μs | 3.44 μs | 3.22 μs |     126 B |
| Multiply     | 303.7 μs | 5.57 μs | 4.65 μs |     345 B |
| Transpose    | 220.9 μs | 4.25 μs | 4.17 μs |     172 B |
| Determinant  | 185.3 μs | 1.28 μs | 1.06 μs |     232 B |
| Invert       | 717.9 μs | 5.73 μs | 4.78 μs |     685 B |
| Rotation     | 254.9 μs | 1.35 μs | 1.13 μs |     306 B |
| Transform    | 482.6 μs | 9.17 μs | 8.58 μs |     484 B |
| Affine       | 308.7 μs | 2.62 μs | 2.19 μs |     483 B |
| EqualEpsilon | 144.0 μs | 1.58 μs | 1.40 μs |     160 B |

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Double, System.Private.CoreLib]].Add()
       mov       rax,132F2000C18
       mov       rax,[rax]
       mov       rcx,132F2000C20
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,7
       lea       r10,[rax+r8+10]
       vmovups   zmm0,[r10]
       vmovups   zmm1,[r10+40]
       inc       edx
       mov       r10d,edx
       shl       r10,7
       lea       r10,[rax+r10+10]
       vmovups   zmm2,[r10]
       vmovups   zmm3,[r10+40]
       lea       r8,[rcx+r8+10]
       vaddpd    zmm0,zmm0,zmm2
       vmovups   [r8],zmm0
       vaddpd    zmm0,zmm1,zmm3
       vmovups   [r8+40],zmm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 126
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Double, System.Private.CoreLib]].Subtract()
       mov       rax,1D855800C18
       mov       rax,[rax]
       mov       rcx,1D855800C20
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,7
       lea       r10,[rax+r8+10]
       vmovups   zmm0,[r10]
       vmovups   zmm1,[r10+40]
       inc       edx
       mov       r10d,edx
       shl       r10,7
       lea       r10,[rax+r10+10]
       vmovups   zmm2,[r10]
       vmovups   zmm3,[r10+40]
       lea       r8,[rcx+r8+10]
       vsubpd    zmm0,zmm0,zmm2
       vmovups   [r8],zmm0
       vsubpd    zmm0,zmm1,zmm3
       vmovups   [r8+40],zmm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 126
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,2AE23800C18
       mov       rax,[rax]
       mov       rcx,2AE23800C20
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,7
       lea       r10,[rax+r8+10]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vmovups   ymm2,[r10+40]
       vmovups   ymm3,[r10+60]
       inc       edx
       mov       r10d,edx
       shl       r10,7
       lea       r10,[rax+r10+10]
       vmovups   ymm4,[r10]
       vmovups   ymm5,[r10+20]
       vmovups   ymm16,[r10+40]
       vmovups   ymm17,[r10+60]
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
       lea       r8,[rcx+r8+10]
       vmovups   [r8],ymm0
       vmovups   [r8+20],ymm1
       vmovups   [r8+40],ymm2
       vmovups   [r8+60],ymm17
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 345
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Double, System.Private.CoreLib]].Transpose()
       mov       rax,234E3800C18
       mov       rax,[rax]
       vmovups   zmm0,[7FFDDA92EA80]
       vmovups   zmm1,[7FFDDA92EAC0]
       vmovups   zmm2,[7FFDDA92EB00]
       vmovups   zmm3,[7FFDDA92EB40]
       mov       rcx,234E3800C20
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       nop       dword ptr [rax]
M00_L00:
       lea       r10,[rax+rdx]
       vmovups   zmm4,[r10]
       vmovups   zmm5,[r10+40]
       vpermq    zmm4,zmm0,zmm4
       vpermq    zmm5,zmm0,zmm5
       vmovaps   zmm16,zmm4
       vpermt2pd zmm16,zmm1,zmm5
       vpermq    zmm16,zmm2,zmm16
       vpermt2pd zmm4,zmm3,zmm5
       vpermq    zmm4,zmm2,zmm4
       lea       r10,[rcx+rdx]
       vmovups   [r10],zmm16
       vmovups   [r10+40],zmm4
       add       rdx,80
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 172
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Double, System.Private.CoreLib]].Determinant()
       sub       rsp,18
       vmovaps   [rsp],xmm6
       mov       rax,1D77E400C18
       mov       rax,[rax]
       mov       rcx,1D77E400C28
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       mov       r10,rdx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vmovups   ymm2,[r10+40]
       vmovups   ymm3,[r10+60]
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
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp]
       add       rsp,18
       ret
; Total bytes of code 232
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Invert()
       sub       rsp,28
       vmovaps   [rsp+10],xmm6
       vmovaps   [rsp],xmm7
       mov       rax,1A3C4C00C00
       mov       rax,[rax]
       mov       rcx,1A3C4C00C20
       mov       rcx,[rcx]
       vbroadcastsd ymm0,qword ptr [7FFDDA932590]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovups   ymm1,[r10]
       vmovups   ymm2,[r10+20]
       vmovups   ymm3,[r10+40]
       vmovups   ymm4,[r10+60]
       lea       r10,[rcx+rdx]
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
       vandps    xmm20,xmm19,[7FFDDA9325A0]
       vmovsd    xmm21,qword ptr [7FFDDA9325B0]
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
       vbroadcastsd ymm2,qword ptr [7FFDDA9325B8]
       vdivpd    ymm1,ymm2,ymm1
       vmulpd    ymm17,ymm17,ymm1
       vmulpd    ymm5,ymm5,ymm1
       vmulpd    ymm16,ymm16,ymm1
       vmulpd    ymm18,ymm18,ymm1
       vmovups   ymm3,[7FFDDA9325C0]
       vmovaps   ymm1,ymm17
       vpermt2pd ymm1,ymm3,ymm5
       vmovups   ymm2,[7FFDDA9325E0]
       vmovaps   ymm4,ymm17
       vpermt2pd ymm4,ymm2,ymm5
       vpermi2pd ymm3,ymm16,ymm18
       vmovaps   ymm5,ymm16
       vpermt2pd ymm5,ymm2,ymm18
       vinsertf128 ymm2,ymm1,xmm3,1
       vmovups   [r10],ymm2
       vextractf128 xmm1,ymm1,1
       vinsertf128 ymm1,ymm3,xmm1,0
       vmovups   [r10+20],ymm1
       vinsertf128 ymm1,ymm4,xmm5,1
       vmovups   [r10+40],ymm1
       vextractf128 xmm1,ymm4,1
       vinsertf128 ymm1,ymm5,xmm1,0
       vmovups   [r10+60],ymm1
M00_L01:
       add       rdx,80
       dec       r8d
       jne       near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+10]
       vmovaps   xmm7,[rsp]
       add       rsp,28
       ret
; Total bytes of code 685
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Rotation()
       mov       rax,23ED6400BF8
       mov       rax,[rax]
       vbroadcastsd ymm0,qword ptr [7FFDDA940A18]
       mov       rcx,23ED6400C20
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   ymm1,[rax+rdx+10]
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
       lea       r10,[rcx+rdx*4+10]
       vmovups   [r10],ymm4
       vmovups   [r10+20],ymm5
       vmovups   [r10+40],ymm1
       vmovups   ymm1,[7FFDDA940A20]
       vmovups   [r10+60],ymm1
       add       rdx,20
       dec       r8d
       jne       near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 306
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Transform()
       mov       rax,235C9400C18
       mov       rax,[rax]
       mov       rcx,235C9400BF8
       mov       rcx,[rcx]
       vbroadcastsd ymm0,qword ptr [7FFDDA9505E8]
       mov       rdx,235C9400C20
       mov       rdx,[rdx]
       xor       r8d,r8d
       mov       r10d,186A0
M00_L00:
       lea       r9,[r8*4]
       lea       r11,[rax+r9+10]
       vmovups   ymm1,[r11]
       vmovups   ymm2,[r11+20]
       vmovups   ymm3,[r11+40]
       vmovups   ymm4,[r11+60]
       vmovups   ymm5,[rcx+r8+10]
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
       lea       r9,[rdx+r9+10]
       vmovups   [r9],ymm1
       vmovups   [r9+20],ymm2
       vmovups   [r9+40],ymm3
       vmovups   [r9+60],ymm4
       add       r8,20
       dec       r10d
       jne       near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 484
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].Affine()
       push      rbx
       xor       eax,eax
       mov       rcx,23EE7800BF8
       mov       rcx,[rcx]
       mov       rdx,23EE7800C08
       mov       rdx,[rdx]
       mov       r8,23EE7800C10
       mov       r8,[r8]
       vbroadcastsd ymm0,qword ptr [7FFDDA9308A8]
       mov       r10,23EE7800C20
       mov       r10,[r10]
       vmovsd    xmm1,qword ptr [7FFDDA9308A8]
M00_L00:
       mov       r9d,eax
       mov       r11,r9
       shl       r11,5
       vmovups   ymm2,[rcx+r11+10]
       lea       r11,[r9+r9*2]
       lea       rbx,[rdx+r11*8+10]
       vmovsd    xmm3,qword ptr [rbx]
       vmovsd    xmm4,qword ptr [rbx+8]
       vmovsd    xmm5,qword ptr [rbx+10]
       lea       r11,[r8+r11*8+10]
       vmovsd    xmm16,qword ptr [r11]
       vmovsd    xmm17,qword ptr [r11+8]
       vmovsd    xmm18,qword ptr [r11+10]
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
       shl       r9,7
       lea       r9,[r10+r9+10]
       vmovups   [r9],ymm21
       vmovups   [r9+20],ymm22
       vmovups   [r9+40],ymm2
       vmovsd    qword ptr [r9+60],xmm16
       vmovsd    qword ptr [r9+68],xmm17
       vmovsd    qword ptr [r9+70],xmm18
       vmovsd    qword ptr [r9+78],xmm1
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       vzeroupper
       pop       rbx
       ret
; Total bytes of code 483
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Double, System.Private.CoreLib]].EqualEpsilon()
       mov       rax,223DC000C18
       mov       rax,[rax]
       vbroadcastsd zmm0,qword ptr [7FFDDA92E1A8]
       vbroadcastsd zmm1,qword ptr [7FFDDA92E1B0]
       xor       ecx,ecx
M00_L00:
       mov       rdx,rcx
       shl       rdx,7
       lea       rdx,[rax+rdx+10]
       vmovups   zmm2,[rdx]
       vmovups   zmm3,[rdx+40]
       inc       ecx
       mov       edx,ecx
       shl       rdx,7
       lea       rdx,[rax+rdx+10]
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
       jl        short M00_L00
       mov       eax,edx
       vzeroupper
       ret
M00_L02:
       xor       edx,edx
       jmp       short M00_L01
; Total bytes of code 160
```
