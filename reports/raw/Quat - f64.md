## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |   106.11 μs | 0.145 μs | 0.136 μs |     226 B |
| Divide    |   213.73 μs | 0.384 μs | 0.359 μs |     301 B |
| Conjugate |    49.77 μs | 0.467 μs | 0.437 μs |      87 B |
| Inverse   |    89.63 μs | 0.170 μs | 0.159 μs |     124 B |
| Lerp      |   250.53 μs | 0.818 μs | 0.725 μs |     195 B |
| Slerp     | 1,303.52 μs | 1.116 μs | 0.990 μs |     450 B |

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Multiply()
       sub       rsp,18
       vmovaps   [rsp],xmm6
       mov       rax,297CE400BE0
       mov       rax,[rax]
       mov       rcx,297A42D84C0
       vmovups   ymm0,[rcx]
       mov       rcx,297A42D8490
       vmovups   ymm1,[rcx]
       mov       rcx,297A42D8460
       vmovups   ymm2,[rcx]
       mov       rcx,297CE400BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm3,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm4,[rax+r10+10]
       vpermq    ymm5,ymm3,0
       vpermq    ymm16,ymm3,55
       vpermq    ymm17,ymm3,0AA
       vpermq    ymm3,ymm3,0FF
       vpermq    ymm18,ymm4,1B
       vmulpd    ymm5,ymm18,ymm5
       vpermilpd ymm18,ymm4,5
       vmulpd    ymm17,ymm18,ymm17
       vperm2f128 ymm6,ymm4,ymm4,1
       vmulpd    ymm16,ymm16,ymm6
       vmulpd    ymm3,ymm4,ymm3
       vfmadd231pd ymm3,ymm5,ymm2
       vfmadd231pd ymm3,ymm16,ymm1
       vfmadd231pd ymm3,ymm17,ymm0
       vmovups   [rcx+r8+10],ymm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp]
       add       rsp,18
       ret
; Total bytes of code 226
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Divide()
       sub       rsp,18
       vmovaps   [rsp],xmm6
       mov       rax,1BCA1000BE0
       mov       rax,[rax]
       mov       rcx,1CC57FA84F0
       vmovups   ymm0,[rcx]
       mov       rcx,1CC57FA84C0
       vmovups   ymm1,[rcx]
       mov       rcx,1CC57FA8490
       vmovups   ymm2,[rcx]
       mov       rcx,1CC57FA8460
       vmovups   ymm3,[rcx]
       mov       rcx,1BCA1000BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm4,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm5,[rax+r10+10]
       vmulpd    ymm16,ymm0,ymm5
       vmulpd    ymm5,ymm5,ymm5
       vpermilpd ymm17,ymm5,5
       vaddpd    ymm5,ymm17,ymm5
       vperm2f128 ymm6,ymm5,ymm5,1
       vaddpd    ymm5,ymm6,ymm5
       vbroadcastsd ymm5,xmm5
       vdivpd    ymm16,ymm16,ymm5
       vcmpnlepd ymm5,ymm5,[7FF8A8D81100]
       vandpd    ymm5,ymm16,ymm5
       vpermq    ymm16,ymm4,0
       vpermq    ymm17,ymm4,55
       vpermq    ymm18,ymm4,0AA
       vpermq    ymm4,ymm4,0FF
       vpermq    ymm19,ymm5,1B
       vmulpd    ymm16,ymm19,ymm16
       vpermilpd ymm19,ymm5,5
       vmulpd    ymm18,ymm19,ymm18
       vperm2f128 ymm6,ymm5,ymm5,1
       vmulpd    ymm17,ymm17,ymm6
       vmulpd    ymm4,ymm5,ymm4
       vfmadd231pd ymm4,ymm16,ymm3
       vfmadd231pd ymm4,ymm17,ymm2
       vfmadd231pd ymm4,ymm18,ymm1
       vmovups   [rcx+r8+10],ymm4
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp]
       add       rsp,18
       ret
; Total bytes of code 301
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Conjugate()
       mov       rax,15FA0C00BF0
       mov       rax,[rax]
       mov       rcx,16F57D184F0
       vmovups   ymm0,[rcx]
       mov       rcx,15FA0C00BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L00:
       vmulpd    ymm1,ymm0,[rax+rdx]
       vmovups   [rcx+rdx],ymm1
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 87
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Inverse()
       mov       rax,20854400BF0
       mov       rax,[rax]
       mov       rcx,208242D84F0
       vmovups   ymm0,[rcx]
       mov       rcx,20854400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm1,[rax+rdx]
       vmulpd    ymm2,ymm0,ymm1
       vmulpd    ymm1,ymm1,ymm1
       vpermilpd ymm3,ymm1,5
       vaddpd    ymm1,ymm3,ymm1
       vperm2f128 ymm3,ymm1,ymm1,1
       vaddpd    ymm1,ymm3,ymm1
       vbroadcastsd ymm1,xmm1
       vdivpd    ymm2,ymm2,ymm1
       vcmpnlepd ymm1,ymm1,[20827963760]
       vandpd    ymm1,ymm1,ymm2
       vmovups   [rcx+rdx],ymm1
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 124
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Lerp()
       mov       rax,14D7DC00BF0
       mov       rax,[rax]
       vbroadcastsd ymm0,qword ptr [7FF89BF2EF68]
       vbroadcastsd ymm1,qword ptr [7FF89BF2EF70]
       mov       rcx,14D7DC00BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm2,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm3,[rax+r10+10]
       vmulpd    ymm4,ymm2,ymm3
       vpermilpd ymm5,ymm4,5
       vaddpd    ymm4,ymm5,ymm4
       vperm2f128 ymm5,ymm4,ymm4,1
       vaddpd    ymm4,ymm5,ymm4
       vbroadcastsd ymm4,xmm4
       vxorps    ymm5,ymm5,ymm5
       vpcmpnltq k1,ymm4,ymm5
       vxorpd    ymm4,ymm1,ymm3
       vpblendmq ymm3{k1},ymm4,ymm3
       vmulpd    ymm3,ymm3,ymm0
       vfmadd231pd ymm3,ymm0,ymm2
       vmulpd    ymm2,ymm3,ymm3
       vpermilpd ymm4,ymm2,5
       vaddpd    ymm2,ymm4,ymm2
       vperm2f128 ymm4,ymm2,ymm2,1
       vaddpd    ymm2,ymm4,ymm2
       vsqrtsd   xmm2,xmm2,xmm2
       vbroadcastsd ymm2,xmm2
       vdivpd    ymm2,ymm3,ymm2
       vmovups   [rcx+r8+10],ymm2
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 195
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Slerp()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A8
       vmovaps   [rsp+90],xmm6
       vmovaps   [rsp+80],xmm7
       vmovaps   [rsp+70],xmm8
       vmovaps   [rsp+60],xmm9
       vmovaps   [rsp+50],xmm10
       vmovaps   [rsp+40],xmm11
       vmovaps   [rsp+30],xmm12
       vmovaps   [rsp+20],xmm13
       mov       rax,1A420400BE0
       mov       rbx,[rax]
       vmovsd    xmm6,qword ptr [7FF89BF3F840]
       mov       rax,1A420400BE8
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
       vpermilpd ymm1,ymm0,5
       vaddpd    ymm0,ymm1,ymm0
       vperm2f128 ymm1,ymm0,ymm0,1
       vaddpd    ymm0,ymm1,ymm0
       vmovaps   xmm9,xmm6
       vmovq     rax,xmm0
       test      rax,rax
       jl        near ptr M00_L04
M00_L01:
       vucomisd  xmm0,qword ptr [7FF89BF3F848]
       ja        near ptr M00_L03
       vextractf128 xmm10,ymm7,1
       vextractf128 xmm11,ymm8,1
       vzeroupper
       call      qword ptr [7FF89BE5E6D0]; System.Double.Acos(Double)
       vmovaps   xmm12,xmm0
       vmovaps   xmm0,xmm12
       vzeroupper
       call      qword ptr [7FF89BE5E6E8]; System.Double.Sin(Double)
       vdivsd    xmm13,xmm6,xmm0
       vmulsd    xmm0,xmm12,qword ptr [7FF89BF3F850]
       vzeroupper
       call      qword ptr [7FF89BE5E6E8]; System.Double.Sin(Double)
       vmulsd    xmm0,xmm13,xmm0
       vmovaps   xmm1,xmm0
       vmulsd    xmm0,xmm9,xmm0
       vinsertf128 ymm7,ymm7,xmm10,1
       vinsertf128 ymm8,ymm8,xmm11,1
M00_L02:
       vbroadcastsd ymm1,xmm1
       vmulpd    ymm1,ymm1,ymm7
       vbroadcastsd ymm0,xmm0
       vmulpd    ymm0,ymm8,ymm0
       vaddpd    ymm0,ymm0,ymm1
       vmovups   [rsi+rbp+10],ymm0
       mov       edi,edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+90]
       vmovaps   xmm7,[rsp+80]
       vmovaps   xmm8,[rsp+70]
       vmovaps   xmm9,[rsp+60]
       vmovaps   xmm10,[rsp+50]
       vmovaps   xmm11,[rsp+40]
       vmovaps   xmm12,[rsp+30]
       vmovaps   xmm13,[rsp+20]
       add       rsp,0A8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L03:
       vmovsd    xmm1,qword ptr [7FF89BF3F850]
       vmulsd    xmm0,xmm9,qword ptr [7FF89BF3F850]
       jmp       short M00_L02
M00_L04:
       vxorps    xmm0,xmm0,[7FF89BF3F860]
       vmovsd    xmm9,qword ptr [7FF89BF3F870]
       jmp       near ptr M00_L01
; Total bytes of code 414
```
```assembly
; System.Double.Acos(Double)
       sub       rsp,28
       vzeroupper
       call      00007FF8FB30BC00
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
```assembly
; System.Double.Sin(Double)
       sub       rsp,28
       vzeroupper
       call      00007FF8FB30BD10
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
