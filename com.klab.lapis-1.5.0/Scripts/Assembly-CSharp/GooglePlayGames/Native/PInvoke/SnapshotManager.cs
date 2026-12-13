// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class SnapshotManager
{
	internal class OpenResponse : BaseReferenceHolder
	{
// RVA: 0x17F7F68
		internal OpenResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F7FE0
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17F8008
		internal CommonErrorStatus.SnapshotOpenStatus ResponseStatus()
		{
			return default(CommonErrorStatus.SnapshotOpenStatus);
		}
// RVA: 0x17F8024
		internal string ConflictId()
		{
			return null;
		}
// RVA: 0x17F8110
		internal NativeSnapshotMetadata Data()
		{
			return null;
		}
// RVA: 0x17F81E8
		internal NativeSnapshotMetadata ConflictOriginal()
		{
			return null;
		}
// RVA: 0x17F82C0
		internal NativeSnapshotMetadata ConflictUnmerged()
		{
			return null;
		}
// RVA: 0x17F8398
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F83A8
		internal static OpenResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class FetchAllResponse : BaseReferenceHolder
	{
// RVA: 0x17F7CA4
		internal FetchAllResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F7D1C
		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			return default(CommonErrorStatus.ResponseStatus);
		}
// RVA: 0x17F7D38
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17F7D60
		internal IEnumerable<NativeSnapshotMetadata> Data()
		{
			return null;
		}
// RVA: 0x17F7E2C
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F7E3C
		internal static FetchAllResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class CommitResponse : BaseReferenceHolder
	{
// RVA: 0x17F7A64
		internal CommitResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F7ADC
		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			return default(CommonErrorStatus.ResponseStatus);
		}
// RVA: 0x17F7AF8
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17F7B20
		internal NativeSnapshotMetadata Data()
		{
			return null;
		}
// RVA: 0x17F7BF8
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F7C08
		internal static CommitResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class ReadResponse : BaseReferenceHolder
	{
// RVA: 0x17F8478
		internal ReadResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F84F0
		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			return default(CommonErrorStatus.ResponseStatus);
		}
// RVA: 0x17F850C
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17F8534
		internal byte[] Data()
		{
			return null;
		}
// RVA: 0x17F8630
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F8640
		internal static ReadResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class SnapshotSelectUIResponse : BaseReferenceHolder
	{
// RVA: 0x17F8710
		internal SnapshotSelectUIResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17F8788
		internal CommonErrorStatus.UIStatus RequestStatus()
		{
			return default(CommonErrorStatus.UIStatus);
		}
// RVA: 0x17F87A4
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17F87CC
		internal NativeSnapshotMetadata Data()
		{
			return null;
		}
// RVA: 0x17F88A4
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17F88B4
		internal static SnapshotSelectUIResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	private readonly GameServices mServices;
// RVA: 0x17F6ED4
	internal SnapshotManager(GameServices services)
	{
	}
// RVA: 0x17F6F44
	internal void FetchAll(Types.DataSource source, Action<FetchAllResponse> callback)
	{
	}
// RVA: 0x17F6C2C
	internal static void InternalFetchAllCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F7068
	internal void SnapshotSelectUI(bool allowCreate, bool allowDelete, uint maxSnapshots, string uiTitle, Action<SnapshotSelectUIResponse> callback)
	{
	}
// RVA: 0x17F6CB4
	internal static void InternalSnapshotSelectUICallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F71C0
	internal void Open(string fileName, Types.DataSource source, Types.SnapshotConflictPolicy conflictPolicy, Action<OpenResponse> callback)
	{
	}
// RVA: 0x17F6D3C
	internal static void InternalOpenCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F7324
	internal void Commit(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, byte[] updatedData, Action<CommitResponse> callback)
	{
	}
// RVA: 0x17F74D8
	internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, Action<OpenResponse> callback)
	{
	}
// RVA: 0x17F767C
	internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, byte[] updatedData, Action<OpenResponse> callback)
	{
	}
// RVA: 0x17F6DC4
	internal static void InternalCommitCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F7864
	internal void Delete(NativeSnapshotMetadata metadata)
	{
	}
// RVA: 0x17F7900
	internal void Read(NativeSnapshotMetadata metadata, Action<ReadResponse> callback)
	{
	}
// RVA: 0x17F6E4C
	internal static void InternalReadCallback(IntPtr response, IntPtr data)
	{
	}
}

}
