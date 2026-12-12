// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCommonPlatformSettings（Wwise 通用平台设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

public abstract class AkCommonPlatformSettings : AkBasePlatformSettings
{
    protected abstract AkCommonUserSettings GetUserSettings();
    protected abstract AkCommonAdvancedSettings GetAdvancedSettings();
    protected abstract AkCommonCommSettings GetCommsSettings();

    // RVA: 0x1FCF3F4
    public override AkInitializationSettings AkInitializationSettings
    {
        get
        {
            AkInitializationSettings init = base.AkInitializationSettings;   // 0x1FCF408

            AkCommonUserSettings user = GetUserSettings();                   // 0x1FCF420
            user.CopyTo(init.deviceSettings);                                // 0x1FCF448
            user.CopyTo(init.initSettings);                                  // 0x1FCF46C
            user.CopyTo(init.platformSettings);                              // 0x1FCF488
            init.musicSettings.fStreamingLookAheadRatio = user.m_StreamingLookAheadRatio;   // 0x1FCF4A0
            user.CopyTo(init.unityPlatformSpecificSettings);                 // 0x1FCF4BC

            AkCommonAdvancedSettings advanced = GetAdvancedSettings();       // 0x1FCF4D0
            advanced.CopyTo(init.deviceSettings);                            // 0x1FCF4F4
            advanced.CopyTo(init.initSettings);                              // 0x1FCF510
            advanced.CopyTo(init.platformSettings);                          // 0x1FCF52C
            advanced.CopyTo(init.unityPlatformSpecificSettings);             // 0x1FCF548

            init.useAsyncOpen = advanced.m_UseAsyncOpen;                     // 0x1FCF554
            return init;                                                     // 0x1FCF558
        }
    }

    // RVA: 0x1FCFA30
    public override AkSpatialAudioInitSettings AkSpatialAudioInitSettings
    {
        get
        {
            AkSpatialAudioInitSettings spatial = base.AkSpatialAudioInitSettings;   // 0x1FCFA40

            GetUserSettings().CopyTo(spatial);        // 0x1FCFA6C
            GetAdvancedSettings().CopyTo(spatial);    // 0x1FCFA94

            return spatial;                           // 0x1FCFA98
        }
    }

    // RVA: 0x1FCFAAC
    public override AkCallbackManager.InitializationSettings CallbackManagerInitializationSettings
    {
        get
        {
            AkCommonUserSettings user = GetUserSettings();                              // 0x1FCFAF0
            AkCallbackManager.InitializationSettings settings = new AkCallbackManager.InitializationSettings();   // 0x1FCFB10

            settings.BufferSize = user.m_CallbackManagerBufferSize;   // 0x1FCFB24
            settings.IsLoggingEnabled = user.m_EngineLogging;         // 0x1FCFB2C

            return settings;                                          // 0x1FCFB38
        }
    }

    // RVA: 0x1FCFB40
    public override string InitialLanguage
    {
        get { return GetUserSettings().m_StartupLanguage; }   // 0x1FCFB5C
    }

    // RVA: 0x1FCFB6C
    public override string SoundBankPersistentDataPath
    {
        get { return GetAdvancedSettings().m_SoundBankPersistentDataPath; }   // 0x1FCFB88
    }

    // RVA: 0x1FCFB98
    public override bool RenderDuringFocusLoss
    {
        get { return GetAdvancedSettings().m_RenderDuringFocusLoss; }   // 0x1FCFBB4
    }

    // RVA: 0x1FCFBC4
    public override string SoundbankPath
    {
        get { return GetUserSettings().m_BasePath; }   // 0x1FCFBE0
    }

    // RVA: 0x1FCFBF0
    public override bool UseAsyncOpen
    {
        get { return GetAdvancedSettings().m_UseAsyncOpen; }   // 0x1FCFC0C
    }

    // RVA: 0x1FCFC1C
    public override AkCommunicationSettings AkCommunicationSettings
    {
        get
        {
            AkCommunicationSettings settings = base.AkCommunicationSettings;   // 0x1FCFC2C
            GetCommsSettings().CopyTo(settings);                               // 0x1FCFC58
            return settings;                                                   // 0x1FCFC60
        }
    }

    // RVA: 0x1FCFC70
    protected AkCommonPlatformSettings()
    {
    }
}
