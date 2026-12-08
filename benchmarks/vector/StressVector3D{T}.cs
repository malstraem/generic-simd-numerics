using BenchmarkDotNet.Attributes;

using Silk.NET.Maths;

namespace System.Numerics.Bench;

[GenericTypeArguments(typeof(float))]
//[GenericTypeArguments(typeof(double))]
public class StressVector3D<T> : StressVector3DI<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
{
    [Benchmark]
    public void Root()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3D.SquareRoot(vecs[i]);
    }

    [Benchmark]
    public void Length()
    {
        for (int i = 0; i < Count; i++)
            nums[i] = vecs[i].Length;
    }

    [Benchmark]
    public void Distance()
    {
        for (int i = 0; i < Count - 1; i++)
            nums[i] = Vector3D.Distance(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void Normalize()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3D.Normalize(vecs[i]);
    }
}

//[GenericTypeArguments(typeof(short))]
[GenericTypeArguments(typeof(int))]
[GenericTypeArguments(typeof(long))]
public class StressVector3DI<T> : StressVector3DUI<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>
{
    [Benchmark]
    public void Abs()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3D.Abs(vecs[i]);
    }
}

//[GenericTypeArguments(typeof(byte))]
//[GenericTypeArguments(typeof(ushort))]
//[GenericTypeArguments(typeof(uint))]
//[GenericTypeArguments(typeof(ulong))]
public class StressVector3DUI<T> : BaseBench<T>
    where T : unmanaged, INumber<T>
{
    protected static readonly Vector3D<T>[] vecs = new Vector3D<T>[Count], @out = new Vector3D<T>[Count];

    public StressVector3DUI()
    {
        var v = Vec3<T>.Gen(T.One).Silk();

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
    public void Dot()
    {
        for (int i = 0; i < Count - 1; i++)
            nums[i] = Vector3D.Dot(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void LengthSquared()
    {
        for (int i = 0; i < Count; i++)
            nums[i] = vecs[i].LengthSquared;
    }

    [Benchmark]
    public void DistanceSquared()
    {
        for (int i = 0; i < Count - 1; i++)
            nums[i] = Vector3D.DistanceSquared(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void Cross()
    {
        for (int i = 0; i < Count - 1; i++)
            @out[i] = Vector3D.Cross(vecs[i], vecs[i + 1]);
    }
}
