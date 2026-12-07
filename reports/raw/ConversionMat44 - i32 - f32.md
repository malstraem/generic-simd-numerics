## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error   | StdDev  | Code Size |
|-------- |---------:|--------:|--------:|----------:|
| Convert | 100.7 μs | 0.27 μs | 0.25 μs |      88 B |
| Back    | 106.0 μs | 0.35 μs | 0.33 μs |     138 B |

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Convert()
       sub       rsp,28
       mov       rax,[rcx+10]
       xor       edx,edx
       nop       word ptr [rax+rax]
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       cmp       edx,[r10+8]
       jae       short M00_L01
       mov       r9,rdx
       shl       r9,6
       vcvtdq2ps zmm0,zmmword ptr [r10+r9+10]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+r9+10],zmm0
       inc       edx
       cmp       edx,186A0
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 88
```

```assembly
; System.Numerics.Bench.StressConversionMat44`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Back()
       sub       rsp,28
       mov       rax,[rcx+8]
       vbroadcastss zmm0,dword ptr [7FFEDD0592EC]
       vbroadcastss zmm1,dword ptr [7FFEDD0592F0]
       vbroadcastss zmm2,dword ptr [7FFEDD0592F4]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+10]
       cmp       edx,[r10+8]
       jae       short M00_L01
       mov       r9,rdx
       shl       r9,6
       vmovups   zmm3,[r10+r9+10]
       vfixupimmps zmm3,zmm3,zmm0,0
       vcmpgeps  k1,zmm3,zmm1
       vcvttps2dq zmm3,zmm3
       vblendmps zmm3{k1},zmm3,zmm2
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+r9+10],zmm3
       inc       edx
       cmp       edx,186A0
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 138
```
