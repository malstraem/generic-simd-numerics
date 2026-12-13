## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  26.23 μs | 0.154 μs | 0.129 μs |      73 B |
| Subtract        |  26.19 μs | 0.154 μs | 0.129 μs |      73 B |
| Multiply        |  26.18 μs | 0.061 μs | 0.051 μs |      74 B |
| Divide          |  113.6 μs | 2.240 μs | 2.400 μs |     161 B |
| Sum             |  35.19 μs | 0.066 μs | 0.059 μs |      78 B |
| Dot             |  77.19 μs | 0.091 μs | 0.076 μs |      87 B |
| LengthSquared   |  75.38 μs | 0.239 μs | 0.212 μs |      75 B |
| DistanceSquared |  77.73 μs | 0.052 μs | 0.046 μs |      92 B |
| Cross           |  78.27 μs | 0.563 μs | 0.499 μs |     130 B |
| Abs             |  57.93 μs | 0.081 μs | 0.076 μs |      87 B |

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].Add()
       xor       eax,eax
       mov       rcx,1FF86000BF0
       mov       rcx,[rcx]
       mov       rdx,1FF86000BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpaddd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].Subtract()
       xor       eax,eax
       mov       rcx,191D3000BF0
       mov       rcx,[rcx]
       mov       rdx,191D3000BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpsubd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].Multiply()
       xor       eax,eax
       mov       rcx,2168C000BF0
       mov       rcx,[rcx]
       mov       rdx,2168C000BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpmulld   xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 74
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].Divide()
       sub       rsp,28
       xor       eax,eax
       mov       rcx,20717800BF0
       mov       rcx,[rcx]
       mov       rdx,20717800BF8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       mov       r10d,1
       vpinsrd   xmm1,xmm1,r10d,2
       vpinsrd   xmm1,xmm1,r10d,3
       vxorpd    xmm2,xmm2,xmm2
       vpcmpeqd  xmm2,xmm2,xmm1
       vptest    xmm2,xmm2
       jne       short M00_L01
       vpcmpeqd  xmm2,xmm0,[7FF7D577CF80]
       vpcmpeqd  xmm3,xmm1,[7FF7D577CF70]
       vpand     xmm2,xmm2,xmm3
       vptest    xmm2,xmm2
       jne       short M00_L02
       vcvtdq2pd ymm2,xmm0
       vcvtdq2pd ymm3,xmm1
       vdivpd    ymm0,ymm2,ymm3
       vcvttpd2dq xmm0,ymm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowDivideByZeroException()
       int       3
M00_L02:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowOverflowException()
       int       3
; Total bytes of code 161
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].Sum()
       mov       rax,1B62D800BF0
       mov       rax,[rax]
       mov       rcx,1B62D800C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx*2+10]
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
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,17D3F000BF0
       mov       rcx,[rcx]
       mov       rdx,17D3F000C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpmulld   xmm0,xmm1,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     r10d,xmm0
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 87
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].LengthSquared()
       mov       rax,1D521400BF0
       mov       rax,[rax]
       mov       rcx,1D521400C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx*2+10]
       vmovaps   xmm1,xmm0
       vpmulld   xmm0,xmm0,xmm1
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 75
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,1D974000BF0
       mov       rcx,[rcx]
       mov       rdx,1D974000C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpsubd    xmm0,xmm0,xmm1
       vmovaps   xmm1,xmm0
       vpmulld   xmm0,xmm0,xmm1
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 92
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Int32, System.Private.CoreLib]].Cross()
       sub       rsp,18
       xor       eax,eax
       mov       [rsp+10],rax
       xor       eax,eax
       mov       rcx,24F5D000BE0
       mov       rcx,[rcx]
       mov       rdx,24F5D000C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpshufd   xmm1,xmm1,11
       vpmulld   xmm0,xmm1,xmm0
       vmovsd    qword ptr [rsp+8],xmm0
       mov       r10,[rsp+8]
       mov       [rsp+10],r10
       vmovsd    xmm0,qword ptr [rsp+10]
       vmovsd    xmm1,qword ptr [rsp+10]
       vpshufd   xmm1,xmm1,11
       vpsubd    xmm0,xmm0,xmm1
       vmovd     r10d,xmm0
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,18
       ret
; Total bytes of code 130
```

```assembly
; System.Numerics.Bench.StressVec2I`1[[System.Int32, System.Private.CoreLib]].Abs()
       push      rax
       mov       rax,17E59C00BF0
       mov       rax,[rax]
       mov       rcx,17E59C00BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vpabsd    xmm0,xmm0
       vmovsd    qword ptr [rsp],xmm0
       mov       r10d,[rsp]
       mov       r9d,[rsp+4]
       lea       r11,[rcx+rdx]
       mov       [r11],r10d
       mov       [r11+4],r9d
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       add       rsp,8
       ret
; Total bytes of code 87
```
