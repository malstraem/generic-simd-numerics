using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

using BenchmarkDotNet.Attributes;

namespace System.Numerics.Bench;

[GenericTypeArguments(typeof(float))]
[GenericTypeArguments(typeof(double))]
public class StressVec3<T> : StressVec3I<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
{
    //protected static readonly Vector192[] vecs192 = new Vector192[Count],
    //                                      out192 = new Vector192[Count];
    //public struct Vector192
    //{
    //    public Vec2<double> XY;

    //    public double Z;

    //    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    //    private static Vector256<double> As256(Vector192 v) => Vector256.Create(v.XY.As128(), Vector128.CreateScalar(v.Z));

    //    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    //    public static Vector192 operator +(Vector192 a, Vector192 b)
    //    {
    //        var add = As256(a) + As256(b);

    //        Vector192 v;
    //        v.XY = add.GetLower().Vec2();
    //        v.Z = add.GetUpper().ToScalar();
    //        return v;
    //    }
    //}

    //[Benchmark]
    //public void Add192()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        out192[i] = vecs192[i] + vecs192[i + 1];
    //}

    [Benchmark]
    public void Root()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = vecs[i].SquareRoot();
    }

    [Benchmark]
    public void Length()
    {
        for (int i = 0; i < Count; i++)
            nums[i] = vecs[i].Length();
    }

    [Benchmark]
    public void Distance()
    {
        for (int i = 0; i < Count - 1; i++)
            nums[i] = vecs[i].Distance(vecs[i + 1]);
    }

    [Benchmark]
    public void Normalize()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = vecs[i].Normalize();
    }

    [Benchmark]
    public void Sin()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = vecs[i].Sin();
    }

    [Benchmark]
    public void Cos()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = vecs[i].Cos();
    }
}

[GenericTypeArguments(typeof(short))]
[GenericTypeArguments(typeof(int))]
[GenericTypeArguments(typeof(long))]
public class StressVec3I<T> : StressVec3UI<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>
{
    [Benchmark]
    public void Abs()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = vecs[i].Abs();
    }
}

//[GenericTypeArguments(typeof(byte))]
//[GenericTypeArguments(typeof(ushort))]
//[GenericTypeArguments(typeof(uint))]
//[GenericTypeArguments(typeof(ulong))]
public class StressVec3UI<T> : BaseBench<T>
    where T : unmanaged, INumber<T>
{
    protected static readonly Vec3<T>[] vecs = new Vec3<T>[Count], @out = new Vec3<T>[Count];

    public StressVec3UI()
    {
        var v = Vec3<T>.Gen(T.One);

        for (int i = 0; i < Count; i++)
            vecs[i] = v;
    }

    [Benchmark]
    public void Add()
    {
        for (int i = 0; i < Count - 1; i++)
            @out[i] = vecs[i] + vecs[i + 1];
    }

    [Benchmark]
    public void Subtract()
    {
        for (int i = 0; i < Count - 1; i++)
            @out[i] = vecs[i] - vecs[i + 1];
    }

    [Benchmark]
    public void Multiply()
    {
        for (int i = 0; i < Count - 1; i++)
            @out[i] = vecs[i] * vecs[i + 1];
    }

    [Benchmark]
    public void Divide()
    {
        for (int i = 0; i < Count - 1; i++)
            @out[i] = vecs[i] / vecs[i + 1];
    }

    [Benchmark]
    public void Sum()
    {
        for (int i = 0; i < Count; i++)
            nums[i] = vecs[i].Sum();
    }

    [Benchmark]
    public void Dot()
    {
        for (int i = 0; i < Count - 1; i++)
            nums[i] = vecs[i].Dot(vecs[i + 1]);
    }

    [Benchmark]
    public void LengthSquared()
    {
        for (int i = 0; i < Count; i++)
            nums[i] = vecs[i].LengthSquared();
    }

    [Benchmark]
    public void DistanceSquared()
    {
        for (int i = 0; i < Count - 1; i++)
            nums[i] = vecs[i].DistanceSquared(vecs[i + 1]);
    }

    [Benchmark]
    public void Cross()
    {
        for (int i = 0; i < Count - 1; i++)
            @out[i] = vecs[i].Cross(vecs[i + 1]);
    }
}
