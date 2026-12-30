// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScaleData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
//  构造中：BoneName = string.Empty，Scale = Vector3.one。
// =============================================================================

using UnityEngine;

[System.Serializable]
public class ScaleData
{
    [UnityEngine.SerializeField] private string m_BoneName; // 0x10
    [UnityEngine.SerializeField] private Vector3 m_Scale; // 0x18

    public string BoneName => m_BoneName;
    public Vector3 Scale => m_Scale;

    // ActorModule 还原代码沿用字段名，这里提供只读别名。

    // RVA: 0x1B77204
    public ScaleData()
    {
        m_BoneName = string.Empty;
        m_Scale = Vector3.one;
    }
}
