// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using Com.Google.Android.Gms.Common.Api;
using Com.Google.Android.Gms.Games.Stats;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.PInvoke;
using UnityEngine;

namespace GooglePlayGames.Native.Android
{
internal class AndroidClient : IClientImpl
{
	private class StatsResultCallback : ResultCallbackProxy<Stats_LoadPlayerStatsResultObject>
	{
		private Action<int, Com.Google.Android.Gms.Games.Stats.PlayerStats> callback;
// RVA: 0x193B114
		public StatsResultCallback(Action<int, Com.Google.Android.Gms.Games.Stats.PlayerStats> callback)
		{
		}
// RVA: 0x193B8C8
		public override void OnResult(Stats_LoadPlayerStatsResultObject arg_Result_1)
		{
		}
	}
	internal const string BridgeActivityClass = "com.google.games.bridge.NativeBridgeActivity";
	private const string LaunchBridgeMethod = "launchBridgeIntent";
	private const string LaunchBridgeSignature = "(Landroid/app/Activity;Landroid/content/Intent;)V";
	private TokenClient tokenClient;
	private static AndroidJavaObject invisible;
// RVA: 0x193A5F4
	public PlatformConfiguration CreatePlatformConfiguration(PlayGamesClientConfiguration clientConfig)
	{
		return null;
	}
// RVA: 0x193A810
	public TokenClient CreateTokenClient(bool reset)
	{
		return null;
	}
// RVA: 0x193A900
	private static void LaunchBridgeIntent(IntPtr bridgedIntent)
	{
	}
// RVA: 0x193AE74
	public void Signout()
	{
	}
// RVA: 0x193AF30
	public void GetPlayerStats(IntPtr apiClient, Action<CommonStatusCodes, GooglePlayGames.BasicApi.PlayerStats> callback)
	{
	}
// RVA: 0x193B178
	public void SetGravityForPopups(IntPtr apiClient, GooglePlayGames.BasicApi.Gravity gravity)
	{
	}
// RVA: 0x193B1F0
	public AndroidClient()
	{
	}
}

}
