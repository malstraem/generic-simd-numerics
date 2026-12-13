namespace System.Numerics;

public static class Planes // OOPSIE WOOPSIE, struct name...
{
    [MethodImpl(AggressiveInlining)]
    public static Plane<T2> As<T, T2>(Plane<T> p)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>
        where T2 : unmanaged, IFloatingPoint<T2>, IRootFunctions<T2>
            => Vec4.As<T, T2>(p.Vec4()).Plane();

    extension<T>(Plane<T> a)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public bool Equal(Plane<T> b) => Vec4.Equal(a.Vec4(), b.Vec4());

        [MethodImpl(AggressiveInlining)]
        public bool Equal(Plane<T> b, T eps) => Vec4.Equal(a.Vec4(), b.Vec4(), eps);

        [MethodImpl(AggressiveInlining)]
        public bool NotEqual(Plane<T> b) => Vec4.NotEqual(a.Vec4(), b.Vec4());
    }

    extension<T>(Plane<T> p)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>
    {
        [MethodImpl(AggressiveInlining)]
        public T Dot(Vec4<T> v) => Vec4.Dot(p.Vec4(), v);
    }
}
