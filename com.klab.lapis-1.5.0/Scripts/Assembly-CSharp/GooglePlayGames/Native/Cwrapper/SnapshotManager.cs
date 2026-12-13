// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class SnapshotManager
{
	internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void OpenCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void CommitCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void ReadCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void SnapshotSelectUICallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x2DEB798
	internal static extern void SnapshotManager_FetchAll(HandleRef self, Types.DataSource data_source, FetchAllCallback callback, IntPtr callback_arg);
// RVA: 0x2DEB848
	internal static extern void SnapshotManager_ShowSelectUIOperation(HandleRef self, bool allow_create, bool allow_delete, uint max_snapshots, string title, SnapshotSelectUICallback callback, IntPtr callback_arg);
// RVA: 0x2DEB92C
	internal static extern void SnapshotManager_Read(HandleRef self, IntPtr snapshot_metadata, ReadCallback callback, IntPtr callback_arg);
// RVA: 0x2DEB9DC
	internal static extern void SnapshotManager_Commit(HandleRef self, IntPtr snapshot_metadata, IntPtr metadata_change, byte[] data, UIntPtr data_size, CommitCallback callback, IntPtr callback_arg);
// RVA: 0x2DEBAB8
	internal static extern void SnapshotManager_Open(HandleRef self, Types.DataSource data_source, string file_name, Types.SnapshotConflictPolicy conflict_policy, OpenCallback callback, IntPtr callback_arg);
// RVA: 0x2DEBB94
	internal static extern void SnapshotManager_ResolveConflict(HandleRef self, string conflict_id, IntPtr snapshot_metadata, IntPtr metadata_change, OpenCallback callback, IntPtr callback_arg);
// RVA: 0x2DEBC70
	internal static extern void SnapshotManager_ResolveConflict(HandleRef self, string conflict_id, IntPtr snapshot_metadata, IntPtr metadata_change, byte[] data, UIntPtr data_size, OpenCallback callback, IntPtr callback_arg);
// RVA: 0x2DEBD70
	internal static extern void SnapshotManager_ResolveConflict(HandleRef self, string conflict_id, IntPtr snapshot_metadata, OpenCallback callback, IntPtr callback_arg);
// RVA: 0x2DEBE3C
	internal static extern void SnapshotManager_Delete(HandleRef self, IntPtr snapshot_metadata);
// RVA: 0x2DEBECC
	internal static extern void SnapshotManager_FetchAllResponse_Dispose(HandleRef self);
// RVA: 0x2DEBF4C
	internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_FetchAllResponse_GetStatus(HandleRef self);
// RVA: 0x2DEBFCC
	internal static extern UIntPtr SnapshotManager_FetchAllResponse_GetData_Length(HandleRef self);
// RVA: 0x2DEC04C
	internal static extern IntPtr SnapshotManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DEC0DC
	internal static extern void SnapshotManager_OpenResponse_Dispose(HandleRef self);
// RVA: 0x2DEC15C
	internal static extern CommonErrorStatus.SnapshotOpenStatus SnapshotManager_OpenResponse_GetStatus(HandleRef self);
// RVA: 0x2DEC1DC
	internal static extern IntPtr SnapshotManager_OpenResponse_GetData(HandleRef self);
// RVA: 0x2DEC25C
	internal static extern UIntPtr SnapshotManager_OpenResponse_GetConflictId(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEC2FC
	internal static extern IntPtr SnapshotManager_OpenResponse_GetConflictOriginal(HandleRef self);
// RVA: 0x2DEC37C
	internal static extern IntPtr SnapshotManager_OpenResponse_GetConflictUnmerged(HandleRef self);
// RVA: 0x2DEC3FC
	internal static extern void SnapshotManager_CommitResponse_Dispose(HandleRef self);
// RVA: 0x2DEC47C
	internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_CommitResponse_GetStatus(HandleRef self);
// RVA: 0x2DEC4FC
	internal static extern IntPtr SnapshotManager_CommitResponse_GetData(HandleRef self);
// RVA: 0x2DEC57C
	internal static extern void SnapshotManager_ReadResponse_Dispose(HandleRef self);
// RVA: 0x2DEC5FC
	internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_ReadResponse_GetStatus(HandleRef self);
// RVA: 0x2DEC67C
	internal static extern UIntPtr SnapshotManager_ReadResponse_GetData(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
// RVA: 0x2DEC71C
	internal static extern void SnapshotManager_SnapshotSelectUIResponse_Dispose(HandleRef self);
// RVA: 0x2DEC79C
	internal static extern CommonErrorStatus.UIStatus SnapshotManager_SnapshotSelectUIResponse_GetStatus(HandleRef self);
// RVA: 0x2DEC81C
	internal static extern IntPtr SnapshotManager_SnapshotSelectUIResponse_GetData(HandleRef self);
}

}
