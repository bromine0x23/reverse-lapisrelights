// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.HorizontalGaugeView
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public class HorizontalGaugeView : ColumnGaugeView
    {
        // RVA: 0x1E1F1AC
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

        // RVA: 0x1E1F2BC
        public override void UpdateView(float value)
        {
            Vector2 size = target.rect.size;
            size.x *= value;
            RectTransformUtils.SetSize(target, size, false);
            CalculateCurrentPoint(value);
        }

        // RVA: 0x1E1F340
        public override void CalculatePoint(float value = 1f)
        {
            Bounds bounds = RectTransformUtils.GetBounds(target);
            switch (fillOrigin)
            {
                case 0:
                    distance.x = bounds.max.x - bounds.min.x;
                    break;
                case 1:
                    distance.x = bounds.min.x - bounds.max.x;
                    break;
            }

            CalculateCurrentPoint(value);
        }

        // RVA: 0x1E166C4
        public static Vector2 GetPivot(int fillOrigin)
        {
            Vector2 pivot = new Vector2(0.5f, 0.5f);
            if (fillOrigin == 0)
            {
                pivot.x = 0f;
            }
            else if (fillOrigin == 1)
            {
                pivot.x = 1f;
            }

            return pivot;
        }

        // RVA: 0x1E1F400
        protected override void CalculateCurrentPoint(float value)
        {
            currentPoint = OriginPoint + new Vector3(distance.x * value, 0f, 0f);
        }

        // RVA: 0x1E17FC4
        public HorizontalGaugeView()
        {
        }
    }
}
