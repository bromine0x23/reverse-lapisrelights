// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkBasePlatformSettings（Wwise 平台设置基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;

public class AkBasePlatformSettings : ScriptableObject
{
    // RVA: 0x1FC8F60
    public virtual AkInitializationSettings AkInitializationSettings
    {
        get { return new AkInitializationSettings(); }   // 0x1FC8FA8
    }

    // RVA: 0x1FC903C
    public virtual AkSpatialAudioInitSettings AkSpatialAudioInitSettings
    {
        get { return new AkSpatialAudioInitSettings(); }   // 0x1FC9088
    }

    // RVA: 0x1FC9098
    public virtual AkCallbackManager.InitializationSettings CallbackManagerInitializationSettings
    {
        get { return new AkCallbackManager.InitializationSettings(); }   // 0x1FC90E0
    }

    // RVA: 0x1FC9174
    public virtual string SoundBankPersistentDataPath
    {
        get { return null; }
    }

    // RVA: 0x1FC917C
    public virtual string InitialLanguage
    {
        get { return "English(US)"; }   // 0x1FC91B8
    }

    // RVA: 0x1FC91C4
    public virtual bool RenderDuringFocusLoss
    {
        get { return false; }
    }

    // RVA: 0x1FC91CC
    public virtual string SoundbankPath
    {
        get { return AkBasePathGetter.SoundBankBasePath; }   // 0x1FC9228
    }

    // RVA: 0x1FC9234
    public virtual AkCommunicationSettings AkCommunicationSettings
    {
        get { return new AkCommunicationSettings(); }   // 0x1FC927C
    }

    // RVA: 0x1FC9310
    public virtual bool UseAsyncOpen
    {
        get { return false; }
    }

    // RVA: 0x1FC9318
    public AkBasePlatformSettings()
    {
    }
}
