// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerMouseDown（Wwise 鼠标触发器，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerMouseDown : AkTriggerBase
{
    // RVA: 0x1CBD510
    private void OnMouseDown()
    {
        if (triggerDelegate != null)   // 0x1CBD514
        {
            triggerDelegate(null);     // 0x1CBD51C
        }
    }
}
