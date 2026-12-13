namespace System.Numerics.RectTests;

[InheritsTests]
public class Rectf32 : RectBase<float>;

[InheritsTests]
public class Rectf64 : RectBase<double>;

[InheritsTests]
public class Recti16 : RectBase<short>;

[InheritsTests]
public class Rectui16 : RectBase<ushort>;

[InheritsTests]
public class Recti32 : RectBase<int>;

[InheritsTests]
public class Rectui32 : RectBase<uint>;

[InheritsTests]
public class Recti64 : RectBase<long>;

[InheritsTests]
public class Rectui64 : RectBase<ulong>;

public class RectBase<T>
    where T : unmanaged, INumber<T>
{
    protected static readonly Vec4<T> sX = new(T.One, T.Zero, T.One, T.Zero),
                                      sY = new(T.Zero, T.One, T.Zero, T.One);
    protected readonly Rect<T>
       a = new(new(T.CreateChecked(5)), new(T.CreateChecked(8))),
       b = new(new(T.CreateChecked(7)), new(T.CreateChecked(10)));

    // checks commutative behavior with exclusive version
    private static async Task Commutative(Func<bool, bool, bool, bool> predicate,
        Rect<T> a, Rect<T> b,
        Func<Rect<T>, Rect<T>, bool> f,
        Func<Rect<T>, Rect<T>, bool> ex,
        bool expected = true, bool edge = true)
    {
        bool result = f(a, b);

        await Assert.That(result).IsEqualTo(f(b, a));
        await Assert.That(result).IsEqualTo(expected);

        bool resultExclusive = ex(a, b);

        await Assert.That(resultExclusive).IsEqualTo(ex(b, a));

        await Assert.That(predicate(edge, result, resultExclusive)).IsTrue();
    }

    [Test, DisplayName("overlaps")]
    public async Task Overlaps()
    {
        var f = Rect.Overlaps<T>;
        var ex = Rect.OverlapsExclusive<T>;

        var (a, b) = (this.a, this.b);

        b = (b.Vec4() + sY).Rect();

        await Commutative(Predicate, a, b, f, ex);

        b = (b.Vec4() - sX * T.CreateChecked(2)).Rect();

        await Commutative(Predicate, a, b, f, ex);

        b = (b.Vec4() - sY * T.CreateChecked(3)).Rect();

        await Commutative(Predicate, a, b, f, ex);

        b = (b.Vec4() - sX * T.CreateChecked(4)).Rect();

        await Commutative(Predicate, a, b, f, ex, expected: false, edge: false);

        b = new(new(T.CreateChecked(6)), new(T.CreateChecked(7)));

        await Commutative(Predicate, a, b, f, ex, edge: false);

        bool Predicate(bool edge, bool inclusive, bool exclusive) => edge ^ a == b ^ (inclusive == exclusive);
    }

    [Test, DisplayName("intersects")]
    public async Task Intersects()
    {
        var f = Rect.Intersects<T>;
        var ex = Rect.IntersectsExclusive<T>;

        var (a, b) = (this.a, this.b);

        b = (b.Vec4() + sY).Rect();

        await Commutative(Predicate, a, b, f, ex);

        b = (b.Vec4() - sX * T.CreateChecked(2)).Rect();

        await Commutative(Predicate, a, b, f, ex);

        b = (b.Vec4() - sY * T.CreateChecked(3)).Rect();

        await Commutative(Predicate, a, b, f, ex);

        b = (b.Vec4() - sX * T.CreateChecked(4)).Rect();

        await Commutative(Predicate, a, b, f, ex, expected: false, edge: false);

        b = new(new(T.CreateChecked(6)), new(T.CreateChecked(7)));

        await Commutative(Predicate, a, b, f, ex, expected: false, edge: false);

        static bool Predicate(bool edge, bool inclusive, bool exclusive) => edge ^ (inclusive == exclusive);
    }

    [Test, DisplayName("contains")]
    public async Task Contains()
    {
        var (a, b) = (this.a, new Rect<T>(new(T.CreateChecked(6)), new(T.CreateChecked(7))));

        bool contains = a.Contains(b);

        await Assert.That(contains).IsEqualTo(!b.Contains(a));
    }

    [Test, DisplayName("contains (point)")]
    public async Task ContainsPoint()
    {
        bool contains = a.Contains(new Vec2<T>(T.CreateChecked(6)));

        await Assert.That(contains).IsEqualTo(!a.Contains(new Vec2<T>(T.CreateChecked(9))));
    }
}
