using System.Runtime.CompilerServices;

namespace MaxMath
{
    unsafe public static partial class math
    {
        /// <summary>       Interpolates between the <see cref="float"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float smoothlerp(float from, float to, float t)
        {
            float t2 = t + t;
            float t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }

        /// <summary>       Interpolates between the <see cref="float2"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 smoothlerp(float2 from, float2 to, float t)
        {
            float t2 = t + t;
            float t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }

        /// <summary>       Interpolates between the <see cref="float3"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 smoothlerp(float3 from, float3 to, float t)
        {
            float t2 = t + t;
            float t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }

        /// <summary>       Interpolates between the <see cref="float4"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 smoothlerp(float4 from, float4 to, float t)
        {
            float t2 = t + t;
            float t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }

        /// <summary>       Interpolates between the <see cref="float8"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float8 smoothlerp(float8 from, float8 to, float t)
        {
            float t2 = t + t;
            float t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                       to,
                       mad(t,
                           -from,
                           from));
        }


        /// <summary>       Interpolates between the <see cref="double"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double smoothlerp(double from, double to, double t)
        {
            double t2 = t + t;
            double t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }

        /// <summary>       Interpolates between the <see cref="double2"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double2 smoothlerp(double2 from, double2 to, double t)
        {
            double t2 = t + t;
            double t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }

        /// <summary>       Interpolates between the <see cref="double3"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3 smoothlerp(double3 from, double3 to, double t)
        {
            double t2 = t + t;
            double t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }

        /// <summary>       Interpolates between the <see cref="double4"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4 smoothlerp(double4 from, double4 to, double t)
        {
            double t2 = t + t;
            double t3 = 3f * t;
            t *= mad(-t, t2, t3);

            return mad(t,
                            to,
                            mad(t,
                                     -from,
                                     from));
        }


        /// <summary>       Interpolates between the <see cref="quadruple"/>s <paramref name="from"/> and <paramref name="to"/> with smoothing at the limits if <paramref name="t"/> is within the interval [0, 1].     </summary>
        public static quadruple smoothlerp(quadruple from, quadruple to, quadruple t)
        {
            quadruple t2 = 2 * t;
            quadruple t3 = 3 * t;
            t *= MaxMath.quadruple.fnmadd(t, t2, t3);

            return MaxMath.quadruple.fmadd(t,
                                           to,
                                           MaxMath.quadruple.fnmadd(t,
                                                                    from,
                                                                    from));
        }
    }
}