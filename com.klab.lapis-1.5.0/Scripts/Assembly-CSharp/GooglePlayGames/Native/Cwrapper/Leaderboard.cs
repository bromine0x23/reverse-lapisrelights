// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class Leaderboard
{
// RVA: 0x2DDC9B0
	internal static extern UIntPtr Leaderboard_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DDCA50
	internal static extern UIntPtr Leaderboard_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DDCAF0
	internal static extern UIntPtr Leaderboard_IconUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DDCB90
	internal static extern void Leaderboard_Dispose(HandleRef self);
// RVA: 0x2DDCC10
	internal static extern bool Leaderboard_Valid(HandleRef self);
// RVA: 0x2DDCC98
	internal static extern Types.LeaderboardOrder Leaderboard_Order(HandleRef self);
}

}
