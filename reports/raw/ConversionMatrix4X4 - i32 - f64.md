## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error   | StdDev  | Code Size |
|-------- |---------:|--------:|--------:|----------:|
| Convert | 304.6 μs | 0.64 μs | 0.60 μs |     361 B |
| Back    | 628.8 μs | 0.88 μs | 0.82 μs |     794 B |

```assembly
; System.Numerics.Bench.StressConversionMatrix4X4`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,1BDEB400BE0
       mov       rax,[rax]
       mov       rcx,1BDEB400BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,dword ptr [r10]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [r10+4]
       vxorps    xmm2,xmm2,xmm2
       vcvtsi2sd xmm2,xmm2,dword ptr [r10+8]
       vxorps    xmm3,xmm3,xmm3
       vcvtsi2sd xmm3,xmm3,dword ptr [r10+0C]
       lea       r9,[r10+10]
       vxorps    xmm4,xmm4,xmm4
       vcvtsi2sd xmm4,xmm4,dword ptr [r9]
       vxorps    xmm5,xmm5,xmm5
       vcvtsi2sd xmm5,xmm5,dword ptr [r9+4]
       vxorps    xmm16,xmm16,xmm16
       vcvtsi2sd xmm16,xmm16,dword ptr [r9+8]
       vxorps    xmm17,xmm17,xmm17
       vcvtsi2sd xmm17,xmm17,dword ptr [r9+0C]
       lea       r9,[r10+20]
       vxorps    xmm18,xmm18,xmm18
       vcvtsi2sd xmm18,xmm18,dword ptr [r9]
       vxorps    xmm19,xmm19,xmm19
       vcvtsi2sd xmm19,xmm19,dword ptr [r9+4]
       vxorps    xmm20,xmm20,xmm20
       vcvtsi2sd xmm20,xmm20,dword ptr [r9+8]
       vxorps    xmm21,xmm21,xmm21
       vcvtsi2sd xmm21,xmm21,dword ptr [r9+0C]
       add       r10,30
       vxorps    xmm22,xmm22,xmm22
       vcvtsi2sd xmm22,xmm22,dword ptr [r10]
       vxorps    xmm23,xmm23,xmm23
       vcvtsi2sd xmm23,xmm23,dword ptr [r10+4]
       vxorps    xmm24,xmm24,xmm24
       vcvtsi2sd xmm24,xmm24,dword ptr [r10+8]
       vxorps    xmm25,xmm25,xmm25
       vcvtsi2sd xmm25,xmm25,dword ptr [r10+0C]
       lea       r10,[rcx+rdx*2+10]
       vmovsd    qword ptr [r10],xmm0
       vmovsd    qword ptr [r10+8],xmm1
       vmovsd    qword ptr [r10+10],xmm2
       vmovsd    qword ptr [r10+18],xmm3
       vmovsd    qword ptr [r10+20],xmm4
       vmovsd    qword ptr [r10+28],xmm5
       vmovsd    qword ptr [r10+30],xmm16
       vmovsd    qword ptr [r10+38],xmm17
       vmovsd    qword ptr [r10+40],xmm18
       vmovsd    qword ptr [r10+48],xmm19
       vmovsd    qword ptr [r10+50],xmm20
       vmovsd    qword ptr [r10+58],xmm21
       vmovsd    qword ptr [r10+60],xmm22
       vmovsd    qword ptr [r10+68],xmm23
       vmovsd    qword ptr [r10+70],xmm24
       vmovsd    qword ptr [r10+78],xmm25
       add       rdx,40
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 361
```

```assembly
; System.Numerics.Bench.StressConversionMatrix4X4`2[[System.Int32, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rax,2292B800BF8
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,2292B800BF0
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       xor       edx,edx
       mov       dword ptr [rsp+18],186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vmovsd    xmm0,qword ptr [r10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r9d,7FFFFFFF
       vcvttsd2si r11d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     r9d,r11d
       vmovsd    xmm0,qword ptr [r10+8]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r11d,7FFFFFFF
       vcvttsd2si ebx,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     r11d,ebx
       vmovsd    xmm0,qword ptr [r10+10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       ebx,7FFFFFFF
       vcvttsd2si esi,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     ebx,esi
       vmovsd    xmm0,qword ptr [r10+18]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       esi,7FFFFFFF
       vcvttsd2si edi,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     esi,edi
       mov       [rsp+24],esi
       lea       rdi,[r10+20]
       vmovsd    xmm0,qword ptr [rdi]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       ebp,7FFFFFFF
       vcvttsd2si r14d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     ebp,r14d
       vmovsd    xmm0,qword ptr [rdi+8]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r14d,7FFFFFFF
       vcvttsd2si r15d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     r14d,r15d
       vmovsd    xmm0,qword ptr [rdi+10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r15d,7FFFFFFF
       vcvttsd2si r13d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     r15d,r13d
       vmovsd    xmm0,qword ptr [rdi+18]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       edi,7FFFFFFF
       vcvttsd2si r13d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     edi,r13d
       mov       [rsp+20],edi
       lea       r13,[r10+40]
       vmovsd    xmm0,qword ptr [r13]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r12d,7FFFFFFF
       vcvttsd2si eax,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     r12d,eax
       vmovsd    xmm0,qword ptr [r13+8]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       eax,7FFFFFFF
       vcvttsd2si ecx,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     eax,ecx
       vmovsd    xmm0,qword ptr [r13+10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       ecx,7FFFFFFF
       vcvttsd2si edi,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     ecx,edi
       vmovsd    xmm0,qword ptr [r13+18]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       edi,7FFFFFFF
       vcvttsd2si r13d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     edi,r13d
       mov       [rsp+1C],edi
       add       r10,60
       vmovsd    xmm0,qword ptr [r10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r13d,7FFFFFFF
       vcvttsd2si edi,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     r13d,edi
       vmovsd    xmm0,qword ptr [r10+8]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       edi,7FFFFFFF
       vcvttsd2si esi,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     edi,esi
       vmovsd    xmm0,qword ptr [r10+10]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       esi,7FFFFFFF
       vcvttsd2si r8d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     esi,r8d
       vmovsd    xmm0,qword ptr [r10+18]
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       r8d,7FFFFFFF
       vcvttsd2si r10d,xmm1
       vucomisd  xmm0,qword ptr [7FFDDA93E520]
       cmovb     r8d,r10d
       mov       r10,[rsp+8]
       lea       r10,[r10+rdx+10]
       mov       [r10],r9d
       mov       [r10+4],r11d
       mov       [r10+8],ebx
       mov       r9d,[rsp+24]
       mov       [r10+0C],r9d
       mov       [r10+10],ebp
       mov       [r10+14],r14d
       mov       [r10+18],r15d
       mov       r9d,[rsp+20]
       mov       [r10+1C],r9d
       mov       [r10+20],r12d
       mov       [r10+24],eax
       mov       [r10+28],ecx
       mov       eax,[rsp+1C]
       mov       [r10+2C],eax
       mov       [r10+30],r13d
       mov       [r10+34],edi
       mov       [r10+38],esi
       mov       [r10+3C],r8d
       add       rdx,40
       mov       r8d,[rsp+18]
       dec       r8d
       mov       [rsp+18],r8d
       mov       rax,[rsp+10]
       jne       near ptr M00_L00
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
; Total bytes of code 794
```
