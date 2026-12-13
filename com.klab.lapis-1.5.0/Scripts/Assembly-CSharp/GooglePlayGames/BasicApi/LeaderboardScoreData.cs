// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi
{
public class LeaderboardScoreData
{
	private string mId;
	private ResponseStatus mStatus;
	private ulong mApproxCount;
	private string mTitle;
	private IScore mPlayerScore;
	private ScorePageToken mPrevPage;
	private ScorePageToken mNextPage;
	private List<PlayGamesScore> mScores;
	public bool Valid
	{
// RVA: 0x1936074
		get
		{
			return default(bool);
		}
	}
	public ResponseStatus Status
	{
// RVA: 0x1936088
		get
		{
			return default(ResponseStatus);
		}
// RVA: 0x1936090
		internal set
		{
		}
	}
	public ulong ApproximateCount
	{
// RVA: 0x1936098
		get
		{
			return default(ulong);
		}
// RVA: 0x19360A0
		internal set
		{
		}
	}
	public string Title
	{
// RVA: 0x19360A8
		get
		{
			return null;
		}
// RVA: 0x19360B0
		internal set
		{
		}
	}
	public string Id
	{
// RVA: 0x19360B8
		get
		{
			return null;
		}
// RVA: 0x19360C0
		internal set
		{
		}
	}
	public IScore PlayerScore
	{
// RVA: 0x19360C8
		get
		{
			return null;
		}
// RVA: 0x19360D0
		internal set
		{
		}
	}
	public IScore[] Scores
	{
// RVA: 0x19360D8
		get
		{
			return null;
		}
	}
	public ScorePageToken PrevPageToken
	{
// RVA: 0x19361A8
		get
		{
			return null;
		}
// RVA: 0x19361B0
		internal set
		{
		}
	}
	public ScorePageToken NextPageToken
	{
// RVA: 0x19361B8
		get
		{
			return null;
		}
// RVA: 0x19361C0
		internal set
		{
		}
	}
// RVA: 0x1935FF0
	internal LeaderboardScoreData(string leaderboardId)
	{
	}
// RVA: 0x1935760
	internal LeaderboardScoreData(string leaderboardId, ResponseStatus status)
	{
	}
// RVA: 0x1936130
	internal int AddScore(PlayGamesScore score)
	{
		return default(int);
	}
// RVA: 0x19361C8
	public override string ToString()
	{
		return null;
	}
}

}
