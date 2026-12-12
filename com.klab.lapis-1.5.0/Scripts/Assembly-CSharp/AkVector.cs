// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkVector（Wwise 旧版三维向量包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

[Obsolete]
public class AkVector
{
    private Vector3 Vector;   // 0x10

    // RVA: 0x1CBDAA8
    public void Zero()
    {
        Vector.Set(0f, 0f, 0f);   // 0x1CBDABC
    }

    // RVA: 0x1CBDAC0 / 0x1CBDAC8
    public float X
    {
        set { Vector.x = value; }   // 0x1CBDAC0
        get { return Vector.x; }    // 0x1CBDAC8
    }

    // RVA: 0x1CBDAD0 / 0x1CBDAD8
    public float Y
    {
        set { Vector.y = value; }   // 0x1CBDAD0
        get { return Vector.y; }    // 0x1CBDAD8
    }

    // RVA: 0x1CBDAE0 / 0x1CBDAE8
    public float Z
    {
        set { Vector.z = value; }   // 0x1CBDAE0
        get { return Vector.z; }    // 0x1CBDAE8
    }

    // RVA: 0x1CBDAF0
    public static implicit operator Vector3(AkVector vector)
    {
        return vector.Vector;   // 0x1CBDAF4
    }

    // RVA: 0x1CBDB0C
    public AkVector()
    {
        Vector = Vector3.zero;   // 0x1CBDB64
    }
}
