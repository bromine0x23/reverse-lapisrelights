// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerCollisionExit（Wwise 触发器：Collision 离开，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerCollisionExit : AkTriggerBase
{
    public GameObject triggerObject = null;   // 0x20

    // RVA: 0x1CBC764
    private void OnCollisionExit(Collision in_other)
    {
        if (triggerDelegate != null                                 // 0x1CBC7A0
            && (triggerObject == null                               // 0x1CBC7D8
                || triggerObject == in_other.gameObject))           // 0x1CBC828
        {
            triggerDelegate(in_other.gameObject);                   // 0x1CBC858
        }
    }
}
