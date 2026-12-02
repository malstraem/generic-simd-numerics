namespace System.Numerics;

#pragma warning disable IDE0022, IDE0024, IDE0027

public static class Vec3
{
    [MethodImpl(AggressiveInlining)]
    internal static Vec3<T> Add<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (a.As128() + b.As128()).Vec3();

        if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            return Add64(in a, in b);

        return new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    }

    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    private struct Parts<T> where T : unmanaged
    {
        public Vector128<T> XY;

        public T Z;
    }

    [MethodImpl(AggressiveInlining)]
    private static Vec3<T> Add64<T>(in Vec3<T> a, in Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        var result = As256ForAdd(in a) + As256ForAdd(in b);
        return BitCast<Parts<T>, Vec3<T>>(new Parts<T> { XY = result.GetLower(), Z = result.GetUpper().ToScalar() });
    }

    [MethodImpl(AggressiveInlining)]
    private static Vector256<T> As256ForAdd<T>(in Vec3<T> v)
        where T : unmanaged, INumber<T>
    {
        var xy = Unsafe.As<Vec2<T>, Vector128<T>>(ref Unsafe.As<Vec3<T>, Vec2<T>>(ref AsRef(in v)));

        return xy.ToVector256Unsafe().WithUpper(Vector128.CreateScalar(v.Z));

        //return Vector256.Create(xy, Vector128.CreateScalarUnsafe(v.Z));
    }

    [MethodImpl(AggressiveInlining)]
    public static bool LessOrEqual<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.LessThanOrEqualAll(a.As128(), b.As128());

        if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            return Vector256.LessThanOrEqualAll(a.As256(), b.As256());*/

        return a.X <= b.X && a.Y <= b.Y && a.Z <= b.Z;
    }

    [MethodImpl(AggressiveInlining)]
    public static bool GreaterOrEqual<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.GreaterThanOrEqualAll(a.As128(), b.As128());

        if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            return Vector256.GreaterThanOrEqualAll(a.As256(), b.As256());*/

        return a.X >= b.X && a.Y >= b.Y && a.Z >= b.Z;
    }

    [MethodImpl(AggressiveInlining)]
    public static bool Less<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.LessThanAll(a.As128(), b.As128());

        if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            return Vector256.LessThanAll(a.As256(), b.As256());*/

        return a.X < b.X && a.Y < b.Y && a.Z < b.Z;
    }

    [MethodImpl(AggressiveInlining)]
    public static bool Greater<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.GreaterThanAll(a.As128(), b.As128());

        if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            return Vector256.GreaterThanAll(a.As256(), b.As256());*/

        return a.X > b.X && a.Y > b.Y && a.Z > b.Z;
    }

    [MethodImpl(AggressiveInlining)]
    public static bool Equal<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return a.As128() == b.As128();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return a.As256() == b.As256();

        return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
    }

    [MethodImpl(AggressiveInlining)]
    public static bool Equal<T>(Vec3<T> a, Vec3<T> b, T eps)
        where T : unmanaged, IFloatingPoint<T>
    {
        return T.Abs(a.X - b.X) <= eps && T.Abs(a.Y - b.Y) <= eps && T.Abs(a.Z - b.Z) <= eps;
    }

    [MethodImpl(AggressiveInlining)]
    public static bool NotEqual<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return a.As128() != b.As128();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return a.As256() != b.As256();

        return a.X != b.X && a.Y != b.Y && a.Z != b.Z;
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Add<T>(Vec3<T> v, T n)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (v.As128() + Vector128.Create(n)).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return (v.As256() + Vector256.Create(n)).Vec3();

        return new(v.X + n, v.Y + n, v.Z + n);
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Subtract<T>(Vec3<T> v, T n)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (v.As128() - Vector128.Create(n)).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return (v.As256() - Vector256.Create(n)).Vec3();

        return new(v.X - n, v.Y - n, v.Z - n);
    }

    //[MethodImpl(AggressiveInlining)]
    //public static Vec3<T> Add<T>(Vec3<T> a, Vec3<T> b)
    //    where T : unmanaged, INumber<T>
    //{
    //    if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
    //        return (a.As128() + b.As128()).Vec3();

    //    //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
    //    //    return (a.As256() + b.As256()).Vec3();

    //    return new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    //}

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Subtract<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (a.As128() - b.As128()).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return (a.As256() - b.As256()).Vec3();

        return new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Multiply<T>(Vec3<T> v, T n)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (v.As128() * n).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return (v.As256() * n).Vec3();

        return new(v.X * n, v.Y * n, v.Z * n);
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Divide<T>(Vec3<T> v, T n)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (v.As128() / n).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return (v.As256() / n).Vec3();

        return new(v.X / n, v.Y / n, v.Z / n);
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Multiply<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (a.As128() * b.As128()).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return (a.As256() * b.As256()).Vec3();

        return new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Divide<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return (a.As128() / b.As128Div()).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return (a.As256() / b.As256One()).Vec3();

        return new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
    }

    [MethodImpl(AggressiveInlining)]
    public static T Sum<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.Sum(v.As128());

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return Vector256.Sum(v.As256());

        return v.X + v.Y + v.Z;
    }

    [MethodImpl(AggressiveInlining)]
    public static T Dot<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.Dot(a.As128(), b.As128());

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return Vector256.Dot(a.As256(), b.As256());

        return Sum(a * b);
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Min<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.Min(a.As128(), b.As128()).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return Vector256.Min(a.As256(), b.As256()).Vec3();

        return new(T.Min(a.X, b.X), T.Min(a.Y, b.Y), T.Min(a.Z, b.Z));
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Max<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.Max(a.As128(), b.As128()).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return Vector256.Max(a.As256(), b.As256()).Vec3();

        return new(T.Max(a.X, b.X), T.Max(a.Y, b.Y), T.Max(a.Z, b.Z));
    }

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Clamp<T>(Vec3<T> v, Vec3<T> min, Vec3<T> max)
        where T : unmanaged, INumber<T>
    {
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            return Vector128.Clamp(v.As128(), min.As128(), max.As128()).Vec3();

        //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
        //    return Vector256.Clamp(v.As256(), min.As256(), max.As256()).Vec3();

        return Min(max, Max(v, min));
    }

    // VectorNNN.Lerp<T> should exist, isn't?
    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Lerp<T>(Vec3<T> a, Vec3<T> b, T am)
        where T : unmanaged, INumber<T>
            => (a * (T.One - am)) + (b * am);

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T> Cross<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
            => new((a.Y * b.Z) - (a.Z * b.Y), (a.Z * b.X) - (a.X * b.Z), (a.X * b.Y) - (a.Y * b.X));

    [MethodImpl(AggressiveInlining)]
    public static T LengthSquared<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>
            => Dot(v, v);

    [MethodImpl(AggressiveInlining)]
    public static T DistanceSquared<T>(Vec3<T> a, Vec3<T> b)
        where T : unmanaged, INumber<T>
            => LengthSquared(a - b);

    [MethodImpl(AggressiveInlining)]
    public static Vec3<T2> As<T, T2>(Vec3<T> v)
        where T : unmanaged, INumber<T>
        where T2 : unmanaged, INumber<T2>
    {
        return new Vec3<T2>(
            T2.CreateTruncating(v.X),
            T2.CreateTruncating(v.Y),
            T2.CreateTruncating(v.Z));
    }

    #region Sign
    extension<T>(Vec3<T>)
       where T : unmanaged, INumber<T>, ISignedNumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public static Vec3<T> operator -(Vec3<T> v)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (-v.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (-v.As256()).Vec3();

            return new(-v.X, -v.Y, -v.Z);
        }
    }

    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>, ISignedNumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Abs()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Abs(v.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Abs(v.As256()).Vec3();

            return new(T.Abs(v.X), T.Abs(v.Y), T.Abs(v.Z));
        }
    }
    #endregion

    #region Root
    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public T Length() => T.Sqrt(LengthSquared(v));

        [MethodImpl(AggressiveInlining)]
        public T Distance(Vec3<T> b) => T.Sqrt(DistanceSquared(v, b));

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Normalize() => v / Length(v);

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> SquareRoot()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sqrt(v.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Sqrt(v.As256()).Vec3();

            return new(T.Sqrt(v.X), T.Sqrt(v.Y), T.Sqrt(v.Z));
        }
    }
    #endregion

    #region Trigonometric
    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Sin()
        {
            if (typeof(T) == typeof(float) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sin(v.As128().AsSingle()).As<float, T>().Vec3();

            //if (typeof(T) == typeof(double) && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Sin(v.As256().AsDouble()).As<double, T>().Vec3();

            return new(T.Sin(v.X), T.Sin(v.Y), T.Sin(v.Z));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Cos()
        {
            if (typeof(T) == typeof(float) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Cos(v.As128().AsSingle()).As<float, T>().Vec3();

            //if (typeof(T) == typeof(double) && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Cos(v.As256().AsDouble()).As<double, T>().Vec3();

            return new(T.Cos(v.X), T.Cos(v.Y), T.Cos(v.Z));
        }
    }
    #endregion

    #region Constants
    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>, IFloatingPointConstants<T>
    {
        public static Vec3<T> E
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.E.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.E.Vec3();

                return new(T.E);
            }
        }

        public static Vec3<T> Pi
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Pi.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.Pi.Vec3();

                return new(T.Pi);
            }
        }

        public static Vec3<T> Tau
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Tau.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.Tau.Vec3();

                return new(T.Tau);
            }
        }
    }

    extension<T>(Vec3<T> v)
        where T : unmanaged, IFloatingPointIeee754<T>
    {
        public static Vec3<T> NaN
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NaN.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.NaN.Vec3();

                return new(T.NaN);
            }
        }

        public static Vec3<T> PositiveInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.PositiveInfinity.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.PositiveInfinity.Vec3();

                return new(T.PositiveInfinity);
            }
        }

        public static Vec3<T> NegativeInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NegativeInfinity.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.NegativeInfinity.Vec3();

                return new(T.NegativeInfinity);
            }
        }
    }
    #endregion
}
