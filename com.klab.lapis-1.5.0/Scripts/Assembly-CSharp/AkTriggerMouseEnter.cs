// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerMouseEnter（Wwise 鼠标触发器，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerMouseEnter : AkTriggerBase
{
    // RVA: 0x1CBD52C
    private void OnMouseEnter()
    {
        if (triggerDelegate != null)   // 0x1CBD530
        {
            triggerDelegate(null);     // 0x1CBD538
        }
    }
}
