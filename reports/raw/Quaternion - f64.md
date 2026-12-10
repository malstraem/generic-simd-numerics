## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261210.704, Windows 11 (10.0.26300.10248)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |   188.87 μs | 0.224 μs | 0.210 μs |     303 B |
| Divide    |   473.61 μs | 1.457 μs | 1.292 μs |     414 B |
| Conjugate |    86.80 μs | 0.076 μs | 0.071 μs |     125 B |
| Inverse   |   132.03 μs | 0.124 μs | 0.110 μs |     197 B |
| Lerp      |   359.50 μs | 2.628 μs | 2.195 μs |     437 B |
| Slerp     | 1,500.10 μs | 2.239 μs | 1.985 μs |     550 B |

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,1D648000BE0
       mov       rax,[rax]
       mov       rcx,1D648000BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       vmovsd    xmm4,qword ptr [r10]
       vmovsd    xmm5,qword ptr [r10+8]
       vmovsd    xmm16,qword ptr [r10+10]
       vmovsd    xmm17,qword ptr [r10+18]
       vmulsd    xmm18,xmm16,xmm1
       vmulsd    xmm19,xmm2,xmm5
       vsubsd    xmm18,xmm18,xmm19
       vmulsd    xmm19,xmm2,xmm4
       vmulsd    xmm20,xmm16,xmm0
       vsubsd    xmm19,xmm19,xmm20
       vmulsd    xmm20,xmm0,xmm5
       vmulsd    xmm21,xmm1,xmm4
       vsubsd    xmm20,xmm20,xmm21
       vmulsd    xmm21,xmm0,xmm4
       vmulsd    xmm22,xmm1,xmm5
       vaddsd    xmm21,xmm22,xmm21
       vmulsd    xmm22,xmm16,xmm2
       vaddsd    xmm21,xmm22,xmm21
       vmulsd    xmm0,xmm17,xmm0
       vmulsd    xmm4,xmm4,xmm3
       vaddsd    xmm0,xmm4,xmm0
       vaddsd    xmm0,xmm18,xmm0
       vmulsd    xmm1,xmm17,xmm1
       vmulsd    xmm4,xmm5,xmm3
       vaddsd    xmm1,xmm4,xmm1
       vaddsd    xmm1,xmm19,xmm1
       vmulsd    xmm2,xmm17,xmm2
       vmulsd    xmm4,xmm16,xmm3
       vaddsd    xmm2,xmm4,xmm2
       vaddsd    xmm2,xmm20,xmm2
       vmulsd    xmm3,xmm17,xmm3
       vsubsd    xmm3,xmm3,xmm21
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm0
       vmovsd    qword ptr [r8+8],xmm1
       vmovsd    qword ptr [r8+10],xmm2
       vmovsd    qword ptr [r8+18],xmm3
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 303
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Divide()
       mov       rax,223C3400BF0
       mov       rax,[rax]
       vmovsd    xmm0,qword ptr [7FFDDA90E1E0]
       mov       rcx,223C3400BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       vmovsd    xmm1,qword ptr [r10]
       vmovsd    xmm2,qword ptr [r10+8]
       vmovsd    xmm3,qword ptr [r10+10]
       vmovsd    xmm4,qword ptr [r10+18]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       vmovsd    xmm5,qword ptr [r10]
       vmovsd    xmm16,qword ptr [r10+8]
       vmovsd    xmm17,qword ptr [r10+10]
       vmovsd    xmm18,qword ptr [r10+18]
       vmulsd    xmm19,xmm5,xmm5
       vmulsd    xmm20,xmm16,xmm16
       vaddsd    xmm19,xmm20,xmm19
       vmulsd    xmm20,xmm17,xmm17
       vaddsd    xmm19,xmm20,xmm19
       vmulsd    xmm20,xmm18,xmm18
       vaddsd    xmm19,xmm20,xmm19
       vdivsd    xmm19,xmm0,xmm19
       vmulsd    xmm5,xmm19,xmm5
       vxorps    xmm5,xmm5,[7FFDDA90E1F0]
       vmulsd    xmm16,xmm16,xmm19
       vxorps    xmm16,xmm16,[7FFDDA90E200]
       vmulsd    xmm17,xmm17,xmm19
       vxorps    xmm17,xmm17,[7FFDDA90E210]
       vmulsd    xmm18,xmm18,xmm19
       vmulsd    xmm19,xmm17,xmm2
       vmulsd    xmm20,xmm16,xmm3
       vsubsd    xmm19,xmm19,xmm20
       vmulsd    xmm20,xmm3,xmm5
       vmulsd    xmm21,xmm17,xmm1
       vsubsd    xmm20,xmm20,xmm21
       vmulsd    xmm21,xmm16,xmm1
       vmulsd    xmm22,xmm2,xmm5
       vsubsd    xmm21,xmm21,xmm22
       vmulsd    xmm22,xmm1,xmm5
       vmulsd    xmm23,xmm16,xmm2
       vaddsd    xmm22,xmm23,xmm22
       vmulsd    xmm23,xmm17,xmm3
       vaddsd    xmm22,xmm23,xmm22
       vmulsd    xmm1,xmm18,xmm1
       vmulsd    xmm5,xmm5,xmm4
       vaddsd    xmm1,xmm5,xmm1
       vaddsd    xmm1,xmm19,xmm1
       vmulsd    xmm2,xmm18,xmm2
       vmulsd    xmm5,xmm16,xmm4
       vaddsd    xmm2,xmm5,xmm2
       vaddsd    xmm2,xmm20,xmm2
       vmulsd    xmm3,xmm18,xmm3
       vmulsd    xmm5,xmm17,xmm4
       vaddsd    xmm3,xmm5,xmm3
       vaddsd    xmm3,xmm21,xmm3
       vmulsd    xmm4,xmm18,xmm4
       vsubsd    xmm4,xmm4,xmm22
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm1
       vmovsd    qword ptr [r8+8],xmm2
       vmovsd    qword ptr [r8+10],xmm3
       vmovsd    qword ptr [r8+18],xmm4
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 414
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Conjugate()
       mov       rax,26F0F800BE0
       mov       rax,[rax]
       mov       rcx,26F0F800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm0,qword ptr [r10]
       vmovsd    xmm1,qword ptr [r10+8]
       vmovsd    xmm2,qword ptr [r10+10]
       vmovsd    xmm3,qword ptr [r10+18]
       vxorps    xmm0,xmm0,[7FFDDA90CFA0]
       vxorps    xmm1,xmm1,[7FFDDA90CFA0]
       vxorps    xmm2,xmm2,[7FFDDA90CFA0]
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       vmovsd    qword ptr [r10+10],xmm2
       vmovsd    qword ptr [r10+18],xmm3
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 125
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Inverse()
       mov       rax,1C8C4000BE0
       mov       rax,[rax]
       vmovsd    xmm0,qword ptr [7FFDDA90D928]
       mov       rcx,1C8C4000BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovsd    xmm1,qword ptr [r10]
       vmovsd    xmm2,qword ptr [r10+8]
       vmovsd    xmm3,qword ptr [r10+10]
       vmovsd    xmm4,qword ptr [r10+18]
       vmulsd    xmm5,xmm1,xmm1
       vmulsd    xmm16,xmm2,xmm2
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm16,xmm3,xmm3
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm16,xmm4,xmm4
       vaddsd    xmm5,xmm16,xmm5
       vdivsd    xmm5,xmm0,xmm5
       vmulsd    xmm1,xmm1,xmm5
       vxorps    xmm1,xmm1,[7FFDDA90D930]
       vmulsd    xmm2,xmm2,xmm5
       vxorps    xmm2,xmm2,[7FFDDA90D940]
       vmulsd    xmm3,xmm3,xmm5
       vxorps    xmm3,xmm3,[7FFDDA90D950]
       vmulsd    xmm4,xmm4,xmm5
       lea       r10,[rcx+rdx]
       vmovsd    qword ptr [r10],xmm1
       vmovsd    qword ptr [r10+8],xmm2
       vmovsd    qword ptr [r10+10],xmm3
       vmovsd    qword ptr [r10+18],xmm4
       add       rdx,20
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 197
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Lerp()
       mov       rax,1917EC00BE0
       mov       rax,[rax]
       vmovsd    xmm0,qword ptr [7FF81651E998]
       mov       rcx,1917EC00BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       lea       r10,[rax+r8+10]
       vmovsd    xmm1,qword ptr [r10]
       vmovsd    xmm2,qword ptr [r10+8]
       vmovsd    xmm3,qword ptr [r10+10]
       vmovsd    xmm4,qword ptr [r10+18]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       lea       r10,[rax+r10+10]
       vmovsd    xmm5,qword ptr [r10]
       vmovsd    xmm16,qword ptr [r10+8]
       vmovsd    xmm17,qword ptr [r10+10]
       vmovsd    xmm18,qword ptr [r10+18]
       vmulsd    xmm19,xmm1,xmm5
       vmulsd    xmm20,xmm16,xmm2
       vaddsd    xmm19,xmm20,xmm19
       vmulsd    xmm20,xmm17,xmm3
       vaddsd    xmm19,xmm20,xmm19
       vmulsd    xmm20,xmm18,xmm4
       vaddsd    xmm19,xmm20,xmm19
       vxorps    xmm20,xmm20,xmm20
       vucomisd  xmm19,xmm20
       jb        near ptr M00_L02
       vmovsd    xmm19,qword ptr [7FF81651E9A0]
       vmulsd    xmm1,xmm19,xmm1
       vmulsd    xmm5,xmm19,xmm5
       vaddsd    xmm1,xmm5,xmm1
       vmulsd    xmm2,xmm19,xmm2
       vmulsd    xmm16,xmm16,xmm19
       vaddsd    xmm2,xmm16,xmm2
       vmulsd    xmm3,xmm19,xmm3
       vmulsd    xmm17,xmm17,xmm19
       vaddsd    xmm3,xmm17,xmm3
       vmulsd    xmm4,xmm19,xmm4
       vmulsd    xmm19,xmm18,xmm19
       vaddsd    xmm4,xmm19,xmm4
M00_L01:
       vmulsd    xmm5,xmm1,xmm1
       vmulsd    xmm16,xmm2,xmm2
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm16,xmm3,xmm3
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm16,xmm4,xmm4
       vaddsd    xmm5,xmm16,xmm5
       vsqrtsd   xmm5,xmm5,xmm5
       vdivsd    xmm5,xmm0,xmm5
       vmulsd    xmm1,xmm1,xmm5
       vmulsd    xmm2,xmm2,xmm5
       vmulsd    xmm3,xmm3,xmm5
       vmulsd    xmm4,xmm4,xmm5
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm1
       vmovsd    qword ptr [r8+8],xmm2
       vmovsd    qword ptr [r8+10],xmm3
       vmovsd    qword ptr [r8+18],xmm4
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
M00_L02:
       vmovsd    xmm19,qword ptr [7FF81651E9A0]
       vmulsd    xmm1,xmm19,xmm1
       vmulsd    xmm5,xmm19,xmm5
       vsubsd    xmm1,xmm1,xmm5
       vmulsd    xmm2,xmm19,xmm2
       vmulsd    xmm5,xmm16,xmm19
       vsubsd    xmm2,xmm2,xmm5
       vmulsd    xmm3,xmm19,xmm3
       vmulsd    xmm5,xmm17,xmm19
       vsubsd    xmm3,xmm3,xmm5
       vmulsd    xmm4,xmm19,xmm4
       vmulsd    xmm5,xmm18,xmm19
       vsubsd    xmm4,xmm4,xmm5
       jmp       near ptr M00_L01
; Total bytes of code 437
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Slerp()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D0
       vzeroupper
       vmovaps   [rsp+0C0],xmm6
       vmovaps   [rsp+0B0],xmm7
       vmovaps   [rsp+0A0],xmm8
       vmovaps   [rsp+90],xmm9
       vmovaps   [rsp+80],xmm10
       vmovaps   [rsp+70],xmm11
       vmovaps   [rsp+60],xmm12
       vmovaps   [rsp+50],xmm13
       vmovaps   [rsp+40],xmm14
       vmovaps   [rsp+30],xmm15
       mov       rax,263AA000BE0
       mov       rbx,[rax]
       vmovsd    xmm6,qword ptr [7FF81650F068]
       mov       rax,263AA000BE8
       mov       rsi,[rax]
       xor       edi,edi
M00_L00:
       mov       rbp,rdi
       shl       rbp,5
       lea       rax,[rbx+rbp+10]
       vmovsd    xmm7,qword ptr [rax]
       vmovsd    xmm8,qword ptr [rax+8]
       vmovsd    xmm9,qword ptr [rax+10]
       vmovsd    xmm10,qword ptr [rax+18]
       inc       edi
       mov       eax,edi
       shl       rax,5
       lea       rax,[rbx+rax+10]
       vmovsd    xmm11,qword ptr [rax]
       vmovsd    xmm12,qword ptr [rax+8]
       vmovsd    xmm13,qword ptr [rax+10]
       vmovsd    xmm14,qword ptr [rax+18]
       vmulsd    xmm0,xmm11,xmm7
       vmulsd    xmm1,xmm8,xmm12
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm9,xmm13
       vaddsd    xmm0,xmm1,xmm0
       vmulsd    xmm1,xmm10,xmm14
       vaddsd    xmm0,xmm1,xmm0
       xor       r14d,r14d
       vxorps    xmm1,xmm1,xmm1
       vucomisd  xmm0,xmm1
       jb        near ptr M00_L05
M00_L01:
       vucomisd  xmm0,xmm6
       ja        near ptr M00_L03
       call      00007FF8758EBC00
       vmovaps   xmm15,xmm0
       vmovaps   xmm0,xmm15
       call      00007FF8758EBD10
       vmovsd    xmm1,qword ptr [7FF81650F070]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rsp+28],xmm0
       vmulsd    xmm0,xmm15,qword ptr [7FF81650F078]
       call      00007FF8758EBD10
       vmulsd    xmm0,xmm0,qword ptr [rsp+28]
       vmovaps   xmm1,xmm0
       test      r14d,r14d
       jne       near ptr M00_L07
M00_L02:
       vmulsd    xmm2,xmm1,xmm7
       vmulsd    xmm3,xmm11,xmm0
       vaddsd    xmm2,xmm3,xmm2
       vmulsd    xmm3,xmm8,xmm1
       vmulsd    xmm4,xmm12,xmm0
       vaddsd    xmm3,xmm4,xmm3
       vmulsd    xmm4,xmm9,xmm1
       vmulsd    xmm5,xmm13,xmm0
       vaddsd    xmm4,xmm5,xmm4
       vmulsd    xmm1,xmm10,xmm1
       vmulsd    xmm0,xmm14,xmm0
       vaddsd    xmm0,xmm0,xmm1
       lea       rax,[rsi+rbp+10]
       vmovsd    qword ptr [rax],xmm2
       vmovsd    qword ptr [rax+8],xmm3
       vmovsd    qword ptr [rax+10],xmm4
       vmovsd    qword ptr [rax+18],xmm0
       mov       edi,edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vmovaps   xmm6,[rsp+0C0]
       vmovaps   xmm7,[rsp+0B0]
       vmovaps   xmm8,[rsp+0A0]
       vmovaps   xmm9,[rsp+90]
       vmovaps   xmm10,[rsp+80]
       vmovaps   xmm11,[rsp+70]
       vmovaps   xmm12,[rsp+60]
       vmovaps   xmm13,[rsp+50]
       vmovaps   xmm14,[rsp+40]
       vmovaps   xmm15,[rsp+30]
       add       rsp,0D0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L03:
       vmovsd    xmm1,qword ptr [7FF81650F078]
       test      r14d,r14d
       jne       short M00_L06
       vmovsd    xmm0,qword ptr [7FF81650F078]
M00_L04:
       jmp       near ptr M00_L02
M00_L05:
       mov       r14d,1
       vxorps    xmm0,xmm0,[7FF81650F080]
       jmp       near ptr M00_L01
M00_L06:
       vmovsd    xmm0,qword ptr [7FF81650F090]
       jmp       short M00_L04
M00_L07:
       vxorps    xmm0,xmm0,[7FF81650F0A0]
       jmp       near ptr M00_L02
; Total bytes of code 550
```
