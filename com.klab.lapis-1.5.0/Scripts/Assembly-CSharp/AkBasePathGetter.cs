// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkBasePathGetter（Wwise SoundBank 路径计算，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.IO;
using UnityEngine;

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
        string path = Path.Combine(AkWwiseInitializationSettings.ActivePlatformSettings.SoundbankPath, string.Empty);
        AkUtilities.FixSlashes(ref path);
        return path;
    }

    // RVA: 0x1FC87FC
    public static void EvaluateGamePaths()
    {
        string root = Application.persistentDataPath;
        PersistentDataPath = root;
        string path = AkWwiseInitializationSettings.ActivePlatformSettings.SoundBankPersistentDataPath;
        if (string.IsNullOrEmpty(root) || string.IsNullOrEmpty(path))
        {
            path = GetPlatformBasePath();
            if (string.IsNullOrEmpty(path) && LogWarnings)
            {
                Debug.LogErrorFormat("WwiseUnity: Could not locate the SoundBanks in {0}. Did you make sure to copy them to the StreamingAssets folder?", path);
            }
        }
        else
        {
            path = Path.GetFullPath(Path.Combine(root, path));
            if (LogWarnings)
            {
                Debug.LogFormat("WwiseUnity: Using persistentDataPath. SoundBanks base path set to <{0}>.", path);
            }
        }
        SoundBankBasePath = path;
        DecodedBankFullPath = Path.Combine(root, DecodedBankFolder);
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
