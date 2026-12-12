// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.ToggleInstanceDisposer
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public class ToggleInstanceDisposer : IInstanceDisposer<BasicToggle>
    {
        // RVA: 0x192598C
        public virtual void Dispose(BasicToggle target)
        {
            Object.Destroy(target.gameObject);
        }

        // RVA: 0x1925984
        public ToggleInstanceDisposer()
        {
        }
    }
}
