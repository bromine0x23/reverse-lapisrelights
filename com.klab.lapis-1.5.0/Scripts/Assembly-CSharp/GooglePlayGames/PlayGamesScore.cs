// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
public class PlayGamesScore : IScore
{
	private string mLbId;
	private long mValue;
	private ulong mRank;
	private string mPlayerId;
	private string mMetadata;
	private DateTime mDate;
	public string leaderboardID
	{
// RVA: 0x1804CF8
		get
		{
			return null;
		}
// RVA: 0x1804D00
		set
		{
		}
	}
	public long value
	{
// RVA: 0x1804D08
		get
		{
			return default(long);
		}
// RVA: 0x1804D10
		set
		{
		}
	}
	public DateTime date
	{
// RVA: 0x1804D18
		get
		{
			return default(DateTime);
		}
	}
	public string formattedValue
	{
// RVA: 0x1804D20
		get
		{
			return null;
		}
	}
	public string userID
	{
// RVA: 0x1804D2C
		get
		{
			return null;
		}
	}
	public int rank
	{
// RVA: 0x1804D34
		get
		{
			return default(int);
		}
	}
	public string metaData
	{
// RVA: 0x1804D3C
		get
		{
			return null;
		}
	}
// RVA: 0x1804B9C
	internal PlayGamesScore(DateTime date, string leaderboardId, ulong rank, string playerId, ulong value, string metadata)
	{
	}
// RVA: 0x1804C74
	public void ReportScore(Action<bool> callback)
	{
	}
}

}
