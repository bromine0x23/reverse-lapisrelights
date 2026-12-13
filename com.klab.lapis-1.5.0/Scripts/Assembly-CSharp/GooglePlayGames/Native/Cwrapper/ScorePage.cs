// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class ScorePage
{
// RVA: 0x2DEA854
	internal static extern void ScorePage_Dispose(HandleRef self);
// RVA: 0x2DEA8D4
	internal static extern Types.LeaderboardTimeSpan ScorePage_TimeSpan(HandleRef self);
// RVA: 0x2DEA954
	internal static extern UIntPtr ScorePage_LeaderboardId(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEA9F4
	internal static extern Types.LeaderboardCollection ScorePage_Collection(HandleRef self);
// RVA: 0x2DEAA74
	internal static extern Types.LeaderboardStart ScorePage_Start(HandleRef self);
// RVA: 0x2DEAAF4
	internal static extern bool ScorePage_Valid(HandleRef self);
// RVA: 0x2DEAB7C
	internal static extern bool ScorePage_HasPreviousScorePage(HandleRef self);
// RVA: 0x2DEAC04
	internal static extern bool ScorePage_HasNextScorePage(HandleRef self);
// RVA: 0x2DEAC8C
	internal static extern IntPtr ScorePage_PreviousScorePageToken(HandleRef self);
// RVA: 0x2DEAD0C
	internal static extern IntPtr ScorePage_NextScorePageToken(HandleRef self);
// RVA: 0x2DEAD8C
	internal static extern UIntPtr ScorePage_Entries_Length(HandleRef self);
// RVA: 0x2DEAE0C
	internal static extern IntPtr ScorePage_Entries_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DEAE9C
	internal static extern void ScorePage_Entry_Dispose(HandleRef self);
// RVA: 0x2DEAF1C
	internal static extern UIntPtr ScorePage_Entry_PlayerId(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEAFB8
	internal static extern ulong ScorePage_Entry_LastModified(HandleRef self);
// RVA: 0x2DEB038
	internal static extern IntPtr ScorePage_Entry_Score(HandleRef self);
// RVA: 0x2DEB0B8
	internal static extern bool ScorePage_Entry_Valid(HandleRef self);
// RVA: 0x2DEB140
	internal static extern ulong ScorePage_Entry_LastModifiedTime(HandleRef self);
// RVA: 0x2DEB1C0
	internal static extern bool ScorePage_ScorePageToken_Valid(HandleRef self);
// RVA: 0x2DEB248
	internal static extern void ScorePage_ScorePageToken_Dispose(HandleRef self);
}

}
