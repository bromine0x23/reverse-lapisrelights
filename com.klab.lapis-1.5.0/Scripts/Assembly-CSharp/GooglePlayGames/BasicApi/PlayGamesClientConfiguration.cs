// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;

namespace GooglePlayGames.BasicApi
{
public struct PlayGamesClientConfiguration
{
	public class Builder
	{
		private bool mEnableSaveGames;
		private List<string> mScopes;
		private bool mHidePopups;
		private bool mRequestAuthCode;
		private bool mForceRefresh;
		private bool mRequestEmail;
		private bool mRequestIdToken;
		private string mAccountName;
		private InvitationReceivedDelegate mInvitationDelegate;
		private MatchDelegate mMatchDelegate;
// RVA: 0x1938AE0
		public Builder EnableSavedGames()
		{
			return null;
		}
// RVA: 0x1938AEC
		public Builder EnableHidePopups()
		{
			return null;
		}
// RVA: 0x1938AF8
		public Builder RequestServerAuthCode(bool forceRefresh)
		{
			return null;
		}
// RVA: 0x1938B0C
		public Builder RequestEmail()
		{
			return null;
		}
// RVA: 0x1938B18
		public Builder RequestIdToken()
		{
			return null;
		}
// RVA: 0x1938B24
		public Builder SetAccountName(string accountName)
		{
			return null;
		}
// RVA: 0x1938B2C
		public Builder AddOauthScope(string scope)
		{
			return null;
		}
// RVA: 0x1938BCC
		public Builder WithInvitationDelegate(InvitationReceivedDelegate invitationDelegate)
		{
			return null;
		}
// RVA: 0x1938C34
		public Builder WithMatchDelegate(MatchDelegate matchDelegate)
		{
			return null;
		}
// RVA: 0x1938AC8
		public PlayGamesClientConfiguration Build()
		{
			return default(PlayGamesClientConfiguration);
		}
// RVA: 0x1938C9C
		internal bool HasEnableSaveGames()
		{
			return default(bool);
		}
// RVA: 0x1938CA4
		internal bool IsRequestingAuthCode()
		{
			return default(bool);
		}
// RVA: 0x1938CAC
		internal bool IsHidingPopups()
		{
			return default(bool);
		}
// RVA: 0x1938CB4
		internal bool IsForcingRefresh()
		{
			return default(bool);
		}
// RVA: 0x1938CBC
		internal bool IsRequestingEmail()
		{
			return default(bool);
		}
// RVA: 0x1938CC4
		internal bool IsRequestingIdToken()
		{
			return default(bool);
		}
// RVA: 0x1938CCC
		internal string GetAccountName()
		{
			return null;
		}
// RVA: 0x1938808
		internal string[] getScopes()
		{
			return null;
		}
// RVA: 0x1938CD4
		internal MatchDelegate GetMatchDelegate()
		{
			return null;
		}
// RVA: 0x1938CDC
		internal InvitationReceivedDelegate GetInvitationDelegate()
		{
			return null;
		}
// RVA: 0x1938964
		public Builder()
		{
		}
	}
	public static readonly PlayGamesClientConfiguration DefaultConfiguration;
	private readonly bool mEnableSavedGames;
	private readonly string[] mScopes;
	private readonly bool mRequestAuthCode;
	private readonly bool mForceRefresh;
	private readonly bool mHidePopups;
	private readonly bool mRequestEmail;
	private readonly bool mRequestIdToken;
	private readonly string mAccountName;
	private readonly InvitationReceivedDelegate mInvitationDelegate;
	private readonly MatchDelegate mMatchDelegate;
	public bool EnableSavedGames
	{
// RVA: 0x1938878
		get
		{
			return default(bool);
		}
	}
	public bool IsHidingPopups
	{
// RVA: 0x1938880
		get
		{
			return default(bool);
		}
	}
	public bool IsRequestingAuthCode
	{
// RVA: 0x1938888
		get
		{
			return default(bool);
		}
	}
	public bool IsForcingRefresh
	{
// RVA: 0x1938890
		get
		{
			return default(bool);
		}
	}
	public bool IsRequestingEmail
	{
// RVA: 0x1938898
		get
		{
			return default(bool);
		}
	}
	public bool IsRequestingIdToken
	{
// RVA: 0x19388A0
		get
		{
			return default(bool);
		}
	}
	public string AccountName
	{
// RVA: 0x19388A8
		get
		{
			return null;
		}
	}
	public string[] Scopes
	{
// RVA: 0x19388B0
		get
		{
			return null;
		}
	}
	public InvitationReceivedDelegate InvitationDelegate
	{
// RVA: 0x19388B8
		get
		{
			return null;
		}
	}
	public MatchDelegate MatchDelegate
	{
// RVA: 0x19388C0
		get
		{
			return null;
		}
	}
// RVA: 0x193878C
	private PlayGamesClientConfiguration(Builder builder)
	{
	}
}

}
