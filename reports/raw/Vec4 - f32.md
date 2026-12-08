## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  29.59 μs | 0.029 μs | 0.025 μs |      78 B |
| Subtract        |  29.70 μs | 0.043 μs | 0.036 μs |      78 B |
| Multiply        |  29.81 μs | 0.061 μs | 0.051 μs |      78 B |
| Divide          |  54.93 μs | 0.033 μs | 0.029 μs |      78 B |
| Sum             |  31.35 μs | 0.025 μs | 0.024 μs |      76 B |
| Dot             |  44.71 μs | 0.024 μs | 0.021 μs |      96 B |
| LengthSquared   |  33.60 μs | 0.055 μs | 0.051 μs |      80 B |
| DistanceSquared |  55.42 μs | 0.039 μs | 0.035 μs |     100 B |
| Cross           |  55.68 μs | 0.278 μs | 0.260 μs |     118 B |
| Transform       |  53.94 μs | 0.242 μs | 0.202 μs |     112 B |
| Abs             |  26.05 μs | 0.108 μs | 0.090 μs |      68 B |
| Root            |  91.41 μs | 1.625 μs | 1.520 μs |      57 B |
| Length          |  90.13 μs | 0.171 μs | 0.160 μs |      84 B |
| Distance        |  93.71 μs | 0.252 μs | 0.236 μs |     104 B |
| Normalize       | 147.76 μs | 0.167 μs | 0.148 μs |      94 B |
| Sin             | 588.49 μs | 0.412 μs | 0.344 μs |     699 B |
| Cos             | 547.29 μs | 0.640 μs | 0.598 μs |     728 B |

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Add()
       mov       rax,21B0EC00BF8
       mov       rax,[rax]
       mov       rcx,21B0EC00C00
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
       vaddps    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Subtract()
       mov       rax,18F72C00BF8
       mov       rax,[rax]
       mov       rcx,18F72C00C00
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
       vsubps    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,26913C00BF8
       mov       rax,[rax]
       mov       rcx,26913C00C00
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
       vmulps    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,18EB6800BF8
       mov       rax,[rax]
       mov       rcx,18EB6800C00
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
       vdivps    xmm0,xmm0,[rax+r10+10]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Sum()
       mov       rax,1AA7E000BF8
       mov       rax,[rax]
       mov       rcx,1AA7E000C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*4+10]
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
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,28315000BF8
       mov       rcx,[rcx]
       mov       rdx,28315000C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vmulps    xmm0,xmm0,[rcx+r10+10]
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 96
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       mov       rax,201A9400BF8
       mov       rax,[rax]
       mov       rcx,201A9400C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*4+10]
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 80
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,17F16800BF8
       mov       rcx,[rcx]
       mov       rdx,17F16800C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vsubps    xmm0,xmm0,[rcx+r10+10]
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 100
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Cross()
       mov       rax,1741C800BF8
       mov       rax,[rax]
       mov       rcx,1741C800C00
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
       vmulps    xmm2,xmm3,xmm2
       vpshufd   xmm0,xmm0,0D2
       vpshufd   xmm1,xmm1,0C9
       vfnmadd213ps xmm0,xmm2,xmm1
       vshufps   xmm1,xmm2,xmm2,0FF
       vinsertps xmm0,xmm0,xmm1,30
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 118
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Single, System.Private.CoreLib]].Transform()
       mov       rax,22932800BF8
       mov       rax,[rax]
       mov       rcx,22932800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx]
       vpshufd   xmm1,xmm0,0FF
       vpshufd   xmm2,xmm0,0AA
       vpshufd   xmm3,xmm0,55
       vpshufd   xmm0,xmm0,0
       vmulps    xmm0,xmm0,[7FF8AF72DD90]
       vfmadd231ps xmm0,xmm3,[7FF8AF72DDA0]
       vfmadd231ps xmm0,xmm2,[7FF8AF72DDB0]
       vfmadd231ps xmm0,xmm1,[7FF8AF72DDC0]
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 112
```

```assembly
; System.Numerics.Bench.StressVec4I`1[[System.Single, System.Private.CoreLib]].Abs()
       mov       rax,1E16AC00BF8
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FF8AF70D4A4]
       mov       rcx,1E16AC00C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       xchg      ax,ax
M00_L00:
       vandps    xmm1,xmm0,[rax+rdx]
       vmovups   [rcx+rdx],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 68
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Single, System.Private.CoreLib]].Root()
       mov       rax,20A0EC00BF8
       mov       rax,[rax]
       mov       rcx,20A0EC00C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vsqrtps   xmm0,[rax+rdx]
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 57
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Single, System.Private.CoreLib]].Length()
       mov       rax,29454001568
       mov       rax,[rax]
       mov       rcx,29454001578
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*4+10]
       vmulps    xmm0,xmm0,xmm0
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
; Total bytes of code 84
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Single, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,20929401568
       mov       rcx,[rcx]
       mov       rdx,20929401578
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vsubps    xmm0,xmm0,[rcx+r10+10]
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 104
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Single, System.Private.CoreLib]].Normalize()
       mov       rax,2A358800BF8
       mov       rax,[rax]
       mov       rcx,2A358800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx]
       vmulps    xmm1,xmm0,xmm0
       vpermilps xmm2,xmm1,0B1
       vaddps    xmm1,xmm2,xmm1
       vpermilps xmm2,xmm1,4E
       vaddps    xmm1,xmm2,xmm1
       vsqrtss   xmm1,xmm1,xmm1
       vbroadcastss xmm1,xmm1
       vdivps    xmm0,xmm0,xmm1
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 94
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Single, System.Private.CoreLib]].Sin()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdx,12D0F400BF8
       mov       rbx,[rdx]
       mov       rdx,12D0F400C00
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovups   xmm0,[rbx+rdi]
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+30]
       call      qword ptr [7FF8AF64EE20]; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovaps   xmm0,[rsp+30]
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       dec       ebp
       jne       short M00_L00
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 99

; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       vmovaps   [rsp+30],xmm7
       vmovaps   [rsp+20],xmm8
       mov       rbx,rcx
       vmovups   xmm6,[rdx]
       vandps    xmm7,xmm6,dword bcst [7FF8AF71ACD8]
       vbroadcastss xmm0,dword ptr [7FF8AF71ACDC]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FF8AF71ACE0]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vandpd    ymm1,ymm0,qword bcst [7FF8AF71ACE8]
       vbroadcastsd ymm2,qword ptr [7FF8AF71ACF0]
       vmovaps   ymm3,ymm2
       vfmadd231pd ymm3,ymm1,qword bcst [7FF8AF71ACF8]
       vsubpd    ymm2,ymm3,ymm2
       vfmadd231pd ymm1,ymm2,qword bcst [7FF8AF71AD00]
       vmulpd    ymm4,ymm2,qword bcst [7FF8AF71AD08]
       vsubpd    ymm5,ymm1,ymm4
       vsubpd    ymm1,ymm1,ymm5
       vsubpd    ymm4,ymm1,ymm4
       vbroadcastsd ymm1,qword ptr [7FF8AF71AD10]
       vxorpd    ymm4,ymm4,ymm1
       vfmadd231pd ymm4,ymm2,qword bcst [7FF8AF71AD18]
       vsubpd    ymm5,ymm5,ymm4
       vmulpd    ymm2,ymm5,ymm5
       vmovaps   ymm4,ymm2
       vbroadcastsd ymm16,qword ptr [7FF8AF71AD20]
       vfmadd213pd ymm16,ymm4,qword bcst [7FF8AF71AD28]
       vmulpd    ymm17,ymm4,ymm4
       vbroadcastsd ymm18,qword ptr [7FF8AF71AD30]
       vfmadd213pd ymm18,ymm4,qword bcst [7FF8AF71AD38]
       vfmadd231pd ymm18,ymm17,ymm16
       vmulpd    ymm4,ymm5,ymm4
       vfmadd231pd ymm5,ymm4,ymm18
       vmovaps   ymm4,ymm17
       vbroadcastsd ymm16,qword ptr [7FF8AF71AD40]
       vfmadd213pd ymm16,ymm2,qword bcst [7FF8AF71AD48]
       vbroadcastsd ymm18,qword ptr [7FF8AF71AD50]
       vfmadd213pd ymm18,ymm2,qword bcst [7FF8AF71AD58]
       vfmadd213pd ymm16,ymm17,ymm18
       vbroadcastsd ymm17,qword ptr [7FF8AF71AD60]
       vfmadd213pd ymm2,ymm17,qword bcst [7FF8AF71AD68]
       vfmadd213pd ymm4,ymm16,ymm2
       vbroadcastsd ymm2,qword ptr [7FF8AF71AD70]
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
       vpcmpgtd  k1,xmm7,[7FF8AF71AD80]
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
       vpcmpgtd  xmm0,xmm7,[7FF8AF71AD90]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmm6
       vmulpd    ymm1,ymm0,ymm0
       vbroadcastsd ymm2,qword ptr [7FF8AF71ADA0]
       vfmadd213pd ymm2,ymm1,qword bcst [7FF8AF71ADA8]
       vmulpd    ymm3,ymm1,ymm1
       vbroadcastsd ymm4,qword ptr [7FF8AF71ADB0]
       vfmadd213pd ymm4,ymm1,qword bcst [7FF8AF71ADB8]
       vfmadd213pd ymm2,ymm3,ymm4
       vmulpd    ymm1,ymm0,ymm1
       vfmadd213pd ymm1,ymm2,ymm0
       vcvtpd2ps xmm8,ymm1
       jmp       near ptr M01_L00
M01_L03:
       vmulps    xmm0,xmm6,xmm6
       vmulps    xmm8,xmm0,xmm6
       vfmadd132ps xmm8,xmm6,dword bcst [7FF8AF71ADC0]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FF8AF6EC450]; Precode of System.Runtime.Intrinsics.VectorMath.<SinSingle>g__ScalarFallback|35_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 600
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Single, System.Private.CoreLib]].Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdx,23107C00BF8
       mov       rbx,[rdx]
       mov       rdx,23107C00C00
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovups   xmm0,[rbx+rdi]
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+30]
       call      qword ptr [7FF8AF65EDA8]; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovaps   xmm0,[rsp+30]
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       dec       ebp
       jne       short M00_L00
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 99

; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rbx,rcx
       vmovups   xmm0,[rdx]
       vandps    xmm6,xmm0,dword bcst [7FF8AF72AAB8]
       vbroadcastss xmm0,dword ptr [7FF8AF72AABC]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FF8AF72AAC0]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vbroadcastsd ymm1,qword ptr [7FF8AF72AAC8]
       vmovaps   ymm2,ymm1
       vfmadd231pd ymm2,ymm0,qword bcst [7FF8AF72AAD0]
       vsubpd    ymm1,ymm2,ymm1
       vfmadd231pd ymm0,ymm1,qword bcst [7FF8AF72AAD8]
       vmulpd    ymm3,ymm1,qword bcst [7FF8AF72AAE0]
       vsubpd    ymm4,ymm0,ymm3
       vsubpd    ymm0,ymm0,ymm4
       vsubpd    ymm3,ymm0,ymm3
       vbroadcastsd ymm0,qword ptr [7FF8AF72AAE8]
       vxorpd    ymm3,ymm3,ymm0
       vfmadd231pd ymm3,ymm1,qword bcst [7FF8AF72AAF0]
       vsubpd    ymm4,ymm4,ymm3
       vmulpd    ymm1,ymm4,ymm4
       vmovaps   ymm3,ymm1
       vbroadcastsd ymm5,qword ptr [7FF8AF72AAF8]
       vfmadd213pd ymm5,ymm3,qword bcst [7FF8AF72AB00]
       vmulpd    ymm16,ymm3,ymm3
       vbroadcastsd ymm17,qword ptr [7FF8AF72AB08]
       vfmadd213pd ymm17,ymm3,qword bcst [7FF8AF72AB10]
       vfmadd231pd ymm17,ymm16,ymm5
       vmulpd    ymm3,ymm4,ymm3
       vfmadd231pd ymm4,ymm3,ymm17
       vmovaps   ymm3,ymm16
       vbroadcastsd ymm5,qword ptr [7FF8AF72AB18]
       vfmadd213pd ymm5,ymm1,qword bcst [7FF8AF72AB20]
       vbroadcastsd ymm17,qword ptr [7FF8AF72AB28]
       vfmadd213pd ymm17,ymm1,qword bcst [7FF8AF72AB30]
       vfmadd213pd ymm5,ymm16,ymm17
       vbroadcastsd ymm16,qword ptr [7FF8AF72AB38]
       vfmadd213pd ymm1,ymm16,qword bcst [7FF8AF72AB40]
       vfmadd213pd ymm3,ymm5,ymm1
       vbroadcastsd ymm1,qword ptr [7FF8AF72AB48]
       vpand     ymm5,ymm1,ymm2
       vxorps    ymm16,ymm16,ymm16
       vpcmpeqq  k1,ymm16,ymm5
       vpblendmq ymm3{k1},ymm4,ymm3
       vpaddq    ymm1,ymm1,ymm2
       vpandq    ymm1,ymm1,qword bcst [7FF8AF72AB50]
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm1
       vxorpd    ymm0,ymm0,ymm3
       vpblendmq ymm0{k1},ymm0,ymm3
       vcvtpd2ps xmm7,ymm0
M01_L00:
       vpcmpgtd  k1,xmm6,[7FF8AF72AB60]
       vbroadcastss xmm0,dword ptr [7FF8AF72AB70]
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
       vpcmpgtd  xmm0,xmm6,[7FF8AF72AB80]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmmword ptr [rdx]
       vmulpd    ymm0,ymm0,ymm0
       vmovaps   ymm1,ymm0
       vmulpd    ymm2,ymm1,ymm1
       vmovaps   ymm3,ymm2
       vmulpd    ymm1,ymm1,qword bcst [7FF8AF72AB90]
       vbroadcastsd ymm4,qword ptr [7FF8AF72AB98]
       vsubpd    ymm4,ymm4,ymm1
       vbroadcastsd ymm5,qword ptr [7FF8AF72AB98]
       vsubpd    ymm5,ymm5,ymm4
       vsubpd    ymm1,ymm5,ymm1
       vaddpd    ymm1,ymm1,ymm4
       vbroadcastsd ymm4,qword ptr [7FF8AF72ABA0]
       vfmadd213pd ymm4,ymm0,qword bcst [7FF8AF72ABA8]
       vbroadcastsd ymm5,qword ptr [7FF8AF72ABB0]
       vfmadd213pd ymm0,ymm5,qword bcst [7FF8AF72ABB8]
       vfmadd213pd ymm2,ymm4,ymm0
       vfmadd213pd ymm2,ymm3,ymm1
       vcvtpd2ps xmm7,ymm2
       jmp       near ptr M01_L00
M01_L03:
       vbroadcastss xmm7,dword ptr [7FF8AF72ABC0]
       vmovups   xmm0,[rdx]
       vmulps    xmm0,xmm0,[rdx]
       vfmadd213ps xmm7,xmm0,dword bcst [7FF8AF72AB70]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FF8AF70C030]; Precode of System.Runtime.Intrinsics.VectorMath.<CosSingle>g__ScalarFallback|1_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 629
```
