## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error   | StdDev  | Code Size |
|-------- |---------:|--------:|--------:|----------:|
| Convert | 298.7 μs | 0.74 μs | 0.70 μs |     362 B |
| Back    | 630.6 μs | 0.91 μs | 0.85 μs |     794 B |

```assembly
; System.Numerics.Bench.StressConversionMatrix4X4`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Convert()
       mov       rax,1A807400BF0
       mov       rax,[rax]
       mov       rcx,1A807400BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx]
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2ss xmm0,xmm0,dword ptr [r10]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2ss xmm1,xmm1,dword ptr [r10+4]
       vxorps    xmm2,xmm2,xmm2
       vcvtsi2ss xmm2,xmm2,dword ptr [r10+8]
       vxorps    xmm3,xmm3,xmm3
       vcvtsi2ss xmm3,xmm3,dword ptr [r10+0C]
       lea       r9,[r10+10]
       vxorps    xmm4,xmm4,xmm4
       vcvtsi2ss xmm4,xmm4,dword ptr [r9]
       vxorps    xmm5,xmm5,xmm5
       vcvtsi2ss xmm5,xmm5,dword ptr [r9+4]
       vxorps    xmm16,xmm16,xmm16
       vcvtsi2ss xmm16,xmm16,dword ptr [r9+8]
       vxorps    xmm17,xmm17,xmm17
       vcvtsi2ss xmm17,xmm17,dword ptr [r9+0C]
       lea       r9,[r10+20]
       vxorps    xmm18,xmm18,xmm18
       vcvtsi2ss xmm18,xmm18,dword ptr [r9]
       vxorps    xmm19,xmm19,xmm19
       vcvtsi2ss xmm19,xmm19,dword ptr [r9+4]
       vxorps    xmm20,xmm20,xmm20
       vcvtsi2ss xmm20,xmm20,dword ptr [r9+8]
       vxorps    xmm21,xmm21,xmm21
       vcvtsi2ss xmm21,xmm21,dword ptr [r9+0C]
       add       r10,30
       vxorps    xmm22,xmm22,xmm22
       vcvtsi2ss xmm22,xmm22,dword ptr [r10]
       vxorps    xmm23,xmm23,xmm23
       vcvtsi2ss xmm23,xmm23,dword ptr [r10+4]
       vxorps    xmm24,xmm24,xmm24
       vcvtsi2ss xmm24,xmm24,dword ptr [r10+8]
       vxorps    xmm25,xmm25,xmm25
       vcvtsi2ss xmm25,xmm25,dword ptr [r10+0C]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       vmovss    dword ptr [r10+0C],xmm3
       vmovss    dword ptr [r10+10],xmm4
       vmovss    dword ptr [r10+14],xmm5
       vmovss    dword ptr [r10+18],xmm16
       vmovss    dword ptr [r10+1C],xmm17
       vmovss    dword ptr [r10+20],xmm18
       vmovss    dword ptr [r10+24],xmm19
       vmovss    dword ptr [r10+28],xmm20
       vmovss    dword ptr [r10+2C],xmm21
       vmovss    dword ptr [r10+30],xmm22
       vmovss    dword ptr [r10+34],xmm23
       vmovss    dword ptr [r10+38],xmm24
       vmovss    dword ptr [r10+3C],xmm25
       add       rdx,40
       dec       r8d
       jne       near ptr M00_L00
       ret
; Total bytes of code 362
```

```assembly
; System.Numerics.Bench.StressConversionMatrix4X4`2[[System.Int32, System.Private.CoreLib],[System.Single, System.Private.CoreLib]].Back()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rax,1A1D3C00BE8
       mov       rax,[rax]
       mov       [rsp+10],rax
       mov       rcx,1A1D3C00BE0
       mov       rcx,[rcx]
       mov       [rsp+8],rcx
       mov       edx,10
       mov       dword ptr [rsp+18],186A0
M00_L00:
       lea       r10,[rax+rdx]
       vmovss    xmm0,dword ptr [r10]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r9d,7FFFFFFF
       vcvttss2si r11d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     r9d,r11d
       vmovss    xmm0,dword ptr [r10+4]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r11d,7FFFFFFF
       vcvttss2si ebx,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     r11d,ebx
       vmovss    xmm0,dword ptr [r10+8]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       ebx,7FFFFFFF
       vcvttss2si esi,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     ebx,esi
       vmovss    xmm0,dword ptr [r10+0C]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       esi,7FFFFFFF
       vcvttss2si edi,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     esi,edi
       mov       [rsp+24],esi
       lea       rdi,[r10+10]
       vmovss    xmm0,dword ptr [rdi]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       ebp,7FFFFFFF
       vcvttss2si r14d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     ebp,r14d
       vmovss    xmm0,dword ptr [rdi+4]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r14d,7FFFFFFF
       vcvttss2si r15d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     r14d,r15d
       vmovss    xmm0,dword ptr [rdi+8]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r15d,7FFFFFFF
       vcvttss2si r13d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     r15d,r13d
       vmovss    xmm0,dword ptr [rdi+0C]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       edi,7FFFFFFF
       vcvttss2si r13d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     edi,r13d
       mov       [rsp+20],edi
       lea       r13,[r10+20]
       vmovss    xmm0,dword ptr [r13]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r12d,7FFFFFFF
       vcvttss2si eax,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     r12d,eax
       vmovss    xmm0,dword ptr [r13+4]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       eax,7FFFFFFF
       vcvttss2si ecx,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     eax,ecx
       vmovss    xmm0,dword ptr [r13+8]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       ecx,7FFFFFFF
       vcvttss2si edi,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     ecx,edi
       vmovss    xmm0,dword ptr [r13+0C]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       edi,7FFFFFFF
       vcvttss2si r13d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     edi,r13d
       mov       [rsp+1C],edi
       add       r10,30
       vmovss    xmm0,dword ptr [r10]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r13d,7FFFFFFF
       vcvttss2si edi,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     r13d,edi
       vmovss    xmm0,dword ptr [r10+4]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       edi,7FFFFFFF
       vcvttss2si esi,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     edi,esi
       vmovss    xmm0,dword ptr [r10+8]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       esi,7FFFFFFF
       vcvttss2si r8d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     esi,r8d
       vmovss    xmm0,dword ptr [r10+0C]
       vcmpordss xmm1,xmm0,xmm0
       vandps    xmm1,xmm1,xmm0
       mov       r8d,7FFFFFFF
       vcvttss2si r10d,xmm1
       vucomiss  xmm0,dword ptr [7FFDDA91EADC]
       cmovb     r8d,r10d
       mov       r10,rdx
       add       r10,[rsp+8]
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
