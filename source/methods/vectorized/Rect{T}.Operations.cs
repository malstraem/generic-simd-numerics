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
    private static bool Intersects32(Vec4<T> a, Vec4<T> b)
    {
        Vector128<T>
        c = (a * inv).As128(),
        d = (b.ZWXY * inv).As128();

        var over = Vector128.LessThanOrEqual(c, d);

        d = (b * inv).As128();

        var noc = Vector128.LessThan(c, d);

        noc = Vector128.Xor(noc, noc.Vec4().ZWXY.As128());
        noc = Vector128.BitwiseOr(Vector128.Equals(c, d), noc); /// checks there is no exclusive contains

        return Vector128.AllWhereAllBitsSet(Vector128.BitwiseAnd(noc, over));
    }

    [MethodImpl(AggressiveInlining)]
    private static bool Intersects64(Vec4<T> a, Vec4<T> b)
    {
        Vector256<T>
        c = (a * inv).As256(),
        d = (b.ZWXY * inv).As256();

        var over = Vector256.LessThanOrEqual(c, d);

        d = (b * inv).As256();

        var noc = Vector256.LessThan(c, d);

        noc = Vector256.Xor(noc, noc.Vec4().ZWXY.As256());
        noc = Vector256.BitwiseOr(Vector256.Equals(c, d), noc); /// checks there is no exclusive contains

        return Vector256.AllWhereAllBitsSet(Vector256.BitwiseAnd(noc, over));
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool IntersectsExclusive32(Vec4<T> a, Vec4<T> b)
    {
        var c = (a * inv).As128();

        var over = (b.ZWXY * inv).As128();
        over = Vector128.LessThan(c, over);

        var noc = (b * inv).As128();

        noc = Vector128.LessThan(c, noc);
        noc = Vector128.Xor(noc, noc.Vec4().ZWXY.As128());

        return Vector128.AllWhereAllBitsSet(Vector128.BitwiseAnd(noc, over));
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool IntersectsExclusive64(Vec4<T> a, Vec4<T> b)
    {
        var c = (a * inv).As256();

        var over = (b.ZWXY * inv).As256();
        over = Vector256.LessThan(c, over);

        var noc = (b * inv).As256();

        noc = Vector256.LessThan(c, noc);
        noc = Vector256.Xor(noc, noc.Vec4().ZWXY.As256());

        return Vector256.AllWhereAllBitsSet(Vector256.BitwiseAnd(noc, over));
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
    internal static bool Intersects(Vec4<T> a, Vec4<T> b)
    {
        if (SizeOf<T>() == 4)
            return Intersects32(a, b);

        return Intersects64(a, b);
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool IntersectsExclusive(Vec4<T> a, Vec4<T> b)
    {
        if (SizeOf<T>() == 4)
            return IntersectsExclusive32(a, b);

        return IntersectsExclusive64(a, b);
    }
}
