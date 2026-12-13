// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  RealProResourceLoader
//  来源：dump_model.json + IDA ARM64（0x153FF48）
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class RealProResourceLoader
{
    private static Dictionary<string, AssetBundle> cachedAssetBundle;

    // RVA: 0x153FF48
    public static UnityEngine.Object LoadSync(string resourcesPath, Type type)
    {
        string lastSlash = resourcesPath.Substring(0, resourcesPath.LastIndexOf("/"));
        string bundlePath = Path.Combine(
            Application.persistentDataPath,
            "AssetBundles/assets/products/resources/" + lastSlash.ToLower() + ".bdl");
        string assetName = resourcesPath.Substring(resourcesPath.LastIndexOf("/") + 1);

        if (!File.Exists(bundlePath))
        {
            return null;
        }

        AssetBundle bundle;
        if (cachedAssetBundle.TryGetValue(bundlePath, out bundle))
        {
            bundle.Unload(false);
            cachedAssetBundle.Remove(bundlePath);
        }

        bundle = AssetBundle.LoadFromFile(bundlePath);
        cachedAssetBundle.Add(bundlePath, bundle);
        return bundle.LoadAsset(assetName);
    }

    // RVA: 0x154018C
    public RealProResourceLoader() { }

    // RVA: 0x1540194
    static RealProResourceLoader()
    {
        cachedAssetBundle = new Dictionary<string, AssetBundle>();
    }
}
