// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeTransitionHorizontal
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class MarqueeTransitionHorizontal : MarqueeTweenTransition
    {
        protected override float ViewportLength
        {
            // RVA: 0x1C13458
            get { return transitionProperty.ViewportSize.x; }
        }

        // RVA: 0x1C1347C
        public override void InitPosition()
        {
            Vector3 position = transitionProperty.Container.localPosition;
            position.x = CalculateBeginPositionAxis();
            transitionProperty.Container.localPosition = position;
        }

        // RVA: 0x1C1351C
        protected override float CalculateBeginPositionAxis()
        {
            return CalculateBeginPosition();
        }

        // RVA: 0x1C1352C
        protected override float CalculateEndPositionAxis()
        {
            return -CalculateEndPosition();
        }

        // RVA: 0x1C13550
        protected override void OnUpdateTweenDuration(ITween<float> t)
        {
            Vector3 position = transitionProperty.Container.localPosition;
            position.x = t.Value;
            transitionProperty.Container.localPosition = position;
        }

        // RVA: 0x1C13678
        public MarqueeTransitionHorizontal()
        {
        }
    }
}
