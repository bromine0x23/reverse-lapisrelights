// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class TurnBasedMatchConfigBuilder
{
// RVA: 0x2DEFBCC
	internal static extern void TurnBasedMatchConfig_Builder_PopulateFromPlayerSelectUIResponse(HandleRef self, IntPtr response);
// RVA: 0x2DEFC5C
	internal static extern void TurnBasedMatchConfig_Builder_SetVariant(HandleRef self, uint variant);
// RVA: 0x2DEFCEC
	internal static extern void TurnBasedMatchConfig_Builder_AddPlayerToInvite(HandleRef self, string player_id);
// RVA: 0x2DEFD90
	internal static extern IntPtr TurnBasedMatchConfig_Builder_Construct();
// RVA: 0x2DEFE04
	internal static extern void TurnBasedMatchConfig_Builder_SetExclusiveBitMask(HandleRef self, ulong exclusive_bit_mask);
// RVA: 0x2DEFE94
	internal static extern void TurnBasedMatchConfig_Builder_SetMaximumAutomatchingPlayers(HandleRef self, uint maximum_automatching_players);
// RVA: 0x2DEFF24
	internal static extern IntPtr TurnBasedMatchConfig_Builder_Create(HandleRef self);
// RVA: 0x2DEFFA4
	internal static extern void TurnBasedMatchConfig_Builder_SetMinimumAutomatchingPlayers(HandleRef self, uint minimum_automatching_players);
// RVA: 0x2DF0034
	internal static extern void TurnBasedMatchConfig_Builder_Dispose(HandleRef self);
}

}
