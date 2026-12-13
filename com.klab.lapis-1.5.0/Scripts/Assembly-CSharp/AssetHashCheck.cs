// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AssetHashCheck
//  来源：dump_model.json + IDA ARM64（0x198B370 / 0x198B5D0 / 0x198B678）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Oz.GameFramework.Runtime;
using Oz.GameKit.Version;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.UI;

public class AssetHashCheck : MonoBehaviour
{
    private Action<bool> onCheckFinish;   // 0x18
    private Image progress;               // 0x20
    private Text pathText;                // 0x28

    // RVA: 0x198B370
    public void CheckAssetHash(Image image, Text text, Action<bool> onCheckFinish)
    {
        this.onCheckFinish = onCheckFinish;
        progress = image;
        pathText = text;

        List<IPackageInfo> list = new List<IPackageInfo>();
        IPackageManifest manifest = VersionControl.Manifest;
        IPackageInfo[] packages = manifest != null ? manifest.GetAllPackageInfos() : null;

        if (packages != null)
        {
            for (int i = 0; i < packages.Length; i++)
            {
                IPackageInfo packageInfo = packages[i];
                if (packageInfo != null && !packageInfo.HasFlag(ePackageFlag.optional))
                {
                    list.Add(packageInfo);
                }
            }
        }

        StartCoroutine(CheckAllAssetHash(list));
    }

    // RVA: 0x198B5D0 / MoveNext 0x198B774
    private IEnumerator CheckAllAssetHash(List<IPackageInfo> list)
    {
        string root = PathUtility.GetPersistentDataPath();

        for (int i = 0; i < list.Count; i++)
        {
            yield return new WaitForEndOfFrame();

            IPackageInfo packageInfo = list[i];
            string filePath = Path.Combine(root, packageInfo.GetFilePath());

            if (progress != null)
            {
                progress.fillAmount = (float)i / list.Count;
            }

            if (pathText != null)
            {
                pathText.text = string.Format("资源检查中 ({0}/{1})", i, list.Count);
            }

            if (File.Exists(filePath) && CryptoUtility.CalcFileHash(filePath) == packageInfo.Hash)
            {
                continue;
            }

            File.Delete(Path.Combine(root, "manifest.xml"));

            if (this.onCheckFinish != null)
            {
                this.onCheckFinish(true);
            }

            yield break;
        }

        if (onCheckFinish != null)
        {
            onCheckFinish(false);
        }
    }

    // RVA: 0x198B678
    public static void DelectAll()
    {
        ResourceManager.UnloadAll(false);

        try
        {
            Directory.Delete(PathUtility.GetPersistentDataPath(), true);
        }
        catch (Exception)
        {
        }
    }

    // RVA: 0x198B768
    public AssetHashCheck() : base() { }
}
