## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261210.704, Windows 11 (10.0.26300.10248)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |    99.80 μs | 0.101 μs | 0.095 μs |     206 B |
| Divide    |   187.20 μs | 0.661 μs | 0.619 μs |     302 B |
| Conjugate |    26.05 μs | 0.015 μs | 0.014 μs |      65 B |
| Inverse   |    61.87 μs | 0.131 μs | 0.123 μs |     115 B |
| Lerp      |   166.63 μs | 0.446 μs | 0.395 μs |     182 B |
| Slerp     | 1,210.90 μs | 1.601 μs | 1.498 μs |     404 B |

```assembly
; System.Numerics.Bench.StressQuaternion.Multiply()
       mov       rax,25FE6000BE0
       mov       rax,[rax]
       vmovups   xmm0,[7FFDDA8ECA30]
       vmovddup  xmm1,qword ptr [7FFDDA8ECA40]
       mov       rcx,25FE6000BE8
       mov       rcx,[rcx]
       vmovups   xmm2,[7FFDDA8ECA50]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm3,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm4,[rax+r10+10]
       vpermilps xmm5,xmm4,4E
       vmovshdup xmm16,xmm3
       vbroadcastss xmm16,xmm16
       vmulps    xmm5,xmm16,xmm5
       vpermilps xmm16,xmm4,1B
       vmovaps   xmm17,xmm3
       vbroadcastss xmm17,xmm17
       vmulps    xmm16,xmm17,xmm16
       vshufps   xmm17,xmm3,xmm3,0FF
       vbroadcastss xmm17,xmm17
       vmulps    xmm17,xmm17,xmm4
       vfmadd213ps xmm16,xmm1,xmm17
       vfmadd213ps xmm5,xmm0,xmm16
       vpermilps xmm4,xmm4,0B1
       vunpckhps xmm3,xmm3,xmm3
       vbroadcastss xmm3,xmm3
       vmulps    xmm3,xmm3,xmm4
       vfmadd213ps xmm3,xmm2,xmm5
       vmovups   [rcx+r8+10],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 206
```

```assembly
; System.Numerics.Bench.StressQuaternion.Divide()
       sub       rsp,18
       vmovaps   [rsp],xmm6
       mov       rax,1D03E400BE0
       mov       rax,[rax]
       vmovups   xmm0,[7FFDDA8DCF90]
       vbroadcastss xmm1,dword ptr [7FFDDA8DCFA0]
       vmovups   xmm2,[7FFDDA8DCFB0]
       vmovddup  xmm3,qword ptr [7FFDDA8DCFC0]
       mov       rcx,1D03E400BE8
       mov       rcx,[rcx]
       vmovups   xmm4,[7FFDDA8DCFD0]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm5,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm16,[rax+r10+10]
       vmulps    xmm17,xmm16,xmm16
       vpermilps xmm18,xmm17,0B1
       vaddps    xmm17,xmm18,xmm17
       vpermilps xmm18,xmm17,4E
       vaddps    xmm6,xmm18,xmm17
       vmulps    xmm16,xmm16,xmm0
       vdivps    xmm16,xmm16,xmm6
       vcmpnleps xmm6,xmm6,xmm1
       vandps    xmm16,xmm16,xmm6
       vpermilps xmm17,xmm16,4E
       vmovshdup xmm18,xmm5
       vbroadcastss xmm18,xmm18
       vmulps    xmm17,xmm18,xmm17
       vpermilps xmm18,xmm16,1B
       vmovaps   xmm19,xmm5
       vbroadcastss xmm19,xmm19
       vmulps    xmm18,xmm19,xmm18
       vshufps   xmm19,xmm5,xmm5,0FF
       vbroadcastss xmm19,xmm19
       vmulps    xmm19,xmm19,xmm16
       vfmadd213ps xmm18,xmm3,xmm19
       vfmadd213ps xmm17,xmm2,xmm18
       vpermilps xmm16,xmm16,0B1
       vunpckhps xmm5,xmm5,xmm5
       vbroadcastss xmm5,xmm5
       vmulps    xmm5,xmm16,xmm5
       vfmadd213ps xmm5,xmm4,xmm17
       vmovups   [rcx+r8+10],xmm5
       cmp       edx,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp]
       add       rsp,18
       ret
; Total bytes of code 302
```

```assembly
; System.Numerics.Bench.StressQuaternion.Conjugate()
       mov       rax,1ADDAC00BE0
       mov       rax,[rax]
       vmovups   xmm0,[7FFDDA8FC790]
       mov       rcx,1ADDAC00BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmulps    xmm1,xmm0,[rax+rdx]
       vmovups   [rcx+rdx],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 65
```

```assembly
; System.Numerics.Bench.StressQuaternion.Inverse()
       mov       rax,2D52E400BE0
       mov       rax,[rax]
       mov       rcx,2D52E400BE8
       mov       rcx,[rcx]
       vmovups   xmm0,[7FFDDA8EC4E0]
       vbroadcastss xmm1,dword ptr [7FFDDA8EC4F0]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm2,[rax+rdx]
       vmulps    xmm3,xmm2,xmm2
       vpermilps xmm4,xmm3,0B1
       vaddps    xmm3,xmm4,xmm3
       vpermilps xmm4,xmm3,4E
       vaddps    xmm3,xmm4,xmm3
       vmulps    xmm2,xmm0,xmm2
       vdivps    xmm2,xmm2,xmm3
       vcmpnleps xmm3,xmm3,xmm1
       vandps    xmm2,xmm3,xmm2
       vmovups   [rcx+rdx],xmm2
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 115
```

```assembly
; System.Numerics.Bench.StressQuaternion.Lerp()
       mov       rax,15BEB000BE0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FF8A49BD238]
       vbroadcastss xmm1,dword ptr [7FF8A49BD23C]
       mov       rcx,15BEB000BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm2,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm3,[rax+r10+10]
       vmulps    xmm4,xmm3,xmm2
       vpermilps xmm5,xmm4,0B1
       vaddps    xmm4,xmm5,xmm4
       vpermilps xmm5,xmm4,4E
       vaddps    xmm4,xmm5,xmm4
       vxorps    xmm5,xmm5,xmm5
       vpcmpnltd k1,xmm4,xmm5
       vxorps    xmm4,xmm1,xmm3
       vpblendmd xmm3{k1},xmm4,xmm3
       vmulps    xmm3,xmm3,xmm0
       vfmadd231ps xmm3,xmm0,xmm2
       vmulps    xmm2,xmm3,xmm3
       vpermilps xmm4,xmm2,0B1
       vaddps    xmm2,xmm4,xmm2
       vpermilps xmm4,xmm2,4E
       vaddps    xmm2,xmm4,xmm2
       vsqrtps   xmm2,xmm2
       vdivps    xmm2,xmm3,xmm2
       vmovups   [rcx+r8+10],xmm2
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 182
```

```assembly
; System.Numerics.Bench.StressQuaternion.Slerp()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,98
       vzeroupper
       vmovaps   [rsp+80],xmm6
       vmovaps   [rsp+70],xmm7
       vmovaps   [rsp+60],xmm8
       vmovaps   [rsp+50],xmm9
       vmovaps   [rsp+40],xmm10
       vmovaps   [rsp+30],xmm11
       vmovaps   [rsp+20],xmm12
       mov       rax,13EC2800BE0
       mov       rbx,[rax]
       vmovss    xmm6,dword ptr [7FF8A49ADF50]
       vmovss    xmm7,dword ptr [7FF8A49ADF54]
       mov       rax,13EC2800BE8
       mov       rsi,[rax]
       xor       edi,edi
M00_L00:
       mov       rbp,rdi
       shl       rbp,4
       vmovups   xmm8,[rbx+rbp+10]
       inc       edi
       mov       eax,edi
       shl       rax,4
       vmovups   xmm9,[rbx+rax+10]
       vmulps    xmm0,xmm8,xmm9
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovaps   xmm10,xmm6
       vmovd     eax,xmm0
       test      eax,eax
       jl        near ptr M00_L04
M00_L01:
       vucomiss  xmm0,xmm7
       ja        near ptr M00_L03
       call      qword ptr [7FF8A48FE2F8]; System.Single.Acos(Single)
       vmovaps   xmm11,xmm0
       vmovaps   xmm0,xmm11
       call      qword ptr [7FF8A48FE328]; System.Single.Sin(Single)
       vdivss    xmm12,xmm6,xmm0
       vmulss    xmm0,xmm11,dword ptr [7FF8A49ADF58]
       call      qword ptr [7FF8A48FE328]; System.Single.Sin(Single)
       vmulss    xmm0,xmm12,xmm0
       vmovaps   xmm1,xmm0
       vmulss    xmm0,xmm10,xmm0
M00_L02:
       vbroadcastss xmm1,xmm1
       vmulps    xmm1,xmm8,xmm1
       vbroadcastss xmm0,xmm0
       vmulps    xmm0,xmm9,xmm0
       vaddps    xmm0,xmm0,xmm1
       vmovups   [rsi+rbp+10],xmm0
       mov       edi,edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+80]
       vmovaps   xmm7,[rsp+70]
       vmovaps   xmm8,[rsp+60]
       vmovaps   xmm9,[rsp+50]
       vmovaps   xmm10,[rsp+40]
       vmovaps   xmm11,[rsp+30]
       vmovaps   xmm12,[rsp+20]
       add       rsp,98
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L03:
       vmovss    xmm1,dword ptr [7FF8A49ADF58]
       vmulss    xmm0,xmm10,dword ptr [7FF8A49ADF58]
       jmp       short M00_L02
M00_L04:
       vxorps    xmm0,xmm0,[7FF8A49ADF60]
       vmovss    xmm10,dword ptr [7FF8A49ADF70]
       jmp       near ptr M00_L01
; Total bytes of code 368
```
```assembly
; System.Single.Acos(Single)
       sub       rsp,28
       vzeroupper
       call      00007FF903DCBDA0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
```assembly
; System.Single.Sin(Single)
       sub       rsp,28
       vzeroupper
       call      00007FF903DCBEA0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
