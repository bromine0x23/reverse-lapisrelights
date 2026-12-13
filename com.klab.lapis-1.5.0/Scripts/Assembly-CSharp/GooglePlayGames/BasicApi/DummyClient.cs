// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi
{
public class DummyClient : IPlayGamesClient
{
// RVA: 0x1935030
	public void Authenticate(Action<bool, string> callback, bool silent)
	{
	}
// RVA: 0x1935110
	public bool IsAuthenticated()
	{
		return default(bool);
	}
// RVA: 0x1935128
	public void SignOut()
	{
	}
// RVA: 0x193512C
	public string GetIdToken()
	{
		return null;
	}
// RVA: 0x1935144
	public string GetUserId()
	{
		return null;
	}
// RVA: 0x1935190
	public string GetServerAuthCode()
	{
		return null;
	}
// RVA: 0x19351A8
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}
// RVA: 0x1935208
	public string GetUserEmail()
	{
		return null;
	}
// RVA: 0x1935258
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback)
	{
	}
// RVA: 0x1935304
	public string GetUserDisplayName()
	{
		return null;
	}
// RVA: 0x1935350
	public string GetUserImageUrl()
	{
		return null;
	}
// RVA: 0x1935368
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
	}
// RVA: 0x19353D0
	public void LoadAchievements(Action<Achievement[]> callback)
	{
	}
// RVA: 0x1935438
	public Achievement GetAchievement(string achId)
	{
		return null;
	}
// RVA: 0x1935450
	public void UnlockAchievement(string achId, Action<bool> callback)
	{
	}
// RVA: 0x19354B8
	public void RevealAchievement(string achId, Action<bool> callback)
	{
	}
// RVA: 0x1935520
	public void IncrementAchievement(string achId, int steps, Action<bool> callback)
	{
	}
// RVA: 0x1935588
	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
	{
	}
// RVA: 0x19355F0
	public void ShowAchievementsUI(Action<UIStatus> callback)
	{
	}
// RVA: 0x1935658
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback)
	{
	}
// RVA: 0x19356C0
	public int LeaderboardMaxResults()
	{
		return default(int);
	}
// RVA: 0x19356C8
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
	{
	}
// RVA: 0x19357EC
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
	{
	}
// RVA: 0x1935890
	public void SubmitScore(string leaderboardId, long score, Action<bool> callback)
	{
	}
// RVA: 0x19358F8
	public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback)
	{
	}
// RVA: 0x1935960
	public IRealTimeMultiplayerClient GetRtmpClient()
	{
		return null;
	}
// RVA: 0x1935978
	public ITurnBasedMultiplayerClient GetTbmpClient()
	{
		return null;
	}
// RVA: 0x1935990
	public ISavedGameClient GetSavedGameClient()
	{
		return null;
	}
// RVA: 0x19359A8
	public IEventsClient GetEventsClient()
	{
		return null;
	}
// RVA: 0x19359C0
	public IVideoClient GetVideoClient()
	{
		return null;
	}
// RVA: 0x19359D8
	public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate)
	{
	}
// RVA: 0x19359DC
	public Invitation GetInvitationFromNotification()
	{
		return null;
	}
// RVA: 0x19359F4
	public bool HasInvitationFromNotification()
	{
		return default(bool);
	}
// RVA: 0x1935A0C
	public void LoadFriends(Action<bool> callback)
	{
	}
// RVA: 0x1935A6C
	public IUserProfile[] GetFriends()
	{
		return null;
	}
// RVA: 0x1935ABC
	public IntPtr GetApiClient()
	{
		return default(IntPtr);
	}
// RVA: 0x1935B00
	public void SetGravityForPopups(Gravity gravity)
	{
	}
// RVA: 0x19350A4
	private static void LogUsage()
	{
	}
// RVA: 0x1935B04
	public DummyClient()
	{
	}
}

}
