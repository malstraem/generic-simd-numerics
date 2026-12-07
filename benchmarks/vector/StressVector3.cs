using BenchmarkDotNet.Attributes;

namespace System.Numerics.Bench;

public class StressVector3 : BaseBench<float>
{
    private static readonly Vector3[] vecs = new Vector3[Count], @out = new Vector3[Count];

    public StressVector3()
    {
        var v = Vec3<float>.Gen(1f).System();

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
            nums[i] = Vector3.Sum(vecs[i]);
    }

    [Benchmark]
    public void Dot()
    {
        for (int i = 0; i < Count - 1; i++)
            nums[i] = Vector3.Dot(vecs[i], vecs[i + 1]);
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
            nums[i] = Vector3.DistanceSquared(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void Cross()
    {
        for (int i = 0; i < Count - 1; i++)
            @out[i] = Vector3.Cross(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void Abs()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3.Abs(vecs[i]);
    }

    [Benchmark]
    public void Root()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3.SquareRoot(vecs[i]);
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
            nums[i] = Vector3.Distance(vecs[i], vecs[i + 1]);
    }

    [Benchmark]
    public void Normalize()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3.Normalize(vecs[i]);
    }

    [Benchmark]
    public void Sin()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3.Cos(vecs[i]);
    }

    [Benchmark]
    public void Cos()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector3.Cos(vecs[i]);
    }
}
