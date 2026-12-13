// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class StatsManager
{
	internal delegate void FetchForPlayerCallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DEE560
	internal static extern void StatsManager_FetchForPlayer(HandleRef self, Types.DataSource data_source, FetchForPlayerCallback callback, IntPtr callback_arg);
// RVA: 0x2DEE610
	internal static extern void StatsManager_FetchForPlayerResponse_Dispose(HandleRef self);
// RVA: 0x2DEE690
	internal static extern CommonErrorStatus.ResponseStatus StatsManager_FetchForPlayerResponse_GetStatus(HandleRef self);
// RVA: 0x2DEE710
	internal static extern IntPtr StatsManager_FetchForPlayerResponse_GetData(HandleRef self);
}

}
