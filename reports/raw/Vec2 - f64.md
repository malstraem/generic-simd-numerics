## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  32.71 μs | 0.200 μs | 0.177 μs |      82 B |
| Subtract        |  32.46 μs | 0.159 μs | 0.133 μs |      82 B |
| Multiply        |  32.65 μs | 0.233 μs | 0.207 μs |      82 B |
| Divide          |  82.70 μs | 0.359 μs | 0.336 μs |      82 B |
| Sum             |  21.14 μs | 0.030 μs | 0.028 μs |      80 B |
| Dot             |  42.09 μs | 0.038 μs | 0.032 μs |      94 B |
| LengthSquared   |  23.26 μs | 0.256 μs | 0.227 μs |      70 B |
| DistanceSquared |  46.30 μs | 0.058 μs | 0.055 μs |      94 B |
| Cross           |  84.59 μs | 0.506 μs | 0.473 μs |     139 B |
| Abs             |  58.42 μs | 0.393 μs | 0.367 μs |      99 B |
| Root            | 162.14 μs | 0.338 μs | 0.264 μs |      91 B |
| Length          | 158.54 μs | 0.533 μs | 0.472 μs |      74 B |
| Distance        | 161.45 μs | 0.562 μs | 0.525 μs |      98 B |
| Normalize       | 242.24 μs | 0.824 μs | 0.771 μs |      79 B |
| Sin             | 693.54 μs | 1.146 μs | 1.016 μs |     851 B |
| Cos             | 670.92 μs | 1.897 μs | 1.774 μs |     862 B |

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].Add()
       mov       rax,1AED8400BF0
       mov       rax,[rax]
       mov       rcx,1AED8400BF8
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
       vaddpd    xmm0,xmm0,xmm1
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 82
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].Subtract()
       mov       rax,2B749000BF0
       mov       rax,[rax]
       mov       rcx,2B749000BF8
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
       vsubpd    xmm0,xmm0,xmm1
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 82
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,1DDA7C00BE0
       mov       rax,[rax]
       mov       rcx,1DDA7C00BE8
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
       vmulpd    xmm0,xmm0,xmm1
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 82
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].Divide()
       mov       rax,1B66F800BF0
       mov       rax,[rax]
       mov       rcx,1B66F800BF8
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
       vdivpd    xmm0,xmm0,xmm1
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 82
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].Sum()
       mov       rax,1EA3E000BE0
       mov       rax,[rax]
       mov       rcx,1EA3E000C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L00:
       vmovups   xmm0,[rax+rdx*2+10]
       vpermilpd xmm1,xmm0,55
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 80
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,1BC93800BF0
       mov       rcx,[rcx]
       mov       rdx,1BC93800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vmovups   xmm1,[rcx+r10+10]
       vmulpd    xmm0,xmm0,xmm1
       vpermilpd xmm1,xmm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 94
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].LengthSquared()
       mov       rax,25D96400BF0
       mov       rax,[rax]
       mov       rcx,25D96400C00
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*2+10]
       vmulpd    xmm0,xmm0,xmm0
       vpermilpd xmm1,xmm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 70
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,1DF77800BF0
       mov       rcx,[rcx]
       mov       rdx,1DF77800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vmovups   xmm1,[rcx+r10+10]
       vsubpd    xmm0,xmm0,xmm1
       vmulpd    xmm0,xmm0,xmm0
       vpermilpd xmm1,xmm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 94
```

```assembly
; System.Numerics.Bench.StressVec2UI`1[[System.Double, System.Private.CoreLib]].Cross()
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+18],rax
       mov       [rsp+20],rax
       xor       eax,eax
       mov       rcx,1799A400BF0
       mov       rcx,[rcx]
       mov       rdx,1799A400C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vpermilpd xmm1,[rcx+r10+10],1
       vmulpd    xmm0,xmm0,xmm1
       vmovaps   [rsp],xmm0
       vmovups   xmm0,[rsp]
       vmovups   [rsp+18],xmm0
       vmovups   xmm0,[rsp+18]
       vpermilpd xmm1,[rsp+18],1
       vsubpd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,28
       ret
; Total bytes of code 139
```

```assembly
; System.Numerics.Bench.StressVec2I`1[[System.Double, System.Private.CoreLib]].Abs()
       sub       rsp,18
       mov       rax,24522800BF0
       mov       rax,[rax]
       vmovddup  xmm0,qword ptr [7FF7D579D388]
       mov       rcx,24522800BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vandpd    xmm1,xmm0,[rax+rdx]
       vmovaps   [rsp],xmm1
       vmovsd    xmm1,qword ptr [rsp]
       vmovsd    xmm2,qword ptr [rsp+8]
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm1
       vmovsd    qword ptr [r10+8],xmm2
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       add       rsp,18
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Double, System.Private.CoreLib]].Root()
       sub       rsp,18
       mov       rax,24E18400BF0
       mov       rax,[rax]
       mov       rcx,24E18400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vsqrtpd   xmm0,[rax+rdx]
       vmovaps   [rsp],xmm0
       vmovsd    xmm0,qword ptr [rsp]
       vmovsd    xmm1,qword ptr [rsp+8]
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       add       rsp,18
       ret
; Total bytes of code 91
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Double, System.Private.CoreLib]].Length()
       mov       rax,26DE5400BB8
       mov       rax,[rax]
       mov       rcx,26DE5400C48
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx*2+10]
       vmulpd    xmm0,xmm0,xmm0
       vpermilpd xmm1,xmm0,1
       vaddpd    xmm0,xmm1,xmm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 74
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Double, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,234F8400BC8
       mov       rcx,[rcx]
       mov       rdx,234F8400BE8
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,4
       vmovups   xmm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,4
       vmovups   xmm1,[rcx+r10+10]
       vsubpd    xmm0,xmm0,xmm1
       vmulpd    xmm0,xmm0,xmm0
       vpermilpd xmm1,xmm0,1
       vaddpd    xmm0,xmm1,xmm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 98
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Double, System.Private.CoreLib]].Normalize()
       mov       rax,24D3C800BB8
       mov       rax,[rax]
       mov       rcx,24D3C800BC0
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx]
       vmulpd    xmm1,xmm0,xmm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vsqrtpd   xmm1,xmm1
       vdivpd    xmm0,xmm0,xmm1
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 79
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Double, System.Private.CoreLib]].Sin()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdx,1CFFF400BF0
       mov       rbx,[rdx]
       mov       rdx,1CFFF400BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovups   xmm0,[rbx+rdi]
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+30]
       call      qword ptr [7FFB96AAEB68]; System.Runtime.Intrinsics.VectorMath.SinDouble[[System.Runtime.Intrinsics.Vector128`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Double>)
       vmovsd    xmm0,qword ptr [rsp+30]
       vmovsd    xmm1,qword ptr [rsp+38]
       lea       rax,[rsi+rdi]
       vmovsd    qword ptr [rax],xmm0
       vmovsd    qword ptr [rax+8],xmm1
       add       rdi,10
       dec       ebp
       jne       short M00_L00
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 113

; System.Runtime.Intrinsics.VectorMath.SinDouble[[System.Runtime.Intrinsics.Vector128`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Double>)
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       vmovaps   [rsp+10],xmm7
       vmovaps   [rsp],xmm8
       vmovups   xmm6,[rdx]
       vandpd    xmm7,xmm6,qword bcst [7FFB96B7A548]
       vmovddup  xmm0,qword ptr [7FFB96B7A550]
       vpcmpgtq  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L01
       vmovddup  xmm0,qword ptr [7FFB96B7A558]
       vpcmpgtq  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L03
       vmovddup  xmm0,qword ptr [7FFB96B7A560]
       vmovaps   xmm1,xmm0
       vfmadd231pd xmm1,xmm7,qword bcst [7FFB96B7A568]
       vsubpd    xmm0,xmm1,xmm0
       vmovaps   xmm2,xmm7
       vfmadd231pd xmm2,xmm0,qword bcst [7FFB96B7A570]
       vmulpd    xmm3,xmm0,qword bcst [7FFB96B7A578]
       vsubpd    xmm4,xmm2,xmm3
       vsubpd    xmm2,xmm2,xmm4
       vsubpd    xmm3,xmm2,xmm3
       vmovddup  xmm2,qword ptr [7FFB96B7A580]
       vxorpd    xmm3,xmm3,xmm2
       vfmadd231pd xmm3,xmm0,qword bcst [7FFB96B7A588]
       vsubpd    xmm0,xmm4,xmm3
       vsubpd    xmm4,xmm4,xmm0
       vsubpd    xmm3,xmm4,xmm3
       vmulpd    xmm4,xmm0,xmm0
       vmovaps   xmm5,xmm4
       vmulpd    xmm16,xmm0,xmm5
       vmulpd    xmm17,xmm5,xmm5
       vmovaps   xmm18,xmm17
       vmovddup  xmm19,qword ptr [7FFB96B7A590]
       vmulpd    xmm20,xmm18,xmm18
       vmovddup  xmm21,qword ptr [7FFB96B7A598]
       vfmadd213pd xmm21,xmm5,qword bcst [7FFB96B7A5A0]
       vmovddup  xmm22,qword ptr [7FFB96B7A5A8]
       vfmadd213pd xmm22,xmm5,qword bcst [7FFB96B7A5B0]
       vfmadd213pd xmm18,xmm21,xmm22
       vfmadd231pd xmm18,xmm20,qword bcst [7FFB96B7A5B8]
       vmulpd    xmm18,xmm18,xmm16
       vxorpd    xmm18,xmm18,xmm2
       vfmadd231pd xmm18,xmm19,xmm3
       vxorpd    xmm21,xmm2,xmm3
       vfmadd213pd xmm5,xmm18,xmm21
       vfmadd231pd xmm5,xmm16,qword bcst [7FFB96B7A5C0]
       vsubpd    xmm5,xmm0,xmm5
       vmovaps   xmm16,xmm4
       vmulpd    xmm16,xmm19,xmm16
       vmovddup  xmm18,qword ptr [7FFB96B7A5C8]
       vsubpd    xmm19,xmm16,xmm18
       vmovddup  xmm21,qword ptr [7FFB96B7A5D0]
       vfmadd213pd xmm21,xmm4,qword bcst [7FFB96B7A5D8]
       vmovddup  xmm22,qword ptr [7FFB96B7A5E0]
       vfmadd213pd xmm22,xmm4,qword bcst [7FFB96B7A5E8]
       vmovddup  xmm23,qword ptr [7FFB96B7A5F0]
       vfmadd213pd xmm4,xmm23,qword bcst [7FFB96B7A5F8]
       vfmadd231pd xmm4,xmm17,xmm22
       vfmadd213pd xmm20,xmm21,xmm4
       vmovddup  xmm4,qword ptr [7FFB96B7A600]
       vpandd    xmm21,xmm4,xmm1
       vxorps    xmm22,xmm22,xmm22
       vpcmpeqq  k1,xmm22,xmm21
       vaddpd    xmm18,xmm18,xmm19
       vsubpd    xmm16,xmm18,xmm16
       vfmadd213pd xmm3,xmm0,xmm16
       vfmadd213pd xmm17,xmm20,xmm3
       vsubpd    xmm0,xmm17,xmm19
       vpblendmq xmm8{k1},xmm0,xmm5
       vpsrlq    xmm0,xmm6,3F
       vpsrlq    xmm1,xmm1,1
       vpternlogq xmm3,xmm1,xmm0,11
       vpternlogq xmm3,xmm1,xmm0,0F8
       vpand     xmm0,xmm3,xmm4
       vpcmpeqq  k1,xmm22,xmm0
       vxorpd    xmm8{k1},xmm2,xmm8
M01_L00:
       vpcmpgtq  k1,xmm7,[7FFB96B7A610]
       vpblendmq xmm0{k1},xmm6,xmm8
       vmovups   [rcx],xmm0
       mov       rax,rcx
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       ret
M01_L01:
       vmulpd    xmm8,xmm6,xmm6
       vmovaps   xmm0,xmm8
       vpcmpgtq  xmm1,xmm7,[7FFB96B7A620]
       vptest    xmm1,xmm1
       je        short M01_L02
       vmulpd    xmm0,xmm8,xmm6
       vmulpd    xmm1,xmm8,xmm8
       vmovddup  xmm2,qword ptr [7FFB96B7A5B8]
       vfmadd213pd xmm2,xmm8,qword bcst [7FFB96B7A598]
       vmulpd    xmm3,xmm1,xmm1
       vmovddup  xmm4,qword ptr [7FFB96B7A5A0]
       vfmadd213pd xmm4,xmm8,qword bcst [7FFB96B7A5A8]
       vmovddup  xmm5,qword ptr [7FFB96B7A5B0]
       vfmadd213pd xmm8,xmm5,qword bcst [7FFB96B7A630]
       vfmadd213pd xmm1,xmm4,xmm8
       vfmadd213pd xmm2,xmm3,xmm1
       vmovaps   xmm8,xmm2
       vfmadd213pd xmm8,xmm0,xmm6
       jmp       near ptr M01_L00
M01_L02:
       vmulpd    xmm8,xmm6,xmm0
       vfmadd132pd xmm8,xmm6,qword bcst [7FFB96B7A630]
       jmp       near ptr M01_L00
M01_L03:
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       jmp       qword ptr [7FFB96B57F00]; Precode of System.Runtime.Intrinsics.VectorMath.<SinDouble>g__ScalarFallback|34_0[[System.Runtime.Intrinsics.Vector128`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Double>)
; Total bytes of code 738
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Double, System.Private.CoreLib]].Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdx,17BEC800BF0
       mov       rbx,[rdx]
       mov       rdx,17BEC800BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovups   xmm0,[rbx+rdi]
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+30]
       call      qword ptr [7FFB96ACEA00]; System.Runtime.Intrinsics.VectorMath.CosDouble[[System.Runtime.Intrinsics.Vector128`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Double>)
       vmovsd    xmm0,qword ptr [rsp+30]
       vmovsd    xmm1,qword ptr [rsp+38]
       lea       rax,[rsi+rdi]
       vmovsd    qword ptr [rax],xmm0
       vmovsd    qword ptr [rax+8],xmm1
       add       rdi,10
       dec       ebp
       jne       short M00_L00
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 113

; System.Runtime.Intrinsics.VectorMath.CosDouble[[System.Runtime.Intrinsics.Vector128`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Double>)
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       vmovaps   [rsp+10],xmm7
       vmovaps   [rsp],xmm8
       vmovups   xmm0,[rdx]
       vandpd    xmm6,xmm0,qword bcst [7FFB96B8A570]
       vmovddup  xmm0,qword ptr [7FFB96B8A578]
       vpcmpgtq  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L01
       vmovddup  xmm0,qword ptr [7FFB96B8A580]
       vpcmpgtq  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L03
       vmovddup  xmm0,qword ptr [7FFB96B8A588]
       vmovaps   xmm1,xmm0
       vfmadd231pd xmm1,xmm6,qword bcst [7FFB96B8A590]
       vsubpd    xmm0,xmm1,xmm0
       vmovaps   xmm2,xmm6
       vfmadd231pd xmm2,xmm0,qword bcst [7FFB96B8A598]
       vmulpd    xmm3,xmm0,qword bcst [7FFB96B8A5A0]
       vsubpd    xmm4,xmm2,xmm3
       vsubpd    xmm2,xmm2,xmm4
       vsubpd    xmm3,xmm2,xmm3
       vmovddup  xmm2,qword ptr [7FFB96B8A5A8]
       vxorpd    xmm3,xmm3,xmm2
       vfmadd231pd xmm3,xmm0,qword bcst [7FFB96B8A5B0]
       vsubpd    xmm0,xmm4,xmm3
       vsubpd    xmm4,xmm4,xmm0
       vsubpd    xmm3,xmm4,xmm3
       vmulpd    xmm4,xmm0,xmm0
       vmovaps   xmm5,xmm4
       vmulpd    xmm16,xmm0,xmm5
       vmulpd    xmm17,xmm5,xmm5
       vmovaps   xmm18,xmm17
       vmovddup  xmm19,qword ptr [7FFB96B8A5B8]
       vmulpd    xmm20,xmm18,xmm18
       vmovddup  xmm21,qword ptr [7FFB96B8A5C0]
       vfmadd213pd xmm21,xmm5,qword bcst [7FFB96B8A5C8]
       vmovddup  xmm22,qword ptr [7FFB96B8A5D0]
       vfmadd213pd xmm22,xmm5,qword bcst [7FFB96B8A5D8]
       vfmadd213pd xmm18,xmm21,xmm22
       vfmadd231pd xmm18,xmm20,qword bcst [7FFB96B8A5E0]
       vmulpd    xmm18,xmm18,xmm16
       vxorpd    xmm18,xmm18,xmm2
       vfmadd231pd xmm18,xmm19,xmm3
       vxorpd    xmm21,xmm2,xmm3
       vfmadd213pd xmm5,xmm18,xmm21
       vfmadd231pd xmm5,xmm16,qword bcst [7FFB96B8A5E8]
       vsubpd    xmm5,xmm0,xmm5
       vmovaps   xmm16,xmm4
       vmulpd    xmm16,xmm19,xmm16
       vmovddup  xmm7,qword ptr [7FFB96B8A5F0]
       vsubpd    xmm18,xmm16,xmm7
       vmovddup  xmm19,qword ptr [7FFB96B8A5F8]
       vfmadd213pd xmm19,xmm4,qword bcst [7FFB96B8A600]
       vmovddup  xmm21,qword ptr [7FFB96B8A608]
       vfmadd213pd xmm21,xmm4,qword bcst [7FFB96B8A610]
       vmovddup  xmm22,qword ptr [7FFB96B8A618]
       vfmadd213pd xmm4,xmm22,qword bcst [7FFB96B8A620]
       vfmadd231pd xmm4,xmm17,xmm21
       vfmadd213pd xmm19,xmm20,xmm4
       vaddpd    xmm4,xmm18,xmm7
       vsubpd    xmm4,xmm4,xmm16
       vfmadd213pd xmm3,xmm0,xmm4
       vfmadd213pd xmm17,xmm19,xmm3
       vsubpd    xmm0,xmm17,xmm18
       vmovddup  xmm3,qword ptr [7FFB96B8A628]
       vpand     xmm4,xmm3,xmm1
       vxorps    xmm16,xmm16,xmm16
       vpcmpeqq  k1,xmm16,xmm4
       vpblendmq xmm8{k1},xmm5,xmm0
       vpaddq    xmm0,xmm3,xmm1
       vpandq    xmm0,xmm0,qword bcst [7FFB96B8A630]
       vpcmpeqq  k1,xmm16,xmm0
       vxorpd    xmm0,xmm8,xmm2
       vpblendmq xmm8{k1},xmm0,xmm8
M01_L00:
       vpcmpgtq  k1,xmm6,[7FFB96B8A640]
       vpblendmq xmm0{k1},xmm7,xmm8
       vmovups   [rcx],xmm0
       mov       rax,rcx
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       ret
M01_L01:
       vmovups   xmm0,[rdx]
       vmulpd    xmm8,xmm0,[rdx]
       vmovaps   xmm0,xmm8
       vpcmpgtq  xmm1,xmm6,[7FFB96B8A650]
       vptest    xmm1,xmm1
       je        short M01_L02
       vmulpd    xmm1,xmm8,xmm8
       vmovddup  xmm2,qword ptr [7FFB96B8A5F8]
       vfmadd213pd xmm2,xmm8,qword bcst [7FFB96B8A600]
       vmulpd    xmm3,xmm1,xmm1
       vmovddup  xmm4,qword ptr [7FFB96B8A608]
       vfmadd213pd xmm4,xmm8,qword bcst [7FFB96B8A610]
       vmovddup  xmm5,qword ptr [7FFB96B8A618]
       vfmadd213pd xmm8,xmm5,qword bcst [7FFB96B8A620]
       vfmadd213pd xmm1,xmm4,xmm8
       vfmadd213pd xmm2,xmm3,xmm1
       vfmadd213pd xmm2,xmm0,qword bcst [7FFB96B8A660]
       vmovddup  xmm7,qword ptr [7FFB96B8A5F0]
       vmovaps   xmm8,xmm2
       vfmadd213pd xmm8,xmm0,xmm7
       jmp       near ptr M01_L00
M01_L02:
       vmovddup  xmm7,qword ptr [7FFB96B8A5F0]
       vmovaps   xmm8,xmm7
       vfmadd231pd xmm8,xmm0,qword bcst [7FFB96B8A660]
       jmp       near ptr M01_L00
M01_L03:
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       jmp       qword ptr [7FFB96B67F00]; Precode of System.Runtime.Intrinsics.VectorMath.<CosDouble>g__ScalarFallback|0_0[[System.Runtime.Intrinsics.Vector128`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Double>)
; Total bytes of code 749
```
