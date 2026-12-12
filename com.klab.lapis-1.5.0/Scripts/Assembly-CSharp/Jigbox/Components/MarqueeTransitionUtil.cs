// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeTransitionUtil
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

namespace Jigbox.Components
{
    public static class MarqueeTransitionUtil
    {
        // RVA: 0x1C138EC
        public static float CalculateTotalLength(float contentLength, float viewportLength,
            float startPositionRate, float endPositionRate)
        {
            return contentLength + viewportLength * startPositionRate - viewportLength * endPositionRate;
        }

        // RVA: 0x1C13900
        public static float CalculateDuration(float speed, float contentLength, float viewportLength,
            float startPositionRate, float endPositionRate, MarqueeScrollType scrollType)
        {
            if (speed <= 0f)
            {
                return 0f;
            }

            if (contentLength > viewportLength || scrollType != MarqueeScrollType.IfNeeded)
            {
                return (contentLength + viewportLength * startPositionRate - viewportLength * endPositionRate) / speed;
            }

            return 0f;
        }

        // RVA: 0x1C13938
        public static float CalculateBeginPosition(float contentLength, float viewportLength,
            float startPositionRate, MarqueeScrollType scrollType)
        {
            float position = viewportLength * startPositionRate;
            return scrollType == MarqueeScrollType.IfNeeded && contentLength <= viewportLength ? 0f : position;
        }

        // RVA: 0x1C13950
        public static float CalculateEndPosition(float contentLength, float viewportLength,
            float endPositionRate, MarqueeScrollType scrollType)
        {
            float position = viewportLength * endPositionRate;
            return scrollType == MarqueeScrollType.IfNeeded && contentLength <= viewportLength
                ? 0f
                : contentLength - position;
        }

        // RVA: 0x1C13398
        public static bool InvalidScroll(float contentLength, float viewportLength, MarqueeScrollType scrollType)
        {
            return scrollType == MarqueeScrollType.IfNeeded && contentLength <= viewportLength;
        }
    }
}
