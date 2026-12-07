using Silk.NET.Maths;

namespace System.Numerics.Vec3Tests;

/* need more time investments
    1) random generation with saving/formatting
    2) provide more edge cases with better way */

[GenerateGenericTest(typeof(int), typeof(float))]
[GenerateGenericTest(typeof(int), typeof(double))]
[GenerateGenericTest(typeof(float), typeof(double))]
public class Vec3Conversion<T1, T2>
    where T1 : unmanaged, INumber<T1>
    where T2 : unmanaged, INumber<T2>
{
    protected readonly Vec3<T1> v = Vec3<T1>.Gen(T1.One + T1.One);

    [Test]
    public async Task Convert()
    {
        var converted = v.As<T2>();

        var expected = v.Silk().As<T2>().Vec3();

        await Assert.That(converted).IsEqualTo(expected);

        var reverse = converted.As<T1>();

        var reverseExpected = converted.Silk().As<T1>().Vec3();

        await Assert.That(reverse).IsEqualTo(reverseExpected);
    }
}

[InheritsTests]
public class Vec3f32 : Vec3Root<float>;

[InheritsTests]
public class Vec3f64 : Vec3Root<double>;

[InheritsTests]
public class Vec3i8 : Vec3Signed<sbyte>;

[InheritsTests]
public class Vec3ui8 : Vec3Base<byte>;

[InheritsTests]
public class Vec3i16 : Vec3Signed<short>;

[InheritsTests]
public class Vec3ui16 : Vec3Base<ushort>;

[InheritsTests]
public class Vec3i32 : Vec3Signed<int>;

[InheritsTests]
public class Vec3ui32 : Vec3Base<uint>;

[InheritsTests]
public class Vec3i64 : Vec3Signed<long>;

[InheritsTests]
public class Vec3ui64 : Vec3Base<ulong>;

[InheritsTests]
public abstract class Vec3Root<T> : Vec3Base<T>
    where T : unmanaged, INumber<T>, IRootFunctions<T>
{
    [Test, DisplayName("len")]
    public async Task Length()
    {
        var length = a.Length();

        var expected = a.Silk().Length;

        await Assert.That(length).IsEqualTo(expected);
    }

    [Test, DisplayName("dist")]
    public async Task Distance()
    {
        var distance = a.Distance(b);

        var expected = Vector3D.Distance(a.Silk(), b.Silk());

        await Assert.That(distance).IsEqualTo(expected);
    }

    [Test, DisplayName("norm")]
    public async Task Normalize()
    {
        var normal = a.Normalize();

        var expected = Vector3D.Normalize(a.Silk()).Vec3();

        await Assert.That(normal).IsEqualTo(expected);
    }

    [Test, DisplayName("sqrt")]
    public async Task SquareRoot()
    {
        var root = a.SquareRoot();

        var expected = Vector3D.SquareRoot(a.Silk()).Vec3();

        await Assert.That(root).IsEqualTo(expected);
    }
}

[InheritsTests]
public abstract class Vec3Signed<T> : Vec3Base<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>
{
    [Test, DisplayName("abs")]
    public async Task Abs()
    {
        var negative = -a;

        var abs = negative.Abs();

        var expected = Vector3D.Abs((-a).Silk()).Vec3();

        await Assert.That(abs).IsEqualTo(expected);
    }
}

public abstract class Vec3Base<T>
    where T : unmanaged, INumber<T>
{
    protected readonly Vec3<T>
       a = Vec3<T>.Gen(T.One),
       b = Vec3<T>.Gen(T.One + T.One),
       min = Vec3<T>.Gen(-T.One),
       max = Vec3<T>.Gen(T.One);

    [Test, DisplayName("a + b")]
    public async Task Add()
    {
        var add = a + b;

        var expected = (a.Silk() + b.Silk()).Vec3();

        await Assert.That(add).IsEqualTo(expected);
    }

    [Test, DisplayName("a - b")]
    public async Task Subtract()
    {
        var sub = a - b;

        var expected = (a.Silk() - b.Silk()).Vec3();

        await Assert.That(sub).IsEqualTo(expected);
    }

    [Test, DisplayName("a × b")]
    public async Task Dot()
    {
        var dot = a.Dot(b);

        var expected = Vector3D.Dot(a.Silk(), b.Silk());

        await Assert.That(dot).IsEqualTo(expected);
    }

    [Test, DisplayName("a × b (element wise)")]
    public async Task Multiply()
    {
        var mul = a * b;

        var expected = (a.Silk() * b.Silk()).Vec3();

        await Assert.That(mul).IsEqualTo(expected);
    }

    [Test, DisplayName("a / b (element wise)")]
    public async Task Divide()
    {
        var div = a / b;

        var expected = (a.Silk() / b.Silk()).Vec3();

        await Assert.That(div).IsEqualTo(expected);
    }

    [Test, DisplayName("sum")]
    public async Task Sum()
    {
        var sum = a.Sum();

        var expected = a.X + a.Y + a.Z;

        await Assert.That(sum).IsEqualTo(expected);
    }

    [Test, DisplayName("min")]
    public async Task Min()
    {
        var m = min.Min(max);

        var expected = Vector3D.Min(min.Silk(), max.Silk()).Vec3();

        await Assert.That(m).IsEqualTo(expected);

        m = max.Min(min);

        expected = Vector3D.Min(max.Silk(), min.Silk()).Vec3();

        await Assert.That(m).IsEqualTo(expected);
    }

    [Test, DisplayName("max")]
    public async Task Max()
    {
        var m = min.Max(max);

        var expected = Vector3D.Max(min.Silk(), max.Silk()).Vec3();

        await Assert.That(m).IsEqualTo(expected);

        m = max.Max(min);

        expected = Vector3D.Max(max.Silk(), min.Silk()).Vec3();

        await Assert.That(m).IsEqualTo(expected);
    }

    [Test, DisplayName("clamp")]
    public async Task Clamp()
    {
        var clamp = a.Clamp(min, max);

        var expected = Vector3D.Clamp(a.Silk(), min.Silk(), max.Silk()).Vec3();

        await Assert.That(clamp).IsEqualTo(expected);
    }

    [Test, DisplayName("lerp")]
    public async Task Lerp()
    {
        var amount = T.One + T.One + T.One;

        var lerp = a.Lerp(b, amount);

        var expected = Vector3D.Lerp(a.Silk(), b.Silk(), amount).Vec3();

        await Assert.That(lerp).IsEqualTo(expected);
    }

    [Test, DisplayName("cross")]
    public async Task Cross()
    {
        var cross = a.Cross(b);

        var expected = Vector3D.Cross(a.Silk(), b.Silk()).Vec3();

        await Assert.That(cross).IsEqualTo(expected);
    }

    [Test, DisplayName("len²")]
    public async Task LengthSquared()
    {
        var length = a.LengthSquared();

        var expected = a.Silk().LengthSquared;

        await Assert.That(length).IsEqualTo(expected);
    }

    [Test, DisplayName("dist²")]
    public async Task DistanceSquared()
    {
        var distance = a.DistanceSquared(b);

        var expected = Vector3D.DistanceSquared(a.Silk(), b.Silk());

        await Assert.That(distance).IsEqualTo(expected);
    }
}
