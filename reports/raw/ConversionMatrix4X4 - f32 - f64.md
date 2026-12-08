## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261127.698, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method  | Mean     | Error   | StdDev  | Code Size |
|-------- |---------:|--------:|--------:|----------:|
| Convert | 301.5 μs | 6.55 μs | 7.79 μs |     277 B |
| Back    | 308.4 μs | 6.06 μs | 5.37 μs |     277 B |

```assembly
; System.Numerics.Bench.StressConversionMatrix4X4`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Convert()
       mov       rax,26372800BE0
       mov       rax,[rax]
       mov       rcx,26372800BE8
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx+10]
       vcvtss2sd xmm0,xmm0,dword ptr [r10]
       vcvtss2sd xmm1,xmm1,dword ptr [r10+4]
       vcvtss2sd xmm2,xmm2,dword ptr [r10+8]
       vcvtss2sd xmm3,xmm3,dword ptr [r10+0C]
       lea       r9,[r10+10]
       vcvtss2sd xmm4,xmm4,dword ptr [r9]
       vcvtss2sd xmm5,xmm5,dword ptr [r9+4]
       vcvtss2sd xmm16,xmm16,dword ptr [r9+8]
       vcvtss2sd xmm17,xmm17,dword ptr [r9+0C]
       lea       r9,[r10+20]
       vcvtss2sd xmm18,xmm18,dword ptr [r9]
       vcvtss2sd xmm19,xmm19,dword ptr [r9+4]
       vcvtss2sd xmm20,xmm20,dword ptr [r9+8]
       vcvtss2sd xmm21,xmm21,dword ptr [r9+0C]
       add       r10,30
       vcvtss2sd xmm22,xmm22,dword ptr [r10]
       vcvtss2sd xmm23,xmm23,dword ptr [r10+4]
       vcvtss2sd xmm24,xmm24,dword ptr [r10+8]
       vcvtss2sd xmm25,xmm25,dword ptr [r10+0C]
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
; Total bytes of code 277
```

```assembly
; System.Numerics.Bench.StressConversionMatrix4X4`2[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].Back()
       mov       rax,1AAE1C00BE8
       mov       rax,[rax]
       mov       rcx,1AAE1C00BE0
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       lea       r10,[rax+rdx*2+10]
       vcvtsd2ss xmm0,xmm0,qword ptr [r10]
       vcvtsd2ss xmm1,xmm1,qword ptr [r10+8]
       vcvtsd2ss xmm2,xmm2,qword ptr [r10+10]
       vcvtsd2ss xmm3,xmm3,qword ptr [r10+18]
       lea       r9,[r10+20]
       vcvtsd2ss xmm4,xmm4,qword ptr [r9]
       vcvtsd2ss xmm5,xmm5,qword ptr [r9+8]
       vcvtsd2ss xmm16,xmm16,qword ptr [r9+10]
       vcvtsd2ss xmm17,xmm17,qword ptr [r9+18]
       lea       r9,[r10+40]
       vcvtsd2ss xmm18,xmm18,qword ptr [r9]
       vcvtsd2ss xmm19,xmm19,qword ptr [r9+8]
       vcvtsd2ss xmm20,xmm20,qword ptr [r9+10]
       vcvtsd2ss xmm21,xmm21,qword ptr [r9+18]
       add       r10,60
       vcvtsd2ss xmm22,xmm22,qword ptr [r10]
       vcvtsd2ss xmm23,xmm23,qword ptr [r10+8]
       vcvtsd2ss xmm24,xmm24,qword ptr [r10+10]
       vcvtsd2ss xmm25,xmm25,qword ptr [r10+18]
       lea       r10,[rcx+rdx+10]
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
; Total bytes of code 277
```
