// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;
using Range = UnityEngine.SocialPlatforms.Range;

namespace GooglePlayGames
{
public class PlayGamesLeaderboard : ILeaderboard
{
	private string mId;
	private UserScope mUserScope;
	private Range mRange;
	private TimeScope mTimeScope;
	private string[] mFilteredUserIds;
	private bool mLoading;
	private IScore mLocalUserScore;
	private uint mMaxRange;
	private List<PlayGamesScore> mScoreList;
	private string mTitle;
	public bool loading
	{
// RVA: 0x17FEFC0
		get
		{
			return default(bool);
		}
// RVA: 0x17FEFC8
		internal set
		{
		}
	}
	public string id
	{
// RVA: 0x17FEFD4
		get
		{
			return null;
		}
// RVA: 0x17FEFDC
		set
		{
		}
	}
	public UserScope userScope
	{
// RVA: 0x17FEFE4
		get
		{
			return default(UserScope);
		}
// RVA: 0x17FEFEC
		set
		{
		}
	}
	public Range range
	{
// RVA: 0x17FEFF4
		get
		{
			return default(Range);
		}
// RVA: 0x17FEFFC
		set
		{
		}
	}
	public TimeScope timeScope
	{
// RVA: 0x17FF004
		get
		{
			return default(TimeScope);
		}
// RVA: 0x17FF00C
		set
		{
		}
	}
	public IScore localUserScore
	{
// RVA: 0x17FF014
		get
		{
			return null;
		}
	}
	public uint maxRange
	{
// RVA: 0x17FF01C
		get
		{
			return default(uint);
		}
	}
	public IScore[] scores
	{
// RVA: 0x17FF024
		get
		{
			return null;
		}
	}
	public string title
	{
// RVA: 0x17FF0AC
		get
		{
			return null;
		}
	}
	public int ScoreCount
	{
// RVA: 0x17FF404
		get
		{
			return default(int);
		}
	}
// RVA: 0x17FE86C
	public PlayGamesLeaderboard(string id)
	{
	}
// RVA: 0x17FE8F0
	public void SetUserFilter(string[] userIDs)
	{
	}
// RVA: 0x17FE8F8
	public void LoadScores(Action<bool> callback)
	{
	}
// RVA: 0x17FF0B4
	internal bool SetFromData(LeaderboardScoreData data)
	{
		return default(bool);
	}
// RVA: 0x17FF294
	internal void SetMaxRange(ulong val)
	{
	}
// RVA: 0x17FF3F4
	internal void SetTitle(string value)
	{
	}
// RVA: 0x17FF3FC
	internal void SetLocalUserScore(PlayGamesScore score)
	{
	}
// RVA: 0x17FF29C
	internal int AddScore(PlayGamesScore score)
	{
		return default(int);
	}
// RVA: 0x17FF384
	internal bool HasAllScores()
	{
		return default(bool);
	}
}

}
