## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |   103.40 μs | 0.273 μs | 0.255 μs |     195 B |
| Divide    |   180.33 μs | 0.273 μs | 0.242 μs |     249 B |
| Conjugate |    48.13 μs | 0.152 μs | 0.143 μs |      85 B |
| Inverse   |    74.26 μs | 0.255 μs | 0.226 μs |     125 B |
| Lerp      |   175.27 μs | 0.571 μs | 0.506 μs |     223 B |
| Slerp     | 1,155.69 μs | 5.842 μs | 5.464 μs |     441 B |

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Multiply()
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
       shl       rbx,4
       vmovups   xmm0,[r9+rbx+10]
       lea       r9d,[rdx+1]
       cmp       r9d,r11d
       jae       near ptr M00_L01
       mov       r11d,r9d
       shl       r11,4
       vmovups   xmm1,[r10+r11+10]
       vpshufd   xmm2,xmm0,0AA
       vpermilps xmm3,xmm1,0B1
       vmulps    xmm2,xmm3,xmm2
       vpshufd   xmm3,xmm0,55
       vpermilps xmm4,xmm1,4E
       vmulps    xmm3,xmm4,xmm3
       vpshufd   xmm4,xmm0,0
       vpshufd   xmm5,xmm1,1B
       vmulps    xmm4,xmm5,xmm4
       vpshufd   xmm0,xmm0,0FF
       vmulps    xmm0,xmm0,xmm1
       vfmadd231ps xmm0,xmm4,[7FFB9B70ED30]
       vfmadd231ps xmm0,xmm3,[7FFB9B70ED40]
       vfmadd231ps xmm0,xmm2,[7FFB9B70ED50]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+rbx+10],xmm0
       mov       edx,r9d
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,20
       pop       rbx
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 195
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Divide()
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
       shl       rbx,4
       vmovups   xmm0,[r9+rbx+10]
       lea       r9d,[rdx+1]
       cmp       r9d,r11d
       jae       near ptr M00_L01
       mov       r11d,r9d
       shl       r11,4
       vmovups   xmm1,[r10+r11+10]
       vmulps    xmm2,xmm1,[7FFB9B75FDE0]
       vmulps    xmm1,xmm1,xmm1
       vpermilps xmm3,xmm1,0B1
       vaddps    xmm1,xmm3,xmm1
       vpermilps xmm3,xmm1,4E
       vaddps    xmm1,xmm3,xmm1
       vbroadcastss xmm1,xmm1
       vdivps    xmm2,xmm2,xmm1
       vcmpnleps xmm1,xmm1,[7FFB9B75FDF0]
       vandps    xmm1,xmm1,xmm2
       vpshufd   xmm2,xmm0,0AA
       vpermilps xmm3,xmm1,0B1
       vmulps    xmm2,xmm3,xmm2
       vpshufd   xmm3,xmm0,55
       vpermilps xmm4,xmm1,4E
       vmulps    xmm3,xmm4,xmm3
       vpshufd   xmm4,xmm0,0
       vpshufd   xmm5,xmm1,1B
       vmulps    xmm4,xmm5,xmm4
       vpshufd   xmm0,xmm0,0FF
       vmulps    xmm0,xmm0,xmm1
       vfmadd231ps xmm0,xmm4,[7FFB9B75FE00]
       vfmadd231ps xmm0,xmm3,[7FFB9B75FE10]
       vfmadd231ps xmm0,xmm2,[7FFB9B75FE20]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+rbx+10],xmm0
       mov       edx,r9d
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,20
       pop       rbx
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 249
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Conjugate()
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
       shl       r9,4
       vmovups   xmm0,[r10+r9+10]
       vmulps    xmm0,xmm0,[7FF915F93FE0]
       cmp       edx,[r8+8]
       jae       short M00_L01
       vmovups   [r8+r9+10],xmm0
       inc       edx
       cmp       edx,186A0
       jl        short M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 85
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Inverse()
       sub       rsp,28
       mov       rax,[rcx+10]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       cmp       edx,[r10+8]
       jae       short M00_L01
       mov       r9,rdx
       shl       r9,4
       vmovups   xmm0,[r10+r9+10]
       vmulps    xmm1,xmm0,[7FF915FA3E80]
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm2,xmm0,0B1
       vaddps    xmm0,xmm2,xmm0
       vpermilps xmm2,xmm0,4E
       vaddps    xmm0,xmm2,xmm0
       vbroadcastss xmm0,xmm0
       cmp       edx,[r8+8]
       jae       short M00_L01
       vdivps    xmm1,xmm1,xmm0
       vcmpnleps xmm0,xmm0,[7FF915FA3E90]
       vandps    xmm0,xmm0,xmm1
       vmovups   [r8+r9+10],xmm0
       inc       edx
       cmp       edx,186A0
       jl        short M00_L00
       add       rsp,28
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 125
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Lerp()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+10]
       vbroadcastss xmm0,dword ptr [7FFB9B73E3C0]
       xor       edx,edx
M00_L00:
       mov       r8,rax
       mov       r10,[rcx+8]
       mov       r9,r10
       mov       r11d,[r9+8]
       cmp       edx,r11d
       jae       near ptr M00_L01
       mov       rbx,rdx
       shl       rbx,4
       lea       r9,[r9+rbx+10]
       lea       esi,[rdx+1]
       cmp       esi,r11d
       jae       near ptr M00_L01
       mov       r11d,esi
       shl       r11,4
       vmovups   xmm1,[r10+r11+10]
       vmovups   xmm2,[r9]
       vmulps    xmm3,xmm1,xmm2
       vpermilps xmm4,xmm3,0B1
       vaddps    xmm3,xmm4,xmm3
       vpermilps xmm4,xmm3,4E
       vaddps    xmm3,xmm4,xmm3
       vxorps    xmm4,xmm4,xmm4
       vbroadcastss xmm3,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpnltd k1,xmm3,xmm5
       vxorps    xmm3,xmm0,xmm1
       vpblendmd xmm1{k1},xmm3,xmm1
       vfmadd213ps xmm2,xmm4,xmm1
       vmulps    xmm1,xmm2,xmm2
       vpermilps xmm3,xmm1,0B1
       vaddps    xmm1,xmm3,xmm1
       vpermilps xmm3,xmm1,4E
       vaddps    xmm1,xmm3,xmm1
       cmp       edx,[r8+8]
       jae       short M00_L01
       vsqrtss   xmm1,xmm1,xmm1
       vbroadcastss xmm1,xmm1
       vdivps    xmm1,xmm2,xmm1
       vmovups   [r8+rbx+10],xmm1
       mov       edx,esi
       cmp       edx,1869F
       jl        near ptr M00_L00
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 223
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Slerp()
       push      r15
       push      r14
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
       mov       rbx,rcx
       mov       rsi,[rbx+10]
       vmovss    xmm6,dword ptr [7FFB9B74F278]
       xor       edi,edi
M00_L00:
       mov       rbp,rsi
       mov       rax,[rbx+8]
       mov       rcx,rax
       mov       edx,[rcx+8]
       cmp       edi,edx
       jae       near ptr M00_L05
       mov       r14,rdi
       shl       r14,4
       vmovups   xmm7,[rcx+r14+10]
       lea       r15d,[rdi+1]
       cmp       r15d,edx
       jae       near ptr M00_L05
       mov       ecx,r15d
       shl       rcx,4
       vmovups   xmm8,[rax+rcx+10]
       vmulps    xmm0,xmm8,xmm7
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovaps   xmm1,xmm0
       vmovaps   xmm9,xmm6
       vmovd     eax,xmm1
       test      eax,eax
       jl        near ptr M00_L04
M00_L01:
       vucomiss  xmm1,dword ptr [7FFB9B74F27C]
       ja        near ptr M00_L03
       vmovaps   xmm0,xmm1
       call      qword ptr [7FFB9B66E7C0]; System.Single.Acos(Single)
       vmovaps   xmm10,xmm0
       vmovaps   xmm0,xmm10
       call      qword ptr [7FFB9B66E7D8]; System.Single.Sin(Single)
       vmovaps   xmm11,xmm0
       vdivss    xmm12,xmm6,xmm11
       vxorps    xmm0,xmm0,xmm0
       vmulss    xmm0,xmm10,xmm0
       call      qword ptr [7FFB9B66E7D8]; System.Single.Sin(Single)
       vmulss    xmm0,xmm12,xmm0
       vmulss    xmm1,xmm11,xmm12
       vmulss    xmm9,xmm9,xmm1
M00_L02:
       cmp       edi,[rbp+8]
       jae       near ptr M00_L05
       vbroadcastss xmm0,xmm0
       vmulps    xmm0,xmm0,xmm7
       vbroadcastss xmm1,xmm9
       vmulps    xmm1,xmm8,xmm1
       vaddps    xmm0,xmm1,xmm0
       vmovups   [rbp+r14+10],xmm0
       mov       edi,r15d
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
       pop       r14
       pop       r15
       ret
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       jmp       short M00_L02
M00_L04:
       vxorps    xmm1,xmm0,[7FFB9B74F280]
       vmovss    xmm9,dword ptr [7FFB9B74F290]
       jmp       near ptr M00_L01
M00_L05:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 405

; System.Single.Acos(Single)
       sub       rsp,28
       vzeroupper
       call      00007FFBFAB34470
       nop
       add       rsp,28
       ret
; Total bytes of code 18

; System.Single.Sin(Single)
       sub       rsp,28
       vzeroupper
       call      00007FFBFAB34570
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
