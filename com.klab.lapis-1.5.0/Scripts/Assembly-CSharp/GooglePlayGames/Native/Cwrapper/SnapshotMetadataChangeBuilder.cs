// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class SnapshotMetadataChangeBuilder
{
// RVA: 0x2DEE218
	internal static extern void SnapshotMetadataChange_Builder_SetDescription(HandleRef self, string description);
// RVA: 0x2DEE2BC
	internal static extern IntPtr SnapshotMetadataChange_Builder_Construct();
// RVA: 0x2DEE330
	internal static extern void SnapshotMetadataChange_Builder_SetPlayedTime(HandleRef self, ulong played_time);
// RVA: 0x2DEE3C0
	internal static extern void SnapshotMetadataChange_Builder_SetCoverImageFromPngData(HandleRef self, byte[] png_data, UIntPtr png_data_size);
// RVA: 0x2DEE460
	internal static extern IntPtr SnapshotMetadataChange_Builder_Create(HandleRef self);
// RVA: 0x2DEE4E0
	internal static extern void SnapshotMetadataChange_Builder_Dispose(HandleRef self);
}

}
