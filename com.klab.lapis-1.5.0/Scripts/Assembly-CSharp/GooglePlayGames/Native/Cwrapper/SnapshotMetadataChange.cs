// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class SnapshotMetadataChange
{
// RVA: 0x2DEDD24
	internal static extern UIntPtr SnapshotMetadataChange_Description(HandleRef self, [In][Out] char[] out_arg, UIntPtr out_size);
// RVA: 0x2DEDE78
	internal static extern IntPtr SnapshotMetadataChange_Image(HandleRef self);
// RVA: 0x2DEDEF8
	internal static extern bool SnapshotMetadataChange_PlayedTimeIsChanged(HandleRef self);
// RVA: 0x2DEDF80
	internal static extern bool SnapshotMetadataChange_Valid(HandleRef self);
// RVA: 0x2DEE008
	internal static extern ulong SnapshotMetadataChange_PlayedTime(HandleRef self);
// RVA: 0x2DEE088
	internal static extern void SnapshotMetadataChange_Dispose(HandleRef self);
// RVA: 0x2DEE108
	internal static extern bool SnapshotMetadataChange_ImageIsChanged(HandleRef self);
// RVA: 0x2DEE190
	internal static extern bool SnapshotMetadataChange_DescriptionIsChanged(HandleRef self);
}

}
