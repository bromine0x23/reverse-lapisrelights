// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class MultiplayerInvitation : BaseReferenceHolder
{
// RVA: 0x1C7B648
	internal MultiplayerInvitation(IntPtr selfPointer)
	{
	}
// RVA: 0x1C7B6BC
	internal MultiplayerParticipant Inviter()
	{
		return null;
	}
// RVA: 0x1C7B7E8
	internal uint Variant()
	{
		return default(uint);
	}
// RVA: 0x1C7B800
	internal Types.MultiplayerInvitationType Type()
	{
		return default(Types.MultiplayerInvitationType);
	}
// RVA: 0x1C71388
	internal string Id()
	{
		return null;
	}
// RVA: 0x1C7BA34
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C7BA44
	internal uint AutomatchingSlots()
	{
		return default(uint);
	}
// RVA: 0x1C7BA5C
	internal uint ParticipantCount()
	{
		return default(uint);
	}
// RVA: 0x1C7BA90
	private static Invitation.InvType ToInvType(Types.MultiplayerInvitationType invitationType)
	{
		return default(Invitation.InvType);
	}
// RVA: 0x1C7337C
	internal Invitation AsInvitation()
	{
		return null;
	}
// RVA: 0x1C794AC
	internal static MultiplayerInvitation FromPointer(IntPtr selfPointer)
	{
		return null;
	}
}

}
