## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |   130.67 μs | 0.675 μs | 0.631 μs |     225 B |
| Divide    |   233.83 μs | 0.902 μs | 0.844 μs |     279 B |
| Conjugate |    63.38 μs | 0.148 μs | 0.123 μs |      88 B |
| Inverse   |    93.27 μs | 0.126 μs | 0.105 μs |     128 B |
| Lerp      |   257.16 μs | 0.369 μs | 0.327 μs |     226 B |
| Slerp     | 1,376.36 μs | 1.594 μs | 1.244 μs |     503 B |

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Multiply()
       push      rbx
       sub       rsp,20
       mov       rax,[rcx+10]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       mov       r9,r10
       mov       r11d,[r9+8]
       cmp       edx,r11d
       jae       near ptr M00_L01
       mov       rbx,rdx
       shl       rbx,5
       vmovups   ymm0,[r9+rbx+10]
       lea       r9d,[rdx+1]
       cmp       r9d,r11d
       jae       near ptr M00_L01
       mov       r11d,r9d
       shl       r11,5
       vmovups   ymm1,[r10+r11+10]
       vmovaps   xmm2,xmm0
       vmovaps   xmm3,xmm2
       vbroadcastsd ymm3,xmm3
       vpermilpd xmm2,xmm2,1
       vperm2f128 ymm0,ymm0,ymm0,1
       vpermilpd xmm4,xmm0,1
       vbroadcastsd ymm2,xmm2
       vbroadcastsd ymm0,xmm0
       vbroadcastsd ymm4,xmm4
       vpermq    ymm5,ymm1,1B
       vmulpd    ymm3,ymm5,ymm3
       vpermilpd ymm5,ymm1,5
       vmulpd    ymm0,ymm5,ymm0
       vperm2f128 ymm5,ymm1,ymm1,1
       vmulpd    ymm2,ymm5,ymm2
       vmulpd    ymm1,ymm1,ymm4
       vfmadd231pd ymm1,ymm3,[7FF8E114BCA0]
       vfmadd231pd ymm1,ymm2,[7FF8E114BCC0]
       vfmadd132pd ymm0,ymm1,[7FF8E114BCE0]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+rbx+10],ymm0
       mov       edx,r9d
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 225
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Divide()
       push      rbx
       sub       rsp,20
       mov       rax,[rcx+10]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       mov       r9,r10
       mov       r11d,[r9+8]
       cmp       edx,r11d
       jae       near ptr M00_L01
       mov       rbx,rdx
       shl       rbx,5
       vmovups   ymm0,[r9+rbx+10]
       lea       r9d,[rdx+1]
       cmp       r9d,r11d
       jae       near ptr M00_L01
       mov       r11d,r9d
       shl       r11,5
       vmovups   ymm1,[r10+r11+10]
       vmulpd    ymm2,ymm1,[7FF8E116CCE0]
       vmulpd    ymm1,ymm1,ymm1
       vpermilpd ymm3,ymm1,5
       vaddpd    ymm1,ymm3,ymm1
       vperm2f128 ymm3,ymm1,ymm1,1
       vaddpd    ymm1,ymm3,ymm1
       vbroadcastsd ymm1,xmm1
       vdivpd    ymm2,ymm2,ymm1
       vcmpnlepd ymm1,ymm1,[7FF8E116CD00]
       vandpd    ymm1,ymm1,ymm2
       vmovaps   xmm2,xmm0
       vmovaps   xmm3,xmm2
       vbroadcastsd ymm3,xmm3
       vpermilpd xmm2,xmm2,1
       vperm2f128 ymm0,ymm0,ymm0,1
       vpermilpd xmm4,xmm0,1
       vbroadcastsd ymm2,xmm2
       vbroadcastsd ymm0,xmm0
       vbroadcastsd ymm4,xmm4
       vpermq    ymm5,ymm1,1B
       vmulpd    ymm3,ymm5,ymm3
       vpermilpd ymm5,ymm1,5
       vmulpd    ymm0,ymm5,ymm0
       vperm2f128 ymm5,ymm1,ymm1,1
       vmulpd    ymm2,ymm5,ymm2
       vmulpd    ymm1,ymm1,ymm4
       vfmadd231pd ymm1,ymm3,[7FF8E116CD20]
       vfmadd231pd ymm1,ymm2,[7FF8E116CD40]
       vfmadd132pd ymm0,ymm1,[7FF8E116CD60]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+rbx+10],ymm0
       mov       edx,r9d
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 279
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Conjugate()
       sub       rsp,28
       mov       rax,[rcx+10]
       xor       edx,edx
       nop       word ptr [rax+rax]
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       cmp       edx,[r10+8]
       jae       short M00_L01
       mov       r9,rdx
       shl       r9,5
       vmovups   ymm0,[r10+r9+10]
       vmulpd    ymm0,ymm0,[7FF915F83EA0]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+r9+10],ymm0
       inc       edx
       cmp       edx,186A0
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 88
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Inverse()
       sub       rsp,28
       mov       rax,[rcx+10]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       cmp       edx,[r10+8]
       jae       short M00_L01
       mov       r9,rdx
       shl       r9,5
       vmovups   ymm0,[r10+r9+10]
       vmulpd    ymm1,ymm0,[7FF915F73840]
       vmulpd    ymm0,ymm0,ymm0
       vpermilpd ymm2,ymm0,5
       vaddpd    ymm0,ymm2,ymm0
       vperm2f128 ymm2,ymm0,ymm0,1
       vaddpd    ymm0,ymm2,ymm0
       vbroadcastsd ymm0,xmm0
       cmp       edx,[r8+8]
       jae       short M00_L01
       vdivpd    ymm1,ymm1,ymm0
       vcmpnlepd ymm0,ymm0,[7FF915F73860]
       vandpd    ymm0,ymm0,ymm1
       vmovups   [r8+r9+10],ymm0
       inc       edx
       cmp       edx,186A0
       jl        short M00_L00
       vzeroupper
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 128
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Lerp()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+10]
       vbroadcastsd ymm0,qword ptr [7FF8E114A6C8]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       mov       r9,r10
       mov       r11d,[r9+8]
       cmp       edx,r11d
       jae       near ptr M00_L01
       mov       rbx,rdx
       shl       rbx,5
       lea       r9,[r9+rbx+10]
       lea       esi,[rdx+1]
       cmp       esi,r11d
       jae       near ptr M00_L01
       mov       r11d,esi
       shl       r11,5
       vmovups   ymm1,[r10+r11+10]
       vmovups   ymm2,[r9]
       vxorps    ymm3,ymm3,ymm3
       vmulpd    ymm4,ymm1,ymm2
       vpermilpd ymm5,ymm4,5
       vaddpd    ymm4,ymm5,ymm4
       vperm2f128 ymm5,ymm4,ymm4,1
       vaddpd    ymm4,ymm5,ymm4
       vbroadcastsd ymm4,xmm4
       vxorps    ymm5,ymm5,ymm5
       vpcmpnltq k1,ymm4,ymm5
       vxorpd    ymm4,ymm0,ymm1
       vpblendmq ymm1{k1},ymm4,ymm1
       vfmadd231pd ymm1,ymm3,ymm2
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmulpd    ymm2,ymm1,ymm1
       vpermilpd ymm3,ymm2,5
       vaddpd    ymm2,ymm3,ymm2
       vperm2f128 ymm3,ymm2,ymm2,1
       vaddpd    ymm2,ymm3,ymm2
       vsqrtsd   xmm2,xmm2,xmm2
       vbroadcastsd ymm2,xmm2
       vdivpd    ymm1,ymm1,ymm2
       vmovups   [r8+rbx+10],ymm1
       mov       edx,esi
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 226
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Slerp()
       push      r15
       push      r14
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
       mov       rbx,rcx
       mov       rsi,[rbx+10]
       vmovsd    xmm6,qword ptr [7FF8E113ABF8]
       xor       edi,edi
M00_L00:
       mov       rbp,rsi
       mov       rax,[rbx+8]
       mov       rcx,rax
       mov       edx,[rcx+8]
       cmp       edi,edx
       jae       near ptr M00_L05
       mov       r14,rdi
       shl       r14,5
       vmovups   ymm7,[rcx+r14+10]
       lea       r15d,[rdi+1]
       cmp       r15d,edx
       jae       near ptr M00_L05
       mov       ecx,r15d
       shl       rcx,5
       vmovups   ymm8,[rax+rcx+10]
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
       vucomisd  xmm0,qword ptr [7FF8E113AC00]
       ja        near ptr M00_L03
       vextractf128 xmm10,ymm8,1
       vextractf128 xmm11,ymm7,1
       vzeroupper
       call      qword ptr [7FF8E105D800]; System.Double.Acos(Double)
       vmovaps   xmm12,xmm0
       vmovaps   xmm0,xmm12
       vzeroupper
       call      qword ptr [7FF8E105D818]; System.Double.Sin(Double)
       vmovaps   xmm13,xmm0
       vdivsd    xmm14,xmm6,xmm13
       vxorps    xmm0,xmm0,xmm0
       vmulsd    xmm0,xmm12,xmm0
       vzeroupper
       call      qword ptr [7FF8E105D818]; System.Double.Sin(Double)
       vmulsd    xmm0,xmm14,xmm0
       vmulsd    xmm1,xmm13,xmm14
       vmulsd    xmm9,xmm9,xmm1
       vinsertf128 ymm8,ymm8,xmm10,1
       vinsertf128 ymm7,ymm7,xmm11,1
M00_L02:
       cmp       edi,[rbp+8]
       jae       near ptr M00_L05
       vbroadcastsd ymm0,xmm0
       vmulpd    ymm0,ymm0,ymm7
       vbroadcastsd ymm1,xmm9
       vmulpd    ymm1,ymm8,ymm1
       vaddpd    ymm0,ymm1,ymm0
       vmovups   [rbp+r14+10],ymm0
       mov       edi,r15d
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
       pop       r14
       pop       r15
       ret
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       jmp       near ptr M00_L02
M00_L04:
       vxorps    xmm0,xmm0,[7FF8E113AC10]
       vmovsd    xmm9,qword ptr [7FF8E113AC20]
       jmp       near ptr M00_L01
M00_L05:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 467

; System.Double.Acos(Double)
       sub       rsp,28
       vzeroupper
       call      00007FFA2D7142D0
       nop
       add       rsp,28
       ret
; Total bytes of code 18

; System.Double.Sin(Double)
       sub       rsp,28
       vzeroupper
       call      00007FFA2D7143E0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
