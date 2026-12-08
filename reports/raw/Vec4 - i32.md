## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```
| Method          | Mean     | Error    | StdDev   | Code Size |
|---------------- |---------:|---------:|---------:|----------:|
| Add             | 28.77 μs | 0.041 μs | 0.038 μs |      78 B |
| Subtract        | 28.82 μs | 0.031 μs | 0.029 μs |      78 B |
| Multiply        | 28.95 μs | 0.041 μs | 0.039 μs |      78 B |
| Divide          | 88.42 μs | 0.104 μs | 0.098 μs |     152 B |
| Sum             | 34.32 μs | 0.036 μs | 0.032 μs |      78 B |
| Dot             | 51.54 μs | 0.073 μs | 0.068 μs |      97 B |
| LengthSquared   | 37.26 μs | 0.050 μs | 0.047 μs |      83 B |
| DistanceSquared | 57.79 μs | 0.078 μs | 0.073 μs |     102 B |
| Cross           | 66.00 μs | 0.530 μs | 0.442 μs |     124 B |
| Transform       | 56.72 μs | 0.100 μs | 0.094 μs |     125 B |
| Abs             | 25.43 μs | 0.008 μs | 0.007 μs |      58 B |

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Add()
       mov       rax,2EAAA800BF8
       mov       rax,[rax]
       mov       rcx,2EAAA800C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vpaddd    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Subtract()
       mov       rax,17FD1C00BF8
       mov       rax,[rax]
       mov       rcx,17FD1C00C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vpsubd    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Multiply()
       mov       rax,17A5B000BF8
       mov       rax,[rax]
       mov       rcx,17A5B000C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vpmulld   xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Divide()
       sub       rsp,28
       mov       rax,21E09000BF8
       mov       rax,[rax]
       mov       rcx,21E09000C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm1,[rax+r10+10]
       vxorpd    xmm2,xmm2,xmm2
       vpcmpeqd  xmm2,xmm2,xmm1
       vptest    xmm2,xmm2
       jne       short M00_L01
       vpcmpeqd  xmm2,xmm0,[7FF7D576D7F0]
       vpcmpeqd  xmm3,xmm1,[7FF7D576D7E0]
       vpand     xmm2,xmm2,xmm3
       vptest    xmm2,xmm2
       jne       short M00_L02
       vcvtdq2pd ymm2,xmm0
       vcvtdq2pd ymm3,xmm1
       vdivpd    ymm0,ymm2,ymm3
       vcvttpd2dq xmm0,ymm0
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowDivideByZeroException()
       int       3
M00_L02:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowOverflowException()
       int       3
; Total bytes of code 152
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Sum()
       mov       rax,2A9CBC00BF8
       mov       rax,[rax]
       mov       rcx,2A9CBC00C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*4+10]
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     r10d,xmm0
       mov       [rcx+rdx+10],r10d
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,289A4400BF8
       mov       rcx,[rcx]
       mov       rdx,289A4400C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vpmulld   xmm0,xmm0,[rcx+r10+10]
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     r10d,xmm0
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 97
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].LengthSquared()
       mov       rax,2879B000BF8
       mov       rax,[rax]
       mov       rcx,2879B000C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*4+10]
       vpmulld   xmm0,xmm0,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     r10d,xmm0
       mov       [rcx+rdx+10],r10d
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 83
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,24CF9400BE8
       mov       rcx,[rcx]
       mov       rdx,24CF9400C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vpsubd    xmm0,xmm0,[rcx+r10+10]
       vpmulld   xmm0,xmm0,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     r10d,xmm0
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 102
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Cross()
       mov       rax,2C5E1400BF8
       mov       rax,[rax]
       mov       rcx,2C5E1400C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm1,[rax+r10+10]
       vpshufd   xmm2,xmm0,0C9
       vpshufd   xmm3,xmm1,0D2
       vpmulld   xmm2,xmm3,xmm2
       vpshufd   xmm0,xmm0,0D2
       vpshufd   xmm1,xmm1,0C9
       vpmulld   xmm0,xmm1,xmm0
       vpsubd    xmm0,xmm2,xmm0
       vpextrd   r10d,xmm2,3
       vpinsrd   xmm0,xmm0,r10d,3
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 124
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Int32, System.Private.CoreLib]].Transform()
       mov       rax,2AC8E800BF8
       mov       rax,[rax]
       mov       rcx,2AC8E800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx]
       vpshufd   xmm1,xmm0,55
       vpmulld   xmm1,xmm1,[7FF7D579E560]
       vpshufd   xmm2,xmm0,0
       vpmulld   xmm2,xmm2,[7FF7D579E570]
       vpaddd    xmm1,xmm2,xmm1
       vpshufd   xmm2,xmm0,0AA
       vpmulld   xmm2,xmm2,[7FF7D579E580]
       vpaddd    xmm1,xmm1,xmm2
       vpshufd   xmm0,xmm0,0FF
       vpmulld   xmm0,xmm0,[7FF7D579E590]
       vpaddd    xmm0,xmm1,xmm0
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 125
```

```assembly
; System.Numerics.Bench.StressVec4I`1[[System.Int32, System.Private.CoreLib]].Abs()
       mov       rax,2CCF3800BE8
       mov       rax,[rax]
       mov       rcx,2CCF3800BF0
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vpabsd    xmm0,[rax+rdx]
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 58
```
