using System.Runtime.Intrinsics.X86;

namespace System.Numerics;

/* ???

this SHIT CARGO CULT mirror System.Numerics.Vector2 handy asm to produce scalar moves as expected in call cases

actually it's AVX `vmovs{scalar size}` to xmm -> right ops -> `vmovs{scalar size} to ptr` -> feels good

slower in stress then naive cause JIT can't prove offsets and use regs instead, pls let me know JIT or ME is DUMMY */

public partial struct Vec2<T>
{
    [Obsolete("hardcoded for disasm")]
    [MethodImpl(AggressiveInlining)]
    public static Vec2<T> operator +(Vec2<T> a, Vec2<T> b)
    {
        /* ???
        check generated asm
        double <-> 64-bit word */
        if (SizeOf<T>() == 4 && Vector128<T>.IsSupported && Vector128.IsHardwareAccelerated)
        {
            //return (a.As128() + b.As128()).Vec2(); // this way use WithElement call

            //var x = Vector128.CreateScalarUnsafe(BitCast<Vec2<T>, double>(a)).As<double, T>();

            //var y = Vector128.CreateScalarUnsafe(BitCast<Vec2<T>, double>(b)).As<double, T>();

            //return BitCast<double, Vec2<T>>((x + y).AsDouble().ToScalar());

            unsafe
            {
                double sa = BitCast<Vec2<T>, double>(a);

                double ba = BitCast<Vec2<T>, double>(b);

                var x = Avx.LoadScalarVector128(&sa).As<double, T>();

                var y = Avx.LoadScalarVector128(&ba).As<double, T>();

                return BitCast<double, Vec2<T>>((x + y).AsDouble().ToScalar());
            }
        }
        return new(a.X + b.X, a.Y + b.Y);
    }
}
