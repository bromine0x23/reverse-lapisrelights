// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.ColumnGaugeViewBase
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public abstract class ColumnGaugeViewBase : GaugeViewBase
    {
        protected RectTransform target;  // 0x10
        protected Vector3 currentPoint;  // 0x18
        protected Vector3 distance;      // 0x24

        public virtual Vector3 OriginPoint
        {
            // RVA: 0x1E138C4
            get { return target.position; }
        }

        public virtual Vector3 TerminatePoint
        {
            // RVA: 0x1E138E0
            get { return OriginPoint + distance; }
        }

        public virtual Vector3 CurrentPoint
        {
            // RVA: 0x1E13998
            get { return currentPoint; }
        }

        public abstract void CalculatePoint(float value = 1f);

        protected abstract void CalculateCurrentPoint(float value);

        // RVA: 0x1E1383C
        protected ColumnGaugeViewBase()
        {
            currentPoint = Vector3.zero;
            distance = Vector3.zero;
        }
    }
}
