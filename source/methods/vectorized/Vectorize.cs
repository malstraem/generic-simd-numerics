using System.Diagnostics.CodeAnalysis;

namespace System.Numerics;

// unworthy leaves unnecessary stack copies
// looks like helper calls affecting struct promotion
// using & instead of && produce better asm but still emits one extra vector load instead of folding that load into ops
// :(
internal static class Vectorize
{
    [MethodImpl(AggressiveInlining)]
    internal static unsafe bool Is128<T>([ConstantExpected] int size)
        where T : unmanaged
            => sizeof(T) == size & Vector128<T>.IsSupported & Vector128.IsHardwareAccelerated;

    [MethodImpl(AggressiveInlining)]
    internal static unsafe bool Is256<T>([ConstantExpected] int size)
        where T : unmanaged
            => sizeof(T) == size & Vector256<T>.IsSupported & Vector256.IsHardwareAccelerated;
}
