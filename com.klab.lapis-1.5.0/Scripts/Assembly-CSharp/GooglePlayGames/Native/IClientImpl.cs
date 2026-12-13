// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
internal interface IClientImpl
{
	PlatformConfiguration CreatePlatformConfiguration(PlayGamesClientConfiguration clientConfig);
	TokenClient CreateTokenClient(bool reset);
	void GetPlayerStats(IntPtr apiClientPtr, Action<CommonStatusCodes, PlayerStats> callback);
	void SetGravityForPopups(IntPtr apiClient, GooglePlayGames.BasicApi.Gravity gravity);
}

}
