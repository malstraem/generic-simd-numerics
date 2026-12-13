namespace System.Numerics;

[StructLayout(LayoutKind.Sequential)]
public partial struct Vec4<T> :
    IVector<Vec4<T>, T>,
    IVectorScalarOperators<Vec4<T>, T>,
    IEquatable<Vec4<T>>
        where T : unmanaged, INumber<T>
{
    public T X, Y, Z, W;

    public Vec4(T x, T y, T z, T w)
    {
        X = x; Y = y; Z = z; W = w;
    }

    public Vec4(T n)
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            this = Vector128.Create(n).Vec4();

        if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            this = Vector256.Create(n).Vec4();

        this = new(n, n, n, n);
    }

    public static Vec4<T> One
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128<T>.One.Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256<T>.One.Vec4();

            return new(T.One);
        }
    }

    public static Vec4<T> Zero
    {
        [MethodImpl(AggressiveInlining)]
        get
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128<T>.Zero.Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256<T>.Zero.Vec4();

            return new(T.Zero);
        }
    }

    public static Vec4<T> UnitX { get; } = new(T.One, T.Zero, T.Zero, T.Zero);

    public static Vec4<T> UnitY { get; } = new(T.Zero, T.One, T.Zero, T.Zero);

    public static Vec4<T> UnitZ { get; } = new(T.Zero, T.Zero, T.One, T.Zero);

    public static Vec4<T> UnitW { get; } = new(T.Zero, T.Zero, T.Zero, T.One);

    static Vec4<T> IAdditiveIdentity<Vec4<T>, Vec4<T>>.AdditiveIdentity => Zero;

    static Vec4<T> IMultiplicativeIdentity<Vec4<T>, Vec4<T>>.MultiplicativeIdentity => One;

    [MethodImpl(AggressiveInlining)]
    public static bool operator ==(Vec4<T> a, Vec4<T> b) => Vec4.Equal(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator !=(Vec4<T> a, Vec4<T> b) => Vec4.NotEqual(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator >=(Vec4<T> a, Vec4<T> b) => Vec4.GreaterOrEqual(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator <=(Vec4<T> a, Vec4<T> b) => Vec4.LessOrEqual(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator >(Vec4<T> a, Vec4<T> b) => Vec4.Greater(a, b);

    [MethodImpl(AggressiveInlining)]
    public static bool operator <(Vec4<T> a, Vec4<T> b) => Vec4.Less(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator +(Vec4<T> v, T n) => Vec4.Add(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator -(Vec4<T> v, T n) => Vec4.Subtract(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator *(Vec4<T> v, T n) => Vec4.Multiply(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator /(Vec4<T> v, T n) => Vec4.Divide(v, n);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator +(Vec4<T> a, Vec4<T> b) => Vec4.Add(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator -(Vec4<T> a, Vec4<T> b) => Vec4.Subtract(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator *(Vec4<T> a, Vec4<T> b) => Vec4.Multiply(a, b);

    [MethodImpl(AggressiveInlining)]
    public static Vec4<T> operator /(Vec4<T> a, Vec4<T> b) => Vec4.Divide(a, b);

    [MethodImpl(AggressiveInlining)]
    public readonly Vec4<T2> As<T2>()
        where T2 : unmanaged, INumber<T2>
            => Vec4.As<T, T2>(this);

    public readonly bool Equals(Vec4<T> other) => this == other;

    public override readonly bool Equals(object? obj) => (obj is Vec4<T> other) && this == other;

    public override readonly int GetHashCode() => HashCode.Combine(X, Y, Z, W);

    public override readonly string ToString() => $"({X}, {Y}, {Z}, {W})";
}
