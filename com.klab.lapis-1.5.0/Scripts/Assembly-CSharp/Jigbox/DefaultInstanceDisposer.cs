// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.DefaultInstanceDisposer
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox
{
    public class DefaultInstanceDisposer : IInstanceDisposer<GameObject>
    {
        // RVA: 0x1CA9F60
        public virtual void Dispose(GameObject target)
        {
            Object.Destroy(target);
        }

        // RVA: 0x1CA9FC8
        public DefaultInstanceDisposer()
        {
        }
    }
}
