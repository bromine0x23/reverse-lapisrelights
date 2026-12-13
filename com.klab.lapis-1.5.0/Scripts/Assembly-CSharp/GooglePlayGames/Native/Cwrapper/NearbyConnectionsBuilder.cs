// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class NearbyConnectionsBuilder
{
	internal delegate void OnInitializationFinishedCallback(NearbyConnectionsStatus.InitializationStatus arg0, IntPtr arg1);
	internal delegate void OnLogCallback(Types.LogLevel arg0, string arg1, IntPtr arg2);
// RVA: 0x2DE2660
	internal static extern void NearbyConnections_Builder_SetOnInitializationFinished(HandleRef self, OnInitializationFinishedCallback callback, IntPtr callback_arg);
// RVA: 0x2DE2700
	internal static extern IntPtr NearbyConnections_Builder_Construct();
// RVA: 0x2DE2774
	internal static extern void NearbyConnections_Builder_SetClientId(HandleRef self, long client_id);
// RVA: 0x2DE2804
	internal static extern void NearbyConnections_Builder_SetOnLog(HandleRef self, OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level);
// RVA: 0x2DE28B4
	internal static extern void NearbyConnections_Builder_SetDefaultOnLog(HandleRef self, Types.LogLevel min_level);
// RVA: 0x2DE2944
	internal static extern IntPtr NearbyConnections_Builder_Create(HandleRef self, IntPtr platform);
// RVA: 0x2DE29D4
	internal static extern void NearbyConnections_Builder_Dispose(HandleRef self);
}

}
