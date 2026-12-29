// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.GameKit.Version.VersionControl
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using Oz.GameFramework.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

using System.Linq;

namespace Oz.GameKit.Version
{
    public partial class VersionControl
    {
        internal List<IPackageInfo> ExtractList
        {
            // RVA: 0x1891E14
            get;
            // RVA: 0x1891E1C
            private set;
        }
        internal List<IPackageInfo> UpdateList
        {
            // RVA: 0x1891E24
            get;
            // RVA: 0x1891E2C
            private set;
        }
        internal List<IPackageInfo> DeleteList
        {
            // RVA: 0x1891E34
            get;
            // RVA: 0x1891E3C
            private set;
        }
        // RVA: 0x188C970 add
        // RVA: 0x188EA20 remove
        public event Action onFetchVersionBegin;
        // RVA: 0x188CA14 add
        // RVA: 0x188EAC4 remove
        public event Action onFetchVersionSuccess;
        // RVA: 0x188CAB8 add
        // RVA: 0x188EB68 remove
        public event Action onFetchVersionFailed;
        // RVA: 0x188CB5C add
        // RVA: 0x1891E44 remove
        public event Action<Action<bool>> onUpdateApplication;
        // RVA: 0x188CC00 add
        // RVA: 0x188EC0C remove
        public event Action<ulong, Action<bool>> onSelectVersion;
        // RVA: 0x188CCA4 add
        // RVA: 0x188ECB0 remove
        public event Action onCheckExtractBegin;
        // RVA: 0x188CD48 add
        // RVA: 0x188ED54 remove
        public event Action<bool> onCheckExtractSuccess;
        // RVA: 0x188CDEC add
        // RVA: 0x1891EE8 remove
        public event Action onCheckExtractSkip;
        // RVA: 0x188CE90 add
        // RVA: 0x188EDF8 remove
        public event Action<StateCheckExtract.FailedReason> onCheckExtractFailed;
        // RVA: 0x188CF34 add
        // RVA: 0x188EE9C remove
        public event Action onExtractBegin;
        // RVA: 0x188D07C add
        // RVA: 0x188EFE4 remove
        public event Action<string> onExtractError;
        // RVA: 0x188CFD8 add
        // RVA: 0x188EF40 remove
        public event Action onExtractSuccess;
        // RVA: 0x188D120 add
        // RVA: 0x188F088 remove
        public event Action<float> onExtractProgress;
        // RVA: 0x188D1C4 add
        // RVA: 0x188F12C remove
        public event Action onCheckUpdateBegin;
        // RVA: 0x188D268 add
        // RVA: 0x188F1D0 remove
        public event Action<long> onCheckUpdateSuccess;
        // RVA: 0x188D30C add
        // RVA: 0x188F274 remove
        public event Action<bool> onCheckUpdateSkip;
        // RVA: 0x188D3B0 add
        // RVA: 0x188F318 remove
        public event Action<StateCheckUpdate.FailedReason> onCheckUpdateFailed;
        // RVA: 0x188D454 add
        // RVA: 0x188F3BC remove
        public event Action onUpdateBegin;
        // RVA: 0x188D59C add
        // RVA: 0x188F504 remove
        public event Action<string> onUpdateError;
        // RVA: 0x188D4F8 add
        // RVA: 0x188F460 remove
        public event Action onUpdateSuccess;
        // RVA: 0x188D640 add
        // RVA: 0x188F5A8 remove
        public event Action onUpdateFailed;
        // RVA: 0x188D82C add
        // RVA: 0x1891F8C remove
        public event Action<ulong> onUpdateChangeCarrierDataNetwork;
        // RVA: 0x188D6E4 add
        // RVA: 0x188F64C remove
        public event Action<ulong, ulong> onUpdateProgress;
        // RVA: 0x188D788 add
        // RVA: 0x188F6F0 remove
        public event Action<ulong> onUpdateSpeed;
        // RVA: 0x188D8D0 add
        // RVA: 0x1892030 remove
        public event Action onCleanResourceBegin;
        // RVA: 0x188D974 add
        // RVA: 0x18920D4 remove
        public event Action onCleanSuccess;
        // RVA: 0x188BA34 add
        // RVA: 0x1892178 remove
        public event Action onComplete;
        private StateMachine<eProcedure, eCommand> m_Procedure;

        // RVA: 0x18875CC
        internal void OnBeginFetchVersion()
        {
            if (onFetchVersionBegin != null)
            {
                onFetchVersionBegin();
            }
        }

        // RVA: 0x189221C
        internal void OnFetchPlatformInfoSuccess(PlatformInfo platformInfo)
        {
            CdnDomains = platformInfo.cdn_list;
            ServerListURLs = platformInfo.server_list;
        }

        // RVA: 0x1887A90
        internal void OnFetchVersionSuccess(string resVer)
        {
            ResVersion = resVer;
            if (onFetchVersionSuccess != null)
            {
                onFetchVersionSuccess();
            }
        }

        // RVA: 0x1892324
        internal void OnUpdateApplication(VersionManifestKc version)
        {
            if (onUpdateApplication == null)
            {
                return;
            }

            onUpdateApplication(update =>
            {
                if (update && version != null)
                {
                    Debug.LogWarning("open url " + version.appUrl);
                    Application.OpenURL(version.appUrl);
                    return;
                }
                if (OzSDKManager.Instance != null)
                {
                    OzSDKManager.Instance.Quit();
                }
            });
        }

        // RVA: 0x1887A2C
        internal void OnFetchVersionFailed()
        {
            if (onFetchVersionFailed != null)
            {
                onFetchVersionFailed();
            }
        }

        // RVA: 0x18825E4
        internal void OnBeginCheckExtract()
        {
            if (onCheckExtractBegin != null)
            {
                onCheckExtractBegin();
            }
        }

        // RVA: 0x1883284
        internal void OnCheckExtractSkip(IPackageManifest manifest, List<IPackageInfo> extractList)
        {
            Manifest = manifest;
            ExtractList = extractList;

            if (onCheckExtractSkip != null)
            {
                onCheckExtractSkip();
            }
        }

        // RVA: 0x1883368
        internal void OnCheckExtractComplete(IPackageManifest manifest, List<IPackageInfo> extractList)
        {
            Manifest = manifest;
            ExtractList = extractList;

            if (onCheckExtractSuccess != null)
            {
                onCheckExtractSuccess(extractList.Count > 0);
            }
        }

        // RVA: 0x1883210
        internal void OnCheckExtractFailed(StateCheckExtract.FailedReason error)
        {
            if (onCheckExtractFailed != null)
            {
                onCheckExtractFailed(error);
            }
        }

        // RVA: 0x1886730
        internal void OnBeginExtract()
        {
            if (onExtractBegin != null)
            {
                onExtractBegin();
            }
        }

        // RVA: 0x1886C58
        internal void OnExtractError(string error)
        {
            if (onExtractError != null)
            {
                onExtractError(error);
            }
        }

        // RVA: 0x18874F0
        internal void OnExtractSuccess()
        {
            if (onExtractSuccess != null)
            {
                onExtractSuccess();
            }
        }

        // RVA: 0x1886D20
        internal void OnExtractProgress(float progress)
        {
            if (onExtractProgress != null)
            {
                onExtractProgress(progress);
            }
        }

        // RVA: 0x188370C
        internal void OnBeginCheckUpdate()
        {
            if (onCheckUpdateBegin != null)
            {
                onCheckUpdateBegin();
            }
        }

        // RVA: 0x18850DC
        internal void OnCheckUpdateComplete(
            IPackageManifest manifestOnCdn,
            List<IPackageInfo> updateList,
            List<IPackageInfo> deleteList)
        {
            Manifest = manifestOnCdn;
            UpdateList = updateList;
            DeleteList = deleteList;

            if (updateList.Count < 1)
            {
                if (onCheckUpdateSkip != null)
                {
                    onCheckUpdateSkip(deleteList.Count > 0);
                }
                return;
            }

            if (onCheckUpdateSuccess != null)
            {
                onCheckUpdateSuccess(updateList.Sum(info => (long)info.Size));
            }
        }

        // RVA: 0x1883CBC
        internal void OnCheckUpdateError(StateCheckUpdate.FailedReason error)
        {
            if (onCheckUpdateFailed != null)
            {
                onCheckUpdateFailed(error);
            }
        }

        // RVA: 0x1888168
        internal void OnBeginUpdate()
        {
            if (onUpdateBegin != null)
            {
                onUpdateBegin();
            }
        }

        // RVA: 0x1888384
        internal void OnUpdateError(string error)
        {
            if (onUpdateError != null)
            {
                onUpdateError(error);
            }
        }

        // RVA: 0x1889928
        internal void OnUpdateFailure()
        {
            if (onUpdateFailed != null)
            {
                onUpdateFailed();
            }
        }

        // RVA: 0x188993C
        internal void OnUpdateChangeCarrierDataNetwork(ulong size)
        {
            if (onUpdateChangeCarrierDataNetwork != null)
            {
                onUpdateChangeCarrierDataNetwork(size);
            }
        }

        // RVA: 0x1889914
        internal void OnUpdateSuccess()
        {
            if (onUpdateSuccess != null)
            {
                onUpdateSuccess();
            }
        }

        // RVA: 0x18881A8
        internal void OnUpdateProgress(ulong receivedBytes, ulong totalBytes)
        {
            if (onUpdateProgress != null)
            {
                onUpdateProgress(receivedBytes, totalBytes);
            }
        }

        // RVA: 0x1888270
        internal void OnUpdateSpeed(ulong receivedBytesPerSecond)
        {
            if (onUpdateSpeed != null)
            {
                onUpdateSpeed(receivedBytesPerSecond);
            }
        }

        // RVA: 0x1886034
        internal void OnBeginClearResource()
        {
            if (onCleanResourceBegin != null)
            {
                onCleanResourceBegin();
            }
        }

        // RVA: 0x18863AC
        internal void OnCleanSuccess()
        {
            if (onCleanSuccess != null)
            {
                onCleanSuccess();
            }
        }

        // RVA: 0x18864B0
        internal void OnComplete()
        {
            if (onComplete != null)
            {
                onComplete();
            }

            if (ExtractList != null)
            {
                ExtractList.Clear();
            }
            ExtractList = null;

            if (UpdateList != null)
            {
                UpdateList.Clear();
            }
            UpdateList = null;

            if (DeleteList != null)
            {
                DeleteList.Clear();
            }
            DeleteList = null;
        }
        // RVA: 0x188DA18
        public void Begin()
        {
            CdnDomains = AppConst.CdnDomains;
            ServerListURLs = AppConst.ServerListURLs;
            NoticeKey = "off";
            PatchInfo = new PatchInfo { version = 0, path = string.Empty };

            State<eProcedure>[] states = new State<eProcedure>[8];
            states[1] = new StateCheckExtractKc(this);
            states[2] = new StateExtractResources(this);
            states[0] = new StateFetchVersion(this);
            states[3] = new StateCheckUpdateKc(this);
            states[4] = new StateUpdateResourcesKc(this);
            states[5] = new StateCleanResources(this);
            states[6] = new StateComplete(this);
            states[7] = new StateQuit(this);

            m_Procedure = new StateMachine<eProcedure, eCommand>(states);

            if (!AppConst.AssetBundleMode)
            {
                m_Procedure.Begin(eProcedure.Complete);
                return;
            }

            m_Procedure.AddTransition(eProcedure.CheckExtract, eProcedure.ExtractResources, eCommand.Success);
            m_Procedure.AddTransition(eProcedure.CheckExtract, eProcedure.FetchVersion, eCommand.Failed);
            m_Procedure.AddTransition(eProcedure.CheckExtract, eProcedure.CheckExtract, eCommand.Retry);

            m_Procedure.AddTransition(eProcedure.ExtractResources, eProcedure.FetchVersion, eCommand.Success);
            m_Procedure.AddTransition(eProcedure.ExtractResources, eProcedure.CheckExtract, eCommand.Retry);

            m_Procedure.AddTransition(eProcedure.FetchVersion, eProcedure.Complete, eCommand.Skip);
            m_Procedure.AddTransition(eProcedure.FetchVersion, eProcedure.CheckUpdate, eCommand.Success);
            m_Procedure.AddTransition(eProcedure.FetchVersion, eProcedure.FetchVersion, eCommand.Retry);
            m_Procedure.AddTransition(eProcedure.FetchVersion, eProcedure.Quit, eCommand.Cancel);

            m_Procedure.AddTransition(eProcedure.CheckUpdate, eProcedure.UpdateResources, eCommand.Success);
            m_Procedure.AddTransition(eProcedure.CheckUpdate, eProcedure.CleanResources, eCommand.SkipToDelete);
            m_Procedure.AddTransition(eProcedure.CheckUpdate, eProcedure.Complete, eCommand.Skip);
            m_Procedure.AddTransition(eProcedure.CheckUpdate, eProcedure.FetchVersion, eCommand.Retry);
            m_Procedure.AddTransition(eProcedure.CheckUpdate, eProcedure.Quit, eCommand.Cancel);

            m_Procedure.AddTransition(eProcedure.UpdateResources, eProcedure.CleanResources, eCommand.Success);
            m_Procedure.AddTransition(eProcedure.UpdateResources, eProcedure.UpdateResources, eCommand.Retry);
            m_Procedure.AddTransition(eProcedure.UpdateResources, eProcedure.Quit, eCommand.Cancel);

            m_Procedure.AddTransition(eProcedure.CleanResources, eProcedure.Complete, eCommand.Success);

            m_Procedure.Begin(eProcedure.CheckExtract);
        }

        // RVA: 0x188E24C
        public void Update()
        {
            if (m_Procedure != null)
            {
                m_Procedure.Update();
            }
        }

        // RVA: 0x18923F0
        public void End()
        {
            if (m_Procedure != null)
            {
                m_Procedure.End();
            }
            m_Procedure = null;
        }

        // RVA: 0x188F9D8
        public void Trigger(eCommand command)
        {
            if (m_Procedure != null)
            {
                m_Procedure.Trigger(command);
            }
        }

        // RVA: 0x189244C
        public static bool IsVersionWrong(string cndVersion)
        {
            int appMajor = int.Parse(Application.version.Split('.')[0]);
            return appMajor < int.Parse(cndVersion.Split('.')[0]);
        }

        // RVA: 0x1892564
        public VersionControl()
        {
        }

        // RVA: 0x189256C
        static VersionControl()
        {
        }
    }
}
