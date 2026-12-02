## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.10075)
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
| DistanceSquared |  95.25 μs | 0.253 μs | 0.224 μs |     109 B |

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Add()
       xor       eax,eax
       mov       rcx,29F76000BF0
       mov       rcx,[rcx]
       mov       rdx,29F76000BF8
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Subtract()
       xor       eax,eax
       mov       rcx,1C8D7400BF0
       mov       rcx,[rcx]
       mov       rdx,1C8D7400BF8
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Multiply()
       xor       eax,eax
       mov       rcx,1C25E400BF0
       mov       rcx,[rcx]
       mov       rdx,1C25E400BF8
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
       mov       rcx,12F7EC00BF0
       mov       rcx,[rcx]
       mov       rdx,12F7EC00BF8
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
       vpcmpeqd  xmm2,xmm0,[7FFD89A4CBC0]
       vpcmpeqd  xmm3,xmm1,[7FFD89A4CBB0]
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Sum()
       mov       rax,16371800BF0
       mov       rax,[rax]
       mov       rcx,16371800C10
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,1D16CC00BF0
       mov       rcx,[rcx]
       mov       rdx,1D16CC00C10
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       inc       eax
       mov       r9d,eax
       vmovsd    xmm0,qword ptr [rcx+r9*8+10]
       vmovsd    xmm1,qword ptr [r10]
       vpmulld   xmm0,xmm0,xmm1
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 87
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].LengthSquared()
       mov       rax,171FF800BF0
       mov       rax,[rax]
       mov       rcx,171FF800C10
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].DistanceSquared()
       push      rax
       xor       eax,eax
       mov       rcx,1FF3DC00BF0
       mov       rcx,[rcx]
       mov       rdx,1FF3DC00C10
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       inc       eax
       mov       r9d,eax
       vmovsd    xmm0,qword ptr [rcx+r9*8+10]
       vmovsd    xmm1,qword ptr [r10]
       vpsubd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rsp],xmm0
       vmovsd    xmm0,qword ptr [rsp]
       vmovaps   xmm1,xmm0
       vpmulld   xmm0,xmm0,xmm1
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,8
       ret
; Total bytes of code 109
```
