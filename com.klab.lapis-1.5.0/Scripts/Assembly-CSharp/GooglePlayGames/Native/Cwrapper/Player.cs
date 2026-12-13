// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class Player
{
// RVA: 0x2DE3500
	internal static extern IntPtr Player_CurrentLevel(HandleRef self);
// RVA: 0x2DE3580
	internal static extern UIntPtr Player_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DE3620
	internal static extern void Player_Dispose(HandleRef self);
// RVA: 0x2DE36A0
	internal static extern UIntPtr Player_AvatarUrl(HandleRef self, Types.ImageResolution resolution, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DE3750
	internal static extern ulong Player_LastLevelUpTime(HandleRef self);
// RVA: 0x2DE37D0
	internal static extern UIntPtr Player_Title(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DE3870
	internal static extern ulong Player_CurrentXP(HandleRef self);
// RVA: 0x2DE38F0
	internal static extern bool Player_Valid(HandleRef self);
// RVA: 0x2DE3978
	internal static extern bool Player_HasLevelInfo(HandleRef self);
// RVA: 0x2DE3A00
	internal static extern IntPtr Player_NextLevel(HandleRef self);
// RVA: 0x2DE3A80
	internal static extern UIntPtr Player_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}

}
