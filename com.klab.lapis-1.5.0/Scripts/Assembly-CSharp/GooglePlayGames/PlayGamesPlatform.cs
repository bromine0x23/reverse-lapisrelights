// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
public class PlayGamesPlatform : ISocialPlatform
{
	private static PlayGamesPlatform sInstance;
	private static bool sNearbyInitializePending;
	private static INearbyConnectionClient sNearbyConnectionClient;
	private readonly PlayGamesClientConfiguration mConfiguration;
	private PlayGamesLocalUser mLocalUser;
	private IPlayGamesClient mClient;
	private string mDefaultLbUi;
	private Dictionary<string, string> mIdMap;
	public static bool DebugLogEnabled
	{
// RVA: 0x1800834
		get
		{
			return default(bool);
		}
// RVA: 0x18008D8
		set
		{
		}
	}
	public static PlayGamesPlatform Instance
	{
// RVA: 0x17FDE10
		get
		{
			return null;
		}
	}
	public static INearbyConnectionClient Nearby
	{
// RVA: 0x1800A9C
		get
		{
			return null;
		}
	}
	public IRealTimeMultiplayerClient RealTime
	{
// RVA: 0x1800D60
		get
		{
			return null;
		}
	}
	public ITurnBasedMultiplayerClient TurnBased
	{
// RVA: 0x1800E14
		get
		{
			return null;
		}
	}
	public ISavedGameClient SavedGame
	{
// RVA: 0x1800EC8
		get
		{
			return null;
		}
	}
	public IEventsClient Events
	{
// RVA: 0x1800F7C
		get
		{
			return null;
		}
	}
	public IVideoClient Video
	{
// RVA: 0x1801030
		get
		{
			return null;
		}
	}
	public ILocalUser localUser
	{
// RVA: 0x18010E4
		get
		{
			return null;
		}
	}
// RVA: 0x1800664
	internal PlayGamesPlatform(IPlayGamesClient client)
	{
	}
// RVA: 0x1800754
	private PlayGamesPlatform(PlayGamesClientConfiguration configuration)
	{
	}
// RVA: 0x180098C
	public static void InitializeInstance(PlayGamesClientConfiguration configuration)
	{
	}
// RVA: 0x1800B98
	public static void InitializeNearby(Action<INearbyConnectionClient> callback)
	{
	}
// RVA: 0x18010F4
	public static PlayGamesPlatform Activate()
	{
		return null;
	}
// RVA: 0x18011B4
	public IntPtr GetApiClient()
	{
		return default(IntPtr);
	}
// RVA: 0x1801268
	public void SetGravityForPopups(GooglePlayGames.BasicApi.Gravity gravity)
	{
	}
// RVA: 0x180132C
	public void AddIdMapping(string fromId, string toId)
	{
	}
// RVA: 0x17FF548
	public void Authenticate(Action<bool> callback)
	{
	}
// RVA: 0x17FF56C
	public void Authenticate(Action<bool, string> callback)
	{
	}
// RVA: 0x17FF590
	public void Authenticate(Action<bool> callback, bool silent)
	{
	}
// RVA: 0x17FF664
	public void Authenticate(Action<bool, string> callback, bool silent)
	{
	}
// RVA: 0x18013A4
	public void Authenticate(ILocalUser unused, Action<bool> callback)
	{
	}
// RVA: 0x18013B0
	public void Authenticate(ILocalUser unused, Action<bool, string> callback)
	{
	}
// RVA: 0x17FFB20
	public bool IsAuthenticated()
	{
		return default(bool);
	}
// RVA: 0x18013BC
	public void SignOut()
	{
	}
// RVA: 0x1801490
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
	}
// RVA: 0x17FFDCC
	public string GetUserId()
	{
		return null;
	}
// RVA: 0x17FFA18
	public string GetIdToken()
	{
		return null;
	}
// RVA: 0x18015D4
	public string GetServerAuthCode()
	{
		return null;
	}
// RVA: 0x1801714
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}
// RVA: 0x1800290
	public string GetUserEmail()
	{
		return null;
	}
// RVA: 0x180043C
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback)
	{
	}
// RVA: 0x1801998
	public Achievement GetAchievement(string achievementId)
	{
		return null;
	}
// RVA: 0x17FFCBC
	public string GetUserDisplayName()
	{
		return null;
	}
// RVA: 0x17FFED4
	public string GetUserImageUrl()
	{
		return null;
	}
// RVA: 0x1801AAC
	public void ReportProgress(string achievementID, double progress, Action<bool> callback)
	{
	}
// RVA: 0x18025A8
	public void RevealAchievement(string achievementID, [Optional] Action<bool> callback)
	{
	}
// RVA: 0x1802740
	public void UnlockAchievement(string achievementID, [Optional] Action<bool> callback)
	{
	}
// RVA: 0x18028D8
	public void IncrementAchievement(string achievementID, int steps, Action<bool> callback)
	{
	}
// RVA: 0x1802B7C
	public void SetStepsAtLeast(string achievementID, int steps, Action<bool> callback)
	{
	}
// RVA: 0x1802E20
	public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback)
	{
	}
// RVA: 0x1802FB8
	public void LoadAchievements(Action<IAchievement[]> callback)
	{
	}
// RVA: 0x1803140
	public IAchievement CreateAchievement()
	{
		return null;
	}
// RVA: 0x1803198
	public void ReportScore(long score, string board, Action<bool> callback)
	{
	}
// RVA: 0x180343C
	public void ReportScore(long score, string board, string metadata, Action<bool> callback)
	{
	}
// RVA: 0x1803744
	public void LoadScores(string leaderboardId, Action<IScore[]> callback)
	{
	}
// RVA: 0x1803898
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
	{
	}
// RVA: 0x1803A24
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
	{
	}
// RVA: 0x1803B94
	public ILeaderboard CreateLeaderboard()
	{
		return null;
	}
// RVA: 0x1803BF8
	public void ShowAchievementsUI()
	{
	}
// RVA: 0x1803C00
	public void ShowAchievementsUI(Action<UIStatus> callback)
	{
	}
// RVA: 0x1803D54
	public void ShowLeaderboardUI()
	{
	}
// RVA: 0x1803DEC
	public void ShowLeaderboardUI(string leaderboardId)
	{
	}
// RVA: 0x1803DE0
	public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback)
	{
	}
// RVA: 0x1803ECC
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback)
	{
	}
// RVA: 0x1804148
	public void SetDefaultLeaderboardForUI(string lbid)
	{
	}
// RVA: 0x17FF7A4
	public void LoadFriends(ILocalUser user, Action<bool> callback)
	{
	}
// RVA: 0x17FE978
	public void LoadScores(ILeaderboard board, Action<bool> callback)
	{
	}
// RVA: 0x1804200
	public bool GetLoading(ILeaderboard board)
	{
		return default(bool);
	}
// RVA: 0x18042B8
	public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
	{
	}
// RVA: 0x180437C
	internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<bool> callback)
	{
	}
// RVA: 0x17FF8F4
	internal IUserProfile[] GetFriends()
	{
		return null;
	}
// RVA: 0x18024B0
	private string MapId(string id)
	{
		return null;
	}
}

}
