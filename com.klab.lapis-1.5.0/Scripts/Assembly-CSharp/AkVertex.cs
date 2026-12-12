// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkVertex（Wwise 几何顶点，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

[Obsolete]
public class AkVertex
{
    private Vector3 Vector;   // 0x10

    // RVA: 0x1CBDB84
    public void Zero()
    {
        Vector.Set(0f, 0f, 0f);   // 0x1CBDB98
    }

    // RVA: 0x1CBDB9C
    public float X
    {
        set { Vector.x = value; }
        // RVA: 0x1CBDBA4
        get { return Vector.x; }
    }

    // RVA: 0x1CBDBAC
    public float Y
    {
        set { Vector.y = value; }
        // RVA: 0x1CBDBB4
        get { return Vector.y; }
    }

    // RVA: 0x1CBDBBC
    public float Z
    {
        set { Vector.z = value; }
        // RVA: 0x1CBDBC4
        get { return Vector.z; }
    }

    // RVA: 0x1CBDBCC
    public static implicit operator Vector3(AkVertex vector)
    {
        return new Vector3(vector.Vector.x, vector.Vector.y, vector.Vector.z);
    }

    // RVA: 0x1CBDBE8
    public AkVertex()
    {
        Vector = Vector3.zero;   // 0x1CBDC40
    }

    // RVA: 0x1CBDC60
    public AkVertex(float x, float y, float z)
    {
        Vector = Vector3.zero;   // 0x1CBDCCC
        Vector.Set(x, y, z);     // 0x1CBDD0C
    }

    // RVA: 0x1CBDD10
    public void Clear()
    {
        Vector.Set(0f, 0f, 0f);   // 0x1CBDD24
    }

    // RVA: 0x1CBDD28
    public static int GetSizeOf()
    {
        return 12;
    }

    // RVA: 0x1CBDD30
    public void Clone(AkVertex other)
    {
        Vector = other.Vector;   // 0x1CBDD38
    }
}
