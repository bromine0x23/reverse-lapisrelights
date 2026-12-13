// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class EventManager
{
	internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DDB6D4
	internal static extern void EventManager_FetchAll(HandleRef self, Types.DataSource data_source, FetchAllCallback callback, IntPtr callback_arg);
// RVA: 0x2DDB784
	internal static extern void EventManager_Fetch(HandleRef self, Types.DataSource data_source, string event_id, FetchCallback callback, IntPtr callback_arg);
// RVA: 0x2DDB850
	internal static extern void EventManager_Increment(HandleRef self, string event_id, uint steps);
// RVA: 0x2DDB8FC
	internal static extern void EventManager_FetchAllResponse_Dispose(HandleRef self);
// RVA: 0x2DDB97C
	internal static extern CommonErrorStatus.ResponseStatus EventManager_FetchAllResponse_GetStatus(HandleRef self);
// RVA: 0x2DDB9FC
	internal static extern UIntPtr EventManager_FetchAllResponse_GetData(HandleRef self, IntPtr[] out_arg, UIntPtr out_size);
// RVA: 0x2DDBA9C
	internal static extern void EventManager_FetchResponse_Dispose(HandleRef self);
// RVA: 0x2DDBB1C
	internal static extern CommonErrorStatus.ResponseStatus EventManager_FetchResponse_GetStatus(HandleRef self);
// RVA: 0x2DDBB9C
	internal static extern IntPtr EventManager_FetchResponse_GetData(HandleRef self);
}

}
