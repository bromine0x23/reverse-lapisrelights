// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.CarouselInstanceDisposer
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace Jigbox.Components
{
    public class CarouselInstanceDisposer : DefaultInstanceDisposer
    {
        // RVA: 0x1E11B14
        public override void Dispose(GameObject target)
        {
            target.transform.SetParent(null);
            Object.Destroy(target);
        }

        // RVA: 0x1E11A90
        public CarouselInstanceDisposer()
        {
        }
    }
}
