// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class MultiplayerInvitation
{
// RVA: 0x2DDFD34
	internal static extern uint MultiplayerInvitation_AutomatchingSlotsAvailable(HandleRef self);
// RVA: 0x2DDFDB4
	internal static extern IntPtr MultiplayerInvitation_InvitingParticipant(HandleRef self);
// RVA: 0x2DDFE34
	internal static extern uint MultiplayerInvitation_Variant(HandleRef self);
// RVA: 0x2DDFEB4
	internal static extern ulong MultiplayerInvitation_CreationTime(HandleRef self);
// RVA: 0x2DDFF34
	internal static extern UIntPtr MultiplayerInvitation_Participants_Length(HandleRef self);
// RVA: 0x2DDFFB4
	internal static extern IntPtr MultiplayerInvitation_Participants_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DE0044
	internal static extern bool MultiplayerInvitation_Valid(HandleRef self);
// RVA: 0x2DE00CC
	internal static extern Types.MultiplayerInvitationType MultiplayerInvitation_Type(HandleRef self);
// RVA: 0x2DE014C
	internal static extern UIntPtr MultiplayerInvitation_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DE01E8
	internal static extern void MultiplayerInvitation_Dispose(HandleRef self);
}

}
