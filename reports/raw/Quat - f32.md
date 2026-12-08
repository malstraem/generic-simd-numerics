## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |    80.66 μs | 0.830 μs | 0.693 μs |     154 B |
| Divide    |   177.79 μs | 1.367 μs | 1.142 μs |     212 B |
| Conjugate |    26.66 μs | 0.257 μs | 0.228 μs |      65 B |
| Inverse   |    73.43 μs | 0.696 μs | 0.617 μs |     111 B |
| Lerp      |   173.77 μs | 2.955 μs | 2.468 μs |     183 B |
| Slerp     | 1,154.47 μs | 6.345 μs | 4.954 μs |     401 B |

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,26558000BF0
       mov       rax,[rax]
       mov       rcx,26558000BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm1,[rax+r10+10]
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
       vfmadd231ps xmm0,xmm4,[7FFDDA90EFC0]
       vfmadd231ps xmm0,xmm3,[7FFDDA90EFD0]
       vfmadd231ps xmm0,xmm2,[7FFDDA90EFE0]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 154
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,1E2C0800BF0
       mov       rax,[rax]
       mov       rcx,1E2C0800BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm1,[rax+r10+10]
       vmulps    xmm2,xmm1,[7FFDDA92FDC0]
       vmulps    xmm1,xmm1,xmm1
       vpermilps xmm3,xmm1,0B1
       vaddps    xmm1,xmm3,xmm1
       vpermilps xmm3,xmm1,4E
       vaddps    xmm1,xmm3,xmm1
       vbroadcastss xmm1,xmm1
       vdivps    xmm2,xmm2,xmm1
       vcmpnleps xmm1,xmm1,[7FFDDA92FDD0]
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
       vfmadd231ps xmm0,xmm4,[7FFDDA92FDE0]
       vfmadd231ps xmm0,xmm3,[7FFDDA92FDF0]
       vfmadd231ps xmm0,xmm2,[7FFDDA92FE00]
       vmovups   [rcx+r8+10],xmm0
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 212
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Conjugate()
       mov       rax,12B96400BE0
       mov       rax,[rax]
       mov       rcx,12B96400BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx]
       vmulps    xmm0,xmm0,[7FFDDA91DC30]
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 65
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Inverse()
       mov       rax,1784C800BE0
       mov       rax,[rax]
       mov       rcx,1784C800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm0,[rax+rdx]
       vmulps    xmm1,xmm0,[7FFDDA90E5F0]
       vmulps    xmm0,xmm0,xmm0
       vpermilps xmm2,xmm0,0B1
       vaddps    xmm0,xmm2,xmm0
       vpermilps xmm2,xmm0,4E
       vaddps    xmm0,xmm2,xmm0
       vbroadcastss xmm0,xmm0
       vdivps    xmm1,xmm1,xmm0
       vcmpnleps xmm0,xmm0,[7FFDDA90E600]
       vandps    xmm0,xmm0,xmm1
       vmovups   [rcx+rdx],xmm0
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 111
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Lerp()
       mov       rax,23B6C800BE0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FFDDA91E9B8]
       mov       rcx,23B6C800BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm1,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm2,[rax+r10+10]
       vmulps    xmm3,xmm1,xmm2
       vpermilps xmm4,xmm3,0B1
       vaddps    xmm3,xmm4,xmm3
       vpermilps xmm4,xmm3,4E
       vaddps    xmm3,xmm4,xmm3
       vxorps    xmm4,xmm4,xmm4
       vbroadcastss xmm3,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpnltd k1,xmm3,xmm5
       vxorps    xmm3,xmm0,xmm2
       vpblendmd xmm2{k1},xmm3,xmm2
       vfmadd213ps xmm1,xmm4,xmm2
       vmulps    xmm2,xmm1,xmm1
       vpermilps xmm3,xmm2,0B1
       vaddps    xmm2,xmm3,xmm2
       vpermilps xmm3,xmm2,4E
       vaddps    xmm2,xmm3,xmm2
       vsqrtss   xmm2,xmm2,xmm2
       vbroadcastss xmm2,xmm2
       vdivps    xmm1,xmm1,xmm2
       vmovups   [rcx+r8+10],xmm1
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 183
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Slerp()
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
       mov       rax,261C7400BF0
       mov       rbx,[rax]
       vmovss    xmm6,dword ptr [7FFDDA93EE10]
       mov       rax,261C7400BF8
       mov       rsi,[rax]
       xor       edi,edi
M00_L00:
       mov       rbp,rdi
       shl       rbp,4
       vmovups   xmm7,[rbx+rbp+10]
       inc       edi
       mov       eax,edi
       shl       rax,4
       vmovups   xmm8,[rbx+rax+10]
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
       vucomiss  xmm1,dword ptr [7FFDDA93EE14]
       ja        near ptr M00_L03
       vmovaps   xmm0,xmm1
       call      qword ptr [7FFDDA85E8B0]; System.Single.Acos(Single)
       vmovaps   xmm10,xmm0
       vmovaps   xmm0,xmm10
       call      qword ptr [7FFDDA85E8C8]; System.Single.Sin(Single)
       vmovaps   xmm11,xmm0
       vdivss    xmm12,xmm6,xmm11
       vxorps    xmm0,xmm0,xmm0
       vmulss    xmm0,xmm10,xmm0
       call      qword ptr [7FFDDA85E8C8]; System.Single.Sin(Single)
       vmulss    xmm0,xmm12,xmm0
       vmulss    xmm1,xmm11,xmm12
       vmulss    xmm9,xmm9,xmm1
M00_L02:
       vbroadcastss xmm0,xmm0
       vmulps    xmm0,xmm0,xmm7
       vbroadcastss xmm1,xmm9
       vmulps    xmm1,xmm8,xmm1
       vaddps    xmm0,xmm1,xmm0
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
       vxorps    xmm0,xmm0,xmm0
       jmp       short M00_L02
M00_L04:
       vxorps    xmm1,xmm0,[7FFDDA93EE20]
       vmovss    xmm9,dword ptr [7FFDDA93EE30]
       jmp       near ptr M00_L01
; Total bytes of code 365

; System.Single.Acos(Single)
       sub       rsp,28
       vzeroupper
       call      00007FFE39CF4470
       nop
       add       rsp,28
       ret
; Total bytes of code 18

; System.Single.Sin(Single)
       sub       rsp,28
       vzeroupper
       call      00007FFE39CF4570
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
