// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  StoryLipSyncData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System.Collections.Generic;

[System.Serializable] public class StoryLipSyncData
{
    public string StoryId;
    public List<DialogLipsync> dialogLip;

    // RVA: 0x1D76EB4
    public StoryLipSyncData()
    {
        dialogLip = new List<DialogLipsync>();
    }
}
