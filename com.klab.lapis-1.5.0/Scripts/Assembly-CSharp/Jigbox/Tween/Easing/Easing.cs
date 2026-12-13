using System;
using UnityEngine;

namespace Jigbox.Tween
{
    public delegate T Interpolate<T>(T start, T final, float t);

    namespace Easing
    {
        internal static class EasingMath { internal const float PI = (float)System.Math.PI; }
        public static class Quadratic
        {
            // RVA: 0x168B9FC
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168CA88
            public static float EaseIn(float t) => t * t;
            // RVA: 0x168CAF4
            public static float EaseOut(float t) => -(t * (t - 2f));
            // RVA: 0x168CB70
            public static float EaseInOut(float t)
                => t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;
            // RVA: 0x168CC24
            static Quadratic() { }
        }

        public static class Cubic
        {
            // RVA: 0x168B3B0
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168B488
            public static float EaseIn(float t) => t * t * t;
            // RVA: 0x168B4F8
            public static float EaseOut(float t) => (t - 1f) * (t - 1f) * (t - 1f) + 1f;
            // RVA: 0x168B578
            public static float EaseInOut(float t)
                => t < 0.5f ? 4f * t * t * t : (t - 1f) * (2f * t - 2f) * (2f * t - 2f) + 1f;
            // RVA: 0x168B630
            static Cubic() { }
        }

        public static class Quartic
        {
            // RVA: 0x168BBAC
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168CD10
            public static float EaseIn(float t) => t * t * t * t;
            // RVA: 0x168CD80
            public static float EaseOut(float t) => 1f - (t - 1f) * (t - 1f) * (t - 1f) * (t - 1f);
            // RVA: 0x168CE00
            public static float EaseInOut(float t)
                => t < 0.5f
                    ? 8f * t * t * t * t
                    : 1f - 8f * (t - 1f) * (t - 1f) * (t - 1f) * (t - 1f);
            // RVA: 0x168CEBC
            static Quartic() { }
        }

        public static class Quintic
        {
            // RVA: 0x168BC84
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168CFA8
            public static float EaseIn(float t) => t * t * t * t * t;
            // RVA: 0x168D018
            public static float EaseOut(float t) => (t - 1f) * (t - 1f) * (t - 1f) * (t - 1f) * (t - 1f) + 1f;
            // RVA: 0x168D098
            public static float EaseInOut(float t)
                => t < 0.5f
                    ? 16f * t * t * t * t * t
                    : (t - 1f) * (2f * t - 2f) * (2f * t - 2f) * (2f * t - 2f) * (2f * t - 2f) + 1f;
            // RVA: 0x168D150
            static Quintic() { }
        }

        public static class Sine
        {
            // RVA: 0x168BD5C
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168D23C
            public static float EaseIn(float t) => 1f - Mathf.Cos(t * EasingMath.PI * 0.5f);
            // RVA: 0x168D2BC
            public static float EaseOut(float t) => Mathf.Sin(t * EasingMath.PI * 0.5f);
            // RVA: 0x168D330
            public static float EaseInOut(float t) => -(Mathf.Cos(EasingMath.PI * t) - 1f) * 0.5f;
            // RVA: 0x168D3B8
            static Sine() { }
        }

        public static class Circular
        {
            // RVA: 0x168AFE0
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168B0B8
            public static float EaseIn(float t) => 1f - Mathf.Sqrt(1f - t * t);
            // RVA: 0x168B144
            public static float EaseOut(float t) => Mathf.Sqrt(1f - (t - 1f) * (t - 1f));
            // RVA: 0x168B1E0
            public static float EaseInOut(float t)
                => t < 0.5f
                    ? (1f - Mathf.Sqrt(1f - 4f * t * t)) * 0.5f
                    : (Mathf.Sqrt(1f - (-2f * t + 2f) * (-2f * t + 2f)) + 1f) * 0.5f;
            // RVA: 0x168B2C4
            static Circular() { }
        }

        public static class Exponential
        {
            // RVA: 0x168BAD4
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168C79C
            public static float EaseIn(float t)
                => t <= 0f ? 0f : Mathf.Pow(2f, 10f * (t - 1f));
            // RVA: 0x168C830
            public static float EaseOut(float t)
                => t >= 1f ? 1f : 1f - Mathf.Pow(2f, -10f * t);
            // RVA: 0x168C8B8
            public static float EaseInOut(float t)
            {
                if (t <= 0f) return 0f;
                if (t >= 1f) return 1f;
                return t < 0.5f
                    ? 0.5f * Mathf.Pow(2f, 20f * t - 10f)
                    : -0.5f * Mathf.Pow(2f, -20f * t + 10f) + 1f;
            }
            // RVA: 0x168C99C
            static Exponential() { }
        }

        public static class Elastic
        {
            // RVA: 0x168BE34
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168C138
            public static float EaseIn(float t) => EaseIn(t, 1f, 0.3f);
            // RVA: 0x168C1B0
            public static float EaseIn(float t, float amplitude, float period)
            {
                if (t <= 0f) return 0f;
                if (t >= 1f) return 1f;
                float s = period / 4f;
                return -(amplitude * Mathf.Pow(2f, 10f * (t - 1f))
                         * Mathf.Sin((t - 1f - s) * (2f * EasingMath.PI) / period));
            }
            // RVA: 0x168C2E8
            public static float EaseOut(float t) => EaseOut(t, 1f, 0.3f);
            // RVA: 0x168C360
            public static float EaseOut(float t, float amplitude, float period)
            {
                if (t <= 0f) return 0f;
                if (t >= 1f) return 1f;
                float s = period / 4f;
                return amplitude * Mathf.Pow(2f, -10f * t)
                       * Mathf.Sin((t - s) * (2f * EasingMath.PI) / period) + 1f;
            }
            // RVA: 0x168C498
            public static float EaseInOut(float t) => EaseInOut(t, 1f, 0.3f);
            // RVA: 0x168C510
            public static float EaseInOut(float t, float amplitude, float period)
            {
                if (t <= 0f) return 0f;
                if (t >= 1f) return 1f;
                float s = period / 4f;
                t = t * 2f - 1f;
                return t < 0f
                    ? -0.5f * amplitude * Mathf.Pow(2f, 10f * t)
                      * Mathf.Sin((t - s) * (2f * EasingMath.PI) / period)
                    : amplitude * Mathf.Pow(2f, -10f * t)
                      * Mathf.Sin((t - s) * (2f * EasingMath.PI) / period) * 0.5f + 1f;
            }
            // RVA: 0x168C6B0
            static Elastic() { }
        }

        public static class Back
        {
            // RVA: 0x168A6BC
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168A794
            public static float EaseIn(float t) => EaseIn(t, 1.70158f);
            // RVA: 0x168A808
            public static float EaseIn(float t, float overshoot) => t * t * ((overshoot + 1f) * t - overshoot);
            // RVA: 0x168A88C
            public static float EaseOut(float t) => EaseOut(t, 1.70158f);
            // RVA: 0x168A900
            public static float EaseOut(float t, float overshoot)
            {
                t -= 1f;
                return t * t * ((overshoot + 1f) * t + overshoot) + 1f;
            }
            // RVA: 0x168A990
            public static float EaseInOut(float t) => EaseInOut(t, 1.70158f);
            // RVA: 0x168AA04
            public static float EaseInOut(float t, float overshoot)
            {
                float s = overshoot * 1.525f;
                if (t < 0.5f)
                {
                    t *= 2f;
                    return 0.5f * t * t * ((s + 1f) * t - s);
                }
                t = t * 2f - 2f;
                return 0.5f * (t * t * ((s + 1f) * t + s) + 2f);
            }
            // RVA: 0x168AAF4
            static Back() { }
        }

        public static class Bounce
        {
            // RVA: 0x168ABE0
            public static Func<float, float> GetEasing(EasingType easeMode)
            {
                switch (easeMode)
                {
                    case EasingType.EaseIn: return EaseIn;
                    case EasingType.EaseOut: return EaseOut;
                    case EasingType.EaseInOut: return EaseInOut;
                    default: return EasingCreator.Identity;
                }
            }
            // RVA: 0x168ACB8
            public static float EaseIn(float t) => 1f - EaseOut(1f - t);
            // RVA: 0x168AD30
            public static float EaseOut(float t)
            {
                if (t < 1f / 2.75f) return 7.5625f * t * t;
                if (t < 2f / 2.75f)
                {
                    t -= 1.5f / 2.75f;
                    return 7.5625f * t * t + 0.75f;
                }
                if (t < 2.5f / 2.75f)
                {
                    t -= 2.25f / 2.75f;
                    return 7.5625f * t * t + 0.9375f;
                }
                t -= 2.625f / 2.75f;
                return 7.5625f * t * t + 0.984375f;
            }
            // RVA: 0x168AE48
            public static float EaseInOut(float t)
                => t < 0.5f
                    ? EaseIn(t * 2f) * 0.5f
                    : EaseOut(t * 2f - 1f) * 0.5f + 0.5f;
            // RVA: 0x168AEF4
            static Bounce() { }
        }

        public static class EasingCreator
        {
            // RVA: 0x168B71C
            internal static float Identity(float x) => x;

            // RVA: 0x168B720
            public static float Linear(float time, float begin, float final, float duration)
                => duration <= 0f ? final : begin + (final - begin) * (time / duration);

            // RVA: 0x168B734
            public static Func<float, float> GetPresetNormalized(MotionType motionType, EasingType easingType)
            {
                switch (motionType)
                {
                    case MotionType.Linear: return Identity;
                    case MotionType.Quadratic: return Quadratic.GetEasing(easingType);
                    case MotionType.Exponential: return Exponential.GetEasing(easingType);
                    case MotionType.Cubic: return Cubic.GetEasing(easingType);
                    case MotionType.Quartic: return Quartic.GetEasing(easingType);
                    case MotionType.Quintic: return Quintic.GetEasing(easingType);
                    case MotionType.Circular: return Circular.GetEasing(easingType);
                    case MotionType.Sine: return Sine.GetEasing(easingType);
                    case MotionType.Elastic: return Elastic.GetEasing(easingType);
                    case MotionType.Bounce: return Bounce.GetEasing(easingType);
                    case MotionType.Back: return Back.GetEasing(easingType);
                    default: return Identity;
                }
            }

            // RVA: 0x168BF0C
            public static Interpolate<float> GetPreset(MotionType motionType, EasingType easingType)
            {
                var easing = GetPresetNormalized(motionType, easingType);
                return (start, final, t) => start + (final - start) * easing(t);
            }

            // RVA: 0x168BF84
            public static Interpolate<float> CreateCustomEasing(Func<float, float> easing)
                => (start, final, t) => start + (final - start) * easing(t);

            // RVA: 0x168C02C
            static EasingCreator() { }
        }
    }
}
