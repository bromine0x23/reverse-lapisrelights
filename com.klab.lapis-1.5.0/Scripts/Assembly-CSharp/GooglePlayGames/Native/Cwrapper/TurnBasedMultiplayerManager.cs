// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class TurnBasedMultiplayerManager
{
	internal delegate void TurnBasedMatchCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void MultiplayerStatusCallback(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1);
	internal delegate void TurnBasedMatchesCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void MatchInboxUICallback(IntPtr arg0, IntPtr arg1);
	internal delegate void PlayerSelectUICallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DF00B4
	internal static extern void TurnBasedMultiplayerManager_ShowPlayerSelectUI(HandleRef self, uint minimum_players, uint maximum_players, bool allow_automatch, PlayerSelectUICallback callback, IntPtr callback_arg);
// RVA: 0x2DF017C
	internal static extern void TurnBasedMultiplayerManager_CancelMatch(HandleRef self, IntPtr match, MultiplayerStatusCallback callback, IntPtr callback_arg);
// RVA: 0x2DF022C
	internal static extern void TurnBasedMultiplayerManager_DismissMatch(HandleRef self, IntPtr match);
// RVA: 0x2DF02BC
	internal static extern void TurnBasedMultiplayerManager_ShowMatchInboxUI(HandleRef self, MatchInboxUICallback callback, IntPtr callback_arg);
// RVA: 0x2DF035C
	internal static extern void TurnBasedMultiplayerManager_SynchronizeData(HandleRef self);
// RVA: 0x2DF03DC
	internal static extern void TurnBasedMultiplayerManager_Rematch(HandleRef self, IntPtr match, TurnBasedMatchCallback callback, IntPtr callback_arg);
// RVA: 0x2DF048C
	internal static extern void TurnBasedMultiplayerManager_DismissInvitation(HandleRef self, IntPtr invitation);
// RVA: 0x2DF051C
	internal static extern void TurnBasedMultiplayerManager_FetchMatch(HandleRef self, string match_id, TurnBasedMatchCallback callback, IntPtr callback_arg);
// RVA: 0x2DF05E0
	internal static extern void TurnBasedMultiplayerManager_DeclineInvitation(HandleRef self, IntPtr invitation);
// RVA: 0x2DF0670
	internal static extern void TurnBasedMultiplayerManager_FinishMatchDuringMyTurn(HandleRef self, IntPtr match, byte[] match_data, UIntPtr match_data_size, IntPtr results, TurnBasedMatchCallback callback, IntPtr callback_arg);
// RVA: 0x2DF074C
	internal static extern void TurnBasedMultiplayerManager_FetchMatches(HandleRef self, TurnBasedMatchesCallback callback, IntPtr callback_arg);
// RVA: 0x2DF07EC
	internal static extern void TurnBasedMultiplayerManager_CreateTurnBasedMatch(HandleRef self, IntPtr config, TurnBasedMatchCallback callback, IntPtr callback_arg);
// RVA: 0x2DF089C
	internal static extern void TurnBasedMultiplayerManager_AcceptInvitation(HandleRef self, IntPtr invitation, TurnBasedMatchCallback callback, IntPtr callback_arg);
// RVA: 0x2DF094C
	internal static extern void TurnBasedMultiplayerManager_TakeMyTurn(HandleRef self, IntPtr match, byte[] match_data, UIntPtr match_data_size, IntPtr results, IntPtr next_participant, TurnBasedMatchCallback callback, IntPtr callback_arg);
// RVA: 0x2DF0A38
	internal static extern void TurnBasedMultiplayerManager_ConfirmPendingCompletion(HandleRef self, IntPtr match, TurnBasedMatchCallback callback, IntPtr callback_arg);
// RVA: 0x2DF0AE8
	internal static extern void TurnBasedMultiplayerManager_LeaveMatchDuringMyTurn(HandleRef self, IntPtr match, IntPtr next_participant, MultiplayerStatusCallback callback, IntPtr callback_arg);
// RVA: 0x2DF0BA0
	internal static extern void TurnBasedMultiplayerManager_LeaveMatchDuringTheirTurn(HandleRef self, IntPtr match, MultiplayerStatusCallback callback, IntPtr callback_arg);
// RVA: 0x2DF0C50
	internal static extern void TurnBasedMultiplayerManager_TurnBasedMatchResponse_Dispose(HandleRef self);
// RVA: 0x2DF0CD0
	internal static extern CommonErrorStatus.MultiplayerStatus TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetStatus(HandleRef self);
// RVA: 0x2DF0D50
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetMatch(HandleRef self);
// RVA: 0x2DF0DD0
	internal static extern void TurnBasedMultiplayerManager_TurnBasedMatchesResponse_Dispose(HandleRef self);
// RVA: 0x2DF0E50
	internal static extern CommonErrorStatus.MultiplayerStatus TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetStatus(HandleRef self);
// RVA: 0x2DF0ED0
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_Length(HandleRef self);
// RVA: 0x2DF0F50
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DF0FE0
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_Length(HandleRef self);
// RVA: 0x2DF1060
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DF10F0
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_Length(HandleRef self);
// RVA: 0x2DF1170
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DF1200
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_Length(HandleRef self);
// RVA: 0x2DF1280
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DF1310
	internal static extern void TurnBasedMultiplayerManager_MatchInboxUIResponse_Dispose(HandleRef self);
// RVA: 0x2DF1390
	internal static extern CommonErrorStatus.UIStatus TurnBasedMultiplayerManager_MatchInboxUIResponse_GetStatus(HandleRef self);
// RVA: 0x2DF1410
	internal static extern IntPtr TurnBasedMultiplayerManager_MatchInboxUIResponse_GetMatch(HandleRef self);
// RVA: 0x2DF1490
	internal static extern void TurnBasedMultiplayerManager_PlayerSelectUIResponse_Dispose(HandleRef self);
// RVA: 0x2DF1510
	internal static extern CommonErrorStatus.UIStatus TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetStatus(HandleRef self);
// RVA: 0x2DF1590
	internal static extern UIntPtr TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_Length(HandleRef self);
// RVA: 0x2DF1610
	internal static extern UIntPtr TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_GetElement(HandleRef self, UIntPtr index, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DF16C0
	internal static extern uint TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMinimumAutomatchingPlayers(HandleRef self);
// RVA: 0x2DF1740
	internal static extern uint TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMaximumAutomatchingPlayers(HandleRef self);
}

}
