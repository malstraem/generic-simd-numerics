using BenchmarkDotNet.Attributes;

using Silk.NET.Maths;

namespace System.Numerics.Bench;

[GenericTypeArguments(typeof(int), typeof(float))]
[GenericTypeArguments(typeof(int), typeof(double))]
[GenericTypeArguments(typeof(float), typeof(double))]
public class StressConversionVector4D<T1, T2> : BaseBench<T1>
    where T1 : unmanaged, INumber<T1>
    where T2 : unmanaged, INumber<T2>
{
    private readonly Vector4D<T1>[] vecs = new Vector4D<T1>[Count];

    private readonly Vector4D<T2>[] converted = new Vector4D<T2>[Count];

    public StressConversionVector4D()
    {
        var t1 = Vec4<T1>.Gen(T1.One).Silk();
        var t2 = t1.As<T2>();

        for (int i = 0; i < Count; i++)
        {
            vecs[i] = t1;
            converted[i] = t2;
        }
    }

    [Benchmark]
    public void Convert()
    {
        for (int i = 0; i < Count; i++)
            converted[i] = vecs[i].As<T2>();
    }

    [Benchmark]
    public void Back()
    {
        for (int i = 0; i < Count; i++)
            vecs[i] = converted[i].As<T1>();
    }
}

[GenericTypeArguments(typeof(float))]
[GenericTypeArguments(typeof(double))]
public class StressVector4D<T> : StressVector4DI<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>, IRootFunctions<T>, ITrigonometricFunctions<T>
{
    [Benchmark]
    public void Root()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector4D.SquareRoot(vecs[i]);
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
            nums[i] = Vector4D.Distance(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void Normalize()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector4D.Normalize(vecs[i]);
    }
}

[GenericTypeArguments(typeof(short))]
[GenericTypeArguments(typeof(int))]
[GenericTypeArguments(typeof(long))]
public class StressVector4DI<T> : StressVector4DUI<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>
{
    [Benchmark]
    public void Abs()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector4D.Abs(vecs[i]);
    }
}

[GenericTypeArguments(typeof(byte))]
[GenericTypeArguments(typeof(ushort))]
[GenericTypeArguments(typeof(uint))]
[GenericTypeArguments(typeof(ulong))]
public class StressVector4DUI<T> : BaseBench<T>
    where T : unmanaged, INumber<T>
{
    protected static readonly Vector4D<T>[] vecs = new Vector4D<T>[Count],
                                            @out = new Vector4D<T>[Count];

    private static readonly Matrix4X4<T> m = Mat44<T>.Gen(T.One).Silk();

    public StressVector4DUI()
    {
        var v = Vec4<T>.Gen(T.One).Silk();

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
            nums[i] = Vector4D.Dot(vecs[i], vecs[i + 1]);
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
            nums[i] = Vector4D.DistanceSquared(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void Transform()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector4D.Transform(vecs[i], m);
    }
}
