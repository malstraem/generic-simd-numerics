namespace System.Numerics;

#pragma warning disable IDE0022

public static class Vec2
{
    [MethodImpl(AggressiveInlining)]
    public static Vec2<T2> As<T, T2>(Vec2<T> v)
        where T : unmanaged, INumber<T>
        where T2 : unmanaged, INumber<T2>
    {
        if (SizeOf<T>() == 4)
            return Vec2<T>.Convert32<T2>(v);

        if (SizeOf<T>() == 8)
            return Vec2<T>.Convert64<T2>(v);

        return Vec2<T>.ConvertScalar<T2>(v);
    }

    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Add(T n)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() + Vector128.Create(n)).Vec2();

            return new(v.X + n, v.Y + n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Subtract(T n)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() - Vector128.Create(n)).Vec2();

            return new(v.X - n, v.Y - n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Multiply(T n)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() * n).Vec2();

            return new(v.X * n, v.Y * n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Divide(T n)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() / n).Vec2();

            return new(v.X / n, v.Y / n);
        }

        [MethodImpl(AggressiveInlining)]
        public T Sum()
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sum(v.As128());

            return v.X + v.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Clamp(Vec2<T> min, Vec2<T> max)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Clamp(v.As128(), min.As128(), max.As128()).Vec2();

            return Min(max, Max(v, min));
        }

        [MethodImpl(AggressiveInlining)]
        public T LengthSquared() => Dot(v, v);
    }

    extension<T>(Vec2<T> a)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool LessOrEqual(Vec2<T> b)
        {
            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanOrEqualAll(a.As128(), b.As128());

            return a.X <= b.X && a.Y <= b.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public bool GreaterOrEqual(Vec2<T> b)
        {
            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.GreaterThanOrEqualAll(a.As128(), b.As128());

            return a.X >= b.X && a.Y >= b.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Less(Vec2<T> b)
        {
            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanAll(a.As128(), b.As128());

            return a.X < b.X && a.Y < b.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Greater(Vec2<T> b)
        {
            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.GreaterThanAll(a.As128(), b.As128());

            return a.X > b.X && a.Y > b.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Equal(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return a.As128() == b.As128();

            return a.X == b.X && a.Y == b.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public bool NotEqual(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return a.As128() != b.As128();

            return a.X != b.X && a.Y != b.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Add(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() + b.As128()).Vec2();

            return new(a.X + b.X, a.Y + b.Y);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Subtract(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() - b.As128()).Vec2();

            return new(a.X - b.X, a.Y - b.Y);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Multiply(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() * b.As128()).Vec2();

            return new(a.X * b.X, a.Y * b.Y);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Divide(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() / b.As128Div()).Vec2();

            return new(a.X / b.X, a.Y / b.Y);
        }

        [MethodImpl(AggressiveInlining)]
        public T Dot(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Dot(a.As128(), b.As128());

            return Sum(a * b);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Min(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Min(a.As128(), b.As128()).Vec2();

            return new(T.Min(a.X, b.X), T.Min(a.Y, b.Y));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Max(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Max(a.As128(), b.As128()).Vec2();

            return new(T.Max(a.X, b.X), T.Max(a.Y, b.Y));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Lerp(Vec2<T> b, T am) => (a * (T.One - am)) + (b * am);

        [MethodImpl(AggressiveInlining)]
        public T Cross(Vec2<T> b)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                // not optimal asm
                var c = a * b.YX;
                c -= c.YX;
                return c.As128()[0];
            }
            return (a.X * b.Y) - (a.Y * b.X);
        }

        [MethodImpl(AggressiveInlining)]
        public T DistanceSquared(Vec2<T> b) => LengthSquared(a - b);
    }

    extension<T>(Vec2<T> a)
        where T : unmanaged, IFloatingPoint<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool Equal(Vec2<T> b, T eps)
        {
            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanOrEqualAll(Vector128.Abs(a.As128() - b.As128()), Vector128.Create(eps));

            return T.Abs(a.X - b.X) <= eps && T.Abs(a.Y - b.Y) <= eps;
        }
    }

    #region Sign
    extension<T>(Vec2<T>)
       where T : unmanaged, INumber<T>, ISignedNumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public static Vec2<T> operator -(Vec2<T> v)
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (-v.As128()).Vec2();

            return new(-v.X, -v.Y);
        }
    }

    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>, ISignedNumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Abs()
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Abs(v.As128()).Vec2();

            return new(T.Abs(v.X), T.Abs(v.Y));
        }
    }
    #endregion

    #region Root
    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public T Length() => T.Sqrt(LengthSquared(v));

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Normal() => v / Length(v);

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Sqrt()
        {
            if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sqrt(v.As128()).Vec2();

            return new(T.Sqrt(v.X), T.Sqrt(v.Y));
        }
    }

    extension<T>(Vec2<T> a)
        where T : unmanaged, INumber<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public T Distance(Vec2<T> b) => T.Sqrt(DistanceSquared(a, b));
    }
    #endregion

    #region Trigonometric
    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec2<T> DegreesToRadians()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.DegreesToRadians(v.As128().AsSingle()).As<float, T>().Vec2();

            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.DegreesToRadians(v.As128().AsDouble()).As<double, T>().Vec2();

            return new(T.DegreesToRadians(v.X), T.DegreesToRadians(v.Y));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> RadiansToDegrees()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.RadiansToDegrees(v.As128().AsSingle()).As<float, T>().Vec2();

            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.RadiansToDegrees(v.As128().AsDouble()).As<double, T>().Vec2();

            return new(T.RadiansToDegrees(v.X), T.RadiansToDegrees(v.Y));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Sin()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sin(v.As128().AsSingle()).As<float, T>().Vec2();

            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sin(v.As128().AsDouble()).As<double, T>().Vec2();

            return new(T.Sin(v.X), T.Sin(v.Y));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec2<T> Cos()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Cos(v.As128().AsSingle()).As<float, T>().Vec2();

            if (SizeOf<T>() == 8 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Cos(v.As128().AsDouble()).As<double, T>().Vec2();

            return new(T.Cos(v.X), T.Cos(v.Y));
        }
    }
    #endregion

    #region Constants
    extension<T>(Vec2<T>)
        where T : unmanaged, INumber<T>, IFloatingPointConstants<T>
    {
        public static Vec2<T> E
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.E.Vec2();

                return new(T.E);
            }
        }

        public static Vec2<T> Pi
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Pi.Vec2();

                return new(T.Pi);
            }
        }

        public static Vec2<T> Tau
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Tau.Vec2();

                return new(T.Tau);
            }
        }
    }

    extension<T>(Vec2<T>)
        where T : unmanaged, IFloatingPointIeee754<T>
    {
        public static Vec2<T> NaN
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NaN.Vec2();

                return new(T.NaN);
            }
        }

        public static Vec2<T> PositiveInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.PositiveInfinity.Vec2();

                return new(T.PositiveInfinity);
            }
        }

        public static Vec2<T> NegativeInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if ((SizeOf<T>() == 4 || SizeOf<T>() == 8) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NegativeInfinity.Vec2();

                return new(T.NegativeInfinity);
            }
        }
    }
    #endregion
}
