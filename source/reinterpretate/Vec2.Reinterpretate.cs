namespace System.Numerics;

// calls in right cases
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

        [MethodImpl(AggressiveInlining)]
        internal Vector128<T> As128Div()
        {
            if (SizeOf<T>() == 4)
            {
                if (typeof(T) == typeof(float))
                    return BitCast<Vec2<T>, Vector2>(v).AsVector128Unsafe().As<float, T>();

                return BitCast<Vec2<T>, Vector2>(v).AsVector128Unsafe().As<float, T>().WithElement(2, T.One).WithElement(3, T.One);
            }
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
                return BitCast<Vector2, Vec2<T>>(xmm.AsSingle().AsVector2());

            return BitCast<Vector128<T>, Vec2<T>>(xmm);
        }
    }
}
