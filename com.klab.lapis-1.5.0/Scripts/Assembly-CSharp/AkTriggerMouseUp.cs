// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriggerMouseUp（Wwise 鼠标触发器，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkTriggerMouseUp : AkTriggerBase
{
    // RVA: 0x1CBD564
    private void OnMouseUp()
    {
        if (triggerDelegate != null)   // 0x1CBD568
        {
            triggerDelegate(null);     // 0x1CBD570
        }
    }
}
