// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.AchievementManager
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;
using NativeAchievementManager = GooglePlayGames.Native.Cwrapper.AchievementManager;

namespace GooglePlayGames.Native.PInvoke
{
    internal class AchievementManager
    {
        internal class FetchResponse : BaseReferenceHolder
        {
            // RVA: 0x1C75C94
            internal FetchResponse(IntPtr selfPointer) : base(selfPointer) { }

            // RVA: 0x1C75D08
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return NativeAchievementManager.AchievementManager_FetchResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x1C75D20
            internal NativeAchievement Achievement()
            {
                return new NativeAchievement(NativeAchievementManager.AchievementManager_FetchResponse_GetData(SelfPtr()));
            }

            // RVA: 0x1C75D98
            protected override void CallDispose(HandleRef selfPointer)
            {
                NativeAchievementManager.AchievementManager_FetchResponse_Dispose(selfPointer);
            }

            // RVA: 0x1C75DA8
            internal static FetchResponse FromPointer(IntPtr pointer)
            {
                if (PInvokeUtilities.IsNull(pointer)) return null;
                return new FetchResponse(pointer);
            }
        }

        internal class FetchAllResponse : BaseReferenceHolder, IEnumerable<NativeAchievement>
        {
            // RVA: 0x1C757E0
            internal FetchAllResponse(IntPtr selfPointer) : base(selfPointer) { }

            // RVA: 0x1C758F8
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return NativeAchievementManager.AchievementManager_FetchAllResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x1C7599C
            private UIntPtr Length()
            {
                return NativeAchievementManager.AchievementManager_FetchAllResponse_GetData_Length(SelfPtr());
            }

            // RVA: 0x1C759B4
            private NativeAchievement GetElement(UIntPtr index)
            {
                return new NativeAchievement(
                    NativeAchievementManager.AchievementManager_FetchAllResponse_GetData_GetElement(SelfPtr(), index));
            }

            // RVA: 0x1C75B18
            public IEnumerator<NativeAchievement> GetEnumerator()
            {
                return PInvokeUtilities.ToEnumerator(Length(), GetElement);
            }

            // RVA: 0x1C75BE0
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

            // RVA: 0x1C75BE4
            protected override void CallDispose(HandleRef selfPointer)
            {
                NativeAchievementManager.AchievementManager_FetchAllResponse_Dispose(selfPointer);
            }

            // RVA: 0x1C75BF4
            internal static FetchAllResponse FromPointer(IntPtr pointer)
            {
                if (PInvokeUtilities.IsNull(pointer)) return null;
                return new FetchAllResponse(pointer);
            }
        }

        private readonly GameServices mServices;

        // RVA: 0x1C74EF4
        internal AchievementManager(GameServices services)
        {
            mServices = services;
        }

        // RVA: 0x1C74F64
        internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback)
        {
            NativeAchievementManager.AchievementManager_ShowAllUI(mServices.AsHandle(), Callbacks.InternalShowUICallback,
                Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C750B0
        internal void FetchAll(Action<FetchAllResponse> callback)
        {
            NativeAchievementManager.AchievementManager_FetchAll(mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK,
                InternalFetchAllCallback,
                Callbacks.ToIntPtr<FetchAllResponse>(callback, FetchAllResponse.FromPointer));
        }

        // RVA: 0x1C74DEC
        private static void InternalFetchAllCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("AchievementManager#InternalFetchAllCallback",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C754A4
        internal void Fetch(string achId, Action<FetchResponse> callback)
        {
            NativeAchievementManager.AchievementManager_Fetch(mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, achId,
                InternalFetchCallback,
                Callbacks.ToIntPtr<FetchResponse>(callback, FetchResponse.FromPointer));
        }

        // RVA: 0x1C74E70
        private static void InternalFetchCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("AchievementManager#InternalFetchCallback",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C755F0
        internal void Increment(string achievementId, uint numSteps)
        {
            NativeAchievementManager.AchievementManager_Increment(mServices.AsHandle(), achievementId, numSteps);
        }

        // RVA: 0x1C75670
        internal void SetStepsAtLeast(string achivementId, uint numSteps)
        {
            NativeAchievementManager.AchievementManager_SetStepsAtLeast(mServices.AsHandle(), achivementId, numSteps);
        }

        // RVA: 0x1C756F0
        internal void Reveal(string achievementId)
        {
            NativeAchievementManager.AchievementManager_Reveal(mServices.AsHandle(), achievementId);
        }

        // RVA: 0x1C75768
        internal void Unlock(string achievementId)
        {
            NativeAchievementManager.AchievementManager_Unlock(mServices.AsHandle(), achievementId);
        }
    }
}
