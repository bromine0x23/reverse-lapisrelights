// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BehaviourData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
//  构造中：CrossFadeTime = 0.1f，数组字段初始化为空数组。
// =============================================================================

using UnityEngine;

[System.Serializable]
public class BehaviourData
{
    [UnityEngine.SerializeField] private bool m_ShowInVoiceList; // 0x10
    [UnityEngine.SerializeField] private string m_VoiceName; // 0x18
    [UnityEngine.SerializeField] private int m_Level; // 0x20
    [UnityEngine.SerializeField] private int m_WordsID; // 0x24
    [UnityEngine.SerializeField] private string m_EmojiID; // 0x28
    [UnityEngine.SerializeField] private AnimationClip m_AnimationClip; // 0x30
    [UnityEngine.SerializeField] private float m_CrossFadeTime; // 0x38
    [UnityEngine.SerializeField] private bool m_UseFixedTime; // 0x3C
    [UnityEngine.SerializeField] private string m_EventName; // 0x40
    [UnityEngine.SerializeField] private bool m_ShowExtraAvatar; // 0x48
    [UnityEngine.SerializeField] private ExpressionEvent[] m_ExpressionEvents; // 0x50
    [UnityEngine.SerializeField] private ExpressionEffectEvent[] m_ExpressionEffectEvents; // 0x58

    public bool ShowInVoiceList => m_ShowInVoiceList;
    public string VoiceName => m_VoiceName;
    public int Level => m_Level;
    public int WordsID => m_WordsID;
    public string EmojiID => m_EmojiID;
    public AnimationClip AnimClip => m_AnimationClip;
    public float CrossFadeTime => m_CrossFadeTime;
    public bool UseFixedTime => m_UseFixedTime;
    public string SoundEvent => m_EventName;
    public bool ShowExtraAvatar => m_ShowExtraAvatar;
    public ExpressionEvent[] ExpressionEvents => m_ExpressionEvents;
    public ExpressionEffectEvent[] ExpressionEffectEvents => m_ExpressionEffectEvents;

    // RVA: 0x19967E0
    public BehaviourData()
    {
        m_ShowInVoiceList = true;
        m_VoiceName = string.Empty;
        m_EmojiID = string.Empty;
        m_CrossFadeTime = 0.1f;
        m_EventName = string.Empty;
        m_ExpressionEvents = new ExpressionEvent[0];
        m_ExpressionEffectEvents = new ExpressionEffectEvent[0];
    }
}
