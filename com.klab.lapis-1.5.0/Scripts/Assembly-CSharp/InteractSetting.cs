// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  InteractSetting
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
//  角色交互/语音配置（SoundBank、口型资源、Avatar 与各交互行为组）。
// =============================================================================

using UnityEngine;

[System.Serializable] public class InteractSetting : ScriptableObject
{
    [UnityEngine.SerializeField] public string m_SoundBank;
    [UnityEngine.SerializeField] public string m_VowelAsset;
    [UnityEngine.SerializeField] public string m_AvatarId;
    [UnityEngine.SerializeField] public BehaviourGroup m_IdleBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_HelloMorningBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_HelloNightBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_ReadySendGiftToPlayerBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_SendGiftToPlayerBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_SendGiftBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_FavouriteBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_TouchHeadBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_TapHeadBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_TapBodyBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_GetGiftBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_LevelUpBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_RankUpBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_SupremeBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_ChangeSuitBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_ChangeHeadSuitBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_ChangeBackSuitBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_ChangeSuitIdleBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_BirthdayGiftBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_BirthdaySendBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_HelloAfternoonBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_HelloZeroDayBehaviours;
    [UnityEngine.SerializeField] public BehaviourGroup m_BirthdayPlayerSendBehaviours;

    // RVA: 0x175C1F0
    public InteractSetting()
    {
    }
}
