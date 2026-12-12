// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.FilledColumnGaugeView
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class FilledColumnGaugeView : ColumnGaugeViewBase
    {
        protected Image target;                  // 0x30
        protected RectTransform targetTransform; // 0x38

        public override Vector3 OriginPoint
        {
            // RVA: 0x1E164FC
            get { return targetTransform.position; }
        }

        // RVA: 0x1E16518
        public override void InitView(Object fillTarget, int fillMethod, int fillOrigin)
        {
            Image image = fillTarget as Image;
            if (image != null)
            {
                target = image;
                image.type = Image.Type.Filled;
                image.fillMethod = (Image.FillMethod)fillMethod;
                image.fillOrigin = fillOrigin;
                targetTransform = image.transform as RectTransform;
            }
            else
            {
                target = null;
            }
        }

        // RVA: 0x1E16628
        public override void UpdateView(float value)
        {
            target.fillAmount = value;
            CalculateCurrentPoint(value);
        }

        // RVA: 0x1E16674
        protected FilledColumnGaugeView()
        {
        }
    }
}
