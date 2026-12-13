// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.FetchResponse / FetchScorePageResponse / FetchScoreSummaryResponse
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;
using NativeLeaderboardManager = GooglePlayGames.Native.Cwrapper.LeaderboardManager;

namespace GooglePlayGames.Native.PInvoke
{
    internal class FetchResponse : BaseReferenceHolder
    {
        // RVA: 0x1C77B98
        internal FetchResponse(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C77C0C
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeLeaderboardManager.LeaderboardManager_FetchResponse_Dispose(selfPointer);
        }

        // RVA: 0x1C77C24
        internal NativeLeaderboard Leaderboard()
        {
            return new NativeLeaderboard(
                NativeLeaderboardManager.LeaderboardManager_FetchResponse_GetData(SelfPtr()));
        }

        // RVA: 0x1C77CDC
        internal CommonErrorStatus.ResponseStatus GetStatus()
        {
            return NativeLeaderboardManager.LeaderboardManager_FetchResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C77CF4
        internal static FetchResponse FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new FetchResponse(pointer);
        }
    }

    internal class FetchScorePageResponse : BaseReferenceHolder
    {
        // RVA: 0x1C77D90
        internal FetchScorePageResponse(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C77E04
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeLeaderboardManager.LeaderboardManager_FetchScorePageResponse_Dispose(selfPointer);
        }

        // RVA: 0x1C77E1C
        internal CommonErrorStatus.ResponseStatus GetStatus()
        {
            return NativeLeaderboardManager.LeaderboardManager_FetchScorePageResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C77E34
        internal NativeScorePage GetScorePage()
        {
            return new NativeScorePage(
                NativeLeaderboardManager.LeaderboardManager_FetchScorePageResponse_GetData(SelfPtr()));
        }

        // RVA: 0x1C77EEC
        internal static FetchScorePageResponse FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new FetchScorePageResponse(pointer);
        }
    }

    internal class FetchScoreSummaryResponse : BaseReferenceHolder
    {
        // RVA: 0x1C77F88
        internal FetchScoreSummaryResponse(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C77FFC
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeLeaderboardManager.LeaderboardManager_FetchScoreSummaryResponse_Dispose(selfPointer);
        }

        // RVA: 0x1C7800C
        internal CommonErrorStatus.ResponseStatus GetStatus()
        {
            return NativeLeaderboardManager.LeaderboardManager_FetchScoreSummaryResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C78024
        internal NativeScoreSummary GetScoreSummary()
        {
            return new NativeScoreSummary(
                NativeLeaderboardManager.LeaderboardManager_FetchScoreSummaryResponse_GetData(SelfPtr()));
        }

        // RVA: 0x1C780DC
        internal static FetchScoreSummaryResponse FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new FetchScoreSummaryResponse(pointer);
        }
    }
}
