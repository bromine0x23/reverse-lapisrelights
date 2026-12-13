// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativeScorePage
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
    // lambdas: 0x1C7FBF8 GetEnumerator / 0x1C7FBFC GetLeaderboardId
    internal class NativeScorePage : BaseReferenceHolder
    {
        // RVA: 0x1C7F994
        internal NativeScorePage(IntPtr selfPtr) : base(selfPtr) { }

        // RVA: 0x1C7FA08
        protected override void CallDispose(HandleRef selfPointer)
        {
            ScorePage.ScorePage_Dispose(selfPointer);
        }

        // RVA: 0x1C7FA18
        internal Types.LeaderboardCollection GetCollection()
        {
            return ScorePage.ScorePage_Collection(SelfPtr());
        }

        // RVA: 0x1C7FA30
        private UIntPtr Length()
        {
            return ScorePage.ScorePage_Entries_Length(SelfPtr());
        }

        // RVA: 0x1C7FA48
        private NativeScoreEntry GetElement(UIntPtr index)
        {
            return new NativeScoreEntry(ScorePage.ScorePage_Entries_GetElement(SelfPtr(), index));
        }

        // RVA: 0x1C7B3A8
        public IEnumerator<NativeScoreEntry> GetEnumerator()
        {
            return PInvokeUtilities.ToEnumerator(Length(), GetElement);
        }

        // RVA: 0x1C7B288
        internal bool HasNextScorePage()
        {
            return ScorePage.ScorePage_HasNextScorePage(SelfPtr());
        }

        // RVA: 0x1C7B318
        internal bool HasPrevScorePage()
        {
            return ScorePage.ScorePage_HasPreviousScorePage(SelfPtr());
        }

        // RVA: 0x1C7B2A0
        internal NativeScorePageToken GetNextScorePageToken()
        {
            return new NativeScorePageToken(ScorePage.ScorePage_NextScorePageToken(SelfPtr()));
        }

        // RVA: 0x1C7B330
        internal NativeScorePageToken GetPreviousScorePageToken()
        {
            return new NativeScorePageToken(ScorePage.ScorePage_PreviousScorePageToken(SelfPtr()));
        }

        // RVA: 0x1C7B270
        internal bool Valid()
        {
            return ScorePage.ScorePage_Valid(SelfPtr());
        }

        // RVA: 0x1C7FB38
        internal Types.LeaderboardTimeSpan GetTimeSpan()
        {
            return ScorePage.ScorePage_TimeSpan(SelfPtr());
        }

        // RVA: 0x1C7FB50
        internal Types.LeaderboardStart GetStart()
        {
            return ScorePage.ScorePage_Start(SelfPtr());
        }

        // RVA: 0x1C7FB68
        internal string GetLeaderboardId()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => ScorePage.ScorePage_LeaderboardId(
                    SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C77E50
        internal static NativeScorePage FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new NativeScorePage(pointer);
        }
    }
}
