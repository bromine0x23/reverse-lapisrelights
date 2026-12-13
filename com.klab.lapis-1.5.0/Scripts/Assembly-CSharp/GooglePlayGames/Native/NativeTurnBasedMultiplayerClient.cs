// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
public class NativeTurnBasedMultiplayerClient : ITurnBasedMultiplayerClient
{
	private readonly TurnBasedManager mTurnBasedManager;
	private readonly NativeClient mNativeClient;
	private Action<GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch, bool> mMatchDelegate;
// RVA: 0x1C6E83C
	internal NativeTurnBasedMultiplayerClient(NativeClient nativeClient, TurnBasedManager manager)
	{
	}
// RVA: 0x1C6E874
	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
	}
// RVA: 0x1C6E880
	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitmask, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
	}
// RVA: 0x1C6EC34
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
	}
// RVA: 0x1C6ED0C
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
	}
// RVA: 0x1C6EE30
	public void GetAllInvitations(Action<Invitation[]> callback)
	{
	}
// RVA: 0x1C6EEF4
	public void GetAllMatches(Action<GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch[]> callback)
	{
	}
// RVA: 0x1C6EB88
	private Action<TurnBasedManager.TurnBasedMatchResponse> BridgeMatchToUserCallback(Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> userCallback)
	{
		return null;
	}
// RVA: 0x1C6EFC0
	public void AcceptFromInbox(Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
	}
// RVA: 0x1C6F0BC
	public void AcceptInvitation(string invitationId, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
	}
// RVA: 0x1C6F1BC
	private void FindInvitationWithId(string invitationId, Action<GooglePlayGames.Native.PInvoke.MultiplayerInvitation> callback)
	{
	}
// RVA: 0x1C6F284
	public void RegisterMatchDelegate(MatchDelegate del)
	{
	}
// RVA: 0x1C6F384
	internal void HandleMatchEvent(Types.MultiplayerEvent eventType, string matchId, NativeTurnBasedMatch match)
	{
	}
// RVA: 0x1C6F5B4
	private IEnumerator WaitForLogin(Action method)
	{
		return null;
	}
// RVA: 0x1C6F6C4
	public void TakeTurn(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, byte[] data, string pendingParticipantId, Action<bool> callback)
	{
	}
// RVA: 0x1C6F8DC
	private void FindEqualVersionMatch(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> onFailure, Action<NativeTurnBasedMatch> onVersionMatch)
	{
	}
// RVA: 0x1C6F80C
	private void FindEqualVersionMatchWithParticipant(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, string participantId, Action<bool> onFailure, Action<GooglePlayGames.Native.PInvoke.MultiplayerParticipant, NativeTurnBasedMatch> onFoundParticipantAndMatch)
	{
	}
// RVA: 0x1C6F9C8
	public int GetMaxMatchDataSize()
	{
		return default(int);
	}
// RVA: 0x1C6FA28
	public void Finish(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, byte[] data, MatchOutcome outcome, Action<bool> callback)
	{
	}
// RVA: 0x1C6FB3C
	private static Types.MatchResult ResultToMatchResult(MatchOutcome.ParticipantResult result)
	{
		return default(Types.MatchResult);
	}
// RVA: 0x1C6FC08
	public void AcknowledgeFinished(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> callback)
	{
	}
// RVA: 0x1C6FD10
	public void Leave(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> callback)
	{
	}
// RVA: 0x1C6FE18
	public void LeaveDuringTurn(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, string pendingParticipantId, Action<bool> callback)
	{
	}
// RVA: 0x1C6FF28
	public void Cancel(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> callback)
	{
	}
// RVA: 0x1C70030
	public void Rematch(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
	}
// RVA: 0x1C70168
	public void DeclineInvitation(string invitationId)
	{
	}
}

}
