## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  46.47 μs | 0.103 μs | 0.096 μs |      99 B |
| Subtract        |  57.66 μs | 0.105 μs | 0.093 μs |      99 B |
| Multiply        |  46.47 μs | 0.082 μs | 0.077 μs |     100 B |
| Divide          | 126.68 μs | 0.197 μs | 0.185 μs |     189 B |
| Sum             |  43.69 μs | 0.079 μs | 0.074 μs |      92 B |
| Dot             |  95.25 μs | 0.171 μs | 0.160 μs |     107 B |
| LengthSquared   |  76.08 μs | 0.146 μs | 0.129 μs |      86 B |
| DistanceSquared |  95.19 μs | 0.161 μs | 0.150 μs |     108 B |
| Abs             |  92.25 μs | 0.320 μs | 0.299 μs |     115 B |

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].Add()
       mov       rax,210B5000BF0
       mov       rax,[rax]
       mov       rcx,210B5000BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm0,qword ptr [rax+r8*4+10]
       vinsertps xmm0,xmm0,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rax+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r10*4+18],28
       vpaddd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].Subtract()
       mov       rax,21520400BF0
       mov       rax,[rax]
       mov       rcx,21520400BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm0,qword ptr [rax+r8*4+10]
       vinsertps xmm0,xmm0,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rax+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r10*4+18],28
       vpsubd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].Multiply()
       mov       rax,22A68000BF0
       mov       rax,[rax]
       mov       rcx,22A68000BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm0,qword ptr [rax+r8*4+10]
       vinsertps xmm0,xmm0,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rax+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r10*4+18],28
       vpmulld   xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 100
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].Divide()
       sub       rsp,28
       mov       rax,2A316400BF0
       mov       rax,[rax]
       mov       rcx,2A316400BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm0,qword ptr [rax+r8*4+10]
       vinsertps xmm0,xmm0,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rax+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r10*4+18],28
       mov       r10d,1
       vpinsrd   xmm1,xmm1,r10d,3
       vxorpd    xmm2,xmm2,xmm2
       vpcmpeqd  xmm2,xmm2,xmm1
       vptest    xmm2,xmm2
       jne       short M00_L01
       vpcmpeqd  xmm2,xmm0,[7FF7D577D770]
       vpcmpeqd  xmm3,xmm1,[7FF7D577D760]
       vpand     xmm2,xmm2,xmm3
       vptest    xmm2,xmm2
       jne       short M00_L02
       vcvtdq2pd ymm2,xmm0
       vcvtdq2pd ymm3,xmm1
       vdivpd    ymm0,ymm2,ymm3
       vcvttpd2dq xmm0,ymm0
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowDivideByZeroException()
       int       3
M00_L02:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowOverflowException()
       int       3
; Total bytes of code 189
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].Sum()
       xor       eax,eax
       mov       rcx,1CB3F800BE0
       mov       rcx,[rcx]
       mov       rdx,1CB3F800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     r10d,xmm0
       mov       [rdx+r8*4+10],r10d
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 92
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,2209C400BF0
       mov       rcx,[rcx]
       mov       rdx,2209C400C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       inc       eax
       mov       r10d,eax
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rcx+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rcx+r10*4+18],28
       vpmulld   xmm0,xmm1,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     r10d,xmm0
       mov       [rdx+r8*4+10],r10d
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 107
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].LengthSquared()
       xor       eax,eax
       mov       rcx,214B4800BF0
       mov       rcx,[rcx]
       mov       rdx,214B4800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vpmulld   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 86
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Int32, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,293C5800BF0
       mov       rcx,[rcx]
       mov       rdx,293C5800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       inc       eax
       mov       r10d,eax
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rcx+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rcx+r10*4+18],28
       vpsubd    xmm0,xmm0,xmm1
       vpmulld   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 108
```

```assembly
; System.Numerics.Bench.StressVec3I`1[[System.Int32, System.Private.CoreLib]].Abs()
       push      rbx
       sub       rsp,10
       mov       rax,1F726400BF0
       mov       rax,[rax]
       mov       rcx,1F726400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       nop       word ptr [rax+rax]
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vinsertps xmm0,xmm0,dword ptr [rax+rdx+8],28
       vpabsd    xmm0,xmm0
       vmovaps   [rsp],xmm0
       mov       r10d,[rsp]
       mov       r9d,[rsp+4]
       mov       r11d,[rsp+8]
       lea       rbx,[rcx+rdx]
       mov       [rbx],r10d
       mov       [rbx+4],r9d
       mov       [rbx+8],r11d
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       add       rsp,10
       pop       rbx
       ret
; Total bytes of code 115
```
