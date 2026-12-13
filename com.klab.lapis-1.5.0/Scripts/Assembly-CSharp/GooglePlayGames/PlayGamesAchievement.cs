// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using GooglePlayGames.BasicApi;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
internal class PlayGamesAchievement : IAchievement, IAchievementDescription
{
	private readonly ReportProgress mProgressCallback;
	private string mId;
	private bool mIsIncremental;
	private int mCurrentSteps;
	private int mTotalSteps;
	private double mPercentComplete;
	private bool mCompleted;
	private bool mHidden;
	private DateTime mLastModifiedTime;
	private string mTitle;
	private string mRevealedImageUrl;
	private string mUnlockedImageUrl;
	private WWW mImageFetcher;
	private Texture2D mImage;
	private string mDescription;
	private ulong mPoints;
	public string id
	{
// RVA: 0x17FE6D0
		get
		{
			return null;
		}
// RVA: 0x17FE6D8
		set
		{
		}
	}
	public bool isIncremental
	{
// RVA: 0x17FE6E0
		get
		{
			return default(bool);
		}
	}
	public int currentSteps
	{
// RVA: 0x17FE6E8
		get
		{
			return default(int);
		}
	}
	public int totalSteps
	{
// RVA: 0x17FE6F0
		get
		{
			return default(int);
		}
	}
	public double percentCompleted
	{
// RVA: 0x17FE6F8
		get
		{
			return default(double);
		}
// RVA: 0x17FE700
		set
		{
		}
	}
	public bool completed
	{
// RVA: 0x17FE708
		get
		{
			return default(bool);
		}
	}
	public bool hidden
	{
// RVA: 0x17FE710
		get
		{
			return default(bool);
		}
	}
	public DateTime lastReportedDate
	{
// RVA: 0x17FE718
		get
		{
			return default(DateTime);
		}
	}
	public string title
	{
// RVA: 0x17FE720
		get
		{
			return null;
		}
	}
	public Texture2D image
	{
// RVA: 0x17FE728
		get
		{
			return null;
		}
	}
	public string achievedDescription
	{
// RVA: 0x17FE72C
		get
		{
			return null;
		}
	}
	public string unachievedDescription
	{
// RVA: 0x17FE734
		get
		{
			return null;
		}
	}
	public int points
	{
// RVA: 0x17FE73C
		get
		{
			return default(int);
		}
	}
// RVA: 0x17FDD70
	internal PlayGamesAchievement()
	{
	}
// RVA: 0x17FDF5C
	internal PlayGamesAchievement(ReportProgress progressCallback)
	{
	}
// RVA: 0x17FE040
	internal PlayGamesAchievement(Achievement ach)
	{
	}
// RVA: 0x17FE130
	public void ReportProgress(Action<bool> callback)
	{
	}
// RVA: 0x17FE57C
	private Texture2D LoadImage()
	{
		return null;
	}
}

}
