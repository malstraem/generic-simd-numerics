using Silk.NET.Maths;

namespace System.Numerics;

// only for tests
internal static class RectExtensions
{
    extension<T>(Rect<T> rect)
        where T : unmanaged, INumber<T>
    {
        public static Rect<T> Gen(T num) => new(num++, num++, num++, num++);

        public Rectangle<T> Silk() => new(rect.Min.Silk(), rect.Max.Silk() - rect.Min.Silk());
    }
}
