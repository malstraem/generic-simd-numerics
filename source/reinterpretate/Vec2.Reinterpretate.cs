namespace System.Numerics;

// calls in right cases
// not optimal asm
// check Vec2{T}.DISGUSTING_CARGO_CULT.cs for more
internal static class ReinterpretateVec2
{
    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128()
        {
            if (typeof(T) == typeof(float))
                return Vector128.Create((float)(object)v.X, (float)(object)v.Y, 0, 0).As<float, T>();

            if (SizeOf<T>() == 8)
                return BitCast<Vec2<T>, Vector128<T>>(v);

            //if (SizeOf<T>() == 4)
            //    return BitCast<Vec2<T>, Vector2>(v).AsVector128Unsafe().As<float, T>();

            //if (SizeOf<T>() == 8)
            //    return BitCast<Vec2<T>, Vector128<T>>(v);

            return Vector128<T>.Zero
                .WithElement(0, v.X)
                .WithElement(1, v.Y);
        }

        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128One() => Vector128<T>.One
            .WithElement(0, v.X)
            .WithElement(1, v.Y);
    }

    extension<T>(Vector128<T> xmm)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        internal Vec2<T> Vec2()
        {
            SkipInit(out Vec2<T> v);

            if (SizeOf<T>() == 4)
                return BitCast<double, Vec2<T>>(xmm.AsDouble().ToScalar());

            if (SizeOf<T>() == 8)
                return BitCast<Vector128<T>, Vec2<T>>(xmm);

            v.X = xmm[0]; v.Y = xmm[1];

            return v;
        }
    }
}
