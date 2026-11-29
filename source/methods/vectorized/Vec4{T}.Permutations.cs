using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Numerics;

// helpers for 4 and 8 byte sizes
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
        x = XXXX();
        y = YYYY();
        z = ZZZZ();
        w = WWWW();
    }

    // TODO:
    // broadcasts for XXXX, ZZZZ, YYYY and WWWW?
    // more optimal instructions from ISA for concrete permutations

    #region X---
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XXXX() => Permute(0, 0, 0, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XXYZ() => Permute(0, 0, 1, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XYWZ() => Permute(0, 1, 3, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XZYW() => Permute(0, 2, 1, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XZWY() => Permute(0, 2, 3, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XWZY() => Permute(0, 3, 2, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XWYZ() => Permute(0, 3, 1, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XXYY() => Permute(0, 0, 1, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XXXY() => Permute(0, 0, 0, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XYXY() => Permute(0, 1, 0, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XYXY(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.ConcatLowerLower(this.As128(), v.As128()).Vec4();

        return Vector256.ConcatLowerLower(this.As256(), v.As256()).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> XWZX() => Permute(0, 3, 2, 0);
    #endregion

    #region Y---
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YYYY() => Permute(1, 1, 1, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YXXX() => Permute(1, 0, 0, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YXWX() => Permute(1, 0, 3, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YYWW() => Permute(1, 1, 3, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YXZW() => Permute(1, 0, 2, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YXWZ()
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

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YZXW() => Permute(1, 2, 0, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YZWX() => Permute(1, 2, 3, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YWZX() => Permute(1, 3, 2, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YWXZ() => Permute(1, 3, 0, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YZXY() => Permute(1, 2, 0, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> YYXX() => Permute(1, 1, 0, 0);
    #endregion

    #region Z---
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZZZZ() => Permute(2, 2, 2, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZZYY() => Permute(2, 2, 1, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZZWW() => Permute(2, 2, 3, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZXYW() => Permute(2, 0, 1, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZXWY() => Permute(2, 0, 3, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZYYX() => Permute(2, 1, 1, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZYXW() => Permute(2, 1, 0, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZYWX() => Permute(2, 1, 3, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZYWZ() => Permute(2, 1, 3, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZWYX() => Permute(2, 3, 1, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZWXY()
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

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZWZW() => Permute(2, 3, 2, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZWZW(Vec4<T> v)
    {
        if (SizeOf<T>() == 4)
            return Vector128.ConcatUpperUpper(this.As128(), v.As128()).Vec4();

        return Vector256.ConcatUpperUpper(this.As256(), v.As256()).Vec4();
    }

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZXYX() => Permute(2, 0, 1, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> ZWYZ() => Permute(2, 3, 1, 2);
    #endregion

    #region W---
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WWWW() => Permute(3, 3, 3, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WWWZ() => Permute(3, 3, 3, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WWZW() => Permute(3, 3, 2, 3);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WXYY() => Permute(3, 0, 1, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WXYZ() => Permute(3, 0, 1, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WXZY() => Permute(3, 0, 2, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WYXZ() => Permute(3, 1, 0, 2);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WYZX() => Permute(3, 1, 2, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WZXY() => Permute(3, 2, 0, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WZYX() => Permute(3, 2, 1, 0);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WZWY() => Permute(3, 2, 3, 1);

    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> WXWX() => Permute(3, 0, 3, 0);
    #endregion
}
