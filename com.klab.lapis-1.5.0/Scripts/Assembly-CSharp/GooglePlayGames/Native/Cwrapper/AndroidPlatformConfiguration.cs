// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class AndroidPlatformConfiguration
{
	internal delegate void IntentHandler(IntPtr arg0, IntPtr arg1);
	internal delegate void OnLaunchedWithSnapshotCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void OnLaunchedWithQuestCallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DD7854
	internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithSnapshot(HandleRef self, OnLaunchedWithSnapshotCallback callback, IntPtr callback_arg);
// RVA: 0x2DD78F4
	internal static extern IntPtr AndroidPlatformConfiguration_Construct();
// RVA: 0x2DD7968
	internal static extern void AndroidPlatformConfiguration_SetOptionalIntentHandlerForUI(HandleRef self, IntentHandler intent_handler, IntPtr intent_handler_arg);
// RVA: 0x2DD7A08
	internal static extern void AndroidPlatformConfiguration_Dispose(HandleRef self);
// RVA: 0x2DD7A88
	internal static extern bool AndroidPlatformConfiguration_Valid(HandleRef self);
// RVA: 0x2DD7B10
	internal static extern void AndroidPlatformConfiguration_SetActivity(HandleRef self, IntPtr android_app_activity);
// RVA: 0x2DD7BA0
	internal static extern void AndroidPlatformConfiguration_SetOnLaunchedWithQuest(HandleRef self, OnLaunchedWithQuestCallback callback, IntPtr callback_arg);
// RVA: 0x2DD7C40
	internal static extern void AndroidPlatformConfiguration_SetOptionalViewForPopups(HandleRef self, IntPtr android_view);
}

}
