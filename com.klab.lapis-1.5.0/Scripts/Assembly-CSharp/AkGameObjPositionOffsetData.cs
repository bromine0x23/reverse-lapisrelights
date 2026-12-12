// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkGameObjPositionOffsetData（可选的位置偏移，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：构造函数带一个“构造标志”，序列化系统据此决定是否保留该实例。
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class AkGameObjPositionOffsetData
{
    public bool KeepMe;              // 0x10
    public Vector3 positionOffset;   // 0x14

    // RVA: 0x1FDA574
    public AkGameObjPositionOffsetData(bool IReallyWantToBeConstructed = false)
    {
        KeepMe = IReallyWantToBeConstructed;   // 0x1FDA594
    }
}
