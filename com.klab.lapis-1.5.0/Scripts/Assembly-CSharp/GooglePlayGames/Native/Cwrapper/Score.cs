// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class Score
{
// RVA: 0x2DEA5AC
	internal static extern ulong Score_Value(HandleRef self);
// RVA: 0x2DEA62C
	internal static extern bool Score_Valid(HandleRef self);
// RVA: 0x2DEA6B4
	internal static extern ulong Score_Rank(HandleRef self);
// RVA: 0x2DEA734
	internal static extern void Score_Dispose(HandleRef self);
// RVA: 0x2DEA7B4
	internal static extern UIntPtr Score_Metadata(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}

}
