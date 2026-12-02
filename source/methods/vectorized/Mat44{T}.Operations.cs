namespace System.Numerics;

#pragma warning disable IDE0055, IDE0007, IDE0047

// calls in right cases
// 128 and 256 ways are combined into one
public static partial class Mat44
{
    [MethodImpl(AggressiveInlining)]
    private static Mat44<T> TransposeScalar<T>(Mat44<T> m)
        where T : unmanaged, INumber<T> => new(
            m.X.X, m.Y.X, m.Z.X, m.W.X,
            m.X.Y, m.Y.Y, m.Z.Y, m.W.Y,
            m.X.Z, m.Y.Z, m.Z.Z, m.W.Z,
            m.X.W, m.Y.W, m.Z.W, m.W.W);

    [MethodImpl(AggressiveInlining)]
    private static Mat44<T> Transpose8<T>(Mat44<T> m)
        where T : unmanaged, INumber<T> => m.As128().Permute8(0, 4, 8, 12, 1, 5, 9, 13, 2, 6, 10, 14, 3, 7, 11, 15).Mat44();

    [MethodImpl(AggressiveInlining)]
    private static Mat44<T> Transpose16<T>(Mat44<T> m)
        where T : unmanaged, INumber<T> => m.As256().Permute16(0, 4, 8, 12, 1, 5, 9, 13, 2, 6, 10, 14, 3, 7, 11, 15).Mat44();

    [MethodImpl(AggressiveInlining)]
    private static unsafe Mat44<T> Transpose32<T>(Mat44<T> m)
        where T : unmanaged, INumber<T>
    {
        if (Vector512<T>.IsSupported && Vector512.IsHardwareAccelerated)
            return m.As512().Permute32(0, 4, 8, 12, 1, 5, 9, 13, 2, 6, 10, 14, 3, 7, 11, 15).Mat44();

        if (Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        {
            var p = (T*)&m;

            var xy = Vector256.Load(p    ).Permute32(0, 4, 1, 5, 2, 6, 3, 7);
            var zw = Vector256.Load(p + 8).Permute32(0, 4, 1, 5, 2, 6, 3, 7);

            Vector256.ZipLower(xy, zw).Permute32(0, 2, 1, 3, 4, 6, 5, 7).Store(p);
            Vector256.ZipUpper(xy, zw).Permute32(0, 2, 1, 3, 4, 6, 5, 7).Store(p + 8);

            return m;
        }

        if (Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
        {
            Vec4<T>
            xzb = m.X.ZipLower(m.Z),
            ywb = m.Y.ZipLower(m.W),
            xzt = m.X.ZipUpper(m.Z),
            ywt = m.Y.ZipUpper(m.W);

            m.X = xzb.ZipLower(ywb);
            m.Y = xzb.ZipUpper(ywb);
            m.Z = xzt.ZipLower(ywt);
            m.W = xzt.ZipUpper(ywt);

            return m;
        }
        return TransposeScalar(m);
    }

    [MethodImpl(AggressiveInlining)]
    private static unsafe Mat44<T> Transpose64<T>(Mat44<T> m)
        where T : unmanaged, INumber<T>
    {
        if (Vector512<T>.IsSupported && Vector512.IsHardwareAccelerated)
        {
            var p = (T*)&m;

            var xy = Vector512.Load(p    ).Permute64(0, 4, 1, 5, 2, 6, 3, 7);
            var zw = Vector512.Load(p + 8).Permute64(0, 4, 1, 5, 2, 6, 3, 7);

            Vector512.ZipLower(xy, zw).Permute64(0, 2, 1, 3, 4, 6, 5, 7).Store(p);
            Vector512.ZipUpper(xy, zw).Permute64(0, 2, 1, 3, 4, 6, 5, 7).Store(p + 8);

            return m;
        }

        if (Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        {
            Vec4<T>
            xzb = m.X.ZipLower(m.Z),
            ywb = m.Y.ZipLower(m.W),
            xzt = m.X.ZipUpper(m.Z),
            ywt = m.Y.ZipUpper(m.W);

            m.X = xzb.ZipLower(ywb);
            m.Y = xzb.ZipUpper(ywb);
            m.Z = xzt.ZipLower(ywt);
            m.W = xzt.ZipUpper(ywt);

            return m;
        }
        return TransposeScalar(m);
    }

    [MethodImpl(AggressiveInlining)]
    private static T Determinant<T>(Vec4<T> x, Vec4<T> y, Vec4<T> z, Vec4<T> w)
        where T : unmanaged, INumber<T> /// input matrix: X = (a, b, c, d)
    {                                   ///               Y = (e, f, g, h) => g, h, e, f
        y = y.ZWXY();                   ///               Z = (i, j, k, l)
        w = w.ZWXY();                   ///               W = (m, n, o, p) => o, p, m, n

        var a = (z * w).YXWZ();         /// jp, io, ln, km
        var b = a.ZWXY() - a;           /// ln - jp, km - io, jp - ln, io - km

        var c = y * b;                  /// C = g(ln - jp), h(km - io), e(jp - ln), f(io - km)

        a = (y * z).YXWZ();             /// hj, gi, fl, ek
        b = a - a.ZWXY();               /// B = hj - fl, gi - ek, fl - hj, ek - gi

        c = w.Estimate(b, c);           /// C += (o, p, m, n) * B

        a = (y.ZWXY() * w).YXWZ();      /// fp, eo, hn, gm
        b = a - a.ZWXY();               /// B = (fp - hn, eo - gm, hn - fp, gm - eo)

        c = z.ZWXY().Estimate(b, c);    /// C += (k, l, i, j) * B => (C11, C12, C13, C14)

        return x.Dot(c);                /// a * C11 + b * C12 + c * C13 + d * C14
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool TryInvert<T>(Vec4<T> x, Vec4<T> y, Vec4<T> z, Vec4<T> w, T eps, out Mat44<T> inv)
        where T : unmanaged, IFloatingPoint<T> /// input matrix: X = a, b, c, d
    {                                          ///               Y = e, f, g, h
        SkipInit(out inv);                     ///               Z = i, j, k, l
        Vec4<T> a, b, s, c0, c1, c2, c3;       ///               W = m, n, o, p

        y = y.ZWXY();                       /// g, h, e, f
        w = w.ZWXY();                       /// o, p, m, n

        a = (z * w).YXWZ();                 /// jp, io, ln, km
        b = a.ZWXY() - a;                   /// ln - jp, km - io, jp - ln, io - km

        c0 = y * b;                         /// C0 = g(ln - jp), h(km - io), e(jp - ln), f(io - km)
        c1 = (x * b).ZWXY();                /// C1 = c(jp - ln), d(io - km), a(ln - jp), b(km - io)

        a = (y * z).YXWZ();                 /// hj, gi, fl, ek
        b = a - a.ZWXY();                   /// B = hj - fl, gi - ek, fl - hj, ek - gi

        c0 = w.Estimate(b, c0);             /// C0 += (o, p, m, n) * B

        c3 = -((x * b)).ZWXY();             /// C3 = c(hj - fl), d(gi - ek), a(fl - hj), b(ek - gi)

        a = (y.ZWXY() * w).YXWZ();          /// fp, eo, hn, gm
        b = a - a.ZWXY();                   /// fp - hn, eo - gm, hn - fp, gm - eo
        z = z.ZWXY();

        c0 = z.Estimate(b, c0);             /// C0 += (k, l, i, j) * B => (C11, C12, C13, C14)

        T determinant = x.Dot(c0);          /// a * C11 + b * C12 + c * C13 + d * C14

        if (T.Abs(determinant) <= eps)
            return false; // do we really need a NaN insertions as is done in Matrix4x4?

        c2 = -(x * b).ZWXY();               /// c(fp - hn), d(eo - gm), a(hn - fp), b(gm - eo)

        a = (x * y).YXWZ();                 /// A = bh, ag, df, ce
        c2 = w.Estimate(a, c2);             /// C2 += (o, p, m, n) * A
        c3 = z.EstimateSubtract(a, c3);     /// C3 = (k, l, i, j) * A - C3

        a = a.ZWXY();                       /// A = df, ce, bh, ag
        c2 = w.EstimateSubtract(a, c2);     /// C2 = (o, p, m, n) * A - C2
        c3 = z.EstimateNegated(a, c3);      /// C3 -= (k, l, i, j) * A

        a = (x * w).YXWZ();                 /// A = bp, ao, dn, cm
        c1 = z.EstimateNegated(a, c1);      /// C1 -= (k, l, i, j) * A
        c2 = y.Estimate(a, c2);             /// C2 += (g, h, e, f) * A

        a = a.ZWXY();                       /// A = dn, cm, bp, ao
        c1 = z.Estimate(a, c1);             /// C1 += (k, l, i, j) * A
        c2 = y.EstimateNegated(a, c2);      /// C2 -= (g, h, e, f) * A => (C31, C32, C33, C34)

        a = (x * z).YXWZ();                 /// A = bl, ak, dj, ci
        c1 = w.Estimate(a, c1);             /// C1 += (o, p, m, n) * A
        c3 = y.EstimateNegated(a, c3);      /// C3 -= (g, h, e, f) * A

        a = a.ZWXY();                       /// A = dj, ci, bl, ak
        c1 = w.EstimateNegated(a, c1);      /// C1 -= (o, p, m, n) * A => (C21, C22, C23, C24)
        c3 = y.Estimate(a, c3);             /// C3 += (g, h, e, f) * A => (C41, C42, C43, C44)

        s = Vec4<T>.One / determinant;

        c0 *= s; /// Cj,i / det
        c1 *= s;
        c2 *= s;
        c3 *= s;

        /// inv[i,j] = Cj,i / det
        x = c0.ZipLower(c1); y = c0.ZipUpper(c1);
        z = c2.ZipLower(c3); w = c2.ZipUpper(c3);

        inv.X = x.XYXY(z); inv.Y = x.ZWZW(z);
        inv.Z = y.XYXY(w); inv.W = y.ZWZW(w);

        return true;
    }

    /// <inheritdoc cref="Rotation{T}(Quat{T})"/>
    [MethodImpl(AggressiveInlining)]
    private static Mat44<T> Rotation<T>(Mat44<T> m, Vec4<T> w)
        where T : unmanaged, INumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        Vec4<T> z = w.ZXYW(),

        x = w.YZXW() * w, /// xy, yz, xz, ww
        y = w.WWWW() * z; /// zw, xw, yw, ww
        w *= w;           /// xx, yy, zz, ww

        (x, z) = (x + y, x - y); /// xy +/- zw  | yz +/- xw  | xz +/- yw  |... / 0

        x += x;                  /// 2(xy + zw) | 2(yz + xw) | 2(xz + yw) |...
        z += z;                  /// 2(xy - zw) | 2(yz - xw) | 2(xz - yw) | 0
        w += w.YZXW();           /// xx + yy    | yy + zz    | zz + xx    |...

        w = Vec4<T>.One - (w + w);

        m.X = z.Insert(0, 1, w).Insert(1, 0, x); /// 1 - 2(yy + zz) | 2(xy + zw)     | 2(xz - yw)     | 0
        m.Y = z.Insert(1, 2, w).Insert(2, 1, x); /// 2(xy - zw)     | 1 - 2(zz + xx) | 2(yz + xw)     | 0
        m.Z = z.Insert(0, 2, x).Insert(2, 0, w); /// 2(xz + yw)     | 2(yz - xw)     | 1 - 2(xx + yy) | 0

        return m;
    }

    /// <inheritdoc cref="Rotation{T}(Quat{T})"/>
    [MethodImpl(AggressiveInlining)]
    private static Mat44<T> Rotation<T>(Vec4<T> w)
        where T : unmanaged, INumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        SkipInit(out Mat44<T> m);

        m = Rotation(m, w);

        m.W = SizeOf<T>() == 4 ? Vec4<T>.UnitW.As128().Vec4() : Vec4<T>.UnitW.As256().Vec4();
        // Vec4<T>.UnitW currently provokes unnecessary asm
        return m;
    }

    [MethodImpl(AggressiveInlining)]
    private static Mat44<T> Rotate<T>(Mat44<T> m, Vec4<T> w)
        where T : unmanaged, INumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        Vec4<T> x = w.YZXW(), y = w.WWWW(), c = w.ZXYW(), d,

        z = x * x; /// yy, zz, xx, ww
        x = w * x; /// xy, yz, xz, ww
        y = c * y; /// zw, xw, yw, ww

        (d, c) = (x + y, x - y);       /// xy +/- zw      | yz +/- xw      | xz +/- yw      |... / 0

        d = d.ZXYW(); z += z.YZXW();

        d += d;                        /// 2(xz + yw)     | 2(xy + zw)     | 2(yz + xw)     |...|| q31, q12, q23
        c += c;                        /// 2(xy - zw)     | 2(yz - xw)     | 2(xz - yw)     | 0 || q21, q32, q13
        z = Vec4<T>.One - (z + z);     /// 1 - 2(yy + zz) | 1 - 2(zz + xx) | 1 - 2(xx + yy) |...|| q11, q22, q33

        x = m.X * z;                   /// mx(x, y, z, w) * (q11, q22, q33, -)
        x = m.X.YZXW().Estimate(c, x); /// mx(y, z, x, w) * (q21, q32, q13, -) + ...
        x = m.X.ZXYW().Estimate(d, x); /// mx(z, x, y, w) * (q31, q12, q23, -) + ...

        y = m.Y * z;                   /// my(x, y, z, w) * (q11, q22, q33, -)
        y = m.Y.YZXW().Estimate(c, y); /// my(y, z, x, w) * (q21, q32, q13, -) + ...
        y = m.Y.ZXYW().Estimate(d, y); /// my(z, x, y, w) * (q31, q12, q23, -) + ...

        w = m.W * z;                   /// mw(x, y, z, w) * (q11, q22, q33, -)
        w = m.W.YZXW().Estimate(c, w); /// mw(y, z, x, w) * (q21, q32, q13, -) + ...
        w = m.W.ZXYW().Estimate(d, w); /// mw(z, x, y, w) * (q31, q12, q23, -) + ...

        z = m.Z * z;                   /// mz(x, y, z, w) * (q11, q22, q33, -)
        z = m.Z.YZXW().Estimate(c, z); /// mz(y, z, x, w) * (q21, q32, q13, -) + ...
        z = m.Z.ZXYW().Estimate(d, z); /// mz(z, x, y, w) * (q31, q12, q23, -) + ...

        m.X = x.Insert(3, 3, m.X);
        m.Y = y.Insert(3, 3, m.Y);
        m.Z = z.Insert(3, 3, m.Z);
        m.W = w.Insert(3, 3, m.W);

        return m;
    }

    /// <inheritdoc cref="Affine{T}(Quat{T}, Vec3{T}, Vec3{T})"/>
    [MethodImpl(AggressiveInlining)]
    private static Mat44<T> Affine32<T>(Vec4<T> r, Vec4<T> s, Vec4<T> t)
        where T : unmanaged, INumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        SkipInit(out Mat44<T> m);

        m = Rotation(m, r);

        m.X *= s.XXXX();
        m.Y *= s.YYYY();
        m.Z *= s.ZZZZ();

        m.W = t;

        return m;
    }

    // as soon as we can optimally load `Vec3<double>` into `Vector256`
    // this path will become unified with 32

    /// <inheritdoc cref="Affine{T}(Quat{T}, Vec3{T}, Vec3{T})"/>
    [MethodImpl(AggressiveInlining)]
    private static unsafe Mat44<T> Affine64<T>(Vec4<T> r, Vec3<T> s, Vec3<T> t)
        where T : unmanaged, INumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        SkipInit(out Mat44<T> m);

        m = Rotation(m, r);

        T* p = (T*)&s;

        m.X *= *p;
        m.Y *= *(p + 1);
        m.Z *= *(p + 2);

        m.W.X = t.X;
        m.W.Y = t.Y;
        m.W.Z = t.Z;
        m.W.W = T.One;

        return m;
    }
}
