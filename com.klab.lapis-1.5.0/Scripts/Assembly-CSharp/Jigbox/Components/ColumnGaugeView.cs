// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.ColumnGaugeView
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public abstract class ColumnGaugeView : ColumnGaugeViewBase
    {
        protected RectTransform fillRect; // 0x30
        protected int fillOrigin;         // 0x38

        public override Vector3 OriginPoint
        {
            // RVA: 0x1E137A0
            get { return fillRect.position; }
        }

        // RVA: 0x1E137BC
        public override void InitView(Object fillTarget, int fillMethod, int fillOrigin)
        {
            target = fillTarget as RectTransform;
            this.fillOrigin = fillOrigin;
        }

        public abstract void InitView(RectTransform fillRect, Object fillTarget, int fillMethod, int fillOrigin);

        // RVA: 0x1E13838
        protected ColumnGaugeView()
        {
        }
    }
}
