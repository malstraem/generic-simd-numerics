namespace System.Numerics;

public static partial class Vec4
{
    [MethodImpl(AggressiveInlining)]
    public static Vec4<T2> As<T, T2>(Vec4<T> v)
        where T : unmanaged, INumber<T>
        where T2 : unmanaged, INumber<T2>
    {
        if (SizeOf<T>() == 4)
            return Vec4<T>.Convert32<T2>(v);

        if (SizeOf<T>() == 8)
            return Vec4<T>.Convert64<T2>(v);

        return Vec4<T>.ConvertScalar<T2>(v);
    }

    extension<T>(Vec4<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Add(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() + Vector128.Create(n)).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (v.As256() + Vector256.Create(n)).Vec4();

            return new(v.X + n, v.Y + n, v.Z + n, v.W + n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Subtract(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() - Vector128.Create(n)).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (v.As256() - Vector256.Create(n)).Vec4();

            return new(v.X - n, v.Y - n, v.Z - n, v.W - n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Multiply(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() * n).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (v.As256() * n).Vec4();

            return new(v.X * n, v.Y * n, v.Z * n, v.W * n);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Divide(T n)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (v.As128() / n).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (v.As256() / n).Vec4();

            return new(v.X / n, v.Y / n, v.Z / n, v.W / n);
        }

        [MethodImpl(AggressiveInlining)]
        public T Sum()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sum(v.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Sum(v.As256());

            return v.X + v.Y + v.Z + v.W;
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Clamp(Vec4<T> min, Vec4<T> max)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Clamp(v.As128(), min.As128(), max.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Clamp(v.As256(), min.As256(), max.As256()).Vec4();

            return Min(max, Max(v, min));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Transform(Mat44<T> m)
        {
            Vec4<T> t;

            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated))
            {
                v.Broadcast(out var x, out var y, out var z, out var w);

                t = m.X * x;

                t = m.Y.Estimate(y, t);
                t = m.Z.Estimate(z, t);
                t = m.W.Estimate(w, t);
            }
            else
            {
                t = m.X * v.X;

                t += m.Y * v.Y;
                t += m.Z * v.Z;
                t += m.W * v.W;
            }
            return t;
        }

        [MethodImpl(AggressiveInlining)]
        public T LengthSquared() => Dot(v, v);
    }

    extension<T>(Vec4<T> a)
       where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool LessOrEqual(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanOrEqualAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.LessThanOrEqualAll(a.As256(), b.As256());

            return a.X <= b.X && a.Y <= b.Y && a.Z <= b.Z && a.W <= b.W;
        }

        [MethodImpl(AggressiveInlining)]
        public bool GreaterOrEqual(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.GreaterThanOrEqualAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.GreaterThanOrEqualAll(a.As256(), b.As256());

            return a.X >= b.X && a.Y >= b.Y && a.Z >= b.Z && a.W >= b.W;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Less(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.LessThanAll(a.As256(), b.As256());

            return a.X < b.X && a.Y < b.Y && a.Z < b.Z && a.W < b.W;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Greater(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.GreaterThanAll(a.As128(), b.As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.GreaterThanAll(a.As256(), b.As256());

            return a.X > b.X && a.Y > b.Y && a.Z > b.Z && a.W > b.W;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Equal(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return a.As128() == b.As128();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return a.As256() == b.As256();

            return a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
        }

        [MethodImpl(AggressiveInlining)]
        public bool NotEqual(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return a.As128() != b.As128();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return a.As256() != b.As256();

            return a.X != b.X && a.Y != b.Y && a.Z != b.Z && a.W != b.W;
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Add(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() + b.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (a.As256() + b.As256()).Vec4();

            return new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Subtract(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() - b.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (a.As256() - b.As256()).Vec4();

            return new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Multiply(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() * b.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (a.As256() * b.As256()).Vec4();

            return new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Divide(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (a.As128() / b.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (a.As256() / b.As256()).Vec4();

            return new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
        }

        [MethodImpl(AggressiveInlining)]
        public T Dot(Vec4<T> b)
        {
            // Dot call produce more asm currently

            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sum((a * b).As128());

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Sum((a * b).As256());

            return Sum(a * b);
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Min(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Min(a.As128(), b.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Min(a.As256(), b.As256()).Vec4();

            return new(T.Min(a.X, b.X), T.Min(a.Y, b.Y), T.Min(a.Z, b.Z), T.Min(a.W, b.W));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Max(Vec4<T> b)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Max(a.As128(), b.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Max(a.As256(), b.As256()).Vec4();

            return new(T.Max(a.X, b.X), T.Max(a.Y, b.Y), T.Max(a.Z, b.Z), T.Max(a.W, b.W));
        }

        // VectorNNN.Lerp<T> should exist, isn't?
        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Lerp(Vec4<T> b, T am) => (a * (T.One - am)) + (b * am);

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Cross(Vec4<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated))
            {
                var c = a.YZXW * b.ZXYW;
                var d = a.ZXYW.EstimateNegated(b.YZXW, c);

                return d.Insert(3, 3, c);
            }
            return new((a.Y * b.Z) - (a.Z * b.Y),
                       (a.Z * b.X) - (a.X * b.Z),
                       (a.X * b.Y) - (a.Y * b.X),
                        a.W * b.W);
        }

        [MethodImpl(AggressiveInlining)]
        public T DistanceSquared(Vec4<T> b) => LengthSquared(a - b);
    }

    extension<T>(Vec4<T>)
        where T : unmanaged, IFloatingPoint<T>
    {
        [MethodImpl(AggressiveInlining)]
        public static bool Equal(Vec4<T> a, Vec4<T> b, T eps)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.LessThanOrEqualAll(Vector128.Abs(a.As128() - b.As128()), Vector128.Create(eps));

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.LessThanOrEqualAll(Vector256.Abs(a.As256() - b.As256()), Vector256.Create(eps));

            return T.Abs(a.X - b.X) <= eps && T.Abs(a.Y - b.Y) <= eps && T.Abs(a.Z - b.Z) <= eps && T.Abs(a.W - b.W) <= eps;
        }
    }

    #region Sign
    extension<T>(Vec4<T>)
        where T : unmanaged, INumber<T>, ISignedNumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public static Vec4<T> operator -(Vec4<T> v)
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return (-v.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return (-v.As256()).Vec4();

            return new(-v.X, -v.Y, -v.Z, -v.W);
        }
    }

    extension<T>(Vec4<T> v)
        where T : unmanaged, INumber<T>, ISignedNumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Abs()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Abs(v.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Abs(v.As256()).Vec4();

            return new(T.Abs(v.X), T.Abs(v.Y), T.Abs(v.Z), T.Abs(v.W));
        }
    }
    #endregion

    #region Root
    extension<T>(Vec4<T> v)
        where T : unmanaged, INumber<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public T Length() => T.Sqrt(LengthSquared(v));

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Normalize() => v / Length(v);

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> SquareRoot()
        {
            if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sqrt(v.As128()).Vec4();

            if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Sqrt(v.As256()).Vec4();

            return new(T.Sqrt(v.X), T.Sqrt(v.Y), T.Sqrt(v.Z), T.Sqrt(v.W));
        }
    }

    extension<T>(Vec4<T> a)
        where T : unmanaged, INumber<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public T Distance(Vec4<T> b) => T.Sqrt(DistanceSquared(a, b));
    }
    #endregion

    #region Trigonometric
    extension<T>(Vec4<T> v)
        where T : unmanaged, INumber<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Vec4<T> DegreesToRadians()
        {
            if (typeof(T) == typeof(float) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.DegreesToRadians(v.As128().AsSingle()).As<float, T>().Vec4();

            if (typeof(T) == typeof(double) && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.DegreesToRadians(v.As256().AsDouble()).As<double, T>().Vec4();

            return new(T.DegreesToRadians(v.X), T.DegreesToRadians(v.Y), T.DegreesToRadians(v.Z), T.DegreesToRadians(v.W));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> RadiansToDegrees()
        {
            if (typeof(T) == typeof(float) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.RadiansToDegrees(v.As128().AsSingle()).As<float, T>().Vec4();

            if (typeof(T) == typeof(double) && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.RadiansToDegrees(v.As256().AsDouble()).As<double, T>().Vec4();

            return new(T.RadiansToDegrees(v.X), T.RadiansToDegrees(v.Y), T.RadiansToDegrees(v.Z), T.RadiansToDegrees(v.W));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Sin()
        {
            if (typeof(T) == typeof(float) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Sin(v.As128().AsSingle()).As<float, T>().Vec4();

            if (typeof(T) == typeof(double) && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Sin(v.As256().AsDouble()).As<double, T>().Vec4();

            return new(T.Sin(v.X), T.Sin(v.Y), T.Sin(v.Z), T.Sin(v.W));
        }

        [MethodImpl(AggressiveInlining)]
        public Vec4<T> Cos()
        {
            if (typeof(T) == typeof(float) && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                return Vector128.Cos(v.As128().AsSingle()).As<float, T>().Vec4();

            if (typeof(T) == typeof(double) && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                return Vector256.Cos(v.As256().AsDouble()).As<double, T>().Vec4();

            return new(T.Cos(v.X), T.Cos(v.Y), T.Cos(v.Z), T.Cos(v.W));
        }
    }
    #endregion

    #region Constants
    extension<T>(Vec4<T>)
        where T : unmanaged, INumber<T>, IFloatingPointConstants<T>
    {
        public static Vec4<T> E
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.E.Vec4();

                if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                    return Vector256<T>.E.Vec4();

                return new(T.E);
            }
        }

        public static Vec4<T> Pi
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Pi.Vec4();

                if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                    return Vector256<T>.Pi.Vec4();

                return new(T.Pi);
            }
        }

        public static Vec4<T> Tau
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Tau.Vec4();

                if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                    return Vector256<T>.Tau.Vec4();

                return new(T.Tau);
            }
        }
    }

    extension<T>(Vec4<T>)
        where T : unmanaged, IFloatingPointIeee754<T>
    {
        public static Vec4<T> NaN
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NaN.Vec4();

                if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                    return Vector256<T>.NaN.Vec4();

                return new(T.NaN);
            }
        }

        public static Vec4<T> PositiveInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.PositiveInfinity.Vec4();

                if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                    return Vector256<T>.PositiveInfinity.Vec4();

                return new(T.PositiveInfinity);
            }
        }

        public static Vec4<T> NegativeInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NegativeInfinity.Vec4();

                if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                    return Vector256<T>.NegativeInfinity.Vec4();

                return new(T.NegativeInfinity);
            }
        }
    }
    #endregion
}
