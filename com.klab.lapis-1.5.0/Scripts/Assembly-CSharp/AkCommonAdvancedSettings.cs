// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCommonAdvancedSettings（Wwise 高级初始化设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [Tooltip] 仅为编辑器展示属性，未还原。
// =============================================================================

using System;

[Serializable]
public class AkCommonAdvancedSettings
{
    public uint m_IOMemorySize;                                 // 0x10
    public float m_TargetAutoStreamBufferLengthMs;              // 0x14
    public bool m_UseStreamCache;                               // 0x18
    public uint m_MaximumPinnedBytesInCache;                    // 0x1C
    public bool m_EnableGameSyncPreparation;                    // 0x20
    public uint m_ContinuousPlaybackLookAhead;                  // 0x24
    public uint m_MonitorQueuePoolSize;                         // 0x28
    public uint m_MaximumHardwareTimeoutMs;                     // 0x2C
    public bool m_DebugOutOfRangeCheckEnabled;                  // 0x30
    public float m_DebugOutOfRangeLimit;                        // 0x34
    public AkCommonAdvancedSettings.SpatialAudioSettings m_SpatialAudioSettings;   // 0x38
    public bool m_RenderDuringFocusLoss;                        // 0x40
    public string m_SoundBankPersistentDataPath;                // 0x48
    public bool m_UseAsyncOpen;                                 // 0x50

    // RVA: 0x1FCE684
    public virtual void CopyTo(AkDeviceSettings settings)
    {
        settings.uIOMemorySize = m_IOMemorySize;                              // 0x1FCE6A4
        settings.fTargetAutoStmBufferLength = m_TargetAutoStreamBufferLengthMs;   // 0x1FCE6B0
        settings.bUseStreamCache = m_UseStreamCache;                          // 0x1FCE6BC
        settings.uMaxCachePinnedBytes = m_MaximumPinnedBytesInCache;          // 0x1FCE6D0
    }

    // RVA: 0x1FCE8C8
    public virtual void CopyTo(AkInitSettings settings)
    {
        settings.bEnableGameSyncPreparation = m_EnableGameSyncPreparation;        // 0x1FCE8E8
        settings.uContinuousPlaybackLookAhead = m_ContinuousPlaybackLookAhead;   // 0x1FCE8F4
        settings.uMonitorQueuePoolSize = m_MonitorQueuePoolSize;                   // 0x1FCE900
        settings.uMaxHardwareTimeoutMs = m_MaximumHardwareTimeoutMs;               // 0x1FCE90C
        settings.bDebugOutOfRangeCheckEnabled = m_DebugOutOfRangeCheckEnabled;     // 0x1FCE918
        settings.fDebugOutOfRangeLimit = m_DebugOutOfRangeLimit;                   // 0x1FCE92C
    }

    // RVA: 0x1FCEC1C（空方法）
    public virtual void CopyTo(AkPlatformInitSettings settings)
    {
    }

    // RVA: 0x1FCEC20
    public virtual void CopyTo(AkSpatialAudioInitSettings settings)
    {
        settings.fDiffractionShadowAttenFactor = m_SpatialAudioSettings.m_DiffractionShadowAttenuationFactor;   // 0x1FCEC4C
        settings.fDiffractionShadowDegrees = m_SpatialAudioSettings.m_DiffractionShadowDegrees;                // 0x1FCEC6C
    }

    // RVA: 0x1FCEC74（空方法）
    public virtual void CopyTo(AkUnityPlatformSpecificSettings settings)
    {
    }

    // RVA: 0x1FCEC78
    public virtual void Validate()
    {
        if (m_SpatialAudioSettings.m_DiffractionShadowAttenuationFactor <= 0f)   // 0x1FCECBC
        {
            UnityEngine.Debug.LogWarning(
                "WwiseUnity: m_SpatialAudioSettings.m_DiffractionShadowAttenuationFactor must be greater than zero. Value was reset to the default (2.0)");   // 0x1FCECF0
            m_SpatialAudioSettings.m_DiffractionShadowAttenuationFactor = 1.0f;   // 0x1FCED00（汇编写入 1.0f）
        }

        if (m_SpatialAudioSettings.m_DiffractionShadowDegrees <= 0f)              // 0x1FCED10
        {
            UnityEngine.Debug.LogWarning(
                "WwiseUnity: m_SpatialAudioSettings.m_DiffractionShadowDegrees must be greater than zero. Value was reset to the default (30.0)");   // 0x1FCED48
            m_SpatialAudioSettings.m_DiffractionShadowDegrees = 30.0f;            // 0x1FCED58
        }
    }

    // RVA: 0x1FCED6C
    public AkCommonAdvancedSettings()
    {
        m_IOMemorySize = 2097152;                                  // 0x1FCED8C（0x00200000）
        m_TargetAutoStreamBufferLengthMs = 380f;                   // 0x1FCED8C（0x43BE0000）
        m_MaximumPinnedBytesInCache = 0xFFFFFFFF;                  // 0x1FCED90
        m_ContinuousPlaybackLookAhead = 1;                         // 0x1FCED98
        m_MonitorQueuePoolSize = 65536;                            // 0x1FCED98
        m_MaximumHardwareTimeoutMs = 1000;                         // 0x1FCED94
        m_DebugOutOfRangeLimit = 16f;                              // 0x1FCED9C
        m_SpatialAudioSettings = new AkCommonAdvancedSettings.SpatialAudioSettings();   // 0x1FCEDA0
    }

    // -------------------------------------------------------------------------
    //  嵌套：Spatial Audio 高级设置
    // -------------------------------------------------------------------------
    [Serializable]
    public class SpatialAudioSettings
    {
        public float m_DiffractionShadowAttenuationFactor;   // 0x10
        public float m_DiffractionShadowDegrees;             // 0x14

        // RVA: 0x1FCEDA4
        public SpatialAudioSettings()
        {
            m_DiffractionShadowAttenuationFactor = 1.0f;   // 0x1FCEDB0
            m_DiffractionShadowDegrees = 30.0f;            // 0x1FCEDB0
        }
    }
}
