// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
public class PlayGamesLocalUser : PlayGamesUserProfile, ILocalUser, IUserProfile
{
	internal PlayGamesPlatform mPlatform;
	private string emailAddress;
	private PlayerStats mStats;
	public IUserProfile[] friends
	{
// RVA: 0x17FF8DC
		get
		{
			return null;
		}
	}
	public bool authenticated
	{
// RVA: 0x17FFB08
		get
		{
			return default(bool);
		}
	}
	public bool underage
	{
// RVA: 0x17FFBE0
		get
		{
			return default(bool);
		}
	}
	public new string userName
	{
// RVA: 0x17FFBE8
		get
		{
			return null;
		}
	}
	public new string id
	{
// RVA: 0x180001C
		get
		{
			return null;
		}
	}
	public new bool isFriend
	{
// RVA: 0x18000F0
		get
		{
			return default(bool);
		}
	}
	public new UserState state
	{
// RVA: 0x18000F8
		get
		{
			return default(UserState);
		}
	}
	public new string AvatarURL
	{
// RVA: 0x1800100
		get
		{
			return null;
		}
	}
	public string Email
	{
// RVA: 0x18001D4
		get
		{
			return null;
		}
	}
// RVA: 0x17FF454
	internal PlayGamesLocalUser(PlayGamesPlatform plaf)
	{
	}
// RVA: 0x17FF52C
	public void Authenticate(Action<bool> callback)
	{
	}
// RVA: 0x17FF550
	public void Authenticate(Action<bool, string> callback)
	{
	}
// RVA: 0x17FF574
	public void Authenticate(Action<bool> callback, bool silent)
	{
	}
// RVA: 0x17FF648
	public void Authenticate(Action<bool, string> callback, bool silent)
	{
	}
// RVA: 0x17FF788
	public void LoadFriends(Action<bool> callback)
	{
	}
// RVA: 0x17FFA00
	public string GetIdToken()
	{
		return null;
	}
// RVA: 0x1800344
	public void GetStats(Action<CommonStatusCodes, PlayerStats> callback)
	{
	}
}

}
