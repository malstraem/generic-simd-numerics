namespace System.Numerics;

public partial struct Rect<T>
{
    private static Vec4<T> inv = new(T.One, T.One, -T.One, -T.One);

    [MethodImpl(AggressiveInlining)]
    internal static T Area(Vec4<T> r)
    {
        var s = r.ZWXY() - r;

        s *= s.YYYY();

        return SizeOf<T>() == 4 ? s.As128()[0] : s.As256()[0];
    }

    [MethodImpl(AggressiveInlining)]
    internal static bool Contains(Vec4<T> a, Vec4<T> b) => a * inv <= b * inv;

    [MethodImpl(AggressiveInlining)]
    internal static bool ContainsExclusive(Vec4<T> a, Vec4<T> b) => a * inv < b * inv;

    [MethodImpl(AggressiveInlining)]
    internal static bool Overlaps(Vec4<T> a, Vec4<T> b) => a * inv <= b.ZWXY() * inv;

    [MethodImpl(AggressiveInlining)]
    internal static bool OverlapsExclusive(Vec4<T> a, Vec4<T> b) => a * inv < b.ZWXY() * inv;
}
