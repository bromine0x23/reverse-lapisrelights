// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class RealTimeRoomConfig
{
// RVA: 0x2DE9BD0
	internal static extern UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_Length(HandleRef self);
// RVA: 0x2DE9C50
	internal static extern UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_GetElement(HandleRef self, UIntPtr index, [In][Out] char[] out_arg, UIntPtr out_size);
// RVA: 0x2DE9DBC
	internal static extern uint RealTimeRoomConfig_Variant(HandleRef self);
// RVA: 0x2DE9E3C
	internal static extern long RealTimeRoomConfig_ExclusiveBitMask(HandleRef self);
// RVA: 0x2DE9EBC
	internal static extern bool RealTimeRoomConfig_Valid(HandleRef self);
// RVA: 0x2DE9F44
	internal static extern uint RealTimeRoomConfig_MaximumAutomatchingPlayers(HandleRef self);
// RVA: 0x2DE9FC4
	internal static extern uint RealTimeRoomConfig_MinimumAutomatchingPlayers(HandleRef self);
// RVA: 0x2DEA044
	internal static extern void RealTimeRoomConfig_Dispose(HandleRef self);
}

}
