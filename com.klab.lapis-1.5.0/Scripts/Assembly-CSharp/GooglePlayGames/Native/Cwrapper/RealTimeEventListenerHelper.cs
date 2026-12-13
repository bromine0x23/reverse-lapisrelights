// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class RealTimeEventListenerHelper
{
	internal delegate void OnRoomStatusChangedCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void OnRoomConnectedSetChangedCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void OnP2PConnectedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2);
	internal delegate void OnP2PDisconnectedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2);
	internal delegate void OnParticipantStatusChangedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2);
	internal delegate void OnDataReceivedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2, UIntPtr arg3, bool arg4, IntPtr arg5);
// RVA: 0x2DE559C
	internal static extern void RealTimeEventListenerHelper_SetOnParticipantStatusChangedCallback(HandleRef self, OnParticipantStatusChangedCallback callback, IntPtr callback_arg);
// RVA: 0x2DE563C
	internal static extern IntPtr RealTimeEventListenerHelper_Construct();
// RVA: 0x2DE56B0
	internal static extern void RealTimeEventListenerHelper_SetOnP2PDisconnectedCallback(HandleRef self, OnP2PDisconnectedCallback callback, IntPtr callback_arg);
// RVA: 0x2DE5750
	internal static extern void RealTimeEventListenerHelper_SetOnDataReceivedCallback(HandleRef self, OnDataReceivedCallback callback, IntPtr callback_arg);
// RVA: 0x2DE57F0
	internal static extern void RealTimeEventListenerHelper_SetOnRoomStatusChangedCallback(HandleRef self, OnRoomStatusChangedCallback callback, IntPtr callback_arg);
// RVA: 0x2DE5890
	internal static extern void RealTimeEventListenerHelper_SetOnP2PConnectedCallback(HandleRef self, OnP2PConnectedCallback callback, IntPtr callback_arg);
// RVA: 0x2DE5930
	internal static extern void RealTimeEventListenerHelper_SetOnRoomConnectedSetChangedCallback(HandleRef self, OnRoomConnectedSetChangedCallback callback, IntPtr callback_arg);
// RVA: 0x2DE59D0
	internal static extern void RealTimeEventListenerHelper_Dispose(HandleRef self);
}

}
