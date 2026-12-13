// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class EndpointDiscoveryListenerHelper
{
	internal delegate void OnEndpointFoundCallback(long arg0, IntPtr arg1, IntPtr arg2);
	internal delegate void OnEndpointLostCallback(long arg0, string arg1, IntPtr arg2);
// RVA: 0x2DDA8C4
	internal static extern IntPtr EndpointDiscoveryListenerHelper_Construct();
// RVA: 0x2DDA938
	internal static extern void EndpointDiscoveryListenerHelper_SetOnEndpointLostCallback(HandleRef self, OnEndpointLostCallback callback, IntPtr callback_arg);
// RVA: 0x2DDA9D8
	internal static extern void EndpointDiscoveryListenerHelper_SetOnEndpointFoundCallback(HandleRef self, OnEndpointFoundCallback callback, IntPtr callback_arg);
// RVA: 0x2DDAA78
	internal static extern void EndpointDiscoveryListenerHelper_Dispose(HandleRef self);
}

}
