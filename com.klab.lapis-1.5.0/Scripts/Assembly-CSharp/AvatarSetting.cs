// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AvatarSetting
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
//  构造中：Dummy = string.Empty。
// =============================================================================

using UnityEngine;

public class AvatarSetting : ScriptableObject
{
    [SerializeField] private eAvatarType m_Type;
    [SerializeField] private GameObject m_Prefab;
    [SerializeField] private int m_Slot;
    [SerializeField] private string m_Dummy = string.Empty;
    [SerializeField] private HeelSetting m_HeelSetting;
    [SerializeField] private SpringSetting m_SpringSetting;
    [SerializeField] private bool m_RebindAnimator;

    // RVA: 0x198DB08
    public eAvatarType Type => m_Type;
    // RVA: 0x198DB10
    public GameObject Prefab => m_Prefab;
    // RVA: 0x198DB18
    public int Slot => m_Slot;
    // RVA: 0x198DB20
    public string Dummy => m_Dummy;
    // RVA: 0x198DB28
    public HeelSetting HeelSetting => m_HeelSetting;
    // RVA: 0x198DB30
    public SpringSetting SpringSetting => m_SpringSetting;
    // RVA: 0x198DB38
    public bool RebindAnimator => m_RebindAnimator;

    // RVA: 0x198DB40
    public AvatarSetting() { }
}
