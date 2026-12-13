using Silk.NET.Maths;

namespace System.Numerics;

// only for tests and benchmarks
// no bitcasts cause am scared
internal static class Vec2Extensions
{
    extension<T>(Vec2<T> v)
        where T : unmanaged, INumber<T>
    {
        internal static Vec2<T> Gen(T num) => new(num++, num++);

        internal Vector2D<T> Silk() => new(v.X, v.Y);

        internal Vector2 System() => new((float)(object)v.X, (float)(object)v.Y);
    }

    extension<T>(Vector2D<T> v)
        where T : unmanaged, INumber<T>
    {
        internal Vec2<T> Vec2() => new(v.X, v.Y);
    }
}

internal static class Vec3Extensions
{
    extension<T>(Vec3<T> v)
        where T : unmanaged, INumber<T>
    {
        internal static Vec3<T> Gen(T num) => new(num++, num++, num++);

        internal Vector3D<T> Silk() => new(v.X, v.Y, v.Z);

        internal Vector3 System() => new((float)(object)v.X, (float)(object)v.Y, (float)(object)v.Z);
    }

    extension<T>(Vector3D<T> v)
        where T : unmanaged, INumber<T>
    {
        internal Vec3<T> Vec3() => new(v.X, v.Y, v.Z);
    }
}

internal static class Vec4Extensions
{
    extension<T>(Vec4<T> v)
        where T : unmanaged, INumber<T>
    {
        internal static Vec4<T> Gen(T num) => new(num++, num++, num++, num++);

        internal Vector4D<T> Silk() => new(v.X, v.Y, v.Z, v.W);

        internal Vector4 System() => new((float)(object)v.X, (float)(object)v.Y, (float)(object)v.Z, (float)(object)v.W);
    }

    extension<T>(Vector4D<T> v)
        where T : unmanaged, INumber<T>
    {
        internal Vec4<T> Vec4() => new(v.X, v.Y, v.Z, v.W);
    }

    extension<T>(Vector4 v)
        where T : unmanaged, INumber<T>
    {
        internal Vec4<T> Vec4() => new((T)(object)v.X, (T)(object)v.Y, (T)(object)v.Z, (T)(object)v.W);
    }
}
internal static class MatExtensions
{
    extension<T>(Mat44<T> m)
        where T : unmanaged, INumber<T>
    {
        internal static Mat44<T> Gen(T num) => new
        (
            num++, num++, num++, num++,
            num++, num++, num++, num++,
            num++, num++, num++, num++,
            num++, num++, num++, num++
        );

        internal Matrix4X4<T> Silk() => new(m.X.Silk(), m.Y.Silk(), m.Z.Silk(), m.W.Silk());

        internal Matrix4x4 System() => Matrix4x4.Create(m.X.System(), m.Y.System(), m.Z.System(), m.W.System());
    }

    extension<T>(Matrix4X4<T> m)
        where T : unmanaged, INumber<T>
    {
        internal Mat44<T> Mat44() => new(m.Row1.Vec4(), m.Row2.Vec4(), m.Row3.Vec4(), m.Row4.Vec4());
    }

    extension<T>(Matrix4x4 m)
        where T : unmanaged, INumber<T>
    {
        internal Mat44<T> Mat44() => new(m.GetRow(0).Vec4<T>(), m.GetRow(1).Vec4<T>(), m.GetRow(2).Vec4<T>(), m.GetRow(3).Vec4<T>());
    }
}

internal static class QuatExtensions
{
    extension<T>(Quat<T> q)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        internal static Quat<T> Rand() => new(
            T.CreateTruncating(Random.Shared.NextDouble()),
            T.CreateTruncating(Random.Shared.NextDouble()),
            T.CreateTruncating(Random.Shared.NextDouble()),
            T.One);

        internal Quaternion<T> Silk() => new(q.X, q.Y, q.Z, q.W);

        internal Quaternion System() => new((float)(object)q.X, (float)(object)q.Y, (float)(object)q.Z, (float)(object)q.W);
    }

    extension<T>(Quaternion<T> q)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        internal Quat<T> Quat() => new(q.X, q.Y, q.Z, q.W);
    }

    extension<T>(Quaternion q)
        where T : unmanaged, IFloatingPoint<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
    {
        internal Quat<T> Quat() => new((T)(object)q.X, (T)(object)q.Y, (T)(object)q.Z, (T)(object)q.W);
    }
}

internal static class RectExtensions
{
    extension<T>(Rect<T> rect)
        where T : unmanaged, INumber<T>
    {
        public static Rect<T> Gen(T num) => new(num++, num++, num++, num++);

        public Rectangle<T> Silk() => new(rect.Min.Silk(), rect.Max.Silk() - rect.Min.Silk());
    }
}
