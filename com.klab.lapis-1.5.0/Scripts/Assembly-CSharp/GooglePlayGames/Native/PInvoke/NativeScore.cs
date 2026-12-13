// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativeScore / NativeScoreEntry
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
    // lambda GetMetadata: 0x1C7F790
    internal class NativeScore : BaseReferenceHolder
    {
        private const ulong MinusOne = ulong.MaxValue;

        // RVA: 0x1C7F5A0
        internal NativeScore(IntPtr selfPtr) : base(selfPtr) { }

        // RVA: 0x1C7F614
        protected override void CallDispose(HandleRef selfPointer)
        {
            Score.Score_Dispose(selfPointer);
        }

        // RVA: 0x1C7F62C
        internal ulong GetDate()
        {
            return MinusOne;
        }

        // RVA: 0x1C7F634
        internal string GetMetadata()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => Score.Score_Metadata(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7F6C4
        internal ulong GetRank()
        {
            return Score.Score_Rank(SelfPtr());
        }

        // RVA: 0x1C7F6DC
        internal ulong GetValue()
        {
            return Score.Score_Value(SelfPtr());
        }

        // RVA: 0x1C7AB88
        internal PlayGamesScore AsScore(string leaderboardId, string selfPlayerId)
        {
            return new PlayGamesScore(
                PInvokeUtilities.FromMillisSinceUnixEpoch((long)GetDate()),
                leaderboardId, GetRank(), selfPlayerId, GetValue(), GetMetadata());
        }

        // RVA: 0x1C7F6F4
        internal static NativeScore FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new NativeScore(pointer);
        }
    }

    // lambda GetPlayerId: 0x1C7F964
    internal class NativeScoreEntry : BaseReferenceHolder
    {
        private const ulong MinusOne = ulong.MaxValue;

        // RVA: 0x1C7F7C0
        internal NativeScoreEntry(IntPtr selfPtr) : base(selfPtr) { }

        // RVA: 0x1C7F834
        protected override void CallDispose(HandleRef selfPointer)
        {
            ScorePage.ScorePage_Entry_Dispose(selfPointer);
        }

        // RVA: 0x1C7F844
        internal ulong GetLastModifiedTime()
        {
            return ScorePage.ScorePage_Entry_LastModifiedTime(SelfPtr());
        }

        // RVA: 0x1C7F85C
        internal string GetPlayerId()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => ScorePage.ScorePage_Entry_PlayerId(
                    SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7F8EC
        internal NativeScore GetScore()
        {
            return new NativeScore(ScorePage.ScorePage_Entry_Score(SelfPtr()));
        }

        // RVA: 0x1C7B470
        internal PlayGamesScore AsScore(string leaderboardId)
        {
            return GetScore().AsScore(leaderboardId, GetPlayerId());
        }
    }
}
