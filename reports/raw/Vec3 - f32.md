## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  46.75 μs | 0.048 μs | 0.042 μs |      99 B |
| Subtract        |  46.88 μs | 0.322 μs | 0.104 μs |      99 B |
| Multiply        |  54.15 μs | 0.341 μs | 0.096 μs |      99 B |
| Divide          |  59.52 μs | 0.056 μs | 0.050 μs |      99 B |
| Sum             |  38.18 μs | 0.048 μs | 0.043 μs |      91 B |
| Dot             |  51.90 μs | 0.057 μs | 0.053 μs |     113 B |
| LengthSquared   |  42.30 μs | 0.046 μs | 0.043 μs |      95 B |
| DistanceSquared |  58.88 μs | 0.139 μs | 0.109 μs |     121 B |
| Cross           |  117.4 μs |  0.10 μs | 0.08 μs  |     161 B |
| Abs             |  89.45 μs | 0.203 μs | 0.190 μs |     124 B |
| Root            |  95.86 μs | 0.952 μs | 0.890 μs |     115 B |
| Length          |  92.28 μs | 0.184 μs | 0.154 μs |      95 B |
| Distance        |  92.75 μs | 0.300 μs | 0.266 μs |     125 B |
| Normalize       | 150.80 μs | 0.686 μs | 0.642 μs |     105 B |
| Sin             | 664.20 μs | 9.348 μs | 8.287 μs |     744 B |
| Cos             | 620.18 μs | 6.834 μs | 6.392 μs |     773 B |

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].Add()
       mov       rax,28927000BE0
       mov       rax,[rax]
       mov       rcx,28927000BE8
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
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].Subtract()
       mov       rax,20D0C800BE0
       mov       rax,[rax]
       mov       rcx,20D0C800BE8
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
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,1EA40800BF0
       mov       rax,[rax]
       mov       rcx,1EA40800BF8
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
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,24394800BF0
       mov       rax,[rax]
       mov       rcx,24394800BF8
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
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].Sum()
       xor       eax,eax
       mov       rcx,292D9400BF0
       mov       rcx,[rcx]
       mov       rdx,292D9400C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 91
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,29C8C000BF0
       mov       rcx,[rcx]
       mov       rdx,29C8C000C00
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
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 113
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       xor       eax,eax
       mov       rcx,22883800BF0
       mov       rcx,[rcx]
       mov       rdx,22883800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 95
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,22C27C00BF0
       mov       rcx,[rcx]
       mov       rdx,22C27C00C00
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
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 121
```

```assembly
; System.Numerics.Bench.StressVec3I`1[[System.Single, System.Private.CoreLib]].Abs()
       sub       rsp,18
       mov       rax,23317C00BF0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FFF3D7AD41C]
       mov       rcx,23317C00BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm1,qword ptr [rax+rdx]
       vinsertps xmm1,xmm1,dword ptr [rax+rdx+8],28
       vandps    xmm1,xmm1,xmm0
       vmovaps   [rsp],xmm1
       vmovss    xmm1,dword ptr [rsp]
       vmovss    xmm2,dword ptr [rsp+4]
       vmovss    xmm3,dword ptr [rsp+8]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm1
       vmovss    dword ptr [r10+4],xmm2
       vmovss    dword ptr [r10+8],xmm3
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       add       rsp,18
       ret
; Total bytes of code 124
```

```assembly
; System.Numerics.Bench.StressVec3UI`1[[System.Single, System.Private.CoreLib]].Cross()
       sub       rsp,18
       mov       rax,1EEABC00BE0
       mov       rax,[rax]
       mov       rcx,1EEABC00BE8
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
       vpshufd   xmm0,xmm0,0C9
       vpshufd   xmm2,xmm1,0D2
       vmulps    xmm0,xmm2,xmm0
       vpshufd   xmm2,xmm0,0D2
       vpshufd   xmm1,xmm1,0C9
       vfnmadd213ps xmm1,xmm2,xmm0
       vmovaps   [rsp],xmm1
       vmovss    xmm0,dword ptr [rsp]
       vmovss    xmm1,dword ptr [rsp+4]
       vmovss    xmm2,dword ptr [rsp+8]
       lea       r8,[rcx+r8*4+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       cmp       edx,1869F
       jl        short M00_L00
       add       rsp,18
       ret
; Total bytes of code 161
```

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Root()
       sub       rsp,18
       mov       rax,242FD000BF0
       mov       rax,[rax]
       mov       rcx,242FD000BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vinsertps xmm0,xmm0,dword ptr [rax+rdx+8],28
       vsqrtps   xmm0,xmm0
       vmovaps   [rsp],xmm0
       vmovss    xmm0,dword ptr [rsp]
       vmovss    xmm1,dword ptr [rsp+4]
       vmovss    xmm2,dword ptr [rsp+8]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       add       rsp,18
       ret
; Total bytes of code 115
```

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Length()
       xor       eax,eax
       mov       rcx,2A53D800BF0
       mov       rcx,[rcx]
       mov       rdx,2A53D800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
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
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,17A2EC00BF0
       mov       rcx,[rcx]
       mov       rdx,17A2EC00C00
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
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 125
```

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Normalize()
       mov       rax,1DD75800BF0
       mov       rax,[rax]
       mov       rcx,1DD75800BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vinsertps xmm0,xmm0,dword ptr [rax+rdx+8],28
       vmulps    xmm1,xmm0,xmm0
       vpermilps xmm2,xmm1,0B1
       vaddps    xmm1,xmm2,xmm1
       vpermilps xmm2,xmm1,4E
       vaddps    xmm1,xmm2,xmm1
       vsqrtps   xmm1,xmm1
       vdivps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+rdx],xmm0
       vextractps dword ptr [rcx+rdx+8],xmm0,2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 105
```

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Sin()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       mov       rdx,1CEF6400BE0
       mov       rbx,[rdx]
       mov       rdx,1CEF6400BE8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vinsertps xmm0,xmm0,dword ptr [rbx+rdi+8],28
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FFF3D6DE7C0]; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovups   xmm0,[rsp+40]
       vmovaps   [rsp+30],xmm0
       vmovss    xmm0,dword ptr [rsp+30]
       vmovss    xmm1,dword ptr [rsp+34]
       vmovss    xmm2,dword ptr [rsp+38]
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       vmovss    dword ptr [rax+8],xmm2
       add       rdi,0C
       dec       ebp
       jne       short M00_L00
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 144

; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       vmovaps   [rsp+30],xmm7
       vmovaps   [rsp+20],xmm8
       mov       rbx,rcx
       vmovups   xmm6,[rdx]
       vandps    xmm7,xmm6,dword bcst [7FFF3D7BA848]
       vbroadcastss xmm0,dword ptr [7FFF3D7BA84C]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FFF3D7BA850]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vandpd    ymm1,ymm0,qword bcst [7FFF3D7BA858]
       vbroadcastsd ymm2,qword ptr [7FFF3D7BA860]
       vmovaps   ymm3,ymm2
       vfmadd231pd ymm3,ymm1,qword bcst [7FFF3D7BA868]
       vsubpd    ymm2,ymm3,ymm2
       vfmadd231pd ymm1,ymm2,qword bcst [7FFF3D7BA870]
       vmulpd    ymm4,ymm2,qword bcst [7FFF3D7BA878]
       vsubpd    ymm5,ymm1,ymm4
       vsubpd    ymm1,ymm1,ymm5
       vsubpd    ymm4,ymm1,ymm4
       vbroadcastsd ymm1,qword ptr [7FFF3D7BA880]
       vxorpd    ymm4,ymm4,ymm1
       vfmadd231pd ymm4,ymm2,qword bcst [7FFF3D7BA888]
       vsubpd    ymm5,ymm5,ymm4
       vmulpd    ymm2,ymm5,ymm5
       vmovaps   ymm4,ymm2
       vbroadcastsd ymm16,qword ptr [7FFF3D7BA890]
       vfmadd213pd ymm16,ymm4,qword bcst [7FFF3D7BA898]
       vmulpd    ymm17,ymm4,ymm4
       vbroadcastsd ymm18,qword ptr [7FFF3D7BA8A0]
       vfmadd213pd ymm18,ymm4,qword bcst [7FFF3D7BA8A8]
       vfmadd231pd ymm18,ymm17,ymm16
       vmulpd    ymm4,ymm5,ymm4
       vfmadd231pd ymm5,ymm4,ymm18
       vmovaps   ymm4,ymm17
       vbroadcastsd ymm16,qword ptr [7FFF3D7BA8B0]
       vfmadd213pd ymm16,ymm2,qword bcst [7FFF3D7BA8B8]
       vbroadcastsd ymm18,qword ptr [7FFF3D7BA8C0]
       vfmadd213pd ymm18,ymm2,qword bcst [7FFF3D7BA8C8]
       vfmadd213pd ymm16,ymm17,ymm18
       vbroadcastsd ymm17,qword ptr [7FFF3D7BA8D0]
       vfmadd213pd ymm2,ymm17,qword bcst [7FFF3D7BA8D8]
       vfmadd213pd ymm4,ymm16,ymm2
       vbroadcastsd ymm2,qword ptr [7FFF3D7BA8E0]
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
       vpcmpgtd  k1,xmm7,[7FFF3D7BA8F0]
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
       vpcmpgtd  xmm0,xmm7,[7FFF3D7BA900]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmm6
       vmulpd    ymm1,ymm0,ymm0
       vbroadcastsd ymm2,qword ptr [7FFF3D7BA910]
       vfmadd213pd ymm2,ymm1,qword bcst [7FFF3D7BA918]
       vmulpd    ymm3,ymm1,ymm1
       vbroadcastsd ymm4,qword ptr [7FFF3D7BA920]
       vfmadd213pd ymm4,ymm1,qword bcst [7FFF3D7BA928]
       vfmadd213pd ymm2,ymm3,ymm4
       vmulpd    ymm1,ymm0,ymm1
       vfmadd213pd ymm1,ymm2,ymm0
       vcvtpd2ps xmm8,ymm1
       jmp       near ptr M01_L00
M01_L03:
       vmulps    xmm0,xmm6,xmm6
       vmulps    xmm8,xmm0,xmm6
       vfmadd132ps xmm8,xmm6,dword bcst [7FFF3D7BA930]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FFF3D787E88]; Precode of System.Runtime.Intrinsics.VectorMath.<SinSingle>g__ScalarFallback|35_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 600
```

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       mov       rdx,22CA3C00BF0
       mov       rbx,[rdx]
       mov       rdx,22CA3C00BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vinsertps xmm0,xmm0,dword ptr [rbx+rdi+8],28
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FFF3D6DE6B8]; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovups   xmm0,[rsp+40]
       vmovaps   [rsp+30],xmm0
       vmovss    xmm0,dword ptr [rsp+30]
       vmovss    xmm1,dword ptr [rsp+34]
       vmovss    xmm2,dword ptr [rsp+38]
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       vmovss    dword ptr [rax+8],xmm2
       add       rdi,0C
       dec       ebp
       jne       short M00_L00
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 144

; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rbx,rcx
       vmovups   xmm0,[rdx]
       vandps    xmm6,xmm0,dword bcst [7FFF3D7BA538]
       vbroadcastss xmm0,dword ptr [7FFF3D7BA53C]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FFF3D7BA540]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vbroadcastsd ymm1,qword ptr [7FFF3D7BA548]
       vmovaps   ymm2,ymm1
       vfmadd231pd ymm2,ymm0,qword bcst [7FFF3D7BA550]
       vsubpd    ymm1,ymm2,ymm1
       vfmadd231pd ymm0,ymm1,qword bcst [7FFF3D7BA558]
       vmulpd    ymm3,ymm1,qword bcst [7FFF3D7BA560]
       vsubpd    ymm4,ymm0,ymm3
       vsubpd    ymm0,ymm0,ymm4
       vsubpd    ymm3,ymm0,ymm3
       vbroadcastsd ymm0,qword ptr [7FFF3D7BA568]
       vxorpd    ymm3,ymm3,ymm0
       vfmadd231pd ymm3,ymm1,qword bcst [7FFF3D7BA570]
       vsubpd    ymm4,ymm4,ymm3
       vmulpd    ymm1,ymm4,ymm4
       vmovaps   ymm3,ymm1
       vbroadcastsd ymm5,qword ptr [7FFF3D7BA578]
       vfmadd213pd ymm5,ymm3,qword bcst [7FFF3D7BA580]
       vmulpd    ymm16,ymm3,ymm3
       vbroadcastsd ymm17,qword ptr [7FFF3D7BA588]
       vfmadd213pd ymm17,ymm3,qword bcst [7FFF3D7BA590]
       vfmadd231pd ymm17,ymm16,ymm5
       vmulpd    ymm3,ymm4,ymm3
       vfmadd231pd ymm4,ymm3,ymm17
       vmovaps   ymm3,ymm16
       vbroadcastsd ymm5,qword ptr [7FFF3D7BA598]
       vfmadd213pd ymm5,ymm1,qword bcst [7FFF3D7BA5A0]
       vbroadcastsd ymm17,qword ptr [7FFF3D7BA5A8]
       vfmadd213pd ymm17,ymm1,qword bcst [7FFF3D7BA5B0]
       vfmadd213pd ymm5,ymm16,ymm17
       vbroadcastsd ymm16,qword ptr [7FFF3D7BA5B8]
       vfmadd213pd ymm1,ymm16,qword bcst [7FFF3D7BA5C0]
       vfmadd213pd ymm3,ymm5,ymm1
       vbroadcastsd ymm1,qword ptr [7FFF3D7BA5C8]
       vpand     ymm5,ymm1,ymm2
       vxorps    ymm16,ymm16,ymm16
       vpcmpeqq  k1,ymm16,ymm5
       vpblendmq ymm3{k1},ymm4,ymm3
       vpaddq    ymm1,ymm1,ymm2
       vpandq    ymm1,ymm1,qword bcst [7FFF3D7BA5D0]
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm1
       vxorpd    ymm0,ymm0,ymm3
       vpblendmq ymm0{k1},ymm0,ymm3
       vcvtpd2ps xmm7,ymm0
M01_L00:
       vpcmpgtd  k1,xmm6,[7FFF3D7BA5E0]
       vbroadcastss xmm0,dword ptr [7FFF3D7BA5F0]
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
       vpcmpgtd  xmm0,xmm6,[7FFF3D7BA600]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmmword ptr [rdx]
       vmulpd    ymm0,ymm0,ymm0
       vmovaps   ymm1,ymm0
       vmulpd    ymm2,ymm1,ymm1
       vmovaps   ymm3,ymm2
       vmulpd    ymm1,ymm1,qword bcst [7FFF3D7BA610]
       vbroadcastsd ymm4,qword ptr [7FFF3D7BA618]
       vsubpd    ymm4,ymm4,ymm1
       vbroadcastsd ymm5,qword ptr [7FFF3D7BA618]
       vsubpd    ymm5,ymm5,ymm4
       vsubpd    ymm1,ymm5,ymm1
       vaddpd    ymm1,ymm1,ymm4
       vbroadcastsd ymm4,qword ptr [7FFF3D7BA620]
       vfmadd213pd ymm4,ymm0,qword bcst [7FFF3D7BA628]
       vbroadcastsd ymm5,qword ptr [7FFF3D7BA630]
       vfmadd213pd ymm0,ymm5,qword bcst [7FFF3D7BA638]
       vfmadd213pd ymm2,ymm4,ymm0
       vfmadd213pd ymm2,ymm3,ymm1
       vcvtpd2ps xmm7,ymm2
       jmp       near ptr M01_L00
M01_L03:
       vbroadcastss xmm7,dword ptr [7FFF3D7BA640]
       vmovups   xmm0,[rdx]
       vmulps    xmm0,xmm0,[rdx]
       vfmadd213ps xmm7,xmm0,dword bcst [7FFF3D7BA5F0]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FFF3D787F30]; Precode of System.Runtime.Intrinsics.VectorMath.<CosSingle>g__ScalarFallback|1_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 629
```
