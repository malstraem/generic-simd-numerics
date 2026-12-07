using Silk.NET.Maths;

namespace System.Numerics.Vec2Tests;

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
    protected readonly Vec2<T1> v = Vec2<T1>.Gen(T1.One + T1.One);

    [Test]
    public async Task Convert()
    {
        var converted = v.As<T2>();

        var expected = v.Silk().As<T2>().Vec2();

        await Assert.That(converted).IsEqualTo(expected);

        var reverse = converted.As<T1>();

        var reverseExpected = converted.Silk().As<T1>().Vec2();

        await Assert.That(reverse).IsEqualTo(reverseExpected);
    }
}

[InheritsTests]
public class Vec2f32 : Vec2Root<float>
{
    [Test, DisplayName("cross")]
    public async Task Cross()
    {
        float cross = a.Cross(b);

        float expected = Vector2.Cross(a.System(), b.System());

        await Assert.That(cross).IsEqualTo(expected);
    }
}

[InheritsTests]
public class Vec2f64 : Vec2Root<double>;

[InheritsTests]
public class Vec2i8 : Vec2Signed<sbyte>;

[InheritsTests]
public class Vec2ui8 : Vec2Base<byte>;

[InheritsTests]
public class Vec2i16 : Vec2Signed<short>;

[InheritsTests]
public class Vec2ui16 : Vec2Base<ushort>;

[InheritsTests]
public class Vec2i32 : Vec2Signed<int>;

[InheritsTests]
public class Vec2ui32 : Vec2Base<uint>;

[InheritsTests]
public class Vec2i64 : Vec2Signed<long>;

[InheritsTests]
public class Vec2ui64 : Vec2Base<ulong>;

[InheritsTests]
public abstract class Vec2Root<T> : Vec2Base<T>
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

        var expected = Vector2D.Distance(a.Silk(), b.Silk());

        await Assert.That(distance).IsEqualTo(expected);
    }

    [Test, DisplayName("norm")]
    public async Task Normalize()
    {
        var normal = a.Normalize();

        var expected = Vector2D.Normalize(a.Silk()).Vec2();

        await Assert.That(normal).IsEqualTo(expected);
    }

    [Test, DisplayName("sqrt")]
    public async Task SquareRoot()
    {
        var root = a.SquareRoot();

        var expected = Vector2D.SquareRoot(a.Silk()).Vec2();

        await Assert.That(root).IsEqualTo(expected);
    }
}

[InheritsTests]
public abstract class Vec2Signed<T> : Vec2Base<T>
    where T : unmanaged, INumber<T>, ISignedNumber<T>
{
    [Test, DisplayName("abs")]
    public async Task Abs()
    {
        var negative = -a;

        var abs = negative.Abs();

        var expected = Vector2D.Abs((-a).Silk()).Vec2();

        await Assert.That(abs).IsEqualTo(expected);
    }
}

public abstract class Vec2Base<T>
    where T : unmanaged, INumber<T>
{
    protected readonly Vec2<T>
       a = Vec2<T>.Gen(T.One),
       b = Vec2<T>.Gen(T.One + T.One),
       min = Vec2<T>.Gen(-T.One),
       max = Vec2<T>.Gen(T.One);

    [Test, DisplayName("a + b")]
    public async Task Add()
    {
        var add = a + b;

        var expected = (a.Silk() + b.Silk()).Vec2();

        await Assert.That(add).IsEqualTo(expected);
    }

    [Test, DisplayName("a - b")]
    public async Task Subtract()
    {
        var sub = a - b;

        var expected = (a.Silk() - b.Silk()).Vec2();

        await Assert.That(sub).IsEqualTo(expected);
    }

    [Test, DisplayName("a × b")]
    public async Task Dot()
    {
        var dot = a.Dot(b);

        var expected = Vector2D.Dot(a.Silk(), b.Silk());

        await Assert.That(dot).IsEqualTo(expected);
    }

    [Test, DisplayName("a × b (element wise)")]
    public async Task Multiply()
    {
        var mul = a * b;

        var expected = (a.Silk() * b.Silk()).Vec2();

        await Assert.That(mul).IsEqualTo(expected);
    }

    [Test, DisplayName("a / b (element wise)")]
    public async Task Divide()
    {
        var div = a / b;

        var expected = (a.Silk() / b.Silk()).Vec2();

        await Assert.That(div).IsEqualTo(expected);
    }

    [Test, DisplayName("sum")]
    public async Task Sum()
    {
        var sum = a.Sum();

        var expected = a.X + a.Y;

        await Assert.That(sum).IsEqualTo(expected);
    }

    [Test, DisplayName("min")]
    public async Task Min()
    {
        var m = min.Min(max);

        var expected = Vector2D.Min(min.Silk(), max.Silk()).Vec2();

        await Assert.That(m).IsEqualTo(expected);

        m = max.Min(min);

        expected = Vector2D.Min(max.Silk(), min.Silk()).Vec2();

        await Assert.That(m).IsEqualTo(expected);
    }

    [Test, DisplayName("max")]
    public async Task Max()
    {
        var m = min.Max(max);

        var expected = Vector2D.Max(min.Silk(), max.Silk()).Vec2();

        await Assert.That(m).IsEqualTo(expected);

        m = max.Max(min);

        expected = Vector2D.Max(max.Silk(), min.Silk()).Vec2();

        await Assert.That(m).IsEqualTo(expected);
    }

    [Test, DisplayName("clamp")]
    public async Task Clamp()
    {
        var clamp = a.Clamp(min, max);

        var expected = Vector2D.Clamp(a.Silk(), min.Silk(), max.Silk()).Vec2();

        await Assert.That(clamp).IsEqualTo(expected);
    }

    [Test, DisplayName("lerp")]
    public async Task Lerp()
    {
        var amount = T.One + T.One + T.One;

        var lerp = a.Lerp(b, amount);

        var expected = Vector2D.Lerp(a.Silk(), b.Silk(), amount).Vec2();

        await Assert.That(lerp).IsEqualTo(expected);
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

        var expected = Vector2D.DistanceSquared(a.Silk(), b.Silk());

        await Assert.That(distance).IsEqualTo(expected);
    }
}
