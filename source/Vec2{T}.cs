namespace System.Numerics;

[StructLayout(LayoutKind.Sequential)]
public partial struct Vec2<T>(T x, T y) :
    IVector<Vec2<T>, T>,
    IVectorScalarOperators<Vec2<T>, T>,
    IEquatable<Vec2<T>>
        where T : unmanaged, INumber<T>
{
    public T X = x, Y = y;

    public Vec2(T n) : this(n, n) { }

    public static Vec2<T> One { get; } = new(T.One);

    public static Vec2<T> Zero { get; } = new(T.Zero);

    public static Vec2<T> UnitX { get; } = new(T.One, T.Zero);

    public static Vec2<T> UnitY { get; } = new(T.Zero, T.One);

    static Vec2<T> IAdditiveIdentity<Vec2<T>, Vec2<T>>.AdditiveIdentity => Zero;

    static Vec2<T> IMultiplicativeIdentity<Vec2<T>, Vec2<T>>.MultiplicativeIdentity => One;

    [MethodImpl(AggressiveInlining)]
    public static bool operator ==(Vec2<T> a, Vec2<T> b) => Vec2.Equal(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator !=(Vec2<T> a, Vec2<T> b) => Vec2.NotEqual(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator >=(Vec2<T> a, Vec2<T> b) => Vec2.GreaterOrEqual(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator <=(Vec2<T> a, Vec2<T> b) => Vec2.LessOrEqual(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator >(Vec2<T> a, Vec2<T> b) => Vec2.Greater(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator <(Vec2<T> a, Vec2<T> b) => Vec2.Less(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator +(Vec2<T> v, T n) => Vec2.Add(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator -(Vec2<T> v, T n) => Vec2.Subtract(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator *(Vec2<T> v, T n) => Vec2.Multiply(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator /(Vec2<T> v, T n) => Vec2.Divide(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator +(Vec2<T> a, Vec2<T> b) => Vec2.Add(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator -(Vec2<T> a, Vec2<T> b) => Vec2.Subtract(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator *(Vec2<T> a, Vec2<T> b) => Vec2.Multiply(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator /(Vec2<T> a, Vec2<T> b) => Vec2.Divide(a, b);

    [MethodImpl(AggressiveInlining)]
    public readonly Vec2<T2> As<T2>()
        where T2 : unmanaged, INumber<T2>
            => Vec2.As<T, T2>(this);

    public readonly bool Equals(Vec2<T> other) => this == other;

    public override readonly bool Equals(object? obj) => (obj is Vec2<T> other) && this == other;

    public override readonly int GetHashCode() => HashCode.Combine(X, Y);

    public override readonly string ToString() => $"({X}, {Y})";
}
