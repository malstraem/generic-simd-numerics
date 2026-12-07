## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean     | Error   | StdDev   | Median   | Code Size |
|------------ |---------:|--------:|---------:|---------:|----------:|
| Add         | 278.6 μs | 5.59 μs | 16.21 μs | 273.3 μs |     144 B |
| Subtract    | 276.8 μs | 5.20 μs | 14.05 μs | 270.9 μs |     144 B |
| Multiply    | 353.7 μs | 0.81 μs |  0.72 μs | 353.7 μs |     441 B |
| Transpose   | 245.1 μs | 1.21 μs |  1.13 μs | 244.9 μs |     173 B |
| Determinant | 183.1 μs | 0.29 μs |  0.26 μs | 183.1 μs |     264 B |

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Int64, System.Private.CoreLib]].Add()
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
       vpaddq    zmm0,zmm0,zmm2
       vmovups   [rax],zmm0
       vpaddq    zmm0,zmm1,zmm3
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
; System.Numerics.Bench.StressMat44I`1[[System.Int64, System.Private.CoreLib]].Subtract()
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
       vpsubq    zmm0,zmm0,zmm2
       vmovups   [rax],zmm0
       vpsubq    zmm0,zmm1,zmm3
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
; System.Numerics.Bench.StressMat44I`1[[System.Int64, System.Private.CoreLib]].Multiply()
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
       vpermq    ymm18,ymm0,55
       vpmullq   ymm18,ymm18,ymm5
       vpermq    ymm19,ymm0,0
       vpmullq   ymm19,ymm19,ymm4
       vpaddq    ymm18,ymm19,ymm18
       vpermq    ymm19,ymm0,0AA
       vpmullq   ymm19,ymm19,ymm16
       vpaddq    ymm18,ymm18,ymm19
       vpermq    ymm0,ymm0,0FF
       vpmullq   ymm0,ymm0,ymm17
       vpaddq    ymm0,ymm18,ymm0
       vpermq    ymm18,ymm1,55
       vpmullq   ymm18,ymm18,ymm5
       vpermq    ymm19,ymm1,0
       vpmullq   ymm19,ymm19,ymm4
       vpaddq    ymm18,ymm19,ymm18
       vpermq    ymm19,ymm1,0AA
       vpmullq   ymm19,ymm19,ymm16
       vpaddq    ymm18,ymm18,ymm19
       vpermq    ymm1,ymm1,0FF
       vpmullq   ymm1,ymm1,ymm17
       vpaddq    ymm1,ymm18,ymm1
       vpermq    ymm18,ymm2,55
       vpmullq   ymm18,ymm18,ymm5
       vpermq    ymm19,ymm2,0
       vpmullq   ymm19,ymm19,ymm4
       vpaddq    ymm18,ymm19,ymm18
       vpermq    ymm19,ymm2,0AA
       vpmullq   ymm19,ymm19,ymm16
       vpaddq    ymm18,ymm18,ymm19
       vpermq    ymm2,ymm2,0FF
       vpmullq   ymm2,ymm2,ymm17
       vpaddq    ymm2,ymm18,ymm2
       vpermq    ymm18,ymm3,55
       vpmullq   ymm5,ymm18,ymm5
       vpermq    ymm18,ymm3,0
       vpmullq   ymm4,ymm18,ymm4
       vpaddq    ymm4,ymm4,ymm5
       vpermq    ymm5,ymm3,0AA
       vpmullq   ymm5,ymm5,ymm16
       vpaddq    ymm4,ymm4,ymm5
       vpermq    ymm3,ymm3,0FF
       vpmullq   ymm3,ymm3,ymm17
       vpaddq    ymm3,ymm4,ymm3
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rax,[rdx+r11+10]
       vmovups   [rax],ymm0
       vmovups   [rax+20],ymm1
       vmovups   [rax+40],ymm2
       vmovups   [rax+60],ymm3
       mov       eax,r10d
       cmp       eax,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 441
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Int64, System.Private.CoreLib]].Transpose()
       sub       rsp,28
       vmovups   zmm0,[7FF7D578E6C0]
       vmovups   zmm1,[7FF7D578E700]
       vmovups   zmm2,[7FF7D578E740]
       vmovups   zmm3,[7FF7D578E780]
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
       vmovaps   zmm16,zmm4
       vpermt2q  zmm16,zmm1,zmm5
       vpermq    zmm16,zmm2,zmm16
       vpermt2q  zmm4,zmm3,zmm5
       vpermq    zmm4,zmm2,zmm4
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rdx,[rdx+r10+10]
       vmovups   [rdx],zmm16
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
; System.Numerics.Bench.StressMat44I`1[[System.Int64, System.Private.CoreLib]].Determinant()
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       xor       eax,eax
       mov       rcx,[rcx+8]
       mov       rdx,1AC9D800BF0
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
       vpmullq   ymm4,ymm2,ymm3
       vpermilpd ymm4,ymm4,5
       vperm2f128 ymm5,ymm4,ymm4,1
       vpsubq    ymm4,ymm5,ymm4
       vpmullq   ymm4,ymm4,ymm1
       vpmullq   ymm5,ymm1,ymm2
       vpermilpd ymm5,ymm5,5
       vperm2f128 ymm6,ymm5,ymm5,1
       vpsubq    ymm5,ymm5,ymm6
       vpmullq   ymm5,ymm5,ymm3
       vpaddq    ymm4,ymm5,ymm4
       vperm2f128 ymm1,ymm1,ymm1,1
       vpmullq   ymm1,ymm1,ymm3
       vpermilpd ymm5,ymm1,5
       vperm2f128 ymm1,ymm5,ymm5,1
       vpsubq    ymm1,ymm5,ymm1
       vperm2f128 ymm2,ymm2,ymm2,1
       vpmullq   ymm1,ymm2,ymm1
       vpaddq    ymm1,ymm1,ymm4
       vpmullq   ymm0,ymm1,ymm0
       vextracti128 xmm1,ymm0,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       mov       [rdx+r10*8+10],r8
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
; Total bytes of code 264
```
