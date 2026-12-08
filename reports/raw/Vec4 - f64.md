## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  55.32 μs | 0.130 μs | 0.115 μs |      81 B |
| Subtract        |  55.16 μs | 0.204 μs | 0.191 μs |      81 B |
| Multiply        |  55.34 μs | 0.108 μs | 0.096 μs |      81 B |
| Divide          |  86.35 μs | 0.142 μs | 0.133 μs |      81 B |
| Sum             |  33.62 μs | 0.116 μs | 0.109 μs |      79 B |
| Dot             |  46.99 μs | 0.036 μs | 0.032 μs |      99 B |
| LengthSquared   |  35.34 μs | 0.046 μs | 0.043 μs |      83 B |
| DistanceSquared |  49.97 μs | 0.276 μs | 0.258 μs |     103 B |
| Transform       |  65.31 μs | 0.238 μs | 0.223 μs |     119 B |
| Cross           |  85.59 μs | 0.227 μs | 0.212 μs |     139 B |
| Abs             |  50.33 μs | 0.411 μs | 0.343 μs |      71 B |
| Root            |  155.5 μs | 0.061 μs | 0.057 μs |      60 B |
| Length          | 160.85 μs | 0.133 μs | 0.125 μs |      87 B |
| Distance        | 160.88 μs | 0.125 μs | 0.098 μs |     107 B |
| Normalize       | 243.98 μs | 0.489 μs | 0.457 μs |      97 B |
| Sin             | 717.35 μs | 2.163 μs | 2.023 μs |     858 B |
| Cos             | 693.64 μs | 1.922 μs | 1.605 μs |     872 B |

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Add()
       mov       rax,1E524800BF8
       mov       rax,[rax]
       mov       rcx,1E524800C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vaddpd    ymm0,ymm0,[rax+r10+10]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 81
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Subtract()
       mov       rax,28D7F000BF8
       mov       rax,[rax]
       mov       rcx,28D7F000C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vsubpd    ymm0,ymm0,[rax+r10+10]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 81
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,21DEC400BF8
       mov       rax,[rax]
       mov       rcx,21DEC400C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmulpd    ymm0,ymm0,[rax+r10+10]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 81
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Divide()
       mov       rax,20621800BF8
       mov       rax,[rax]
       mov       rcx,20621800C00
       mov       rcx,[rcx]
       xor       edx,edx
       nop       dword ptr [rax]
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vdivpd    ymm0,ymm0,[rax+r10+10]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 81
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Sum()
       mov       rax,2EA46400BF8
       mov       rax,[rax]
       mov       rcx,2EA46400C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx*4+10]
       vpermilpd ymm1,ymm0,55
       vaddpd    ymm0,ymm1,ymm0
       vextractf128 xmm1,ymm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 79
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,24A0F800BF8
       mov       rcx,[rcx]
       mov       rdx,24A0F800C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       vmovups   ymm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       vmulpd    ymm0,ymm0,[rcx+r10+10]
       vpermilpd ymm1,ymm0,55
       vaddpd    ymm0,ymm1,ymm0
       vextractf128 xmm1,ymm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].LengthSquared()
       mov       rax,20144400BF8
       mov       rax,[rax]
       mov       rcx,20144400C08
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx*4+10]
       vmulpd    ymm0,ymm0,ymm0
       vpermilpd ymm1,ymm0,55
       vaddpd    ymm0,ymm1,ymm0
       vextractf128 xmm1,ymm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 83
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,2A741000BF8
       mov       rcx,[rcx]
       mov       rdx,2A741000C08
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       vmovups   ymm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       vsubpd    ymm0,ymm0,[rcx+r10+10]
       vmulpd    ymm0,ymm0,ymm0
       vpermilpd ymm1,ymm0,55
       vaddpd    ymm0,ymm1,ymm0
       vextractf128 xmm1,ymm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 103
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Cross()
       mov       rax,241DE800BF8
       mov       rax,[rax]
       mov       rcx,241DE800C00
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm1,[rax+r10+10]
       vpermq    ymm2,ymm0,0C9
       vpermq    ymm3,ymm1,0D2
       vmulpd    ymm2,ymm3,ymm2
       vpermq    ymm0,ymm0,0D2
       vpermq    ymm1,ymm1,0C9
       vmulpd    ymm0,ymm1,ymm0
       vsubpd    ymm0,ymm2,ymm0
       vextractf128 xmm1,ymm2,1
       vextractf128 xmm2,ymm0,1
       vunpckhpd xmm1,xmm1,xmm1
       vunpcklpd xmm1,xmm2,xmm1
       vinsertf128 ymm0,ymm0,xmm1,1
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 139
```

```assembly
; System.Numerics.Bench.StressVec4UI`1[[System.Double, System.Private.CoreLib]].Transform()
       mov       rax,1ADE4400BF8
       mov       rax,[rax]
       mov       rcx,1ADE4400C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx]
       vpermq    ymm1,ymm0,0FF
       vpermq    ymm2,ymm0,0AA
       vpermq    ymm3,ymm0,55
       vpermq    ymm0,ymm0,0
       vmulpd    ymm0,ymm0,[7FF8AF72E3C0]
       vfmadd231pd ymm0,ymm3,[7FF8AF72E3E0]
       vfmadd231pd ymm0,ymm2,[7FF8AF72E400]
       vfmadd231pd ymm0,ymm1,[7FF8AF72E420]
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 119
```

```assembly
; System.Numerics.Bench.StressVec4I`1[[System.Double, System.Private.CoreLib]].Abs()
       mov       rax,1C74C800BF8
       mov       rax,[rax]
       vbroadcastsd ymm0,qword ptr [7FF8AF6FD468]
       mov       rcx,1C74C800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       xchg      ax,ax
M00_L00:
       vandpd    ymm1,ymm0,[rax+rdx]
       vmovups   [rcx+rdx],ymm1
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 71
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Double, System.Private.CoreLib]].Root()
       mov       rax,259FE800BF8
       mov       rax,[rax]
       mov       rcx,259FE800C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vsqrtpd   ymm0,[rax+rdx]
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 60
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Double, System.Private.CoreLib]].Length()
       mov       rax,197DA801568
       mov       rax,[rax]
       mov       rcx,197DA801578
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx*4+10]
       vmulpd    ymm0,ymm0,ymm0
       vpermilpd ymm1,ymm0,5
       vaddpd    ymm0,ymm1,ymm0
       vperm2f128 ymm1,ymm0,ymm0,1
       vaddpd    ymm0,ymm1,ymm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rcx+rdx+10],xmm0
       add       rdx,8
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 87
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Double, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,2AC7A401568
       mov       rcx,[rcx]
       mov       rdx,2AC7A401578
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       mov       r10,r8
       shl       r10,5
       vmovups   ymm0,[rcx+r10+10]
       inc       eax
       mov       r10d,eax
       shl       r10,5
       vsubpd    ymm0,ymm0,[rcx+r10+10]
       vmulpd    ymm0,ymm0,ymm0
       vpermilpd ymm1,ymm0,5
       vaddpd    ymm0,ymm1,ymm0
       vperm2f128 ymm1,ymm0,ymm0,1
       vaddpd    ymm0,ymm1,ymm0
       vsqrtsd   xmm0,xmm0,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       vzeroupper
       ret
; Total bytes of code 107
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Double, System.Private.CoreLib]].Normalize()
       mov       rax,26A92000BF8
       mov       rax,[rax]
       mov       rcx,26A92000C00
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx]
       vmulpd    ymm1,ymm0,ymm0
       vpermilpd ymm2,ymm1,55
       vaddpd    ymm1,ymm2,ymm1
       vextractf128 xmm2,ymm1,1
       vaddpd    xmm1,xmm2,xmm1
       vsqrtsd   xmm1,xmm1,xmm1
       vbroadcastsd ymm1,xmm1
       vdivpd    ymm0,ymm0,ymm1
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 97
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Double, System.Private.CoreLib]].Sin()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rdx,25C40C00BD0
       mov       rbx,[rdx]
       mov       rdx,25C40C00BD8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovups   ymm0,[rbx+rdi]
       vmovups   [rsp+20],ymm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FF8CE71DCF8]; System.Runtime.Intrinsics.VectorMath.SinDouble[[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Double>)
       vmovups   ymm0,[rsp+40]
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       dec       ebp
       jne       short M00_L00
       vzeroupper
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 102

; System.Runtime.Intrinsics.VectorMath.SinDouble[[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Double>)
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       vmovaps   [rsp+10],xmm7
       vmovaps   [rsp],xmm8
       vmovups   ymm6,[rdx]
       vandpd    ymm7,ymm6,qword bcst [7FF8CE7E6C38]
       vbroadcastsd ymm0,qword ptr [7FF8CE7E6C40]
       vpcmpgtq  ymm0,ymm0,ymm7
       vpcmpeqd  ymm1,ymm1,ymm1
       vptest    ymm0,ymm1
       jb        near ptr M01_L01
       vbroadcastsd ymm0,qword ptr [7FF8CE7E6C48]
       vpcmpgtq  ymm0,ymm0,ymm7
       vpcmpeqd  ymm1,ymm1,ymm1
       vptest    ymm0,ymm1
       jae       near ptr M01_L03
       vbroadcastsd ymm0,qword ptr [7FF8CE7E6C50]
       vmovaps   ymm1,ymm0
       vfmadd231pd ymm1,ymm7,qword bcst [7FF8CE7E6C58]
       vsubpd    ymm0,ymm1,ymm0
       vmovaps   ymm2,ymm7
       vfmadd231pd ymm2,ymm0,qword bcst [7FF8CE7E6C60]
       vmulpd    ymm3,ymm0,qword bcst [7FF8CE7E6C68]
       vsubpd    ymm4,ymm2,ymm3
       vsubpd    ymm2,ymm2,ymm4
       vsubpd    ymm3,ymm2,ymm3
       vbroadcastsd ymm2,qword ptr [7FF8CE7E6C70]
       vxorpd    ymm3,ymm3,ymm2
       vfmadd231pd ymm3,ymm0,qword bcst [7FF8CE7E6C78]
       vsubpd    ymm0,ymm4,ymm3
       vsubpd    ymm4,ymm4,ymm0
       vsubpd    ymm3,ymm4,ymm3
       vmulpd    ymm4,ymm0,ymm0
       vmovaps   ymm5,ymm4
       vmulpd    ymm16,ymm0,ymm5
       vmulpd    ymm17,ymm5,ymm5
       vmovaps   ymm18,ymm17
       vbroadcastsd ymm19,qword ptr [7FF8CE7E6C80]
       vmulpd    ymm20,ymm18,ymm18
       vbroadcastsd ymm21,qword ptr [7FF8CE7E6C88]
       vfmadd213pd ymm21,ymm5,qword bcst [7FF8CE7E6C90]
       vbroadcastsd ymm22,qword ptr [7FF8CE7E6C98]
       vfmadd213pd ymm22,ymm5,qword bcst [7FF8CE7E6CA0]
       vfmadd213pd ymm18,ymm21,ymm22
       vfmadd231pd ymm18,ymm20,qword bcst [7FF8CE7E6CA8]
       vmulpd    ymm18,ymm18,ymm16
       vxorpd    ymm18,ymm18,ymm2
       vfmadd231pd ymm18,ymm19,ymm3
       vxorpd    ymm21,ymm2,ymm3
       vfmadd213pd ymm5,ymm18,ymm21
       vfmadd231pd ymm5,ymm16,qword bcst [7FF8CE7E6CB0]
       vsubpd    ymm5,ymm0,ymm5
       vmovaps   ymm16,ymm4
       vmulpd    ymm16,ymm19,ymm16
       vbroadcastsd ymm18,qword ptr [7FF8CE7E6CB8]
       vsubpd    ymm19,ymm16,ymm18
       vbroadcastsd ymm21,qword ptr [7FF8CE7E6CC0]
       vfmadd213pd ymm21,ymm4,qword bcst [7FF8CE7E6CC8]
       vbroadcastsd ymm22,qword ptr [7FF8CE7E6CD0]
       vfmadd213pd ymm22,ymm4,qword bcst [7FF8CE7E6CD8]
       vbroadcastsd ymm23,qword ptr [7FF8CE7E6CE0]
       vfmadd213pd ymm4,ymm23,qword bcst [7FF8CE7E6CE8]
       vfmadd231pd ymm4,ymm17,ymm22
       vfmadd213pd ymm20,ymm21,ymm4
       vbroadcastsd ymm4,qword ptr [7FF8CE7E6CF0]
       vpandd    ymm21,ymm4,ymm1
       vxorps    ymm22,ymm22,ymm22
       vpcmpeqq  k1,ymm22,ymm21
       vaddpd    ymm18,ymm18,ymm19
       vsubpd    ymm16,ymm18,ymm16
       vfmadd213pd ymm3,ymm0,ymm16
       vfmadd213pd ymm17,ymm20,ymm3
       vsubpd    ymm0,ymm17,ymm19
       vpblendmq ymm8{k1},ymm0,ymm5
       vpsrlq    ymm0,ymm6,3F
       vpsrlq    ymm1,ymm1,1
       vpternlogq ymm3,ymm1,ymm0,11
       vpternlogq ymm3,ymm1,ymm0,0F8
       vpand     ymm0,ymm3,ymm4
       vxorps    ymm1,ymm1,ymm1
       vpcmpeqq  k1,ymm1,ymm0
       vxorpd    ymm8{k1},ymm2,ymm8
M01_L00:
       vpcmpgtq  k1,ymm7,[7FF8CE7E6D00]
       vpblendmq ymm0{k1},ymm6,ymm8
       vmovups   [rcx],ymm0
       mov       rax,rcx
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       ret
M01_L01:
       vmulpd    ymm8,ymm6,ymm6
       vmovaps   ymm0,ymm8
       vpcmpgtq  ymm1,ymm7,[7FF8CE7E6D20]
       vptest    ymm1,ymm1
       je        short M01_L02
       vmulpd    ymm0,ymm8,ymm6
       vmulpd    ymm1,ymm8,ymm8
       vbroadcastsd ymm2,qword ptr [7FF8CE7E6CA8]
       vfmadd213pd ymm2,ymm8,qword bcst [7FF8CE7E6C88]
       vmulpd    ymm3,ymm1,ymm1
       vbroadcastsd ymm4,qword ptr [7FF8CE7E6C90]
       vfmadd213pd ymm4,ymm8,qword bcst [7FF8CE7E6C98]
       vbroadcastsd ymm5,qword ptr [7FF8CE7E6CA0]
       vfmadd213pd ymm8,ymm5,qword bcst [7FF8CE7E6D40]
       vfmadd213pd ymm1,ymm4,ymm8
       vfmadd213pd ymm2,ymm3,ymm1
       vmovaps   ymm8,ymm2
       vfmadd213pd ymm8,ymm0,ymm6
       jmp       near ptr M01_L00
M01_L02:
       vmulpd    ymm8,ymm6,ymm0
       vfmadd132pd ymm8,ymm6,qword bcst [7FF8CE7E6D40]
       jmp       near ptr M01_L00
M01_L03:
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       jmp       qword ptr [7FF8CE7C7498]; Precode of System.Runtime.Intrinsics.VectorMath.<SinDouble>g__ScalarFallback|34_0[[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Double>)
; Total bytes of code 756
```

```assembly
; System.Numerics.Bench.StressVec4`1[[System.Double, System.Private.CoreLib]].Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       mov       rdx,20558800BD0
       mov       rbx,[rdx]
       mov       rdx,20558800BD8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovups   ymm0,[rbx+rdi]
       vmovups   [rsp+20],ymm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FF8CE71DBF0]; System.Runtime.Intrinsics.VectorMath.CosDouble[[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Double>)
       vmovups   ymm0,[rsp+40]
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       dec       ebp
       jne       short M00_L00
       vzeroupper
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 102

; System.Runtime.Intrinsics.VectorMath.CosDouble[[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Double>)
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       vmovaps   [rsp+10],xmm7
       vmovaps   [rsp],xmm8
       vmovups   ymm0,[rdx]
       vandpd    ymm6,ymm0,qword bcst [7FF8CE7E69C8]
       vbroadcastsd ymm0,qword ptr [7FF8CE7E69D0]
       vpcmpgtq  ymm0,ymm0,ymm6
       vpcmpeqd  ymm1,ymm1,ymm1
       vptest    ymm0,ymm1
       jb        near ptr M01_L01
       vbroadcastsd ymm0,qword ptr [7FF8CE7E69D8]
       vpcmpgtq  ymm0,ymm0,ymm6
       vpcmpeqd  ymm1,ymm1,ymm1
       vptest    ymm0,ymm1
       jae       near ptr M01_L03
       vbroadcastsd ymm0,qword ptr [7FF8CE7E69E0]
       vmovaps   ymm1,ymm0
       vfmadd231pd ymm1,ymm6,qword bcst [7FF8CE7E69E8]
       vsubpd    ymm0,ymm1,ymm0
       vmovaps   ymm2,ymm6
       vfmadd231pd ymm2,ymm0,qword bcst [7FF8CE7E69F0]
       vmulpd    ymm3,ymm0,qword bcst [7FF8CE7E69F8]
       vsubpd    ymm4,ymm2,ymm3
       vsubpd    ymm2,ymm2,ymm4
       vsubpd    ymm3,ymm2,ymm3
       vbroadcastsd ymm2,qword ptr [7FF8CE7E6A00]
       vxorpd    ymm3,ymm3,ymm2
       vfmadd231pd ymm3,ymm0,qword bcst [7FF8CE7E6A08]
       vsubpd    ymm0,ymm4,ymm3
       vsubpd    ymm4,ymm4,ymm0
       vsubpd    ymm3,ymm4,ymm3
       vmulpd    ymm4,ymm0,ymm0
       vmovaps   ymm5,ymm4
       vmulpd    ymm16,ymm0,ymm5
       vmulpd    ymm17,ymm5,ymm5
       vmovaps   ymm18,ymm17
       vbroadcastsd ymm19,qword ptr [7FF8CE7E6A10]
       vmulpd    ymm20,ymm18,ymm18
       vbroadcastsd ymm21,qword ptr [7FF8CE7E6A18]
       vfmadd213pd ymm21,ymm5,qword bcst [7FF8CE7E6A20]
       vbroadcastsd ymm22,qword ptr [7FF8CE7E6A28]
       vfmadd213pd ymm22,ymm5,qword bcst [7FF8CE7E6A30]
       vfmadd213pd ymm18,ymm21,ymm22
       vfmadd231pd ymm18,ymm20,qword bcst [7FF8CE7E6A38]
       vmulpd    ymm18,ymm18,ymm16
       vxorpd    ymm18,ymm18,ymm2
       vfmadd231pd ymm18,ymm19,ymm3
       vxorpd    ymm21,ymm2,ymm3
       vfmadd213pd ymm5,ymm18,ymm21
       vfmadd231pd ymm5,ymm16,qword bcst [7FF8CE7E6A40]
       vsubpd    ymm5,ymm0,ymm5
       vmovaps   ymm16,ymm4
       vmulpd    ymm16,ymm19,ymm16
       vbroadcastsd ymm7,qword ptr [7FF8CE7E6A48]
       vsubpd    ymm18,ymm16,ymm7
       vbroadcastsd ymm19,qword ptr [7FF8CE7E6A50]
       vfmadd213pd ymm19,ymm4,qword bcst [7FF8CE7E6A58]
       vbroadcastsd ymm21,qword ptr [7FF8CE7E6A60]
       vfmadd213pd ymm21,ymm4,qword bcst [7FF8CE7E6A68]
       vbroadcastsd ymm22,qword ptr [7FF8CE7E6A70]
       vfmadd213pd ymm4,ymm22,qword bcst [7FF8CE7E6A78]
       vfmadd231pd ymm4,ymm17,ymm21
       vfmadd213pd ymm19,ymm20,ymm4
       vaddpd    ymm4,ymm18,ymm7
       vsubpd    ymm4,ymm4,ymm16
       vfmadd213pd ymm3,ymm0,ymm4
       vfmadd213pd ymm17,ymm19,ymm3
       vsubpd    ymm0,ymm17,ymm18
       vbroadcastsd ymm3,qword ptr [7FF8CE7E6A80]
       vpand     ymm4,ymm3,ymm1
       vxorps    ymm16,ymm16,ymm16
       vpcmpeqq  k1,ymm16,ymm4
       vpblendmq ymm8{k1},ymm5,ymm0
       vpaddq    ymm0,ymm3,ymm1
       vpandq    ymm0,ymm0,qword bcst [7FF8CE7E6A88]
       vxorps    ymm1,ymm1,ymm1
       vpcmpeqq  k1,ymm1,ymm0
       vxorpd    ymm0,ymm8,ymm2
       vpblendmq ymm8{k1},ymm0,ymm8
M01_L00:
       vpcmpgtq  k1,ymm6,[7FF8CE7E6AA0]
       vpblendmq ymm0{k1},ymm7,ymm8
       vmovups   [rcx],ymm0
       mov       rax,rcx
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       ret
M01_L01:
       vmovups   ymm0,[rdx]
       vmulpd    ymm8,ymm0,[rdx]
       vmovaps   ymm0,ymm8
       vpcmpgtq  ymm1,ymm6,[7FF8CE7E6AC0]
       vptest    ymm1,ymm1
       je        short M01_L02
       vmulpd    ymm1,ymm8,ymm8
       vbroadcastsd ymm2,qword ptr [7FF8CE7E6A50]
       vfmadd213pd ymm2,ymm8,qword bcst [7FF8CE7E6A58]
       vmulpd    ymm3,ymm1,ymm1
       vbroadcastsd ymm4,qword ptr [7FF8CE7E6A60]
       vfmadd213pd ymm4,ymm8,qword bcst [7FF8CE7E6A68]
       vbroadcastsd ymm5,qword ptr [7FF8CE7E6A70]
       vfmadd213pd ymm8,ymm5,qword bcst [7FF8CE7E6A78]
       vfmadd213pd ymm1,ymm4,ymm8
       vfmadd213pd ymm2,ymm3,ymm1
       vfmadd213pd ymm2,ymm0,qword bcst [7FF8CE7E6AE0]
       vbroadcastsd ymm7,qword ptr [7FF8CE7E6A48]
       vmovaps   ymm8,ymm2
       vfmadd213pd ymm8,ymm0,ymm7
       jmp       near ptr M01_L00
M01_L02:
       vbroadcastsd ymm7,qword ptr [7FF8CE7E6A48]
       vmovaps   ymm8,ymm7
       vfmadd231pd ymm8,ymm0,qword bcst [7FF8CE7E6AE0]
       jmp       near ptr M01_L00
M01_L03:
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       vmovaps   xmm7,[rsp+10]
       vmovaps   xmm8,[rsp]
       add       rsp,38
       jmp       qword ptr [7FF8CE7C74E0]; Precode of System.Runtime.Intrinsics.VectorMath.<CosDouble>g__ScalarFallback|0_0[[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Double>)
; Total bytes of code 770
```
