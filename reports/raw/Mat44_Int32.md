## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method      | Mean     | Error   | StdDev  | Code Size |
|------------ |---------:|--------:|--------:|----------:|
| Add         | 119.1 μs | 0.42 μs | 0.39 μs |     118 B |
| Subtract    | 121.0 μs | 1.27 μs | 1.18 μs |     118 B |
| Multiply    | 262.8 μs | 0.69 μs | 0.58 μs |     433 B |
| Transpose   | 101.4 μs | 0.23 μs | 0.20 μs |      92 B |
| Determinant | 171.2 μs | 1.04 μs | 0.97 μs |     244 B |

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Int32, System.Private.CoreLib]].Add()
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
       vpaddd    zmm0,zmm0,[r10+r11+10]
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
; System.Numerics.Bench.StressMat44I`1[[System.Int32, System.Private.CoreLib]].Subtract()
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
       vpsubd    zmm0,zmm0,[r10+r11+10]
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
; System.Numerics.Bench.StressMat44I`1[[System.Int32, System.Private.CoreLib]].Multiply()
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
       vpshufd   xmm18,xmm0,55
       vpmulld   xmm18,xmm18,xmm5
       vpshufd   xmm19,xmm0,0
       vpmulld   xmm19,xmm19,xmm4
       vpaddd    xmm18,xmm19,xmm18
       vpshufd   xmm19,xmm0,0AA
       vpmulld   xmm19,xmm19,xmm16
       vpaddd    xmm18,xmm18,xmm19
       vpshufd   xmm0,xmm0,0FF
       vpmulld   xmm0,xmm17,xmm0
       vpaddd    xmm0,xmm18,xmm0
       vpshufd   xmm18,xmm1,55
       vpmulld   xmm18,xmm18,xmm5
       vpshufd   xmm19,xmm1,0
       vpmulld   xmm19,xmm19,xmm4
       vpaddd    xmm18,xmm19,xmm18
       vpshufd   xmm19,xmm1,0AA
       vpmulld   xmm19,xmm19,xmm16
       vpaddd    xmm18,xmm18,xmm19
       vpshufd   xmm1,xmm1,0FF
       vpmulld   xmm1,xmm17,xmm1
       vpaddd    xmm1,xmm18,xmm1
       vpshufd   xmm18,xmm2,55
       vpmulld   xmm18,xmm18,xmm5
       vpshufd   xmm19,xmm2,0
       vpmulld   xmm19,xmm19,xmm4
       vpaddd    xmm18,xmm19,xmm18
       vpshufd   xmm19,xmm2,0AA
       vpmulld   xmm19,xmm19,xmm16
       vpaddd    xmm18,xmm18,xmm19
       vpshufd   xmm2,xmm2,0FF
       vpmulld   xmm2,xmm17,xmm2
       vpaddd    xmm2,xmm18,xmm2
       vpshufd   xmm18,xmm3,55
       vpmulld   xmm5,xmm18,xmm5
       vpshufd   xmm18,xmm3,0
       vpmulld   xmm4,xmm18,xmm4
       vpaddd    xmm4,xmm4,xmm5
       vpshufd   xmm5,xmm3,0AA
       vpmulld   xmm5,xmm16,xmm5
       vpaddd    xmm4,xmm4,xmm5
       vpshufd   xmm3,xmm3,0FF
       vpmulld   xmm3,xmm17,xmm3
       vpaddd    xmm3,xmm4,xmm3
       cmp       eax,[rdx+8]
       jae       short M00_L01
       lea       rax,[rdx+r11+10]
       vmovups   [rax],xmm0
       vmovups   [rax+10],xmm1
       vmovups   [rax+20],xmm2
       vmovups   [rax+30],xmm3
       mov       eax,r10d
       cmp       eax,1869F
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 433
```

```assembly
; System.Numerics.Bench.StressMat44I`1[[System.Int32, System.Private.CoreLib]].Transpose()
       sub       rsp,28
       mov       rax,[rcx+10]
       vmovups   zmm0,[7FF7D576E080]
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
; System.Numerics.Bench.StressMat44I`1[[System.Int32, System.Private.CoreLib]].Determinant()
       sub       rsp,28
       xor       eax,eax
       mov       rcx,[rcx+8]
       mov       rdx,1D005400BF0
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
       vpmulld   xmm4,xmm2,xmm3
       vpermilps xmm4,xmm4,0B1
       vpermilps xmm5,xmm4,4E
       vpsubd    xmm4,xmm5,xmm4
       vpmulld   xmm4,xmm4,xmm1
       vpmulld   xmm5,xmm1,xmm2
       vpermilps xmm5,xmm5,0B1
       vpermilps xmm16,xmm5,4E
       vpsubd    xmm5,xmm5,xmm16
       vpmulld   xmm5,xmm5,xmm3
       vpaddd    xmm4,xmm5,xmm4
       vpermilps xmm1,xmm1,4E
       vpmulld   xmm1,xmm1,xmm3
       vpermilps xmm5,xmm1,0B1
       vpermilps xmm1,xmm5,4E
       vpsubd    xmm1,xmm5,xmm1
       vpermilps xmm2,xmm2,4E
       vpmulld   xmm1,xmm1,xmm2
       vpaddd    xmm1,xmm1,xmm4
       vpmulld   xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     r8d,xmm0
       mov       [rdx+r10*4+10],r8d
       inc       eax
       cmp       eax,186A0
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 244
```
