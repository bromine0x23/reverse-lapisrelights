// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.FilledVerticalGaugeView
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class FilledVerticalGaugeView : FilledColumnGaugeView
    {
        // RVA: 0x1E16840
        public override void InitView(Object fillTarget, int fillMethod, int fillOrigin)
        {
            base.InitView(fillTarget, fillMethod, fillOrigin);

            Vector2 pivot = VerticalGaugeView.GetPivot(fillOrigin);
            RectTransformUtils.SetPivot(targetTransform, pivot);

            CalculatePoint(1f);
        }

        // RVA: 0x1E16890
        public override void CalculatePoint(float value = 1f)
        {
            Bounds bounds = RectTransformUtils.GetBounds(targetTransform);
            switch (target.fillMethod)
            {
                case Image.FillMethod.Horizontal:
                    distance.y = bounds.max.y - bounds.min.y;
                    break;
                case Image.FillMethod.Vertical:
                    distance.y = bounds.min.y - bounds.max.y;
                    break;
            }

            CalculateCurrentPoint(value);
        }

        // RVA: 0x1E1695C
        protected override void CalculateCurrentPoint(float value)
        {
            currentPoint = OriginPoint + new Vector3(0f, distance.y * value, 0f);
        }

        // RVA: 0x1E169A4
        public FilledVerticalGaugeView()
        {
        }
    }
}
