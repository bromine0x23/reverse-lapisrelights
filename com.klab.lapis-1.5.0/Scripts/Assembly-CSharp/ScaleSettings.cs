// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScaleSettings
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ScaleSettings : ScriptableObject
{
    public bool IsLoli { get => isLoli; set => isLoli = value; }
    public float ScaleRatio { get => scaleRatio; set => scaleRatio = value; }
    [SerializeField] private List<ScaleData> listScaleData; // 0x18
    [SerializeField] private float scaleRatio; // 0x20
    [SerializeField] private bool isLoli; // 0x24
    [SerializeField] private int breastUp; // 0x28
    [SerializeField] private int breastDown; // 0x2C
    [SerializeField] private int breastLarger; // 0x30
    [SerializeField] private int breastSmall; // 0x34

    public List<ScaleData> ListScaleData => listScaleData;
    public int BreastUp { get => breastUp; set => breastUp = value; }
    public int BreastDown { get => breastDown; set => breastDown = value; }
    public int BreastLarger { get => breastLarger; set => breastLarger = value; }
    public int BreastSmall { get => breastSmall; set => breastSmall = value; }

    // ActorModule 还原代码沿用字段名，这里提供只读别名。

    // RVA: 0x1B77300
    public ScaleSettings()
    {
        listScaleData = new List<ScaleData>();
        ScaleRatio = 1f;
    }
}
