using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Numerics;

public partial struct Vec2<T>
{
    public Vec2<T> YX
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                if (SizeOf<T>() == 4)
                    return this.As128().Permute32(1, 0, 1, 0).Vec2();

                if (SizeOf<T>() == 8)
                    return this.As128().Permute64(1, 0).Vec2();
            }
            return new(Y, X);
        }
    }
}

public partial struct Vec3<T>
{
    public Vec3<T> XZY
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                if (SizeOf<T>() == 4)
                    return this.As128().Permute32(0, 2, 1, 3).Vec3();
            }
            return new(X, Z, Y);
        }
    }

    public Vec3<T> YXZ
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                if (SizeOf<T>() == 4)
                    return this.As128().Permute32(1, 0, 3, 2).Vec3();
            }
            return new(Y, X, Z);
        }
    }

    public Vec3<T> YZX
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                if (SizeOf<T>() == 4)
                    return this.As128().Permute32(1, 2, 0, 3).Vec3();
            }
            return new(Y, Z, X);
        }
    }

    public Vec3<T> ZXY
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                if (SizeOf<T>() == 4)
                    return this.As128().Permute32(2, 0, 1, 3).Vec3();
            }
            return new(Z, X, Y);
        }
    }

    public Vec3<T> ZYX
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                if (SizeOf<T>() == 4)
                    return this.As128().Permute32(2, 1, 0, 3).Vec3();
            }
            return new(Z, Y, X);
        }
    }
}

public partial struct Vec4<T>
{
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZipLower(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.ZipLower(this.As128(), v.As128()).Vec4();

        return Vector256.ZipLower(this.As256(), v.As256()).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZipUpper(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.ZipUpper(this.As128(), v.As128()).Vec4();

        return Vector256.ZipUpper(this.As256(), v.As256()).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> UnzipOdd(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.UnzipOdd(this.As128(), v.As128()).Vec4();

        return Vector256.UnzipOdd(this.As256(), v.As256()).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> UnzipEven(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.UnzipEven(this.As128(), v.As128()).Vec4();

        return Vector256.UnzipEven(this.As256(), v.As256()).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> Insert([ConstantExpected] int to, [ConstantExpected] int from, Vec4<T> other)
    {
        if (SizeOf<T>() == 4)
            return this.As128().WithElement(to, other.As128()[from]).Vec4();

        return this.As256().WithElement(to, other.As256()[from]).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> Permute([ConstantExpected] byte e0, [ConstantExpected] byte e1,
                             [ConstantExpected] byte e2, [ConstantExpected] byte e3)
    {
        if (SizeOf<T>() == 4)
            return this.As128().Permute32(e0, e1, e2, e3).Vec4();

        return this.As256().Permute64(e0, e1, e2, e3).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal void Broadcast(out Vec4<T> x, out Vec4<T> y, out Vec4<T> z, out Vec4<T> w)
    {
        x = XXXX;
        y = YYYY;
        z = ZZZZ;
        w = WWWW;
    }

    // TODO:
    // move permutations to public with sizes and acceleration checks
    // more optimal instructions from ISA for concrete permutations

    #region X---
    internal Vec4<T> XXXX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 0, 0, 0);
    }

    internal Vec4<T> XXYZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 0, 1, 2);
    }

    internal Vec4<T> XYWZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 1, 3, 2);
    }

    internal Vec4<T> XZYW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 2, 1, 3);
    }

    internal Vec4<T> XZWY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 2, 3, 1);
    }

    internal Vec4<T> XWZY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 3, 2, 1);
    }

    internal Vec4<T> XWYZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 3, 1, 2);
    }

    internal Vec4<T> XXYY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 0, 1, 1);
    }

    internal Vec4<T> XXXY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 0, 0, 1);
    }

    internal Vec4<T> XYXY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 1, 0, 1);
    }

    /**<summary>
    Constructs vector <c>XYXY</c> taking <para>X, Y</para> scalars from both vectors.
    </summary>*/
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XY(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.ConcatLowerLower(this.As128(), v.As128()).Vec4();

        return Vector256.ConcatLowerLower(this.As256(), v.As256()).Vec4();
    }

    internal Vec4<T> XWZX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(0, 3, 2, 0);
    }
    #endregion

    #region Y---
    internal Vec4<T> YYYY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 1, 1, 1);
    }

    internal Vec4<T> YXXX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 0, 0, 0);
    }

    internal Vec4<T> YXWX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 0, 3, 0);
    }

    internal Vec4<T> YYWW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 1, 3, 3);
    }

    internal Vec4<T> YXZW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 0, 2, 3);
    }

    internal Vec4<T> YXWZ
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (SizeOf<T>() == 4)
            {
                if (Avx.IsSupported)
                    return Avx.Permute(this.As128().AsSingle(), 0xB1).As<float, T>().Vec4();
            }
            if (SizeOf<T>() == 8)
            {
                if (Avx.IsSupported)
                    return Avx.Permute(this.As256().AsDouble(), 0x05).As<double, T>().Vec4();
            }
            return Permute(1, 0, 3, 2);
        }
    }

    internal Vec4<T> YZXW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 2, 0, 3);
    }

    internal Vec4<T> YZWX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 2, 3, 0);
    }

    internal Vec4<T> YWZX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 3, 2, 0);
    }

    internal Vec4<T> YWXZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 3, 0, 2);
    }

    internal Vec4<T> YZXY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 2, 0, 1);
    }

    internal Vec4<T> YYXX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(1, 1, 0, 0);
    }
    #endregion

    #region Z---
    internal Vec4<T> ZZZZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 2, 2, 2);
    }

    internal Vec4<T> ZZYY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 2, 1, 1);
    }

    internal Vec4<T> ZZWW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 2, 3, 3);
    }

    internal Vec4<T> ZXYW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 0, 1, 3);
    }

    internal Vec4<T> ZXWY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 0, 3, 1);
    }

    internal Vec4<T> ZYYX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 1, 1, 0);
    }

    internal Vec4<T> ZYXW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 1, 0, 3);
    }

    internal Vec4<T> ZYWX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 1, 3, 0);
    }

    internal Vec4<T> ZYWZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 1, 3, 2);
    }

    internal Vec4<T> ZWYX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 3, 1, 0);
    }

    internal Vec4<T> ZWXY
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (SizeOf<T>() == 4)
            {
                if (Avx.IsSupported)
                    return Avx.Permute(this.As128().AsSingle(), 0x4E).As<float, T>().Vec4();
            }
            if (SizeOf<T>() == 8)
            {
                if (Avx.IsSupported)
                {
                    var v = this.As256().AsDouble();
                    return Avx.Permute2x128(v, v, 0x01).As<double, T>().Vec4();
                }
            }
            return Permute(2, 3, 0, 1);
        }
    }

    internal Vec4<T> ZWZW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 3, 2, 3);
    }

    /**<summary>
    Constructs vector <c>ZWZW</c> taking <para>Z, W</para> scalars from both vectors.
    </summary>*/
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZW(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.ConcatUpperUpper(this.As128(), v.As128()).Vec4();

        return Vector256.ConcatUpperUpper(this.As256(), v.As256()).Vec4();
    }

    internal Vec4<T> ZXYX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 0, 1, 0);
    }

    internal Vec4<T> ZWYZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(2, 3, 1, 2);
    }
    #endregion

    #region W---
    internal Vec4<T> WWWW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 3, 3, 3);
    }

    internal Vec4<T> WWWZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 3, 3, 2);
    }

    internal Vec4<T> WWZW
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 3, 2, 3);
    }

    internal Vec4<T> WXYY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 0, 1, 1);
    }

    internal Vec4<T> WXYZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 0, 1, 2);
    }

    internal Vec4<T> WXZY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 0, 2, 1);
    }

    internal Vec4<T> WYXZ
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 1, 0, 2);
    }

    internal Vec4<T> WYZX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 1, 2, 0);
    }

    internal Vec4<T> WZXY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 2, 0, 1);
    }

    internal Vec4<T> WZYX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 2, 1, 0);
    }

    internal Vec4<T> WZWY
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 2, 3, 1);
    }

    internal Vec4<T> WXWX
    {
        [MethodImpl(AggressiveInlining)]
        get => Permute(3, 0, 3, 0);
    }
    #endregion
}
