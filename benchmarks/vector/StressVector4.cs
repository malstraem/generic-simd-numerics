using BenchmarkDotNet.Attributes;

namespace System.Numerics.Bench;

public class StressVector4 : BaseBench<float>
{
    private static readonly Vector4[] vecs = new Vector4[Count],
                                      @out = new Vector4[Count];

    private static readonly Matrix4x4 m = Mat44<float>.Gen(1f).System();

    public StressVector4()
    {
        var v = Vec4<float>.Gen(1f).System();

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
    //        @out[i] = Vector4.Abs(vecs[i]);
    //}

    //[Benchmark]
    //public void Sum()
    //{
    //    for (int i = 0; i < Count; i++)
    //        nums[i] = Vector4.Sum(vecs[i]);
    //}

    //[Benchmark]
    //public void Dot()
    //{
    //    for (int i = 0; i < Count - 1; i++)
    //        nums[i] = Vector4.Dot(vecs[i], vecs[i + 1]);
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
    //        nums[i] = Vector4.DistanceSquared(vecs[i], vecs[i + 1]);
    //}

    [Benchmark]
    public void Root()
    {
        for (int i = 0; i < Count; i++)
            @out[i] = Vector4.SquareRoot(vecs[i]);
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
    //        nums[i] = Vector4.Distance(vecs[i], vecs[i + 1]);
    //}

    //[Benchmark]
    //public void Normalize()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector4.Normalize(vecs[i]);
    //}

    //[Benchmark]
    //public void Transform()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector4.Transform(vecs[i], m);
    //}

    //[Benchmark]
    //public void Sin()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector4.Cos(vecs[i]);
    //}

    //[Benchmark]
    //public void Cos()
    //{
    //    for (int i = 0; i < Count; i++)
    //        @out[i] = Vector4.Cos(vecs[i]);
    //}
}
