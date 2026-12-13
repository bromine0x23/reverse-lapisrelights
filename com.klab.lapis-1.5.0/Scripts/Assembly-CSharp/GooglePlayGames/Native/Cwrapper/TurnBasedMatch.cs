// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class TurnBasedMatch
{
// RVA: 0x2DEEAC8
	internal static extern uint TurnBasedMatch_AutomatchingSlotsAvailable(HandleRef self);
// RVA: 0x2DEEB48
	internal static extern ulong TurnBasedMatch_CreationTime(HandleRef self);
// RVA: 0x2DEEBC8
	internal static extern UIntPtr TurnBasedMatch_Participants_Length(HandleRef self);
// RVA: 0x2DEEC48
	internal static extern IntPtr TurnBasedMatch_Participants_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DEECD8
	internal static extern uint TurnBasedMatch_Version(HandleRef self);
// RVA: 0x2DEED58
	internal static extern IntPtr TurnBasedMatch_ParticipantResults(HandleRef self);
// RVA: 0x2DEEDD8
	internal static extern Types.MatchStatus TurnBasedMatch_Status(HandleRef self);
// RVA: 0x2DEEE58
	internal static extern UIntPtr TurnBasedMatch_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEEEF8
	internal static extern IntPtr TurnBasedMatch_PendingParticipant(HandleRef self);
// RVA: 0x2DEEF78
	internal static extern uint TurnBasedMatch_Variant(HandleRef self);
// RVA: 0x2DEEFF8
	internal static extern bool TurnBasedMatch_HasPreviousMatchData(HandleRef self);
// RVA: 0x2DEF080
	internal static extern UIntPtr TurnBasedMatch_Data(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEF120
	internal static extern IntPtr TurnBasedMatch_LastUpdatingParticipant(HandleRef self);
// RVA: 0x2DEF1A0
	internal static extern bool TurnBasedMatch_HasData(HandleRef self);
// RVA: 0x2DEF228
	internal static extern IntPtr TurnBasedMatch_SuggestedNextParticipant(HandleRef self);
// RVA: 0x2DEF2A8
	internal static extern UIntPtr TurnBasedMatch_PreviousMatchData(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEF348
	internal static extern ulong TurnBasedMatch_LastUpdateTime(HandleRef self);
// RVA: 0x2DEF3C8
	internal static extern UIntPtr TurnBasedMatch_RematchId(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEF464
	internal static extern uint TurnBasedMatch_Number(HandleRef self);
// RVA: 0x2DEF4E4
	internal static extern bool TurnBasedMatch_HasRematchId(HandleRef self);
// RVA: 0x2DEF56C
	internal static extern bool TurnBasedMatch_Valid(HandleRef self);
// RVA: 0x2DEF5F4
	internal static extern IntPtr TurnBasedMatch_CreatingParticipant(HandleRef self);
// RVA: 0x2DEF674
	internal static extern UIntPtr TurnBasedMatch_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEF714
	internal static extern void TurnBasedMatch_Dispose(HandleRef self);
}

}
