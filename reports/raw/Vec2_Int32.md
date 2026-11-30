## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

| Method          | Mean      | Error    | StdDev   | Code Size |
|---------------- |----------:|---------:|---------:|----------:|
| Add             |  26.23 μs | 0.154 μs | 0.129 μs |      73 B |
| Subtract        |  26.19 μs | 0.154 μs | 0.129 μs |      73 B |
| Multiply        |  26.18 μs | 0.061 μs | 0.051 μs |      74 B |
| Divide          | 223.50 μs | 0.283 μs | 0.251 μs |      94 B |
| Sum             |  35.19 μs | 0.066 μs | 0.059 μs |      78 B |
| Dot             |  77.19 μs | 0.091 μs | 0.076 μs |      87 B |
| LengthSquared   |  75.38 μs | 0.239 μs | 0.212 μs |      75 B |
| DistanceSquared |  95.25 μs | 0.253 μs | 0.224 μs |     109 B |

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Add()
       xor       eax,eax
       mov       rcx,29F76000BF0
       mov       rcx,[rcx]
       mov       rdx,29F76000BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpaddd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Subtract()
       xor       eax,eax
       mov       rcx,1C8D7400BF0
       mov       rcx,[rcx]
       mov       rdx,1C8D7400BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpsubd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 73
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Multiply()
       xor       eax,eax
       mov       rcx,1C25E400BF0
       mov       rcx,[rcx]
       mov       rdx,1C25E400BF8
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       vmovsd    xmm0,qword ptr [rcx+r8*8+10]
       inc       eax
       mov       r10d,eax
       vmovsd    xmm1,qword ptr [rcx+r10*8+10]
       vpmulld   xmm0,xmm1,xmm0
       vmovsd    qword ptr [rdx+r8*8+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 74
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Divide()
       push      rsi
       push      rbx
       xor       ecx,ecx
       mov       rax,1A502401560
       mov       r8,[rax]
       mov       rax,1A502401568
       mov       r10,[rax]
       xchg      ax,ax
M00_L00:
       mov       r9d,ecx
       lea       rax,[r8+r9*8+10]
       mov       edx,[rax]
       mov       r11d,[rax+4]
       inc       ecx
       mov       eax,ecx
       lea       rax,[r8+rax*8+10]
       mov       ebx,[rax]
       mov       esi,[rax+4]
       mov       eax,edx
       cdq
       idiv      ebx
       mov       ebx,eax
       mov       eax,r11d
       cdq
       idiv      esi
       lea       rdx,[r10+r9*8+10]
       mov       [rdx],ebx
       mov       [rdx+4],eax
       cmp       ecx,1869F
       jl        short M00_L00
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 94
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Sum()
       mov       rax,16371800BF0
       mov       rax,[rax]
       mov       rcx,16371800C10
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx*2+10]
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     r10d,xmm0
       mov       [rcx+rdx+10],r10d
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 78
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,1D16CC00BF0
       mov       rcx,[rcx]
       mov       rdx,1D16CC00C10
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       inc       eax
       mov       r9d,eax
       vmovsd    xmm0,qword ptr [rcx+r9*8+10]
       vmovsd    xmm1,qword ptr [r10]
       vpmulld   xmm0,xmm0,xmm1
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 87
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].LengthSquared()
       mov       rax,171FF800BF0
       mov       rax,[rax]
       mov       rcx,171FF800C10
       mov       rcx,[rcx]
       xor       edx,edx
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx*2+10]
       vmovaps   xmm1,xmm0
       vpmulld   xmm0,xmm0,xmm1
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rcx+rdx+10],xmm0
       add       rdx,4
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 75
```

```assembly
; System.Numerics.Bench.BaseStressVec2`1[[System.Int32, System.Private.CoreLib]].DistanceSquared()
       push      rax
       xor       eax,eax
       mov       rcx,1FF3DC00BF0
       mov       rcx,[rcx]
       mov       rdx,1FF3DC00C10
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[rcx+r8*8+10]
       inc       eax
       mov       r9d,eax
       vmovsd    xmm0,qword ptr [rcx+r9*8+10]
       vmovsd    xmm1,qword ptr [r10]
       vpsubd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rsp],xmm0
       vmovsd    xmm0,qword ptr [rsp]
       vmovaps   xmm1,xmm0
       vpmulld   xmm0,xmm0,xmm1
       vphaddd   xmm0,xmm0,xmm0
       vphaddd   xmm0,xmm0,xmm0
       vmovd     dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       add       rsp,8
       ret
; Total bytes of code 109
```
