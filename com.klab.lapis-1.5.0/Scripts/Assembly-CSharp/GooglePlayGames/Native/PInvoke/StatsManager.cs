// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.StatsManager
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;
using NativeStats = GooglePlayGames.Native.Cwrapper.StatsManager;

namespace GooglePlayGames.Native.PInvoke
{
    internal class StatsManager
    {
        internal class FetchForPlayerResponse : BaseReferenceHolder
        {
            // RVA: 0x17F8B7C
            internal FetchForPlayerResponse(IntPtr selfPointer) : base(selfPointer) { }

            // RVA: 0x17F8BF4
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return NativeStats.StatsManager_FetchForPlayerResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F8C10
            internal NativePlayerStats PlayerStats()
            {
                return new NativePlayerStats(
                    NativeStats.StatsManager_FetchForPlayerResponse_GetData(SelfPtr()));
            }

            // RVA: 0x17F8C90
            protected override void CallDispose(HandleRef selfPointer)
            {
                NativeStats.StatsManager_FetchForPlayerResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F8CA0
            internal static FetchForPlayerResponse FromPointer(IntPtr pointer)
            {
                if (PInvokeUtilities.IsNull(pointer)) return null;
                return new FetchForPlayerResponse(pointer);
            }
        }

        private readonly GameServices mServices;

        // RVA: 0x17F89D8
        internal StatsManager(GameServices services)
        {
            mServices = services;
        }

        // RVA: 0x17F8A48
        internal void FetchForPlayer(Action<FetchForPlayerResponse> callback)
        {
            NativeStats.StatsManager_FetchForPlayer(mServices.AsHandle(),
                GooglePlayGames.Native.Cwrapper.Types.DataSource.CACHE_OR_NETWORK,
                InternalFetchForPlayerCallback,
                Callbacks.ToIntPtr<FetchForPlayerResponse>(callback,
                    FetchForPlayerResponse.FromPointer));
        }

        // RVA: 0x17F8950
        private static void InternalFetchForPlayerCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("StatsManager#InternalFetchForPlayerCallback",
                Callbacks.Type.Temporary, response, data);
        }
    }
}
