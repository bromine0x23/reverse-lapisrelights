// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class MessageListenerHelper
{
	internal delegate void OnMessageReceivedCallback(long arg0, string arg1, IntPtr arg2, UIntPtr arg3, bool arg4, IntPtr arg5);
	internal delegate void OnDisconnectedCallback(long arg0, string arg1, IntPtr arg2);
// RVA: 0x2DDF37C
	internal static extern void MessageListenerHelper_SetOnMessageReceivedCallback(HandleRef self, OnMessageReceivedCallback callback, IntPtr callback_arg);
// RVA: 0x2DDF41C
	internal static extern void MessageListenerHelper_SetOnDisconnectedCallback(HandleRef self, OnDisconnectedCallback callback, IntPtr callback_arg);
// RVA: 0x2DDF4BC
	internal static extern IntPtr MessageListenerHelper_Construct();
// RVA: 0x2DDF530
	internal static extern void MessageListenerHelper_Dispose(HandleRef self);
}

}
