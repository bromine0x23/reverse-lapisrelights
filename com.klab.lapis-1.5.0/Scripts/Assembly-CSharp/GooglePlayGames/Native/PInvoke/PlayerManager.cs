// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.PlayerManager
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using NativePlayerManager = GooglePlayGames.Native.Cwrapper.PlayerManager;
using Player = GooglePlayGames.BasicApi.Multiplayer.Player;

namespace GooglePlayGames.Native.PInvoke
{
    internal class PlayerManager
    {
        internal class FetchListResponse : BaseReferenceHolder, IEnumerable<NativePlayer>
        {
            // RVA: 0x1C83B20
            internal FetchListResponse(IntPtr selfPointer) : base(selfPointer) { }

            // RVA: 0x1C83B94
            protected override void CallDispose(HandleRef selfPointer)
            {
                NativePlayerManager.PlayerManager_FetchListResponse_Dispose(selfPointer);
            }

            // RVA: 0x1C839EC
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return NativePlayerManager.PlayerManager_FetchListResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x1C83A1C
            public IEnumerator<NativePlayer> GetEnumerator()
            {
                return PInvokeUtilities.ToEnumerator(Length(), GetElement);
            }

            // RVA: 0x1C83BAC
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

            // RVA: 0x1C83A04
            internal UIntPtr Length()
            {
                return NativePlayerManager.PlayerManager_FetchListResponse_GetData_Length(SelfPtr());
            }

            // RVA: 0x1C83BB0
            internal NativePlayer GetElement(UIntPtr index)
            {
                return new NativePlayer(
                    NativePlayerManager.PlayerManager_FetchListResponse_GetData_GetElement(
                        SelfPtr(), index));
            }

            // RVA: 0x1C83CA0
            internal static FetchListResponse FromPointer(IntPtr selfPointer)
            {
                if (PInvokeUtilities.IsNull(selfPointer)) return null;
                return new FetchListResponse(selfPointer);
            }
        }

        internal class FetchResponseCollector
        {
            internal int pendingCount;
            internal List<NativePlayer> results;
            internal Action<NativePlayer[]> callback;

            // RVA: 0x1C83310
            public FetchResponseCollector() { }
        }

        internal class FetchResponse : BaseReferenceHolder
        {
            // RVA: 0x1C83D38
            internal FetchResponse(IntPtr selfPointer) : base(selfPointer) { }

            // RVA: 0x1C83DAC
            protected override void CallDispose(HandleRef selfPointer)
            {
                NativePlayerManager.PlayerManager_FetchResponse_Dispose(selfPointer);
            }

            // RVA: 0x1C834A0
            internal NativePlayer GetPlayer()
            {
                return new NativePlayer(
                    NativePlayerManager.PlayerManager_FetchResponse_GetData(SelfPtr()));
            }

            // RVA: 0x1C83488
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return NativePlayerManager.PlayerManager_FetchResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x1C83DC4
            internal static FetchResponse FromPointer(IntPtr selfPointer)
            {
                if (PInvokeUtilities.IsNull(selfPointer)) return null;
                return new FetchResponse(selfPointer);
            }
        }

        internal class FetchSelfResponse : BaseReferenceHolder
        {
            // RVA: 0x1C83E58
            internal FetchSelfResponse(IntPtr selfPointer) : base(selfPointer) { }

            // RVA: 0x1C83ECC
            internal CommonErrorStatus.ResponseStatus Status()
            {
                return NativePlayerManager.PlayerManager_FetchSelfResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x1C83EE4
            internal NativePlayer Self()
            {
                return new NativePlayer(
                    NativePlayerManager.PlayerManager_FetchSelfResponse_GetData(SelfPtr()));
            }

            // RVA: 0x1C83F5C
            protected override void CallDispose(HandleRef selfPointer)
            {
                NativePlayerManager.PlayerManager_FetchSelfResponse_Dispose(selfPointer);
            }

            // RVA: 0x1C83F74
            internal static FetchSelfResponse FromPointer(IntPtr selfPointer)
            {
                if (PInvokeUtilities.IsNull(selfPointer)) return null;
                return new FetchSelfResponse(selfPointer);
            }
        }

        private readonly GameServices mGameServices;

        // RVA: 0x1C783C4
        internal PlayerManager(GameServices services)
        {
            mGameServices = services;
        }

        // RVA: 0x1C82FC8
        internal void FetchSelf(Action<FetchSelfResponse> callback)
        {
            NativePlayerManager.PlayerManager_FetchSelf(mGameServices.AsHandle(),
                Types.DataSource.CACHE_OR_NETWORK, InternalFetchSelfCallback,
                Callbacks.ToIntPtr<FetchSelfResponse>(callback, FetchSelfResponse.FromPointer));
        }

        // RVA: 0x1C82E3C
        private static void InternalFetchSelfCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("PlayerManager#InternalFetchSelfCallback",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C830E4
        internal void FetchList(string[] userIds, Action<NativePlayer[]> callback)
        {
            FetchResponseCollector collector = new FetchResponseCollector
            {
                pendingCount = userIds.Length,
                results = new List<NativePlayer>(),
                callback = callback
            };

            foreach (string playerId in userIds)
            {
                NativePlayerManager.PlayerManager_Fetch(mGameServices.AsHandle(),
                    Types.DataSource.CACHE_OR_NETWORK, playerId, InternalFetchCallback,
                    Callbacks.ToIntPtr<FetchResponse>(
                        response => HandleFetchResponse(collector, response),
                        FetchResponse.FromPointer));
            }
        }

        // RVA: 0x1C82EC0
        private static void InternalFetchCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("PlayerManager#InternalFetchCallback",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C83380
        internal void HandleFetchResponse(FetchResponseCollector collector, FetchResponse resp)
        {
            if (resp.Status() == CommonErrorStatus.ResponseStatus.VALID)
            {
                collector.results.Add(resp.GetPlayer());
            }

            collector.pendingCount--;
            if (collector.pendingCount == 0)
            {
                collector.callback(collector.results.ToArray());
            }
        }

        // RVA: 0x1C83518
        internal void FetchFriends(Action<ResponseStatus, List<Player>> callback)
        {
            NativePlayerManager.PlayerManager_FetchConnected(mGameServices.AsHandle(),
                Types.DataSource.CACHE_OR_NETWORK, InternalFetchConnectedCallback,
                Callbacks.ToIntPtr<FetchListResponse>(
                    response => HandleFetchCollected(response, callback),
                    FetchListResponse.FromPointer));
        }

        // RVA: 0x1C82F44
        private static void InternalFetchConnectedCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("PlayerManager#InternalFetchConnectedCallback",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C83694
        internal void HandleFetchCollected(FetchListResponse rsp,
            Action<ResponseStatus, List<Player>> callback)
        {
            List<Player> players = new List<Player>();
            foreach (NativePlayer player in rsp)
            {
                players.Add(player.AsPlayer());
            }

            callback((ResponseStatus)rsp.Status(), players);
        }
    }
}
