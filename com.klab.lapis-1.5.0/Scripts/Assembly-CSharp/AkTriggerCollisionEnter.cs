// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerCollisionEnter（Wwise 触发器：Collision/Trigger 进入，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerCollisionEnter : AkTriggerBase
{
    public GameObject triggerObject = null;   // 0x20

    // RVA: 0x1CBC544
    private void OnCollisionEnter(Collision in_other)
    {
        if (triggerDelegate != null                                 // 0x1CBC580
            && (triggerObject == null                               // 0x1CBC5B8
                || triggerObject == in_other.gameObject))           // 0x1CBC608
        {
            triggerDelegate(in_other.gameObject);                   // 0x1CBC638
        }
    }

    // RVA: 0x1CBC650
    private void OnTriggerEnter(Collider in_other)
    {
        if (triggerDelegate != null                                 // 0x1CBC68C
            && (triggerObject == null                               // 0x1CBC6C4
                || triggerObject == in_other.gameObject))           // 0x1CBC714
        {
            triggerDelegate(in_other.gameObject);                   // 0x1CBC744
        }
    }
}
