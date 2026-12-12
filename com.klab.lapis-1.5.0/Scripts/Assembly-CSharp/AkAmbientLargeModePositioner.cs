// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAmbientLargeModePositioner（Wwise 大范围多位置采样点，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

public class AkAmbientLargeModePositioner : MonoBehaviour
{
    // RVA: 0x163D2C0
    public Vector3 Position
    {
        get { return transform.position; }
    }

    // RVA: 0x163D2E4
    public Vector3 Forward
    {
        get { return transform.forward; }
    }

    // RVA: 0x163D308
    public Vector3 Up
    {
        get { return transform.up; }
    }

    // RVA: 0x163D3B0
    public AkAmbientLargeModePositioner()
    {
    }
}
