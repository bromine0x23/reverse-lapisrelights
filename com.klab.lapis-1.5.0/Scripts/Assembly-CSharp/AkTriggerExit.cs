// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerExit（Wwise 触发器：Trigger 离开，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerExit : AkTriggerBase
{
    public GameObject triggerObject = null;   // 0x20

    // RVA: 0x1CBC9B0
    private void OnTriggerExit(Collider in_other)
    {
        if (triggerDelegate != null                                 // 0x1CBC9EC
            && (triggerObject == null                               // 0x1CBCA24
                || triggerObject == in_other.gameObject))           // 0x1CBCA74
        {
            triggerDelegate(in_other.gameObject);                   // 0x1CBCAA4
        }
    }
}
