// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkMultiPosEvent（Wwise 多位置事件状态，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;

public class AkMultiPosEvent
{
    public bool eventIsPlaying;              // 0x10
    public List<AkAmbient> list;             // 0x18

    // RVA: 0x1592D04
    public void FinishedPlaying(object in_cookie, AkCallbackType in_type, object in_info)
    {
        eventIsPlaying = false;   // 0x1592D04
    }

    // RVA: 0x1592D0C
    public AkMultiPosEvent()
    {
        list = new List<AkAmbient>();   // 0x1592D64
    }
}
