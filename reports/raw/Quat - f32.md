## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261210.704, Windows 11 (10.0.26300.10248)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |    80.01 μs | 0.077 μs | 0.072 μs |     154 B |
| Divide    |   186.58 μs | 0.198 μs | 0.185 μs |     283 B |
| Conjugate |    25.98 μs | 0.057 μs | 0.053 μs |      84 B |
| Inverse   |    67.96 μs | 0.082 μs | 0.077 μs |     121 B |
| Lerp      |   166.47 μs | 0.521 μs | 0.462 μs |     182 B |
| Slerp     | 1,210.05 μs | 1.697 μs | 1.587 μs |     383 B |

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,2E388400BE0
       mov       rax,[rax]
       mov       rcx,2F33F3E84A0
       vmovups   xmm0,[rcx]
       mov       rcx,2F33F3E8480
       vmovups   xmm1,[rcx]
       mov       rcx,2F33F3E8460
       vmovups   xmm2,[rcx]
       mov       rcx,2E388400BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm3,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm4,[rax+r10+10]
       vpshufd   xmm5,xmm3,0AA
       vpermilps xmm16,xmm4,0B1
       vmulps    xmm5,xmm16,xmm5
       vpshufd   xmm16,xmm3,55
       vpermilps xmm17,xmm4,4E
       vmulps    xmm16,xmm17,xmm16
       vpshufd   xmm17,xmm3,0
       vpshufd   xmm18,xmm4,1B
       vmulps    xmm17,xmm18,xmm17
       vpshufd   xmm3,xmm3,0FF
       vmulps    xmm3,xmm3,xmm4
       vfmadd231ps xmm3,xmm17,xmm2
       vfmadd231ps xmm3,xmm16,xmm1
       vfmadd231ps xmm3,xmm5,xmm0
       vmovups   [rcx+r8+10],xmm3
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 204
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,1BB40800BF0
       mov       rax,[rax]
       mov       rcx,1BB243D84C0
       vmovups   xmm0,[rcx]
       mov       rcx,1BB243D84A0
       vmovups   xmm1,[rcx]
       mov       rcx,1BB243D8480
       vmovups   xmm2,[rcx]
       mov       rcx,1BB243D8460
       vmovups   xmm3,[rcx]
       mov       rcx,1BB40800BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       vmovups   xmm4,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       vmovups   xmm5,[rax+r10+10]
       vmulps    xmm16,xmm0,xmm5
       vmulps    xmm5,xmm5,xmm5
       vpermilps xmm17,xmm5,0B1
       vaddps    xmm5,xmm17,xmm5
       vpermilps xmm17,xmm5,4E
       vaddps    xmm5,xmm17,xmm5
       vbroadcastss xmm5,xmm5
       vdivps    xmm16,xmm16,xmm5
       vcmpnleps xmm5,xmm5,[7FF8126A0640]
       vandps    xmm5,xmm16,xmm5
       vpshufd   xmm16,xmm4,0AA
       vpermilps xmm17,xmm5,0B1
       vmulps    xmm16,xmm17,xmm16
       vpshufd   xmm17,xmm4,55
       vpermilps xmm18,xmm5,4E
       vmulps    xmm17,xmm18,xmm17
       vpshufd   xmm18,xmm4,0
       vpshufd   xmm19,xmm5,1B
       vmulps    xmm18,xmm19,xmm18
       vpshufd   xmm4,xmm4,0FF
       vmulps    xmm4,xmm4,xmm5
       vfmadd231ps xmm4,xmm18,xmm3
       vfmadd231ps xmm4,xmm17,xmm2
       vfmadd231ps xmm4,xmm16,xmm1
       vmovups   [rcx+r8+10],xmm4
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 283
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Conjugate()
       mov       rax,18B95C00BE0
       mov       rax,[rax]
       mov       rcx,19B4CC684C0
       vmovups   xmm0,[rcx]
       mov       rcx,18B95C00BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L00:
       vmulps    xmm1,xmm0,[rax+rdx]
       vmovups   [rcx+rdx],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 84
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Inverse()
       mov       rax,11A20800BF0
       mov       rax,[rax]
       mov       rcx,129D76B84C0
       vmovups   xmm0,[rcx]
       mov       rcx,11A20800BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   xmm1,[rax+rdx]
       vmulps    xmm2,xmm0,xmm1
       vmulps    xmm1,xmm1,xmm1
       vpermilps xmm3,xmm1,0B1
       vaddps    xmm1,xmm3,xmm1
       vpermilps xmm3,xmm1,4E
       vaddps    xmm1,xmm3,xmm1
       vbroadcastss xmm1,xmm1
       vdivps    xmm2,xmm2,xmm1
       vcmpnleps xmm1,xmm1,[7FF81267EB00]
       vandps    xmm1,xmm1,xmm2
       vmovups   [rcx+rdx],xmm1
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 121
```

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Lerp()
       mov       rax,1C814400BE0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FF89BF5EF98]
       vbroadcastss xmm1,dword ptr [7FF89BF5EF9C]
       mov       rcx,1C814400BE8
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
       vmulps    xmm4,xmm2,xmm3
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
; System.Numerics.Bench.StressQuat`1[[System.Single, System.Private.CoreLib]].Slerp()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,88
       vzeroupper
       vmovaps   [rsp+70],xmm6
       vmovaps   [rsp+60],xmm7
       vmovaps   [rsp+50],xmm8
       vmovaps   [rsp+40],xmm9
       vmovaps   [rsp+30],xmm10
       vmovaps   [rsp+20],xmm11
       mov       rax,16C5A800BF0
       mov       rbx,[rax]
       vmovss    xmm6,dword ptr [7FF89BF3F85C]
       mov       rax,16C5A800BF8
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
       vmovaps   xmm9,xmm6
       vmovd     eax,xmm0
       test      eax,eax
       jl        near ptr M00_L04
M00_L01:
       vucomiss  xmm0,dword ptr [7FF89BF3F860]
       ja        near ptr M00_L03
       call      qword ptr [7FF89BE5E778]; System.Single.Acos(Single)
       vmovaps   xmm10,xmm0
       vmovaps   xmm0,xmm10
       call      qword ptr [7FF89BE5E790]; System.Single.Sin(Single)
       vdivss    xmm11,xmm6,xmm0
       vmulss    xmm0,xmm10,dword ptr [7FF89BF3F864]
       call      qword ptr [7FF89BE5E790]; System.Single.Sin(Single)
       vmulss    xmm0,xmm11,xmm0
       vmovaps   xmm1,xmm0
       vmulss    xmm0,xmm9,xmm0
M00_L02:
       vbroadcastss xmm1,xmm1
       vmulps    xmm1,xmm1,xmm7
       vbroadcastss xmm0,xmm0
       vmulps    xmm0,xmm8,xmm0
       vaddps    xmm0,xmm0,xmm1
       vmovups   [rsi+rbp+10],xmm0
       mov       edi,edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+70]
       vmovaps   xmm7,[rsp+60]
       vmovaps   xmm8,[rsp+50]
       vmovaps   xmm9,[rsp+40]
       vmovaps   xmm10,[rsp+30]
       vmovaps   xmm11,[rsp+20]
       add       rsp,88
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L03:
       vmovss    xmm1,dword ptr [7FF89BF3F864]
       vmulss    xmm0,xmm9,dword ptr [7FF89BF3F864]
       jmp       short M00_L02
M00_L04:
       vxorps    xmm0,xmm0,[7FF89BF3F870]
       vmovss    xmm9,dword ptr [7FF89BF3F880]
       jmp       near ptr M00_L01
; Total bytes of code 347
```
```assembly
; System.Single.Acos(Single)
       sub       rsp,28
       vzeroupper
       call      00007FF8FB30BDA0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
```assembly
; System.Single.Sin(Single)
       sub       rsp,28
       vzeroupper
       call      00007FF8FB30BEA0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
