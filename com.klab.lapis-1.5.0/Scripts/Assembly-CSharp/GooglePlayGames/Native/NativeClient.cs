// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.Native
{
public class NativeClient : IPlayGamesClient
{
	private enum AuthState
	{
		Unauthenticated,
		Authenticated
	}
	private readonly IClientImpl clientImpl;
	private readonly object GameServicesLock;
	private readonly object AuthStateLock;
	private readonly PlayGamesClientConfiguration mConfiguration;
	private GooglePlayGames.Native.PInvoke.GameServices mServices;
	private NativeTurnBasedMultiplayerClient mTurnBasedClient;
	private NativeRealtimeMultiplayerClient mRealTimeClient;
	private ISavedGameClient mSavedGameClient;
	private IEventsClient mEventsClient;
	private IVideoClient mVideoClient;
	private TokenClient mTokenClient;
	private Action<Invitation, bool> mInvitationDelegate;
	private Dictionary<string, GooglePlayGames.BasicApi.Achievement> mAchievements;
	private GooglePlayGames.BasicApi.Multiplayer.Player mUser;
	private List<GooglePlayGames.BasicApi.Multiplayer.Player> mFriends;
	private Action<bool, string> mPendingAuthCallbacks;
	private AuthState mAuthState;
	private uint mAuthGeneration;
	private bool friendsLoading;
// RVA: 0x1CE3870
	internal NativeClient(PlayGamesClientConfiguration configuration, IClientImpl clientImpl)
	{
	}
// RVA: 0x1CE398C
	private GooglePlayGames.Native.PInvoke.GameServices GameServices()
	{
		return null;
	}
// RVA: 0x1CE3A18
	public void Authenticate(Action<bool, string> callback, bool silent)
	{
	}
// RVA: 0x270F4BC
	private static Action<T> AsOnGameThreadCallback<T>(Action<T> callback)
	{
		return null;
	}
// RVA: 0x14685C4
	private static void InvokeCallbackOnGameThread<T, S>(Action<T, S> callback, T data, S msg)
	{
	}
// RVA: 0x14686D4
	private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data)
	{
	}
// RVA: 0x1CE42C8
	private void InitializeGameServices()
	{
	}
// RVA: 0x1CE3C6C
	private void InitializeTokenClient()
	{
	}
// RVA: 0x1CE4C94
	internal void HandleInvitation(Types.MultiplayerEvent eventType, string invitationId, GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation)
	{
	}
// RVA: 0x1CE4F90
	public string GetUserEmail()
	{
		return null;
	}
// RVA: 0x1CE5130
	public string GetIdToken()
	{
		return null;
	}
// RVA: 0x1CE5238
	public string GetServerAuthCode()
	{
		return null;
	}
// RVA: 0x1CE5340
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}
// RVA: 0x1CE5094
	public bool IsAuthenticated()
	{
		return default(bool);
	}
// RVA: 0x1CE5410
	public void LoadFriends(Action<bool> callback)
	{
	}
// RVA: 0x1CE55B4
	public IUserProfile[] GetFriends()
	{
		return null;
	}
// RVA: 0x1CE56D4
	private void PopulateAchievements(uint authGeneration, GooglePlayGames.Native.PInvoke.AchievementManager.FetchAllResponse response)
	{
	}
// RVA: 0x1CE5E74
	private void MaybeFinishAuthentication()
	{
	}
// RVA: 0x1CE6204
	private void PopulateUser(uint authGeneration, GooglePlayGames.Native.PInvoke.PlayerManager.FetchSelfResponse response)
	{
	}
// RVA: 0x1CE64C8
	private void HandleAuthTransition(Types.AuthOperation operation, CommonErrorStatus.AuthStatus status)
	{
	}
// RVA: 0x1CE6954
	private void ToUnauthenticated()
	{
	}
// RVA: 0x1CE5D88
	public void SignOut()
	{
	}
// RVA: 0x1CE6AC8
	public string GetUserId()
	{
		return null;
	}
// RVA: 0x1CE6B0C
	public string GetUserDisplayName()
	{
		return null;
	}
// RVA: 0x1CE6B50
	public string GetUserImageUrl()
	{
		return null;
	}
// RVA: 0x1CE6B94
	public void SetGravityForPopups(GooglePlayGames.BasicApi.Gravity gravity)
	{
	}
// RVA: 0x1CE6C68
	public void GetPlayerStats(Action<CommonStatusCodes, GooglePlayGames.BasicApi.PlayerStats> callback)
	{
	}
// RVA: 0x1CE6D38
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
	}
// RVA: 0x1CE6E18
	public GooglePlayGames.BasicApi.Achievement GetAchievement(string achId)
	{
		return null;
	}
// RVA: 0x1CE6EC8
	public void LoadAchievements(Action<GooglePlayGames.BasicApi.Achievement[]> callback)
	{
	}
// RVA: 0x1CE7010
	public void UnlockAchievement(string achId, Action<bool> callback)
	{
	}
// RVA: 0x1CE7468
	public void RevealAchievement(string achId, Action<bool> callback)
	{
	}
// RVA: 0x1CE718C
	private void UpdateAchievement(string updateType, string achId, Action<bool> callback, Predicate<GooglePlayGames.BasicApi.Achievement> alreadyDone, Action<GooglePlayGames.BasicApi.Achievement> updateAchievment)
	{
	}
// RVA: 0x1CE75EC
	public void IncrementAchievement(string achId, int steps, Action<bool> callback)
	{
	}
// RVA: 0x1CE7868
	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
	{
	}
// RVA: 0x1CE7AE4
	public void ShowAchievementsUI(Action<UIStatus> cb)
	{
	}
// RVA: 0x1CE7C20
	public int LeaderboardMaxResults()
	{
		return default(int);
	}
// RVA: 0x1CE7C4C
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> cb)
	{
	}
// RVA: 0x1CE7DC4
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
	{
	}
// RVA: 0x1CE7EA8
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
	{
	}
// RVA: 0x1CE7F4C
	public void SubmitScore(string leaderboardId, long score, Action<bool> callback)
	{
	}
// RVA: 0x1CE8078
	public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback)
	{
	}
// RVA: 0x1CE81A8
	public IRealTimeMultiplayerClient GetRtmpClient()
	{
		return null;
	}
// RVA: 0x1CE824C
	public ITurnBasedMultiplayerClient GetTbmpClient()
	{
		return null;
	}
// RVA: 0x1CE82E0
	public ISavedGameClient GetSavedGameClient()
	{
		return null;
	}
// RVA: 0x1CE8374
	public IEventsClient GetEventsClient()
	{
		return null;
	}
// RVA: 0x1CE8408
	public IVideoClient GetVideoClient()
	{
		return null;
	}
// RVA: 0x1CE49A0
	public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate)
	{
	}
// RVA: 0x1CE84A4
	public IntPtr GetApiClient()
	{
		return default(IntPtr);
	}
}

}
