// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class GameServices
{
	internal delegate void FlushCallback(CommonErrorStatus.FlushStatus arg0, IntPtr arg1);
// RVA: 0x2DDC28C
	internal static extern void GameServices_Flush(HandleRef self, FlushCallback callback, IntPtr callback_arg);
// RVA: 0x2DDC32C
	internal static extern bool GameServices_IsAuthorized(HandleRef self);
// RVA: 0x2DDC3B4
	internal static extern void GameServices_Dispose(HandleRef self);
// RVA: 0x2DDC434
	internal static extern void GameServices_SignOut(HandleRef self);
// RVA: 0x2DDC4B4
	internal static extern void GameServices_StartAuthorizationUI(HandleRef self);
}

}
