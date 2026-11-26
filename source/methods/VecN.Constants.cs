namespace System.Numerics;

#pragma warning disable IDE0027

public static class VecNConstants
{
    extension<T>(Vec4<T> v)
        where T : unmanaged, INumber<T>, IFloatingPointConstants<T>
    {
        public Vec4<T> E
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

        public Vec4<T> Pi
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

        public Vec4<T> Tau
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

    extension<T>(Vec4<T> v)
        where T : unmanaged, IFloatingPointIeee754<T>
    {
        public Vec4<T> NaN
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

        public Vec4<T> PositiveInfinity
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

        public Vec4<T> NegativeInfinity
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

    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>, IFloatingPointConstants<T>
    {
        public Vec3<T> E
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                //if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                //    return Vector128<T>.E.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.E.Vec3();

                return new(T.E);
            }
        }

        public Vec3<T> Pi
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                //if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                //    return Vector128<T>.Pi.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.Pi.Vec3();

                return new(T.Pi);
            }
        }

        public Vec3<T> Tau
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                //if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                //    return Vector128<T>.Tau.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.Tau.Vec3();

                return new(T.Tau);
            }
        }
    }

    extension<T>(Vec3<T> v)
        where T : unmanaged, IFloatingPointIeee754<T>
    {
        public Vec3<T> NaN
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                //if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                //    return Vector128<T>.NaN.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.NaN.Vec3();

                return new(T.NaN);
            }
        }

        public Vec3<T> PositiveInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                //if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                //    return Vector128<T>.PositiveInfinity.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.PositiveInfinity.Vec3();

                return new(T.PositiveInfinity);
            }
        }

        public Vec3<T> NegativeInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                //if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                //    return Vector128<T>.NegativeInfinity.Vec3();

                //if (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated)
                //    return Vector256<T>.NegativeInfinity.Vec3();

                return new(T.NegativeInfinity);
            }
        }
    }

    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>, IFloatingPointConstants<T>
    {
        public Vec2<T> E
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.E.Vec2();

                return new(T.E);
            }
        }

        public Vec2<T> Pi
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Pi.Vec2();

                return new(T.Pi);
            }
        }

        public Vec2<T> Tau
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.Tau.Vec2();

                return new(T.Tau);
            }
        }
    }

    extension<T>(Vec2<T> v)
        where T : unmanaged, IFloatingPointIeee754<T>
    {
        public Vec2<T> NaN
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NaN.Vec2();

                return new(T.NaN);
            }
        }

        public Vec2<T> PositiveInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.PositiveInfinity.Vec2();

                return new(T.PositiveInfinity);
            }
        }

        public Vec2<T> NegativeInfinity
        {
            [MethodImpl(AggressiveInlining)]
            get
            {
                if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
                    return Vector128<T>.NegativeInfinity.Vec2();

                return new(T.NegativeInfinity);
            }
        }
    }
}
