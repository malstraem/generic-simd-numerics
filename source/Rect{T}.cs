namespace System.Numerics;

[StructLayout(LayoutKind.Sequential)]
public partial struct Rect<T>(Vec2<T> min, Vec2<T> max) :
    IEqualityOperators<Rect<T>, Rect<T>, bool>,
    IEquatable<Rect<T>>
        where T : unmanaged, INumber<T>
{
    /// <summary>Origin point.</summary>
    public Vec2<T> Min = min;

    /// <summary>Max point.</summary>
    public Vec2<T> Max = max;

    public Rect(T ox, T oy, T mx, T my) : this(new(ox, oy), new(mx, my)) { }

    public readonly Vec2<T> Size => Max - Min;

    [MethodImpl(AggressiveInlining)]
    public static bool operator ==(Rect<T> a, Rect<T> b) => a.Vec4() == b.Vec4();

    [MethodImpl(AggressiveInlining)]
    public static bool operator !=(Rect<T> a, Rect<T> b) => a.Vec4() != b.Vec4();

    [MethodImpl(AggressiveInlining)]
    public readonly Rect<T2> As<T2>()
        where T2 : unmanaged, INumber<T2>
            => Rect.As<T, T2>(this);

    public readonly bool Equals(Rect<T> other) => this == other;

    public override readonly bool Equals(object? obj) => obj is Rect<T> other && this == other;

    public override readonly int GetHashCode() => HashCode.Combine(Min, Max);

    public override readonly string ToString() => $"[min: {Min}, max: {Max}]";
}
