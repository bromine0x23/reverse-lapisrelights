// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class MultiplayerParticipant
{
// RVA: 0x2DE0268
	internal static extern Types.ParticipantStatus MultiplayerParticipant_Status(HandleRef self);
// RVA: 0x2DE02E8
	internal static extern uint MultiplayerParticipant_MatchRank(HandleRef self);
// RVA: 0x2DE0368
	internal static extern bool MultiplayerParticipant_IsConnectedToRoom(HandleRef self);
// RVA: 0x2DE03F0
	internal static extern UIntPtr MultiplayerParticipant_DisplayName(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DE0490
	internal static extern bool MultiplayerParticipant_HasPlayer(HandleRef self);
// RVA: 0x2DE0518
	internal static extern UIntPtr MultiplayerParticipant_AvatarUrl(HandleRef self, Types.ImageResolution resolution, [In][Out] char[] out_arg, UIntPtr out_size);
// RVA: 0x2DE0684
	internal static extern Types.MatchResult MultiplayerParticipant_MatchResult(HandleRef self);
// RVA: 0x2DE0704
	internal static extern IntPtr MultiplayerParticipant_Player(HandleRef self);
// RVA: 0x2DE0784
	internal static extern void MultiplayerParticipant_Dispose(HandleRef self);
// RVA: 0x2DE0804
	internal static extern bool MultiplayerParticipant_Valid(HandleRef self);
// RVA: 0x2DE088C
	internal static extern bool MultiplayerParticipant_HasMatchResult(HandleRef self);
// RVA: 0x2DE0914
	internal static extern UIntPtr MultiplayerParticipant_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}

}
