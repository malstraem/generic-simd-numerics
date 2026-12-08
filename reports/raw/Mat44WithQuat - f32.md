## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method       | Mean      | Error    | StdDev   | Code Size |
|------------- |----------:|---------:|---------:|----------:|
| Add          | 102.10 μs | 0.762 μs | 0.595 μs |      93 B |
| Subtract     | 102.54 μs | 1.959 μs | 1.832 μs |      93 B |
| Multiply     | 197.92 μs | 1.116 μs | 0.932 μs |     338 B |
| Transpose    | 103.64 μs | 0.261 μs | 0.204 μs |      75 B |
| Determinant  | 172.59 μs | 0.878 μs | 0.733 μs |     214 B |
| Invert       | 521.37 μs | 2.018 μs | 1.576 μs |     569 B |
| Rotation     | 170.86 μs | 1.738 μs | 1.451 μs |     218 B |
| Transform    | 278.61 μs | 1.361 μs | 1.062 μs |     408 B |
| Affine       | 225.38 μs | 1.973 μs | 1.845 μs |     356 B |
| EqualEpsilon |  74.61 μs | 0.841 μs | 0.656 μs |     115 B |

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Single, System.Private.CoreLib]].Add()
       mov       rax,16B87C00C18
       mov       rax,[rax]
       mov       rcx,16B87C00C20
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,6
       vmovups   zmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,6
       vaddps    zmm0,zmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],zmm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 93
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Single, System.Private.CoreLib]].Subtract()
       mov       rax,22646C00C18
       mov       rax,[rax]
       mov       rcx,22646C00C20
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,6
       vmovups   zmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,6
       vsubps    zmm0,zmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],zmm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 93
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,1D647C00C18
       mov       rax,[rax]
       mov       rcx,1D647C00C20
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
       lea       r8,[rcx+r8+10]
       vmovups   [r8],xmm0
       vmovups   [r8+10],xmm1
       vmovups   [r8+20],xmm2
       vmovups   [r8+30],xmm17
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 338
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Single, System.Private.CoreLib]].Transpose()
       mov       rax,18EBB000C18
       mov       rax,[rax]
       vmovups   zmm0,[7FFDDA91E2C0]
       mov       rcx,18EBB000C20
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       nop
M00_L00:
       vpermd    zmm1,zmm0,[rax+rdx]
       vmovups   [rcx+rdx],zmm1
       add       rdx,40
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 75
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Single, System.Private.CoreLib]].Determinant()
       mov       rax,14972800C18
       mov       rax,[rax]
       mov       rcx,14972800C28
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
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 214
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Invert()
       mov       rax,13647800C00
       mov       rax,[rax]
       mov       rcx,13647800C20
       mov       rcx,[rcx]
       vbroadcastss xmm0,dword ptr [7FFDDA9215BC]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovups   xmm1,[r10]
       vmovups   xmm2,[r10+10]
       vmovups   xmm3,[r10+20]
       vmovups   xmm4,[r10+30]
       lea       r10,[rcx+rdx]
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
       vandps    xmm20,xmm19,[7FFDDA9215C0]
       vmovss    xmm21,dword ptr [7FFDDA9215D0]
       vucomiss  xmm21,xmm20
       jae       near ptr M00_L01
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
       vmulps    xmm20,xmm3,xmm1
       vpermilps xmm20,xmm20,0B1
       vfmadd231ps xmm5,xmm20,xmm4
       vfnmadd231ps xmm16,xmm20,xmm2
       vpermilps xmm20,xmm20,4E
       vfnmadd213ps xmm4,xmm20,xmm5
       vmovaps   xmm5,xmm4
       vfmadd213ps xmm2,xmm20,xmm16
       vmovaps   xmm16,xmm2
       vbroadcastss xmm3,xmm19
       vbroadcastss xmm1,dword ptr [7FFDDA9215D4]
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
       vmovups   [r10],xmm5
       vmovhlps  xmm1,xmm3,xmm1
       vmovups   [r10+10],xmm1
       vmovlhps  xmm1,xmm2,xmm4
       vmovups   [r10+20],xmm1
       vmovhlps  xmm1,xmm4,xmm2
       vmovups   [r10+30],xmm1
M00_L01:
       add       rdx,40
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 569
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Rotation()
       mov       rax,29057800BF8
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FFDDA92025C]
       mov       rcx,29057800C20
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm1,[rax+rdx+10]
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
       lea       r10,[rcx+rdx*4+10]
       vmovups   [r10],xmm4
       vmovups   [r10+10],xmm5
       vmovups   [r10+20],xmm1
       vmovups   xmm1,[7FFDDA920260]
       vmovups   [r10+30],xmm1
       add       rdx,10
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 218
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Transform()
       mov       rax,28F15000C18
       mov       rax,[rax]
       mov       rcx,28F15000BF8
       mov       rcx,[rcx]
       vbroadcastss xmm0,dword ptr [7FFDDA910058]
       mov       rdx,28F15000C20
       mov       rdx,[rdx]
       xor       r8d,r8d
       mov       r10d,186A0
M00_L00:
       lea       r9,[r8*4]
       lea       r11,[rax+r9+10]
       vmovups   xmm1,[r11]
       vmovups   xmm2,[r11+10]
       vmovups   xmm3,[r11+20]
       vmovups   xmm4,[r11+30]
       vmovups   xmm5,[rcx+r8+10]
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
       lea       r9,[rdx+r9+10]
       vmovups   [r9],xmm1
       vmovups   [r9+10],xmm2
       vmovups   [r9+20],xmm3
       vmovups   [r9+30],xmm4
       add       r8,10
       dec       r10d
       jne       near ptr M00_L00
       ret
; Total bytes of code 408
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].Affine()
       xor       eax,eax
       mov       rcx,1408FC00BF8
       mov       rcx,[rcx]
       mov       rdx,1408FC00C08
       mov       rdx,[rdx]
       mov       r8,1408FC00C10
       mov       r8,[r8]
       vmovss    xmm0,dword ptr [7FFDDA950984]
       vbroadcastss xmm1,dword ptr [7FFDDA950984]
       mov       r10,1408FC00C20
       mov       r10,[r10]
M00_L00:
       mov       r9d,eax
       mov       r11,r9
       shl       r11,4
       vmovups   xmm2,[rcx+r11+10]
       lea       r11,[r9+r9*2]
       vmovsd    xmm3,qword ptr [rdx+r11*4+10]
       vinsertps xmm3,xmm3,dword ptr [rdx+r11*4+18],28
       vmovsd    xmm4,qword ptr [r8+r11*4+10]
       vinsertps xmm4,xmm4,dword ptr [r8+r11*4+18],28
       vinsertps xmm4,xmm4,xmm0,30
       vpshufd   xmm5,xmm2,0D2
       vpshufd   xmm16,xmm2,0C9
       vmulps    xmm16,xmm16,xmm2
       vpshufd   xmm17,xmm2,0FF
       vmulps    xmm5,xmm17,xmm5
       vmulps    xmm2,xmm2,xmm2
       vaddps    xmm17,xmm16,xmm5
       vsubps    xmm5,xmm16,xmm5
       vaddps    xmm16,xmm17,xmm17
       vaddps    xmm5,xmm5,xmm5
       vpshufd   xmm17,xmm2,0C9
       vaddps    xmm2,xmm17,xmm2
       vaddps    xmm2,xmm2,xmm2
       vsubps    xmm2,xmm1,xmm2
       vmovshdup xmm17,xmm2
       vinsertps xmm17,xmm5,xmm17,0
       vmovaps   xmm18,xmm16
       vinsertps xmm17,xmm17,xmm18,10
       vunpckhps xmm18,xmm2,xmm2
       vinsertps xmm18,xmm5,xmm18,10
       vmovshdup xmm19,xmm16
       vinsertps xmm18,xmm18,xmm19,20
       vunpckhps xmm16,xmm16,xmm16
       vinsertps xmm5,xmm5,xmm16,0
       vinsertps xmm2,xmm5,xmm2,20
       vpshufd   xmm5,xmm3,0
       vmulps    xmm17,xmm17,xmm5
       vpshufd   xmm5,xmm3,55
       vmulps    xmm18,xmm18,xmm5
       vpshufd   xmm3,xmm3,0AA
       vmulps    xmm2,xmm3,xmm2
       shl       r9,6
       lea       r9,[r10+r9+10]
       vmovups   [r9],xmm17
       vmovups   [r9+10],xmm18
       vmovups   [r9+20],xmm2
       vmovups   [r9+30],xmm4
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       ret
; Total bytes of code 356
```

```assembly
; System.Numerics.Bench.StressMat44WithQuat`1[[System.Single, System.Private.CoreLib]].EqualEpsilon()
       mov       rax,208D6C00C18
       mov       rax,[rax]
       vbroadcastss zmm0,dword ptr [7FFDDA92DB98]
       vbroadcastss zmm1,dword ptr [7FFDDA92DB9C]
       xor       ecx,ecx
M00_L00:
       mov       rdx,rcx
       shl       rdx,6
       vmovups   zmm2,[rax+rdx+10]
       inc       ecx
       mov       edx,ecx
       shl       rdx,6
       vmovups   zmm3,[rax+rdx+10]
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
       ret
; Total bytes of code 115
```
