using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Numerics;

#pragma warning disable IDE0055, IDE0007, IDE0047

// this version follows Matrix4x4 calculations
// while our draft are different - less accurate but more performant
public static partial class Mat44
{
    [MethodImpl(AggressiveInlining)]
    private static Vec4<T> Permute<T>(
        Vec4<T> a, Vec4<T> b,
        [ConstantExpected] byte x, [ConstantExpected] byte y, [ConstantExpected] byte z, [ConstantExpected] byte w)
            where T : unmanaged, INumber<T>
    {
#pragma warning disable CA1857
        if (SizeOf<T>() == 4)
        {
            if (Sse.IsSupported)
                return Sse.Shuffle(a.As128().AsSingle(), b.As128().AsSingle(), (byte)((w << 6) | (z << 4) | (y << 2) | x)).As<float, T>().Vec4();

            return Vector128.ConcatLowerLower(
                Vector128.Shuffle(a.As128().AsSingle(), Vector128.Create(x, y, 0, 0)),
                Vector128.Shuffle(b.As128().AsSingle(), Vector128.Create(z, w, 0, 0))
            ).As<float, T>().Vec4();
        }
        return Vector256.ConcatLowerLower(
            Vector256.Shuffle(a.As256().AsDouble(), Vector256.Create(x, y, 0, 0)).As<double, T>(),
            Vector256.Shuffle(b.As256().AsDouble(), Vector256.Create(z, w, 0, 0)).As<double, T>()
        ).Vec4();
#pragma warning restore CA1857
    }

    [MethodImpl(AggressiveInlining)]
    private static bool TryInvertFollowSystem<T>(Vec4<T> x, Vec4<T> y, Vec4<T> z, Vec4<T> w, T eps, out Mat44<T> inv)
        where T : unmanaged, IFloatingPoint<T>
    {
        SkipInit(out inv);

        Vec4<T>
        xzb = x.ZipLower(z),
        ywb = y.ZipLower(w),
        xzt = x.ZipUpper(z),
        ywt = y.ZipUpper(w);

        x = xzb.ZipLower(ywb);
        y = xzb.ZipUpper(ywb);
        z = xzt.ZipLower(ywt);
        w = xzt.ZipUpper(ywt);

        Vec4<T>
        v0 = z.XXYY(), v1 = w.ZWZW(),
        v2 = x.XXYY(), v3 = y.ZWZW(),

        v4 = z.UnzipEven(x),
        v5 = w.UnzipOdd(y),

        v6, v7,

        d0 = v0 * v1,
        d1 = v2 * v3,
        d2 = v4 * v5,

        c0, c1, c2, c3, c4, c5, c6, c7;

        v0 = z.ZWZW(); v1 = w.XXYY();
        v2 = x.ZWZW(); v3 = y.XXYY();

        v4 = z.UnzipOdd(x);
        v5 = w.UnzipEven(y);

        d0 = v0.Estimate(-v1, d0);
        d1 = v2.Estimate(-v3, d1);
        d2 = v4.Estimate(-v5, d2);

        v3 = Permute(d0, d2, 1, 3, 1, 1);
        v7 = Permute(d1, d2, 1, 3, 3, 3);
        v1 = Permute(v3, d0, 2, 0, 3, 0);
        v3 = Permute(v3, d0, 1, 2, 1, 2);
        v5 = Permute(v7, d1, 2, 0, 3, 0);
        v7 = Permute(v7, d1, 1, 2, 1, 2);

        v0 = y.YZXY(); v2 = x.ZXYX();
        v4 = w.YZXY(); v6 = z.ZXYX();

        c0 = v0 * v1; c2 = v2 * v3;
        c4 = v4 * v5; c6 = v6 * v7;

        v3 = Permute(d0, d2, 0, 1, 0, 0);
        v7 = Permute(d1, d2, 0, 1, 2, 2);
        v1 = Permute(d0, v3, 3, 0, 1, 2);
        v3 = Permute(d0, v3, 2, 1, 2, 0);
        v5 = Permute(d1, v7, 3, 0, 1, 2);
        v7 = Permute(d1, v7, 2, 1, 2, 0);

        v0 = y.ZWYZ(); v2 = x.WZWY();
        v4 = w.ZWYZ(); v6 = z.WZWY();

        c0 = v0.Estimate(-v1, c0);
        c2 = v2.Estimate(-v3, c2);
        c4 = v4.Estimate(-v5, c4);
        c6 = v6.Estimate(-v7, c6);

        v1 = Permute(d0, d2, 2, 2, 0, 1).XWZX();
        v3 = Permute(d0, d2, 0, 3, 0, 1).WXYZ();
        v5 = Permute(d1, d2, 2, 2, 2, 3).XWZX();
        v7 = Permute(d1, d2, 0, 3, 2, 3).WXYZ();

        v0 = y.WXWX(); v2 = x.YWXZ();
        v4 = w.WXWX(); v6 = z.YWXZ();

        v0 *= v1; v2 *= v3;
        v4 *= v5; v6 *= v7;

        c1 = c0 - v0; c0 += v0;
        c3 = c2 + v2; c2 -= v2;
        c5 = c4 - v4; c4 += v4;
        c7 = c6 + v6; c6 -= v6;

        c0 = Permute(c0, c1, 0, 2, 1, 3).XZYW();
        c2 = Permute(c2, c3, 0, 2, 1, 3).XZYW();
        c4 = Permute(c4, c5, 0, 2, 1, 3).XZYW();
        c6 = Permute(c6, c7, 0, 2, 1, 3).XZYW();

        T det = x.Dot(c0);

        if (T.Abs(det) <= eps)
            return false;

        var invDet = Vec4<T>.One / det;

        inv.X = c0 * invDet;
        inv.Y = c2 * invDet;
        inv.Z = c4 * invDet;
        inv.W = c6 * invDet;

        return true;
    }
}
