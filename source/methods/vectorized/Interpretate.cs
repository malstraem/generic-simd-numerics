namespace System.Numerics;

// calls in right cases
internal static class Interpretate
{
    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128()
        {
            if (SizeOf<T>() == 4)
                return BitCast<Vec2<T>, Vector2>(v).AsVector128Unsafe().As<float, T>();

            return BitCast<Vec2<T>, Vector128<T>>(v);
        }

        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128Div()
        {
            if (SizeOf<T>() == 4)
            {
                if (typeof(T) == typeof(float))
                    return v.As128();

                return v.As128().WithElement(2, T.One).WithElement(3, T.One);
            }
            return v.As128();
        }
    }

    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128() => BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>();

        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128Div()
        {
            if (typeof(T) == typeof(float))
                return v.As128();

            return v.As128().WithElement(3, T.One);
        }

        // not optimal asm
        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256() => Vector256<T>.Zero
            .WithElement(0, v.X)
            .WithElement(1, v.Y)
            .WithElement(2, v.Z);

        // not optimal asm
        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256Div() => Vector256<T>.One
            .WithElement(0, v.X)
            .WithElement(1, v.Y)
            .WithElement(2, v.Z);

        [MethodImpl(AggressiveInlining)]
        internal Vec4<T> Vec4()
        {
            if (SizeOf<T>() == 4)
                return v.As128().Vec4();

            // not optimal asm
            return v.As256().Vec4();
        }

        [MethodImpl(AggressiveInlining)]
        internal Vec4<T> Vec4(T w)
        {
            if (SizeOf<T>() == 4)
                return v.As128().WithElement(3, w).Vec4();

            // not optimal asm
            return v.As256().WithElement(3, w).Vec4();
        }
    }

    extension<T>(Vec4<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128() => BitCast<Vec4<T>, Vector128<T>>(v);

        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256() => BitCast<Vec4<T>, Vector256<T>>(v);

        [MethodImpl(AggressiveInlining)]
        internal Rect<T> Rect() => BitCast<Vec4<T>, Rect<T>>(v);

        [MethodImpl(AggressiveInlining)]
        internal Vec3<T> Vec3()
        {
            if (SizeOf<T>() == 4)
                return v.As128().Vec3();

            // not optimal asm
            return v.As256().Vec3();
        }
    }

    extension<T>(Vec4<T> v)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Plane<T> Plane() => BitCast<Vec4<T>, Plane<T>>(v);
    }

    extension<T>(Vec4<T> v)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Quat<T> Quat() => BitCast<Vec4<T>, Quat<T>>(v);
    }

    extension<T>(Rect<T> r)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec4<T> Vec4() => BitCast<Rect<T>, Vec4<T>>(r);
    }

    extension<T>(Plane<T> q)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec4<T> Vec4() => BitCast<Plane<T>, Vec4<T>>(q);
    }

    extension<T>(Quat<T> q)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec4<T> Vec4() => BitCast<Quat<T>, Vec4<T>>(q);
    }

    extension<T>(Mat44<T> m)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128() => BitCast<Mat44<T>, Vector128<T>>(m);

        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256() => BitCast<Mat44<T>, Vector256<T>>(m);

        [MethodImpl(AggressiveInlining)]
        internal Vector512<T> As512() => BitCast<Mat44<T>, Vector512<T>>(m);

        [MethodImpl(AggressiveInlining)]
        internal unsafe void As256(out Vector256<T> xy, out Vector256<T> zw)
        {
            var p = (T*)&m;
            xy = Vector256.Load(p);
            zw = Vector256.Load(p + 8);
        }

        [MethodImpl(AggressiveInlining)]
        internal unsafe void As512(out Vector512<T> xy, out Vector512<T> zw)
        {
            var p = (T*)&m;
            xy = Vector512.Load(p);
            zw = Vector512.Load(p + 8);
        }
    }

    extension<T>(Vector128<T> xmm)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec2<T> Vec2()
        {
            if (SizeOf<T>() == 4)
                return BitCast<Vector2, Vec2<T>>(xmm.AsSingle().AsVector2());

            return BitCast<Vector128<T>, Vec2<T>>(xmm);
        }

        [MethodImpl(AggressiveInlining)]
        internal Vec3<T> Vec3() => BitCast<Vector3, Vec3<T>>(xmm.AsSingle().AsVector3());

        [MethodImpl(AggressiveInlining)]
        internal unsafe Vec4<T> Vec4()
        {
            Vec4<T> v;
            xmm.Store((T*)&v);
            return v;
        }

        [MethodImpl(AggressiveInlining)]
        internal unsafe Mat44<T> Mat44()
        {
            Mat44<T> m;
            xmm.Store((T*)&m);
            return m;
        }
    }

    extension<T>(Vector256<T> ymm)
        where T : unmanaged, INumber<T>
    {
        // not optimal asm
        [MethodImpl(AggressiveInlining)]
        internal Vec3<T> Vec3() => new(ymm[0], ymm[1], ymm[2]);

        [MethodImpl(AggressiveInlining)]
        internal unsafe Vec4<T> Vec4()
        {
            Vec4<T> v;
            ymm.Store((T*)&v);
            return v;
        }

        [MethodImpl(AggressiveInlining)]
        internal unsafe Mat44<T> Mat44()
        {
            Mat44<T> m;
            ymm.Store((T*)&m);
            return m;
        }

        [MethodImpl(AggressiveInlining)]
        internal unsafe Mat44<T> Mat44(Vector256<T> zw)
        {
            Mat44<T> m;

            var p = (T*)&m;
            ymm.Store(p);
            zw.Store(p + 8);

            return m;
        }
    }

    extension<T>(Vector512<T> zmm)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal unsafe Mat44<T> Mat44()
        {
            Mat44<T> m;
            zmm.Store((T*)&m);
            return m;
        }

        [MethodImpl(AggressiveInlining)]
        internal unsafe Mat44<T> Mat44(Vector512<T> zw)
        {
            Mat44<T> m;

            var p = (T*)&m;
            zmm.Store(p);
            zw.Store(p + 8);

            return m;
        }
    }
}
