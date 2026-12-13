## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261210.704, Windows 11 (10.0.26300.10248)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method    | Mean        | Error    | StdDev   | Code Size |
|---------- |------------:|---------:|---------:|----------:|
| Multiply  |   183.84 μs | 0.941 μs | 0.880 μs |     303 B |
| Divide    |   422.52 μs | 1.102 μs | 1.031 μs |     414 B |
| Conjugate |    84.32 μs | 0.104 μs | 0.087 μs |     125 B |
| Inverse   |   124.15 μs | 0.319 μs | 0.298 μs |     197 B |
| Lerp      |   542.37 μs | 1.190 μs | 0.994 μs |     475 B |
| Slerp     | 2,271.76 μs | 3.678 μs | 3.260 μs |   4,047 B |

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,1DE8DC00BE0
       mov       rax,[rax]
       mov       rcx,1DE8DC00BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovss    xmm4,dword ptr [r10]
       vmovss    xmm5,dword ptr [r10+4]
       vmovss    xmm16,dword ptr [r10+8]
       vmovss    xmm17,dword ptr [r10+0C]
       vmulss    xmm18,xmm16,xmm1
       vmulss    xmm19,xmm2,xmm5
       vsubss    xmm18,xmm18,xmm19
       vmulss    xmm19,xmm2,xmm4
       vmulss    xmm20,xmm16,xmm0
       vsubss    xmm19,xmm19,xmm20
       vmulss    xmm20,xmm0,xmm5
       vmulss    xmm21,xmm1,xmm4
       vsubss    xmm20,xmm20,xmm21
       vmulss    xmm21,xmm0,xmm4
       vmulss    xmm22,xmm1,xmm5
       vaddss    xmm21,xmm22,xmm21
       vmulss    xmm22,xmm16,xmm2
       vaddss    xmm21,xmm22,xmm21
       vmulss    xmm0,xmm17,xmm0
       vmulss    xmm4,xmm4,xmm3
       vaddss    xmm0,xmm4,xmm0
       vaddss    xmm0,xmm18,xmm0
       vmulss    xmm1,xmm17,xmm1
       vmulss    xmm4,xmm5,xmm3
       vaddss    xmm1,xmm4,xmm1
       vaddss    xmm1,xmm19,xmm1
       vmulss    xmm2,xmm17,xmm2
       vmulss    xmm4,xmm16,xmm3
       vaddss    xmm2,xmm4,xmm2
       vaddss    xmm2,xmm20,xmm2
       vmulss    xmm3,xmm17,xmm3
       vsubss    xmm3,xmm3,xmm21
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm0
       vmovss    dword ptr [r8+4],xmm1
       vmovss    dword ptr [r8+8],xmm2
       vmovss    dword ptr [r8+0C],xmm3
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 303
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,27C2F400BE0
       mov       rax,[rax]
       vmovss    xmm0,dword ptr [7FFDDA92DBE0]
       mov       rcx,27C2F400BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,4
       lea       r10,[rax+r8+10]
       vmovss    xmm1,dword ptr [r10]
       vmovss    xmm2,dword ptr [r10+4]
       vmovss    xmm3,dword ptr [r10+8]
       vmovss    xmm4,dword ptr [r10+0C]
       inc       edx
       mov       r10d,edx
       shl       r10,4
       lea       r10,[rax+r10+10]
       vmovss    xmm5,dword ptr [r10]
       vmovss    xmm16,dword ptr [r10+4]
       vmovss    xmm17,dword ptr [r10+8]
       vmovss    xmm18,dword ptr [r10+0C]
       vmulss    xmm19,xmm5,xmm5
       vmulss    xmm20,xmm16,xmm16
       vaddss    xmm19,xmm20,xmm19
       vmulss    xmm20,xmm17,xmm17
       vaddss    xmm19,xmm20,xmm19
       vmulss    xmm20,xmm18,xmm18
       vaddss    xmm19,xmm20,xmm19
       vdivss    xmm19,xmm0,xmm19
       vmulss    xmm5,xmm19,xmm5
       vxorps    xmm5,xmm5,[7FFDDA92DBF0]
       vmulss    xmm16,xmm16,xmm19
       vxorps    xmm16,xmm16,[7FFDDA92DC00]
       vmulss    xmm17,xmm17,xmm19
       vxorps    xmm17,xmm17,[7FFDDA92DC10]
       vmulss    xmm18,xmm18,xmm19
       vmulss    xmm19,xmm17,xmm2
       vmulss    xmm20,xmm16,xmm3
       vsubss    xmm19,xmm19,xmm20
       vmulss    xmm20,xmm3,xmm5
       vmulss    xmm21,xmm17,xmm1
       vsubss    xmm20,xmm20,xmm21
       vmulss    xmm21,xmm16,xmm1
       vmulss    xmm22,xmm2,xmm5
       vsubss    xmm21,xmm21,xmm22
       vmulss    xmm22,xmm1,xmm5
       vmulss    xmm23,xmm16,xmm2
       vaddss    xmm22,xmm23,xmm22
       vmulss    xmm23,xmm17,xmm3
       vaddss    xmm22,xmm23,xmm22
       vmulss    xmm1,xmm18,xmm1
       vmulss    xmm5,xmm5,xmm4
       vaddss    xmm1,xmm5,xmm1
       vaddss    xmm1,xmm19,xmm1
       vmulss    xmm2,xmm18,xmm2
       vmulss    xmm5,xmm16,xmm4
       vaddss    xmm2,xmm5,xmm2
       vaddss    xmm2,xmm20,xmm2
       vmulss    xmm3,xmm18,xmm3
       vmulss    xmm5,xmm17,xmm4
       vaddss    xmm3,xmm5,xmm3
       vaddss    xmm3,xmm21,xmm3
       vmulss    xmm4,xmm18,xmm4
       vsubss    xmm4,xmm4,xmm22
       lea       r8,[rcx+r8+10]
       vmovss    dword ptr [r8],xmm1
       vmovss    dword ptr [r8+4],xmm2
       vmovss    dword ptr [r8+8],xmm3
       vmovss    dword ptr [r8+0C],xmm4
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
; Total bytes of code 414
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Single, System.Private.CoreLib]].Conjugate()
       mov       rax,1C783800BE0
       mov       rax,[rax]
       mov       rcx,1C783800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vmovss    xmm1,dword ptr [r10+4]
       vmovss    xmm2,dword ptr [r10+8]
       vmovss    xmm3,dword ptr [r10+0C]
       vxorps    xmm0,xmm0,[7FFDDA91CD00]
       vxorps    xmm1,xmm1,[7FFDDA91CD00]
       vxorps    xmm2,xmm2,[7FFDDA91CD00]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       vmovss    dword ptr [r10+0C],xmm3
       add       rdx,10
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 125
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Single, System.Private.CoreLib]].Inverse()
       mov       rax,23829400BE0
       mov       rax,[rax]
       vmovss    xmm0,dword ptr [7FFDDA91DB28]
       mov       rcx,23829400BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm1,dword ptr [r10]
       vmovss    xmm2,dword ptr [r10+4]
       vmovss    xmm3,dword ptr [r10+8]
       vmovss    xmm4,dword ptr [r10+0C]
       vmulss    xmm5,xmm1,xmm1
       vmulss    xmm16,xmm2,xmm2
       vaddss    xmm5,xmm16,xmm5
       vmulss    xmm16,xmm3,xmm3
       vaddss    xmm5,xmm16,xmm5
       vmulss    xmm16,xmm4,xmm4
       vaddss    xmm5,xmm16,xmm5
       vdivss    xmm5,xmm0,xmm5
       vmulss    xmm1,xmm1,xmm5
       vxorps    xmm1,xmm1,[7FFDDA91DB30]
       vmulss    xmm2,xmm2,xmm5
       vxorps    xmm2,xmm2,[7FFDDA91DB40]
       vmulss    xmm3,xmm3,xmm5
       vxorps    xmm3,xmm3,[7FFDDA91DB50]
       vmulss    xmm4,xmm4,xmm5
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm1
       vmovss    dword ptr [r10+4],xmm2
       vmovss    dword ptr [r10+8],xmm3
       vmovss    dword ptr [r10+0C],xmm4
       add       rdx,10
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 197
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Single, System.Private.CoreLib]].Lerp()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       mov       rdx,25B98000BE0
       mov       rbx,[rdx]
       vmovss    xmm6,dword ptr [7FFDDA93E138]
       mov       rdx,25B98000BE8
       mov       rsi,[rdx]
       xor       edi,edi
M00_L00:
       mov       rbp,rdi
       shl       rbp,4
       vmovups   xmm3,[rbx+rbp+10]
       vmovups   [rsp+30],xmm3
       inc       edi
       mov       edx,edi
       shl       rdx,4
       vmovups   xmm3,[rbx+rdx+10]
       vmovups   [rsp+20],xmm3
       lea       rdx,[rsp+30]
       lea       r8,[rsp+20]
       vmovaps   xmm3,xmm6
       lea       rcx,[rsp+40]
       call      qword ptr [7FFDDA84E8C8]; Silk.NET.Maths.Quaternion`1[[System.Single, System.Private.CoreLib]].Lerp(Silk.NET.Maths.Quaternion`1<Single>, Silk.NET.Maths.Quaternion`1<Single>, Single)
       vmovups   xmm0,[rsp+40]
       vmovups   [rsi+rbp+10],xmm0
       mov       edi,edi
       cmp       edi,1869F
       jl        short M00_L00
       vmovaps   xmm6,[rsp+50]
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 151

; Silk.NET.Maths.Quaternion`1[[System.Single, System.Private.CoreLib]].Lerp(Silk.NET.Maths.Quaternion`1<Single>, Silk.NET.Maths.Quaternion`1<Single>, Single)
       vmovss    xmm0,dword ptr [r8]
       vmovss    xmm1,dword ptr [r8+4]
       vmovss    xmm2,dword ptr [r8+8]
       vmovss    xmm4,dword ptr [r8+0C]
       vmovss    xmm5,dword ptr [rdx]
       vmovss    xmm16,dword ptr [rdx+4]
       vmovss    xmm17,dword ptr [rdx+8]
       vmovss    xmm18,dword ptr [rdx+0C]
       vmovss    xmm19,dword ptr [7FFDDA93B1F4]
       vsubss    xmm20,xmm19,xmm3
       vmulss    xmm21,xmm5,xmm0
       vmulss    xmm22,xmm16,xmm1
       vaddss    xmm21,xmm22,xmm21
       vmulss    xmm22,xmm17,xmm2
       vaddss    xmm21,xmm22,xmm21
       vmulss    xmm22,xmm18,xmm4
       vaddss    xmm21,xmm22,xmm21
       vxorps    xmm22,xmm22,xmm22
       vucomiss  xmm21,xmm22
       jb        near ptr M01_L01
       vmulss    xmm5,xmm20,xmm5
       vmulss    xmm0,xmm3,xmm0
       vaddss    xmm0,xmm0,xmm5
       vmulss    xmm16,xmm20,xmm16
       vmulss    xmm1,xmm3,xmm1
       vaddss    xmm1,xmm16,xmm1
       vmulss    xmm17,xmm20,xmm17
       vmulss    xmm2,xmm3,xmm2
       vaddss    xmm2,xmm17,xmm2
       vmulss    xmm20,xmm20,xmm18
       vmulss    xmm3,xmm3,xmm4
       vaddss    xmm3,xmm20,xmm3
M01_L00:
       vmulss    xmm4,xmm0,xmm0
       vmulss    xmm5,xmm1,xmm1
       vaddss    xmm4,xmm5,xmm4
       vmulss    xmm5,xmm2,xmm2
       vaddss    xmm4,xmm5,xmm4
       vmulss    xmm5,xmm3,xmm3
       vaddss    xmm4,xmm5,xmm4
       vsqrtss   xmm4,xmm4,xmm4
       vdivss    xmm4,xmm19,xmm4
       vmulss    xmm0,xmm0,xmm4
       vmulss    xmm1,xmm1,xmm4
       vmulss    xmm2,xmm2,xmm4
       vmulss    xmm3,xmm3,xmm4
       vmovss    dword ptr [rcx],xmm0
       vmovss    dword ptr [rcx+4],xmm1
       vmovss    dword ptr [rcx+8],xmm2
       vmovss    dword ptr [rcx+0C],xmm3
       mov       rax,rcx
       ret
M01_L01:
       vmulss    xmm5,xmm20,xmm5
       vmulss    xmm0,xmm3,xmm0
       vsubss    xmm0,xmm5,xmm0
       vmulss    xmm5,xmm20,xmm16
       vmulss    xmm1,xmm3,xmm1
       vsubss    xmm1,xmm5,xmm1
       vmulss    xmm5,xmm20,xmm17
       vmulss    xmm2,xmm3,xmm2
       vsubss    xmm2,xmm5,xmm2
       vmulss    xmm5,xmm20,xmm18
       vmulss    xmm3,xmm3,xmm4
       vsubss    xmm3,xmm5,xmm3
       jmp       near ptr M01_L00
; Total bytes of code 324
```

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Single, System.Private.CoreLib]].Slerp()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0F0
       vzeroupper
       vmovaps   [rsp+0E0],xmm6
       vmovaps   [rsp+0D0],xmm7
       vmovaps   [rsp+0C0],xmm8
       vmovaps   [rsp+0B0],xmm9
       vmovaps   [rsp+0A0],xmm10
       vmovaps   [rsp+90],xmm11
       vmovaps   [rsp+80],xmm12
       vmovaps   [rsp+70],xmm13
       vmovaps   [rsp+60],xmm14
       vmovaps   [rsp+50],xmm15
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       xor       eax,eax
       mov       [rsp+40],rax
       xor       ebx,ebx
       jmp       near ptr M00_L54
M00_L00:
       vucomisd  xmm1,qword ptr [7FF8165226A0]
       jb        short M00_L01
       vcvtss2sd xmm1,xmm1,xmm14
       vmulsd    xmm0,xmm1,xmm1
       vmulsd    xmm0,xmm0,xmm1
       vmulsd    xmm0,xmm0,qword ptr [7FF8165226A8]
       vaddsd    xmm15,xmm0,xmm1
       jmp       near ptr M00_L14
M00_L01:
       vcvtss2sd xmm15,xmm15,xmm14
       jmp       near ptr M00_L14
M00_L02:
       xor       ebp,ebp
       vmovd     edx,xmm0
       test      edx,edx
       jge       short M00_L03
       vxorps    xmm0,xmm14,[7FF8165226B0]
       mov       ebp,1
M00_L03:
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm2,qword ptr [7FF8165226C0]
       vucomisd  xmm2,xmm0
       jbe       near ptr M00_L12
       vmulsd    xmm2,xmm0,qword ptr [7FF8165226C8]
       vaddsd    xmm2,xmm2,qword ptr [7FF8165226D0]
       vcmpordsd xmm3,xmm2,xmm2
       vandpd    xmm3,xmm3,xmm2
       mov       edx,7FFFFFFF
       vcvttsd2si eax,xmm3
       vucomisd  xmm2,qword ptr [7FF8165226D8]
       cmovb     edx,eax
       mov       [rsp+40],edx
       vxorps    xmm2,xmm2,xmm2
       vcvtsi2sd xmm2,xmm2,dword ptr [rsp+40]
       vmulsd    xmm3,xmm2,qword ptr [7FF8165226E0]
       vsubsd    xmm15,xmm0,xmm3
       vmulsd    xmm0,xmm2,qword ptr [7FF8165226E8]
       vsubsd    xmm0,xmm15,xmm0
       vmovq     rdx,xmm0
       add       rdx,rdx
       sar       rdx,35
       vmovq     rax,xmm1
       sar       rax,34
       sub       rax,rdx
       cmp       rax,0F
       jle       short M00_L04
       vmovaps   xmm0,xmm15
       vmulsd    xmm1,xmm2,qword ptr [7FF8165226F0]
       vsubsd    xmm15,xmm0,xmm1
       vsubsd    xmm0,xmm0,xmm15
       vsubsd    xmm0,xmm0,xmm1
       vmulsd    xmm1,xmm2,qword ptr [7FF8165226F8]
       vsubsd    xmm0,xmm1,xmm0
       vsubsd    xmm0,xmm15,xmm0
M00_L04:
       cmp       rdx,3F2
       jl        near ptr M00_L07
       test      byte ptr [rsp+40],1
       je        short M00_L06
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm0,qword ptr [7FF816522700]
       vaddsd    xmm2,xmm2,qword ptr [7FF816522708]
       vmulsd    xmm2,xmm1,xmm2
       vmulsd    xmm3,xmm0,qword ptr [7FF816522710]
       vaddsd    xmm3,xmm3,qword ptr [7FF816522718]
       vaddsd    xmm2,xmm2,xmm3
       vmulsd    xmm1,xmm1,xmm2
       vmulsd    xmm0,xmm0,qword ptr [7FF816522720]
       vaddsd    xmm0,xmm0,qword ptr [7FF816522728]
       vaddsd    xmm15,xmm1,xmm0
M00_L05:
       jmp       near ptr M00_L13
M00_L06:
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm1,xmm0
       vmulsd    xmm3,xmm1,xmm1
       vmulsd    xmm4,xmm1,qword ptr [7FF816522730]
       vaddsd    xmm4,xmm4,qword ptr [7FF816522738]
       vmulsd    xmm3,xmm3,xmm4
       vmulsd    xmm1,xmm1,qword ptr [7FF816522740]
       vaddsd    xmm1,xmm1,qword ptr [7FF8165226A8]
       vaddsd    xmm1,xmm3,xmm1
       vmulsd    xmm1,xmm2,xmm1
       vaddsd    xmm15,xmm0,xmm1
       jmp       short M00_L05
M00_L07:
       cmp       rdx,3DE
       jle       short M00_L10
       test      byte ptr [rsp+40],1
       je        short M00_L09
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm0,xmm0,qword ptr [7FF816522718]
       vaddsd    xmm15,xmm0,qword ptr [7FF816522728]
M00_L08:
       jmp       near ptr M00_L13
M00_L09:
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm1,xmm1,xmm0
       vmulsd    xmm1,xmm1,qword ptr [7FF8165226A8]
       vaddsd    xmm15,xmm1,xmm0
       jmp       short M00_L08
M00_L10:
       test      byte ptr [rsp+40],1
       jne       short M00_L11
       vmovaps   xmm15,xmm0
       jmp       short M00_L13
M00_L11:
       vmovsd    xmm15,qword ptr [7FF816522728]
       jmp       short M00_L13
M00_L12:
       lea       rdx,[rsp+40]
       call      qword ptr [7FF81644EF58]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__ReduceForLargeInput|84_2(Double, Int32 ByRef)
       test      byte ptr [rsp+40],1
       je        near ptr M00_L16
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm0,qword ptr [7FF816522700]
       vaddsd    xmm2,xmm2,qword ptr [7FF816522708]
       vmulsd    xmm2,xmm1,xmm2
       vmulsd    xmm3,xmm0,qword ptr [7FF816522710]
       vaddsd    xmm3,xmm3,qword ptr [7FF816522718]
       vaddsd    xmm2,xmm2,xmm3
       vmulsd    xmm1,xmm1,xmm2
       vmulsd    xmm0,xmm0,qword ptr [7FF816522720]
       vaddsd    xmm0,xmm0,qword ptr [7FF816522728]
       vaddsd    xmm15,xmm1,xmm0
M00_L13:
       mov       edx,[rsp+40]
       sar       edx,1
       mov       [rsp+40],edx
       mov       edx,ebp
       and       edx,[rsp+40]
       mov       eax,[rsp+40]
       not       eax
       mov       [rsp+40],eax
       andn      eax,ebp,[rsp+40]
       or        edx,eax
       test      dl,1
       jne       short M00_L14
       vxorps    xmm15,xmm15,[7FF816522750]
M00_L14:
       vcvtsd2ss xmm0,xmm0,xmm15
M00_L15:
       vmovss    xmm1,dword ptr [7FF816522760]
       vdivss    xmm15,xmm1,xmm0
       vmulss    xmm0,xmm14,dword ptr [7FF816522764]
       vmovaps   xmm1,xmm0
       vmovss    dword ptr [rsp+2C],xmm1
       vmovaps   xmm0,xmm1
       xor       edx,edx
       mov       [rsp+38],edx
       vmovd     ebp,xmm0
       and       ebp,7FFFFFFF
       cmp       ebp,7F800000
       jge       near ptr M00_L35
       vandps    xmm2,xmm0,[7FF816522770]
       vcvtss2sd xmm2,xmm2,xmm2
       vmovsd    xmm3,qword ptr [7FF816522780]
       vucomisd  xmm3,xmm2
       jb        near ptr M00_L20
       vucomisd  xmm2,qword ptr [7FF816522788]
       jb        near ptr M00_L18
       vcvtss2sd xmm2,xmm2,xmm0
       vmulsd    xmm0,xmm2,xmm2
       vmulsd    xmm3,xmm0,xmm2
       vmulsd    xmm4,xmm0,xmm0
       vmulsd    xmm5,xmm0,qword ptr [7FF816522730]
       vaddsd    xmm5,xmm5,qword ptr [7FF816522738]
       vmulsd    xmm4,xmm4,xmm5
       vmulsd    xmm0,xmm0,qword ptr [7FF816522740]
       vaddsd    xmm0,xmm0,qword ptr [7FF8165226A8]
       vaddsd    xmm0,xmm4,xmm0
       vmulsd    xmm0,xmm3,xmm0
       vaddsd    xmm0,xmm2,xmm0
       jmp       near ptr M00_L32
M00_L16:
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm1,xmm0
       vmulsd    xmm3,xmm1,xmm1
       vmulsd    xmm4,xmm1,qword ptr [7FF816522730]
       vaddsd    xmm4,xmm4,qword ptr [7FF816522738]
       vmulsd    xmm3,xmm3,xmm4
       vmulsd    xmm1,xmm1,qword ptr [7FF816522740]
       vaddsd    xmm1,xmm1,qword ptr [7FF8165226A8]
       vaddsd    xmm1,xmm3,xmm1
       vmulsd    xmm1,xmm2,xmm1
       vaddsd    xmm15,xmm0,xmm1
       jmp       near ptr M00_L13
M00_L17:
       vmovss    xmm0,dword ptr [7FF816522790]
       jmp       near ptr M00_L15
M00_L18:
       vucomisd  xmm2,qword ptr [7FF8165226A0]
       jb        short M00_L19
       vcvtss2sd xmm0,xmm0,xmm0
       vmulsd    xmm2,xmm0,xmm0
       vmulsd    xmm2,xmm2,xmm0
       vmulsd    xmm2,xmm2,qword ptr [7FF8165226A8]
       vaddsd    xmm0,xmm2,xmm0
       jmp       near ptr M00_L32
M00_L19:
       vcvtss2sd xmm0,xmm0,xmm0
       jmp       near ptr M00_L32
M00_L20:
       xor       r14d,r14d
       vmovd     edx,xmm0
       test      edx,edx
       jge       short M00_L21
       vxorps    xmm0,xmm0,[7FF8165226B0]
       mov       r14d,1
M00_L21:
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm3,qword ptr [7FF8165226C0]
       vucomisd  xmm3,xmm0
       jbe       near ptr M00_L30
       vmulsd    xmm3,xmm0,qword ptr [7FF8165226C8]
       vaddsd    xmm3,xmm3,qword ptr [7FF8165226D0]
       vcmpordsd xmm4,xmm3,xmm3
       vandpd    xmm4,xmm4,xmm3
       mov       edx,7FFFFFFF
       vcvttsd2si eax,xmm4
       vucomisd  xmm3,qword ptr [7FF8165226D8]
       cmovb     edx,eax
       mov       [rsp+38],edx
       vxorps    xmm3,xmm3,xmm3
       vcvtsi2sd xmm3,xmm3,dword ptr [rsp+38]
       vmulsd    xmm4,xmm3,qword ptr [7FF8165226E0]
       vsubsd    xmm0,xmm0,xmm4
       vmulsd    xmm4,xmm3,qword ptr [7FF8165226E8]
       vsubsd    xmm4,xmm0,xmm4
       vmovq     rdx,xmm4
       add       rdx,rdx
       sar       rdx,35
       vmovq     rax,xmm2
       sar       rax,34
       sub       rax,rdx
       cmp       rax,0F
       jle       short M00_L22
       vmovaps   xmm4,xmm0
       vmulsd    xmm2,xmm3,qword ptr [7FF8165226F0]
       vsubsd    xmm0,xmm4,xmm2
       vsubsd    xmm4,xmm4,xmm0
       vsubsd    xmm2,xmm4,xmm2
       vmulsd    xmm3,xmm3,qword ptr [7FF8165226F8]
       vsubsd    xmm2,xmm3,xmm2
       vsubsd    xmm4,xmm0,xmm2
M00_L22:
       cmp       rdx,3F2
       jl        near ptr M00_L25
       test      byte ptr [rsp+38],1
       je        short M00_L24
       vmulsd    xmm4,xmm4,xmm4
       vmulsd    xmm0,xmm4,xmm4
       vmulsd    xmm2,xmm4,qword ptr [7FF816522700]
       vaddsd    xmm2,xmm2,qword ptr [7FF816522708]
       vmulsd    xmm2,xmm0,xmm2
       vmulsd    xmm3,xmm4,qword ptr [7FF816522710]
       vaddsd    xmm3,xmm3,qword ptr [7FF816522718]
       vaddsd    xmm2,xmm2,xmm3
       vmulsd    xmm0,xmm0,xmm2
       vmulsd    xmm2,xmm4,qword ptr [7FF816522720]
       vaddsd    xmm2,xmm2,qword ptr [7FF816522728]
       vaddsd    xmm0,xmm0,xmm2
M00_L23:
       jmp       near ptr M00_L31
M00_L24:
       vmulsd    xmm0,xmm4,xmm4
       vmulsd    xmm2,xmm0,xmm4
       vmulsd    xmm3,xmm0,xmm0
       vmulsd    xmm5,xmm0,qword ptr [7FF816522730]
       vaddsd    xmm5,xmm5,qword ptr [7FF816522738]
       vmulsd    xmm3,xmm3,xmm5
       vmulsd    xmm0,xmm0,qword ptr [7FF816522740]
       vaddsd    xmm0,xmm0,qword ptr [7FF8165226A8]
       vaddsd    xmm0,xmm3,xmm0
       vmulsd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm4,xmm0
       jmp       short M00_L23
M00_L25:
       cmp       rdx,3DE
       jle       short M00_L28
       test      byte ptr [rsp+38],1
       je        short M00_L27
       vmulsd    xmm4,xmm4,xmm4
       vmulsd    xmm0,xmm4,qword ptr [7FF816522718]
       vaddsd    xmm0,xmm0,qword ptr [7FF816522728]
M00_L26:
       jmp       near ptr M00_L31
M00_L27:
       vmulsd    xmm0,xmm4,xmm4
       vmulsd    xmm0,xmm0,xmm4
       vmulsd    xmm0,xmm0,qword ptr [7FF8165226A8]
       vaddsd    xmm0,xmm0,xmm4
       jmp       short M00_L26
M00_L28:
       test      byte ptr [rsp+38],1
       jne       short M00_L29
       vmovaps   xmm0,xmm4
       jmp       short M00_L31
M00_L29:
       vmovsd    xmm0,qword ptr [7FF816522728]
       jmp       short M00_L31
M00_L30:
       lea       rdx,[rsp+38]
       call      qword ptr [7FF81644EF58]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__ReduceForLargeInput|84_2(Double, Int32 ByRef)
       test      byte ptr [rsp+38],1
       je        near ptr M00_L34
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm0,qword ptr [7FF816522700]
       vaddsd    xmm2,xmm2,qword ptr [7FF816522708]
       vmulsd    xmm2,xmm1,xmm2
       vmulsd    xmm3,xmm0,qword ptr [7FF816522710]
       vaddsd    xmm3,xmm3,qword ptr [7FF816522718]
       vaddsd    xmm2,xmm2,xmm3
       vmulsd    xmm1,xmm1,xmm2
       vmulsd    xmm0,xmm0,qword ptr [7FF816522720]
       vaddsd    xmm0,xmm0,qword ptr [7FF816522728]
       vaddsd    xmm0,xmm1,xmm0
M00_L31:
       mov       eax,[rsp+38]
       sar       eax,1
       mov       [rsp+38],eax
       mov       eax,r14d
       and       eax,[rsp+38]
       mov       ecx,[rsp+38]
       not       ecx
       mov       [rsp+38],ecx
       andn      ecx,r14d,[rsp+38]
       or        eax,ecx
       test      al,1
       jne       short M00_L32
       vxorps    xmm0,xmm0,[7FF8165227A0]
M00_L32:
       vcvtsd2ss xmm0,xmm0,xmm0
M00_L33:
       vmulss    xmm0,xmm15,xmm0
       vmovss    dword ptr [rsp+4C],xmm0
       test      edi,edi
       jne       near ptr M00_L63
       vmovss    xmm1,dword ptr [rsp+2C]
       xor       eax,eax
       mov       [rsp+30],eax
       cmp       ebp,7F800000
       jge       near ptr M00_L58
       vandps    xmm0,xmm1,[7FF816522770]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm3,qword ptr [7FF816522780]
       vucomisd  xmm3,xmm0
       jb        near ptr M00_L38
       vucomisd  xmm0,qword ptr [7FF816522788]
       jb        near ptr M00_L36
       vcvtss2sd xmm0,xmm0,xmm1
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm3,xmm1,xmm0
       vmulsd    xmm4,xmm1,xmm1
       vmulsd    xmm5,xmm1,qword ptr [7FF816522730]
       vaddsd    xmm5,xmm5,qword ptr [7FF816522738]
       vmulsd    xmm4,xmm4,xmm5
       vmulsd    xmm1,xmm1,qword ptr [7FF816522740]
       vaddsd    xmm1,xmm1,qword ptr [7FF8165226A8]
       vaddsd    xmm1,xmm4,xmm1
       vmulsd    xmm1,xmm3,xmm1
       vaddsd    xmm14,xmm0,xmm1
       jmp       near ptr M00_L50
M00_L34:
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm1,xmm0
       vmulsd    xmm3,xmm1,xmm1
       vmulsd    xmm4,xmm1,qword ptr [7FF816522730]
       vaddsd    xmm4,xmm4,qword ptr [7FF816522738]
       vmulsd    xmm3,xmm3,xmm4
       vmulsd    xmm1,xmm1,qword ptr [7FF816522740]
       vaddsd    xmm1,xmm1,qword ptr [7FF8165226A8]
       vaddsd    xmm1,xmm3,xmm1
       vmulsd    xmm1,xmm2,xmm1
       vaddsd    xmm0,xmm0,xmm1
       jmp       near ptr M00_L31
M00_L35:
       vmovss    xmm0,dword ptr [7FF816522790]
       jmp       near ptr M00_L33
M00_L36:
       vucomisd  xmm0,qword ptr [7FF8165226A0]
       jb        short M00_L37
       vcvtss2sd xmm1,xmm1,xmm1
       vmulsd    xmm0,xmm1,xmm1
       vmulsd    xmm0,xmm0,xmm1
       vmulsd    xmm0,xmm0,qword ptr [7FF8165226A8]
       vaddsd    xmm14,xmm0,xmm1
       jmp       near ptr M00_L50
M00_L37:
       vcvtss2sd xmm14,xmm14,xmm1
       jmp       near ptr M00_L50
M00_L38:
       xor       edi,edi
       vmovd     eax,xmm1
       test      eax,eax
       jge       short M00_L39
       vxorps    xmm1,xmm1,[7FF8165226B0]
       mov       edi,1
M00_L39:
       vcvtss2sd xmm1,xmm1,xmm1
       vmovsd    xmm3,qword ptr [7FF8165226C0]
       vucomisd  xmm3,xmm1
       jbe       near ptr M00_L48
       vmulsd    xmm3,xmm1,qword ptr [7FF8165226C8]
       vaddsd    xmm3,xmm3,qword ptr [7FF8165226D0]
       vcmpordsd xmm4,xmm3,xmm3
       vandpd    xmm4,xmm4,xmm3
       mov       eax,7FFFFFFF
       vcvttsd2si ecx,xmm4
       vucomisd  xmm3,qword ptr [7FF8165226D8]
       cmovb     eax,ecx
       mov       [rsp+30],eax
       vxorps    xmm3,xmm3,xmm3
       vcvtsi2sd xmm3,xmm3,dword ptr [rsp+30]
       vmulsd    xmm4,xmm3,qword ptr [7FF8165226E0]
       vsubsd    xmm1,xmm1,xmm4
       vmulsd    xmm4,xmm3,qword ptr [7FF8165226E8]
       vsubsd    xmm4,xmm1,xmm4
       vmovaps   xmm14,xmm4
       vmovq     rax,xmm14
       add       rax,rax
       sar       rax,35
       vmovq     rcx,xmm0
       sar       rcx,34
       sub       rcx,rax
       cmp       rcx,0F
       jle       short M00_L40
       vmovaps   xmm14,xmm1
       vmulsd    xmm0,xmm3,qword ptr [7FF8165226F0]
       vsubsd    xmm1,xmm14,xmm0
       vsubsd    xmm4,xmm14,xmm1
       vsubsd    xmm0,xmm4,xmm0
       vmulsd    xmm3,xmm3,qword ptr [7FF8165226F8]
       vsubsd    xmm0,xmm3,xmm0
       vsubsd    xmm14,xmm1,xmm0
M00_L40:
       cmp       rax,3F2
       jl        short M00_L43
       test      byte ptr [rsp+30],1
       je        short M00_L42
       vmovaps   xmm0,xmm14
       call      qword ptr [7FF81644F0A8]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__CosTaylorSeriesFourIterations|84_1(Double)
       vmovaps   xmm14,xmm0
M00_L41:
       jmp       near ptr M00_L49
M00_L42:
       vmovaps   xmm0,xmm14
       call      qword ptr [7FF81644F0C0]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__SinTaylorSeriesFourIterations|84_4(Double)
       vmovaps   xmm14,xmm0
       jmp       short M00_L41
M00_L43:
       cmp       rax,3DE
       jle       short M00_L46
       test      byte ptr [rsp+30],1
       je        short M00_L45
       vmulsd    xmm0,xmm14,xmm14
       vmulsd    xmm0,xmm0,qword ptr [7FF816522718]
       vaddsd    xmm14,xmm0,qword ptr [7FF816522728]
M00_L44:
       jmp       short M00_L49
M00_L45:
       vmulsd    xmm0,xmm14,xmm14
       vmulsd    xmm0,xmm14,xmm0
       vmulsd    xmm0,xmm0,qword ptr [7FF8165226A8]
       vaddsd    xmm14,xmm14,xmm0
       jmp       short M00_L44
M00_L46:
       test      byte ptr [rsp+30],1
       jne       short M00_L47
       jmp       short M00_L49
M00_L47:
       vmovsd    xmm14,qword ptr [7FF816522728]
       jmp       short M00_L49
M00_L48:
       vmovaps   xmm0,xmm1
       lea       rdx,[rsp+30]
       call      qword ptr [7FF81644EF58]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__ReduceForLargeInput|84_2(Double, Int32 ByRef)
       test      byte ptr [rsp+30],1
       je        near ptr M00_L57
       call      qword ptr [7FF81644F0A8]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__CosTaylorSeriesFourIterations|84_1(Double)
       vmovaps   xmm14,xmm0
M00_L49:
       mov       eax,[rsp+30]
       sar       eax,1
       mov       [rsp+30],eax
       mov       eax,edi
       and       eax,[rsp+30]
       mov       ecx,[rsp+30]
       not       ecx
       mov       [rsp+30],ecx
       andn      ecx,edi,[rsp+30]
       or        eax,ecx
       test      al,1
       jne       short M00_L50
       vxorps    xmm14,xmm14,[7FF8165227B0]
M00_L50:
       vcvtsd2ss xmm0,xmm0,xmm14
M00_L51:
       vmovaps   xmm1,xmm15
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm14,xmm0
M00_L52:
       vmovss    xmm15,dword ptr [rsp+4C]
M00_L53:
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm6
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm6,xmm0
       vmovaps   xmm0,xmm14
       vmovaps   xmm1,xmm10
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm1,xmm0
       vmovaps   xmm0,xmm6
       call      qword ptr [7FF81644E868]; Silk.NET.Maths.Scalar.Add[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm6,xmm0
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm7
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm7,xmm0
       vmovaps   xmm0,xmm14
       vmovaps   xmm1,xmm11
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm1,xmm0
       vmovaps   xmm0,xmm7
       call      qword ptr [7FF81644E868]; Silk.NET.Maths.Scalar.Add[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm7,xmm0
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm8
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm8,xmm0
       vmovaps   xmm0,xmm14
       vmovaps   xmm1,xmm12
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm1,xmm0
       vmovaps   xmm0,xmm8
       call      qword ptr [7FF81644E868]; Silk.NET.Maths.Scalar.Add[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm8,xmm0
       vmovaps   xmm0,xmm15
       vmovaps   xmm1,xmm9
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm9,xmm0
       vmovaps   xmm0,xmm14
       vmovaps   xmm1,xmm13
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm1,xmm0
       vmovaps   xmm0,xmm9
       call      qword ptr [7FF81644E868]; Silk.NET.Maths.Scalar.Add[[System.Single, System.Private.CoreLib]](Single, Single)
       mov       rax,1A947800BF8
       mov       rax,[rax]
       shl       rbx,4
       lea       rax,[rax+rbx+10]
       vmovss    dword ptr [rax],xmm6
       vmovss    dword ptr [rax+4],xmm7
       vmovss    dword ptr [rax+8],xmm8
       vmovss    dword ptr [rax+0C],xmm0
       mov       ebx,esi
       cmp       ebx,1869F
       jge       near ptr M00_L56
M00_L54:
       mov       rax,1A947800BF0
       mov       rax,[rax]
       mov       rcx,rbx
       shl       rcx,4
       lea       rcx,[rax+rcx+10]
       vmovss    xmm6,dword ptr [rcx]
       vmovss    xmm7,dword ptr [rcx+4]
       vmovss    xmm8,dword ptr [rcx+8]
       vmovss    xmm9,dword ptr [rcx+0C]
       lea       esi,[rbx+1]
       mov       ecx,esi
       shl       rcx,4
       lea       rax,[rax+rcx+10]
       vmovss    xmm10,dword ptr [rax]
       vmovss    xmm11,dword ptr [rax+4]
       vmovss    xmm12,dword ptr [rax+8]
       vmovss    xmm13,dword ptr [rax+0C]
       vmulss    xmm0,xmm10,xmm6
       vmulss    xmm1,xmm11,xmm7
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm8,xmm12
       vaddss    xmm0,xmm1,xmm0
       vmulss    xmm1,xmm9,xmm13
       vaddss    xmm0,xmm1,xmm0
       xor       edi,edi
       vxorps    xmm1,xmm1,xmm1
       vucomiss  xmm0,xmm1
       jb        near ptr M00_L59
M00_L55:
       vucomiss  xmm0,dword ptr [7FF8165227C0]
       ja        near ptr M00_L60
       call      00007FF8758EBDA0
       vmovaps   xmm14,xmm0
       vmovaps   xmm0,xmm14
       xor       edx,edx
       mov       [rsp+40],edx
       vmovd     edx,xmm0
       and       edx,7FFFFFFF
       cmp       edx,7F800000
       jge       near ptr M00_L17
       vandps    xmm1,xmm0,[7FF816522770]
       vcvtss2sd xmm1,xmm1,xmm1
       vmovsd    xmm2,qword ptr [7FF816522780]
       vucomisd  xmm2,xmm1
       jb        near ptr M00_L02
       vucomisd  xmm1,qword ptr [7FF816522788]
       jb        near ptr M00_L00
       vcvtss2sd xmm1,xmm1,xmm14
       vmulsd    xmm0,xmm1,xmm1
       vmulsd    xmm2,xmm0,xmm1
       vmulsd    xmm3,xmm0,xmm0
       vmulsd    xmm4,xmm0,qword ptr [7FF816522730]
       vaddsd    xmm4,xmm4,qword ptr [7FF816522738]
       vmulsd    xmm3,xmm3,xmm4
       vmulsd    xmm0,xmm0,qword ptr [7FF816522740]
       vaddsd    xmm0,xmm0,qword ptr [7FF8165226A8]
       vaddsd    xmm0,xmm3,xmm0
       vmulsd    xmm0,xmm2,xmm0
       vaddsd    xmm15,xmm1,xmm0
       jmp       near ptr M00_L14
M00_L56:
       vmovaps   xmm6,[rsp+0E0]
       vmovaps   xmm7,[rsp+0D0]
       vmovaps   xmm8,[rsp+0C0]
       vmovaps   xmm9,[rsp+0B0]
       vmovaps   xmm10,[rsp+0A0]
       vmovaps   xmm11,[rsp+90]
       vmovaps   xmm12,[rsp+80]
       vmovaps   xmm13,[rsp+70]
       vmovaps   xmm14,[rsp+60]
       vmovaps   xmm15,[rsp+50]
       add       rsp,0F0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L57:
       call      qword ptr [7FF81644F0C0]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__SinTaylorSeriesFourIterations|84_4(Double)
       vmovaps   xmm14,xmm0
       jmp       near ptr M00_L49
M00_L58:
       vmovss    xmm0,dword ptr [7FF816522790]
       jmp       near ptr M00_L51
M00_L59:
       mov       edi,1
       vxorps    xmm0,xmm0,[7FF8165226B0]
       jmp       near ptr M00_L55
M00_L60:
       vmovss    xmm2,dword ptr [7FF816522764]
       vmovaps   xmm15,xmm2
       test      edi,edi
       jne       short M00_L61
       vmovss    xmm14,dword ptr [7FF816522764]
       jmp       short M00_L62
M00_L61:
       vmovss    xmm14,dword ptr [7FF8165227C4]
M00_L62:
       jmp       near ptr M00_L53
M00_L63:
       vmovss    xmm0,dword ptr [7FF816522764]
       vmovaps   xmm1,xmm14
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       call      qword ptr [7FF81644E988]; Silk.NET.Maths.Scalar.Sin[[System.Single, System.Private.CoreLib]](Single)
       vmovaps   xmm1,xmm15
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovss    xmm1,dword ptr [7FF8165227C8]
       call      qword ptr [7FF81644E838]; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmovaps   xmm14,xmm0
       jmp       near ptr M00_L52
; Total bytes of code 3164

; Silk.NET.Maths.Scalar.Multiply[[System.Single, System.Private.CoreLib]](Single, Single)
       vmulss    xmm0,xmm0,xmm1
       ret
; Total bytes of code 5

; Silk.NET.Maths.Scalar.Add[[System.Single, System.Private.CoreLib]](Single, Single)
       vaddss    xmm0,xmm0,xmm1
       ret
; Total bytes of code 5

; Silk.NET.Maths.Scalar.Sin[[System.Single, System.Private.CoreLib]](Single)
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       xor       eax,eax
       mov       [rsp+28],rax
       vmovaps   xmm1,xmm0
       vmovd     edx,xmm1
       and       edx,7FFFFFFF
       cmp       edx,7F800000
       jge       near ptr M03_L17
       vandps    xmm2,xmm1,[7FF815D94010]
       vcvtss2sd xmm2,xmm2,xmm2
       vmovsd    xmm3,qword ptr [7FF815D94020]
       vucomisd  xmm3,xmm2
       jb        near ptr M03_L02
       vucomisd  xmm2,qword ptr [7FF815D94028]
       jb        short M03_L00
       vcvtss2sd xmm2,xmm2,xmm0
       vmulsd    xmm0,xmm2,xmm2
       vmulsd    xmm1,xmm0,xmm2
       vmulsd    xmm3,xmm0,xmm0
       vmulsd    xmm4,xmm0,qword ptr [7FF815D94030]
       vaddsd    xmm4,xmm4,qword ptr [7FF815D94038]
       vmulsd    xmm3,xmm3,xmm4
       vmulsd    xmm0,xmm0,qword ptr [7FF815D94040]
       vaddsd    xmm0,xmm0,qword ptr [7FF815D94048]
       vaddsd    xmm0,xmm3,xmm0
       vmulsd    xmm0,xmm1,xmm0
       vaddsd    xmm6,xmm2,xmm0
       jmp       near ptr M03_L14
M03_L00:
       vucomisd  xmm2,qword ptr [7FF815D94050]
       jb        short M03_L01
       vcvtss2sd xmm0,xmm0,xmm0
       vmulsd    xmm2,xmm0,xmm0
       vmulsd    xmm1,xmm2,xmm0
       vmulsd    xmm1,xmm1,qword ptr [7FF815D94048]
       vaddsd    xmm6,xmm1,xmm0
       jmp       near ptr M03_L14
M03_L01:
       vcvtss2sd xmm6,xmm6,xmm0
       jmp       near ptr M03_L14
M03_L02:
       xor       ebx,ebx
       vmovd     edx,xmm1
       test      edx,edx
       jge       short M03_L03
       vxorps    xmm1,xmm0,[7FF815D94060]
       mov       ebx,1
M03_L03:
       vcvtss2sd xmm0,xmm0,xmm1
       vmovsd    xmm1,qword ptr [7FF815D94070]
       vucomisd  xmm1,xmm0
       jbe       near ptr M03_L12
       vmulsd    xmm1,xmm0,qword ptr [7FF815D94078]
       vaddsd    xmm1,xmm1,qword ptr [7FF815D94080]
       vcmpordsd xmm3,xmm1,xmm1
       vandpd    xmm3,xmm3,xmm1
       mov       edx,7FFFFFFF
       vcvttsd2si eax,xmm3
       vucomisd  xmm1,qword ptr [7FF815D94088]
       cmovb     edx,eax
       mov       [rsp+28],edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rsp+28]
       vmulsd    xmm3,xmm1,qword ptr [7FF815D94090]
       vsubsd    xmm6,xmm0,xmm3
       vmulsd    xmm0,xmm1,qword ptr [7FF815D94098]
       vsubsd    xmm0,xmm6,xmm0
       vmovq     rdx,xmm0
       add       rdx,rdx
       sar       rdx,35
       vmovq     rax,xmm2
       sar       rax,34
       sub       rax,rdx
       cmp       rax,0F
       jle       short M03_L04
       vmovaps   xmm0,xmm6
       vmulsd    xmm2,xmm1,qword ptr [7FF815D940A0]
       vsubsd    xmm6,xmm0,xmm2
       vsubsd    xmm0,xmm0,xmm6
       vsubsd    xmm0,xmm0,xmm2
       vmulsd    xmm1,xmm1,qword ptr [7FF815D940A8]
       vsubsd    xmm0,xmm1,xmm0
       vsubsd    xmm0,xmm6,xmm0
M03_L04:
       cmp       rdx,3F2
       jl        near ptr M03_L07
       test      byte ptr [rsp+28],1
       je        short M03_L06
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm0,qword ptr [7FF815D940B0]
       vaddsd    xmm2,xmm2,qword ptr [7FF815D940B8]
       vmulsd    xmm2,xmm1,xmm2
       vmulsd    xmm3,xmm0,qword ptr [7FF815D940C0]
       vaddsd    xmm3,xmm3,qword ptr [7FF815D940C8]
       vaddsd    xmm2,xmm2,xmm3
       vmulsd    xmm1,xmm1,xmm2
       vmulsd    xmm0,xmm0,qword ptr [7FF815D940D0]
       vaddsd    xmm0,xmm0,qword ptr [7FF815D940D8]
       vaddsd    xmm6,xmm1,xmm0
M03_L05:
       jmp       near ptr M03_L13
M03_L06:
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm1,xmm0
       vmulsd    xmm3,xmm1,xmm1
       vmulsd    xmm4,xmm1,qword ptr [7FF815D94030]
       vaddsd    xmm4,xmm4,qword ptr [7FF815D94038]
       vmulsd    xmm3,xmm3,xmm4
       vmulsd    xmm1,xmm1,qword ptr [7FF815D94040]
       vaddsd    xmm1,xmm1,qword ptr [7FF815D94048]
       vaddsd    xmm1,xmm3,xmm1
       vmulsd    xmm1,xmm2,xmm1
       vaddsd    xmm6,xmm0,xmm1
       jmp       short M03_L05
M03_L07:
       cmp       rdx,3DE
       jle       short M03_L10
       test      byte ptr [rsp+28],1
       je        short M03_L09
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm0,xmm0,qword ptr [7FF815D940C8]
       vaddsd    xmm6,xmm0,qword ptr [7FF815D940D8]
M03_L08:
       jmp       near ptr M03_L13
M03_L09:
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm1,xmm1,xmm0
       vmulsd    xmm1,xmm1,qword ptr [7FF815D94048]
       vaddsd    xmm6,xmm1,xmm0
       jmp       short M03_L08
M03_L10:
       test      byte ptr [rsp+28],1
       jne       short M03_L11
       vmovaps   xmm6,xmm0
       jmp       short M03_L13
M03_L11:
       vmovsd    xmm6,qword ptr [7FF815D940D8]
       jmp       short M03_L13
M03_L12:
       lea       rdx,[rsp+28]
       call      qword ptr [7FF81644EF58]; Precode of Silk.NET.Maths.Scalar.<Sin_Ported>g__ReduceForLargeInput|84_2(Double, Int32 ByRef)
       test      byte ptr [rsp+28],1
       je        near ptr M03_L16
       vmulsd    xmm0,xmm0,xmm0
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm0,qword ptr [7FF815D940B0]
       vaddsd    xmm2,xmm2,qword ptr [7FF815D940B8]
       vmulsd    xmm2,xmm1,xmm2
       vmulsd    xmm3,xmm0,qword ptr [7FF815D940C0]
       vaddsd    xmm3,xmm3,qword ptr [7FF815D940C8]
       vaddsd    xmm2,xmm2,xmm3
       vmulsd    xmm1,xmm1,xmm2
       vmulsd    xmm0,xmm0,qword ptr [7FF815D940D0]
       vaddsd    xmm0,xmm0,qword ptr [7FF815D940D8]
       vaddsd    xmm6,xmm1,xmm0
M03_L13:
       mov       eax,[rsp+28]
       sar       eax,1
       mov       [rsp+28],eax
       mov       eax,ebx
       and       eax,[rsp+28]
       mov       ecx,[rsp+28]
       not       ecx
       mov       [rsp+28],ecx
       andn      ecx,ebx,[rsp+28]
       or        eax,ecx
       test      al,1
       jne       short M03_L14
       vxorps    xmm6,xmm6,[7FF815D940E0]
M03_L14:
       vcvtsd2ss xmm0,xmm0,xmm6
M03_L15:
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
M03_L16:
       vmulsd    xmm1,xmm0,xmm0
       vmulsd    xmm2,xmm1,xmm0
       vmulsd    xmm3,xmm1,xmm1
       vmulsd    xmm4,xmm1,qword ptr [7FF815D94030]
       vaddsd    xmm4,xmm4,qword ptr [7FF815D94038]
       vmulsd    xmm3,xmm3,xmm4
       vmulsd    xmm1,xmm1,qword ptr [7FF815D94040]
       vaddsd    xmm1,xmm1,qword ptr [7FF815D94048]
       vaddsd    xmm1,xmm3,xmm1
       vmulsd    xmm1,xmm2,xmm1
       vaddsd    xmm6,xmm0,xmm1
       jmp       short M03_L13
M03_L17:
       vmovss    xmm0,dword ptr [7FF815D940F0]
       jmp       short M03_L15
; Total bytes of code 873
```
