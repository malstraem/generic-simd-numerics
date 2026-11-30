namespace System.Numerics;

internal static class ReinterpretateVec3
{
    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    private struct Vector192<T>
        where T : unmanaged
    {
        public Vector128<T> XY;

        public T Z;

        public readonly Vector256<T> As256() => Vector256.Create(XY, Vector128.Create(Z));
    }

    extension<T>(in Vec3<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128()
        {
            return BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>();
        }

        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256() => BitCast<Vec3<T>, Vector192<T>>(v).As256();

        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128One() => BitCast<Vec3<T>, Vector3>(v).AsVector128Unsafe().As<float, T>().WithElement(3, T.One);

        [MethodImpl(AggressiveInlining)]
        internal Vector256<T> As256One()
        {
            return Vector256.Create(
                Vector128.CreateScalarUnsafe(v.X).WithElement(1, v.Y),
                Vector128.CreateScalarUnsafe(v.Z).WithElement(1, T.One));
        }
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
        internal Vec3<T> Vec3()
        {
            return BitCast<Vector192<T>, Vec3<T>>(new Vector192<T> { XY = ymm.GetLower(), Z = ymm.GetUpper().ToScalar() });
        }
    }
}
