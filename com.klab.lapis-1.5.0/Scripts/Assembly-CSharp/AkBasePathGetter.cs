// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkBasePathGetter（Wwise SoundBank 路径计算，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  已还原：字段、全部属性访问器、GetPlatformName(0x1FC85C0)、
//          ctor(0x1FC8EB8)、cctor(0x1FC8EC0)。
//  尚未还原：GetPlatformBasePath(0x1FC8708)、EvaluateGamePaths(0x1FC87FC)
//              （依赖 AkWwiseInitializationSettings / AkUtilities / Application）。
// =============================================================================

using System;
using System.IO;

public class AkBasePathGetter
{
    public static readonly string DefaultBasePath;   // 0x0
    private static bool LogWarnings_Internal;        // 0x8
    private static string soundBankBasePath;         // 0x10
    private static string persistentDataPath;        // 0x18
    private const string DecodedBankFolder = "DecodedBanks";
    private static string decodedBankFullPath;       // 0x20

    // RVA: 0x1FC8630
    public static bool LogWarnings
    {
        get { return LogWarnings_Internal; }
        // RVA: 0x1FC8698
        set { LogWarnings_Internal = value; }
    }

    // RVA: 0x1FC8C3C
    public static string SoundBankBasePath
    {
        get { return soundBankBasePath; }
        private set { soundBankBasePath = value; }   // 0x1FC8CA4
    }

    // RVA: 0x1FC8D10
    public static string PersistentDataPath
    {
        get { return persistentDataPath; }
        private set { persistentDataPath = value; }  // 0x1FC8D78
    }

    // RVA: 0x1FC8DE4
    public static string DecodedBankFullPath
    {
        get { return decodedBankFullPath; }
        private set { decodedBankFullPath = value; } // 0x1FC8E4C
    }

    // RVA: 0x1FC85C0
    // 反汇编：x19 = string.Empty；IsNullOrEmpty(x19) 恒真 → 返回 "Android"。
    public static string GetPlatformName()
    {
        string platformName = string.Empty;
        return string.IsNullOrEmpty(platformName) ? "Android" : platformName;
    }

    // RVA: 0x1FC8708
    public static string GetPlatformBasePath()
    {
        throw new NotImplementedException("AkBasePathGetter.GetPlatformBasePath 尚未还原（依赖 AkWwiseInitializationSettings/AkUtilities）");
    }

    // RVA: 0x1FC87FC
    public static void EvaluateGamePaths()
    {
        throw new NotImplementedException("AkBasePathGetter.EvaluateGamePaths 尚未还原（依赖 Application/AkWwiseInitializationSettings/AkUtilities）");
    }

    // RVA: 0x1FC8EB8
    public AkBasePathGetter()
    {
    }

    // RVA: 0x1FC8EC0
    static AkBasePathGetter()
    {
        DefaultBasePath = Path.Combine("Audio", "GeneratedSoundBanks");   // 0x1FC8F2C
        LogWarnings_Internal = true;                                      // 0x1FC8F50
    }
}
