// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerDisable（Wwise 触发器：组件禁用，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerDisable : AkTriggerBase
{
    // RVA: 0x1CBC878
    private void OnDisable()
    {
        if (triggerDelegate != null)   // 0x1CBC87C
        {
            triggerDelegate(null);     // 0x1CBC884
        }
    }
}
