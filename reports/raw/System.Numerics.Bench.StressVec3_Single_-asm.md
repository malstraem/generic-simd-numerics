## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Root()
       sub       rsp,18
       mov       rax,21D96000BF0
       mov       rax,[rax]
       mov       rcx,21D96000BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vinsertps xmm0,xmm0,dword ptr [rax+rdx+8],28
       vsqrtps   xmm0,xmm0
       vmovaps   [rsp],xmm0
       vmovss    xmm0,dword ptr [rsp]
       vmovss    xmm1,dword ptr [rsp+4]
       vmovss    xmm2,dword ptr [rsp+8]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm0
       vmovss    dword ptr [r10+4],xmm1
       vmovss    dword ptr [r10+8],xmm2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       add       rsp,18
       ret
; Total bytes of code 115
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Length()
       xor       eax,eax
       mov       rcx,13F75400BF0
       mov       rcx,[rcx]
       mov       rdx,13F75400C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 99
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Distance()
       xor       eax,eax
       mov       rcx,26D96000BE0
       mov       rcx,[rcx]
       mov       rdx,26D96000C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       inc       eax
       mov       r10d,eax
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rcx+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rcx+r10*4+18],28
       vsubps    xmm0,xmm0,xmm1
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vsqrtss   xmm0,xmm0,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 129
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Normalize()
       mov       rax,1A584C00BE0
       mov       rax,[rax]
       mov       rcx,1A584C00BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rax+rdx]
       vinsertps xmm0,xmm0,dword ptr [rax+rdx+8],28
       vmovaps   xmm1,xmm0
       vmulps    xmm1,xmm0,xmm1
       vpermilps xmm2,xmm1,0B1
       vaddps    xmm1,xmm2,xmm1
       vpermilps xmm2,xmm1,4E
       vaddps    xmm1,xmm2,xmm1
       vsqrtps   xmm1,xmm1
       vdivps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+rdx],xmm0
       vextractps dword ptr [rcx+rdx+8],xmm0,2
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       ret
; Total bytes of code 109
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Sin()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       mov       rdx,20671800BF0
       mov       rbx,[rdx]
       mov       rdx,20671800BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vinsertps xmm0,xmm0,dword ptr [rbx+rdi+8],28
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FF8F00CEAA8]; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovups   xmm0,[rsp+40]
       vmovaps   [rsp+30],xmm0
       vmovss    xmm0,dword ptr [rsp+30]
       vmovss    xmm1,dword ptr [rsp+34]
       vmovss    xmm2,dword ptr [rsp+38]
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       vmovss    dword ptr [rax+8],xmm2
       add       rdi,0C
       dec       ebp
       jne       short M00_L00
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 144
```
```assembly
; System.Runtime.Intrinsics.VectorMath.SinSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       vmovaps   [rsp+30],xmm7
       vmovaps   [rsp+20],xmm8
       mov       rbx,rcx
       vmovups   xmm6,[rdx]
       vandps    xmm7,xmm6,dword bcst [7FF8F019B018]
       vbroadcastss xmm0,dword ptr [7FF8F019B01C]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FF8F019B020]
       vpcmpgtd  xmm0,xmm0,xmm7
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vandpd    ymm1,ymm0,qword bcst [7FF8F019B028]
       vbroadcastsd ymm2,qword ptr [7FF8F019B030]
       vmovaps   ymm3,ymm2
       vfmadd231pd ymm3,ymm1,qword bcst [7FF8F019B038]
       vsubpd    ymm2,ymm3,ymm2
       vfmadd231pd ymm1,ymm2,qword bcst [7FF8F019B040]
       vmulpd    ymm4,ymm2,qword bcst [7FF8F019B048]
       vsubpd    ymm5,ymm1,ymm4
       vsubpd    ymm1,ymm1,ymm5
       vsubpd    ymm4,ymm1,ymm4
       vbroadcastsd ymm1,qword ptr [7FF8F019B050]
       vxorpd    ymm4,ymm4,ymm1
       vfmadd231pd ymm4,ymm2,qword bcst [7FF8F019B058]
       vsubpd    ymm5,ymm5,ymm4
       vmulpd    ymm2,ymm5,ymm5
       vmovaps   ymm4,ymm2
       vbroadcastsd ymm16,qword ptr [7FF8F019B060]
       vfmadd213pd ymm16,ymm4,qword bcst [7FF8F019B068]
       vmulpd    ymm17,ymm4,ymm4
       vbroadcastsd ymm18,qword ptr [7FF8F019B070]
       vfmadd213pd ymm18,ymm4,qword bcst [7FF8F019B078]
       vfmadd231pd ymm18,ymm17,ymm16
       vmulpd    ymm4,ymm5,ymm4
       vfmadd231pd ymm5,ymm4,ymm18
       vmovaps   ymm4,ymm17
       vbroadcastsd ymm16,qword ptr [7FF8F019B080]
       vfmadd213pd ymm16,ymm2,qword bcst [7FF8F019B088]
       vbroadcastsd ymm18,qword ptr [7FF8F019B090]
       vfmadd213pd ymm18,ymm2,qword bcst [7FF8F019B098]
       vfmadd213pd ymm16,ymm17,ymm18
       vbroadcastsd ymm17,qword ptr [7FF8F019B0A0]
       vfmadd213pd ymm2,ymm17,qword bcst [7FF8F019B0A8]
       vfmadd213pd ymm4,ymm16,ymm2
       vbroadcastsd ymm2,qword ptr [7FF8F019B0B0]
       vpandd    ymm16,ymm2,ymm3
       vxorps    ymm17,ymm17,ymm17
       vpcmpeqq  k1,ymm17,ymm16
       vpblendmq ymm4{k1},ymm4,ymm5
       vpsrlq    ymm0,ymm0,3F
       vpsrlq    ymm3,ymm3,1
       vpternlogq ymm5,ymm3,ymm0,11
       vpternlogq ymm5,ymm3,ymm0,0F8
       vpand     ymm0,ymm5,ymm2
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm0
       vxorpd    ymm4{k1},ymm1,ymm4
       vcvtpd2ps xmm8,ymm4
M01_L00:
       vpcmpgtd  k1,xmm7,[7FF8F019B0C0]
       vpblendmd xmm0{k1},xmm6,xmm8
       vmovups   [rbx],xmm0
M01_L01:
       mov       rax,rbx
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       vmovaps   xmm7,[rsp+30]
       vmovaps   xmm8,[rsp+20]
       add       rsp,50
       pop       rbx
       ret
M01_L02:
       vpcmpgtd  xmm0,xmm7,[7FF8F019B0D0]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmm6
       vmulpd    ymm1,ymm0,ymm0
       vbroadcastsd ymm2,qword ptr [7FF8F019B0E0]
       vfmadd213pd ymm2,ymm1,qword bcst [7FF8F019B0E8]
       vmulpd    ymm3,ymm1,ymm1
       vbroadcastsd ymm4,qword ptr [7FF8F019B0F0]
       vfmadd213pd ymm4,ymm1,qword bcst [7FF8F019B0F8]
       vfmadd213pd ymm2,ymm3,ymm4
       vmulpd    ymm1,ymm0,ymm1
       vfmadd213pd ymm1,ymm2,ymm0
       vcvtpd2ps xmm8,ymm1
       jmp       near ptr M01_L00
M01_L03:
       vmulps    xmm0,xmm6,xmm6
       vmulps    xmm8,xmm0,xmm6
       vfmadd132ps xmm8,xmm6,dword bcst [7FF8F019B100]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FF8F017C270]; Precode of System.Runtime.Intrinsics.VectorMath.<SinSingle>g__ScalarFallback|35_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 600
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.StressVec3`1[[System.Single, System.Private.CoreLib]].Cos()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       mov       rdx,16B62400BF0
       mov       rbx,[rdx]
       mov       rdx,16B62400BF8
       mov       rsi,[rdx]
       mov       edi,10
       mov       ebp,186A0
M00_L00:
       vmovsd    xmm0,qword ptr [rbx+rdi]
       vinsertps xmm0,xmm0,dword ptr [rbx+rdi+8],28
       vmovaps   [rsp+20],xmm0
       lea       rdx,[rsp+20]
       lea       rcx,[rsp+40]
       call      qword ptr [7FF8F00BEDD8]; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       vmovups   xmm0,[rsp+40]
       vmovaps   [rsp+30],xmm0
       vmovss    xmm0,dword ptr [rsp+30]
       vmovss    xmm1,dword ptr [rsp+34]
       vmovss    xmm2,dword ptr [rsp+38]
       lea       rax,[rsi+rdi]
       vmovss    dword ptr [rax],xmm0
       vmovss    dword ptr [rax+4],xmm1
       vmovss    dword ptr [rax+8],xmm2
       add       rdi,0C
       dec       ebp
       jne       short M00_L00
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 144
```
```assembly
; System.Runtime.Intrinsics.VectorMath.CosSingle[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rbx,rcx
       vmovups   xmm0,[rdx]
       vandps    xmm6,xmm0,dword bcst [7FF8F018A198]
       vbroadcastss xmm0,dword ptr [7FF8F018A19C]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jb        near ptr M01_L02
       vbroadcastss xmm0,dword ptr [7FF8F018A1A0]
       vpcmpgtd  xmm0,xmm0,xmm6
       vpcmpeqd  xmm1,xmm1,xmm1
       vptest    xmm0,xmm1
       jae       near ptr M01_L04
       vcvtps2pd ymm0,xmm6
       vbroadcastsd ymm1,qword ptr [7FF8F018A1A8]
       vmovaps   ymm2,ymm1
       vfmadd231pd ymm2,ymm0,qword bcst [7FF8F018A1B0]
       vsubpd    ymm1,ymm2,ymm1
       vfmadd231pd ymm0,ymm1,qword bcst [7FF8F018A1B8]
       vmulpd    ymm3,ymm1,qword bcst [7FF8F018A1C0]
       vsubpd    ymm4,ymm0,ymm3
       vsubpd    ymm0,ymm0,ymm4
       vsubpd    ymm3,ymm0,ymm3
       vbroadcastsd ymm0,qword ptr [7FF8F018A1C8]
       vxorpd    ymm3,ymm3,ymm0
       vfmadd231pd ymm3,ymm1,qword bcst [7FF8F018A1D0]
       vsubpd    ymm4,ymm4,ymm3
       vmulpd    ymm1,ymm4,ymm4
       vmovaps   ymm3,ymm1
       vbroadcastsd ymm5,qword ptr [7FF8F018A1D8]
       vfmadd213pd ymm5,ymm3,qword bcst [7FF8F018A1E0]
       vmulpd    ymm16,ymm3,ymm3
       vbroadcastsd ymm17,qword ptr [7FF8F018A1E8]
       vfmadd213pd ymm17,ymm3,qword bcst [7FF8F018A1F0]
       vfmadd231pd ymm17,ymm16,ymm5
       vmulpd    ymm3,ymm4,ymm3
       vfmadd231pd ymm4,ymm3,ymm17
       vmovaps   ymm3,ymm16
       vbroadcastsd ymm5,qword ptr [7FF8F018A1F8]
       vfmadd213pd ymm5,ymm1,qword bcst [7FF8F018A200]
       vbroadcastsd ymm17,qword ptr [7FF8F018A208]
       vfmadd213pd ymm17,ymm1,qword bcst [7FF8F018A210]
       vfmadd213pd ymm5,ymm16,ymm17
       vbroadcastsd ymm16,qword ptr [7FF8F018A218]
       vfmadd213pd ymm1,ymm16,qword bcst [7FF8F018A220]
       vfmadd213pd ymm3,ymm5,ymm1
       vbroadcastsd ymm1,qword ptr [7FF8F018A228]
       vpand     ymm5,ymm1,ymm2
       vxorps    ymm16,ymm16,ymm16
       vpcmpeqq  k1,ymm16,ymm5
       vpblendmq ymm3{k1},ymm4,ymm3
       vpaddq    ymm1,ymm1,ymm2
       vpandq    ymm1,ymm1,qword bcst [7FF8F018A230]
       vxorps    ymm2,ymm2,ymm2
       vpcmpeqq  k1,ymm2,ymm1
       vxorpd    ymm0,ymm0,ymm3
       vpblendmq ymm0{k1},ymm0,ymm3
       vcvtpd2ps xmm7,ymm0
M01_L00:
       vpcmpgtd  k1,xmm6,[7FF8F018A240]
       vbroadcastss xmm0,dword ptr [7FF8F018A250]
       vpblendmd xmm0{k1},xmm0,xmm7
       vmovups   [rbx],xmm0
M01_L01:
       mov       rax,rbx
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,40
       pop       rbx
       ret
M01_L02:
       vpcmpgtd  xmm0,xmm6,[7FF8F018A260]
       vptest    xmm0,xmm0
       je        short M01_L03
       vcvtps2pd ymm0,xmmword ptr [rdx]
       vmulpd    ymm0,ymm0,ymm0
       vmovaps   ymm1,ymm0
       vmulpd    ymm2,ymm1,ymm1
       vmovaps   ymm3,ymm2
       vmulpd    ymm1,ymm1,qword bcst [7FF8F018A270]
       vbroadcastsd ymm4,qword ptr [7FF8F018A278]
       vsubpd    ymm4,ymm4,ymm1
       vbroadcastsd ymm5,qword ptr [7FF8F018A278]
       vsubpd    ymm5,ymm5,ymm4
       vsubpd    ymm1,ymm5,ymm1
       vaddpd    ymm1,ymm1,ymm4
       vbroadcastsd ymm4,qword ptr [7FF8F018A280]
       vfmadd213pd ymm4,ymm0,qword bcst [7FF8F018A288]
       vbroadcastsd ymm5,qword ptr [7FF8F018A290]
       vfmadd213pd ymm0,ymm5,qword bcst [7FF8F018A298]
       vfmadd213pd ymm2,ymm4,ymm0
       vfmadd213pd ymm2,ymm3,ymm1
       vcvtpd2ps xmm7,ymm2
       jmp       near ptr M01_L00
M01_L03:
       vbroadcastss xmm7,dword ptr [7FF8F018A2A0]
       vmovups   xmm0,[rdx]
       vmulps    xmm0,xmm0,[rdx]
       vfmadd213ps xmm7,xmm0,dword bcst [7FF8F018A250]
       jmp       near ptr M01_L00
M01_L04:
       mov       rcx,rbx
       call      qword ptr [7FF8F0167CD8]; Precode of System.Runtime.Intrinsics.VectorMath.<CosSingle>g__ScalarFallback|1_1[[System.Runtime.Intrinsics.Vector128`1[[System.Single, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Double, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector256`1[[System.Int64, System.Private.CoreLib]], System.Private.CoreLib]](System.Runtime.Intrinsics.Vector128`1<Single>)
       jmp       near ptr M01_L01
; Total bytes of code 629
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.StressSignedVec3`1[[System.Single, System.Private.CoreLib]].Abs()
       sub       rsp,18
       mov       rax,1E6FB800BF0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FF8F017C9DC]
       mov       rcx,1E6FB800BF8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovsd    xmm1,qword ptr [rax+rdx]
       vinsertps xmm1,xmm1,dword ptr [rax+rdx+8],28
       vandps    xmm1,xmm1,xmm0
       vmovaps   [rsp],xmm1
       vmovss    xmm1,dword ptr [rsp]
       vmovss    xmm2,dword ptr [rsp+4]
       vmovss    xmm3,dword ptr [rsp+8]
       lea       r10,[rcx+rdx]
       vmovss    dword ptr [r10],xmm1
       vmovss    dword ptr [r10+4],xmm2
       vmovss    dword ptr [r10+8],xmm3
       add       rdx,0C
       dec       r8d
       jne       short M00_L00
       add       rsp,18
       ret
; Total bytes of code 124
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].Add()
       mov       rax,19B13800BF0
       mov       rax,[rax]
       mov       rcx,19B13800BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm0,qword ptr [rax+r8*4+10]
       vinsertps xmm0,xmm0,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rax+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r10*4+18],28
       vaddps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].Subtract()
       mov       rax,2A0B6000BF0
       mov       rax,[rax]
       mov       rcx,2A0B6000BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm0,qword ptr [rax+r8*4+10]
       vinsertps xmm0,xmm0,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rax+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r10*4+18],28
       vsubps    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].Multiply()
       mov       rax,23915800BF0
       mov       rax,[rax]
       mov       rcx,23915800BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm0,qword ptr [rax+r8*4+10]
       vinsertps xmm0,xmm0,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       vmovsd    xmm1,qword ptr [rax+r10*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r10*4+18],28
       vmulps    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rcx+r8*4+10],xmm0
       vextractps dword ptr [rcx+r8*4+18],xmm0,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 99
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].Divide()
       mov       rax,24C6FC00BF0
       mov       rax,[rax]
       vbroadcastss xmm0,dword ptr [7FF8F019D628]
       mov       rcx,24C6FC00BF8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       lea       r8,[rdx+rdx*2]
       vmovsd    xmm1,qword ptr [rax+r8*4+10]
       vinsertps xmm1,xmm1,dword ptr [rax+r8*4+18],28
       inc       edx
       mov       r10d,edx
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*4+10]
       vmovss    xmm2,dword ptr [r10]
       vmovss    xmm3,dword ptr [r10+4]
       vmovss    xmm4,dword ptr [r10+8]
       vinsertps xmm2,xmm0,xmm2,0
       vinsertps xmm2,xmm2,xmm3,10
       vinsertps xmm2,xmm2,xmm4,20
       vdivps    xmm1,xmm1,xmm2
       vmovsd    qword ptr [rcx+r8*4+10],xmm1
       vextractps dword ptr [rcx+r8*4+18],xmm1,2
       cmp       edx,1869F
       jl        short M00_L00
       ret
; Total bytes of code 133
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].Sum()
       xor       eax,eax
       mov       rcx,19357400BF0
       mov       rcx,[rcx]
       mov       rdx,19357400C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 91
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].Dot()
       xor       eax,eax
       mov       rcx,2134D800BF0
       mov       rcx,[rcx]
       mov       rdx,2134D800C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       inc       eax
       mov       r9d,eax
       lea       r9,[r9+r9*2]
       vmovsd    xmm0,qword ptr [rcx+r9*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r9*4+18],28
       vmovsd    xmm1,qword ptr [r10]
       vinsertps xmm1,xmm1,dword ptr [r10+8],28
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 119
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].LengthSquared()
       xor       eax,eax
       mov       rcx,1F8C1800BF0
       mov       rcx,[rcx]
       mov       rdx,1F8C1800C00
       mov       rdx,[rdx]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       vmovsd    xmm0,qword ptr [rcx+r10*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r10*4+18],28
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       inc       eax
       cmp       eax,186A0
       jl        short M00_L00
       ret
; Total bytes of code 95
```

## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```assembly
; System.Numerics.Bench.BaseStressVec3`1[[System.Single, System.Private.CoreLib]].DistanceSquared()
       xor       eax,eax
       mov       rcx,2CEAE000BF0
       mov       rcx,[rcx]
       mov       rdx,2CEAE000C00
       mov       rdx,[rdx]
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,eax
       lea       r10,[r8+r8*2]
       lea       r10,[rcx+r10*4+10]
       inc       eax
       mov       r9d,eax
       lea       r9,[r9+r9*2]
       vmovsd    xmm0,qword ptr [rcx+r9*4+10]
       vinsertps xmm0,xmm0,dword ptr [rcx+r9*4+18],28
       vmovsd    xmm1,qword ptr [r10]
       vinsertps xmm1,xmm1,dword ptr [r10+8],28
       vsubps    xmm0,xmm1,xmm0
       vmovaps   xmm1,xmm0
       vmulps    xmm0,xmm0,xmm1
       vpermilps xmm1,xmm0,0B1
       vaddps    xmm0,xmm1,xmm0
       vpermilps xmm1,xmm0,4E
       vaddps    xmm0,xmm1,xmm0
       vmovss    dword ptr [rdx+r8*4+10],xmm0
       cmp       eax,1869F
       jl        short M00_L00
       ret
; Total bytes of code 127
```

