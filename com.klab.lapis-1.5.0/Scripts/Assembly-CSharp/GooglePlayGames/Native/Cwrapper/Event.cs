// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class Event
{
// RVA: 0x2DDB1CC
	internal static extern ulong Event_Count(HandleRef self);
// RVA: 0x2DDB24C
	internal static extern UIntPtr Event_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DDB2EC
	internal static extern UIntPtr Event_ImageUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DDB38C
	internal static extern Types.EventVisibility Event_Visibility(HandleRef self);
// RVA: 0x2DDB40C
	internal static extern UIntPtr Event_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DDB4AC
	internal static extern bool Event_Valid(HandleRef self);
// RVA: 0x2DDB534
	internal static extern void Event_Dispose(HandleRef self);
// RVA: 0x2DDB5B4
	internal static extern IntPtr Event_Copy(HandleRef self);
// RVA: 0x2DDB634
	internal static extern UIntPtr Event_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}

}
