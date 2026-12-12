// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEventCallbackData（Wwise 事件回调配置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class AkEventCallbackData : ScriptableObject
{
    public List<int> callbackFlags;                 // 0x18
    public List<string> callbackFunc;               // 0x20
    public List<GameObject> callbackGameObj;        // 0x28
    public int uFlags;                              // 0x30

    // RVA: 0x1FD5BA4
    public AkEventCallbackData()
    {
        callbackFlags = new List<int>();            // 0x1FD5BFC
        callbackFunc = new List<string>();          // 0x1FD5C24
        callbackGameObj = new List<GameObject>();   // 0x1FD5C4C
    }
}
