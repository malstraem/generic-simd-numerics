using BenchmarkDotNet.Attributes;

using Silk.NET.Maths;

namespace System.Numerics.Bench;

public class StressVector2 : BaseBench<float>
{
    private static readonly Vector2[] vecs = new Vector2[Count],
                                      @out = new Vector2[Count];

    public StressVector2()
    {
        var v = Vec2<float>.Gen(1f).System();

        for (int i = 0; i < Count; i++)
            vecs[i] = v;
    }

    //[Benchmark]
    //public void Add()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        @out[i] = vecs[i] + vecs[i + 1];
    //}

    //[Benchmark]
    //public void Subtract()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        @out[i] = vecs[i] - vecs[i + 1];
    //}

    //[Benchmark]
    //public void Multiply()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        @out[i] = vecs[i] * vecs[i + 1];
    //}

    //[Benchmark]
    //public void Divide()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        @out[i] = vecs[i] / vecs[i + 1];
    //}

    //[Benchmark]
    //public void Abs()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector2.Abs(vecs[i]);
    //}

    //[Benchmark]
    //public void Sum()
    //{
    //    for (int i = 0; i < Count; i++)
    //        nums[i] = Vector2.Sum(vecs[i]);
    //}

    //[Benchmark]
    //public void Dot()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        nums[i] = Vector2.Dot(vecs[i], vecs[i + 1]);
    //}

    //[Benchmark]
    //public void LengthSquared()
    //{
    //    for (int i = 0; i < Count; i++)
    //        nums[i] = vecs[i].LengthSquared();
    //}

    //[Benchmark]
    //public void DistanceSquared()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        nums[i] = Vector2.DistanceSquared(vecs[i], vecs[i + 1]);
    //}

    [Benchmark]
    public void Root()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector2.SquareRoot(vecs[i]);
    }

    //[Benchmark]
    //public void Length()
    //{
    //    for (int i = 0; i < Count; i++)
    //        nums[i] = vecs[i].Length();
    //}

    //[Benchmark]
    //public void Distance()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        nums[i] = Vector2.Distance(vecs[i], vecs[i + 1]);
    //}

    //[Benchmark]
    //public void Normalize()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector2.Normalize(vecs[i]);
    //}

    //[Benchmark]
    //public void Sin()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector2.Cos(vecs[i]);
    //}

    //[Benchmark]
    //public void Cos()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector2.Cos(vecs[i]);
    //}
}
