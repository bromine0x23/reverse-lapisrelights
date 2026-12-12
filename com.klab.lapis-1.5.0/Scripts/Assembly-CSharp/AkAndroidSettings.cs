// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAndroidSettings（Wwise Android 平台设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class AkAndroidSettings : AkWwiseInitializationSettings.PlatformSettings
{
    // 对象初始化器在基类构造前执行（0x163D408–0x163D474）。
    public AkCommonUserSettings UserSettings = new AkCommonUserSettings
    {
        m_MainOutputSettings = new AkCommonOutputSettings
        {
            m_PanningRule = AkCommonOutputSettings.PanningRule.Headphones,   // 0x163D430（写入 1）
            m_ChannelConfig = new AkCommonOutputSettings.ChannelConfiguration
            {
                m_ChannelConfigType =
                    AkCommonOutputSettings.ChannelConfiguration.ChannelConfigType.Standard,   // 0x163D45C（写入 1）
                m_ChannelMask =
                    AkCommonOutputSettings.ChannelConfiguration.ChannelMask.SETUP_STEREO,     // 同处 8 字节常量高 32 位 = 3
            },
        },
    };

    public PlatformAdvancedSettings AdvancedSettings;   // 0x38
    public AkCommonCommSettings CommsSettings;          // 0x40

    // RVA: 0x163D3B8
    public AkAndroidSettings()
    {
        // 三条属性路径与本类定制的字段一一对应。
        SetUseGlobalPropertyValue("UserSettings.m_MainOutputSettings.m_PanningRule", false);                 // 0x163D494
        SetUseGlobalPropertyValue(
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelConfigType", false);                  // 0x163D4B0
        SetUseGlobalPropertyValue(
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelMask", false);                        // 0x163D4D8
    }

    // RVA: 0x163D4E0
    protected override AkCommonUserSettings GetUserSettings()
    {
        return UserSettings;
    }

    // RVA: 0x163D4E8
    protected override AkCommonAdvancedSettings GetAdvancedSettings()
    {
        return AdvancedSettings;
    }

    // RVA: 0x163D4F0
    protected override AkCommonCommSettings GetCommsSettings()
    {
        return CommsSettings;
    }

    // -------------------------------------------------------------------------
    [Serializable]
    public class PlatformAdvancedSettings : AkCommonAdvancedSettings
    {
        public AudioAPI m_AudioAPI;                          // 0x54
        public bool m_RoundFrameSizeToHardwareSize;          // 0x58

        // RVA: 0x163D4F8
        public override void CopyTo(AkPlatformInitSettings settings)
        {
            settings.eAudioAPI = (AkAudioAPI)m_AudioAPI;                         // 0x163D51C
            settings.bRoundFrameSizeToHWSize = m_RoundFrameSizeToHardwareSize;   // 0x163D534
        }

        // RVA: 0x163D53C
        public PlatformAdvancedSettings()
        {
            m_AudioAPI = AudioAPI.Default;             // 0x163D548（写入 -1）
            m_RoundFrameSizeToHardwareSize = true;     // 0x163D54C
        }

        public enum AudioAPI
        {
            None = 0,
            AAudio = 1,
            OpenSL_ES = 2,
            Default = -1,
        }
    }
}
