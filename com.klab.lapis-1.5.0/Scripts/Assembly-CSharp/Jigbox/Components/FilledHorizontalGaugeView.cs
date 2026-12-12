// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.FilledHorizontalGaugeView
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class FilledHorizontalGaugeView : FilledColumnGaugeView
    {
        // RVA: 0x1E16678
        public override void InitView(Object fillTarget, int fillMethod, int fillOrigin)
        {
            base.InitView(fillTarget, fillMethod, fillOrigin);

            Vector2 pivot = HorizontalGaugeView.GetPivot(fillOrigin);
            RectTransformUtils.SetPivot(targetTransform, pivot);

            CalculatePoint(1f);
        }

        // RVA: 0x1E16728
        public override void CalculatePoint(float value = 1f)
        {
            Bounds bounds = RectTransformUtils.GetBounds(targetTransform);
            switch (target.fillMethod)
            {
                case Image.FillMethod.Horizontal:
                    distance.x = bounds.max.x - bounds.min.x;
                    break;
                case Image.FillMethod.Vertical:
                    distance.x = bounds.min.x - bounds.max.x;
                    break;
            }

            CalculateCurrentPoint(value);
        }

        // RVA: 0x1E167F4
        protected override void CalculateCurrentPoint(float value)
        {
            currentPoint = OriginPoint + new Vector3(distance.x * value, 0f, 0f);
        }

        // RVA: 0x1E1683C
        public FilledHorizontalGaugeView()
        {
        }
    }
}
