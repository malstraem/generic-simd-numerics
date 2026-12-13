## .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 (Job: Job-IHFIKV(Runtime=.NET 11.0))

```
BenchmarkDotNet v0.16.0-nightly.20261117.686, Windows 11 (10.0.26300.9974)
AMD Ryzen 9 7900X 4.69GHz, 1 CPU, 24 logical and 12 physical cores
```

## Multiply

```mermaid
xychart
    title "100k objects"
    x-axis [Quat, Silk.NET.Quaternion]
    y-axis "time (μs)" 0 --> 500
    bar [106, 185]
```

### Quat&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Multiply()
       mov       rax,1D360800BE0
       mov       rax,[rax]
       mov       rcx,1D360800BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm1,[rax+r10+10]
       vpermq    ymm2,ymm0,0
       vpermq    ymm3,ymm0,55
       vpermq    ymm4,ymm0,0AA
       vpermq    ymm0,ymm0,0FF
       vpermq    ymm5,ymm1,1B
       vmulpd    ymm2,ymm5,ymm2
       vpermilpd ymm5,ymm1,5
       vmulpd    ymm4,ymm5,ymm4
       vperm2f128 ymm5,ymm1,ymm1,1
       vmulpd    ymm3,ymm5,ymm3
       vmulpd    ymm0,ymm1,ymm0
       vfmadd231pd ymm0,ymm2,[7FFDDA8FF3E0]
       vfmadd231pd ymm0,ymm3,[7FFDDA8FF400]
       vfmadd231pd ymm0,ymm4,[7FFDDA8FF420]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 166
```
</details>

### Silk.NET.Quaternion&lt;double&gt;

<details>
<summary>asm</summary>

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
</details><br/>

## Divide

```mermaid
xychart
    title "100k objects"
    x-axis [Quat, Silk.NET.Quaternion]
    y-axis "time (μs)" 0 --> 500
    bar [214, 467]
```

### Quat&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Divide()
       mov       rax,1F3DBC00BE0
       mov       rax,[rax]
       mov       rcx,1F3DBC00BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm0,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm1,[rax+r10+10]
       vmulpd    ymm2,ymm1,[7FFDDA970520]
       vmulpd    ymm1,ymm1,ymm1
       vpermilpd ymm3,ymm1,55
       vaddpd    ymm1,ymm3,ymm1
       vextractf128 xmm3,ymm1,1
       vaddpd    xmm1,xmm3,xmm1
       vbroadcastsd ymm1,xmm1
       vdivpd    ymm2,ymm2,ymm1
       vcmpnlepd ymm1,ymm1,[7FFDDA970540]
       vandpd    ymm1,ymm1,ymm2
       vpermq    ymm2,ymm0,0
       vpermq    ymm3,ymm0,55
       vpermq    ymm4,ymm0,0AA
       vpermq    ymm0,ymm0,0FF
       vpermq    ymm5,ymm1,1B
       vmulpd    ymm2,ymm5,ymm2
       vpermilpd ymm5,ymm1,5
       vmulpd    ymm4,ymm5,ymm4
       vperm2f128 ymm5,ymm1,ymm1,1
       vmulpd    ymm3,ymm5,ymm3
       vmulpd    ymm0,ymm1,ymm0
       vfmadd231pd ymm0,ymm2,[7FFDDA970560]
       vfmadd231pd ymm0,ymm3,[7FFDDA970580]
       vfmadd231pd ymm0,ymm4,[7FFDDA9705A0]
       vmovups   [rcx+r8+10],ymm0
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 220
```
</details>

### Silk.NET.Quaternion&lt;double&gt;

<details>
<summary>asm</summary>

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
</details></br>

## Conjugate

```mermaid
xychart
    title "100k objects"
    x-axis [Quat, Silk.NET.Quaternion]
    y-axis "time (μs)" 0 --> 500
    bar [49, 85]
```

### Quat&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Conjugate()
       mov       rax,1F886800BE0
       mov       rax,[rax]
       mov       rcx,1F886800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx]
       vmulpd    ymm0,ymm0,[7FFDDA92E560]
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 68
```
</details>

### Silk.NET.Quaternion&lt;double&gt;

<details>
<summary>asm</summary>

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
</details></br>

## Inverse

```mermaid
xychart
    title "100k objects"
    x-axis [Quat, Silk.NET.Quaternion]
    y-axis "time (μs)" 0 --> 500
    bar [89, 129]
```

### Quat&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Inverse()
       mov       rax,2731D800BE0
       mov       rax,[rax]
       mov       rcx,2731D800BE8
       mov       rcx,[rcx]
       mov       edx,10
       mov       r8d,186A0
M00_L00:
       vmovups   ymm0,[rax+rdx]
       vmulpd    ymm1,ymm0,[7FFDDA94E840]
       vmulpd    ymm0,ymm0,ymm0
       vpermilpd ymm2,ymm0,55
       vaddpd    ymm0,ymm2,ymm0
       vextractf128 xmm2,ymm0,1
       vaddpd    xmm0,xmm2,xmm0
       vbroadcastsd ymm0,xmm0
       vdivpd    ymm1,ymm1,ymm0
       vcmpnlepd ymm0,ymm0,[7FFDDA94E860]
       vandpd    ymm0,ymm0,ymm1
       vmovups   [rcx+rdx],ymm0
       add       rdx,20
       dec       r8d
       jne       short M00_L00
       vzeroupper
       ret
; Total bytes of code 114
```
</details>

### Silk.NET.Quaternion&lt;double&gt;

<details>
<summary>asm</summary>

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
</details>

## Lerp

```mermaid
xychart
    title "100k objects"
    x-axis [Quat, Silk.NET.Quaternion]
    y-axis "time (μs)" 0 --> 500
    bar [249, 330]
```

### Quat&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Lerp()
       mov       rax,25186400BE0
       mov       rax,[rax]
       vbroadcastsd ymm0,qword ptr [7FFDDA94ED80]
       mov       rcx,25186400BE8
       mov       rcx,[rcx]
       xor       edx,edx
M00_L00:
       mov       r8,rdx
       shl       r8,5
       vmovups   ymm1,[rax+r8+10]
       inc       edx
       mov       r10d,edx
       shl       r10,5
       vmovups   ymm2,[rax+r10+10]
       vmulpd    ymm3,ymm1,ymm2
       vpermilpd ymm4,ymm3,55
       vaddpd    ymm3,ymm4,ymm3
       vextractf128 xmm4,ymm3,1
       vaddpd    xmm3,xmm4,xmm3
       vxorps    ymm4,ymm4,ymm4
       vbroadcastsd ymm3,xmm3
       vxorps    ymm5,ymm5,ymm5
       vpcmpnltq k1,ymm3,ymm5
       vxorpd    ymm3,ymm0,ymm2
       vpblendmq ymm2{k1},ymm3,ymm2
       vfmadd213pd ymm1,ymm4,ymm2
       vmulpd    ymm2,ymm1,ymm1
       vpermilpd ymm3,ymm2,55
       vaddpd    ymm2,ymm3,ymm2
       vextractf128 xmm3,ymm2,1
       vaddpd    xmm2,xmm3,xmm2
       vsqrtsd   xmm2,xmm2,xmm2
       vbroadcastsd ymm2,xmm2
       vdivpd    ymm1,ymm1,ymm2
       vmovups   [rcx+r8+10],ymm1
       cmp       edx,1869F
       jl        near ptr M00_L00
       vzeroupper
       ret
; Total bytes of code 186
```
</details>

### Silk.NET.Quaternion&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Lerp()
       mov       rax,1E093800BF0
       mov       rax,[rax]
       vmovsd    xmm0,qword ptr [7FFDDA95E740]
       mov       rcx,1E093800BF8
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
       vxorps    xmm19,xmm19,xmm19
       vmulsd    xmm1,xmm19,xmm1
       vaddsd    xmm1,xmm1,xmm5
       vmulsd    xmm5,xmm19,xmm2
       vaddsd    xmm5,xmm16,xmm5
       vmulsd    xmm2,xmm19,xmm3
       vaddsd    xmm2,xmm17,xmm2
       vmulsd    xmm16,xmm19,xmm4
       vaddsd    xmm16,xmm16,xmm18
M00_L01:
       vmulsd    xmm3,xmm1,xmm1
       vmulsd    xmm4,xmm5,xmm5
       vaddsd    xmm3,xmm4,xmm3
       vmulsd    xmm4,xmm2,xmm2
       vaddsd    xmm3,xmm4,xmm3
       vmulsd    xmm4,xmm16,xmm16
       vaddsd    xmm3,xmm4,xmm3
       vsqrtsd   xmm3,xmm3,xmm3
       vdivsd    xmm3,xmm0,xmm3
       vmulsd    xmm1,xmm1,xmm3
       vmulsd    xmm5,xmm5,xmm3
       vmulsd    xmm2,xmm2,xmm3
       vmulsd    xmm16,xmm16,xmm3
       lea       r8,[rcx+r8+10]
       vmovsd    qword ptr [r8],xmm1
       vmovsd    qword ptr [r8+8],xmm5
       vmovsd    qword ptr [r8+10],xmm2
       vmovsd    qword ptr [r8+18],xmm16
       mov       edx,edx
       cmp       edx,1869F
       jl        near ptr M00_L00
       ret
M00_L02:
       vxorps    xmm19,xmm19,xmm19
       vmulsd    xmm1,xmm19,xmm1
       vsubsd    xmm1,xmm1,xmm5
       vmulsd    xmm2,xmm19,xmm2
       vsubsd    xmm5,xmm2,xmm16
       vmulsd    xmm2,xmm19,xmm3
       vsubsd    xmm2,xmm2,xmm17
       vmulsd    xmm3,xmm19,xmm4
       vsubsd    xmm16,xmm3,xmm18
       jmp       near ptr M00_L01
; Total bytes of code 380
```
</details>

## Slerp

```mermaid
xychart
    title "100k objects"
    x-axis [Quat, Silk.NET.Quaternion]
    y-axis "time (μs)" 0 --> 2000
    bar [1300, 1448]
```

### Quat&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuat`1[[System.Double, System.Private.CoreLib]].Slerp()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       vmovaps   [rsp+0A0],xmm6
       vmovaps   [rsp+90],xmm7
       vmovaps   [rsp+80],xmm8
       vmovaps   [rsp+70],xmm9
       vmovaps   [rsp+60],xmm10
       vmovaps   [rsp+50],xmm11
       vmovaps   [rsp+40],xmm12
       vmovaps   [rsp+30],xmm13
       vmovaps   [rsp+20],xmm14
       mov       rax,19321000BF0
       mov       rbx,[rax]
       vmovsd    xmm6,qword ptr [7FFDDA92F290]
       mov       rax,19321000BF8
       mov       rsi,[rax]
       xor       edi,edi
M00_L00:
       mov       rbp,rdi
       shl       rbp,5
       vmovups   ymm7,[rbx+rbp+10]
       inc       edi
       mov       eax,edi
       shl       rax,5
       vmovups   ymm8,[rbx+rax+10]
       vmulpd    ymm0,ymm8,ymm7
       vpermilpd ymm1,ymm0,55
       vaddpd    ymm0,ymm1,ymm0
       vextractf128 xmm1,ymm0,1
       vaddpd    xmm0,xmm1,xmm0
       vmovaps   xmm1,xmm0
       vmovaps   xmm9,xmm6
       vmovq     rax,xmm1
       test      rax,rax
       jl        near ptr M00_L04
M00_L01:
       vucomisd  xmm1,qword ptr [7FFDDA92F298]
       ja        near ptr M00_L03
       vmovaps   xmm0,xmm1
       vextractf128 xmm10,ymm7,1
       vextractf128 xmm11,ymm8,1
       vzeroupper
       call      qword ptr [7FFDDA83E7F0]; System.Double.Acos(Double)
       vmovaps   xmm12,xmm0
       vmovaps   xmm0,xmm12
       vzeroupper
       call      qword ptr [7FFDDA83E808]; System.Double.Sin(Double)
       vmovaps   xmm13,xmm0
       vdivsd    xmm14,xmm6,xmm13
       vxorps    xmm0,xmm0,xmm0
       vmulsd    xmm0,xmm12,xmm0
       vzeroupper
       call      qword ptr [7FFDDA83E808]; System.Double.Sin(Double)
       vmulsd    xmm0,xmm14,xmm0
       vmulsd    xmm1,xmm13,xmm14
       vmulsd    xmm9,xmm9,xmm1
       vinsertf128 ymm7,ymm7,xmm10,1
       vinsertf128 ymm8,ymm8,xmm11,1
M00_L02:
       vbroadcastsd ymm0,xmm0
       vmulpd    ymm0,ymm0,ymm7
       vbroadcastsd ymm1,xmm9
       vmulpd    ymm1,ymm8,ymm1
       vaddpd    ymm0,ymm1,ymm0
       vmovups   [rsi+rbp+10],ymm0
       mov       edi,edi
       cmp       edi,1869F
       jl        near ptr M00_L00
       vzeroupper
       vmovaps   xmm6,[rsp+0A0]
       vmovaps   xmm7,[rsp+90]
       vmovaps   xmm8,[rsp+80]
       vmovaps   xmm9,[rsp+70]
       vmovaps   xmm10,[rsp+60]
       vmovaps   xmm11,[rsp+50]
       vmovaps   xmm12,[rsp+40]
       vmovaps   xmm13,[rsp+30]
       vmovaps   xmm14,[rsp+20]
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       jmp       short M00_L02
M00_L04:
       vxorps    xmm1,xmm0,[7FFDDA92F2A0]
       vmovsd    xmm9,qword ptr [7FFDDA92F2B0]
       jmp       near ptr M00_L01
; Total bytes of code 432

; System.Double.Acos(Double)
       sub       rsp,28
       vzeroupper
       call      00007FFE39CF42D0
       nop
       add       rsp,28
       ret
; Total bytes of code 18

; System.Double.Sin(Double)
       sub       rsp,28
       vzeroupper
       call      00007FFE39CF43E0
       nop
       add       rsp,28
       ret
; Total bytes of code 18
```
</details>

### Silk.NET.Quaternion&lt;double&gt;

<details>
<summary>asm</summary>

```assembly
; System.Numerics.Bench.StressQuaternion`1[[System.Double, System.Private.CoreLib]].Slerp()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D8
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
       mov       rbx,rcx
       vmovsd    xmm6,qword ptr [7FF915F63F08]
       xor       esi,esi
M00_L00:
       mov       rdi,[rbx+10]
       mov       rax,[rbx+8]
       mov       rcx,rax
       mov       edx,[rcx+8]
       cmp       esi,edx
       jae       near ptr M00_L08
       mov       rbp,rsi
       shl       rbp,5
       lea       rcx,[rcx+rbp+10]
       vmovsd    xmm7,qword ptr [rcx]
       vmovsd    xmm8,qword ptr [rcx+8]
       vmovsd    xmm9,qword ptr [rcx+10]
       vmovsd    xmm10,qword ptr [rcx+18]
       lea       r14d,[rsi+1]
       cmp       r14d,edx
       jae       near ptr M00_L08
       mov       ecx,r14d
       shl       rcx,5
       lea       rax,[rax+rcx+10]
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
       xor       r15d,r15d
       vxorps    xmm1,xmm1,xmm1
       vucomisd  xmm0,xmm1
       jb        near ptr M00_L03
M00_L01:
       vucomisd  xmm0,xmm6
       jbe       near ptr M00_L05
       vxorps    xmm15,xmm15,xmm15
       test      r15d,r15d
       jne       near ptr M00_L04
       vmovsd    xmm0,qword ptr [7FF915F63F10]
M00_L02:
       vmulsd    xmm1,xmm15,xmm7
       vmulsd    xmm2,xmm11,xmm0
       vaddsd    xmm1,xmm2,xmm1
       vmulsd    xmm2,xmm15,xmm8
       vmulsd    xmm3,xmm12,xmm0
       vaddsd    xmm2,xmm3,xmm2
       vmulsd    xmm3,xmm15,xmm9
       vmulsd    xmm4,xmm13,xmm0
       vaddsd    xmm3,xmm4,xmm3
       vmulsd    xmm4,xmm15,xmm10
       vmulsd    xmm0,xmm14,xmm0
       vaddsd    xmm0,xmm0,xmm4
       cmp       esi,[rdi+8]
       jae       near ptr M00_L08
       lea       rax,[rdi+rbp+10]
       vmovsd    qword ptr [rax],xmm1
       vmovsd    qword ptr [rax+8],xmm2
       vmovsd    qword ptr [rax+10],xmm3
       vmovsd    qword ptr [rax+18],xmm0
       mov       esi,r14d
       cmp       esi,1869F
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
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r15d,1
       vxorps    xmm0,xmm0,[7FF915F63F20]
       jmp       near ptr M00_L01
M00_L04:
       vmovsd    xmm0,qword ptr [7FF915F63F30]
       jmp       near ptr M00_L02
M00_L05:
       call      00007FF9753D42D0
       vmovsd    qword ptr [rsp+28],xmm0
       call      00007FF9753D43E0
       vmovsd    xmm1,qword ptr [7FF915F63F10]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rsp+20],xmm0
       vxorps    xmm1,xmm1,xmm1
       vmulsd    xmm0,xmm1,qword ptr [rsp+28]
       call      00007FF9753D43E0
       vmulsd    xmm15,xmm0,qword ptr [rsp+20]
       test      r15d,r15d
       jne       short M00_L06
       vmovsd    xmm0,qword ptr [rsp+28]
       call      00007FF9753D43E0
       vmulsd    xmm0,xmm0,qword ptr [rsp+20]
       jmp       short M00_L07
M00_L06:
       vmovsd    xmm0,qword ptr [rsp+28]
       call      00007FF9753D43E0
       vmulsd    xmm0,xmm0,qword ptr [rsp+20]
       vxorps    xmm0,xmm0,[7FF915F63F20]
M00_L07:
       jmp       near ptr M00_L02
M00_L08:
       call      Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException()
       int       3
; Total bytes of code 610
```
</details>
