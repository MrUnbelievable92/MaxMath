using System.Runtime.CompilerServices;
using MaxMath.CompilerServices;
using MaxMath.Intrinsics;

using static Unity.Burst.Intrinsics.X86;

namespace MaxMath
{
    unsafe public static partial class math
    {
        /// <summary>       Converts a <see cref="byte"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(byte x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromByte(x, promise.Promises(Promise.NonZero));
        }

        /// <summary>       Converts each value in a <see cref="byte2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(byte2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_ph(x, promise.Promises(Promise.NonZero), 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(byte3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_ph(x, promise.Promises(Promise.NonZero), 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(byte4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_ph(x, promise.Promises(Promise.NonZero), 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(byte8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_ph(x, promise.Promises(Promise.NonZero), 8);
            }
            else
            {
                return new half8(tohalfunsafe(x.x0, promise), tohalfunsafe(x.x1, promise), tohalfunsafe(x.x2, promise), tohalfunsafe(x.x3, promise), tohalfunsafe(x.x4, promise), tohalfunsafe(x.x5, promise), tohalfunsafe(x.x6, promise), tohalfunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte16"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half16 tohalfunsafe(byte16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu8_ph(x);
            }
            else
            {
                return new half16(tohalfunsafe(x.v8_0, promise), tohalfunsafe(x.v8_8, promise));
            }
        }


        /// <summary>       Converts a <see cref="ushort"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(ushort x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromUShort(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
        }

        /// <summary>       Converts each value in a <see cref="ushort2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(ushort2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(ushort3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(ushort4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(ushort8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, 8);
            }
            else
            {
                return new half8(tohalfunsafe(x.x0, promise), tohalfunsafe(x.x1, promise), tohalfunsafe(x.x2, promise), tohalfunsafe(x.x3, promise), tohalfunsafe(x.x4, promise), tohalfunsafe(x.x5, promise), tohalfunsafe(x.x6, promise), tohalfunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort16"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half16 tohalfunsafe(ushort16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu16_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
            }
            else
            {
                return new half16(tohalfunsafe(x.v8_0, promise), tohalfunsafe(x.v8_8, promise));
            }
        }


        /// <summary>       Converts a <see cref="uint"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(uint x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromUInt(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
        }

        /// <summary>       Converts each value in a <see cref="uint2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(uint2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="uint3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(uint3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="uint4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(uint4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="uint8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(uint8 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
            }
            else
            {
                return new half8(tohalfunsafe(x.v4_0, promise), tohalfunsafe(x.v4_4, promise));
            }
        }


        /// <summary>       Converts a <see cref="ulong"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(ulong x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromULong(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
        }

        /// <summary>       Converts each value in a <see cref="ulong2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(ulong2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu64_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ulong3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(ulong3 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu64_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, elements: 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.xy, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ulong4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(ulong4 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu64_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, elements: 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.xy, promise), tohalfunsafe(x.zw, promise));
            }
        }


        /// <summary>       Converts a <see cref="UInt128"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [0, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [0, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(UInt128 x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromUInt128(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
        }


        /// <summary>       Converts an <see cref="sbyte"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(sbyte x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromSByte(x, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater));
        }

        /// <summary>       Converts each value in an <see cref="sbyte2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(sbyte2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_ph(x, promiseNonZero: promise.Promises(Promise.NonZero), promiseNotNegative: promise.Promises(Promise.ZeroOrGreater), 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(sbyte3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_ph(x, promise.Promises(Promise.NonZero), promiseNotNegative: promise.Promises(Promise.ZeroOrGreater), 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(sbyte4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_ph(x, promise.Promises(Promise.NonZero), promiseNotNegative: promise.Promises(Promise.ZeroOrGreater), 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(sbyte8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_ph(x, promise.Promises(Promise.NonZero), promiseNotNegative: promise.Promises(Promise.ZeroOrGreater), 8);
            }
            else
            {
                return new half8(tohalfunsafe(x.x0, promise), tohalfunsafe(x.x1, promise), tohalfunsafe(x.x2, promise), tohalfunsafe(x.x3, promise), tohalfunsafe(x.x4, promise), tohalfunsafe(x.x5, promise), tohalfunsafe(x.x6, promise), tohalfunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte16"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half16 tohalfunsafe(sbyte16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi8_ph(x, promise.Promises(Promise.NonZero), promiseNotNegative: promise.Promises(Promise.ZeroOrGreater));
            }
            else
            {
                return new half16(tohalfunsafe(x.v8_0, promise), tohalfunsafe(x.v8_8, promise));
            }
        }


        /// <summary>       Converts a <see cref="short"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(short x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromShort(x, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), absBelow2pow11: promise.Promises(Promise.Unsafe0));
        }

        /// <summary>       Converts each value in a <see cref="short2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(short2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_ph(x, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), absBelow2pow11: promise.Promises(Promise.Unsafe0), 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(short3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_ph(x, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), absBelow2pow11: promise.Promises(Promise.Unsafe0), 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(short4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_ph(x, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), absBelow2pow11: promise.Promises(Promise.Unsafe0), 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(short8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_ph(x, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), absBelow2pow11: promise.Promises(Promise.Unsafe0), 8);
            }
            else
            {
                return new half8(tohalfunsafe(x.x0, promise), tohalfunsafe(x.x1, promise), tohalfunsafe(x.x2, promise), tohalfunsafe(x.x3, promise), tohalfunsafe(x.x4, promise), tohalfunsafe(x.x5, promise), tohalfunsafe(x.x6, promise), tohalfunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short16"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half16 tohalfunsafe(short16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi16_ph(x, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), absBelow2pow11: promise.Promises(Promise.Unsafe0));
            }
            else
            {
                return new half16(tohalfunsafe(x.v8_0, promise), tohalfunsafe(x.v8_8, promise));
            }
        }


        /// <summary>       Converts an <see cref="int"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(int x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromInt(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
        }

        /// <summary>       Converts each value in an <see cref="int2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(int2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, elements: 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="int3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(int3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, elements: 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="int4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(int4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, elements: 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="int8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(int8 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi32_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
            }
            else
            {
                return new half8(tohalfunsafe(x.v4_0, promise), tohalfunsafe(x.v4_4, promise));
            }
        }


        /// <summary>       Converts a <see cref="long"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(long x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromLong(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
        }

        /// <summary>       Converts each value in a <see cref="long2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(long2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi64_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="long3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(long3 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi64_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, elements: 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.xy, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="long4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(long4 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi64_ph(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2, elements: 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.xy, promise), tohalfunsafe(x.zw, promise));
            }
        }


        /// <summary>       Converts an <see cref="Int128"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NonZero"/> flag set returns incorrect results for input values equal to 0.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns incorrect results for negative input values.       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns incorrect results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe1"/> flag set returns incorrect results for input values outside the interval [-2047, 2047].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(Int128 x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromInt128(x, (half)float.PositiveInfinity, nonZero: promise.Promises(Promise.NonZero), nonNegative: promise.Promises(Promise.ZeroOrGreater), inRange: promise.CountUnsafeLevels() >= 1, absBelow2pow11: promise.CountUnsafeLevels() >= 2);
        }


        /// <summary>       Converts a <see cref="quarter"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(quarter x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.ToHalf(x, inRange: promise.Promises(Promise.NoOverflow), abs: promise.Promises(Promise.ZeroOrGreater));
        }

        /// <summary>       Converts each value in a <see cref="quarter2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(quarter2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtpq_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), elements: 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="quarter3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(quarter3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtpq_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), elements: 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="quarter4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(quarter4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtpq_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), elements: 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="quarter8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(quarter8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtpq_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), elements: 4);
            }
            else
            {
                return new half8(tohalfunsafe(x.x0, promise), tohalfunsafe(x.x1, promise), tohalfunsafe(x.x2, promise), tohalfunsafe(x.x3, promise), tohalfunsafe(x.x4, promise), tohalfunsafe(x.x5, promise), tohalfunsafe(x.x6, promise), tohalfunsafe(x.x7, promise));
            }
        }
        
        /// <summary>       Converts each value in a <see cref="quarter16"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half16 tohalfunsafe(quarter16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtpq_ph(x);
            }
            else
            {
                return new half16(tohalfunsafe(x.v8_0, promise), tohalfunsafe(x.v8_8, promise));
            }
        }

        
        /// <summary>       Converts a <see cref="float"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(float x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromFloat(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
        }

        /// <summary>       Converts each value in a <see cref="float2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(float2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtps_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 2);
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="float3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(float3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtps_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="float4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(float4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtps_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise), tohalfunsafe(x.z, promise), tohalfunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="float8"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half8 tohalfunsafe(float8 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtps_ph(x);
            }
            else
            {
                return new half8(tohalfunsafe(x.v4_0, promise), tohalfunsafe(x.v4_4, promise));
            }
        }


        /// <summary>       Converts a <see cref="double"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(double x, Promise promise = Promise.Nothing)
        {
            return MaxMath.half.FromDouble(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
        }

        /// <summary>       Converts each value in a <see cref="double2"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half2 tohalfunsafe(double2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtpd_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
            }
            else
            {
                return new half2(tohalfunsafe(x.x, promise), tohalfunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="double3"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half3 tohalfunsafe(double3 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtpd_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 3);
            }
            else
            {
                return new half3(tohalfunsafe(x.xy, promise), tohalfunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="double4"/> to its respective <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half4 tohalfunsafe(double4 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtpd_ph(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 4);
            }
            else
            {
                return new half4(tohalfunsafe(x.xy, promise), tohalfunsafe(x.zw, promise));
            }
        }

        
        /// <summary>       Converts a <see cref="quadruple"/> to its <see cref="half"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-65504, 65504].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="half"/> value, which applies to input values with an absolute value that lies in the interval (2.98023223876953125E-8, 6.0975551605224609375E-5].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static half tohalfunsafe(quadruple x, Promise promise = Promise.NoOverflow)
        {
            return MaxMath.quadruple.ToHalf(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
        }
    }
}
