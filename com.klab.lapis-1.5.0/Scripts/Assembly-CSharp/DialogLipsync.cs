// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DialogLipsync
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System.Collections.Generic;

[System.Serializable] public class DialogLipsync
{
    [UnityEngine.SerializeField] public string PlayVoice;
    [UnityEngine.SerializeField] public List<LipSync.LipsyncData> data;

    // RVA: 0x1743DBC
    public DialogLipsync()
    {
        PlayVoice = string.Empty;
        data = new List<LipSync.LipsyncData>();
    }
}
