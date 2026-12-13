// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class RealtimeManager
{
	internal class RealTimeRoomResponse : BaseReferenceHolder
	{
// RVA: 0x17F625C
		internal RealTimeRoomResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F62D4
		internal CommonErrorStatus.MultiplayerStatus ResponseStatus()
		{
			return default(CommonErrorStatus.MultiplayerStatus);
		}
// RVA: 0x17F62F0
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17F6318
		internal NativeRealTimeRoom Room()
		{
			return null;
		}
// RVA: 0x17F63BC
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F63CC
		internal static RealTimeRoomResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class RoomInboxUIResponse : BaseReferenceHolder
	{
// RVA: 0x17F6468
		internal RoomInboxUIResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F64E0
		internal CommonErrorStatus.UIStatus ResponseStatus()
		{
			return default(CommonErrorStatus.UIStatus);
		}
// RVA: 0x17F64FC
		internal MultiplayerInvitation Invitation()
		{
			return null;
		}
// RVA: 0x17F659C
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F65AC
		internal static RoomInboxUIResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class WaitingRoomUIResponse : BaseReferenceHolder
	{
// RVA: 0x17F6640
		internal WaitingRoomUIResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F66B8
		internal CommonErrorStatus.UIStatus ResponseStatus()
		{
			return default(CommonErrorStatus.UIStatus);
		}
// RVA: 0x17F66D4
		internal NativeRealTimeRoom Room()
		{
			return null;
		}
// RVA: 0x17F6774
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F6784
		internal static WaitingRoomUIResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class FetchInvitationsResponse : BaseReferenceHolder
	{
// RVA: 0x17F5FA0
		internal FetchInvitationsResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F6018
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17F6040
		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			return default(CommonErrorStatus.ResponseStatus);
		}
// RVA: 0x17F605C
		internal IEnumerable<MultiplayerInvitation> Invitations()
		{
			return null;
		}
// RVA: 0x17F6128
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F6138
		internal static FetchInvitationsResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	private readonly GameServices mGameServices;
// RVA: 0x17F51C4
	internal RealtimeManager(GameServices gameServices)
	{
	}
// RVA: 0x17F5234
	internal void CreateRoom(RealtimeRoomConfig config, RealTimeEventListenerHelper helper, Action<RealTimeRoomResponse> callback)
	{
	}
// RVA: 0x17F53D0
	internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback)
	{
	}
// RVA: 0x17F4BE8
	internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F4C70
	internal static void InternalRealTimeRoomCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F4CF8
	internal static void InternalRoomInboxUICallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F550C
	internal void ShowRoomInboxUI(Action<RoomInboxUIResponse> callback)
	{
	}
// RVA: 0x17F5628
	internal void ShowWaitingRoomUI(NativeRealTimeRoom room, uint minimumParticipantsBeforeStarting, Action<WaitingRoomUIResponse> callback)
	{
	}
// RVA: 0x17F4D80
	internal static void InternalWaitingRoomUICallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F4E08
	internal static void InternalFetchInvitationsCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F5788
	internal void FetchInvitations(Action<FetchInvitationsResponse> callback)
	{
	}
// RVA: 0x17F4E90
	internal static void InternalLeaveRoomCallback(CommonErrorStatus.ResponseStatus response, IntPtr data)
	{
	}
// RVA: 0x17F58A4
	internal void LeaveRoom(NativeRealTimeRoom room, Action<CommonErrorStatus.ResponseStatus> callback)
	{
	}
// RVA: 0x17F59A0
	internal void AcceptInvitation(MultiplayerInvitation invitation, RealTimeEventListenerHelper listener, Action<RealTimeRoomResponse> callback)
	{
	}
// RVA: 0x17F5A94
	internal void DeclineInvitation(MultiplayerInvitation invitation)
	{
	}
// RVA: 0x17F5AF4
	internal void SendReliableMessage(NativeRealTimeRoom room, MultiplayerParticipant participant, byte[] data, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
	}
// RVA: 0x17F5010
	internal static void InternalSendReliableMessageCallback(CommonErrorStatus.MultiplayerStatus response, IntPtr data)
	{
	}
// RVA: 0x17F5C68
	internal void SendUnreliableMessageToAll(NativeRealTimeRoom room, byte[] data)
	{
	}
// RVA: 0x17F5D38
	internal void SendUnreliableMessageToSpecificParticipants(NativeRealTimeRoom room, List<MultiplayerParticipant> recipients, byte[] data)
	{
	}
// RVA: 0x17F5328
	private static IntPtr ToCallbackPointer(Action<RealTimeRoomResponse> callback)
	{
		return default(IntPtr);
	}
}

}
