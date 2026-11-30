namespace System.Numerics;

// calls in right cases
// check Vec2{T}.DISGUSTING_CARGO_CULT.cs for more
internal static class ReinterpretateVec2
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
    }

    extension<T>(Vector128<T> xmm)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec2<T> Vec2()
        {
            if (SizeOf<T>() == 4)
                return BitCast<double, Vec2<T>>(xmm.AsDouble().ToScalar());

            return BitCast<Vector128<T>, Vec2<T>>(xmm);
        }
    }
}
