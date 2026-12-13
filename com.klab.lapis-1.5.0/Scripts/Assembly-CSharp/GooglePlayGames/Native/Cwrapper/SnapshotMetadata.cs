// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class SnapshotMetadata
{
// RVA: 0x2DED8B4
	internal static extern void SnapshotMetadata_Dispose(HandleRef self);
// RVA: 0x2DED934
	internal static extern UIntPtr SnapshotMetadata_CoverImageURL(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DED9D4
	internal static extern UIntPtr SnapshotMetadata_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEDA74
	internal static extern bool SnapshotMetadata_IsOpen(HandleRef self);
// RVA: 0x2DEDAFC
	internal static extern UIntPtr SnapshotMetadata_FileName(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEDB9C
	internal static extern bool SnapshotMetadata_Valid(HandleRef self);
// RVA: 0x2DEDC24
	internal static extern long SnapshotMetadata_PlayedTime(HandleRef self);
// RVA: 0x2DEDCA4
	internal static extern long SnapshotMetadata_LastModifiedTime(HandleRef self);
}

}
