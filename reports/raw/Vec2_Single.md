## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  25.39 μs | 0.094 μs | 0.088 μs |      73 B |
| Subtract        |  24.87 μs | 0.034 μs | 0.032 μs |      73 B |
| Multiply        |  24.86 μs | 0.036 μs | 0.033 μs |      73 B |
| Divide          |  54.06 μs | 0.032 μs | 0.030 μs |      73 B |
| Abs             |  56.86 μs | 0.226 μs | 0.212 μs |     101 B |
| Sum             |  30.96 μs | 0.034 μs | 0.032 μs |      76 B |
| Dot             |  44.32 μs | 0.072 μs | 0.067 μs |      96 B |
| LengthSquared   |  33.30 μs | 0.055 μs | 0.052 μs |      84 B |
| DistanceSquared |  57.87 μs | 0.075 μs | 0.070 μs |     118 B |
| Root            |  91.56 μs | 0.153 μs | 0.143 μs |      92 B |
| Length          |  89.60 μs | 0.246 μs | 0.205 μs |      88 B |
| Distance        |  92.04 μs | 0.690 μs | 0.612 μs |     119 B |
| Normalize       | 150.47 μs | 1.230 μs | 1.151 μs |      93 B |
| Sin             | 694.71 μs | 2.299 μs | 1.919 μs |     152 B |
| Cos             | 609.85 μs | 3.518 μs | 3.291 μs |     152 B |

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].Add()
       xor       eax,eax
       mov       rcx,26531400BF0
       mov       rcx,[rcx]
       mov       rdx,26531400BF8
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].Subtract()
       xor       eax,eax
       mov       rcx,1E522000BF0
       mov       rcx,[rcx]
       mov       rdx,1E522000BF8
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].Multiply()
       xor       eax,eax
       mov       rcx,236BD400BF0
       mov       rcx,[rcx]
       mov       rdx,236BD400BF8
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].Divide()
       xor       eax,eax
       mov       rcx,1BF67C00BF0
       mov       rcx,[rcx]
       mov       rdx,1BF67C00BF8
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].Sum()
       mov       rax,1B921400BF0
       mov       rax,[rax]
       mov       rcx,1B921400C10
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
; System.Numerics.Bench.StressSignedVec2`1[[System.Single, System.Private.CoreLib]].Abs()
       push      rax
       mov       rax,20238400BF0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FFB95F1C7E8]
       mov       rcx,20238400BF8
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,13A8C400BF0
       mov       rcx,[rcx]
       mov       rdx,13A8C400C10
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       inc       eax
       mov       r9d,eax
       vmovsd    xmm0,qword ptr [rcx+r9*8+10]
       vmovsd    xmm1,qword ptr [r10]
       vmulps    xmm0,xmm0,xmm1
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       mov       rax,1822E800BF0
       mov       rax,[rax]
       mov       rcx,1822E800C10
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
; System.Numerics.Bench.BaseStressVec2`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       push      rax
       xor       eax,eax
       mov       rcx,187FD000BF0
       mov       rcx,[rcx]
       mov       rdx,187FD000C10
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       inc       eax
       mov       r9d,eax
       vmovsd    xmm0,qword ptr [rcx+r9*8+10]
       vmovsd    xmm1,qword ptr [r10]
       vsubps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rsp],xmm0
       vmovsd    xmm0,qword ptr [rsp]
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,8
       ret
; Total bytes of code 118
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
       sub       rsp,48
       vzeroupper
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rax,23BA5800BC8
       mov       rbx,[rax]
       mov       rax,23BA5800BD0
       mov       rsi,[rax]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       lea       rax,[rbx+rdi]
       vmovss    xmm0,dword ptr [rax]
       vmovss    xmm6,dword ptr [rax+4]
       call      qword ptr [7FF8EBC3D7B8]; System.Single.Sin(Single)
       vmovaps   xmm7,xmm0
       vmovaps   xmm0,xmm6
       call      qword ptr [7FF8EBC3D7B8]; System.Single.Sin(Single)
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm7
       vmovss    dword ptr [rax+4],xmm0
       add       rdi,8
       dec       ebp
       jne       short M00_L00
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 134

; System.Single.Sin(Single)
       sub       rsp,28
       vzeroupper
       call      00007FF94B184570
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```

```assembly
; System.Numerics.Bench.StressVec2`1[[System.Single, System.Private.CoreLib]].Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       vzeroupper
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rax,1E3DC800BC8
       mov       rbx,[rax]
       mov       rax,1E3DC800BD0
       mov       rsi,[rax]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       lea       rax,[rbx+rdi]
       vmovss    xmm0,dword ptr [rax]
       vmovss    xmm6,dword ptr [rax+4]
       call      qword ptr [7FF8EBC2D740]; System.Single.Cos(Single)
       vmovaps   xmm7,xmm0
       vmovaps   xmm0,xmm6
       call      qword ptr [7FF8EBC2D740]; System.Single.Cos(Single)
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm7
       vmovss    dword ptr [rax+4],xmm0
       add       rdi,8
       dec       ebp
       jne       short M00_L00
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 134

; System.Single.Cos(Single)
       sub       rsp,28
       vzeroupper
       call      00007FF94B1844C0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
