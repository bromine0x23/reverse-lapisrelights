// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkWwiseInitializationSettings（Wwise 初始化设置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 21 个成员 + 嵌套 PlatformSettings。
//  说明：dump 中的 [Tooltip]/[FormerlySerializedAs] 等编辑器属性未还原。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class AkWwiseInitializationSettings : AkCommonPlatformSettings
{
    [HideInInspector] public List<string> PlatformSettingsNameList;                          // 0x18
    [HideInInspector] public List<AkWwiseInitializationSettings.PlatformSettings> PlatformSettingsList;   // 0x20
    [HideInInspector] public List<string> InvalidReferencePlatforms;                         // 0x28
    [HideInInspector] public AkCommonUserSettings UserSettings;                              // 0x30
    [HideInInspector] public AkCommonAdvancedSettings AdvancedSettings;                      // 0x38
    [HideInInspector] public AkCommonCommSettings CommsSettings;                             // 0x40

    private static readonly string[] AllGlobalValues;               // 0x0
    private static AkWwiseInitializationSettings m_Instance;        // 0x8
    private static AkBasePlatformSettings m_ActivePlatformSettings; // 0x10

    // RVA: 0x1CBDEC4
    public bool IsValid
    {
        get
        {
            return PlatformSettingsNameList.Count == PlatformSettingsList.Count;   // 0x1CBDF18
        }
    }

    // RVA: 0x1CBDF28
    public int Count
    {
        get { return PlatformSettingsList.Count; }   // 0x1CBDF64
    }

    // RVA: 0x1CBDF78
    protected override AkCommonUserSettings GetUserSettings()
    {
        return UserSettings;
    }

    // RVA: 0x1CBDF80
    protected override AkCommonAdvancedSettings GetAdvancedSettings()
    {
        return AdvancedSettings;
    }

    // RVA: 0x1CBDF88
    protected override AkCommonCommSettings GetCommsSettings()
    {
        return CommsSettings;
    }

    // RVA: 0x1CBDF90
    public static AkWwiseInitializationSettings Instance
    {
        get
        {
            if (m_Instance == null)   // 0x1CBE01C
            {
                m_Instance = ScriptableObject.CreateInstance<AkWwiseInitializationSettings>();   // 0x1CBE030
                Debug.LogWarning("WwiseUnity: No platform specific settings were created. Default initialization settings will be used.");   // 0x1CBE090
            }

            return m_Instance;
        }
    }

    // RVA: 0x1CBE0C4
    private static AkBasePlatformSettings GetPlatformSettings(string platformName)
    {
        AkWwiseInitializationSettings settings = Instance;   // 0x1CBE124
        if (!settings.IsValid)                               // 0x1CBE130
        {
            return settings;
        }

        for (int i = 0; i < settings.Count; i++)             // 0x1CBE144
        {
            PlatformSettings platformSettings = settings.PlatformSettingsList[i];   // 0x1CBE180
            if (platformSettings                          // 0x1CBE1A0
                && string.Equals(platformName, settings.PlatformSettingsNameList[i], StringComparison.OrdinalIgnoreCase))   // 0x1CBE1D4
            {
                return platformSettings;                  // 0x1CBE250
            }
        }

        Debug.LogWarning("WwiseUnity: Platform specific settings cannot be found for <"   // 0x1CBE248
            + platformName + ">. Using global settings.");

        return settings;                                  // 0x1CBE254
    }

    // RVA: 0x1CBE274
    public static AkBasePlatformSettings ActivePlatformSettings
    {
        get
        {
            if (m_ActivePlatformSettings == null)   // 0x1CBE300
            {
                m_ActivePlatformSettings = GetPlatformSettings(AkBasePathGetter.GetPlatformName());   // 0x1CBE358
            }

            return m_ActivePlatformSettings;        // 0x1CBE390
        }
    }

    // RVA: 0x1CBE39C
    private void OnEnable()
    {
        if (m_Instance == null)   // 0x1CBE430
        {
            m_Instance = this;    // 0x1CBE45C
        }
        else if (m_Instance != this)   // 0x1CBE4A8
        {
            Debug.LogWarning("WwiseUnity: There are multiple AkWwiseInitializationSettings objects instantiated; only one will be used.");   // 0x1CBE4EC
        }
    }

    // RVA: 0x1CBE500
    public static bool InitializeSoundEngine()
    {
        Debug.LogFormat("WwiseUnity: Wwise(R) SDK Version {0}.", AkSoundEngine.WwiseVersion);   // 0x1CBE5E0

        if (AkSoundEngine.Init(ActivePlatformSettings.AkInitializationSettings) != AKRESULT.AK_Success)   // 0x1CBE620
        {
            Debug.LogError("WwiseUnity: Failed to initialize the sound engine. Abort.");   // 0x1CBE7D8
            AkSoundEngine.Term();
            return false;
        }

        if (AkSoundEngine.InitSpatialAudio(ActivePlatformSettings.AkSpatialAudioInitSettings) != AKRESULT.AK_Success)   // 0x1CBE684
        {
            Debug.LogWarning("WwiseUnity: Failed to initialize spatial audio.");   // 0x1CBE6B0
        }

        AkSoundEngine.InitCommunication(ActivePlatformSettings.AkCommunicationSettings);   // 0x1CBE708
        AkBasePathGetter.EvaluateGamePaths();                                              // 0x1CBE730

        string basePath = AkBasePathGetter.SoundBankBasePath;   // 0x1CBE77C
        if (string.IsNullOrEmpty(basePath))                     // 0x1CBE784
        {
            Debug.LogError("WwiseUnity: Couldn't find SoundBanks base path. Terminating sound engine.");   // 0x1CBE7D8
            AkSoundEngine.Term();
            return false;
        }

        if (AkSoundEngine.SetBasePath(basePath) != AKRESULT.AK_Success)   // 0x1CBE8A8
        {
            Debug.LogErrorFormat(
                "WwiseUnity: Failed to set SoundBanks base path to <{0}>. Make sure SoundBank path is correctly set under Edit > Project Settings > Wwise > Initialization.",
                basePath);   // 0x1CBE7D8
            AkSoundEngine.Term();
            return false;
        }

        string persistentPath = AkBasePathGetter.PersistentDataPath;   // 0x1CBE880
        if (!string.IsNullOrEmpty(persistentPath))                              // 0x1CBE8B8
        {
            AkSoundEngine.AddBasePath(System.IO.Path.Combine(persistentPath, "SoundBanks"));   // 0x1CBE91C
        }

        string decodedBankPath = AkBasePathGetter.DecodedBankFullPath;   // 0x1CBE980
        if (!string.IsNullOrEmpty(decodedBankPath))                      // 0x1CBE98C
        {
            AkSoundEngine.SetDecodedBankPath(decodedBankPath);           // 0x1CBE9B0
            AkSoundEngine.AddBasePath(decodedBankPath);                  // 0x1CBE9BC
        }

        AkSoundEngine.SetCurrentLanguage(ActivePlatformSettings.InitialLanguage);   // 0x1CBEA14
        AkCallbackManager.Init(ActivePlatformSettings.CallbackManagerInitializationSettings);   // 0x1CBEA5C

        Debug.Log("WwiseUnity: Sound engine initialized successfully.");            // 0x1CBEA88
        AkBankManager.LoadInitBank(true);                                           // 0x1CBEAB8
        return true;
    }

    // RVA: 0x1CBEB48
    public static bool ResetSoundEngine(bool isPlaying)
    {
        if (isPlaying)                              // 0x1CBEB7C
        {
            AkSoundEngine.ClearBanks();             // 0x1CBEA4
            AkBankManager.LoadInitBank(true);       // 0x1CBEBD0
        }

        AkCallbackManager.Init(ActivePlatformSettings.CallbackManagerInitializationSettings);   // 0x1CBEC38
        return true;
    }

    // RVA: 0x1CBEC50
    public static void TerminateSoundEngine()
    {
        if (!AkSoundEngine.IsInitialized())   // 0x1CBECB0
        {
            return;
        }

        AkSoundEngine.StopAll();       // 0x1CBECD0
        AkSoundEngine.ClearBanks();    // 0x1CBECD8
        AkSoundEngine.RenderAudio();   // 0x1CBECE0

        int num = 0;                   // 0x1CBECF4
        while (num < 5)                // 0x1CBED68
        {
            if (AkCallbackManager.PostCallbacks() == 0)   // 0x1CBED20
            {
                SleepForMilliseconds(10.0);               // 0x1CBED40
                num++;                                    // 0x1CBED44
            }

            SleepForMilliseconds(1.0);                    // 0x1CBED64
        }

        AkSoundEngine.Term();              // 0x1CBED8C
        AkCallbackManager.PostCallbacks(); // 0x1CBEDAC
        AkCallbackManager.Term();          // 0x1CBEDB4
        AkBankManager.Reset();             // 0x1CBEDEC
    }

    // RVA: 0x1CBEE04
    private static void SleepForMilliseconds(double milliseconds)
    {
        using (ManualResetEvent manualResetEvent = new ManualResetEvent(false))   // 0x1CBEE58
        {
            manualResetEvent.WaitOne(TimeSpan.FromMilliseconds(milliseconds));    // 0x1CBEE84
        }
    }

    // RVA: 0x1CBEF58
    public AkWwiseInitializationSettings()
    {
        PlatformSettingsNameList = new List<string>();                                // 0x1CBEFB4
        PlatformSettingsList = new List<AkWwiseInitializationSettings.PlatformSettings>();   // 0x1CBEFDC
        InvalidReferencePlatforms = new List<string>();                               // 0x1CBEFf4
    }

    // RVA: 0x1CBF010
    static AkWwiseInitializationSettings()
    {
        AllGlobalValues = new string[]
        {
            "UserSettings.m_BasePath",                                    // 0x1CBF094
            "UserSettings.m_StartupLanguage",                             // 0x1CBF0C8
            "UserSettings.m_CallbackManagerBufferSize",                   // 0x1CBF0FC
            "UserSettings.m_EngineLogging",                               // 0x1CBF130
            "UserSettings.m_MaximumNumberOfMemoryPools",                  // 0x1CBF164
            "UserSettings.m_MaximumNumberOfPositioningPaths",             // 0x1CBF198
            "UserSettings.m_DefaultPoolSize",                             // 0x1CBF1CC
            "UserSettings.m_MemoryCutoffThreshold",                       // 0x1CBF200
            "UserSettings.m_CommandQueueSize",                            // 0x1CBF234
            "UserSettings.m_SamplesPerFrame",                             // 0x1CBF268
            "UserSettings.m_MainOutputSettings.m_AudioDeviceShareset",    // 0x1CBF29C
            "UserSettings.m_MainOutputSettings.m_DeviceID",               // 0x1CBF2D0
            "UserSettings.m_MainOutputSettings.m_PanningRule",            // 0x1CBF304
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelConfigType",   // 0x1CBF338
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelMask",         // 0x1CBF36C
            "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_NumberOfChannels",    // 0x1CBF3A0
            "UserSettings.m_StreamingLookAheadRatio",                     // 0x1CBF3D4
            "UserSettings.m_StreamManagerPoolSize",                       // 0x1CBF408
            "UserSettings.m_SampleRate",                                  // 0x1CBF43C
            "UserSettings.m_LowerEnginePoolSize",                         // 0x1CBF470
            "UserSettings.m_LowerEngineMemoryCutoffThreshold",            // 0x1CBF4A4
            "UserSettings.m_NumberOfRefillsInVoice",                      // 0x1CBF4D8
            "UserSettings.m_SpatialAudioSettings.m_PoolSize",             // 0x1CBF50C
            "UserSettings.m_SpatialAudioSettings.m_MaxSoundPropagationDepth",   // 0x1CBF540
            "UserSettings.m_SpatialAudioSettings.m_DiffractionFlags",           // 0x1CBF574
            "UserSettings.m_SpatialAudioSettings.m_MovementThreshold",          // 0x1CBF5A8
            "UserSettings.m_SpatialAudioSettings.m_NumberOfPrimaryRays",        // 0x1CBF5DC
            "UserSettings.m_SpatialAudioSettings.m_MaxReflectionOrder",         // 0x1CBF610
            "UserSettings.m_SpatialAudioSettings.m_MaxPathLength",              // 0x1CBF644
            "UserSettings.m_SpatialAudioSettings.m_EnableDiffractionOnReflections",   // 0x1CBF678
            "UserSettings.m_SpatialAudioSettings.m_EnableDirectPathDiffraction",      // 0x1CBF6AC
            "UserSettings.m_SpatialAudioSettings.m_EnableTransmission",               // 0x1CBF6E0
            "CommsSettings.m_PoolSize",                                   // 0x1CBF714
            "CommsSettings.m_DiscoveryBroadcastPort",                     // 0x1CBF748
            "CommsSettings.m_CommandPort",                                // 0x1CBF77C
            "CommsSettings.m_NotificationPort",                           // 0x1CBF7B0
            "CommsSettings.m_InitializeSystemComms",                      // 0x1CBF7E4
            "CommsSettings.m_NetworkName",                                // 0x1CBF818
            "AdvancedSettings.m_IOMemorySize",                            // 0x1CBF84C
            "AdvancedSettings.m_TargetAutoStreamBufferLengthMs",          // 0x1CBF880
            "AdvancedSettings.m_UseStreamCache",                          // 0x1CBF8B4
            "AdvancedSettings.m_MaximumPinnedBytesInCache",               // 0x1CBF8E8
            "AdvancedSettings.m_PrepareEventMemoryPoolID",                // 0x1CBF91C
            "AdvancedSettings.m_EnableGameSyncPreparation",               // 0x1CBF950
            "AdvancedSettings.m_ContinuousPlaybackLookAhead",             // 0x1CBF984
            "AdvancedSettings.m_MonitorPoolSize",                         // 0x1CBF9B8
            "AdvancedSettings.m_MonitorQueuePoolSize",                    // 0x1CBF9EC
            "AdvancedSettings.m_MaximumHardwareTimeoutMs",                // 0x1CBFA20
            "AdvancedSettings.m_SpatialAudioSettings.m_DiffractionShadowAttenuationFactor",   // 0x1CBFA54
            "AdvancedSettings.m_SpatialAudioSettings.m_DiffractionShadowDegrees",             // 0x1CBFA88
            "AdvancedSettings.m_RenderDuringFocusLoss",                   // 0x1CBFABC
            "AdvancedSettings.m_UseAsyncOpen",                            // 0x1CBFAF0
            "AdvancedSettings.m_SoundBankPersistentDataPath",             // 0x1CBFB24
            "AdvancedSettings.m_DebugOutOfRangeCheckEnabled",             // 0x1CBFB58
            "AdvancedSettings.m_DebugOutOfRangeLimit",                    // 0x1CBFB88
        };

        m_Instance = null;                 // 0x1CBFBA8
        m_ActivePlatformSettings = null;   // 0x1CBFBB0
    }

    // -------------------------------------------------------------------------
    //  嵌套：平台设置基类（编辑器属性同步辅助）
    // -------------------------------------------------------------------------
    public abstract class PlatformSettings : AkCommonPlatformSettings
    {
        [SerializeField][HideInInspector] private List<string> IgnorePropertyNameList;   // 0x18
        [SerializeField][HideInInspector] private List<string> GlobalPropertyNameList;   // 0x20
        private HashSet<string> _GlobalPropertyHashSet;                                  // 0x28

        // RVA: 0x1CC00C0
        public HashSet<string> GlobalPropertyHashSet
        {
            get
            {
                if (_GlobalPropertyHashSet == null)   // 0x1CC00FC
                {
                    _GlobalPropertyHashSet = new HashSet<string>(GlobalPropertyNameList);   // 0x1CC012C
                }

                return _GlobalPropertyHashSet;
            }
            // RVA: 0x1CC0144
            set { _GlobalPropertyHashSet = value; }
        }

        // RVA: 0x1CBFBFC
        public void IgnorePropertyValue(string propertyPath)
        {
            if (IsPropertyIgnored(propertyPath))   // 0x1CBFC44
            {
                return;
            }

            IgnorePropertyNameList.Add(propertyPath);   // 0x1CBFC70
            SetUseGlobalPropertyValue(propertyPath, false);   // 0x1CBFC8C
        }

        // RVA: 0x1CBFC94
        public bool IsPropertyIgnored(string propertyPath)
        {
            return IgnorePropertyNameList.Contains(propertyPath);   // 0x1CBFCF4
        }

        // RVA: 0x1CBDDE4
        protected PlatformSettings()
        {
            IgnorePropertyNameList = new List<string>();   // 0x1CBDE40
            GlobalPropertyNameList = new List<string>();   // 0x1CBDE60
            SetGlobalPropertyValues(AllGlobalValues);      // 0x1CBDEA4
        }

        // RVA: 0x1CBFCFC
        public void SetUseGlobalPropertyValue(string propertyPath, bool use)
        {
            if (IsUsingGlobalPropertyValue(propertyPath) == use)   // 0x1CBFD48
            {
                return;
            }

            if (use)                                        // 0x1CBFD58
            {
                GlobalPropertyNameList.Add(propertyPath);   // 0x1CBFD6C
            }
            else
            {
                GlobalPropertyNameList.Remove(propertyPath);   // 0x1CBFD84
            }

            _GlobalPropertyHashSet = null;                  // 0x1CBFD88
        }

        // RVA: 0x1CBFDA0
        public void SetGlobalPropertyValues(IEnumerable enumerable)
        {
            foreach (object item in enumerable)                          // 0x1CBFE6C
            {
                string propertyPath = item as string;                    // 0x1CBFEF0
                if (!IsUsingGlobalPropertyValue(propertyPath))           // 0x1CBFF5C
                {
                    GlobalPropertyNameList.Add(propertyPath);            // 0x1CBFF70
                }
            }
        }

        // RVA: 0x1CC0058
        private bool IsUsingGlobalPropertyValue(string propertyPath)
        {
            return GlobalPropertyNameList.Contains(propertyPath);   // 0x1CC00B8
        }
    }

    // -------------------------------------------------------------------------
    //  嵌套：通用平台设置（无平台特定高级项）
    // -------------------------------------------------------------------------
    public class CommonPlatformSettings : PlatformSettings
    {
        [HideInInspector] public AkCommonUserSettings UserSettings;          // 0x30
        [HideInInspector] public AkCommonAdvancedSettings AdvancedSettings;  // 0x38
        [HideInInspector] public AkCommonCommSettings CommsSettings;         // 0x40

        // RVA: 0x1CBFBE0
        protected override AkCommonUserSettings GetUserSettings()
        {
            return UserSettings;
        }

        // RVA: 0x1CBFBE8
        protected override AkCommonAdvancedSettings GetAdvancedSettings()
        {
            return AdvancedSettings;
        }

        // RVA: 0x1CBFBF0
        protected override AkCommonCommSettings GetCommsSettings()
        {
            return CommsSettings;
        }

        // RVA: 0x1CBFBF8
        public CommonPlatformSettings()
        {
        }
    }
}
