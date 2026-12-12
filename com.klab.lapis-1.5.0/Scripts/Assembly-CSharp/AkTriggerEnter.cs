// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerEnter（Wwise 触发器：Trigger 进入，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerEnter : AkTriggerBase
{
    public GameObject triggerObject = null;   // 0x20

    // RVA: 0x1CBC89C
    private void OnTriggerEnter(Collider in_other)
    {
        if (triggerDelegate != null                                 // 0x1CBC8D8
            && (triggerObject == null                               // 0x1CBC910
                || triggerObject == in_other.gameObject))           // 0x1CBC960
        {
            triggerDelegate(in_other.gameObject);                   // 0x1CBC990
        }
    }
}
