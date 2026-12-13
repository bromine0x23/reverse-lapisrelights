// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
public class PlayGamesUserProfile : IUserProfile
{
	private string mDisplayName;
	private string mPlayerId;
	private string mAvatarUrl;
	private bool mImageLoading;
	private Texture2D mImage;
	public string userName
	{
// RVA: 0x1804D44
		get
		{
			return null;
		}
	}
	public string id
	{
// RVA: 0x1804D4C
		get
		{
			return null;
		}
	}
	public bool isFriend
	{
// RVA: 0x1804D54
		get
		{
			return default(bool);
		}
	}
	public UserState state
	{
// RVA: 0x1804D5C
		get
		{
			return default(UserState);
		}
	}
	public Texture2D image
	{
// RVA: 0x1804D64
		get
		{
			return null;
		}
	}
	public string AvatarURL
	{
// RVA: 0x1804EFC
		get
		{
			return null;
		}
	}
// RVA: 0x17FF4E4
	protected PlayGamesUserProfile() { }
	internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl)
	{
	}
// RVA: 0x17FFFD4
	protected void ResetIdentity(string displayName, string playerId, string avatarUrl)
	{
	}
// RVA: 0x1804E8C
	internal IEnumerator LoadImage()
	{
		return null;
	}
// RVA: 0x1804F30
	public override bool Equals(object obj)
	{
		return default(bool);
	}
// RVA: 0x1805060
	public override int GetHashCode()
	{
		return default(int);
	}
// RVA: 0x180510C
	public override string ToString()
	{
		return null;
	}
}

}
