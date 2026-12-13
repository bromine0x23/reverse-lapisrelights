// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativeScoreSummary
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
    internal class NativeScoreSummary : BaseReferenceHolder
    {
        // RVA: 0x1C7FC3C
        internal NativeScoreSummary(IntPtr selfPtr) : base(selfPtr) { }

        // RVA: 0x1C7FCB0
        protected override void CallDispose(HandleRef selfPointer)
        {
            ScoreSummary.ScoreSummary_Dispose(selfPointer);
        }

        // RVA: 0x1C7AB54
        internal ulong ApproximateResults()
        {
            return ScoreSummary.ScoreSummary_ApproximateNumberOfScores(SelfPtr());
        }

        // RVA: 0x1C7AB6C
        internal NativeScore LocalUserScore()
        {
            return new NativeScore(ScoreSummary.ScoreSummary_CurrentPlayerScore(SelfPtr()));
        }

        // RVA: 0x1C78040
        internal static NativeScoreSummary FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new NativeScoreSummary(pointer);
        }
    }
}
