// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkWindowsSettings（Wwise Windows 平台设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class AkWindowsSettings : AkWwiseInitializationSettings.PlatformSettings
{
    public AkCommonUserSettings UserSettings;               // 0x30
    public PlatformAdvancedSettings AdvancedSettings;       // 0x38
    public AkCommonCommSettings CommsSettings;              // 0x40

    // RVA: 0x1CBDDE0（仅调用基类构造）
    public AkWindowsSettings()
    {
    }

    // RVA: 0x1CBDDC8
    protected override AkCommonUserSettings GetUserSettings()
    {
        return UserSettings;
    }

    // RVA: 0x1CBDDD0
    protected override AkCommonAdvancedSettings GetAdvancedSettings()
    {
        return AdvancedSettings;
    }

    // RVA: 0x1CBDDD8
    protected override AkCommonCommSettings GetCommsSettings()
    {
        return CommsSettings;
    }

    // -------------------------------------------------------------------------
    [Serializable]
    public class PlatformAdvancedSettings : AkCommonAdvancedSettings
    {
        public AudioAPI m_AudioAPI;              // 0x54
        public bool m_GlobalFocus;               // 0x58

        // RVA: 0x1CBDEA8（空实现）
        public override void CopyTo(AkPlatformInitSettings settings)
        {
        }

        // RVA: 0x1CBDEAC
        public PlatformAdvancedSettings()
        {
            m_AudioAPI = AudioAPI.Default;     // 0x1CBDEB8（写入 -1）
            m_GlobalFocus = true;              // 0x1CBDEBC
        }

        public enum AudioAPI
        {
            None = 0,
            Wasapi = 1,
            XAudio2 = 2,
            DirectSound = 4,
            Default = -1,
        }
    }
}
