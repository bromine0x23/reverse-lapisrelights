// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeTransitionVertical
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class MarqueeTransitionVertical : MarqueeTweenTransition
    {
        protected override float ViewportLength
        {
            // RVA: 0x1C1396C
            get { return transitionProperty.ViewportSize.y; }
        }

        // RVA: 0x1C1399C
        public override void InitPosition()
        {
            Vector3 position = transitionProperty.Container.localPosition;
            position.y = CalculateBeginPositionAxis();
            transitionProperty.Container.localPosition = position;
        }

        // RVA: 0x1C13A3C
        protected override float CalculateBeginPositionAxis()
        {
            return -CalculateBeginPosition();
        }

        // RVA: 0x1C13A60
        protected override float CalculateEndPositionAxis()
        {
            return CalculateEndPosition();
        }

        // RVA: 0x1C13A70
        protected override void OnUpdateTweenDuration(ITween<float> t)
        {
            Vector3 position = transitionProperty.Container.localPosition;
            position.y = t.Value;
            transitionProperty.Container.localPosition = position;
        }

        // RVA: 0x1C13B14
        public MarqueeTransitionVertical()
        {
        }
    }
}
