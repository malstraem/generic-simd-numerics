## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  48.12 μs | 0.959 μs | 1.141 μs |      99 B |
| Subtract        |  46.83 μs | 0.112 μs | 0.094 μs |      99 B |
| Multiply        |  53.85 μs | 0.408 μs | 0.048 μs |      99 B |
| Divide          |  59.88 μs | 0.230 μs | 0.203 μs |      99 B |
| Abs             |  41.08 μs | 1.290 μs | 3.741 μs |      86 B |
| Sum             |  38.03 μs | 0.096 μs | 0.085 μs |      91 B |
| Dot             |  51.90 μs | 0.170 μs | 0.142 μs |     113 B |
| LengthSquared   |  42.14 μs | 0.110 μs | 0.102 μs |      95 B |
| DistanceSquared |  61.23 μs | 0.126 μs | 0.112 μs |     121 B |
| Root            |  96.79 μs | 0.330 μs | 0.309 μs |      77 B |
| Length          |  98.50 μs | 0.369 μs | 0.346 μs |      95 B |
| Distance        |  96.40 μs | 0.326 μs | 0.273 μs |     125 B |
| Normalize       | 160.54 μs | 0.590 μs | 0.552 μs |     110 B |
| Sin             | 603.70 μs | 1.977 μs | 1.850 μs |     750 B |
| Cos             | 603.38 μs | 2.102 μs | 1.966 μs |     750 B |

```assembly
; System.Numerics.Bench.StressVector3.Add()
       mov       rax,20AC0000BE0
       mov       rax,[rax]
       mov       rcx,20AC0000BE8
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
       vaddps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVector3.Subtract()
       mov       rax,250AB400BF0
       mov       rax,[rax]
       mov       rcx,250AB400BF8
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
       vsubps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVector3.Multiply()
       mov       rax,19CE3000BF0
       mov       rax,[rax]
       mov       rcx,19CE3000BF8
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
       vmulps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVector3.Divide()
       mov       rax,2C34C000BE0
       mov       rax,[rax]
       mov       rcx,2C34C000BE8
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
       vdivps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

```assembly
; System.Numerics.Bench.StressVector3.Abs()
       mov       rax,2A62D000BE0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FFF3D79CB58]
       mov       rcx,2A62D000BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm1,qword ptr [rax+rdx]
       vinsertps xmm1,xmm1,dword ptr [rax+rdx+8],28
       vandps    xmm1,xmm1,xmm0
       vmovsd    qword ptr [rcx+rdx],xmm1
       vextractps dword ptr [rcx+rdx+8],xmm1,2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 86
```

```assembly
; System.Numerics.Bench.StressVector3.Sum()
       xor       eax,eax
       mov       rcx,2774D800BE0
       mov       rcx,[rcx]
       mov       rdx,2774D800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm1,xmm1,xmm0
       vpermilps xmm0,xmm0,0AA
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 91
```

```assembly
; System.Numerics.Bench.StressVector3.Dot()
       xor       eax,eax
       mov       rcx,1650BC00BE0
       mov       rcx,[rcx]
       mov       rdx,1650BC00C00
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
       vmulps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm1,xmm1,xmm0
       vpermilps xmm0,xmm0,0AA
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 113
```

```assembly
; System.Numerics.Bench.StressVector3.LengthSquared()
       xor       eax,eax
       mov       rcx,25B7C400BE0
       mov       rcx,[rcx]
       mov       rdx,25B7C400C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm1,xmm1,xmm0
       vpermilps xmm0,xmm0,0AA
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 95
```

```assembly
; System.Numerics.Bench.StressVector3.DistanceSquared()
       xor       eax,eax
       mov       rcx,265F7400BE0
       mov       rcx,[rcx]
       mov       rdx,265F7400C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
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
       vsubps    xmm0,xmm0,xmm1
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm1,xmm1,xmm0
       vpermilps xmm0,xmm0,0AA
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 121
```

```assembly
; System.Numerics.Bench.StressVector3.Root()
       mov       rax,1924A400BE0
       mov       rax,[rax]
       mov       rcx,1924A400BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vinsertps xmm0,xmm0,dword ptr [rax+rdx+8],28
       vsqrtps   xmm0,xmm0
       vmovsd    qword ptr [rcx+rdx],xmm0
       vextractps dword ptr [rcx+rdx+8],xmm0,2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 77
```

```assembly
; System.Numerics.Bench.StressVector3.Length()
       xor       eax,eax
       mov       rcx,19E66400BF0
       mov       rcx,[rcx]
       mov       rdx,19E66400C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm1,xmm1,xmm0
       vpermilps xmm0,xmm0,0AA
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 95
```

```assembly
; System.Numerics.Bench.StressVector3.Distance()
       xor       eax,eax
       mov       rcx,1F963400BE0
       mov       rcx,[rcx]
       mov       rdx,1F963400C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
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
       vsubps    xmm0,xmm0,xmm1
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm1,xmm1,xmm0
       vpermilps xmm0,xmm0,0AA
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 125
```

```assembly
; System.Numerics.Bench.StressVector3.Normalize()
       mov       rax,139C9800BE0
       mov       rax,[rax]
       mov       rcx,139C9800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vinsertps xmm0,xmm0,dword ptr [rax+rdx+8],28
       vmulps    xmm1,xmm0,xmm0
       vpermilps xmm2,xmm1,0B1
       vaddps    xmm2,xmm2,xmm1
       vpermilps xmm1,xmm1,0AA
       vaddps    xmm1,xmm2,xmm1
       vbroadcastss xmm1,xmm1
       vsqrtps   xmm1,xmm1
       vdivps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+rdx],xmm0
       vextractps dword ptr [rcx+rdx+8],xmm0,2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 110
```

```assembly
; System.Numerics.Bench.StressVector3.Sin()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdx,1C02EC00BF0
       mov       rbx,[rdx]
       mov       rdx,1C02EC00BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vinsertps xmm0,xmm0,dword ptr [rbx+rdi+8],28
       vinsertps xmm0,xmm0,xmm0,38
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF3D6DE3D0]; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovups   xmm0,[rsp+30]
       vmovsd    qword ptr [rsi+rdi],xmm0
       vextractps dword ptr [rsi+rdi+8],xmm0,2
       add       rdi,0C
       dec       ebp
       jne       short M00_L00
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 121

; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rbx,rcx
       vmovups   xmm0,[rdx]
       vandps    xmm6,xmm0,dword bcst [7FFF3D7AA5A8]
       vbroadcastss xmm0,dword ptr [7FFF3D7AA5AC]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FFF3D7AA5B0]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vbroadcastsd ymm1,qword ptr [7FFF3D7AA5B8]
       vmovaps   ymm2,ymm1
       vfmadd231pd ymm2,ymm0,qword bcst [7FFF3D7AA5C0]
       vsubpd    ymm1,ymm2,ymm1
       vfmadd231pd ymm0,ymm1,qword bcst [7FFF3D7AA5C8]
       vmulpd    ymm3,ymm1,qword bcst [7FFF3D7AA5D0]
       vsubpd    ymm4,ymm0,ymm3
       vsubpd    ymm0,ymm0,ymm4
       vsubpd    ymm3,ymm0,ymm3
       vbroadcastsd ymm0,qword ptr [7FFF3D7AA5D8]
       vxorpd    ymm3,ymm3,ymm0
       vfmadd231pd ymm3,ymm1,qword bcst [7FFF3D7AA5E0]
       vsubpd    ymm4,ymm4,ymm3
       vmulpd    ymm1,ymm4,ymm4
       vmovaps   ymm3,ymm1
       vbroadcastsd ymm5,qword ptr [7FFF3D7AA5E8]
       vfmadd213pd ymm5,ymm3,qword bcst [7FFF3D7AA5F0]
       vmulpd    ymm16,ymm3,ymm3
       vbroadcastsd ymm17,qword ptr [7FFF3D7AA5F8]
       vfmadd213pd ymm17,ymm3,qword bcst [7FFF3D7AA600]
       vfmadd231pd ymm17,ymm16,ymm5
       vmulpd    ymm3,ymm4,ymm3
       vfmadd231pd ymm4,ymm3,ymm17
       vmovaps   ymm3,ymm16
       vbroadcastsd ymm5,qword ptr [7FFF3D7AA608]
       vfmadd213pd ymm5,ymm1,qword bcst [7FFF3D7AA610]
       vbroadcastsd ymm17,qword ptr [7FFF3D7AA618]
       vfmadd213pd ymm17,ymm1,qword bcst [7FFF3D7AA620]
       vfmadd213pd ymm5,ymm16,ymm17
       vbroadcastsd ymm16,qword ptr [7FFF3D7AA628]
       vfmadd213pd ymm1,ymm16,qword bcst [7FFF3D7AA630]
       vfmadd213pd ymm3,ymm5,ymm1
       vbroadcastsd ymm1,qword ptr [7FFF3D7AA638]
       vpand     ymm5,ymm1,ymm2
       vxorps    ymm16,ymm16,ymm16
       vpcmpeqq  k1,ymm16,ymm5
       vpblendmq ymm3{k1},ymm4,ymm3
       vpaddq    ymm1,ymm1,ymm2
       vpandq    ymm1,ymm1,qword bcst [7FFF3D7AA640]
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm1
       vxorpd    ymm0,ymm0,ymm3
       vpblendmq ymm0{k1},ymm0,ymm3
       vcvtpd2ps xmm7,ymm0
M01_L00:
       vpcmpgtd  k1,xmm6,[7FFF3D7AA650]
       vbroadcastss xmm0,dword ptr [7FFF3D7AA660]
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
       vpcmpgtd  xmm0,xmm6,[7FFF3D7AA670]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmmword ptr [rdx]
       vmulpd    ymm0,ymm0,ymm0
       vmovaps   ymm1,ymm0
       vmulpd    ymm2,ymm1,ymm1
       vmovaps   ymm3,ymm2
       vmulpd    ymm1,ymm1,qword bcst [7FFF3D7AA680]
       vbroadcastsd ymm4,qword ptr [7FFF3D7AA688]
       vsubpd    ymm4,ymm4,ymm1
       vbroadcastsd ymm5,qword ptr [7FFF3D7AA688]
       vsubpd    ymm5,ymm5,ymm4
       vsubpd    ymm1,ymm5,ymm1
       vaddpd    ymm1,ymm1,ymm4
       vbroadcastsd ymm4,qword ptr [7FFF3D7AA690]
       vfmadd213pd ymm4,ymm0,qword bcst [7FFF3D7AA698]
       vbroadcastsd ymm5,qword ptr [7FFF3D7AA6A0]
       vfmadd213pd ymm0,ymm5,qword bcst [7FFF3D7AA6A8]
       vfmadd213pd ymm2,ymm4,ymm0
       vfmadd213pd ymm2,ymm3,ymm1
       vcvtpd2ps xmm7,ymm2
       jmp       near ptr M01_L00
M01_L03:
       vbroadcastss xmm7,dword ptr [7FFF3D7AA6B0]
       vmovups   xmm0,[rdx]
       vmulps    xmm0,xmm0,[rdx]
       vfmadd213ps xmm7,xmm0,dword bcst [7FFF3D7AA660]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FFF3D777B58]; Precode of System.Runtime.Intrinsics.VectorMath.<CosSingle>g__ScalarFallback|1_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 629
```

```assembly
; System.Numerics.Bench.StressVector3.Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdx,13DB3400BF0
       mov       rbx,[rdx]
       mov       rdx,13DB3400BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vinsertps xmm0,xmm0,dword ptr [rbx+rdi+8],28
       vinsertps xmm0,xmm0,xmm0,38
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF3D6BE700]; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovups   xmm0,[rsp+30]
       vmovsd    qword ptr [rsi+rdi],xmm0
       vextractps dword ptr [rsi+rdi+8],xmm0,2
       add       rdi,0C
       dec       ebp
       jne       short M00_L00
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 121

; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rbx,rcx
       vmovups   xmm0,[rdx]
       vandps    xmm6,xmm0,dword bcst [7FFF3D78A468]
       vbroadcastss xmm0,dword ptr [7FFF3D78A46C]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FFF3D78A470]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vbroadcastsd ymm1,qword ptr [7FFF3D78A478]
       vmovaps   ymm2,ymm1
       vfmadd231pd ymm2,ymm0,qword bcst [7FFF3D78A480]
       vsubpd    ymm1,ymm2,ymm1
       vfmadd231pd ymm0,ymm1,qword bcst [7FFF3D78A488]
       vmulpd    ymm3,ymm1,qword bcst [7FFF3D78A490]
       vsubpd    ymm4,ymm0,ymm3
       vsubpd    ymm0,ymm0,ymm4
       vsubpd    ymm3,ymm0,ymm3
       vbroadcastsd ymm0,qword ptr [7FFF3D78A498]
       vxorpd    ymm3,ymm3,ymm0
       vfmadd231pd ymm3,ymm1,qword bcst [7FFF3D78A4A0]
       vsubpd    ymm4,ymm4,ymm3
       vmulpd    ymm1,ymm4,ymm4
       vmovaps   ymm3,ymm1
       vbroadcastsd ymm5,qword ptr [7FFF3D78A4A8]
       vfmadd213pd ymm5,ymm3,qword bcst [7FFF3D78A4B0]
       vmulpd    ymm16,ymm3,ymm3
       vbroadcastsd ymm17,qword ptr [7FFF3D78A4B8]
       vfmadd213pd ymm17,ymm3,qword bcst [7FFF3D78A4C0]
       vfmadd231pd ymm17,ymm16,ymm5
       vmulpd    ymm3,ymm4,ymm3
       vfmadd231pd ymm4,ymm3,ymm17
       vmovaps   ymm3,ymm16
       vbroadcastsd ymm5,qword ptr [7FFF3D78A4C8]
       vfmadd213pd ymm5,ymm1,qword bcst [7FFF3D78A4D0]
       vbroadcastsd ymm17,qword ptr [7FFF3D78A4D8]
       vfmadd213pd ymm17,ymm1,qword bcst [7FFF3D78A4E0]
       vfmadd213pd ymm5,ymm16,ymm17
       vbroadcastsd ymm16,qword ptr [7FFF3D78A4E8]
       vfmadd213pd ymm1,ymm16,qword bcst [7FFF3D78A4F0]
       vfmadd213pd ymm3,ymm5,ymm1
       vbroadcastsd ymm1,qword ptr [7FFF3D78A4F8]
       vpand     ymm5,ymm1,ymm2
       vxorps    ymm16,ymm16,ymm16
       vpcmpeqq  k1,ymm16,ymm5
       vpblendmq ymm3{k1},ymm4,ymm3
       vpaddq    ymm1,ymm1,ymm2
       vpandq    ymm1,ymm1,qword bcst [7FFF3D78A500]
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm1
       vxorpd    ymm0,ymm0,ymm3
       vpblendmq ymm0{k1},ymm0,ymm3
       vcvtpd2ps xmm7,ymm0
M01_L00:
       vpcmpgtd  k1,xmm6,[7FFF3D78A510]
       vbroadcastss xmm0,dword ptr [7FFF3D78A520]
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
       vpcmpgtd  xmm0,xmm6,[7FFF3D78A530]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmmword ptr [rdx]
       vmulpd    ymm0,ymm0,ymm0
       vmovaps   ymm1,ymm0
       vmulpd    ymm2,ymm1,ymm1
       vmovaps   ymm3,ymm2
       vmulpd    ymm1,ymm1,qword bcst [7FFF3D78A540]
       vbroadcastsd ymm4,qword ptr [7FFF3D78A548]
       vsubpd    ymm4,ymm4,ymm1
       vbroadcastsd ymm5,qword ptr [7FFF3D78A548]
       vsubpd    ymm5,ymm5,ymm4
       vsubpd    ymm1,ymm5,ymm1
       vaddpd    ymm1,ymm1,ymm4
       vbroadcastsd ymm4,qword ptr [7FFF3D78A550]
       vfmadd213pd ymm4,ymm0,qword bcst [7FFF3D78A558]
       vbroadcastsd ymm5,qword ptr [7FFF3D78A560]
       vfmadd213pd ymm0,ymm5,qword bcst [7FFF3D78A568]
       vfmadd213pd ymm2,ymm4,ymm0
       vfmadd213pd ymm2,ymm3,ymm1
       vcvtpd2ps xmm7,ymm2
       jmp       near ptr M01_L00
M01_L03:
       vbroadcastss xmm7,dword ptr [7FFF3D78A570]
       vmovups   xmm0,[rdx]
       vmulps    xmm0,xmm0,[rdx]
       vfmadd213ps xmm7,xmm0,dword bcst [7FFF3D78A520]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FFF3D757BE8]; Precode of System.Runtime.Intrinsics.VectorMath.<CosSingle>g__ScalarFallback|1_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 629
```
