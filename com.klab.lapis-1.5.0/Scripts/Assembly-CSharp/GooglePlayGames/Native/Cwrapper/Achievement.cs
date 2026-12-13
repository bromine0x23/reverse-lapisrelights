// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class Achievement
{
// RVA: 0x193C038
	internal static extern uint Achievement_TotalSteps(HandleRef self);
// RVA: 0x193C0B8
	internal static extern UIntPtr Achievement_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x193C158
	internal static extern void Achievement_Dispose(HandleRef self);
// RVA: 0x193C1D8
	internal static extern UIntPtr Achievement_UnlockedIconUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x193C278
	internal static extern ulong Achievement_LastModifiedTime(HandleRef self);
// RVA: 0x193C2F8
	internal static extern UIntPtr Achievement_RevealedIconUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x193C398
	internal static extern uint Achievement_CurrentSteps(HandleRef self);
// RVA: 0x193C418
	internal static extern Types.AchievementState Achievement_State(HandleRef self);
// RVA: 0x193C498
	internal static extern bool Achievement_Valid(HandleRef self);
// RVA: 0x193C520
	internal static extern ulong Achievement_LastModified(HandleRef self);
// RVA: 0x193C5A0
	internal static extern ulong Achievement_XP(HandleRef self);
// RVA: 0x193C620
	internal static extern Types.AchievementType Achievement_Type(HandleRef self);
// RVA: 0x193C6A0
	internal static extern UIntPtr Achievement_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x193C740
	internal static extern UIntPtr Achievement_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}

}
