// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class RealTimeRoom
{
// RVA: 0x2DE94C8
	internal static extern Types.RealTimeRoomStatus RealTimeRoom_Status(HandleRef self);
// RVA: 0x2DE9548
	internal static extern UIntPtr RealTimeRoom_Description(HandleRef self, [In][Out] char[] out_arg, UIntPtr out_size);
// RVA: 0x2DE9698
	internal static extern uint RealTimeRoom_Variant(HandleRef self);
// RVA: 0x2DE9718
	internal static extern ulong RealTimeRoom_CreationTime(HandleRef self);
// RVA: 0x2DE9798
	internal static extern UIntPtr RealTimeRoom_Participants_Length(HandleRef self);
// RVA: 0x2DE9818
	internal static extern IntPtr RealTimeRoom_Participants_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DE98A8
	internal static extern bool RealTimeRoom_Valid(HandleRef self);
// RVA: 0x2DE9930
	internal static extern uint RealTimeRoom_RemainingAutomatchingSlots(HandleRef self);
// RVA: 0x2DE99B0
	internal static extern ulong RealTimeRoom_AutomatchWaitEstimate(HandleRef self);
// RVA: 0x2DE9A30
	internal static extern IntPtr RealTimeRoom_CreatingParticipant(HandleRef self);
// RVA: 0x2DE9AB0
	internal static extern UIntPtr RealTimeRoom_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DE9B50
	internal static extern void RealTimeRoom_Dispose(HandleRef self);
}

}
