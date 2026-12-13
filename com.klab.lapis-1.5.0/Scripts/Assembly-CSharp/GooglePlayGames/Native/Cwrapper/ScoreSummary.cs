// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class ScoreSummary
{
// RVA: 0x2DEB2C8
	internal static extern ulong ScoreSummary_ApproximateNumberOfScores(HandleRef self);
// RVA: 0x2DEB348
	internal static extern Types.LeaderboardTimeSpan ScoreSummary_TimeSpan(HandleRef self);
// RVA: 0x2DEB3C8
	internal static extern UIntPtr ScoreSummary_LeaderboardId(HandleRef self, [In][Out] char[] out_arg, UIntPtr out_size);
// RVA: 0x2DEB51C
	internal static extern Types.LeaderboardCollection ScoreSummary_Collection(HandleRef self);
// RVA: 0x2DEB59C
	internal static extern bool ScoreSummary_Valid(HandleRef self);
// RVA: 0x2DEB624
	internal static extern IntPtr ScoreSummary_CurrentPlayerScore(HandleRef self);
// RVA: 0x2DEB6A4
	internal static extern void ScoreSummary_Dispose(HandleRef self);
}

}
