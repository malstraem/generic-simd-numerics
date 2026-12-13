namespace System.Numerics;

public static class Rect
{
    [MethodImpl(AggressiveInlining)]
    public static Rect<T2> As<T, T2>(Rect<T> rect)
        where T : unmanaged, INumber<T>
        where T2 : unmanaged, INumber<T2>
            => rect.Vec4().As<T2>().Rect();

    extension<T>(Rect<T> r)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public T Area()
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated))
            {
                return Rect<T>.Area(r.Vec4());
            }
            var size = r.Size;
            return size.X * size.Y;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Contains(Vec2<T> point) => point >= r.Min && point <= r.Max;

        [MethodImpl(AggressiveInlining)]
        public bool ContainsExclusive(Vec2<T> point) => point > r.Min && point < r.Max;
    }

    extension<T>(Rect<T> a)
        where T : unmanaged, INumber<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool Contains(Rect<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated && typeof(T) != typeof(uint))
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated && typeof(T) != typeof(ulong)))
            {
                return Rect<T>.Contains(a.Vec4(), b.Vec4());
            }
            return a.Min <= b.Min && a.Max >= b.Max;
        }

        [MethodImpl(AggressiveInlining)]
        public bool ContainsExclusive(Rect<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated && typeof(T) != typeof(uint))
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated && typeof(T) != typeof(ulong)))
            {
                return Rect<T>.ContainsExclusive(a.Vec4(), b.Vec4());
            }
            return a.Min < b.Min && a.Max > b.Max;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Overlaps(Rect<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated && typeof(T) != typeof(uint))
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated && typeof(T) != typeof(ulong)))
            {
                return Rect<T>.Overlaps(a.Vec4(), b.Vec4());
            }
            return a.Min <= b.Max && a.Max >= b.Min;
        }

        [MethodImpl(AggressiveInlining)]
        public bool OverlapsExclusive(Rect<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated && typeof(T) != typeof(uint))
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated && typeof(T) != typeof(ulong)))
            {
                return Rect<T>.OverlapsExclusive(a.Vec4(), b.Vec4());
            }
            return a.Min < b.Max && a.Max > b.Min;
        }

        [MethodImpl(AggressiveInlining)]
        public bool Intersects(Rect<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated && typeof(T) != typeof(uint))
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated && typeof(T) != typeof(ulong)))
            {
                return Rect<T>.Intersects(a.Vec4(), b.Vec4());
            }
            return Overlaps(a, b) && !ContainsExclusive(a, b) && !ContainsExclusive(b, a);
        }

        [MethodImpl(AggressiveInlining)]
        public bool IntersectsExclusive(Rect<T> b)
        {
            if ((SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated && typeof(T) != typeof(uint))
             || (SizeOf<T>() == 8 && Vector256<T>.IsSupported && Vector256.IsHardwareAccelerated && typeof(T) != typeof(ulong)))
            {
                return Rect<T>.IntersectsExclusive(a.Vec4(), b.Vec4());
            }
            return OverlapsExclusive(a, b) && !Contains(a, b) && !Contains(b, a);
        }
    }
}
