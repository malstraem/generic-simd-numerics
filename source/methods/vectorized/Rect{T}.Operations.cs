namespace System.Numerics;

public partial struct Rect<T>
{
    private static Vec4<T> inv = new(T.One, T.One, -T.One, -T.One);

    [MethodImpl(AggressiveInlining)]
    internal static T Area(Vec4<T> r)
    {
        var s = r.ZWXY - r;

        s *= s.YYYY;

        return SizeOf<T>() == 4 ? s.As128()[0] : s.As256()[0];
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool Contains(Vec4<T> a, Vec4<T> b) => a * inv <= b * inv;

    [MethodImpl(AggressiveInlining)]
    internal static bool ContainsExclusive(Vec4<T> a, Vec4<T> b) => a * inv < b * inv;

    [MethodImpl(AggressiveInlining)]
    internal static bool Overlaps(Vec4<T> a, Vec4<T> b) => a * inv <= b.ZWXY * inv;

    [MethodImpl(AggressiveInlining)]
    internal static bool OverlapsExclusive(Vec4<T> a, Vec4<T> b) => a * inv < b.ZWXY * inv;

    [MethodImpl(AggressiveInlining)]
    internal static bool Intersects32(Vec4<T> a, Vec4<T> b)
    {
        Vector128<T>
        c = (a * inv).As128(),
        d = (b.ZWXY * inv).As128();

        var over = Vector128.LessThanOrEqual(c, d);

        d = (b * inv).As128();

        var or = Vector128.LessThan(c, d);

        or = Vector128.Xor(or, or.Vec4().ZWXY.As128());
        or = Vector128.BitwiseOr(Vector128.Equals(c, d), or);

        return Vector128.AllWhereAllBitsSet(Vector128.BitwiseAnd(or, over));
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool Intersects64(Vec4<T> a, Vec4<T> b)
    {
        Vector256<T>
        l1 = (a * inv).As256(),
        r1 = (b.ZWXY * inv).As256();

        var overlap1 = Vector256.LessThanOrEqual(l1, r1);

        r1 = (b * inv).As256();

        var noContains1 = Vector256.LessThan(l1, r1);
        noContains1 = Vector256.Xor(noContains1, noContains1.Vec4().ZWXY.As256());

        noContains1 = Vector256.BitwiseOr(Vector256.Equals(l1, r1), noContains1);

        return Vector256.AllWhereAllBitsSet(Vector256.BitwiseAnd(noContains1, overlap1));
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool Intersects(Vec4<T> a, Vec4<T> b)
    {
        if (SizeOf<T>() == 4)
            return Intersects32(a, b);

        return Intersects64(a, b);
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool IntersectsExclusive(Vec4<T> a, Vec4<T> b)
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
        {
            var vec = (a * inv).As128();

            var overlap = (b.ZWXY * inv).As128();
            overlap = Vector128.LessThan(vec, overlap);

            var noContains = (b * inv).As128();
            noContains = Vector128.LessThan(vec, noContains);
            noContains = Vector128.Xor(noContains, noContains.Vec4().ZWXY.As128());

            return Vector128.AllWhereAllBitsSet(Vector128.BitwiseAnd(noContains, overlap));
        }
        var vec1 = (a * inv).As256();

        var overlap1 = (b.ZWXY * inv).As256();
        overlap1 = Vector256.LessThan(vec1, overlap1);

        var noContains1 = (b * inv).As256();
        noContains1 = Vector256.LessThan(vec1, noContains1);
        noContains1 = Vector256.Xor(noContains1, noContains1.Vec4().ZWXY.As256());

        return Vector256.AllWhereAllBitsSet(Vector256.BitwiseAnd(noContains1, overlap1));
    }
}
