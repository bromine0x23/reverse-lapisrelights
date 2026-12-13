// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class RealTimeMultiplayerManager
{
	internal delegate void RealTimeRoomCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void LeaveRoomCallback(CommonErrorStatus.ResponseStatus arg0, IntPtr arg1);
	internal delegate void SendReliableMessageCallback(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1);
	internal delegate void RoomInboxUICallback(IntPtr arg0, IntPtr arg1);
	internal delegate void PlayerSelectUICallback(IntPtr arg0, IntPtr arg1);
	internal delegate void WaitingRoomUICallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchInvitationsCallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DE6F18
	internal static extern void RealTimeMultiplayerManager_CreateRealTimeRoom(HandleRef self, IntPtr config, IntPtr helper, RealTimeRoomCallback callback, IntPtr callback_arg);
// RVA: 0x2DE6FD0
	internal static extern void RealTimeMultiplayerManager_LeaveRoom(HandleRef self, IntPtr room, LeaveRoomCallback callback, IntPtr callback_arg);
// RVA: 0x2DE7080
	internal static extern void RealTimeMultiplayerManager_SendUnreliableMessage(HandleRef self, IntPtr room, IntPtr[] participants, UIntPtr participants_size, byte[] data, UIntPtr data_size);
// RVA: 0x2DE714C
	internal static extern void RealTimeMultiplayerManager_ShowWaitingRoomUI(HandleRef self, IntPtr room, uint min_participants_to_start, WaitingRoomUICallback callback, IntPtr callback_arg);
// RVA: 0x2DE7204
	internal static extern void RealTimeMultiplayerManager_ShowPlayerSelectUI(HandleRef self, uint minimum_players, uint maximum_players, bool allow_automatch, PlayerSelectUICallback callback, IntPtr callback_arg);
// RVA: 0x2DE72CC
	internal static extern void RealTimeMultiplayerManager_DismissInvitation(HandleRef self, IntPtr invitation);
// RVA: 0x2DE735C
	internal static extern void RealTimeMultiplayerManager_DeclineInvitation(HandleRef self, IntPtr invitation);
// RVA: 0x2DE73EC
	internal static extern void RealTimeMultiplayerManager_SendReliableMessage(HandleRef self, IntPtr room, IntPtr participant, byte[] data, UIntPtr data_size, SendReliableMessageCallback callback, IntPtr callback_arg);
// RVA: 0x2DE74C8
	internal static extern void RealTimeMultiplayerManager_AcceptInvitation(HandleRef self, IntPtr invitation, IntPtr helper, RealTimeRoomCallback callback, IntPtr callback_arg);
// RVA: 0x2DE7580
	internal static extern void RealTimeMultiplayerManager_FetchInvitations(HandleRef self, FetchInvitationsCallback callback, IntPtr callback_arg);
// RVA: 0x2DE7620
	internal static extern void RealTimeMultiplayerManager_SendUnreliableMessageToOthers(HandleRef self, IntPtr room, byte[] data, UIntPtr data_size);
// RVA: 0x2DE76D0
	internal static extern void RealTimeMultiplayerManager_ShowRoomInboxUI(HandleRef self, RoomInboxUICallback callback, IntPtr callback_arg);
// RVA: 0x2DE7770
	internal static extern void RealTimeMultiplayerManager_RealTimeRoomResponse_Dispose(HandleRef self);
// RVA: 0x2DE77F0
	internal static extern CommonErrorStatus.MultiplayerStatus RealTimeMultiplayerManager_RealTimeRoomResponse_GetStatus(HandleRef self);
// RVA: 0x2DE7870
	internal static extern IntPtr RealTimeMultiplayerManager_RealTimeRoomResponse_GetRoom(HandleRef self);
// RVA: 0x2DE78F0
	internal static extern void RealTimeMultiplayerManager_RoomInboxUIResponse_Dispose(HandleRef self);
// RVA: 0x2DE7970
	internal static extern CommonErrorStatus.UIStatus RealTimeMultiplayerManager_RoomInboxUIResponse_GetStatus(HandleRef self);
// RVA: 0x2DE79F0
	internal static extern IntPtr RealTimeMultiplayerManager_RoomInboxUIResponse_GetInvitation(HandleRef self);
// RVA: 0x2DE7A70
	internal static extern void RealTimeMultiplayerManager_WaitingRoomUIResponse_Dispose(HandleRef self);
// RVA: 0x2DE7AF0
	internal static extern CommonErrorStatus.UIStatus RealTimeMultiplayerManager_WaitingRoomUIResponse_GetStatus(HandleRef self);
// RVA: 0x2DE7B70
	internal static extern IntPtr RealTimeMultiplayerManager_WaitingRoomUIResponse_GetRoom(HandleRef self);
// RVA: 0x2DE7BF0
	internal static extern void RealTimeMultiplayerManager_FetchInvitationsResponse_Dispose(HandleRef self);
// RVA: 0x2DE7C70
	internal static extern CommonErrorStatus.ResponseStatus RealTimeMultiplayerManager_FetchInvitationsResponse_GetStatus(HandleRef self);
// RVA: 0x2DE7CF0
	internal static extern UIntPtr RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_Length(HandleRef self);
// RVA: 0x2DE7D70
	internal static extern IntPtr RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_GetElement(HandleRef self, UIntPtr index);
}

}
