namespace System.Numerics;

public static class Quat
{
    [MethodImpl(AggressiveInlining)]
    public static Quat<T2> As<T, T2>(Quat<T> q)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
        where T2 : unmanaged, IFloatingPoint<T2>, IRootFunctions<T2>, ITrigonometricFunctions<T2>
            => Vec4.As<T, T2>(q.Vec4()).Quat();

    extension<T>(Quat<T> q)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Quat<T> Add(T n) => Vec4.Add(q.Vec4(), n).Quat();

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Subtract(T n) => Vec4.Subtract(q.Vec4(), n).Quat();

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Multiply(T n) => Vec4.Multiply(q.Vec4(), n).Quat();

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Divide(T n) => Vec4.Divide(q.Vec4(), n).Quat();

        [MethodImpl(AggressiveInlining)]
        public T Length() => Vec4.Length(q.Vec4());

        [MethodImpl(AggressiveInlining)]
        public T LengthSquared() => Vec4.LengthSquared(q.Vec4());

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Normalize() => Vec4.Normal(q.Vec4()).Quat();

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Conjugate()
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector128.IsHardwareAccelerated))
            {
                return Quat<T>.Conjugate(q);
            }
            return new(-q.X, -q.Y, -q.Z, q.W);
        }

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Inverse(T eps)
        {
            var conjugate = Conjugate(q);
            var lengthSquared = LengthSquared(q);

            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector128.IsHardwareAccelerated))
            {
                return Quat<T>.Inverse(conjugate.Vec4(), lengthSquared, eps);
            }
            var c = T.One / lengthSquared;

            if (T.IsInfinity(c))
                return Quat<T>.Zero;

            return conjugate * c;
        }
    }

    extension<T>(Quat<T> a)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool Equal(Quat<T> b) => Vec4.Equal(a.Vec4(), b.Vec4());

        [MethodImpl(AggressiveInlining)]
        public bool Equal(Quat<T> b, T eps) => Vec4.Equal(a.Vec4(), b.Vec4(), eps);

        [MethodImpl(AggressiveInlining)]
        public bool NotEqual(Quat<T> b) => Vec4.NotEqual(a.Vec4(), b.Vec4());

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Add(Quat<T> b) => Vec4.Add(a.Vec4(), b.Vec4()).Quat();

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Subtract(Quat<T> b) => Vec4.Subtract(a.Vec4(), b.Vec4()).Quat();

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Multiply(Quat<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated))
            {
                return Quat<T>.Multiply(a, b);
            }
            var c = b * a.W;
            var d = b * a.X;
            var e = b * a.Y;
            var f = b * a.Z;

            return new(c.X + d.W + e.Z - f.Y,
                       c.Y - d.Z + e.W + f.X,
                       c.Z + d.Y - e.X + f.W,
                       c.W - d.X - e.Y - f.Z);
        }

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Divide(Quat<T> b, T eps) => Multiply(a, Inverse(b, eps));

        [MethodImpl(AggressiveInlining)]
        public T Dot(Quat<T> b) => Vec4.Dot(a.Vec4(), b.Vec4());

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Lerp(Quat<T> b, T am)
        {
            var (av, bv) = (a.Vec4(), b.Vec4());

            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector128.IsHardwareAccelerated))
            {
                return Quat<T>.Lerp(av, bv, am);
            }

            var v = Vec4.Dot(av, bv) >= T.Zero
                ? Vec4.Lerp(av, bv, am)
                : Vec4.Lerp(av, -bv, am);

            return Vec4.Normal(v).Quat();
        }

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Slerp(Quat<T> b, T amount, T eps)
        {
            T cosω = a.Dot(b), sign = T.One, sa, sb;

            if (T.IsNegative(cosω))
            {
                cosω = -cosω;
                sign = -sign;
            }

            if (cosω > eps)
            {
                sa = T.One - amount;
                sb = amount * sign;
            }
            else
            {
                T ω = T.Acos(cosω), inv = T.One / T.Sin(ω);

                sa = T.Sin((T.One - amount) * ω) * inv;
                sb = T.Sin(amount * ω) * inv * sign;
            }
            return (a * sa) + (b * sb);
        }

        [MethodImpl(AggressiveInlining)]
        public static Quat<T> AxisAngle(Vec3<T> axis, T angle)
        {
            var (s, c) = T.SinCos(angle * T.CreateChecked(0.5)); // T.Half should exist
            return new(axis * s, c);
        }

        [Obsolete("vectorize")]
        [MethodImpl(AggressiveInlining)]
        public static Quat<T> Rotation(Mat44<T> m)
        {
            T root, c, h = T.CreateChecked(0.5),

            b = m.X.X + m.Y.Y + m.Z.Z;

            if (b > T.Zero)
            {
                root = T.Sqrt(b + T.One); c = h / root;

                return new((m.Y.Z - m.Z.Y) * c,
                           (m.Z.X - m.X.Z) * c,
                           (m.X.Y - m.Y.X) * c,
                            root * h);
            }

            if (m.X.X >= m.Y.Y && m.X.X >= m.Z.Z)
            {
                root = T.Sqrt(T.One + m.X.X - m.Y.Y - m.Z.Z); c = h / root;

                return new(root * h,
                          (m.X.Y + m.Y.X) * c,
                          (m.X.Z + m.Z.X) * c,
                          (m.Y.Z - m.Z.Y) * c);
            }

            if (m.Y.Y >= m.Z.Z)
            {
                root = T.Sqrt(T.One + m.Y.Y - m.X.X - m.Z.Z); c = h / root;

                return new((m.Y.X + m.X.Y) * c,
                            root * h,
                           (m.Z.Y + m.Y.Z) * c,
                           (m.Z.X - m.X.Z) * c);
            }
            root = T.Sqrt(T.One + m.Z.Z - m.X.X - m.Y.Y); c = h / root;

            return new((m.Z.X + m.X.Z) * c,
                       (m.Z.Y + m.Y.Z) * c,
                        root * h,
                       (m.X.Y - m.Y.Z) * c);
        }

        [Obsolete("vectorize")]
        [MethodImpl(AggressiveInlining)]
        public static Quat<T> YawPitchRoll(T yaw, T pitch, T roll)
        {
            var h = T.CreateChecked(0.5); // T.Half should exist

            var (sy, cy) = T.SinCos(yaw * h);
            var (sp, cp) = T.SinCos(pitch * h);
            var (sr, cr) = T.SinCos(roll * h);

            return new((cy * sp * cr) + (sy * cp * sr),
                       (sy * cp * cr) - (cy * sp * sr),
                       (cy * cp * sr) - (sy * sp * cr),
                       (cy * cp * cr) + (sy * sp * sr));
        }
    }

    extension<T>(Quat<T> q)
        where T : unmanaged, IFloatingPointIeee754<T>, IMinMaxValue<T>
    {
        [MethodImpl(AggressiveInlining)]
        public static Quat<T> operator /(Quat<T> a, Quat<T> b) => Divide(a, b);

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Divide(Quat<T> b) => Multiply(q, Inverse(b));

        [MethodImpl(AggressiveInlining)]
        public Quat<T> Inverse() => Inverse(q, T.BitIncrement(T.One) - T.One);
    }

    extension<T>(Quat<T> a)
        where T : unmanaged, IFloatingPointIeee754<T>, IMinMaxValue<T>
    {
        [MethodImpl(AggressiveInlining)]
        public Quat<T> Slerp(Quat<T> b, T am) => Slerp(a, b, am, T.BitDecrement(T.One));
    }
}
