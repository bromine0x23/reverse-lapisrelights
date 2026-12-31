// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.GameKit.Version.StateUpdateResourcesKc
//  来源：libil2cpp.so (ARM64) Hex-Rays 伪代码 + Il2CppDumper 元数据
//        Download：空列表直接回调 onUpdateSuccess；UseSecrityAsset 时经 gRPC
//        读取签名地址列表（支持压缩响应），否则直接入队 DownloadManager.Request。
// =============================================================================

using System.Collections.Generic;
using System.IO;
using System.Linq;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using Kc.Config;
using Oz.Framework.NetworkModule;
using Oz.GameFramework.Runtime;
using Oz.GameFramework.Runtime.Download;
using Oz.Utility;
using UnityEngine;

namespace Oz.GameKit.Version
{
    public class StateUpdateResourcesKc : StateUpdateResources
    {
        // RVA: 0x188A3FC
        public StateUpdateResourcesKc(VersionControl versionControl)
            : base(versionControl)
        {
        }

        // RVA: 0x188A400
        private byte[] DeflateDeCompress(byte[] sourceByte)
        {
            MemoryStream input = new MemoryStream(sourceByte);
            MemoryStream output = new MemoryStream();

            using (InflaterInputStream inflater = new InflaterInputStream(input))
            {
                inflater.CopyTo(output);
            }

            byte[] result = output.ToArray();
            input.Close();
            output.Close();
            return result;
        }

        // RVA: 0x188A5B4
        public override void Download(List<IPackageInfo> updateList)
        {
            if (updateList.Count < 1)
            {
                m_VersionControl.OnUpdateSuccess();
                return;
            }

            m_bNotWifiDownload = NetworkUtil.IsCarrier;

            if (KcAppSetting.UseSecrityAsset)
            {
                // RVA: 0x188AE00
                string[] hashes = updateList.Select(t => (t as IPackageInfoKc).ShortHash).ToArray();
                // RVA: 0x188AFF0
                Dispatcher.Instance.AddCSharpObserver(Dispatcher.EventType.GetAssetUrl, (success, obj) =>
                {
                    Dispatcher.Instance.RemoveCSharpObserver(Dispatcher.EventType.GetAssetUrl);
                    if (!success)
                    {
                        OnDownloadError(new DownloadFailureArg { Error = "Can not Getted Download url" });
                        return;
                    }

                    // RVA: 0x188AED0 / 0x188AFA0
                    var packages = updateList.ToDictionary(t => (t as IPackageInfoKc).ShortHash, t => t as IPackageInfoKc);
                    var response = obj as Game.AssetUrlsResponse;
                    Google.Protobuf.Collections.RepeatedField<Game.SignedURL> urls;
                    if (KcAppSetting.UseUrlCompress)
                    {
                        urls = Game.SignedURLPayload.Parser.ParseFrom(DeflateDeCompress(response.UrlsPayload.ToByteArray())).Urls;
                        Debug.Log("compress download urls " + urls.Count);
                    }
                    else
                    {
                        urls = response.Urls;
                        Debug.Log("uncompress download urls " + urls.Count);
                    }

                    for (int i = 0; i < urls.Count; i++)
                    {
                        if (!packages.ContainsKey(urls[i].PackHash)) continue;
                        var info = packages[urls[i].PackHash];
                        string uri = Path.Combine(response.HostName, info.GetDownloadPath(info.Version)).Replace("\\", "/")
                            + "?" + urls[i].SignedSeg;
                        string savePath = Path.Combine(PathUtility.GetPersistentDataPath(), info.GetFilePath());
                        m_TotalDownloadBytes += info.Size;
                        if (m_FinishedPackageName.Contains(info.Name))
                            m_ReceivedBytes += info.Size;
                        else
                            m_TaskHandles.Add(DownloadManager.Request(uri, savePath, info.Size, 5f, info.Hash, info));
                    }
                });
                NetworkManager.GrpcGate.SendPackUrlRequest(hashes, VersionControl.ResVersion);
                return;
            }

            for (int i = 0; i < updateList.Count; i++)
            {
                IPackageInfoKc info = updateList[i] as IPackageInfoKc;
                string uri = Path.Combine(m_CdnUri, info.GetDownloadPath(info.Version)).Replace("\\", "/");
                string savePath = Path.Combine(PathUtility.GetPersistentDataPath(), info.GetFilePath());

                m_TotalDownloadBytes += info.Size;
                if (m_FinishedPackageName.Contains(info.Name))
                {
                    m_ReceivedBytes += info.Size;
                }
                else
                {
                    m_TaskHandles.Add(DownloadManager.Request(
                        uri, savePath, info.Size, 5f, info.Hash, info));
                }
            }
        }

    }
}
