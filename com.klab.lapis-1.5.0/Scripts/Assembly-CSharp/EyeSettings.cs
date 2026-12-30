// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  EyeSettings
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using UnityEngine;

[CreateAssetMenu]
public class EyeSettings : ScriptableObject
{
    [SerializeField] private Vector3 maxIn; // 0x18
    [SerializeField] private Vector3 maxOut; // 0x24
    [SerializeField] private Vector3 maxUp; // 0x30
    [SerializeField] private Vector3 maxDown; // 0x3C
    [SerializeField] private float moveRatio; // 0x48

    public Vector3 MaxIn { get => maxIn; set => maxIn = value; }
    public Vector3 MaxOut { get => maxOut; set => maxOut = value; }
    public Vector3 MaxUp { get => maxUp; set => maxUp = value; }
    public Vector3 MaxDown { get => maxDown; set => maxDown = value; }
    public float MoveRatio { get => moveRatio; set => moveRatio = value; }

    // RVA: 0x1753188
    public EyeSettings()
    {
        MaxIn = Vector3.zero;
        MaxOut = Vector3.zero;
        MaxUp = Vector3.zero;
        MaxDown = Vector3.zero;
    }
}
