namespace System.Numerics;

// calls in right cases
// 256 are not optimal asm
internal static class ReinterpretateVec3
{
    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128() => BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>();

        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128Div()
        {
            if (typeof(T) == typeof(float))
                return BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>();

            return BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>().WithElement(3, T.One);
        }

        [MethodImpl(AggressiveInlining)]
        internal Vec4<T> Vec4() => BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>().Vec4();

        [MethodImpl(AggressiveInlining)]
        internal Vec4<T> Vec4(T w) => BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>().WithElement(3, w).Vec4();

        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256() => Vector256<T>.Zero
            .WithElement(0, v.X)
            .WithElement(1, v.Y)
            .WithElement(2, v.Z);

        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256One() => Vector256<T>.One
            .WithElement(0, v.X)
            .WithElement(1, v.Y)
            .WithElement(2, v.Z);
    }

    extension<T>(Vector128<T> xmm)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec3<T> Vec3() => BitCast<Vector3, Vec3<T>>(xmm.AsSingle().AsVector3());
    }

    extension<T>(Vector256<T> ymm)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec3<T> Vec3() => new(ymm[0], ymm[1], ymm[2]);
    }
}
