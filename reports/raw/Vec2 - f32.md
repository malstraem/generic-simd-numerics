## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  25.39 μs | 0.094 μs | 0.088 μs |      73 B |
| Subtract        |  24.87 μs | 0.034 μs | 0.032 μs |      73 B |
| Multiply        |  24.86 μs | 0.036 μs | 0.033 μs |      73 B |
| Divide          |  54.06 μs | 0.032 μs | 0.030 μs |      73 B |
| Sum             |  30.96 μs | 0.034 μs | 0.032 μs |      76 B |
| Dot             |  38.48 μs | 0.052 μs | 0.048 μs |      93 B |
| LengthSquared   |  33.30 μs | 0.055 μs | 0.052 μs |      84 B |
| DistanceSquared |  46.09 μs | 0.068 μs | 0.060 μs |      97 B |
| Cross           |  82.26 μs | 1.576 μs | 3.255 μs |     126 B |
| Abs             |  56.86 μs | 0.226 μs | 0.212 μs |     101 B |
| Root            |  91.56 μs | 0.153 μs | 0.143 μs |      92 B |
| Length          |  89.60 μs | 0.246 μs | 0.205 μs |      88 B |
| Distance        |  91.04 μs | 0.259 μs | 0.242 μs |     101 B |
| Normalize       | 148.81 μs | 0.295 μs | 0.261 μs |      93 B |
| Sin             | 632.21 μs | 0.975 μs | 0.912 μs |     725 B |
| Cos             | 597.13 μs | 0.976 μs | 0.913 μs |     754 B |

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].Add()
       xor       eax,eax
       mov       rcx,1CC87800BF0
       mov       rcx,[rcx]
       mov       rdx,1CC87800BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vaddps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].Subtract()
       xor       eax,eax
       mov       rcx,1FA08400BF0
       mov       rcx,[rcx]
       mov       rdx,1FA08400BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vsubps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].Multiply()
       xor       eax,eax
       mov       rcx,1F341000BF0
       mov       rcx,[rcx]
       mov       rdx,1F341000BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vmulps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].Divide()
       xor       eax,eax
       mov       rcx,1855D400BF0
       mov       rcx,[rcx]
       mov       rdx,1855D400BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vdivps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].Sum()
       mov       rax,1F4D6C00BF0
       mov       rax,[rax]
       mov       rcx,1F4D6C00C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx*2+10]
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 76
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,27FDA800BF0
       mov       rcx,[rcx]
       mov       rdx,27FDA800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vmulps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 93
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       mov       rax,1F6E1800BF0
       mov       rax,[rax]
       mov       rcx,1F6E1800C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx*2+10]
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 84
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,1EEA2C00BF0
       mov       rcx,[rcx]
       mov       rdx,1EEA2C00C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vsubps    xmm0,xmm0,xmm1
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 97
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Single, System.Private.CoreLib]].Cross()
       sub       rsp,18
       xor       eax,eax
       mov       [rsp+10],rax
       xor       eax,eax
       mov       rcx,15203400BF0
       mov       rcx,[rcx]
       mov       rdx,15203400C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpshufd   xmm1,xmm1,11
       vmulps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rsp+8],xmm0
       mov       r10,[rsp+8]
       mov       [rsp+10],r10
       vmovsd    xmm0,qword ptr [rsp+10]
       vmovsd    xmm1,qword ptr [rsp+10]
       vpshufd   xmm1,xmm1,11
       vsubps    xmm0,xmm0,xmm1
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,18
       ret
; Total bytes of code 126
```

```assembly
; System.Numerics.Bench.StressVec2I`1[[System.Single, System.Private.CoreLib]].Abs()
       push      rax
       mov       rax,18624800BF0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FF7D578D3A8]
       mov       rcx,18624800BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm1,qword ptr [rax+rdx]
       vandps    xmm1,xmm1,xmm0
       vmovsd    qword ptr [rsp],xmm1
       vmovss    xmm1,dword ptr [rsp]
       vmovss    xmm2,dword ptr [rsp+4]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm1
       vmovss    dword ptr [r10+4],xmm2
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       add       rsp,8
       ret
; Total bytes of code 101
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Single, System.Private.CoreLib]].Root()
       push      rax
       mov       rax,29D1E000BF0
       mov       rax,[rax]
       mov       rcx,29D1E000BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vsqrtps   xmm0,xmm0
       vmovsd    qword ptr [rsp],xmm0
       vmovss    xmm0,dword ptr [rsp]
       vmovss    xmm1,dword ptr [rsp+4]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       add       rsp,8
       ret
; Total bytes of code 92
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Single, System.Private.CoreLib]].Length()
       mov       rax,20240000BF0
       mov       rax,[rax]
       mov       rcx,20240000C10
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx*2+10]
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 88
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Single, System.Private.CoreLib]].Distance()
       push      rax
       xor       eax,eax
       mov       rcx,19A83C00BF0
       mov       rcx,[rcx]
       mov       rdx,19A83C00C10
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vsubps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rsp],xmm0
       vmovsd    xmm0,qword ptr [rsp]
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,8
       ret
; Total bytes of code 119
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Single, System.Private.CoreLib]].Normalize()
       mov       rax,165BE400BF0
       mov       rax,[rax]
       mov       rcx,165BE400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vmovaps   xmm1,xmm0
       vmulps    xmm1,xmm0,xmm1
       vpermilps xmm2,xmm1,0B1
       vaddps    xmm1,xmm2,xmm1
       vpermilps xmm2,xmm1,4E
       vaddps    xmm1,xmm2,xmm1
       vsqrtps   xmm1,xmm1
       vdivps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+rdx],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 93
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Single, System.Private.CoreLib]].Sin()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       mov       rdx,1BD45400BF0
       mov       rbx,[rdx]
       mov       rdx,1BD45400BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FF7D56CE940]; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovsd    xmm0,qword ptr [rsp+40]
       vmovsd    qword ptr [rsp+38],xmm0
       vmovss    xmm0,dword ptr [rsp+38]
       vmovss    xmm1,dword ptr [rsp+3C]
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       add       rdi,8
       dec       ebp
       jne       short M00_L00
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 125

; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       vmovaps   [rsp+30],xmm7
       vmovaps   [rsp+20],xmm8
       mov       rbx,rcx
       vmovups   xmm6,[rdx]
       vandps    xmm7,xmm6,dword bcst [7FF7D579A5A8]
       vbroadcastss xmm0,dword ptr [7FF7D579A5AC]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FF7D579A5B0]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vandpd    ymm1,ymm0,qword bcst [7FF7D579A5B8]
       vbroadcastsd ymm2,qword ptr [7FF7D579A5C0]
       vmovaps   ymm3,ymm2
       vfmadd231pd ymm3,ymm1,qword bcst [7FF7D579A5C8]
       vsubpd    ymm2,ymm3,ymm2
       vfmadd231pd ymm1,ymm2,qword bcst [7FF7D579A5D0]
       vmulpd    ymm4,ymm2,qword bcst [7FF7D579A5D8]
       vsubpd    ymm5,ymm1,ymm4
       vsubpd    ymm1,ymm1,ymm5
       vsubpd    ymm4,ymm1,ymm4
       vbroadcastsd ymm1,qword ptr [7FF7D579A5E0]
       vxorpd    ymm4,ymm4,ymm1
       vfmadd231pd ymm4,ymm2,qword bcst [7FF7D579A5E8]
       vsubpd    ymm5,ymm5,ymm4
       vmulpd    ymm2,ymm5,ymm5
       vmovaps   ymm4,ymm2
       vbroadcastsd ymm16,qword ptr [7FF7D579A5F0]
       vfmadd213pd ymm16,ymm4,qword bcst [7FF7D579A5F8]
       vmulpd    ymm17,ymm4,ymm4
       vbroadcastsd ymm18,qword ptr [7FF7D579A600]
       vfmadd213pd ymm18,ymm4,qword bcst [7FF7D579A608]
       vfmadd231pd ymm18,ymm17,ymm16
       vmulpd    ymm4,ymm5,ymm4
       vfmadd231pd ymm5,ymm4,ymm18
       vmovaps   ymm4,ymm17
       vbroadcastsd ymm16,qword ptr [7FF7D579A610]
       vfmadd213pd ymm16,ymm2,qword bcst [7FF7D579A618]
       vbroadcastsd ymm18,qword ptr [7FF7D579A620]
       vfmadd213pd ymm18,ymm2,qword bcst [7FF7D579A628]
       vfmadd213pd ymm16,ymm17,ymm18
       vbroadcastsd ymm17,qword ptr [7FF7D579A630]
       vfmadd213pd ymm2,ymm17,qword bcst [7FF7D579A638]
       vfmadd213pd ymm4,ymm16,ymm2
       vbroadcastsd ymm2,qword ptr [7FF7D579A640]
       vpandd    ymm16,ymm2,ymm3
       vxorps    ymm17,ymm17,ymm17
       vpcmpeqq  k1,ymm17,ymm16
       vpblendmq ymm4{k1},ymm4,ymm5
       vpsrlq    ymm0,ymm0,3F
       vpsrlq    ymm3,ymm3,1
       vpternlogq ymm5,ymm3,ymm0,11
       vpternlogq ymm5,ymm3,ymm0,0F8
       vpand     ymm0,ymm5,ymm2
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm0
       vxorpd    ymm4{k1},ymm1,ymm4
       vcvtpd2ps xmm8,ymm4
M01_L00:
       vpcmpgtd  k1,xmm7,[7FF7D579A650]
       vpblendmd xmm0{k1},xmm6,xmm8
       vmovups   [rbx],xmm0
M01_L01:
       mov       rax,rbx
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       vmovaps   xmm7,[rsp+30]
       vmovaps   xmm8,[rsp+20]
       add       rsp,50
       pop       rbx
       ret
M01_L02:
       vpcmpgtd  xmm0,xmm7,[7FF7D579A660]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmm6
       vmulpd    ymm1,ymm0,ymm0
       vbroadcastsd ymm2,qword ptr [7FF7D579A670]
       vfmadd213pd ymm2,ymm1,qword bcst [7FF7D579A678]
       vmulpd    ymm3,ymm1,ymm1
       vbroadcastsd ymm4,qword ptr [7FF7D579A680]
       vfmadd213pd ymm4,ymm1,qword bcst [7FF7D579A688]
       vfmadd213pd ymm2,ymm3,ymm4
       vmulpd    ymm1,ymm0,ymm1
       vfmadd213pd ymm1,ymm2,ymm0
       vcvtpd2ps xmm8,ymm1
       jmp       near ptr M01_L00
M01_L03:
       vmulps    xmm0,xmm6,xmm6
       vmulps    xmm8,xmm0,xmm6
       vfmadd132ps xmm8,xmm6,dword bcst [7FF7D579A690]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FF7D577C120]; Precode of System.Runtime.Intrinsics.VectorMath.<SinSingle>g__ScalarFallback|35_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 600
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Single, System.Private.CoreLib]].Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       mov       rdx,28D30400BF0
       mov       rbx,[rdx]
       mov       rdx,28D30400BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FF7D56CE658]; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovsd    xmm0,qword ptr [rsp+40]
       vmovsd    qword ptr [rsp+38],xmm0
       vmovss    xmm0,dword ptr [rsp+38]
       vmovss    xmm1,dword ptr [rsp+3C]
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       add       rdi,8
       dec       ebp
       jne       short M00_L00
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 125

; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rbx,rcx
       vmovups   xmm0,[rdx]
       vandps    xmm6,xmm0,dword bcst [7FF7D579AD28]
       vbroadcastss xmm0,dword ptr [7FF7D579AD2C]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FF7D579AD30]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vbroadcastsd ymm1,qword ptr [7FF7D579AD38]
       vmovaps   ymm2,ymm1
       vfmadd231pd ymm2,ymm0,qword bcst [7FF7D579AD40]
       vsubpd    ymm1,ymm2,ymm1
       vfmadd231pd ymm0,ymm1,qword bcst [7FF7D579AD48]
       vmulpd    ymm3,ymm1,qword bcst [7FF7D579AD50]
       vsubpd    ymm4,ymm0,ymm3
       vsubpd    ymm0,ymm0,ymm4
       vsubpd    ymm3,ymm0,ymm3
       vbroadcastsd ymm0,qword ptr [7FF7D579AD58]
       vxorpd    ymm3,ymm3,ymm0
       vfmadd231pd ymm3,ymm1,qword bcst [7FF7D579AD60]
       vsubpd    ymm4,ymm4,ymm3
       vmulpd    ymm1,ymm4,ymm4
       vmovaps   ymm3,ymm1
       vbroadcastsd ymm5,qword ptr [7FF7D579AD68]
       vfmadd213pd ymm5,ymm3,qword bcst [7FF7D579AD70]
       vmulpd    ymm16,ymm3,ymm3
       vbroadcastsd ymm17,qword ptr [7FF7D579AD78]
       vfmadd213pd ymm17,ymm3,qword bcst [7FF7D579AD80]
       vfmadd231pd ymm17,ymm16,ymm5
       vmulpd    ymm3,ymm4,ymm3
       vfmadd231pd ymm4,ymm3,ymm17
       vmovaps   ymm3,ymm16
       vbroadcastsd ymm5,qword ptr [7FF7D579AD88]
       vfmadd213pd ymm5,ymm1,qword bcst [7FF7D579AD90]
       vbroadcastsd ymm17,qword ptr [7FF7D579AD98]
       vfmadd213pd ymm17,ymm1,qword bcst [7FF7D579ADA0]
       vfmadd213pd ymm5,ymm16,ymm17
       vbroadcastsd ymm16,qword ptr [7FF7D579ADA8]
       vfmadd213pd ymm1,ymm16,qword bcst [7FF7D579ADB0]
       vfmadd213pd ymm3,ymm5,ymm1
       vbroadcastsd ymm1,qword ptr [7FF7D579ADB8]
       vpand     ymm5,ymm1,ymm2
       vxorps    ymm16,ymm16,ymm16
       vpcmpeqq  k1,ymm16,ymm5
       vpblendmq ymm3{k1},ymm4,ymm3
       vpaddq    ymm1,ymm1,ymm2
       vpandq    ymm1,ymm1,qword bcst [7FF7D579ADC0]
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm1
       vxorpd    ymm0,ymm0,ymm3
       vpblendmq ymm0{k1},ymm0,ymm3
       vcvtpd2ps xmm7,ymm0
M01_L00:
       vpcmpgtd  k1,xmm6,[7FF7D579ADD0]
       vbroadcastss xmm0,dword ptr [7FF7D579ADE0]
       vpblendmd xmm0{k1},xmm0,xmm7
       vmovups   [rbx],xmm0
M01_L01:
       mov       rax,rbx
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,40
       pop       rbx
       ret
M01_L02:
       vpcmpgtd  xmm0,xmm6,[7FF7D579ADF0]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmmword ptr [rdx]
       vmulpd    ymm0,ymm0,ymm0
       vmovaps   ymm1,ymm0
       vmulpd    ymm2,ymm1,ymm1
       vmovaps   ymm3,ymm2
       vmulpd    ymm1,ymm1,qword bcst [7FF7D579AE00]
       vbroadcastsd ymm4,qword ptr [7FF7D579AE08]
       vsubpd    ymm4,ymm4,ymm1
       vbroadcastsd ymm5,qword ptr [7FF7D579AE08]
       vsubpd    ymm5,ymm5,ymm4
       vsubpd    ymm1,ymm5,ymm1
       vaddpd    ymm1,ymm1,ymm4
       vbroadcastsd ymm4,qword ptr [7FF7D579AE10]
       vfmadd213pd ymm4,ymm0,qword bcst [7FF7D579AE18]
       vbroadcastsd ymm5,qword ptr [7FF7D579AE20]
       vfmadd213pd ymm0,ymm5,qword bcst [7FF7D579AE28]
       vfmadd213pd ymm2,ymm4,ymm0
       vfmadd213pd ymm2,ymm3,ymm1
       vcvtpd2ps xmm7,ymm2
       jmp       near ptr M01_L00
M01_L03:
       vbroadcastss xmm7,dword ptr [7FF7D579AE30]
       vmovups   xmm0,[rdx]
       vmulps    xmm0,xmm0,[rdx]
       vfmadd213ps xmm7,xmm0,dword bcst [7FF7D579ADE0]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FF7D5777F00]; Precode of System.Runtime.Intrinsics.VectorMath.<CosSingle>g__ScalarFallback|1_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 629
```
