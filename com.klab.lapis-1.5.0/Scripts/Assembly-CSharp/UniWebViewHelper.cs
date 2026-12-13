// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UniWebViewHelper
//  来源：dump_model.json + IDA ARM64（0x18A89C4 / 0x18A8A38 / 0x18A8AD0）
// =============================================================================

using System.IO;
using UnityEngine;

public class UniWebViewHelper
{
    // RVA: 0x18A89C4
    public static string StreamingAssetURLForPath(string path)
    {
        return Path.Combine("file:///android_asset/", path);
    }

    // RVA: 0x18A8A38
    public static string PersistentDataURLForPath(string path)
    {
        return Path.Combine("file://" + Application.persistentDataPath, path);
    }

    // RVA: 0x18A8AD0
    internal static bool IsEditor
    {
        get { return false; }
    }

    // RVA: 0x18A8AD8
    public UniWebViewHelper() { }
}
