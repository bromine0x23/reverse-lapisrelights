// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCommonUserSettings（Wwise 用户初始化设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  说明：dump 中的 [Tooltip] 仅为编辑器展示属性，未还原。
// =============================================================================

using System;

[Serializable]
public class AkCommonUserSettings
{
    public string m_BasePath;                                    // 0x10
    public string m_StartupLanguage;                             // 0x18
    public int m_CallbackManagerBufferSize;                      // 0x20
    public bool m_EngineLogging;                                 // 0x24
    public uint m_MaximumNumberOfPositioningPaths;               // 0x28
    public uint m_CommandQueueSize;                              // 0x2C
    public uint m_SamplesPerFrame;                               // 0x30
    public AkCommonOutputSettings m_MainOutputSettings;          // 0x38
    public float m_StreamingLookAheadRatio;                      // 0x40
    public uint m_SampleRate;                                    // 0x44
    public ushort m_NumberOfRefillsInVoice;                      // 0x48
    public AkCommonUserSettings.SpatialAudioSettings m_SpatialAudioSettings;   // 0x50

    // RVA: 0x1FCFC78（返回 null）
    protected static string GetPluginPath()
    {
        return null;
    }

    // RVA: 0x1FCFC80
    public virtual void CopyTo(AkInitSettings settings)
    {
        settings.uMaxNumPaths = m_MaximumNumberOfPositioningPaths;          // 0x1FCFCC8
        settings.uCommandQueueSize = m_CommandQueueSize;                    // 0x1FCFCD4
        settings.uNumSamplesPerFrame = m_SamplesPerFrame;                   // 0x1FCFCE0
        m_MainOutputSettings.CopyTo(settings.settingsMainOutput);           // 0x1FCFCFC
        settings.szPluginDLLPath = GetPluginPath();                         // 0x1FCFD08

        UnityEngine.Debug.Log("WwiseUnity: Setting Plugin DLL path to:"    // 0x1FCFD88
            + (settings.szPluginDLLPath != null ? settings.szPluginDLLPath : "NULL"));
    }

    // RVA: 0x1FCF8E4
    public void CopyTo(AkMusicSettings settings)
    {
        settings.fStreamingLookAheadRatio = m_StreamingLookAheadRatio;      // 0x1FCF8F4
    }

    // RVA: 0x1FCF6D0（空方法）
    public void CopyTo(AkStreamMgrSettings settings)
    {
    }

    // RVA: 0x1FD00D0（空方法）
    public virtual void CopyTo(AkDeviceSettings settings)
    {
    }

    // RVA: 0x1FD00D4
    public virtual void CopyTo(AkPlatformInitSettings settings)
    {
        settings.uSampleRate = m_SampleRate;                       // 0x1FD00F8
        settings.uNumRefillsInVoice = m_NumberOfRefillsInVoice;    // 0x1FD0110
    }

    // RVA: 0x1FD0118
    public virtual void CopyTo(AkSpatialAudioInitSettings settings)
    {
        settings.uMaxSoundPropagationDepth = m_SpatialAudioSettings.m_MaxSoundPropagationDepth;   // 0x1FD0144
        settings.uDiffractionFlags = (uint)m_SpatialAudioSettings.m_DiffractionFlags;             // 0x1FD015C
        settings.fMovementThreshold = m_SpatialAudioSettings.m_MovementThreshold;                 // 0x1FD0174
        settings.uNumberOfPrimaryRays = m_SpatialAudioSettings.m_NumberOfPrimaryRays;             // 0x1FD018C
        settings.uMaxReflectionOrder = m_SpatialAudioSettings.m_MaxReflectionOrder;               // 0x1FD01A4
        settings.fMaxPathLength = m_SpatialAudioSettings.m_MaxPathLength;                         // 0x1FD01BC
        settings.bEnableDiffractionOnReflection = m_SpatialAudioSettings.m_EnableDiffractionOnReflections;   // 0x1FD01D4
        settings.bEnableDirectPathDiffraction = m_SpatialAudioSettings.m_EnableDirectPathDiffraction;        // 0x1FD01EC
        settings.bEnableTransmission = m_SpatialAudioSettings.m_EnableTransmission;                          // 0x1FD020C
    }

    // RVA: 0x1FD0214（空方法）
    public virtual void CopyTo(AkUnityPlatformSpecificSettings settings)
    {
    }

    // RVA: 0x1FD0218
    public virtual void Validate()
    {
        if (m_SpatialAudioSettings.m_MovementThreshold < 0f)      // 0x1FD0230
        {
            m_SpatialAudioSettings.m_MovementThreshold = 0f;      // 0x1FD0234
        }

        if (m_SpatialAudioSettings.m_MaxPathLength < 0f)           // 0x1FD0248
        {
            m_SpatialAudioSettings.m_MaxPathLength = 0f;          // 0x1FD024C
        }
    }

    // RVA: 0x1FD025C
    public AkCommonUserSettings()
    {
        m_BasePath = AkBasePathGetter.SoundBankBasePath;                                   // 0x1FD02C8
        m_StartupLanguage = "English(US)";                                                 // 0x1FD02D0
        m_CallbackManagerBufferSize = AkCallbackManager.InitializationSettings.DefaultBufferSize;        // 0x1FD030C
        m_EngineLogging = AkCallbackManager.InitializationSettings.DefaultIsLoggingEnabled;              // 0x1FD0334
        m_MaximumNumberOfPositioningPaths = 255;                                           // 0x1FD0330
        m_CommandQueueSize = 262144;                                                       // 0x1FD0330
        m_SamplesPerFrame = 1024;                                                          // 0x1FD031C
        m_StreamingLookAheadRatio = 1.0f;                                                  // 0x1FD0328
        m_SampleRate = 48000;                                                              // 0x1FD0328
        m_NumberOfRefillsInVoice = 4;                                                      // 0x1FD0338
        m_SpatialAudioSettings = new AkCommonUserSettings.SpatialAudioSettings();          // 0x1FD02F8
    }

    // -------------------------------------------------------------------------
    //  嵌套：Spatial Audio 用户设置
    // -------------------------------------------------------------------------
    [Serializable]
    public class SpatialAudioSettings
    {
        public uint m_MaxSoundPropagationDepth;        // 0x10
        public DiffractionFlags m_DiffractionFlags;    // 0x14
        public float m_MovementThreshold;              // 0x18
        public uint m_NumberOfPrimaryRays;             // 0x1C
        public uint m_MaxReflectionOrder;              // 0x20
        public float m_MaxPathLength;                  // 0x24
        public bool m_EnableDiffractionOnReflections;  // 0x28
        public bool m_EnableDirectPathDiffraction;     // 0x29
        public bool m_EnableTransmission;              // 0x2A

        // RVA: 0x1FD0348
        public SpatialAudioSettings()
        {
            m_MaxSoundPropagationDepth = 8;                       // 0x1FD0358
            m_DiffractionFlags = unchecked((DiffractionFlags)0xFFFFFFFF);    // 0x1FD0380
            m_MovementThreshold = 1.0f;                           // 0x1FD0354
            m_NumberOfPrimaryRays = 100;                          // 0x1FD0380
            m_MaxReflectionOrder = 1;                             // 0x1FD0380
            m_MaxPathLength = 10000f;                             // 0x1FD036C
            m_EnableDiffractionOnReflections = true;              // 0x1FD0374
            m_EnableDirectPathDiffraction = true;                 // 0x1FD0374
            m_EnableTransmission = true;                          // 0x1FD0384
        }

        public enum DiffractionFlags
        {
            UseBuiltInParam = 1,
            UseObstruction = 2,
            CalcEmitterVirtualPosition = 8,
        }
    }
}
