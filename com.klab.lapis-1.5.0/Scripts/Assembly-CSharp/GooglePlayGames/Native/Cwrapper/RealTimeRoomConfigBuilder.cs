// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class RealTimeRoomConfigBuilder
{
// RVA: 0x2DEA0C4
	internal static extern void RealTimeRoomConfig_Builder_PopulateFromPlayerSelectUIResponse(HandleRef self, IntPtr response);
// RVA: 0x2DEA154
	internal static extern void RealTimeRoomConfig_Builder_SetVariant(HandleRef self, uint variant);
// RVA: 0x2DEA1E4
	internal static extern void RealTimeRoomConfig_Builder_AddPlayerToInvite(HandleRef self, string player_id);
// RVA: 0x2DEA288
	internal static extern IntPtr RealTimeRoomConfig_Builder_Construct();
// RVA: 0x2DEA2FC
	internal static extern void RealTimeRoomConfig_Builder_SetExclusiveBitMask(HandleRef self, ulong exclusive_bit_mask);
// RVA: 0x2DEA38C
	internal static extern void RealTimeRoomConfig_Builder_SetMaximumAutomatchingPlayers(HandleRef self, uint maximum_automatching_players);
// RVA: 0x2DEA41C
	internal static extern IntPtr RealTimeRoomConfig_Builder_Create(HandleRef self);
// RVA: 0x2DEA49C
	internal static extern void RealTimeRoomConfig_Builder_SetMinimumAutomatchingPlayers(HandleRef self, uint minimum_automatching_players);
// RVA: 0x2DEA52C
	internal static extern void RealTimeRoomConfig_Builder_Dispose(HandleRef self);
}

}
