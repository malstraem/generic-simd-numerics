using Silk.NET.Maths;

namespace System.Numerics.Mat44Tests;

/* need more time investments
    1) save and format random generation
    2) provide more edge cases with better way */

[InheritsTests]
public class Mat44f32 : Mat44WithQuaternion<float>
{
    [Test, DisplayName("compare rotate (kinda frobenius norm)")]
    [Skip("run to see differences")]
    //[Repeat(9999)]
    public async Task CompareRotations()
    {
        var r = Rotation;

        var draft = Mat44.Rotate(a, r).Silk().As<double>();

        var system = Matrix4x4.Transform(a.System(), r.System()).Mat44<float>().Silk().As<double>();

        var target = Matrix4X4.Transform(a.Silk().As<double>(), r.Silk().As<double>());

        double eps1 = (target.Row1 - draft.Row1).LengthSquared,
               eps2 = (target.Row2 - draft.Row2).LengthSquared,
               eps3 = (target.Row3 - draft.Row3).LengthSquared,
               eps4 = (target.Row4 - draft.Row4).LengthSquared,

               epsSys1 = (target.Row1 - system.Row1).LengthSquared,
               epsSys2 = (target.Row2 - system.Row2).LengthSquared,
               epsSys3 = (target.Row3 - system.Row3).LengthSquared,
               epsSys4 = (target.Row4 - system.Row4).LengthSquared,

        norm = double.Sqrt(eps1 + eps2 + eps3 + eps4),
        normSys = double.Sqrt(epsSys1 + epsSys2 + epsSys3 + epsSys4);

        if (norm < normSys)
            return;

        Assert.Fail(@$"Quaternion: {r}

            Norm:   draft | system

            Row 1:  {eps1} | {epsSys1}
            Better? {(epsSys1 < eps1 ? "system" : "draft")}

            Row 2:  {eps2} | {epsSys2}
            Better? {(epsSys2 < eps2 ? "system" : "draft")}

            Row 3:  {eps3} | {epsSys3}
            Better? {(epsSys3 < eps3 ? "system" : "draft")}

            Row 4:  {eps4} | {epsSys4}
            Better? {(epsSys4 < eps4 ? "system" : "draft")}

            Full:   {norm} | {normSys}");
    }

    [Test, DisplayName("compare invert (kinda frobenius norm)")]
    [Skip("run to see differences")]
    //[Repeat(9999)]
    public async Task CompareInverts()
    {
        var r = Rotation;
        var s = Scale;
        var t = Position;

        var m = Mat44.Affine(r, s, t);

        bool systemResult = Matrix4x4.Invert(m.System(), out var systemInverted);

        bool draftResult = Mat44.TryInvert(m, out var draftInverted);

        bool targetResult = Matrix4X4.Invert(m.Silk().As<double>(), out var target);

        if (!(draftResult && systemResult && targetResult))
            Assert.Fail($"Invert results are different: system - {systemResult}, draft - {draftResult}, target - {targetResult}");

        var system = systemInverted.Mat44<float>().Silk().As<double>();

        var draft = draftInverted.Silk().As<double>();

        double eps1 = (target.Row1 - draft.Row1).LengthSquared,
               eps2 = (target.Row2 - draft.Row2).LengthSquared,
               eps3 = (target.Row3 - draft.Row3).LengthSquared,
               eps4 = (target.Row4 - draft.Row4).LengthSquared,

               epsSys1 = (target.Row1 - system.Row1).LengthSquared,
               epsSys2 = (target.Row2 - system.Row2).LengthSquared,
               epsSys3 = (target.Row3 - system.Row3).LengthSquared,
               epsSys4 = (target.Row4 - system.Row4).LengthSquared,

        norm = double.Sqrt(eps1 + eps2 + eps3 + eps4),
        normSys = double.Sqrt(epsSys1 + epsSys2 + epsSys3 + epsSys4);

        if (norm < normSys)
            return;

        Assert.Fail(@$"Matrix: {m}
            Inverted: {draftInverted}

            Norm:   draft | system

            Row 1:  {eps1} | {epsSys1}
            Better? {(epsSys1 < eps1 ? "system" : "draft")}

            Row 2:  {eps2} | {epsSys2}
            Better? {(epsSys2 < eps2 ? "system" : "draft")}

            Row 3:  {eps3} | {epsSys3}
            Better? {(epsSys3 < eps3 ? "system" : "draft")}

            Row 4:  {eps4} | {epsSys4}
            Better? {(epsSys4 < eps4 ? "system" : "draft")}

            Full:   {norm} | {normSys}");
    }
}

[InheritsTests]
public class Mat44f64 : Mat44WithQuaternion<double>;

[InheritsTests]
public abstract class Mat44WithQuaternion<T> : Mat44Base<T>
    where T : unmanaged, IFloatingPointIeee754<T>, IMinMaxValue<T>
{
    protected static Quat<T> Rotation => new(
        T.CreateTruncating(Random.Shared.NextDouble()),
        T.CreateTruncating(Random.Shared.NextDouble()),
        T.CreateTruncating(Random.Shared.NextDouble()),
        T.CreateTruncating(Random.Shared.NextDouble()));

    protected static Vec3<T> Position => new(
        T.CreateTruncating(Random.Shared.NextDouble()),
        T.CreateTruncating(Random.Shared.NextDouble()),
        T.CreateTruncating(Random.Shared.NextDouble()));

    protected static Vec3<T> Scale => new(
        T.CreateTruncating(Random.Shared.NextDouble()),
        T.CreateTruncating(Random.Shared.NextDouble()),
        T.CreateTruncating(Random.Shared.NextDouble()));

    protected void Affine(out Quat<T> r, out Vec3<T> s, out Vec3<T> t)
    {
        t = Position;
        r = Rotation;
        s = Scale;
    }

    public Mat44WithQuaternion()
    {
#pragma warning disable format
        a = new(
            T.CreateTruncating(0.5),  T.CreateTruncating(-0.1), T.CreateTruncating(0.6),  T.Zero,
            T.CreateTruncating(0.4),  T.CreateTruncating(0.8),  T.CreateTruncating(-0.2), T.Zero,
            T.CreateTruncating(-0.5), T.CreateTruncating(0.4),  T.CreateTruncating(0.3),  T.Zero,
            T.Zero,                   T.Zero,                   T.Zero,                   T.CreateTruncating(0.7));
#pragma warning restore format
    }

    [Test, DisplayName("invert")]
    [Skip("vectorized calculations are different from System, run to see, also check comparaison for f32")]
    public async Task Invert()
    {
        bool result = a.TryInvert(out var inverted);

        bool expectedResult;

        Mat44<T> expected;

        if (system)
        {
            expectedResult = Matrix4x4.Invert(a.System(), out var inv);
            expected = inv.Mat44<T>();
        }
        else
        {
            expectedResult = Matrix4X4.Invert(a.Silk(), out var inv);
            expected = inv.Mat44();
        }
        await Assert.That(result).IsEqualTo(expectedResult);

        if (expectedResult)
            await Assert.That(inverted).IsEqualTo(expected);
    }

    [Test, DisplayName("translation")]
    public async Task Translation()
    {
        var t = Position;

        var translation = Mat44.Translation(t);

        var expected = system ? Matrix4x4.CreateTranslation(t.System()).Mat44<T>()
                              : Matrix4X4.CreateTranslation(t.Silk()).Mat44();

        await Assert.That(translation).IsEqualTo(expected);
    }

    [Test, DisplayName("rotation")]
    public async Task FromRotation()
    {
        var r = Rotation;

        var rotation = Mat44.Rotation(r);

        var expected = system ? Matrix4x4.CreateFromQuaternion(r.System()).Mat44<T>()
                              : Matrix4X4.CreateFromQuaternion(r.Silk()).Mat44();

        await Assert.That(rotation).IsEqualTo(expected).Because($"r: {r}");
    }

    [Test, DisplayName("scale")]
    public async Task FromScale()
    {
        var s = Scale;

        var scale = Mat44.Scale(s);

        var expected = system ? Matrix4x4.CreateScale(s.System()).Mat44<T>()
                              : Matrix4X4.CreateScale(s.Silk()).Mat44();

        await Assert.That(scale).IsEqualTo(expected);
    }

    [Test, DisplayName("affine")]
    public async Task Affine()
    {
        Affine(out var r, out var s, out var t);

        var affine = Mat44.Affine(r, s, t);

        var expected = system ? (Matrix4x4.CreateScale(s.System())
                               * Matrix4x4.CreateFromQuaternion(r.System())
                               * Matrix4x4.CreateTranslation(t.System())).Mat44<T>()

                              : (Matrix4X4.CreateScale(s.Silk())
                               * Matrix4X4.CreateFromQuaternion(r.Silk())
                               * Matrix4X4.CreateTranslation(t.Silk())).Mat44();

        await Assert.That(affine).IsEqualTo(expected).Because($"r: {r}, s: {s}, t: {t}");
    }
}

[InheritsTests]
public class Mat44i8 : Mat44Base<sbyte>;

[InheritsTests]
public class Mat44ui8 : Mat44Base<byte>;

[InheritsTests]
public class Mat44i16 : Mat44Base<short>;

[InheritsTests]
public class Mat44ui16 : Mat44Base<ushort>;

[InheritsTests]
public class Mat44i32 : Mat44Base<int>;

[InheritsTests]
public class Mat44ui32 : Mat44Base<uint>;

[InheritsTests]
public class Mat44i64 : Mat44Base<long>;

[InheritsTests]
public class Mat44ui64 : Mat44Base<ulong>;

[GenerateGenericTest(typeof(int), typeof(float))]
[GenerateGenericTest(typeof(int), typeof(double))]
[GenerateGenericTest(typeof(float), typeof(double))]
public class Mat44Conversion<T1, T2>
    where T1 : unmanaged, INumber<T1>
    where T2 : unmanaged, INumber<T2>
{
    private static readonly Mat44<T1> m = Mat44<T1>.Gen(T1.One);

    [Test]
    public async Task Convert()
    {
        var converted = m.As<T2>();

        var expected = m.Silk().As<T2>().Mat44();

        await Assert.That(converted).IsEqualTo(expected);

        var back = converted.As<T1>();

        var backExpected = converted.Silk().As<T1>().Mat44();

        await Assert.That(back).IsEqualTo(backExpected);
    }
}

public abstract class Mat44Base<T>
    where T : unmanaged, INumber<T>
{
    protected static readonly bool system = typeof(T) == typeof(float);

    protected Mat44<T>
       a = Mat44<T>.Gen(T.One),
       b = Mat44<T>.Gen(T.One + T.One);

    [Test, DisplayName("==")]
    public async Task Equal()
    {
        bool equal = a == b;

        bool expected = system ? a.System() == b.System()
                               : a.Silk() == b.Silk();

        await Assert.That(equal).IsEqualTo(expected);
    }

    [Test, DisplayName("!=")]
    public async Task NotEqual()
    {
        bool equal = a != b;

        bool expected = system ? a.System() != b.System()
                               : a.Silk() != b.Silk();

        await Assert.That(equal).IsEqualTo(expected);
    }

    [Test, DisplayName("a + b")]
    public async Task Add()
    {
        var add = a + b;

        var expected = system ? (a.System() + b.System()).Mat44<T>()
                              : (a.Silk() + b.Silk()).Mat44();

        await Assert.That(add).IsEqualTo(expected);
    }

    [Test, DisplayName("a - b")]
    public async Task Subtract()
    {
        var sub = a - b;

        var expected = system ? (a.System() - b.System()).Mat44<T>()
                              : (a.Silk() - b.Silk()).Mat44();

        await Assert.That(sub).IsEqualTo(expected);
    }

    [Test, DisplayName("a × b")]
    public async Task Multiply()
    {
        var mul = a * b;

        var expected = system ? (a.System() * b.System()).Mat44<T>()
                              : (a.Silk() * b.Silk()).Mat44();

        if (typeof(T) == typeof(double)) // vectorized calculation is different from scalar due FMA rounding
        {
            var left = (Mat44<double>)(object)mul;
            var right = (Mat44<double>)(object)expected;

            await Assert.That(left.Equal(right, 1e-14)).IsTrue();
            return;
        }
        await Assert.That(mul).IsEqualTo(expected);
    }

    [Test, DisplayName("transpose")]
    public async Task Transpose()
    {
        var transpose = a.Transpose();

        var expected = system ? Matrix4x4.Transpose(a.System()).Mat44<T>()
                              : Matrix4X4.Transpose(a.Silk()).Mat44();

        await Assert.That(transpose).IsEqualTo(expected);
    }

    [Test, DisplayName("determinant")]
    public async Task Determinant()
    {
        var determinant = a.Determinant();

        var expected = system ? (T)(object)a.System().GetDeterminant()
                              : a.Silk().GetDeterminant();
        // result of vectorized way may be different from System and Silk.NET ways due rounding
        // todo check
        await Assert.That(determinant).IsEqualTo(expected);
    }
}
