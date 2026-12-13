// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScaleData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
//  构造中：BoneName = string.Empty，Scale = Vector3.one。
// =============================================================================

using UnityEngine;

public class ScaleData
{
    public string BoneName { get; private set; }
    public Vector3 Scale { get; private set; }

    // ActorModule 还原代码沿用字段名，这里提供只读别名。
    public string m_BoneName { get { return BoneName; } }
    public Vector3 m_Scale { get { return Scale; } }

    // RVA: 0x1B77204
    public ScaleData()
    {
        BoneName = string.Empty;
        Scale = Vector3.one;
    }
}
