// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.VerticalGaugeView
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public class VerticalGaugeView : ColumnGaugeView
    {
        // RVA: 0x1CA6784
        public override void InitView(RectTransform fillRect, Object fillTarget, int fillMethod, int fillOrigin)
        {
            this.fillRect = fillRect;
            base.InitView(fillTarget, fillMethod, fillOrigin);

            Vector2 pivot = GetPivot(fillOrigin);
            RectTransformUtils.SetPivot(fillRect, pivot);
            RectTransformUtils.SetPivot(target, pivot);
            target.localPosition = Vector3.zero;

            CalculatePoint(1f);
        }

        // RVA: 0x1CA68F8
        public override void UpdateView(float value)
        {
            Vector2 size = target.rect.size;
            size.y *= value;
            RectTransformUtils.SetSize(target, size, false);
            CalculateCurrentPoint(value);
        }

        // RVA: 0x1CA697C
        public override void CalculatePoint(float value = 1f)
        {
            Bounds bounds = RectTransformUtils.GetBounds(target);
            switch (fillOrigin)
            {
                case 0:
                    distance.y = bounds.max.y - bounds.min.y;
                    break;
                case 1:
                    distance.y = bounds.min.y - bounds.max.y;
                    break;
            }

            CalculateCurrentPoint(value);
        }

        // RVA: 0x1CA6894
        public static Vector2 GetPivot(int fillOrigin)
        {
            Vector2 pivot = new Vector2(0.5f, 0.5f);
            if (fillOrigin == 0)
            {
                pivot.y = 0f;
            }
            else if (fillOrigin == 1)
            {
                pivot.y = 1f;
            }

            return pivot;
        }

        // RVA: 0x1CA6A3C
        protected override void CalculateCurrentPoint(float value)
        {
            currentPoint = OriginPoint + new Vector3(0f, distance.y * value, 0f);
        }

        // RVA: 0x1CA6A84
        public VerticalGaugeView()
        {
        }
    }
}
