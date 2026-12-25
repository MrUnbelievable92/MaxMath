using System.Runtime.CompilerServices;
using MaxMath.CompilerServices;
using MaxMath.Intrinsics;

using static Unity.Burst.Intrinsics.X86;

namespace MaxMath
{
    unsafe public static partial class math
    {
        /// <summary>       Converts a <see cref="byte"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(byte x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.GetInteger(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
        }

        /// <summary>       Converts each value in a <see cref="byte2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(byte2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(byte3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(byte4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(byte8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 8);
            }
            else
            {
                return new quarter8(toquarterunsafe(x.x0, promise), toquarterunsafe(x.x1, promise), toquarterunsafe(x.x2, promise), toquarterunsafe(x.x3, promise), toquarterunsafe(x.x4, promise), toquarterunsafe(x.x5, promise), toquarterunsafe(x.x6, promise), toquarterunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte16"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter16 toquarterunsafe(byte16 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
            else
            {
                return new quarter16(toquarterunsafe(x.x0, promise), toquarterunsafe(x.x1, promise), toquarterunsafe(x.x2, promise), toquarterunsafe(x.x3, promise), toquarterunsafe(x.x4, promise), toquarterunsafe(x.x5, promise), toquarterunsafe(x.x6, promise), toquarterunsafe(x.x7, promise), toquarterunsafe(x.x8, promise), toquarterunsafe(x.x9, promise), toquarterunsafe(x.x10, promise), toquarterunsafe(x.x11, promise), toquarterunsafe(x.x12, promise), toquarterunsafe(x.x13, promise), toquarterunsafe(x.x14, promise), toquarterunsafe(x.x15, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="byte32"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter32 toquarterunsafe(byte32 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
            else
            {
                return new quarter32(toquarterunsafe(x.v16_0, promise), toquarterunsafe(x.v16_16, promise));
            }
        }


        /// <summary>       Converts a <see cref="ushort"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(ushort x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.GetInteger(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
        }

        /// <summary>       Converts each value in a <see cref="ushort2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(ushort2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(ushort3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(ushort4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(ushort8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 8);
            }
            else
            {
                return new quarter8(toquarterunsafe(x.x0, promise), toquarterunsafe(x.x1, promise), toquarterunsafe(x.x2, promise), toquarterunsafe(x.x3, promise), toquarterunsafe(x.x4, promise), toquarterunsafe(x.x5, promise), toquarterunsafe(x.x6, promise), toquarterunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ushort16"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter16 toquarterunsafe(ushort16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
            else
            {
                return new quarter16(toquarterunsafe(x.v8_0, promise), toquarterunsafe(x.v8_8, promise));
            }
        }


        /// <summary>       Converts a <see cref="uint"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(uint x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.GetInteger(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
        }

        /// <summary>       Converts each value in a <see cref="uint2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(uint2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="uint3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(uint3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="uint4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(uint4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="uint8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(uint8 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
            else
            {
                return new quarter8(toquarterunsafe(x.v4_0, promise), toquarterunsafe(x.v4_4, promise));
            }
        }


        /// <summary>       Converts a <see cref="ulong"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(ulong x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.GetInteger(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
        }

        /// <summary>       Converts each value in a <see cref="ulong2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(ulong2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepu64_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ulong3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(ulong3 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu64_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.xy, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="ulong4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(ulong4 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepu64_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.xy, promise), toquarterunsafe(x.zw, promise));
            }
        }
        

        /// <summary>       Converts a <see cref="UInt128"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [0, 15].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(UInt128 x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.GetInteger(x.lo64, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
        }


        /// <summary>       Converts an <see cref="sbyte"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(sbyte x, Promise promise = Promise.Nothing)
        {
            if (promise.Promises(Promise.ZeroOrGreater))
            {
                return toquarterunsafe((byte)x, promise);
            }
            else
            {
                return MaxMath.quarter.FromSByte(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(sbyte2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(sbyte3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(sbyte4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(sbyte8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 8);
            }
            else
            {
                return new quarter8(toquarterunsafe(x.x0, promise), toquarterunsafe(x.x1, promise), toquarterunsafe(x.x2, promise), toquarterunsafe(x.x3, promise), toquarterunsafe(x.x4, promise), toquarterunsafe(x.x5, promise), toquarterunsafe(x.x6, promise), toquarterunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte16"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter16 toquarterunsafe(sbyte16 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater));
            }
            else
            {
                return new quarter16(toquarterunsafe(x.x0, promise), toquarterunsafe(x.x1, promise), toquarterunsafe(x.x2, promise), toquarterunsafe(x.x3, promise), toquarterunsafe(x.x4, promise), toquarterunsafe(x.x5, promise), toquarterunsafe(x.x6, promise), toquarterunsafe(x.x7, promise), toquarterunsafe(x.x8, promise), toquarterunsafe(x.x9, promise), toquarterunsafe(x.x10, promise), toquarterunsafe(x.x11, promise), toquarterunsafe(x.x12, promise), toquarterunsafe(x.x13, promise), toquarterunsafe(x.x14, promise), toquarterunsafe(x.x15, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="sbyte32"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter32 toquarterunsafe(sbyte32 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi8_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater));
            }
            else
            {
                return new quarter32(toquarterunsafe(x.v16_0, promise), toquarterunsafe(x.v16_16, promise));
            }
        }


        /// <summary>       Converts a <see cref="short"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(short x, Promise promise = Promise.Nothing)
        {
            if (promise.Promises(Promise.ZeroOrGreater))
            {
                return toquarterunsafe((ushort)x, promise);
            }
            else
            {
                return MaxMath.quarter.FromShort(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
        }

        /// <summary>       Converts each value in a <see cref="short2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(short2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(short3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(short4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(short8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 8);
            }
            else
            {
                return new quarter8(toquarterunsafe(x.x0, promise), toquarterunsafe(x.x1, promise), toquarterunsafe(x.x2, promise), toquarterunsafe(x.x3, promise), toquarterunsafe(x.x4, promise), toquarterunsafe(x.x5, promise), toquarterunsafe(x.x6, promise), toquarterunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="short16"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter16 toquarterunsafe(short16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi16_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater));
            }
            else
            {
                return new quarter16(toquarterunsafe(x.v8_0, promise), toquarterunsafe(x.v8_8, promise));
            }
        }


        /// <summary>       Converts an <see cref="int"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(int x, Promise promise = Promise.Nothing)
        {
            if (promise.Promises(Promise.ZeroOrGreater))
            {
                return toquarterunsafe((uint)x, promise);
            }
            else
            {
                return MaxMath.quarter.FromInt(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
        }

        /// <summary>       Converts each value in an <see cref="int2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(int2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="int3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(int3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="int4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(int4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="int8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(int8 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi32_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater));
            }
            else
            {
                return new quarter8(toquarterunsafe(x.v4_0, promise), toquarterunsafe(x.v4_4, promise));
            }
        }


        /// <summary>       Converts a <see cref="long"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(long x, Promise promise = Promise.Nothing)
        {
            if (promise.Promises(Promise.ZeroOrGreater))
            {
                return toquarterunsafe((ulong)x, promise);
            }
            else
            {
                return MaxMath.quarter.FromLong(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
        }

        /// <summary>       Converts each value in an <see cref="long2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(long2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtepi64_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater));
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="long3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(long3 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi64_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.xy, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in an <see cref="long4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(long4 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtepi64_pq(x, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.xy, promise), toquarterunsafe(x.zw, promise));
            }
        }


        /// <summary>       Converts an <see cref="Int128"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set may cause a memory access violation for input values outside the interval [-15, 15].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set may cause a memory access violation for negative input values.       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(Int128 x, Promise promise = Promise.Nothing)
        {
            if (promise.Promises(Promise.ZeroOrGreater))
            {
                return toquarterunsafe((UInt128)x, promise);
            }
            else
            {
                return MaxMath.quarter.FromLong((long)x.lo64, MaxMath.quarter.PositiveInfinity, promiseInRange: promise.Promises(Promise.NoOverflow));
            }
        }


        /// <summary>       Converts a <see cref="half"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(half x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.FromHalf(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
        }

        /// <summary>       Converts each value in a <see cref="half2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(half2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtph_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="half3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(half3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtph_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="half4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(half4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtph_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="half8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(half8 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtph_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 8);
            }
            else
            {
                return new quarter8(toquarterunsafe(x.x0, promise), toquarterunsafe(x.x1, promise), toquarterunsafe(x.x2, promise), toquarterunsafe(x.x3, promise), toquarterunsafe(x.x4, promise), toquarterunsafe(x.x5, promise), toquarterunsafe(x.x6, promise), toquarterunsafe(x.x7, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="half8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter16 toquarterunsafe(half16 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtph_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
            }
            else
            {
                return new quarter16(toquarterunsafe(x.v8_0, promise), toquarterunsafe(x.v8_8, promise));
            }
        }


        /// <summary>       Converts a <see cref="float"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(float x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.FromFloat(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
        }

        /// <summary>       Converts each value in a <see cref="float2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(float2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtps_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 2);
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="float3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(float3 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtps_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="float4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(float4 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtps_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise), toquarterunsafe(x.z, promise), toquarterunsafe(x.w, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="float8"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter8 toquarterunsafe(float8 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtps_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
            }
            else
            {
                return new quarter8(toquarterunsafe(x.v4_0, promise), toquarterunsafe(x.v4_4, promise));
            }
        }


        /// <summary>       Converts a <see cref="double"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(double x, Promise promise = Promise.Nothing)
        {
            return MaxMath.quarter.FromDouble(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
        }

        /// <summary>       Converts each value in a <see cref="double2"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter2 toquarterunsafe(double2 x, Promise promise = Promise.Nothing)
        {
            if (BurstArchitecture.IsSIMDSupported)
            {
                return Xse.cvtpd_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
            }
            else
            {
                return new quarter2(toquarterunsafe(x.x, promise), toquarterunsafe(x.y, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="double3"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter3 toquarterunsafe(double3 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtpd_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 3);
            }
            else
            {
                return new quarter3(toquarterunsafe(x.xy, promise), toquarterunsafe(x.z, promise));
            }
        }

        /// <summary>       Converts each value in a <see cref="double4"/> to its respective <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter4 toquarterunsafe(double4 x, Promise promise = Promise.Nothing)
        {
            if (Avx2.IsAvx2Supported)
            {
                return Xse.mm256_cvtpd_pq(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0), elements: 4);
            }
            else
            {
                return new quarter4(toquarterunsafe(x.xy, promise), toquarterunsafe(x.zw, promise));
            }
        }


        /// <summary>       Converts a <see cref="quadruple"/> to its <see cref="quarter"/> representation.
        /// <remarks>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.NoOverflow"/> flag set returns undefined results for input values outside the interval [-15.5, 15.5].       </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.ZeroOrGreater"/> flag set returns undefined results for negative input values, including negative 0.        </para>
        ///     <para>      A <see cref="Promise"/> '<paramref name="promise"/>' with its <see cref="Promise.Unsafe0"/> flag set returns undefined results for input values that would result in a subnormal <see cref="quarter"/> value, which applies to input values with an absolute value that lies in the interval (0.0078125, 0.234375].       </para>
        /// </remarks>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static quarter toquarterunsafe(quadruple x, Promise promise = Promise.NoOverflow)
        {
            return MaxMath.quadruple.ToQuarter(x, promiseInRange: promise.Promises(Promise.NoOverflow), promiseAbs: promise.Promises(Promise.ZeroOrGreater), promiseNotSubnormal: promise.Promises(Promise.Unsafe0));
        }
    }
}
