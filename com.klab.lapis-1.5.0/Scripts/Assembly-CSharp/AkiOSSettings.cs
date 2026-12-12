// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkiOSSettings（Wwise iOS 平台设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class AkiOSSettings : AkWwiseInitializationSettings.PlatformSettings
{
    // 对象初始化器在基类构造前执行（0x1CC0184–0x1CC0204）。
    public AkCommonUserSettings UserSettings = new AkCommonUserSettings
    {
        m_MainOutputSettings = new AkCommonOutputSettings
        {
            m_PanningRule = AkCommonOutputSettings.PanningRule.Headphones,   // 0x1CC01C4（写入 1）
            m_ChannelConfig = new AkCommonOutputSettings.ChannelConfiguration
            {
                m_ChannelConfigType =
                    AkCommonOutputSettings.ChannelConfiguration.ChannelConfigType.Standard,   // 0x1CC01F0（写入 1）
                m_ChannelMask =
                    AkCommonOutputSettings.ChannelConfiguration.ChannelMask.SETUP_STEREO,     // 同处高 32 位 = 3
            },
        },
    };

    public PlatformAdvancedSettings AdvancedSettings;   // 0x38
    public AkCommonCommSettings CommsSettings;          // 0x40

    // RVA: 0x1CC014C
    public AkiOSSettings()
    {
        SetUseGlobalPropertyValue("UserSettings.m_MainOutputSettings.m_PanningRule", false);                 // 0x1CC0220
        SetUseGlobalPropertyValue(
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelConfigType", false);                  // 0x1CC0238
        SetUseGlobalPropertyValue(
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelMask", false);                        // 0x1CC0250
        IgnorePropertyValue(
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_NumberOfChannels");                          // 0x1CC0270
    }

    // RVA: 0x1CC0278
    protected override AkCommonUserSettings GetUserSettings()
    {
        return UserSettings;
    }

    // RVA: 0x1CC0280
    protected override AkCommonAdvancedSettings GetAdvancedSettings()
    {
        return AdvancedSettings;
    }

    // RVA: 0x1CC0288
    protected override AkCommonCommSettings GetCommsSettings()
    {
        return CommsSettings;
    }

    // -------------------------------------------------------------------------
    [Serializable]
    public class PlatformAdvancedSettings : AkCommonAdvancedSettings
    {
        public Category m_AudioSessionCategory;                 // 0x54
        public CategoryOptions m_AudioSessionCategoryOptions;   // 0x58
        public Mode m_AudioSessionMode;                         // 0x5C

        // RVA: 0x1CC0290（空实现）
        public override void CopyTo(AkPlatformInitSettings settings)
        {
        }

        // RVA: 0x1CC0294
        public PlatformAdvancedSettings()
        {
            m_AudioSessionCategory = Category.SoloAmbient;                    // 0x1CC02A0（写入 1）
            m_AudioSessionCategoryOptions = CategoryOptions.DuckOthers;       // 同处 8 字节常量高 32 位 = 2
            // m_AudioSessionMode 保持默认 0（Mode.Default）
        }

        public enum Category
        {
            Ambient = 0,
            SoloAmbient = 1,
            PlayAndRecord = 2,
        }

        public enum CategoryOptions
        {
            MixWithOthers = 1,
            DuckOthers = 2,
            AllowBluetooth = 4,
            DefaultToSpeaker = 8,
        }

        public enum Mode
        {
            Default = 0,
            VoiceChat = 1,
            GameChat = 2,
            VideoRecording = 3,
            Measurement = 4,
            MoviePlayback = 5,
            VideoChat = 6,
        }
    }
}
