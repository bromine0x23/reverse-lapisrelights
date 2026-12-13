// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class Builder
{
	internal delegate void OnLogCallback(Types.LogLevel arg0, string arg1, IntPtr arg2);
	internal delegate void OnAuthActionStartedCallback(Types.AuthOperation arg0, IntPtr arg1);
	internal delegate void OnAuthActionFinishedCallback(Types.AuthOperation arg0, CommonErrorStatus.AuthStatus arg1, IntPtr arg2);
	internal delegate void OnMultiplayerInvitationEventCallback(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3);
	internal delegate void OnTurnBasedMatchEventCallback(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3);
	internal delegate void OnQuestCompletedCallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DD8678
	internal static extern void GameServices_Builder_SetOnAuthActionStarted(HandleRef self, OnAuthActionStartedCallback callback, IntPtr callback_arg);
// RVA: 0x2DD8718
	internal static extern void GameServices_Builder_AddOauthScope(HandleRef self, string scope);
// RVA: 0x2DD87BC
	internal static extern void GameServices_Builder_SetLogging(HandleRef self, OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level);
// RVA: 0x2DD886C
	internal static extern IntPtr GameServices_Builder_Construct();
// RVA: 0x2DD88E0
	internal static extern void GameServices_Builder_EnableSnapshots(HandleRef self);
// RVA: 0x2DD8960
	internal static extern void GameServices_Builder_SetOnLog(HandleRef self, OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level);
// RVA: 0x2DD8A10
	internal static extern void GameServices_Builder_SetDefaultOnLog(HandleRef self, Types.LogLevel min_level);
// RVA: 0x2DD8AA0
	internal static extern void GameServices_Builder_SetOnAuthActionFinished(HandleRef self, OnAuthActionFinishedCallback callback, IntPtr callback_arg);
// RVA: 0x2DD8B40
	internal static extern void GameServices_Builder_SetOnTurnBasedMatchEvent(HandleRef self, OnTurnBasedMatchEventCallback callback, IntPtr callback_arg);
// RVA: 0x2DD8BE0
	internal static extern void GameServices_Builder_SetOnQuestCompleted(HandleRef self, OnQuestCompletedCallback callback, IntPtr callback_arg);
// RVA: 0x2DD8C80
	internal static extern void GameServices_Builder_SetOnMultiplayerInvitationEvent(HandleRef self, OnMultiplayerInvitationEventCallback callback, IntPtr callback_arg);
// RVA: 0x2DD8D20
	internal static extern void GameServices_Builder_SetShowConnectingPopup(HandleRef self, bool flag);
// RVA: 0x2DD8DB0
	internal static extern IntPtr GameServices_Builder_Create(HandleRef self, IntPtr platform);
// RVA: 0x2DD8E40
	internal static extern void GameServices_Builder_Dispose(HandleRef self);
}

}
