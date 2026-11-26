using System.Runtime.Intrinsics.X86;

namespace System.Numerics;

public partial struct Vec4<T>
{
    /// <summary>Compute <c>(a * b) + c</c>.</summary>
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> Estimate(Vec4<T> b, Vec4<T> c)
    {
        if (typeof(T) == typeof(float) && Fma.IsSupported)
            return Fma.MultiplyAdd(this.As128().AsSingle(), b.As128().AsSingle(), c.As128().AsSingle()).As<float, T>().Vec4();

        if (typeof(T) == typeof(double) && Fma.IsSupported)
            return Fma.MultiplyAdd(this.As256().AsDouble(), b.As256().AsDouble(), c.As256().AsDouble()).As<double, T>().Vec4();

        return (this * b) + c;
    }

    /// <summary>Compute <c>c - (a * b)</c>.</summary>
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> EstimateNegated(Vec4<T> b, Vec4<T> c)
    {
        if (typeof(T) == typeof(float) && Fma.IsSupported)
            return Fma.MultiplyAddNegated(this.As128().AsSingle(), b.As128().AsSingle(), c.As128().AsSingle()).As<float, T>().Vec4();

        if (typeof(T) == typeof(double) && Fma.IsSupported)
            return Fma.MultiplyAddNegated(this.As256().AsDouble(), b.As256().AsDouble(), c.As256().AsDouble()).As<double, T>().Vec4();

        return c - (this * b);
    }

    /// <summary>Compute <c>(a * b) - c</c>.</summary>
    [MethodImpl(AggressiveInlining)]
    internal Vec4<T> EstimateSubtract(Vec4<T> b, Vec4<T> c)
    {
        if (typeof(T) == typeof(float) && Fma.IsSupported)
            return Fma.MultiplySubtract(this.As128().AsSingle(), b.As128().AsSingle(), c.As128().AsSingle()).As<float, T>().Vec4();

        if (typeof(T) == typeof(double) && Fma.IsSupported)
            return Fma.MultiplySubtract(this.As256().AsDouble(), b.As256().AsDouble(), c.As256().AsDouble()).As<double, T>().Vec4();

        return (this * b) - c;
    }
}
