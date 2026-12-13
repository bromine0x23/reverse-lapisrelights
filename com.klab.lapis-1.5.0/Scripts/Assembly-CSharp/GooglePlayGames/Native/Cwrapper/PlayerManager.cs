// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class PlayerManager
{
	internal delegate void FetchSelfCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchListCallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DE3B20
	internal static extern void PlayerManager_FetchInvitable(HandleRef self, Types.DataSource data_source, FetchListCallback callback, IntPtr callback_arg);
// RVA: 0x2DE3BCC
	internal static extern void PlayerManager_FetchConnected(HandleRef self, Types.DataSource data_source, FetchListCallback callback, IntPtr callback_arg);
// RVA: 0x2DE3C78
	internal static extern void PlayerManager_Fetch(HandleRef self, Types.DataSource data_source, string player_id, FetchCallback callback, IntPtr callback_arg);
// RVA: 0x2DE3D44
	internal static extern void PlayerManager_FetchRecentlyPlayed(HandleRef self, Types.DataSource data_source, FetchListCallback callback, IntPtr callback_arg);
// RVA: 0x2DE3DF4
	internal static extern void PlayerManager_FetchSelf(HandleRef self, Types.DataSource data_source, FetchSelfCallback callback, IntPtr callback_arg);
// RVA: 0x2DE3EA4
	internal static extern void PlayerManager_FetchSelfResponse_Dispose(HandleRef self);
// RVA: 0x2DE3F24
	internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchSelfResponse_GetStatus(HandleRef self);
// RVA: 0x2DE3FA4
	internal static extern IntPtr PlayerManager_FetchSelfResponse_GetData(HandleRef self);
// RVA: 0x2DE4024
	internal static extern void PlayerManager_FetchResponse_Dispose(HandleRef self);
// RVA: 0x2DE40A4
	internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchResponse_GetStatus(HandleRef self);
// RVA: 0x2DE4124
	internal static extern IntPtr PlayerManager_FetchResponse_GetData(HandleRef self);
// RVA: 0x2DE41A4
	internal static extern void PlayerManager_FetchListResponse_Dispose(HandleRef self);
// RVA: 0x2DE4224
	internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchListResponse_GetStatus(HandleRef self);
// RVA: 0x2DE42A4
	internal static extern UIntPtr PlayerManager_FetchListResponse_GetData_Length(HandleRef self);
// RVA: 0x2DE4324
	internal static extern IntPtr PlayerManager_FetchListResponse_GetData_GetElement(HandleRef self, UIntPtr index);
}

}
