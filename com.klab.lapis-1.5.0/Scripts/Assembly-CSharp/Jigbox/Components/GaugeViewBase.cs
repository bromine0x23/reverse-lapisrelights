// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.GaugeViewBase
//  来源：Il2CppDumper 元数据
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public abstract class GaugeViewBase
    {
        public abstract void InitView(Object fillTarget, int fillMethod, int fillOrigin);

        public abstract void UpdateView(float value);

        // RVA: 0x1E139A4（仅调用 Object..ctor）
        protected GaugeViewBase()
        {
        }
    }
}
