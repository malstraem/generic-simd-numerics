namespace System.Numerics;

#pragma warning disable IDE0022, IDE0024, IDE0027

public static class Vec3
{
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

    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Add(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() + Vector128.Create(n)).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (v.As256() + Vector256.Create(n)).Vec3();

            return new(v.X + n, v.Y + n, v.Z + n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Subtract(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() - Vector128.Create(n)).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (v.As256() - Vector256.Create(n)).Vec3();

            return new(v.X - n, v.Y - n, v.Z - n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Multiply(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() * n).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (v.As256() * n).Vec3();

            return new(v.X * n, v.Y * n, v.Z * n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Divide(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() / n).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (v.As256() / n).Vec3();

            return new(v.X / n, v.Y / n, v.Z / n);
        }

        [MethodImpl(AggressiveInlining)]
        public T Sum()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sum(v.As128());

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Sum(v.As256());

            return v.X + v.Y + v.Z;
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Clamp(Vec3<T> min, Vec3<T> max)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Clamp(v.As128(), min.As128(), max.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Clamp(v.As256(), min.As256(), max.As256()).Vec3();

            return Min(max, Max(v, min));
        }

        [MethodImpl(AggressiveInlining)]
        public T LengthSquared() => Dot(v, v);
    }

    extension<T>(Vec3<T> a)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool LessOrEqual(Vec3<T> b)
        {
            /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanOrEqualAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.LessThanOrEqualAll(a.As256(), b.As256());*/

            return a.X <= b.X && a.Y <= b.Y && a.Z <= b.Z;
        }

        [MethodImpl(AggressiveInlining)]
        public bool GreaterOrEqual(Vec3<T> b)
        {
            /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.GreaterThanOrEqualAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.GreaterThanOrEqualAll(a.As256(), b.As256());*/

            return a.X >= b.X && a.Y >= b.Y && a.Z >= b.Z;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Less(Vec3<T> b)
        {
            /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.LessThanAll(a.As256(), b.As256());*/

            return a.X < b.X && a.Y < b.Y && a.Z < b.Z;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Greater(Vec3<T> b)
        {
            /*if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.GreaterThanAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.GreaterThanAll(a.As256(), b.As256());*/

            return a.X > b.X && a.Y > b.Y && a.Z > b.Z;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Equal(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return a.As128() == b.As128();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return a.As256() == b.As256();

            return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        }

        [MethodImpl(AggressiveInlining)]
        public bool NotEqual(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return a.As128() != b.As128();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return a.As256() != b.As256();

            return a.X != b.X && a.Y != b.Y && a.Z != b.Z;
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Add(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() + b.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (a.As256() + b.As256()).Vec3();

            return new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Subtract(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() - b.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (a.As256() - b.As256()).Vec3();

            return new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Multiply(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() * b.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (a.As256() * b.As256()).Vec3();

            return new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Divide(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() / b.As128Div()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return (a.As256() / b.As256Div()).Vec3();

            return new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Min(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Min(a.As128(), b.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Min(a.As256(), b.As256()).Vec3();

            return new(T.Min(a.X, b.X), T.Min(a.Y, b.Y), T.Min(a.Z, b.Z));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Max(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Max(a.As128(), b.As128()).Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Max(a.As256(), b.As256()).Vec3();

            return new(T.Max(a.X, b.X), T.Max(a.Y, b.Y), T.Max(a.Z, b.Z));
        }

        [MethodImpl(AggressiveInlining)]
        public T Dot(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Dot(a.As128(), b.As128());

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Dot(a.As256(), b.As256());

            return Sum(a * b);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Lerp(Vec3<T> b, T am) => (a * (T.One - am)) + (b * am);

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Cross(Vec3<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
            {
                var (c, d) = (a.Vec4(), b.Vec4());

                c = c.YZXW * d.ZXYW;
                d = c.ZXYW.EstimateNegated(d.YZXW, c);
                // not optimal asm
                return d.Vec3();
            }
            return new((a.Y * b.Z) - (a.Z * b.Y),
                       (a.Z * b.X) - (a.X * b.Z),
                       (a.X * b.Y) - (a.Y * b.X));
        }

        [MethodImpl(AggressiveInlining)]
        public T DistanceSquared(Vec3<T> b) => LengthSquared(a - b);
    }

    extension<T>(Vec3<T> a)
        where T : unmanaged, IFloatingPoint<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool Equal(Vec3<T> b, T eps)
        {
            return T.Abs(a.X - b.X) <= eps && T.Abs(a.Y - b.Y) <= eps && T.Abs(a.Z - b.Z) <= eps;
        }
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

    extension<T>(Vec3<T> a)
        where T : unmanaged, INumber<T>, IRootFunctions<T>
    {
        public T Distance(Vec3<T> b) => T.Sqrt(DistanceSquared(a, b));
    }
    #endregion

    #region Trigonometric
    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec3<T> DegreesToRadians()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.DegreesToRadians(v.As128().AsSingle()).As<float, T>().Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.DegreesToRadians(v.As256().AsDouble()).As<double, T>().Vec3();

            return new(T.DegreesToRadians(v.X), T.DegreesToRadians(v.Y), T.DegreesToRadians(v.Z));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> RadiansToDegrees()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.RadiansToDegrees(v.As128().AsSingle()).As<float, T>().Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.RadiansToDegrees(v.As256().AsDouble()).As<double, T>().Vec3();

            return new(T.RadiansToDegrees(v.X), T.RadiansToDegrees(v.Y), T.RadiansToDegrees(v.Z));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Sin()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sin(v.As128().AsSingle()).As<float, T>().Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Sin(v.As256().AsDouble()).As<double, T>().Vec3();

            return new(T.Sin(v.X), T.Sin(v.Y), T.Sin(v.Z));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec3<T> Cos()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Cos(v.As128().AsSingle()).As<float, T>().Vec3();

            //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
            //    return Vector256.Cos(v.As256().AsDouble()).As<double, T>().Vec3();

            return new(T.Cos(v.X), T.Cos(v.Y), T.Cos(v.Z));
        }
    }
    #endregion

    #region Constants
    extension<T>(Vec3<T>)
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

    extension<T>(Vec3<T>)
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
