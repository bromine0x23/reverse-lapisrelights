// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.GraphicComponentGroup
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编
//  3 个只读属性在基类中恒返回 false；ctor 仅调用 MonoBehaviour..ctor。
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public abstract class GraphicComponentGroup : MonoBehaviour
    {
        // Slot 4 / RVA: 0x1E1D680
        public virtual bool IsInvalid
        {
            get { return false; }
        }

        // Slot 5 / RVA: 0x1E1D688
        public virtual bool IsInvalidChildren
        {
            get { return false; }
        }

        // Slot 6 / RVA: 0x1E1D690
        public virtual bool IsInvalidControlAlpha
        {
            get { return false; }
        }

        // RVA: 0x1E136F0
        protected GraphicComponentGroup()
        {
        }
    }
}
