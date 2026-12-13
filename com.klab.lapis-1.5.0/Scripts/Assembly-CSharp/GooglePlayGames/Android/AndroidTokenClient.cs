// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.Android
{
internal class AndroidTokenClient : TokenClient
{
	private const string TokenFragmentClass = "com.google.games.bridge.TokenFragment";
	private const string FetchTokenSignature = "(Landroid/app/Activity;ZZZZLjava/lang/String;Z[Ljava/lang/String;ZLjava/lang/String;)Lcom/google/android/gms/common/api/PendingResult;";
	private const string FetchTokenMethod = "fetchToken";
	private const string GetAnotherAuthCodeMethod = "getAnotherAuthCode";
	private const string GetAnotherAuthCodeSignature = "(Landroid/app/Activity;ZLjava/lang/String;)Lcom/google/android/gms/common/api/PendingResult;";
	private bool requestEmail;
	private bool requestAuthCode;
	private bool requestIdToken;
	private List<string> oauthScopes;
	private string webClientId;
	private bool forceRefresh;
	private bool hidePopups;
	private string accountName;
	private string email;
	private string authCode;
	private string idToken;
// RVA: 0x1932DFC
	public static AndroidJavaObject CreateInvisibleView()
	{
		return null;
	}
// RVA: 0x1932FA8
	public static AndroidJavaObject GetActivity()
	{
		return null;
	}
// RVA: 0x19330E8
	public void SetRequestAuthCode(bool flag, bool forceRefresh)
	{
	}
// RVA: 0x19330FC
	public void SetRequestEmail(bool flag)
	{
	}
// RVA: 0x1933108
	public void SetRequestIdToken(bool flag)
	{
	}
// RVA: 0x1933114
	public void SetWebClientId(string webClientId)
	{
	}
// RVA: 0x193311C
	public void SetHidePopups(bool flag)
	{
	}
// RVA: 0x1933128
	public void SetAccountName(string accountName)
	{
	}
// RVA: 0x1933130
	public void AddOauthScopes(params string[] scopes)
	{
	}
// RVA: 0x19331DC
	public void Signout()
	{
	}
// RVA: 0x19332DC
	public void FetchTokens(bool silent, Action<int> callback)
	{
	}
// RVA: 0x19333BC
	internal void DoFetchToken(bool silent, Action<int> callback)
	{
	}
// RVA: 0x1933B70
	public string GetEmail()
	{
		return null;
	}
// RVA: 0x1933B78
	public string GetAuthCode()
	{
		return null;
	}
// RVA: 0x1933B80
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}
// RVA: 0x19341B8
	public string GetIdToken()
	{
		return null;
	}
// RVA: 0x19341C0
	public AndroidTokenClient()
	{
	}
}

}
