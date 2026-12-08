## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |   106.11 μs | 0.145 μs | 0.136 μs |     166 B |
| Divide    |   214.98 μs | 6.807 μs | 0.071 μs |     220 B |
| Conjugate |    49.77 μs | 0.467 μs | 0.437 μs |      68 B |
| Inverse   |    89.63 μs | 0.170 μs | 0.159 μs |     114 B |
| Lerp      |   249.75 μs | 0.634 μs | 0.562 μs |     186 B |
| Slerp     | 1,300.24 μs | 6.257 μs | 5.852 μs |     468 B |

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,1D360800BE0
       mov       rax,[rax]
       mov       rcx,1D360800BE8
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
       vpermq    ymm2,ymm0,0
       vpermq    ymm3,ymm0,55
       vpermq    ymm4,ymm0,0AA
       vpermq    ymm0,ymm0,0FF
       vpermq    ymm5,ymm1,1B
       vmulpd    ymm2,ymm5,ymm2
       vpermilpd ymm5,ymm1,5
       vmulpd    ymm4,ymm5,ymm4
       vperm2f128 ymm5,ymm1,ymm1,1
       vmulpd    ymm3,ymm5,ymm3
       vmulpd    ymm0,ymm1,ymm0
       vfmadd231pd ymm0,ymm2,[7FFDDA8FF3E0]
       vfmadd231pd ymm0,ymm3,[7FFDDA8FF400]
       vfmadd231pd ymm0,ymm4,[7FFDDA8FF420]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 166
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Divide()
       mov       rax,1F3DBC00BE0
       mov       rax,[rax]
       mov       rcx,1F3DBC00BE8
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
       vmulpd    ymm2,ymm1,[7FFDDA970520]
       vmulpd    ymm1,ymm1,ymm1
       vpermilpd ymm3,ymm1,55
       vaddpd    ymm1,ymm3,ymm1
       vextractf128 xmm3,ymm1,1
       vaddpd    xmm1,xmm3,xmm1
       vbroadcastsd ymm1,xmm1
       vdivpd    ymm2,ymm2,ymm1
       vcmpnlepd ymm1,ymm1,[7FFDDA970540]
       vandpd    ymm1,ymm1,ymm2
       vpermq    ymm2,ymm0,0
       vpermq    ymm3,ymm0,55
       vpermq    ymm4,ymm0,0AA
       vpermq    ymm0,ymm0,0FF
       vpermq    ymm5,ymm1,1B
       vmulpd    ymm2,ymm5,ymm2
       vpermilpd ymm5,ymm1,5
       vmulpd    ymm4,ymm5,ymm4
       vperm2f128 ymm5,ymm1,ymm1,1
       vmulpd    ymm3,ymm5,ymm3
       vmulpd    ymm0,ymm1,ymm0
       vfmadd231pd ymm0,ymm2,[7FFDDA970560]
       vfmadd231pd ymm0,ymm3,[7FFDDA970580]
       vfmadd231pd ymm0,ymm4,[7FFDDA9705A0]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 220
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Conjugate()
       mov       rax,1F886800BE0
       mov       rax,[rax]
       mov       rcx,1F886800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx]
       vmulpd    ymm0,ymm0,[7FFDDA92E560]
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 68
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Inverse()
       mov       rax,2731D800BE0
       mov       rax,[rax]
       mov       rcx,2731D800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx]
       vmulpd    ymm1,ymm0,[7FFDDA94E840]
       vmulpd    ymm0,ymm0,ymm0
       vpermilpd ymm2,ymm0,55
       vaddpd    ymm0,ymm2,ymm0
       vextractf128 xmm2,ymm0,1
       vaddpd    xmm0,xmm2,xmm0
       vbroadcastsd ymm0,xmm0
       vdivpd    ymm1,ymm1,ymm0
       vcmpnlepd ymm0,ymm0,[7FFDDA94E860]
       vandpd    ymm0,ymm0,ymm1
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 114
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Lerp()
       mov       rax,25186400BE0
       mov       rax,[rax]
       vbroadcastsd ymm0,qword ptr [7FFDDA94ED80]
       mov       rcx,25186400BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm1,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm2,[rax+r10+10]
       vmulpd    ymm3,ymm1,ymm2
       vpermilpd ymm4,ymm3,55
       vaddpd    ymm3,ymm4,ymm3
       vextractf128 xmm4,ymm3,1
       vaddpd    xmm3,xmm4,xmm3
       vxorps    ymm4,ymm4,ymm4
       vbroadcastsd ymm3,xmm3
       vxorps    ymm5,ymm5,ymm5
       vpcmpnltq k1,ymm3,ymm5
       vxorpd    ymm3,ymm0,ymm2
       vpblendmq ymm2{k1},ymm3,ymm2
       vfmadd213pd ymm1,ymm4,ymm2
       vmulpd    ymm2,ymm1,ymm1
       vpermilpd ymm3,ymm2,55
       vaddpd    ymm2,ymm3,ymm2
       vextractf128 xmm3,ymm2,1
       vaddpd    xmm2,xmm3,xmm2
       vsqrtsd   xmm2,xmm2,xmm2
       vbroadcastsd ymm2,xmm2
       vdivpd    ymm1,ymm1,ymm2
       vmovups   [rcx+r8+10],ymm1
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 186
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Slerp()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       vmovaps   [rsp+0A0],xmm6
       vmovaps   [rsp+90],xmm7
       vmovaps   [rsp+80],xmm8
       vmovaps   [rsp+70],xmm9
       vmovaps   [rsp+60],xmm10
       vmovaps   [rsp+50],xmm11
       vmovaps   [rsp+40],xmm12
       vmovaps   [rsp+30],xmm13
       vmovaps   [rsp+20],xmm14
       mov       rax,19321000BF0
       mov       rbx,[rax]
       vmovsd    xmm6,qword ptr [7FFDDA92F290]
       mov       rax,19321000BF8
       mov       rsi,[rax]
       xor       edi,edi
M00_L00:
       mov       rbp,rdi
       shl       rbp,5
       vmovups   ymm7,[rbx+rbp+10]
       inc       edi
       mov       eax,edi
       shl       rax,5
       vmovups   ymm8,[rbx+rax+10]
       vmulpd    ymm0,ymm8,ymm7
       vpermilpd ymm1,ymm0,55
       vaddpd    ymm0,ymm1,ymm0
       vextractf128 xmm1,ymm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovaps   xmm1,xmm0
       vmovaps   xmm9,xmm6
       vmovq     rax,xmm1
       test      rax,rax
       jl        near ptr M00_L04
M00_L01:
       vucomisd  xmm1,qword ptr [7FFDDA92F298]
       ja        near ptr M00_L03
       vmovaps   xmm0,xmm1
       vextractf128 xmm10,ymm7,1
       vextractf128 xmm11,ymm8,1
       vzeroupper
       call      qword ptr [7FFDDA83E7F0]; System.Double.Acos(Double)
       vmovaps   xmm12,xmm0
       vmovaps   xmm0,xmm12
       vzeroupper
       call      qword ptr [7FFDDA83E808]; System.Double.Sin(Double)
       vmovaps   xmm13,xmm0
       vdivsd    xmm14,xmm6,xmm13
       vxorps    xmm0,xmm0,xmm0
       vmulsd    xmm0,xmm12,xmm0
       vzeroupper
       call      qword ptr [7FFDDA83E808]; System.Double.Sin(Double)
       vmulsd    xmm0,xmm14,xmm0
       vmulsd    xmm1,xmm13,xmm14
       vmulsd    xmm9,xmm9,xmm1
       vinsertf128 ymm7,ymm7,xmm10,1
       vinsertf128 ymm8,ymm8,xmm11,1
M00_L02:
       vbroadcastsd ymm0,xmm0
       vmulpd    ymm0,ymm0,ymm7
       vbroadcastsd ymm1,xmm9
       vmulpd    ymm1,ymm8,ymm1
       vaddpd    ymm0,ymm1,ymm0
       vmovups   [rsi+rbp+10],ymm0
       mov       edi,edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+0A0]
       vmovaps   xmm7,[rsp+90]
       vmovaps   xmm8,[rsp+80]
       vmovaps   xmm9,[rsp+70]
       vmovaps   xmm10,[rsp+60]
       vmovaps   xmm11,[rsp+50]
       vmovaps   xmm12,[rsp+40]
       vmovaps   xmm13,[rsp+30]
       vmovaps   xmm14,[rsp+20]
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       jmp       short M00_L02
M00_L04:
       vxorps    xmm1,xmm0,[7FFDDA92F2A0]
       vmovsd    xmm9,qword ptr [7FFDDA92F2B0]
       jmp       near ptr M00_L01
; Total bytes of code 432

; System.Double.Acos(Double)
       sub       rsp,28
       vzeroupper
       call      00007FFE39CF42D0
       nop
       add       rsp,28
       ret
; Total bytes of code 18

; System.Double.Sin(Double)
       sub       rsp,28
       vzeroupper
       call      00007FFE39CF43E0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
