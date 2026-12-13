// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class PlayerStats
{
// RVA: 0x2DE4D5C
	internal static extern bool PlayerStats_Valid(HandleRef self);
// RVA: 0x2DE4DE4
	internal static extern void PlayerStats_Dispose(HandleRef self);
// RVA: 0x2DE4E64
	internal static extern bool PlayerStats_HasAverageSessionLength(HandleRef self);
// RVA: 0x2DE4EEC
	internal static extern float PlayerStats_AverageSessionLength(HandleRef self);
// RVA: 0x2DE4F6C
	internal static extern bool PlayerStats_HasChurnProbability(HandleRef self);
// RVA: 0x2DE4FF4
	internal static extern float PlayerStats_ChurnProbability(HandleRef self);
// RVA: 0x2DE5074
	internal static extern bool PlayerStats_HasDaysSinceLastPlayed(HandleRef self);
// RVA: 0x2DE50FC
	internal static extern int PlayerStats_DaysSinceLastPlayed(HandleRef self);
// RVA: 0x2DE517C
	internal static extern bool PlayerStats_HasNumberOfPurchases(HandleRef self);
// RVA: 0x2DE5204
	internal static extern int PlayerStats_NumberOfPurchases(HandleRef self);
// RVA: 0x2DE5284
	internal static extern bool PlayerStats_HasNumberOfSessions(HandleRef self);
// RVA: 0x2DE530C
	internal static extern int PlayerStats_NumberOfSessions(HandleRef self);
// RVA: 0x2DE538C
	internal static extern bool PlayerStats_HasSessionPercentile(HandleRef self);
// RVA: 0x2DE5414
	internal static extern float PlayerStats_SessionPercentile(HandleRef self);
// RVA: 0x2DE5494
	internal static extern bool PlayerStats_HasSpendPercentile(HandleRef self);
// RVA: 0x2DE551C
	internal static extern float PlayerStats_SpendPercentile(HandleRef self);
}

}
