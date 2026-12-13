// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class TurnBasedMatchConfig
{
// RVA: 0x2DEF794
	internal static extern UIntPtr TurnBasedMatchConfig_PlayerIdsToInvite_Length(HandleRef self);
// RVA: 0x2DEF814
	internal static extern UIntPtr TurnBasedMatchConfig_PlayerIdsToInvite_GetElement(HandleRef self, UIntPtr index, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEF8C4
	internal static extern uint TurnBasedMatchConfig_Variant(HandleRef self);
// RVA: 0x2DEF944
	internal static extern long TurnBasedMatchConfig_ExclusiveBitMask(HandleRef self);
// RVA: 0x2DEF9C4
	internal static extern bool TurnBasedMatchConfig_Valid(HandleRef self);
// RVA: 0x2DEFA4C
	internal static extern uint TurnBasedMatchConfig_MaximumAutomatchingPlayers(HandleRef self);
// RVA: 0x2DEFACC
	internal static extern uint TurnBasedMatchConfig_MinimumAutomatchingPlayers(HandleRef self);
// RVA: 0x2DEFB4C
	internal static extern void TurnBasedMatchConfig_Dispose(HandleRef self);
}

}
